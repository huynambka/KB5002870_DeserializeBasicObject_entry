using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "GetHostSharingCapabilitiesOperationResponse", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class GetHostSharingCapabilitiesResponse
{
	[DataMember(IsRequired = true)]
	public HostSharingCapabilities HostSharingCapabilities { get; set; }
}
