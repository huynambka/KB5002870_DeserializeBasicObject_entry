using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "PrincipalInfo", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class PrincipalInfo
{
	[DataMember(IsRequired = true)]
	public IdentityInfo IdentityInfo { get; set; }

	[DataMember(IsRequired = true)]
	public string DisplayName { get; set; }

	[DataMember(IsRequired = false)]
	public PrincipalAttributes Attributes { get; set; }

	public PrincipalInfo()
	{
		IdentityInfo = new IdentityInfo();
		Attributes = new PrincipalAttributes();
		DisplayName = string.Empty;
	}
}
