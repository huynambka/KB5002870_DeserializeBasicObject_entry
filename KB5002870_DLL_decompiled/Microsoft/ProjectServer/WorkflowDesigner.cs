using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "0A351619-CD71-45A7-A308-5B899D34E8CE")]
public class WorkflowDesigner : PJClientCallable
{
	internal const string UrlSegment = "WorkflowDesigner";

	internal const string UrlPath = "ProjectServer/WorkflowDesigner";

	internal static WorkflowDesigner Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new WorkflowDesigner()).Value;

	[ClientCallableProperty]
	public WorkflowDesignerFieldCollection Fields => WorkflowDesignerFieldCollection.Instance;

	private WorkflowDesigner()
	{
	}
}
