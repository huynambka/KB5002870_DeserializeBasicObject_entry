using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.SharedClient;

[DataContract]
[Imported]
public class ExternalDataContext
{
	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string SourceUrl { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string EntityName { get; set; }
}
