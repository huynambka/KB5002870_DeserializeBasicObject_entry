using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "Role", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public enum Role
{
	[EnumMember]
	None,
	[EnumMember]
	View,
	[EnumMember]
	Edit,
	[EnumMember]
	Owner
}
