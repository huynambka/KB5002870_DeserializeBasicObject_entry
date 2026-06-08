using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Discovery;

[ClientCallableType(ServerTypeId = "22125735-7C15-4A35-84B3-54680017EE73", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public enum ExportStatus
{
	NotStarted,
	Started,
	Complete,
	Failed
}
