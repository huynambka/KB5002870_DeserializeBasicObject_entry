using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "AddressType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal enum AddressType
{
	[EnumMember]
	Reply,
	[EnumMember]
	Realm,
	[EnumMember]
	Error,
	[EnumMember]
	Other,
	[EnumMember]
	SamlMetadata,
	[EnumMember]
	SamlLogout
}
