using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "PermissionInfo", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class PermissionInfo
{
	[DataMember(IsRequired = true)]
	public PrincipalInfo Principal { get; set; }

	[DataMember(IsRequired = true)]
	public Role CurrentRole { get; set; }

	[DataMember(IsRequired = true)]
	public Role MaxAllowedRole { get; set; }
}
