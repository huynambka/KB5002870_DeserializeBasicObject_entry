using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectTypeChangedPostEventArgs : PostEventArgs
{
	public Guid ProjectUid { get; set; }

	public Guid CurrentWorkflowInstanceUid { get; set; }

	public Guid CurrentEnterpriseProjectTypeUid { get; set; }

	public Guid PreviousEnterpriseProjectTypeUid { get; set; }
}
