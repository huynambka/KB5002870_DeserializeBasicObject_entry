using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "PrincipalDetailsView", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public enum PrincipalDetailsView
{
	[EnumMember]
	Basic,
	[EnumMember]
	Full
}
