using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.SharedClient;

[DataContract]
[Imported]
public sealed class Notification
{
	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string Message { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public string HelpLink { get; set; }

	[DataMember(EmitDefaultValue = false)]
	[IntrinsicProperty]
	[PreserveCase]
	public MessageSeverity Severity { get; set; }
}
