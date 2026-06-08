using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class WorkflowRunningEventArgs : PreEventArgs
{
	private Guid _projectUid;

	private Guid _enterpriseProjectTypeUid;

	private Guid _workflowInstanceUid;

	public Guid ProjectUid => _projectUid;

	public Guid EnterpriseProjectTypeUid => _enterpriseProjectTypeUid;

	public Guid WorkflowInstanceUid => _workflowInstanceUid;

	protected WorkflowRunningEventArgs()
	{
	}

	public WorkflowRunningEventArgs(Guid projectUid, Guid enterpriseProjectTypeUid, Guid workflowInstanceUid)
	{
		_projectUid = projectUid;
		_enterpriseProjectTypeUid = enterpriseProjectTypeUid;
		_workflowInstanceUid = workflowInstanceUid;
	}
}
