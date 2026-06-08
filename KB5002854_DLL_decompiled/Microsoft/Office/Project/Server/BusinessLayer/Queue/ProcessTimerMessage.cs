using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer1, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer1, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer10, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer10, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer2, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer2, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer3, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer3, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer4, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer4, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer5, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer5, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer6, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer6, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer7, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer7, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer8, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer8, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer9, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.Timer9, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.TimerMessage, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.TimerMessage, QueueConstants.QueueID.TimesheetQ)]
internal class ProcessTimerMessage : ProcessMessageBase
{
	private IPlatformContext _context;

	private IProcessMessage _rendezvousProcessor;

	private QLSTimerMessage _qlsTimerMessage;

	public ProcessTimerMessage(IPlatformContext context)
	{
		_context = context;
		_rendezvousProcessor = new ProcessRendezvousMessage(_context);
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		if (msg.MessageBody is TimerRzMessage)
		{
			_rendezvousProcessor.HandleMessage(msg, messageGroup, jobTicket, mContext);
			return;
		}
		if (messageGroup.RendezvousId.HasValue)
		{
			_context.Error.SendTraceTag(947152180u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", messageGroup.MessageType.ToString() + " Rendezvous is ready. Executing.");
		}
		HandleMessageTimer(msg, messageGroup, jobTicket, mContext);
	}

	private void HandleMessageTimer(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		try
		{
			if (msg.MessageBody is TimerMessage)
			{
				ProcessTimerMessageObject(msg, messageGroup, jobTicket, mContext);
				return;
			}
			_context.Error.SendTraceTag(947152181u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid Message Type");
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947152182u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
		}
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		_qlsTimerMessage = new QLSTimerMessage(mContext.GetQueueLocalStorage());
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		if (complete)
		{
			mContext.SetQueueLocalStorage(null);
		}
		_context.Error.SendTraceTag(947152183u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "Timer message processed");
	}

	private void ProcessTimerMessageObject(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		TimerMessage timerMessage = null;
		try
		{
			_context.Error.SendTraceTag(947152184u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "TimerMessage");
			timerMessage = msg.MessageBody as TimerMessage;
			_context.Error.SendTraceTag(947152185u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "Sent:     " + timerMessage.CreatedDate.ToString("T"));
			_context.Error.SendTraceTag(947152226u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "TimeSpan: " + timerMessage.Age.ToString());
			_context.Error.SendTraceTag(947152227u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "Processing time: " + timerMessage.ProcessTime);
			if (timerMessage.SkipIfDuplicate && messageGroup.DuplicatesExist)
			{
				_context.Error.SendTraceTag(947152228u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "Skipping duplicate Timer message");
				mContext.ReturnValue = QueueProcReturnType.SkipGroup;
				flag = true;
			}
			else
			{
				flag = !timerMessage.Fail;
				mContext.ReturnValue = (timerMessage.Abort ? QueueProcReturnType.AbortGroup : mContext.ReturnValue);
				mContext.ReturnValue = (timerMessage.DoGroupRetry ? QueueProcReturnType.RetryGroup : mContext.ReturnValue);
				mContext.ReturnValue = (timerMessage.Succeed ? QueueProcReturnType.SucceedGroup : mContext.ReturnValue);
				if (timerMessage.WakeupTime != TimeSpan.Zero)
				{
					_context.Error.SendTraceTag(947152229u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "sleepIterations: " + _qlsTimerMessage.SleepIterations);
					if (_qlsTimerMessage.SleepIterations < timerMessage.SleepIterations)
					{
						mContext.WakeupTime = timerMessage.WakeupTime;
						_qlsTimerMessage.SleepIterations += 1;
						mContext.SetQueueLocalStorage(_qlsTimerMessage.QLSBlob);
						_context.Error.SendTraceTag(947152230u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "going to sleep: ");
						flag = false;
					}
				}
				if (timerMessage.Block)
				{
					mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
				}
				else
				{
					mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
				}
				if (timerMessage.Fail && timerMessage.Block)
				{
					mContext.SetQueueLocalStorage(_qlsTimerMessage.QLSBlob);
				}
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947152231u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947152232u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "TimerMessage failed");
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}
}
