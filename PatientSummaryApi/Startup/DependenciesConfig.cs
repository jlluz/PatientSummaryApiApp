using PatientSummaryApi.Data;

namespace PatientSummaryApi.Startup;

public static class DependenciesConfig
{
    public static void AddDependencies(this WebApplicationBuilder builder)
    {
        builder.Services.AddOpenAPIServices();
        builder.Services.AddCorsServices();
        builder.Services.AddAllHealthChecks();
        builder.Services.AddTransient<PatientData>();
    }
}
