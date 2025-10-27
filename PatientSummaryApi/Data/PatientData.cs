using System.Text.Json;

using PatientSummaryApi.Models;

namespace PatientSummaryApi.Data;

public class PatientData
{
    public List<PatientModel> Patients { get; private set; }
    public PatientData()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        string filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "patientdata.json");
        var jsonData = File.ReadAllText(filePath);

        Patients = JsonSerializer.Deserialize<List<PatientModel>>(jsonData, options) ?? new();
    }
}
