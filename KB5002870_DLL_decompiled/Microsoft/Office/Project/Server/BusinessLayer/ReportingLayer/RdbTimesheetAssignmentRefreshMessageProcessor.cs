using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingTimesheetAssignmentsRefresh, QueueConstants.QueueID.TimesheetQ)]
internal class RdbTimesheetAssignmentRefreshMessageProcessor : RdbBulkDataSyncMessageProcessor
{
	public RdbTimesheetAssignmentRefreshMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	protected override bool GetMessage(object msgBody, out ReportRdbBulkSyncMessage msg)
	{
		if (base.GetMessage(msgBody, out msg))
		{
			if (msg.ActionsList.Length != 1)
			{
				m_context.Error.AddGeneralErrorTag(1647932022u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingRdbBulkDataSyncMessageFailed, $"Too many commands. The message accepts only one command: {ExistingActions.TimesheetAssignmentSync}");
				return false;
			}
			if (msg.ActionsList[0] != ExistingActions.TimesheetAssignmentSync)
			{
				m_context.Error.AddGeneralErrorTag(1647932023u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingRdbBulkDataSyncMessageFailed, $"Invalid command. The only accepted command is: {ExistingActions.TimesheetAssignmentSync}");
				return false;
			}
		}
		return msg != null;
	}
}
