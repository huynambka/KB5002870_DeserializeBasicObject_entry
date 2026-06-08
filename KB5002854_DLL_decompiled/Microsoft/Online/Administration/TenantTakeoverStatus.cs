using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "TenantTakeoverStatus", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal enum TenantTakeoverStatus
{
	[EnumMember]
	None,
	[EnumMember]
	Scheduled,
	[EnumMember]
	InProgress,
	[EnumMember]
	Complete,
	[EnumMember]
	Failed
}
