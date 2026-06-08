using System.ServiceModel;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[ServiceContract(Name = "DocumentSharing", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public interface IDocumentSharing
{
	[FaultContract(typeof(SharingServerError))]
	[OperationContract(Name = "GetHostSharingCapabilities")]
	GetHostSharingCapabilitiesResponse GetHostSharingCapabilities(GetHostSharingCapabilitiesRequest getHostSharingCapabilitiesRequest);

	[FaultContract(typeof(SharingServerError))]
	[OperationContract(Name = "GetUserSharingAttributes")]
	GetUserSharingAttributesResponse GetUserSharingAttributes(GetUserSharingAttributesRequest getUserSharingAttributesRequest);

	[FaultContract(typeof(SharingServerError))]
	[OperationContract(Name = "GetPermissions")]
	GetPermissionsResponse GetPermissions(GetPermissionsRequest getPermissionsRequest);

	[FaultContract(typeof(SharingServerError))]
	[OperationContract(Name = "SetPermissions")]
	SetPermissionsResponse SetPermissions(SetPermissionsRequest setPermissionsRequest);

	[FaultContract(typeof(SharingServerError))]
	[OperationContract(Name = "GetLinks")]
	GetLinksResponse GetLinks(GetLinksRequest getLinksRequest);

	[FaultContract(typeof(SharingServerError))]
	[OperationContract(Name = "SetLinks")]
	SetLinksResponse SetLinks(SetLinksRequest setLinksRequest);

	[FaultContract(typeof(SharingServerError))]
	[OperationContract(Name = "GetVersions")]
	string[] GetVersions();
}
