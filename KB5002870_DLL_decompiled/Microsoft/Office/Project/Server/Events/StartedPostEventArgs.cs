using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StartedPostEventArgs : PostEventArgs
{
	public Guid ProjectUid { get; set; }

	public Guid EnterpriseProjectTypeUid { get; set; }

	public Guid WorkflowInstanceUid { get; set; }
}
