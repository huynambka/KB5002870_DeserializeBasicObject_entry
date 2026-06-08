using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "9C6E38AD-BBFE-472E-A5CB-7F9DD9F60EE3", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class SPBingMapsInformation
{
	[ClientCallableProperty]
	public bool IsBlockedInCurrentRegion { get; set; }

	[ClientCallableProperty]
	public string Key { get; set; }
}
