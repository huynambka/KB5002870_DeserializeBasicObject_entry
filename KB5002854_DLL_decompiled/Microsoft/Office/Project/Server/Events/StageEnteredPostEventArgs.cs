using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StageEnteredPostEventArgs : PostEventArgs
{
	public Guid ProjectUid { get; set; }

	public Guid WorkflowInstanceUid { get; set; }

	public Guid PreviousStageUid { get; set; }

	public Guid CurrentStageUid { get; set; }
}
