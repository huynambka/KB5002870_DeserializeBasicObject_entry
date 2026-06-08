using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public enum FederationAuthType
{
	[EnumMember]
	Anonymous = 0,
	[EnumMember]
	LocalNTAuth = 1,
	[EnumMember]
	SingleAccountBasicAuth = 2,
	[EnumMember]
	SingleAccountFormsAuthentication = 3,
	[EnumMember]
	SingleAccountCookie = 4,
	[EnumMember]
	ApplicationPoolIdentity = 5,
	[EnumMember]
	Kerberos = 7,
	[EnumMember]
	PerUserFormsAuthentication = 8,
	[EnumMember]
	PerUserCookie = 9,
	[EnumMember]
	SSO = 10,
	[EnumMember]
	SingleAccountNTLM = 11,
	[EnumMember]
	PerUserNTLM = 12,
	[EnumMember]
	SingleAccountDigest = 13,
	[EnumMember]
	PerUserDigest = 14,
	[EnumMember]
	PerUserBasicAuth = 15,
	[EnumMember]
	Custom = 16,
	[EnumMember]
	PerUserCustom = 17
}
