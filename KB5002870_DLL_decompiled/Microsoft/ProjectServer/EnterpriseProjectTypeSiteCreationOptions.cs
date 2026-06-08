using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "6b1ea351-da95-4f56-a6dd-370b107bfc3e")]
public enum EnterpriseProjectTypeSiteCreationOptions
{
	NotSpecified,
	AskOnPublish,
	CreateOnFirstPublish,
	None
}
