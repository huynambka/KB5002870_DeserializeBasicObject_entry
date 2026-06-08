using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusUpdateApprovalsPostEventArgs : PostEventArgs
{
	private StatusApprovalDataSet _statusApprovals;

	public StatusApprovalDataSet StatusApprovals => _statusApprovals;

	public StatusUpdateApprovalsPostEventArgs()
	{
		_statusApprovals = null;
	}

	public StatusUpdateApprovalsPostEventArgs(StatusApprovalDataSet statusApprovals)
	{
		_statusApprovals = statusApprovals;
	}
}
