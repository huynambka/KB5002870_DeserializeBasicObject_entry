using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "740d023d-5367-465a-8eda-4cf038099af2")]
public enum AnonymousLinkType
{
	None,
	View,
	Edit
}
