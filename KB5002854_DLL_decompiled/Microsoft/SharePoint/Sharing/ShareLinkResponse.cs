using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "E8A89A08-8B8B-4216-8E8A-BA21911CCD85", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class ShareLinkResponse
{
	[ClientCallableProperty(Name = "sharingLinkInfo", SetProperty = false)]
	public SharingLinkInfo SharingLinkInfo { get; set; }
}
