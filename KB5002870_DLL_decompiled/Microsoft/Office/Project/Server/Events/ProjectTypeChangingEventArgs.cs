using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectTypeChangingEventArgs : PreEventArgs
{
	public Guid ProjectUid { get; set; }

	public Guid CurrentWorkflowInstanceUid { get; set; }

	public Guid CurrentEnterpriseProjectTypeUid { get; set; }

	public Guid NewEnterpriseProjectTypeUid { get; set; }
}
