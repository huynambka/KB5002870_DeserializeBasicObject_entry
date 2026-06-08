using System.Runtime.Serialization;

namespace Microsoft.Vroom.Helpers;

[DataContract(Name = "IdentityProvider")]
public enum IdentityProvider
{
	[EnumMember]
	Invalid = -1,
	[EnumMember]
	LiveId,
	[EnumMember]
	OrgId,
	[EnumMember]
	MSADelegate,
	[EnumMember]
	ADAL
}
