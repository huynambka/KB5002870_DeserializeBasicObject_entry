using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "GetUserSharingAttributesOperationRequest", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class GetUserSharingAttributesRequest
{
	[DataMember(IsRequired = true)]
	public SharingOperationBaseRequest BaseRequest { get; set; }

	[DataMember(IsRequired = true)]
	public Document Document { get; set; }
}
