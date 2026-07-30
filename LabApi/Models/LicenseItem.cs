namespace LabApi.Models;

public class LicenseItem
{
    public long Id {get;set;}
    public string Name {get; set;}
    public bool IsActive {get; set;}
    public DateTime ExpDate {get; set;}
}