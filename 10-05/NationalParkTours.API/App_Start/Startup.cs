using System;
using System.Web.Http;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Routing;
using NationalParkTours.API.Config;
using NationalParkTours.API.Constraints;
using NationalParkTours.API.ExceptionHandlers;
using NationalParkTours.API.Filters;
using NationalParkTours.API.Loggers;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Jwt;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Owin;
using Swashbuckle.Application;

[assembly: OwinStartup(typeof(NationalParkTours.API.Startup))]
namespace NationalParkTours.API
{
    public class Startup
    {
        public static HttpConfiguration HttpConfiguration { get; set; } = new HttpConfiguration();

        public void Configuration(IAppBuilder app)
        {
            var config = Startup.HttpConfiguration;

            var json = config.Formatters.JsonFormatter.SerializerSettings;
            json.ContractResolver = new CamelCasePropertyNamesContractResolver();
            json.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

            ConfigureJwt(app);

            ConfigureWebApi(app, config);

            ConfigureSwashbuckle(config);
        }

        private void ConfigureSwashbuckle(HttpConfiguration config)
        {
            config
                .EnableSwagger(c =>
                {
                    c.SingleApiVersion("v1", "A National Park Tour Booking API");
                    c.RootUrl(req => "http://localhost:52202");
                    var xmlDocPath = $"{AppDomain.CurrentDomain.BaseDirectory}\\bin\\NationalParkTours.API.xml";
                    c.IncludeXmlComments(xmlDocPath);
                    c.OperationFilter<AddAuthorizationHeaderParameterOperationFilter>();
                })
                .EnableSwaggerUi();


        }

        private static void ConfigureWebApi(IAppBuilder app, HttpConfiguration config)
        {
            var constraintResolver = new DefaultInlineConstraintResolver();
            constraintResolver.ConstraintMap.Add("identity", typeof(IdConstraint));
            config.MapHttpAttributeRoutes(constraintResolver);
            
            config.Services.Replace(typeof(IExceptionLogger), new UnhandledExceptionLogger());
            
            config.Services.Replace(typeof(IExceptionHandler), new UnhandledExceptionHandler());

            config.Filters.Add(new DbUpdateExceptionFilterAttribute());

            config.MessageHandlers.Add(new TokenValidationHandler());

            //config.MessageHandlers.Add(new AutoAuthenticationHandler());

            config.Formatters.XmlFormatter.UseXmlSerializer = true;

            app.UseCors(Microsoft.Owin.Cors.CorsOptions.AllowAll);

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            //config.Routes.MapHttpRoute(
            //    name: "DefaultNameApi",
            //    routeTemplate: "api/{controller}/{name}",
            //    defaults: new { name = RouteParameter.Optional }
            //);

            app.UseWebApi(config);
        }

        public void ConfigureJwt(IAppBuilder app)
        {
             app.UseJwtBearerAuthentication(
                new JwtBearerAuthenticationOptions
                {
                    AuthenticationMode = AuthenticationMode.Active,
                    AllowedAudiences = new[] { GlobalConfig.Audience },
                    IssuerSecurityKeyProviders = new IIssuerSecurityKeyProvider[]
                    {
                        new SymmetricKeyIssuerSecurityKeyProvider(GlobalConfig.Issuer, GlobalConfig.Secret)
                    }
                });
        }
    }
}