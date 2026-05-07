using System.Text.Json;
using DynamicPortal.TEST.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace DynamicPortal.TEST.Components.Pages.FakeFormDesigner;

public partial class FakeFormDesigner : ComponentBase, IDisposable
{
    [Parameter] public Guid Id { get; set; }
    private FakeFormTemplate? _templateRecord;
    private FormDefinition CurrentTemplate = new();
    private DynamicFormField? SelectedField;
    private bool _renderProperties = true;
    private DotNetObjectReference<FakeFormDesigner>? dotNetHelper;
    private string JsonEditorContent = "{}";
    
    // --- Rule Builder State ---
    private string? _editingRuleId;
    private string QuickRuleName = string.Empty;
    private string QuickRuleTrigger = "change";
    private string QuickRuleSourceFieldId = string.Empty;
    private string QuickRuleOperator = "eq";
    private string QuickRuleSourceValue = string.Empty;
    private string QuickRuleAction = "set_value";
    private string QuickRuleTargetFieldId = string.Empty;
    private string QuickRuleActionValue = string.Empty;

    private static readonly JsonSerializerOptions DesignerJsonOptions = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    protected override async Task OnInitializedAsync()
    {
        _templateRecord = await FakeFormService.GetByIdAsync(Id);
        if (_templateRecord != null && !string.IsNullOrWhiteSpace(_templateRecord.FormDefinitionJson))
        {
            try
            {
                var imported = JsonSerializer.Deserialize<FormDefinition>(_templateRecord.FormDefinitionJson, DesignerJsonOptions);
                if (imported != null) CurrentTemplate = imported;
            }
            catch { }
        }
        NormalizeCurrentTemplate();
        SyncTemplateToJson();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            dotNetHelper = DotNetObjectReference.Create(this);
            await JSRuntime.InvokeVoidAsync("dynamicFormDesigner.init", "grid-container", dotNetHelper);
            
            await ImportFakeTemplateToGrid();
        }
    }

    private void NormalizeCurrentTemplate()
    {
        CurrentTemplate.SchemaVersion = Math.Max(CurrentTemplate.SchemaVersion, FormDefinition.CurrentSchemaVersion);
        CurrentTemplate.Fields ??= new List<DynamicFormField>();
        CurrentTemplate.Rules ??= new List<DynamicFormRule>();
        if (string.IsNullOrWhiteSpace(CurrentTemplate.FormId))
        {
            CurrentTemplate.FormId = $"fake_form_{Id:N}";
        }

        foreach (var field in CurrentTemplate.Fields)
        {
            field.Validation ??= new FieldValidation();
            field.Layout ??= new FieldLayout { X = 0, Y = 0, W = 3, H = 2 };

            if (string.IsNullOrWhiteSpace(field.Id))
            {
                field.Id = $"field_{Guid.NewGuid():N}"[..8];
            }
            if (string.IsNullOrWhiteSpace(field.Label))
            {
                field.Label = field.Id;
            }
            if (field.Type == "combobox")
            {
                field.DataSource ??= new FieldDataSource { Type = "static", Options = new List<DataSourceOption>() };
                field.DataSource.Type = string.IsNullOrWhiteSpace(field.DataSource.Type) ? "static" : field.DataSource.Type;
                field.DataSource.Options ??= new List<DataSourceOption>();
                field.DataSource.DependsOn ??= new List<string>();
                field.DataSource.QueryMap ??= new Dictionary<string, string>();
            }
        }
    }

    private void SyncTemplateToJson()
    {
        JsonEditorContent = JsonSerializer.Serialize(CurrentTemplate, DesignerJsonOptions);
        StateHasChanged();
    }

    private async Task SaveToLocalStorage()
    {
        SyncTemplateToJson();
        if (_templateRecord != null)
        {
            _templateRecord.FormDefinitionJson = JsonEditorContent;
            await FakeFormService.UpdateAsync(_templateRecord);
            MessageService.Success("Đã lưu JSON thiết kế vào LocalStorage thành công.");
        }
    }

    private async Task ImportFakeTemplateToGrid()
    {
        if (CurrentTemplate.Fields == null || !CurrentTemplate.Fields.Any()) return;

        var layoutItems = CurrentTemplate.Fields.Where(f => f.Layout != null).Select(f => new
        {
            id = f.Id,
            type = f.Type,
            label = f.Label,
            x = f.Layout!.X,
            y = f.Layout!.Y,
            w = f.Layout!.W,
            h = f.Layout!.H
        }).ToList();
        
        await JSRuntime.InvokeVoidAsync("dynamicFormDesigner.loadLayout", "grid-container", layoutItems);
    }

    private async Task ImportFakeTemplate()
    {
        try
        {
            var imported = JsonSerializer.Deserialize<FormDefinition>(JsonEditorContent, DesignerJsonOptions);
            if (imported != null)
            {
                CurrentTemplate = imported;
                NormalizeCurrentTemplate();
                SyncTemplateToJson();
                
                await ImportFakeTemplateToGrid();
                MessageService.Success("Đã load JSON vào form thành công.");
            }
        }
        catch (Exception ex)
        {
            MessageService.Error($"Lỗi định dạng JSON: {ex.Message}");
        }
    }

    private void FormatJson()
    {
        try
        {
            var doc = JsonDocument.Parse(JsonEditorContent);
            JsonEditorContent = JsonSerializer.Serialize(doc.RootElement, DesignerJsonOptions);
            MessageService.Success("Đã format JSON.");
        }
        catch (Exception)
        {
            MessageService.Error("JSON không hợp lệ để format.");
        }
    }

    [JSInvokable]
    public void OnLayoutChanged(List<FieldLayoutData> layoutData)
    {
        foreach (var data in layoutData)
        {
            if (string.IsNullOrEmpty(data.Id)) continue;
            var field = CurrentTemplate.Fields?.FirstOrDefault(f => f.Id == data.Id);
            if (field != null)
            {
                field.Layout ??= new FieldLayout();
                field.Layout.X = data.X;
                field.Layout.Y = data.Y;
                field.Layout.W = data.W;
                field.Layout.H = data.H;
            }
        }
        SyncTemplateToJson();
    }

    [JSInvokable]
    public void OnItemsRemoved(List<string> removedIds)
    {
        if (removedIds == null || removedIds.Count == 0) return;
        CurrentTemplate.Fields?.RemoveAll(f => removedIds.Contains(f.Id));
        if (SelectedField != null && removedIds.Contains(SelectedField.Id))
        {
            SelectedField = null;
        }
        SyncTemplateToJson();
    }

    [JSInvokable]
    public List<DynamicFormField> OnItemsAdded(List<FieldLayoutData> addedData)
    {
        var addedFields = new List<DynamicFormField>();
        CurrentTemplate.Fields ??= new List<DynamicFormField>();

        foreach (var data in addedData)
        {
            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            var widgetType = string.IsNullOrEmpty(data.Type) ? "textbox" : data.Type;
            var newField = new DynamicFormField
            {
                Id = $"field_{timestamp}",
                Type = widgetType,
                Label = $"Label ({widgetType}) {timestamp.Substring(timestamp.Length - 4)}",
                Placeholder = "Nhập dữ liệu...",
                Validation = new FieldValidation(),
                Layout = new FieldLayout { X = data.X, Y = data.Y, W = data.W, H = data.H }
            };

            if (widgetType == "combobox")
            {
                newField.DataSource = new FieldDataSource
                {
                    Type = "static",
                    Options = new List<DataSourceOption> { new DataSourceOption { Value = "1", Text = "Option 1" } }
                };
            }
            if (widgetType == "checkbox")
            {
                newField.Placeholder = "Bật/Tắt";
                newField.DefaultValue = false;
            }
            if (widgetType == "file_upload")
            {
                newField.Placeholder = string.Empty;
                newField.FileUpload = new FieldFileUploadConfig();
            }

            CurrentTemplate.Fields.Add(newField);
            addedFields.Add(newField);
        }

        SyncTemplateToJson();
        return addedFields;
    }

    [JSInvokable]
    public async Task OnItemSelected(string id)
    {
        _renderProperties = false;
        SelectedField = null; 
        StateHasChanged();
        
        await Task.Delay(1); 
        
        var field = CurrentTemplate.Fields?.FirstOrDefault(f => f.Id == id);
        if (field != null)
        {
            field.Validation ??= new FieldValidation();
            if (field.Type == "file_upload")
            {
                field.FileUpload ??= new FieldFileUploadConfig();
            }
            if (field.Type == "combobox")
            {
                field.DataSource ??= new FieldDataSource();
            }
            if (field.Type == "child_table")
            {
                field.ChildTable ??= new ChildTableConfig();
                field.ChildTable.Columns ??= new List<ChildTableColumn>();
                field.ChildTable.Fields ??= new List<DynamicFormField>();
            }
            SelectedField = field;
        }
        
        _renderProperties = true;
        StateHasChanged();
    }

    // --- Property Handlers ---
    private async Task OnIdChanged(DynamicFormField field, string newId)
    {
        if (field == null) return;
        newId = (newId ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(newId)) return;

        if (CurrentTemplate.Fields!.Any(f => !ReferenceEquals(f, field) && f.Id == newId))
        {
            MessageService.Warning($"Mã trường '{newId}' đã tồn tại.");
            await InvokeAsync(StateHasChanged);
            return;
        }

        var oldId = field.Id;
        if (oldId == newId) return;

        field.Id = newId;
        await JSRuntime.InvokeVoidAsync("dynamicFormDesigner.updateFieldId", oldId, newId);
        SyncTemplateToJson();
    }

    private async Task OnLabelChanged(DynamicFormField field, string newLabel)
    {
        if (field == null) return;
        field.Label = newLabel;
        await JSRuntime.InvokeVoidAsync(
            "dynamicFormDesigner.updateFieldLabel",
            field.Id,
            newLabel,
            GetFieldTypeDisplayName(field.Type));
        SyncTemplateToJson();
    }

    private string GetSelectedDefaultValueText()
    {
        if (SelectedField?.DefaultValue == null) return string.Empty;
        return SelectedField.DefaultValue switch
        {
            JsonElement je when je.ValueKind == JsonValueKind.String => je.GetString() ?? string.Empty,
            JsonElement je when je.ValueKind == JsonValueKind.True => "true",
            JsonElement je when je.ValueKind == JsonValueKind.False => "false",
            JsonElement je => je.ToString(),
            bool b => b ? "true" : "false",
            _ => Convert.ToString(SelectedField.DefaultValue) ?? string.Empty
        };
    }

    private void OnSelectedDefaultValueChanged(string value)
    {
        OnDefaultValueChanged(SelectedField, value);
    }

    private void OnDefaultValueChanged(DynamicFormField field, string value)
    {
        if (field == null) return;
        field.DefaultValue = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        SyncTemplateToJson();
    }

    private double? GetSelectedNumberDefaultValue()
    {
        var text = GetSelectedDefaultValueText();
        if (double.TryParse(text, out double val)) return val;
        return null;
    }

    private DateTime? GetSelectedDateDefaultValue()
    {
        var text = GetSelectedDefaultValueText();
        if (DateTime.TryParse(text, out DateTime val)) return val;
        return null;
    }

    private bool GetSelectedCheckboxDefaultValue()
    {
        var text = GetSelectedDefaultValueText();
        return string.Equals(text, "true", StringComparison.OrdinalIgnoreCase) || text == "1";
    }

    private void OnSelectedCheckboxDefaultValueChanged(bool value)
    {
        OnCheckboxDefaultValueChanged(SelectedField, value);
    }

    private void OnCheckboxDefaultValueChanged(DynamicFormField field, bool value)
    {
        if (field == null) return;
        field.DefaultValue = value;
        SyncTemplateToJson();
    }

    private ChildTableConfig EnsureChildTableConfig(DynamicFormField field)
    {
        if (field == null) return new ChildTableConfig();
        field.ChildTable ??= new ChildTableConfig();
        field.ChildTable.Columns ??= new List<ChildTableColumn>();
        field.ChildTable.Fields ??= new List<DynamicFormField>();
        return field.ChildTable;
    }

    private string GetSelectedFieldTypeDisplayName() => GetFieldTypeDisplayName(SelectedField?.Type);

    private static string GetFieldTypeDisplayName(string? fieldType)
    {
        var type = (fieldType ?? string.Empty).Trim().ToLowerInvariant();
        return type switch
        {
            "textbox" => "textbox",
            "textarea" => "text area",
            "number" => "number",
            "datetime" => "datetime",
            "combobox" => "combobox",
            "checkbox" => "checkbox",
            "file_upload" => "file upload",
            "child_table" => "child table",
            _ => "unknown"
        };
    }

    private void AddOption(DynamicFormField field)
    {
        if (field?.DataSource != null)
        {
            field.DataSource.Options ??= new List<DataSourceOption>();
            field.DataSource.Options.Add(new DataSourceOption { Value = (field.DataSource.Options.Count + 1).ToString(), Text = $"Option {field.DataSource.Options.Count + 1}" });
            SyncTemplateToJson();
        }
    }

    private void RemoveOption(DynamicFormField field, int index)
    {
        if (field?.DataSource?.Options != null && index >= 0 && index < field.DataSource.Options.Count)
        {
            field.DataSource.Options.RemoveAt(index);
            SyncTemplateToJson();
        }
    }

    private string GetSelectedDataSourceType()
    {
        return SelectedField?.DataSource?.Type ?? "static";
    }

    private void OnSelectedDataSourceTypeChanged(ChangeEventArgs e)
    {
        if (SelectedField?.DataSource != null)
        {
            SelectedField.DataSource.Type = e.Value?.ToString() ?? "static";
            SyncTemplateToJson();
        }
    }

    private string GetSelectedDataSourceUrl()
    {
        return SelectedField?.DataSource?.Url ?? string.Empty;
    }

    private void OnSelectedDataSourceUrlChanged(string url)
    {
        if (SelectedField?.DataSource != null)
        {
            SelectedField.DataSource.Url = url;
            SyncTemplateToJson();
        }
    }

    private int GetSelectedComboboxDependencyCount()
    {
        var ds = SelectedField?.DataSource;
        if (ds == null) return 0;
        return Math.Max(ds.DependsOn?.Count ?? 0, ds.QueryMap?.Count ?? 0);
    }

    private string GetSelectedComboboxDependencyField(int index)
    {
        var list = SelectedField?.DataSource?.DependsOn;
        return list != null && index >= 0 && index < list.Count ? list[index] : string.Empty;
    }

    private string GetSelectedComboboxDependencyQueryParam(int index)
    {
        var field = GetSelectedComboboxDependencyField(index);
        if (string.IsNullOrEmpty(field)) return string.Empty;
        var dict = SelectedField?.DataSource?.QueryMap;
        return dict != null && dict.TryGetValue(field, out var qp) ? qp : field;
    }

    private void OnSelectedComboboxDependencyFieldChanged(int index, string value)
    {
        var ds = SelectedField?.DataSource;
        if (ds?.DependsOn == null) return;
        var list = ds.DependsOn;
        var oldField = index >= 0 && index < list.Count ? list[index] : string.Empty;
        var newField = (value ?? string.Empty).Trim();
        if (index >= 0 && index < list.Count)
        {
            list[index] = newField;
            if (ds.QueryMap != null)
            {
                if (!string.IsNullOrEmpty(oldField) && ds.QueryMap.ContainsKey(oldField))
                {
                    var param = ds.QueryMap[oldField];
                    ds.QueryMap.Remove(oldField);
                    if (!string.IsNullOrEmpty(newField)) ds.QueryMap[newField] = param;
                }
            }
        }
        SyncTemplateToJson();
    }

    private void OnSelectedComboboxDependencyQueryParamChanged(int index, string value)
    {
        var ds = SelectedField?.DataSource;
        var field = GetSelectedComboboxDependencyField(index);
        if (string.IsNullOrEmpty(field) || ds == null) return;
        ds.QueryMap ??= new Dictionary<string, string>();
        ds.QueryMap[field] = (value ?? string.Empty).Trim();
        SyncTemplateToJson();
    }

    private void RemoveSelectedComboboxDependencyRow(int index)
    {
        var ds = SelectedField?.DataSource;
        if (ds?.DependsOn == null || index < 0 || index >= ds.DependsOn.Count) return;
        var field = ds.DependsOn[index];
        ds.DependsOn.RemoveAt(index);
        if (!string.IsNullOrEmpty(field) && ds.QueryMap != null)
        {
            ds.QueryMap.Remove(field);
        }
        SyncTemplateToJson();
    }

    private void AddSelectedComboboxDependencyRow()
    {
        var ds = SelectedField?.DataSource;
        if (ds != null)
        {
            ds.DependsOn ??= new List<string>();
            ds.DependsOn.Add("");
            SyncTemplateToJson();
        }
    }

    // --- Child Table Property Handlers ---
    private ChildTableConfig EnsureSelectedChildTableConfig()
    {
        if (SelectedField == null) return new ChildTableConfig();
        SelectedField.ChildTable ??= new ChildTableConfig();
        SelectedField.ChildTable.Columns ??= new List<ChildTableColumn>();
        SelectedField.ChildTable.Fields ??= new List<DynamicFormField>();
        return SelectedField.ChildTable;
    }

    private string GetSelectedChildTablePopupTitle() => EnsureSelectedChildTableConfig().PopupTitle;
    private void OnSelectedChildTablePopupTitleChanged(string value) { EnsureSelectedChildTableConfig().PopupTitle = value; SyncTemplateToJson(); }

    private string GetSelectedChildTableAddButtonText() => EnsureSelectedChildTableConfig().AddButtonText;
    private void OnSelectedChildTableAddButtonTextChanged(string value) { EnsureSelectedChildTableConfig().AddButtonText = value; SyncTemplateToJson(); }

    private int GetSelectedChildTableMinRows() => EnsureSelectedChildTableConfig().MinRows;
    private void OnSelectedChildTableMinRowsChanged(int value) { EnsureSelectedChildTableConfig().MinRows = value; SyncTemplateToJson(); }

    private int GetSelectedChildTableMaxRowsInput() => EnsureSelectedChildTableConfig().MaxRows ?? 0;
    private void OnSelectedChildTableMaxRowsChanged(int value) { EnsureSelectedChildTableConfig().MaxRows = value <= 0 ? null : value; SyncTemplateToJson(); }

    private bool GetSelectedChildTableAllowAdd() => EnsureSelectedChildTableConfig().AllowAdd;
    private void OnSelectedChildTableAllowAddChanged(bool value) { EnsureSelectedChildTableConfig().AllowAdd = value; SyncTemplateToJson(); }

    private bool GetSelectedChildTableAllowEdit() => EnsureSelectedChildTableConfig().AllowEdit;
    private void OnSelectedChildTableAllowEditChanged(bool value) { EnsureSelectedChildTableConfig().AllowEdit = value; SyncTemplateToJson(); }

    private bool GetSelectedChildTableAllowDelete() => EnsureSelectedChildTableConfig().AllowDelete;
    private void OnSelectedChildTableAllowDeleteChanged(bool value) { EnsureSelectedChildTableConfig().AllowDelete = value; SyncTemplateToJson(); }

    private int GetSelectedChildTableFieldCount() => EnsureSelectedChildTableConfig().Fields.Count;

    private DynamicFormField? GetSelectedChildTableField(int index)
    {
        var fields = EnsureSelectedChildTableConfig().Fields;
        return (index >= 0 && index < fields.Count) ? fields[index] : null;
    }

    private string GetSelectedChildTableFieldId(int index) => GetSelectedChildTableField(index)?.Id ?? string.Empty;
    private void OnSelectedChildTableFieldIdChanged(int index, string value)
    {
        var field = GetSelectedChildTableField(index);
        if (field != null) { field.Id = value; SyncSelectedChildTableColumns(); SyncTemplateToJson(); }
    }

    private string GetSelectedChildTableFieldLabel(int index) => GetSelectedChildTableField(index)?.Label ?? string.Empty;
    private void OnSelectedChildTableFieldLabelChanged(int index, string value)
    {
        var field = GetSelectedChildTableField(index);
        if (field != null) { field.Label = value; SyncSelectedChildTableColumns(); SyncTemplateToJson(); }
    }

    private string GetSelectedChildTableFieldType(int index) => GetSelectedChildTableField(index)?.Type ?? "textbox";
    private void OnSelectedChildTableFieldTypeChanged(int index, string? value)
    {
        var field = GetSelectedChildTableField(index);
        if (field != null) { field.Type = value ?? "textbox"; SyncTemplateToJson(); }
    }

    private void AddSelectedChildTableField()
    {
        var config = EnsureSelectedChildTableConfig();
        config.Fields.Add(new DynamicFormField { Id = $"col_{config.Fields.Count + 1}", Type = "textbox", Label = $"Cột {config.Fields.Count + 1}" });
        SyncSelectedChildTableColumns();
        SyncTemplateToJson();
    }

    private void RemoveSelectedChildTableField(int index)
    {
        var config = EnsureSelectedChildTableConfig();
        if (index >= 0 && index < config.Fields.Count)
        {
            config.Fields.RemoveAt(index);
            SyncSelectedChildTableColumns();
            SyncTemplateToJson();
        }
    }

    private void SyncSelectedChildTableColumns()
    {
        var config = EnsureSelectedChildTableConfig();
        config.Columns = config.Fields.Select(f => new ChildTableColumn { FieldId = f.Id, Header = f.Label }).ToList();
    }

    // --- Rule Builder Logic ---
    private void EditRule(DynamicFormRule rule)
    {
        _editingRuleId = rule.Id;
        QuickRuleName = rule.Name;
        QuickRuleTrigger = rule.Trigger;

        var condition = rule.When?.All?.FirstOrDefault();
        if (condition != null)
        {
            QuickRuleSourceFieldId = condition.Field;
            QuickRuleOperator = condition.Op;
            QuickRuleSourceValue = condition.Value?.ToString() ?? "";
        }

        var action = rule.Then?.FirstOrDefault();
        if (action != null)
        {
            QuickRuleTargetFieldId = action.Field;
            QuickRuleAction = action.Action;
            QuickRuleActionValue = action.Value?.ToString() ?? "";
        }
    }

    private void CancelEditRule()
    {
        _editingRuleId = null;
        QuickRuleName = string.Empty;
        QuickRuleSourceValue = string.Empty;
        QuickRuleActionValue = string.Empty;
        QuickRuleSourceFieldId = string.Empty;
        QuickRuleTargetFieldId = string.Empty;
    }

    private void AddQuickRule()
    {
        if (string.IsNullOrWhiteSpace(QuickRuleSourceFieldId) || string.IsNullOrWhiteSpace(QuickRuleTargetFieldId))
        {
            MessageService.Warning("Vui lòng chọn trường nguồn và trường đích.");
            return;
        }

        CurrentTemplate.Rules ??= new List<DynamicFormRule>();
        
        var ruleName = string.IsNullOrWhiteSpace(QuickRuleName) ? $"Rule_{QuickRuleSourceFieldId}_{QuickRuleAction}" : QuickRuleName;

        if (!string.IsNullOrEmpty(_editingRuleId))
        {
            // Sửa Rule hiện tại
            var existingRule = CurrentTemplate.Rules.FirstOrDefault(r => r.Id == _editingRuleId);
            if (existingRule != null)
            {
                existingRule.Name = ruleName;
                existingRule.Trigger = QuickRuleTrigger;
                existingRule.When = new RuleConditionGroup
                {
                    All = new List<RuleCondition>
                    {
                        new RuleCondition { Field = QuickRuleSourceFieldId, Op = QuickRuleOperator, Value = QuickRuleSourceValue }
                    }
                };
                existingRule.Then = new List<RuleAction>
                {
                    new RuleAction { Field = QuickRuleTargetFieldId, Action = QuickRuleAction, Value = QuickRuleActionValue }
                };
                MessageService.Success("Đã cập nhật ràng buộc.");
            }
        }
        else
        {
            // Thêm Rule mới
            var newRule = new DynamicFormRule
            {
                Id = Guid.NewGuid().ToString("N"),
                Name = ruleName,
                Trigger = QuickRuleTrigger,
                When = new RuleConditionGroup
                {
                    All = new List<RuleCondition>
                    {
                        new RuleCondition { Field = QuickRuleSourceFieldId, Op = QuickRuleOperator, Value = QuickRuleSourceValue }
                    }
                },
                Then = new List<RuleAction>
                {
                    new RuleAction { Field = QuickRuleTargetFieldId, Action = QuickRuleAction, Value = QuickRuleActionValue }
                }
            };
            CurrentTemplate.Rules.Add(newRule);
            MessageService.Success("Đã thêm ràng buộc mới.");
        }

        SyncTemplateToJson();
        CancelEditRule();
    }

    public void Dispose()
    {
        dotNetHelper?.Dispose();
    }
}
