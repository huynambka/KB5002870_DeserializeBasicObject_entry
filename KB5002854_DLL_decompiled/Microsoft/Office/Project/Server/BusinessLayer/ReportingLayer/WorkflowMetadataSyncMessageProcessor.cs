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

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingWorkflowMetadataSync, QueueConstants.QueueID.ProjectQ)]
internal class WorkflowMetadataSyncMessageProcessor : RDSBaseMessageProcessor
{
	public WorkflowMetadataSyncMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		if (!GetMessage(msg.MessageBody, out var msg2))
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			return;
		}
		mContext.BlockOnFailurePolicy = ((msg2.Action == WorkflowMetadataSyncAction.DeletePhase || msg2.Action == WorkflowMetadataSyncAction.DeleteStage) ? QueueConstants.BlockPolicy.Block : QueueConstants.BlockPolicy.DontBlock);
		try
		{
			if (CheckIfAllowedToProceed(msg2, mContext, messageGroup, jobTicket))
			{
				runRDSTransformation(msg2);
				FirePostSyncEvent(msg2.ItemUID, msg2.Action);
				mContext.ReturnValue = QueueProcReturnType.Success;
			}
		}
		catch (Exception ex)
		{
			mContext.ReturnValue = QueueProcReturnType.RetryGroup;
			m_context.Error.AddGeneralErrorTag(963196777u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingWorkflowMetadataSyncMessageFailed, msg2.ToString(), GetSafeExceptionMessage(ex));
			m_context.Error.SendTraceTag(963196778u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingWorkflowMetadataSyncMessageFailed was associated with exception: {0}", ex);
		}
	}

	internal void runRDSTransformation(ReportWorkflowMetadataSyncMessage workflowSyncMessage)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		ReportingWorkflowDal reportingWorkflow = m_context.Dal.Reporting.ReportingWorkflow;
		WorkflowDal workflow = m_context.Dal.Operational.Workflow;
		m_context.Dal.BeginTransaction();
		try
		{
			switch (workflowSyncMessage.Action)
			{
			case WorkflowMetadataSyncAction.AddOrUpdatePhase:
			{
				WorkflowDataSet workflowDataSet = workflow.ReadWorkflowPhase(workflowSyncMessage.ItemUID);
				if (workflowDataSet.WorkflowPhase.Count != 1)
				{
					throw new ReportException($"Published DB Reading method returned {workflowDataSet.WorkflowPhase.Count} workflow phases for the specified UID ({workflowSyncMessage.ItemUID})");
				}
				WorkflowDataSet.WorkflowPhaseRow workflowPhaseRow = workflowDataSet.WorkflowPhase[0];
				ReportingWorkflowPhaseDataSet reportingWorkflowPhaseDataSet = new ReportingWorkflowPhaseDataSet();
				ReportingWorkflowPhaseDataSet.WorkflowPhaseRow workflowPhaseRow2 = reportingWorkflowPhaseDataSet.WorkflowPhase.NewWorkflowPhaseRow();
				workflowPhaseRow2.PhaseUID = workflowPhaseRow.PHASE_UID;
				workflowPhaseRow2.PhaseName = workflowPhaseRow.PHASE_NAME;
				if (!workflowPhaseRow.IsPHASE_DESCRIPTIONNull())
				{
					workflowPhaseRow2.PhaseDescription = workflowPhaseRow.PHASE_DESCRIPTION;
				}
				reportingWorkflowPhaseDataSet.WorkflowPhase.Rows.Add(workflowPhaseRow2);
				reportingWorkflow.SetWorkflowPhases(reportingWorkflowPhaseDataSet);
				break;
			}
			case WorkflowMetadataSyncAction.DeletePhase:
				reportingWorkflow.DeleteWorkflowPhase(workflowSyncMessage.ItemUID);
				break;
			case WorkflowMetadataSyncAction.AddOrUpdateStage:
			{
				WorkflowDataSet workflowDataSet = workflow.ReadWorkflowStage(workflowSyncMessage.ItemUID);
				if (workflowDataSet.WorkflowStage.Count != 1)
				{
					throw new ReportException($"Published DB Reading method returned {workflowDataSet.WorkflowStage.Count} workflow stages for the specified UID ({workflowSyncMessage.ItemUID})");
				}
				WorkflowDataSet.WorkflowStageRow workflowStageRow = workflowDataSet.WorkflowStage[0];
				ReportingWorkflowStageDataSet reportingWorkflowStageDataSet = new ReportingWorkflowStageDataSet();
				ReportingWorkflowStageDataSet.WorkflowStageRow workflowStageRow2 = reportingWorkflowStageDataSet.WorkflowStage.NewWorkflowStageRow();
				workflowStageRow2.StageUID = workflowStageRow.STAGE_UID;
				workflowStageRow2.PhaseUID = workflowStageRow.PHASE_UID;
				workflowStageRow2.StageName = workflowStageRow.STAGE_NAME;
				if (!workflowStageRow.IsSTAGE_DESCRIPTIONNull())
				{
					workflowStageRow2.StageDescription = workflowStageRow.STAGE_DESCRIPTION;
				}
				reportingWorkflowStageDataSet.WorkflowStage.Rows.Add(workflowStageRow2);
				reportingWorkflow.SetWorkflowStages(reportingWorkflowStageDataSet);
				break;
			}
			case WorkflowMetadataSyncAction.DeleteStage:
				reportingWorkflow.DeleteWorkflowStage(workflowSyncMessage.ItemUID);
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

	internal void FirePostSyncEvent(Guid itemUID, WorkflowMetadataSyncAction action)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(m_context);
			if (serverEventManager == null)
			{
				throw new ReportException("ServerEventManager.GetServerEventManager returned null");
			}
			ReportingEventManager reporting = serverEventManager.Reporting;
			if (reporting == null)
			{
				throw new ReportException("ServerEventManager.Reporting is null");
			}
			switch (action)
			{
			case WorkflowMetadataSyncAction.AddOrUpdatePhase:
				reporting.FireWorkflowPhaseUpdated(m_context, new ReportingPostWorkflowPhaseChangedEventArgs(itemUID));
				break;
			case WorkflowMetadataSyncAction.DeletePhase:
				reporting.FireWorkflowPhaseDeleted(m_context, new ReportingPostWorkflowPhaseChangedEventArgs(itemUID));
				break;
			case WorkflowMetadataSyncAction.AddOrUpdateStage:
				reporting.FireWorkflowStageUpdated(m_context, new ReportingPostWorkflowStageChangedEventArgs(itemUID));
				break;
			case WorkflowMetadataSyncAction.DeleteStage:
				reporting.FireWorkflowStageDeleted(m_context, new ReportingPostWorkflowStageChangedEventArgs(itemUID));
				break;
			default:
				throw new ReportException($"Invalid action encountered: {action}");
			}
		}
		catch (Exception ex)
		{
			m_context.Error.SendEventWithExceptionTag(963196779u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.Medium, "WorkflowMetadataSynced", $"ItemUID = {itemUID}, Action = {action}", ex);
		}
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	private static bool GetMessage(object msgBody, out ReportWorkflowMetadataSyncMessage msg)
	{
		msg = msgBody as ReportWorkflowMetadataSyncMessage;
		return msg != null;
	}
}
