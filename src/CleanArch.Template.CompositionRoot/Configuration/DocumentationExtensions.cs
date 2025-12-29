using Microsoft.AspNetCore.Builder;

namespace CleanArch.Template.CompositionRoot.Configuration;

public static class DocumentationExtensions
{
    public static WebApplication UseApiDocumentation(this WebApplication app)
    {
        app.UseSwagger(c =>
        {
            c.RouteTemplate = "openapi/{documentName}.json";
        });

        app.UseSwaggerUI(c =>
        {
            c.RoutePrefix = "swagger";
            c.SwaggerEndpoint("/openapi/v1.json", "CleanArch.Template API");
        });

        app.UseReDoc(c =>
        {
            c.RoutePrefix = "redoc";
            c.SpecUrl = "/openapi/v1.json";
            c.DocumentTitle = "CleanArch.Template API Docs";
        });

        return app;
    }
}
