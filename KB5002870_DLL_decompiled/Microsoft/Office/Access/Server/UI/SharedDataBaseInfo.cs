using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Server.UI;

[DataContract]
public class SharedDataBaseInfo
{
	[DataMember(EmitDefaultValue = false)]
	public string SessionId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SelectCommand { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public ParameterValue[] ParameterValues { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OriginalCommand { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string[] AggregateExpressions { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public FormatInfo[][] AggregateFormatInfos { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Restriction { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Ordering { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool AllowEdits { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool AllowAdditions { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool AllowDeletions { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool DataEntry { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string[] FieldNames { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public FormatInfo[][] FormatInfos { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool DataLevelFormat { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public bool ShowHeaders { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string InitialPage { get; set; }

	public SharedDataBaseInfo()
	{
		AllowEdits = true;
		AllowAdditions = true;
		AllowDeletions = true;
	}
}
