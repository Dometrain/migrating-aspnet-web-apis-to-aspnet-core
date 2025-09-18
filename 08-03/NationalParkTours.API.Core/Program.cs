using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using NationalParkTours.API.Constraints;
using NationalParkTours.API.Core.DataAccess.Core;
using NationalParkTours.API.DataAccess;
using System.Configuration;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<AppDataContext>(provider =>
    new AppDataContext(builder.Configuration.GetConnectionString("AppDataContext")));
builder.Services.AddDbContext<AppDbContextCore>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AppDataContext")));
builder.Services.AddSystemWebAdapters();
builder.Services.AddHttpForwarder();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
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

app.UseAuthorization();
app.UseSystemWebAdapters();

app.MapControllers();

app.MapGet("/api-min/tour", (AppDbContextCore context) => {
    return context.Tours.ToList();
}).WithGroupName("modern").WithTags("Tour").WithOpenApi();

app.MapGet("/api-min/booking", (AppDbContextCore context) => {
    return context.Bookings.ToList();
}).WithGroupName("modern").WithTags("Booking").WithOpenApi();

app.MapGet("/api-min/booking/{id:int}", async (AppDbContextCore context, int id) =>
{
    var booking = await context.Bookings.FindAsync(id);
    if (booking == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(booking);
}).WithGroupName("modern").WithTags("Booking").WithOpenApi();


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
