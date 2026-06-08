using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class StatusUpdateApprovalsPreEventArgs : PreEventArgs
{
	private StatusApprovalDataSet _statusApprovals;

	public StatusApprovalDataSet StatusApprovals => _statusApprovals;

	public StatusUpdateApprovalsPreEventArgs()
	{
		_statusApprovals = null;
	}

	public StatusUpdateApprovalsPreEventArgs(StatusApprovalDataSet statusApprovals)
	{
		_statusApprovals = statusApprovals;
	}
}
