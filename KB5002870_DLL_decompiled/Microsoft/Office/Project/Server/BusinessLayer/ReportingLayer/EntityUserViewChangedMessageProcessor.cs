using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingEntityUserViewRefresh, QueueConstants.QueueID.ProjectQ, true)]
internal class EntityUserViewChangedMessageProcessor : RDSBaseMessageProcessor
{
	public EntityUserViewChangedMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		if (!GetMessage(msg.MessageBody, out var msg2))
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			return;
		}
		try
		{
			Utils.LogStartRDSMessage(jobTicket, msg, m_context.Error);
			if (!CheckIfAllowedToProceed(msg2, mContext, messageGroup, jobTicket))
			{
				return;
			}
			runRDSTransformation(msg2);
			flag = true;
		}
		catch (Exception ex)
		{
			m_context.Error.AddGeneralErrorTag(1635020152u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingEntityUserViewChangedMessageFailed, msg2.ToString(), GetSafeExceptionMessage(ex));
			m_context.Error.SendTraceTag(1635020153u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingEntityUserViewChangedMessageFailed was associated with exception: {0}", ex);
			flag = false;
		}
		mContext.ReturnValue = (flag ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		if (messageGroup.DuplicatesExist)
		{
			Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus refreshOperationStatus = GetRefreshOperationStatus(MessageAreaType.Epm);
			if (refreshOperationStatus != Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.InProgress && refreshOperationStatus != Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.StoppingDueToPendingDuplicate)
			{
				mContext.ReturnValue = QueueProcReturnType.SkipGroup;
			}
		}
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	internal void runRDSTransformation(ReportEntityUserViewRefreshMessageEx entityUserViewChangedMessage)
	{
		if (!RDBUtils.IsRDBUserViewsEnabled())
		{
			m_context.Error.SendTraceTag(8945806u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "RDBUserViews are not enabled");
			return;
		}
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		bool viewWasTruncated = false;
		string text;
		try
		{
			using DAL.IAppLockScope appLockScope = m_context.Dal.GetAppLockScope();
			m_context.Dal.BeginTransaction();
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Metadata, DAL.AppLockMode.Shared);
			text = reportingMetadata.RefreshEntityUserView(entityUserViewChangedMessage.EntityTypeGuid, out viewWasTruncated);
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(1635020154u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportEntityUserViewRefreshMessage failed. The operation will be rolled back. Error: {0}", ex);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		ReportingPostUserViewChangedEventArgs e = new ReportingPostUserViewChangedEventArgs(text, viewWasTruncated);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireUserViewChanged(m_context, e);
		}
		catch (Exception ex2)
		{
			m_context.Error.SendEventWithExceptionTag(1635020385u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "UserViewChanged", e.ToString(), ex2.Message);
		}
		if (viewWasTruncated)
		{
			m_context.Error.SendEventTag(1635020386u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.UserViewWasTruncated, text);
		}
	}

	private static bool GetMessage(object msgBody, out ReportEntityUserViewRefreshMessageEx msg)
	{
		msg = msgBody as ReportEntityUserViewRefreshMessageEx;
		return msg != null;
	}
}
