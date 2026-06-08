using System;
using System.Globalization;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingAttributeCubeDepartmentSync, QueueConstants.QueueID.ProjectQ)]
internal class AttributeDepartmentChangedMessageProcessor : RDSBaseMessageProcessor
{
	public AttributeDepartmentChangedMessageProcessor(IPlatformContext context)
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
			m_context.Error.AddGeneralErrorTag(880291945u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingAttributeCubeDepartmentsChangedMessageFailed, msg2.ToString(), GetSafeExceptionMessage(ex));
			m_context.Error.SendTraceTag(880291946u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingAttributeCubeDepartmentsChangedMessageFailed was associated with exception: {0}", ex);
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

	internal void runRDSTransformation(ReportAttributeCubeDepartmentSyncMessageEx2 attributeDepartmentsChangedMessage)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		ReportingMetadataDal reportingMetadata = m_context.Dal.Reporting.ReportingMetadata;
		CubeDepartmentsAssocDataSet cubeDepartmentsAssocDataSet = null;
		try
		{
			cubeDepartmentsAssocDataSet = m_context.Dal.CubeAdmin.ReadOlapFieldDepartmentForAttribute(attributeDepartmentsChangedMessage.AttributeUID, attributeDepartmentsChangedMessage.OlapDatabaseUid, attributeDepartmentsChangedMessage.CustomFieldPropUID);
		}
		catch (Exception ex)
		{
			throw new ReportException("Failed to read the attribute reporting settings for attribute UID: '" + attributeDepartmentsChangedMessage.AttributeUID.ToString(string.Empty, CultureInfo.InvariantCulture) + "'", ex);
		}
		try
		{
			using DAL.IAppLockScope appLockScope = m_context.Dal.GetAppLockScope();
			m_context.Dal.BeginTransaction();
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Metadata, DAL.AppLockMode.Exclusive);
			reportingMetadata.ChangeAttributeCubeDepartments(attributeDepartmentsChangedMessage.AttributeUID, attributeDepartmentsChangedMessage.OlapDatabaseUid, attributeDepartmentsChangedMessage.CustomFieldPropUID, cubeDepartmentsAssocDataSet);
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex2)
		{
			m_context.Error.SendTraceTag(880291949u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportAttributeCubeSettingsSyncMessage failed. The operation will be rolled back. Error: {0}", ex2);
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	private static bool GetMessage(object msgBody, out ReportAttributeCubeDepartmentSyncMessageEx2 msg)
	{
		msg = msgBody as ReportAttributeCubeDepartmentSyncMessageEx2;
		return msg != null;
	}
}
