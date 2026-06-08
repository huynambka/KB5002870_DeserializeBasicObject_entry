using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

public class TaskManagement
{
	[ClientCallableType(ServerTypeId = "d4b90ffa-3cbd-e411-80d1-00155d103a03", Name = "StatusApprovalType")]
	public enum StatusApprovalType
	{
		None,
		Accepted,
		Rejected
	}
}
