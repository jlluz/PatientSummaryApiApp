namespace PatientSummaryTestUI.Models;

public class PatientModel
{
    public int Id { get; set; }
    public required string NHSNumber { get; set; }
    public required string Name { get; set; }
    public DateTime DateOfBirth { get; set; }
    public required string GPPractice { get; set; }
}
