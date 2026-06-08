using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ProjectCreate, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ProjectRename, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ProjectUpdate, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ProjectUpdateTeam, QueueConstants.QueueID.ProjectQ)]
internal class ProcessServerSideProjectsMessage : ProcessMessageBase
{
	private IPlatformContext _context;

	public ProcessServerSideProjectsMessage(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		if (msg.MessageBody == null)
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
		}
		try
		{
			ProjectQueueDispatch projectQueueDispatch = new ProjectQueueDispatch();
			projectQueueDispatch.DispatchMessage(_context, msg, messageGroup, jobTicket, mContext);
			if (_context.Error.HasErrors)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			}
			else
			{
				flag = true;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151987u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0} {1}", "Error processing server side projects message:", ex);
			for (Exception innerException = ex.InnerException; innerException != null; innerException = innerException.InnerException)
			{
				_context.Error.SendTraceTag(947151988u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", innerException);
			}
			flag = false;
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
