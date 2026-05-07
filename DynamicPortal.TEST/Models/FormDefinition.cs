using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DynamicPortal.TEST.Models
{
    public class FormDefinition
    {
        public const int CurrentSchemaVersion = 2;

        [JsonPropertyName("schema_version")]
        public int SchemaVersion { get; set; } = CurrentSchemaVersion;

        [JsonPropertyName("form_id")]
        public string FormId { get; set; } = string.Empty;

        [JsonPropertyName("fields")]
        public List<DynamicFormField> Fields { get; set; } = new List<DynamicFormField>();

        [JsonPropertyName("rules")]
        public List<DynamicFormRule> Rules { get; set; } = new List<DynamicFormRule>();
    }

    public class DynamicFormField
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty; // textbox, number, datetime, combobox, textarea, checkbox, file_upload, child_table

        [JsonPropertyName("label")]
        public string Label { get; set; } = string.Empty;

        [JsonPropertyName("placeholder")]
        public string Placeholder { get; set; } = string.Empty;

        [JsonPropertyName("default_value")]
        public object? DefaultValue { get; set; }

        [JsonPropertyName("is_readonly")]
        public bool IsReadonly { get; set; }

        [JsonPropertyName("is_disabled")]
        public bool IsDisabled { get; set; }

        [JsonPropertyName("format")]
        public string Format { get; set; } = string.Empty; // e.g., "N0", "yyyy-MM-dd"

        [JsonPropertyName("validation")]
        public FieldValidation? Validation { get; set; }

        [JsonPropertyName("layout")]
        public FieldLayout? Layout { get; set; }

        [JsonPropertyName("data_source")]
        public FieldDataSource? DataSource { get; set; }

        /// <summary>
        /// Cấu hình riêng cho field kiểu file_upload
        /// </summary>
        [JsonPropertyName("file_upload")]
        public FieldFileUploadConfig? FileUpload { get; set; }

        [JsonPropertyName("child_table")]
        public ChildTableConfig? ChildTable { get; set; }
    }

    public class ChildTableConfig
    {
        [JsonPropertyName("columns")]
        public List<ChildTableColumn> Columns { get; set; } = new List<ChildTableColumn>();

        [JsonPropertyName("fields")]
        public List<DynamicFormField> Fields { get; set; } = new List<DynamicFormField>();

        [JsonPropertyName("min_rows")]
        public int MinRows { get; set; }

        [JsonPropertyName("max_rows")]
        public int? MaxRows { get; set; }

        [JsonPropertyName("allow_add")]
        public bool AllowAdd { get; set; } = true;

        [JsonPropertyName("allow_edit")]
        public bool AllowEdit { get; set; } = true;

        [JsonPropertyName("allow_delete")]
        public bool AllowDelete { get; set; } = true;

        [JsonPropertyName("add_button_text")]
        public string AddButtonText { get; set; } = "Them dong";

        [JsonPropertyName("popup_title")]
        public string PopupTitle { get; set; } = "Nhap du lieu";
    }

    public class ChildTableColumn
    {
        [JsonPropertyName("field_id")]
        public string FieldId { get; set; } = string.Empty;

        [JsonPropertyName("header")]
        public string Header { get; set; } = string.Empty;
    }

    /// <summary>
    /// Cấu hình cho field kiểu file_upload: định dạng chấp nhận, kích thước, số lượng file
    /// </summary>
    public class FieldFileUploadConfig
    {
        /// <summary>Các extension cho phép, ví dụ: ".pdf,.xlsx,.xls"</summary>
        [JsonPropertyName("accept")]
        public string Accept { get; set; } = ".pdf,.xlsx,.xls";

        /// <summary>Dung lượng tối đa mỗi file (MB)</summary>
        [JsonPropertyName("max_size_mb")]
        public int MaxSizeMb { get; set; } = 10;

        /// <summary>Số file tối đa được phép đính kèm</summary>
        [JsonPropertyName("max_files")]
        public int MaxFiles { get; set; } = 1;
    }

    /// <summary>
    /// Thông tin một file đã upload, được lưu trong FormSubmission.Payload (JSONB)
    /// dưới dạng array cho field_id tương ứng.
    /// </summary>
    public class FormAttachmentInfo
    {
        [JsonPropertyName("field_id")]
        public string FieldId { get; set; } = string.Empty;

        [JsonPropertyName("file_name")]
        public string FileName { get; set; } = string.Empty;

        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;

        [JsonPropertyName("size_bytes")]
        public long SizeBytes { get; set; }

        [JsonPropertyName("content_type")]
        public string ContentType { get; set; } = string.Empty;
    }

    public class FieldValidation
    {
        [JsonPropertyName("is_required")]
        public bool IsRequired { get; set; }

        [JsonPropertyName("max_length")]
        public int? MaxLength { get; set; }

        [JsonPropertyName("regex_pattern")]
        public string RegexPattern { get; set; } = string.Empty;

        [JsonPropertyName("min")]
        public double? Min { get; set; }

        [JsonPropertyName("max")]
        public double? Max { get; set; }

        [JsonPropertyName("min_date")]
        public string MinDate { get; set; } = string.Empty;

        [JsonPropertyName("max_date")]
        public string MaxDate { get; set; } = string.Empty;
    }

    public class FieldLayout
    {
        [JsonPropertyName("x")]
        public int X { get; set; }

        [JsonPropertyName("y")]
        public int Y { get; set; }

        [JsonPropertyName("w")]
        public int W { get; set; }

        [JsonPropertyName("h")]
        public int H { get; set; }
    }

    public class FieldDataSource
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty; // "static" or "api"

        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;

        [JsonPropertyName("depends_on")]
        public List<string> DependsOn { get; set; } = new List<string>();

        [JsonPropertyName("query_map")]
        public Dictionary<string, string> QueryMap { get; set; } = new Dictionary<string, string>();

        [JsonPropertyName("default_by_parent")]
        public List<DependentDefaultValue> DefaultByParent { get; set; } = new List<DependentDefaultValue>();

        [JsonPropertyName("options")]
        public List<DataSourceOption> Options { get; set; } = new List<DataSourceOption>();
    }

    public class DependentDefaultValue
    {
        [JsonPropertyName("when_field")]
        public string WhenField { get; set; } = string.Empty;

        [JsonPropertyName("when_value")]
        public string WhenValue { get; set; } = string.Empty;

        [JsonPropertyName("value")]
        public object? Value { get; set; }
    }

    public class DataSourceOption
    {
        [JsonPropertyName("value")]
        public string Value { get; set; } = string.Empty;

        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;

        [JsonPropertyName("parent_value")]
        public string ParentValue { get; set; } = string.Empty;

        [JsonPropertyName("parent_values")]
        public List<string> ParentValues { get; set; } = new List<string>();

        [JsonPropertyName("depends_on_values")]
        public Dictionary<string, string> DependsOnValues { get; set; } = new Dictionary<string, string>();
    }

    public class DynamicFormRule
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("trigger")]
        public string Trigger { get; set; } = "submit"; // submit | change

        [JsonPropertyName("when")]
        public RuleConditionGroup? When { get; set; }

        [JsonPropertyName("then")]
        public List<RuleAction> Then { get; set; } = new List<RuleAction>();
    }

    public class RuleConditionGroup
    {
        [JsonPropertyName("all")]
        public List<RuleCondition> All { get; set; } = new List<RuleCondition>();

        [JsonPropertyName("any")]
        public List<RuleCondition> Any { get; set; } = new List<RuleCondition>();
    }

    public class RuleCondition
    {
        [JsonPropertyName("field")]
        public string Field { get; set; } = string.Empty;

        [JsonPropertyName("op")]
        public string Op { get; set; } = "eq"; // eq | ne | in | ...

        [JsonPropertyName("value")]
        public object? Value { get; set; }

        [JsonPropertyName("values")]
        public List<object> Values { get; set; } = new List<object>();
    }

    public class RuleAction
    {
        [JsonPropertyName("action")]
        public string Action { get; set; } = string.Empty; // set_value | clear_value | require_equals | ...

        [JsonPropertyName("field")]
        public string Field { get; set; } = string.Empty;

        [JsonPropertyName("value")]
        public object? Value { get; set; }

        [JsonPropertyName("options")]
        public List<DataSourceOption> Options { get; set; } = new List<DataSourceOption>();

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;
    }
}


    public class FieldLayoutData
    {
        public string Id { get; set; } = string.Empty;
        public string? Type { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int W { get; set; }
        public int H { get; set; }
    }
