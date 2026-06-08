using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

[ClientCallableType(ServerTypeId = "1a0efe01-6edd-4480-8bbe-bac697780481", Name = "StatusUpdateType")]
public enum StatusUpdateType
{
	Update,
	Decline,
	CreateTask,
	Delegate,
	CreateAssignment,
	TeamDelegate,
	DeleteTask,
	DeleteAssignment
}
