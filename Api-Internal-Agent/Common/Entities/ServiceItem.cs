namespace Api_Internal_Agent.Common.Entities;

public class ServiceItem
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public string Category { get; set; } = string.Empty;  
    public decimal Price { get; set; }                     
    public bool IsActive { get; set; } = true;
}
