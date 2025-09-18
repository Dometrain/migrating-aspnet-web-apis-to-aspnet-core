using Carter;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using NationalParkTours.API.Constraints;
using NationalParkTours.API.Core.DataAccess.Core;
using NationalParkTours.API.Core.Extensions;
using NationalParkTours.API.DataAccess;
using System.Configuration;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<AppDataContext>(provider =>
    new AppDataContext(builder.Configuration.GetConnectionString("AppDataContext")));
builder.Services.AddDbContext<AppDbContextCore>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AppDataContext")));
builder.Services.AddSystemWebAdapters();
builder.Services.AddHttpForwarder();

builder.Services.AddCarter(configurator: c =>
{
    c.WithResponseNegotiator<XMLResponseNegotiator>();
});
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
    })
    .AddXmlSerializerFormatters();
builder.Services.AddOutputCache(o =>
{
    o.AddPolicy("60Sec", p => p.Expire(TimeSpan.FromSeconds(60))
                               .SetVaryByHeader("Accept")
                               .Tag("demo"));
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.Configure<RouteOptions>(options =>
{
    options.ConstraintMap.Add("identity", typeof(IdConstraint));
});
// Add Swagger services
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("modern", new OpenApiInfo
    {
        Title = "National Park Tours API - Modern",
        Version = "v1",
        Description = "Migrated modern API endpoints"
    });

    c.SwaggerDoc("legacy", new OpenApiInfo
    {
        Title = "National Park Tours API - Legacy",
        Version = "v1",
        Description = "Legacy API endpoints (proxied)"
    });

    // Add JWT Bearer authentication support
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Add JWT Bearer authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = "national-park-tours-issuer",
            ValidAudience = "national-park-tours-audience",
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("2da264b336f1431cb19e80217dcce057aca365a44f554e17add6daaf3875af92"))
        };
    });

builder.Services.AddResponseCompression(options =>
{
    // Optionally, add more MIME types if needed
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[] { "application/xml" });
    // Optionally, enable for HTTPS
    options.EnableForHttps = true;
});

builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("5-per-min", context =>
    {
        var userId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? context.User?.FindFirst("sub")?.Value
                     ?? "anonymous";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: userId,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 2
            });
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/modern/swagger.json", "Modern API");
        c.SwaggerEndpoint("http://localhost:52202/swagger/docs/v1", "Legacy API");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseAuthentication(); // This line enables JWT authentication middleware
app.UseAuthorization();
app.UseSystemWebAdapters();
app.UseOutputCache();
app.UseResponseCompression();
app.UseRateLimiter();
app.MapControllers();
app.MapEndpointDefinitions();
app.MapCarter();

app.MapWhen(
    context => !context.Request.Path.StartsWithSegments("/swagger"),
    appBuilder =>
    {
        appBuilder.UseRouting();
        appBuilder.UseEndpoints(endpoints =>
        {
            endpoints.MapForwarder("/{**catch-all}", app.Configuration["ProxyTo"]).Add(static builder => ((RouteEndpointBuilder)builder).Order = int.MaxValue);
        });
    });

app.Run();
