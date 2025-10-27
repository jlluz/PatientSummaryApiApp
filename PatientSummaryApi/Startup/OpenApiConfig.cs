using Scalar.AspNetCore;

namespace PatientSummaryApi.Startup;

public static class OpenApiConfig
{
    public static void AddOpenAPIServices(this IServiceCollection services) 
    { 
        services.AddOpenApi();
    }

    public static void UseOpenApi(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference(options =>
            {
                options.Title = "The Patient Summary API";
                options.Theme = ScalarTheme.Saturn;
                options.Layout = ScalarLayout.Modern;
                options.HideClientButton = true;
            });
        }
    }
}
