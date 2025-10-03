using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MiniEcom.Api.Filters
{
    public class IgnoreJsonIgnoreSchemaFilter : ISchemaFilter
    {
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            if (schema?.Properties == null || context == null)
                return;

            var ignoredProperties = context.Type
                .GetProperties()
                .Where(prop => Attribute.IsDefined(prop, typeof(System.Text.Json.Serialization.JsonIgnoreAttribute)));

            foreach (var prop in ignoredProperties)
            {
                var jsonName = char.ToLowerInvariant(prop.Name[0]) + prop.Name.Substring(1);
                if (schema.Properties.ContainsKey(jsonName))
                {
                    schema.Properties.Remove(jsonName);
                }
            }
        }
    }
}
