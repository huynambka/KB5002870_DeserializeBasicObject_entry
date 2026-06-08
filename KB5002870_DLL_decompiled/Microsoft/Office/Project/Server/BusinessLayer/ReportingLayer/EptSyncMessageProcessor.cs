using System;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportEptSync, QueueConstants.QueueID.ProjectQ)]
internal class EptSyncMessageProcessor : RDSBaseMessageProcessor
{
	public EptSyncMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.ReturnValue = QueueProcReturnType.Success;
		if (!GetMessage(msg.MessageBody, out var msg2))
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			return;
		}
		mContext.BlockOnFailurePolicy = ((msg2.Action == EnterpriseProjectTypeSyncAction.DeleteEpt) ? QueueConstants.BlockPolicy.Block : QueueConstants.BlockPolicy.DontBlock);
		try
		{
			if (CheckIfAllowedToProceed(msg2, mContext, messageGroup, jobTicket))
			{
				runRDSTransformation(msg2);
				FirePostSyncEvent(msg2.ItemUID, msg2.Action);
			}
		}
		catch (Exception ex)
		{
			mContext.ReturnValue = QueueProcReturnType.RetryGroup;
			m_context.Error.AddGeneralErrorTag(963196729u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingEptSyncMessageFailed, msg2.ToString(), GetSafeExceptionMessage(ex));
			m_context.Error.SendTraceTag(963196769u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingEptSyncMessageFailed was associated with exception: {0}", ex);
		}
	}

	internal void runRDSTransformation(ReportEptSyncMessage workflowSyncMessage)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		ReportingWorkflowDal reportingWorkflow = m_context.Dal.Reporting.ReportingWorkflow;
		WorkflowDal workflow = m_context.Dal.Operational.Workflow;
		m_context.Dal.BeginTransaction();
		try
		{
			switch (workflowSyncMessage.Action)
			{
			case EnterpriseProjectTypeSyncAction.AddOrUpdateEpt:
			{
				WorkflowDataSet workflowDataSet = workflow.ReadWorkflowEnterpriseProjectType(workflowSyncMessage.ItemUID, PsSharePointUtils.GetWssLayoutsFolder(m_context.Site));
				if (workflowDataSet.EnterpriseProjectType.Count != 1)
				{
					throw new ReportException($"Published DB Reading method returned more than one enterprise project type for the specified UID ({workflowSyncMessage.ItemUID})");
				}
				WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = workflowDataSet.EnterpriseProjectType[0];
				ReportingEnterpriseProjectTypeDataSet reportingEnterpriseProjectTypeDataSet = new ReportingEnterpriseProjectTypeDataSet();
				ReportingEnterpriseProjectTypeDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow2 = reportingEnterpriseProjectTypeDataSet.EnterpriseProjectType.NewEnterpriseProjectTypeRow();
				enterpriseProjectTypeRow2.EnterpriseProjectTypeUID = enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID;
				enterpriseProjectTypeRow2.EnterpriseProjectTypeName = enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME;
				enterpriseProjectTypeRow2.IsDefault = enterpriseProjectTypeRow.IS_DEFAULT_PROJECT_TYPE;
				if (!enterpriseProjectTypeRow.IsENTERPRISE_PROJECT_TYPE_DESCRIPTIONNull())
				{
					enterpriseProjectTypeRow2.EnterpriseProjectTypeDescription = enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_DESCRIPTION;
				}
				if (!enterpriseProjectTypeRow.IsENTERPRISE_PROJECT_TYPE_IMAGE_URLNull())
				{
					enterpriseProjectTypeRow2.EnterpriseProjectTypeImageUrl = enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_IMAGE_URL;
				}
				reportingEnterpriseProjectTypeDataSet.EnterpriseProjectType.Rows.Add(enterpriseProjectTypeRow2);
				reportingWorkflow.SetEnterpriseProjectTypes(reportingEnterpriseProjectTypeDataSet);
				break;
			}
			case EnterpriseProjectTypeSyncAction.DeleteEpt:
				reportingWorkflow.DeleteEnterpriseProjectType(workflowSyncMessage.ItemUID);
				break;
			}
			m_context.Dal.CommitTransaction();
		}
		catch
		{
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	internal void FirePostSyncEvent(Guid eptUID, EnterpriseProjectTypeSyncAction action)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			switch (action)
			{
			case EnterpriseProjectTypeSyncAction.AddOrUpdateEpt:
				ServerEventManager.GetServerEventManager(m_context).Reporting.FireEnterpriseProjectTypeUpdated(m_context, new ReportingPostEnterpriseProjectTypeChangedEventArgs(eptUID));
				break;
			case EnterpriseProjectTypeSyncAction.DeleteEpt:
				ServerEventManager.GetServerEventManager(m_context).Reporting.FireEnterpriseProjectTypeDeleted(m_context, new ReportingPostEnterpriseProjectTypeChangedEventArgs(eptUID));
				break;
			default:
				throw new ReportException($"Invalid action encountered: {action}");
			}
		}
		catch (Exception ex)
		{
			m_context.Error.SendEventWithExceptionTag(963196770u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "EnterpriseProjectTypeMetadataSynced", $"EnterpriseProjectTypeUID = {eptUID}, Action = {action}", ex);
		}
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	private static bool GetMessage(object msgBody, out ReportEptSyncMessage msg)
	{
		msg = msgBody as ReportEptSyncMessage;
		return msg != null;
	}
}
