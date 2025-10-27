using System.Linq;
using System.Security.Permissions;

using PatientSummaryApi.Data;

namespace PatientSummaryApi.Endpoints;

public static class PatientEndpoints
{
    public static void AddPatientEndpoints(this WebApplication app)
    {
        app.MapGet("/patients", LoadAllPatientsAsync);
        app.MapGet("/patients/{id}", LoadPatientByIdAsync);
    }

    private static async Task<IResult> LoadAllPatientsAsync( PatientData data, string? patientGP, string? search, int? delay)
    {
        var output = data.Patients;

        if(string.IsNullOrWhiteSpace(patientGP) == false)
        {
            output.RemoveAll(x => string.Compare(x.GPPractice, patientGP, StringComparison.OrdinalIgnoreCase) != 0);
        }

        if (string.IsNullOrWhiteSpace(search) == false)
        {
            output.RemoveAll(x => !x.Name.Contains(search, StringComparison.OrdinalIgnoreCase) &&
                            !x.GPPractice.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (output is null || output.Count == 0)
        {
            return Results.NotFound($"No Patients found!");
        }

        if (delay is not null)
        {
            // max delay = 5 minutes
            if (delay > 300000)
            {
                delay = 300000;
            }

            await Task.Delay((int)delay);
        }

        return Results.Ok(output);
    }

    private static async Task<IResult> LoadPatientByIdAsync(PatientData data, int id, int? delay)
    {
        if (delay is not null)
        {
            // max delay = 5 minutes
            if (delay > 300000)
            {
                delay = 300000;
            }

            await Task.Delay((int)delay);
        }
        
        var output = data.Patients.SingleOrDefault(x => x.Id == id);

        if (output is null)
        {
            return Results.NotFound($"Could not find Patient with ID: {id}");
        }

        return Results.Ok(output);
    }
}
