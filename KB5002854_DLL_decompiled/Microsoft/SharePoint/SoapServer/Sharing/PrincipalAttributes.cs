using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "PrincipalAttributes", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class PrincipalAttributes
{
	[DataMember(IsRequired = true)]
	public PictureInfo Picture { get; set; }

	[DataMember(IsRequired = true)]
	public string ProfileUrl { get; set; }
}
