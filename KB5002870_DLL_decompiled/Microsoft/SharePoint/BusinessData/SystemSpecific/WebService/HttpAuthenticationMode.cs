using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;

[DataContract(Name = "HttpAuthenticationMode", Namespace = "Microsoft.SharePoint.BusinessData")]
public enum HttpAuthenticationMode
{
	[EnumMember]
	PassThrough = 0,
	[EnumMember]
	RevertToSelf = 2,
	[EnumMember]
	Credentials = 3,
	[EnumMember]
	WindowsCredentials = 4
}
