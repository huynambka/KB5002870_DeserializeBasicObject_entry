using System.Runtime.Serialization;
using Microsoft.Office.Access.Server.Data;

namespace Microsoft.Office.Access.Server.UI;

[DataContract]
public class FieldSchema
{
	[DataMember(EmitDefaultValue = false)]
	public string ColumnName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DataType { get; set; }

	[DataMember(EmitDefaultValue = true)]
	public string DefaultValue { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool IsKey { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool Required { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool ReadOnly { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int MaxLength { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public Expression DefaultExpression { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ValidationScript { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ValidationMessage { get; set; }

	[DataMember(EmitDefaultValue = true)]
	public int KeyIndex { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SourceObject { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int[] DependentFields { get; set; }

	internal int InternalIndex { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool AllowMultipleValues { get; set; }

	internal FieldSchema(SchemaField field, int index, IFormXmlParser parser)
	{
		Init(field, parser);
		InternalIndex = index;
	}

	internal void Init(SchemaField field, IFormXmlParser parser)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		ColumnName = field.DisplayName;
		DataType = ((object)(((int)field.Type == 17) ? field.CalculatedOutputType : field.Type)).ToString();
		DefaultValue = field.DefaultValue;
		if (!string.IsNullOrEmpty(field.DefaultExpression) && parser != null)
		{
			DefaultExpression = parser.ParseExpression(field.DefaultExpression);
		}
		IsKey = field.IsKey;
		Required = field.Required;
		ReadOnly = !field.Updatable;
		MaxLength = field.MaxLength;
		ValidationScript = field.ValidationEcmaScript;
		ValidationMessage = field.ValidationMessage;
		KeyIndex = -1;
		SourceObject = field.ListName;
		AllowMultipleValues = field.AllowMultipleValues;
	}
}
