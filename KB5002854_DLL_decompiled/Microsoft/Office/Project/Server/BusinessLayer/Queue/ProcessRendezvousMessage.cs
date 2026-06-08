using System;
using System.Threading;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.CBSProjRendezvous, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.CBSTsRendezvous, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.TimerRzNotify, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.TimerRzNotify, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.TimerRzProj, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.TimerRzProj, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.TimerRzTS, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.TimerRzTS, QueueConstants.QueueID.TimesheetQ)]
internal class ProcessRendezvousMessage : ProcessMessageBase
{
	private IPlatformContext _context;

	public ProcessRendezvousMessage(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		try
		{
			if (msg.MessageBody is CBSProjRendezvousMessage)
			{
				flag = ProcessCBSProjRendezvousMessage(msg, messageGroup, jobTicket, mContext);
			}
			else if (msg.MessageBody is TimerRzMessage)
			{
				flag = ProcessTimerRzMessage(msg, messageGroup, jobTicket, mContext);
			}
			else
			{
				_context.Error.SendTraceTag(947151726u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151727u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	private bool ProcessCBSProjRendezvousMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		CBSProjRendezvousMessage cBSProjRendezvousMessage = null;
		try
		{
			_context.Error.SendTraceTag(947151728u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "CBSProjRendezvousMessage");
			if (!(msg.MessageBody is CBSProjRendezvousMessage))
			{
				throw new InvalidOperationException("invalid msg type");
			}
			QueueSystem queueSystem = new QueueSystem(_context);
			IQueueAccess queueAccess = queueSystem.GetQueueAccess();
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingTimesheetSave);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingTimesheetAdjust);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingTimesheetStatusSync);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingTimesheetPeriodSync);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingTimesheetClassSync);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingTimesheetDelete);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingTimesheetPeriodDelete);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingProjectPublish);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingProjectDelete);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingLookupTableSync);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingCustomFieldMetadataSync);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingResourceSync);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingBaseCalendarSync);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingResourcesCapacityRangeSync);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingAttributeCubeSettingsSync);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingAttributeCubeDepartmentSync);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingOlapDatabaseSettingsSync);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingWSSSync);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingFiscalPeriodsSync);
			queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.QueueMsgType.ReportingRefresh);
			queueAccess.ActivateRendezvousFilter(messageGroup.RendezvousId.Value);
			queueAccess.RecordQueueRendezvous(messageGroup.RendezvousId.Value, QueueConstants.QueueMsgType.CBSRequest, QueueConstants.RendezvousState.Docking);
			mContext.ReturnValue = QueueProcReturnType.OnHold;
			_context.Error.SendTraceTag(947151729u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", messageGroup.MessageType.ToString() + " on hold until Rendezvous is ready");
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151730u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151731u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "CBSProjRendezvousMessage failed");
		}
		return result;
	}

	private bool ProcessTimerRzMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		TimerRzMessage timerRzMessage = null;
		try
		{
			_context.Error.SendTraceTag(947151736u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "TimerRzMessage");
			timerRzMessage = msg.MessageBody as TimerRzMessage;
			_context.Error.SendTraceTag(947151737u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "Sent:     " + timerRzMessage.CreatedDate.ToString("T"));
			_context.Error.SendTraceTag(947151738u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "Processed:" + PlatformContextUtility.GetCurrentDateTime(_context).ToString("T"));
			_context.Error.SendTraceTag(947151920u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "TimeSpan: " + timerRzMessage.Age.ToString());
			_context.Error.SendTraceTag(947151921u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "Processing time: " + timerRzMessage.ProcessTime);
			if (timerRzMessage.SkipIfDuplicate && messageGroup.DuplicatesExist)
			{
				_context.Error.SendTraceTag(947151922u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "Skipping duplicate TimerRz message");
				mContext.ReturnValue = QueueProcReturnType.SkipGroup;
				flag = true;
			}
			else
			{
				flag |= !timerRzMessage.Fail;
				mContext.ReturnValue = (timerRzMessage.Abort ? QueueProcReturnType.AbortGroup : mContext.ReturnValue);
				if (timerRzMessage.Block)
				{
					mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
				}
				else
				{
					mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
				}
			}
			if (flag && mContext.ReturnValue != QueueProcReturnType.SkipGroup && mContext.ReturnValue != QueueProcReturnType.AbortGroup)
			{
				flag = false;
				QueueSystem queueSystem = new QueueSystem(_context);
				IQueueAccess queueAccess = queueSystem.GetQueueAccess();
				for (int i = 2; i < timerRzMessage.RzMsgs.Length; i++)
				{
					queueAccess.AddRendezvousFilter(messageGroup.RendezvousId.Value, timerRzMessage.RzMsgs[0], timerRzMessage.RzMsgs[i]);
				}
				Thread.Sleep(timerRzMessage.ProcessTime);
				queueAccess.ActivateRendezvousFilter(messageGroup.RendezvousId.Value);
				queueAccess.RecordQueueRendezvous(messageGroup.RendezvousId.Value, timerRzMessage.RzMsgs[1], QueueConstants.RendezvousState.Docking);
				flag = true;
			}
			if (flag && !timerRzMessage.OwnGroup)
			{
				mContext.ReturnValue = QueueProcReturnType.OnHold;
				_context.Error.SendTraceTag(947151923u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", messageGroup.MessageType.ToString() + " on hold until Rendezvous is ready");
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151924u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151925u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "TimerRzMessage failed");
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
		return flag;
	}
}
