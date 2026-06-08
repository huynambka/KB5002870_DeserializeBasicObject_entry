using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration;

[ClientCallableType(Name = "AppInstanceErrorSource", ServerTypeId = "{6A9108C5-4387-45C6-916A-37531883CA00}", ScriptClientNamespace = "SP", ManagedClientNamespace = "Microsoft.SharePoint.Client")]
public enum SPAppInstanceErrorSource
{
	Common,
	AppWeb,
	ParentWeb,
	RemoteWebSite,
	Database,
	OfficeExtension,
	EventCallouts,
	Finalization
}
