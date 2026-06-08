using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "GetLinksOperationRequest", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class GetLinksRequest
{
	[DataMember(IsRequired = true)]
	public SharingOperationBaseRequest BaseRequest { get; set; }

	[DataMember(IsRequired = true)]
	public Document Document { get; set; }
}
