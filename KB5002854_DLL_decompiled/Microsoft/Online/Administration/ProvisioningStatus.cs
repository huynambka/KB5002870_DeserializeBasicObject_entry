using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "ProvisioningStatus", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal enum ProvisioningStatus
{
	[EnumMember]
	None,
	[EnumMember]
	Success,
	[EnumMember]
	Error,
	[EnumMember]
	PendingInput,
	[EnumMember]
	Disabled,
	[EnumMember]
	PendingActivation
}
