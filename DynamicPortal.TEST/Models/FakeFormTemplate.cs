namespace DynamicPortal.TEST.Models;

public class FakeFormTemplate
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TemplateName { get; set; } = string.Empty;
    public string Version { get; set; } = "1.0";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public string RouteKey { get; set; } = string.Empty;
    public string FormDefinitionJson { get; set; } = "{}";
}
