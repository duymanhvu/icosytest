namespace DynamicPortal.TEST.DTOs;

public sealed class FunctionMenuItemDto
{
    public string FunctionId { get; set; } = string.Empty;

    public string? ParentId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Url { get; set; }

    public string Icon { get; set; } = "radio_button_unchecked";

    public int Level { get; set; }

    public int Order { get; set; }

    public bool DisplayOnMenu { get; set; } = true;

    public List<FunctionMenuItemDto> Children { get; set; } = new();
}
