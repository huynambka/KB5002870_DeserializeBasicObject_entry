using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.SharedClient;

[DataContract]
[Imported]
public class SharedDataBaseInfo
{
	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string SessionId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string CacheId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string SelectCommand { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public ParameterValue[] ParameterValues { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string Restriction { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string Ordering { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool AllowEdits { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool AllowAdditions { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool AllowDeletions { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool DataEntry { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string[] FieldNames { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public FormatInfo[][] FormatInfos { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string InitialPage { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool FetchSchema { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool FetchKeyFields { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool FetchDisplayFields { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool DoNotPrefetchImages { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public string[] AutoSumFields { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public string[] AutoSumFunctions { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool Stateless { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public bool InsertRecordsUseImplicitIdField { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public string AppForOfficeId { get; set; }

	[DataMember(EmitDefaultValue = true)]
	[IntrinsicProperty]
	[PreserveCase]
	public bool NewImageStorage { get; set; }

	public SharedDataBaseInfo()
	{
		AllowEdits = true;
		AllowAdditions = true;
		AllowDeletions = true;
	}
}
