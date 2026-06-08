using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "SetLinksOperationRequest", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class SetLinksRequest
{
	[DataMember(IsRequired = true)]
	public SharingOperationBaseRequest BaseRequest { get; set; }

	[DataMember(IsRequired = true)]
	public Document Document { get; set; }

	[DataMember(IsRequired = true)]
	public SetLinkAction TokenizedViewLinkAction { get; set; }

	[DataMember(IsRequired = true)]
	public SetLinkAction TokenizedEditLinkAction { get; set; }
}
