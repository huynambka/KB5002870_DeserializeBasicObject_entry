using System;
using System.Workflow.Activities;
using System.Workflow.Runtime;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
public class PSWProjectEventArgs : ExternalDataEventArgs
{
	private Guid projectUid;

	public Guid ProjectUid => projectUid;

	public PSWProjectEventArgs(Guid workflowId, IPendingWork workHandler, object workItem, Guid projuid)
		: base(workflowId, workHandler, workItem)
	{
		projectUid = projuid;
	}
}
