using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType]
public enum SPWOPIFrameAction
{
	View,
	Edit,
	MobileView,
	InteractivePreview,
	Syndicate,
	LegacyWebService
}
