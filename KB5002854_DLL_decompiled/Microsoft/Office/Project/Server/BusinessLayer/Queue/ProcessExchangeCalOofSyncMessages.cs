using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.ExchangeSync;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ExchangeCalOofSync, QueueConstants.QueueID.ProjectQ)]
internal class ProcessExchangeCalOofSyncMessages : ProcessMessageBase
{
	private IPlatformContext _context;

	public ProcessExchangeCalOofSyncMessages(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		try
		{
			if (messageGroup.MessageType == QueueConstants.QueueMsgType.ExchangeCalOofSync)
			{
				if (msg.MessageBody is ExchangeCalendarOofSyncUpdate exchangeCalendarOofSyncUpdate)
				{
					List<Guid> list = (from ExchangeProfileDataSet.ProfileRow row in exchangeCalendarOofSyncUpdate.ResourcesExchangeProfile.Profile.Rows
						select row.RES_UID).ToList();
					Guid[] arrayGuids = list.ToArray();
					_context.Error.SendTraceTag(137123u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Starting sync for users: {0}", PSDBUtility.GuidArrayToCommaDelimitedString(arrayGuids));
					mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
					flag = ExecuteUpdate(exchangeCalendarOofSyncUpdate, mContext);
					_context.Error.SendTraceTag(137152u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Finished sync for users: {0}", PSDBUtility.GuidArrayToCommaDelimitedString(arrayGuids));
				}
				if (msg.MessageBody is ExchangeDeleteCalExceptions exchangeDeleteCalExceptions)
				{
					Guid[] arrayGuids2 = exchangeDeleteCalExceptions.ResourcesList.ToArray();
					_context.Error.SendTraceTag(137153u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Starting deleting exchange calendar exceptions for users: {0}", PSDBUtility.GuidArrayToCommaDelimitedString(arrayGuids2));
					mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
					flag = ExecuteDelete(exchangeDeleteCalExceptions, mContext);
					_context.Error.SendTraceTag(137154u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Finished deleting exchange calendar exceptions for users: {0}", PSDBUtility.GuidArrayToCommaDelimitedString(arrayGuids2));
				}
			}
			else
			{
				_context.Error.SendTraceTag(137155u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid Message Type:" + messageGroup.MessageType);
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			}
			if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
			{
				_context.Error.AddGeneralErrorTag(137156u, ULSCat.msoulscat_PS_ProjectExchangeSync, "", PSErrorID.GeneralInvalidOperation, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.BlockOnFailurePolicy.ToString());
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(137157u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	private bool ExecuteUpdate(ExchangeCalendarOofSyncUpdate exchCalOofUpdate, MessageContext mContext)
	{
		ExchangeCalendarSyncUtil exchangeCalendarSyncUtil = new ExchangeCalendarSyncUtil(_context);
		if (!exchangeCalendarSyncUtil.SyncOofTimeFromExchange(exchCalOofUpdate.ResourcesExchangeProfile))
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			return false;
		}
		return true;
	}

	private bool ExecuteDelete(ExchangeDeleteCalExceptions exchDelCalExceptions, MessageContext mContext)
	{
		ExchangeCalendarSyncUtil exchangeCalendarSyncUtil = new ExchangeCalendarSyncUtil(_context);
		if (!exchangeCalendarSyncUtil.RemoveExchangeExceptions(exchDelCalExceptions.ResourcesList.ToArray()))
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			return false;
		}
		return true;
	}
}
