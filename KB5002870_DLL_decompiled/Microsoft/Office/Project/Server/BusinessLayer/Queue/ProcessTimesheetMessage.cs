using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.TimeSheets;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.TimeSheetUpdateResourceNonWorkingTime, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.TimesheetDelete, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.TimesheetLineApproval, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.TimesheetMessage, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.TimesheetRecall, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.TimesheetReview, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.TimesheetSubmit, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.TimesheetUpdate, QueueConstants.QueueID.TimesheetQ)]
internal class ProcessTimesheetMessage : ProcessMessageBase
{
	private IPlatformContext _context;

	public ProcessTimesheetMessage(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		try
		{
			if (messageGroup.MessageType == QueueConstants.QueueMsgType.TimeSheetUpdateResourceNonWorkingTime && msg.MessageBody is PendingNonWorkingTimeUpdate pendingNonWorkingTime)
			{
				flag = TimeSheetNonWorkingTime.ProcessPendingNonWorkingTimeMesage(_context, mContext, pendingNonWorkingTime, messageGroup.DuplicatesExist);
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947152233u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}
}
