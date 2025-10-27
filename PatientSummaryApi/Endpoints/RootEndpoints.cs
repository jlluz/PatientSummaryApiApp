namespace PatientSummaryApi.Endpoints
{
    public static class RootEndpoints
    {
        public static void AddRootEndpoints(this WebApplication app)
        {
            app.MapGet("/", () => "Patient Summary App");
        }
    }
}
