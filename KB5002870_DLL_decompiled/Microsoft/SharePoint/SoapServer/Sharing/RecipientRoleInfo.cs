using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "RecipientRoleInfo", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class RecipientRoleInfo
{
	[DataMember(IsRequired = true)]
	public IdentityInfo Recipient { get; set; }

	[DataMember(IsRequired = true)]
	public Role Role { get; set; }
}
