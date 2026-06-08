using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ActiveMonitorCheck, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.BumpPriority, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.BumpPriority, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.QueueCleanup, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.QueueCleanup, QueueConstants.QueueID.TimesheetQ)]
internal class ProcessMiscMessage : ProcessMessageBase
{
	private IPlatformContext _context;

	public ProcessMiscMessage(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		try
		{
			switch (messageGroup.MessageType)
			{
			case QueueConstants.QueueMsgType.ActiveMonitorCheck:
				flag = true;
				break;
			case QueueConstants.QueueMsgType.BumpPriority:
				flag = true;
				break;
			case QueueConstants.QueueMsgType.QueueCleanup:
				if (msg.MessageBody is QueueCleanupMessage)
				{
					_context.Error.SendTraceTag(959788145u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "QueueCleanupMessage is depricated. Use QueueCleanupMessage2");
					flag = true;
				}
				else if (msg.MessageBody is QueueCleanupMessage2)
				{
					flag = ProcessQueueCleanupMessage2(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(929527137u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Type: " + msg.MessageBody.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			default:
				_context.Error.SendTraceTag(929527138u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(929527139u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		QueueConstants.QueueMsgType messageType = messageGroup.MessageType;
		if (messageType != QueueConstants.QueueMsgType.BumpPriority && messageType != QueueConstants.QueueMsgType.QueueCleanup && messageType == QueueConstants.QueueMsgType.PeriodicTasks && messageGroup.DuplicatesExist)
		{
			_context.Error.SendTraceTag(2003657591u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "Skipping duplicate PeriodicTasks message");
			mContext.ReturnValue = QueueProcReturnType.SkipGroup;
		}
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		switch (messageGroup.MessageType)
		{
		case QueueConstants.QueueMsgType.BumpPriority:
			if (complete)
			{
				_context.Error.SendTraceTag(929527140u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "BumpPriority message processed");
			}
			break;
		}
	}

	private bool ProcessQueueCleanupMessage2(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		QueueCleanupMessage2 queueCleanupMessage = null;
		try
		{
			_context.Error.SendTraceTag(929527141u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "QueueCleanupMessage2");
			queueCleanupMessage = msg.MessageBody as QueueCleanupMessage2;
			QueueSystem queueSystem = new QueueSystem(_context);
			queueSystem.PurgeArchivedJobs(queueCleanupMessage.CorrelationUIDs, queueCleanupMessage.MessageTypes, queueCleanupMessage.GroupStates, queueCleanupMessage.HoursHistory);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(929527142u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(929527143u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "QueueCleanupMessage2 failed");
		}
		return result;
	}
}
