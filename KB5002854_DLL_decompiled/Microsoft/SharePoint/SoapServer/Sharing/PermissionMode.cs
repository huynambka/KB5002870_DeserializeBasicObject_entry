using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "PermissionMode", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public enum PermissionMode
{
	[EnumMember]
	Strict,
	[EnumMember]
	Additive
}
