using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "ShareServerType", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public enum ShareServerType
{
	[EnumMember]
	Generic,
	[EnumMember]
	SharePointTeamSite,
	[EnumMember]
	SharePointMySite,
	[EnumMember]
	SkyDrive,
	[EnumMember]
	WindowsLiveGroup
}
