using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.NotificationMessage, QueueConstants.QueueID.TimesheetQ)]
internal class ProcessAlertMessage : ProcessMessageBase
{
	private IPlatformContext _context;

	public ProcessAlertMessage(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		if (msg.MessageBody is NotificationData notificationData)
		{
			try
			{
				notificationData.SetLocaleFromRegionalSettings(_context);
				_context.Error.SendTraceTag(947140146u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, $"[NOTIF] Start processing Notification job {jobTicket.JobUID}. Email type: {notificationData.EmailTypeUid.ToString(string.Empty, CultureInfo.InvariantCulture)}. Recipient: {PIIUtility.FormatForPIIScrub(notificationData.GetRecipient())}.");
				NotificationDumpTest notificationDumpTest = new NotificationDumpTest(_context);
				if (!notificationDumpTest.VerifyTestMode(notificationData))
				{
					Notifications notifications = new Notifications(_context);
					notifications.DeliverNotification(notificationData);
				}
				flag = true;
			}
			catch (Exception ex)
			{
				NotificationException ex2 = ex as NotificationException;
				PSErrorID pSErrorID = (PSErrorID)(-1);
				if (ex2 != null)
				{
					pSErrorID = ex2.ErrorId;
					mContext.ReturnValue = (ex2.AbortMessage ? QueueProcReturnType.AbortGroup : mContext.ReturnValue);
				}
				if (pSErrorID == (PSErrorID)(-1))
				{
					pSErrorID = PSErrorID.NotificationQueueMessageFailed;
				}
				_context.Error.AddGeneralErrorTag(926364026u, ULSCat.msoulscat_PS_ProjectNotifications, "Notification message processor failed", pSErrorID, notificationData.EmailTypeUid.ToString(string.Empty, CultureInfo.InvariantCulture), ex.Message);
				_context.Error.SendTraceTag(947140147u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.High, $"[NOTIF] ULS Event: {pSErrorID.ToString()} was associated with exception: {ex.ToString()}");
			}
		}
		else
		{
			_context.Error.SendTraceTag(947140148u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid Message Type");
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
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
