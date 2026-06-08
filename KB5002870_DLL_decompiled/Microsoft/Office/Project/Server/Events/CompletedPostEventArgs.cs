using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CompletedPostEventArgs : PostEventArgs
{
	public Guid ProjectUid { get; set; }

	public Guid WorkflowInstanceUid { get; set; }

	public Guid LastStageUid { get; set; }

	public int WorkflowCompletionStatus { get; set; }
}
