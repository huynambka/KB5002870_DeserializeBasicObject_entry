using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "ShareDisallowedReason", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public enum ShareDisallowedReason
{
	[EnumMember]
	None,
	[EnumMember]
	UserNoAccessToShare,
	[EnumMember]
	UnshareableLocation,
	[EnumMember]
	UnsupportedLocation
}
