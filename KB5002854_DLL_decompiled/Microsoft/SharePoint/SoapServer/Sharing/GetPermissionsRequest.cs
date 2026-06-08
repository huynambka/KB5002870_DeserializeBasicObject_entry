using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "GetPermissionsOperationRequest", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class GetPermissionsRequest
{
	[DataMember(IsRequired = true)]
	public SharingOperationBaseRequest BaseRequest { get; set; }

	[DataMember(IsRequired = true)]
	public Document Document { get; set; }

	[DataMember(IsRequired = true)]
	public PrincipalDetailsView PrincipalDetailsView { get; set; }
}
