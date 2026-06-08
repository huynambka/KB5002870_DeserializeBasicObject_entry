using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Internal;

[ClientCallableType(ServerTypeId = "{9EC702EF-B2DC-47EC-8804-08469C89C938}", ScriptClientNamespace = "SP.Internal", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
internal class AppRenderInfo
{
	[ClientCallableProperty]
	public string PrimaryDeviceWidth { get; set; }

	[ClientCallableProperty]
	public string PrimaryDeviceHeight { get; set; }

	[ClientCallableProperty]
	public string BackgroundColor { get; set; }
}
