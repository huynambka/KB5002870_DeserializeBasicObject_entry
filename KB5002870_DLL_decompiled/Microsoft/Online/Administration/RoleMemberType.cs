using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "RoleMemberType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal enum RoleMemberType
{
	[EnumMember]
	User,
	[EnumMember]
	Group,
	[EnumMember]
	ServicePrincipal,
	[EnumMember]
	Other
}
