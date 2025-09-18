using System.Collections.Generic;
using System.Web.Http.Description;
using Swashbuckle.Swagger;

public class AddAuthorizationHeaderParameterOperationFilter : IOperationFilter
{
    public void Apply(Operation operation, SchemaRegistry schemaRegistry, ApiDescription apiDescription)
    {
        if (operation.parameters == null)
            operation.parameters = new List<Parameter>();

        operation.parameters.Add(new Parameter
        {
            name = "Authorization",
            @in = "header",
            description = "Access token (Bearer {token})",
            required = false,
            type = "string"
        });
    }
}