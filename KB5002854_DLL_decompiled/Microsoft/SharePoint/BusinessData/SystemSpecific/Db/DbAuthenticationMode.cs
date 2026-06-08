using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db;

[DataContract(Name = "DbAuthenticationMode", Namespace = "Microsoft.SharePoint.BusinessData")]
public enum DbAuthenticationMode
{
	[EnumMember]
	PassThrough = 0,
	[EnumMember]
	RevertToSelf = 2,
	[EnumMember]
	RdbCredentials = 3,
	[EnumMember]
	WindowsCredentials = 4
}
