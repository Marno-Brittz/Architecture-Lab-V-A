namespace LabApi.Models;

public class LicenseItem
{
    public int Id {get;set;}
    public required string Name {get; set;}
    public bool IsActive {get; set;}
    public DateTime ExpDate {get; set;}
}