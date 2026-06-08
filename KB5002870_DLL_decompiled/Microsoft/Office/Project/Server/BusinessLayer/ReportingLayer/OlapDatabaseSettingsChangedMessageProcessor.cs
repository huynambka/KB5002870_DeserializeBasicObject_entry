using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingOlapDatabaseSettingsSync, QueueConstants.QueueID.ProjectQ)]
internal class OlapDatabaseSettingsChangedMessageProcessor : RDSBaseMessageProcessor
{
	public OlapDatabaseSettingsChangedMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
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
			m_context.Error.AddGeneralErrorTag(963064684u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingAttributeCubeDepartmentsChangedMessageFailed, msg2.ToString(), GetSafeExceptionMessage(ex));
			m_context.Error.SendTraceTag(963064685u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: OlapDatabaseSettingsChangedMessageProcessor message failed was associated with exception: {0}", ex);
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

	internal void runRDSTransformation(ReportOlapDatabaseSettingsSyncMessageEx2 olapDatabaseSettingsSyncMessage)
	{
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		try
		{
			using DAL.IAppLockScope appLockScope = m_context.Dal.GetAppLockScope();
			m_context.Dal.BeginTransaction();
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Metadata, DAL.AppLockMode.Exclusive);
			reportingMetadata.ChangeReportingOlapDatabaseSettings(olapDatabaseSettingsSyncMessage.OlapDatabaseUid, olapDatabaseSettingsSyncMessage.IsInactiveTasksEnabled);
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(963064686u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportOlapDatabaseSettingsSyncMessage failed. The operation will be rolled back. Error: {0}", ex);
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	private static bool GetMessage(object msgBody, out ReportOlapDatabaseSettingsSyncMessageEx2 msg)
	{
		msg = msgBody as ReportOlapDatabaseSettingsSyncMessageEx2;
		return msg != null;
	}
}
