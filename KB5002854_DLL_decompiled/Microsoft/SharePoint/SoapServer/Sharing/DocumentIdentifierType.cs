using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "DocumentIdentifierType", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public enum DocumentIdentifierType
{
	[EnumMember]
	ResourceId,
	[EnumMember]
	DavUrl,
	[EnumMember]
	WebUrl
}
