using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "SetLinksOperationResponse", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class SetLinksResponse
{
	[DataMember(IsRequired = true)]
	public SetLinkAction TokenizedViewLinkAction { get; set; }

	[DataMember(IsRequired = true)]
	public string TokenizedViewLink { get; set; }

	[DataMember(IsRequired = true)]
	public SetLinkAction TokenizedEditLinkAction { get; set; }

	[DataMember(IsRequired = true)]
	public string TokenizedEditLink { get; set; }
}
