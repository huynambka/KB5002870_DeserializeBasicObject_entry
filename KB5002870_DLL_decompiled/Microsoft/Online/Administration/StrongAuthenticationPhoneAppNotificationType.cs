using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "StrongAuthenticationPhoneAppNotificationType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal enum StrongAuthenticationPhoneAppNotificationType
{
	[EnumMember]
	Unspecified,
	[EnumMember]
	Invalid,
	[EnumMember]
	APNS,
	[EnumMember]
	C2DM,
	[EnumMember]
	GCM,
	[EnumMember]
	MPNS,
	[EnumMember]
	BPS
}
