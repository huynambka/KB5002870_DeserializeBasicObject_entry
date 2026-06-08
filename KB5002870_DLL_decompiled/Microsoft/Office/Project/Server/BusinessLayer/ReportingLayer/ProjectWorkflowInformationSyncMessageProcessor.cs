using System;
using System.Data.SqlClient;
using System.Globalization;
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

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportWorkflowProjectDataSync, QueueConstants.QueueID.ProjectQ)]
internal class ProjectWorkflowInformationSyncMessageProcessor : RDSBaseMessageProcessor
{
	public ProjectWorkflowInformationSyncMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		//IL_0059: Expected O, but got Unknown
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		if (!GetMessage(msg.MessageBody, out var msg2))
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			return;
		}
		try
		{
			if (CheckIfAllowedToProceed(msg2, mContext, messageGroup, jobTicket))
			{
				runRDSTransformation(msg2, out var currentWorkflowStage, out var currentEptUid);
				FirePostSyncEvent(msg2.ProjectUID, currentWorkflowStage, currentEptUid);
				mContext.ReturnValue = QueueProcReturnType.Success;
			}
		}
		catch (ReportNeedsToWaitException ex)
		{
			ReportNeedsToWaitException ex2 = ex;
			mContext.ReturnValue = QueueProcReturnType.RetryGroup;
			int num = 0;
			object queueLocalStorage = mContext.GetQueueLocalStorage();
			if (queueLocalStorage != null)
			{
				num = (int)queueLocalStorage;
			}
			if (num <= SleepParameters.MaxTime)
			{
				m_context.Error.SendTraceTag(963196772u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Message {0} cannot be executed yet. The RDS operation has slept for {1} minutes by now and it will wake up again in {2} minutes. Reason: {3}", msg.MessageBody.GetType().Name, num.ToString(), SleepParameters.TimeIncrement.ToString(), ex2);
				mContext.WakeupTime = new TimeSpan(0, SleepParameters.TimeIncrement, 0);
				mContext.SetQueueLocalStorage(num + SleepParameters.TimeIncrement);
			}
			else
			{
				mContext.ReturnValue = QueueProcReturnType.RetryGroup;
				m_context.Error.AddGeneralErrorTag(963196773u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingProjectChangeMessageFailed, msg2.ToString(), ((Exception)(object)ex2).Message);
			}
		}
		catch (Exception ex3)
		{
			m_context.Error.AddGeneralErrorTag(963196774u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingProjectWorkflowInformationSyncMessageFailed, msg2.ToString(), GetSafeExceptionMessage(ex3));
			m_context.Error.SendTraceTag(963196775u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingProjectWorkflowInformationSyncMessageFailed was associated with exception: {0}", ex3);
			mContext.ReturnValue = QueueProcReturnType.RetryGroup;
		}
	}

	internal void runRDSTransformation(ReportWorkflowProjectDataSyncMessage workflowInfoSyncMessage, out Guid currentWorkflowStage, out Guid currentEptUid)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		currentWorkflowStage = Guid.Empty;
		ReportingWorkflowDal reportingWorkflow = m_context.Dal.Reporting.ReportingWorkflow;
		WorkflowDal workflow = m_context.Dal.Operational.Workflow;
		ReportingWorkflowStatusInformationDataSet reportingWorkflowStatusInformationDataSet = new ReportingWorkflowStatusInformationDataSet();
		m_context.Dal.BeginTransaction();
		WorkflowDataSet workflowDataSet;
		string eNTERPRISE_PROJECT_TYPE_NAME;
		try
		{
			if (m_context.Dal.Reporting.ReportingProject.IsNewProject(workflowInfoSyncMessage.ProjectUID))
			{
				throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Failed to transfer workflow information for the project {0}, because the project itself doesn't exist in RDB", new object[1] { workflowInfoSyncMessage.ProjectUID }));
			}
			try
			{
				workflowDataSet = workflow.GetWorkflowInstanceForProject(workflowInfoSyncMessage.ProjectUID);
			}
			catch (Exception ex)
			{
				throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Failed to read the Enterprise Project Type: {0}", new object[1] { ex.Message }), ex);
			}
			if (workflowDataSet.WorkflowInstance.Count > 1)
			{
				throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Published DB Reading method returned {0} Enterprise Project Types for the specified Project UID ({1})", new object[2]
				{
					workflowDataSet.WorkflowInstance.Count,
					workflowInfoSyncMessage.ProjectUID
				}));
			}
			if (workflowDataSet.WorkflowInstance.Count == 0)
			{
				if (!m_context.Dal.Operational.Project.CheckProjectExists(workflowInfoSyncMessage.ProjectUID))
				{
					throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Failed to read enterprise project type for ProjectUID = '{0}', because the project doesn't exist in PubDB", new object[1] { workflowInfoSyncMessage.ProjectUID }));
				}
				throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Published DB Reading method returned 0 Enterprise Project Types for the specified Project UID ({0})", new object[1] { workflowInfoSyncMessage.ProjectUID }));
			}
			eNTERPRISE_PROJECT_TYPE_NAME = workflowDataSet.WorkflowInstance[0].ENTERPRISE_PROJECT_TYPE_NAME;
			currentEptUid = workflowDataSet.WorkflowInstance[0].ENTERPRISE_PROJECT_TYPE_UID;
			try
			{
				workflowDataSet = workflow.ReadWorkflowStatus(workflowInfoSyncMessage.ProjectUID, readPhasesAndStages: false);
			}
			catch (Exception ex2)
			{
				throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Failed to read the workflow status information: {0}", new object[1] { ex2.Message }), ex2);
			}
		}
		finally
		{
			m_context.Dal.RollbackTransaction();
		}
		foreach (WorkflowDataSet.WorkflowStatusRow item in workflowDataSet.WorkflowStatus)
		{
			ReportingWorkflowStatusInformationDataSet.WorkflowStatusInformationRow workflowStatusInformationRow = reportingWorkflowStatusInformationDataSet.WorkflowStatusInformation.NewWorkflowStatusInformationRow();
			workflowStatusInformationRow.ProjectUID = item.PROJ_UID;
			workflowStatusInformationRow.StageUID = item.STAGE_UID;
			WorkflowDataSet.WorkflowInstanceRow workflowInstanceRow = workflowDataSet.WorkflowInstance.FindByPROJ_UID(item.PROJ_UID);
			if (workflowInstanceRow == null)
			{
				throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Could not determine the Enterprise Project Type for project '{0}'", new object[1] { item.PROJ_UID }));
			}
			if (!item.IsSTAGE_ORDERNull())
			{
				workflowStatusInformationRow.StageOrder = item.STAGE_ORDER;
			}
			if (!item.IsSTAGE_ENTRY_DATENull())
			{
				workflowStatusInformationRow.StageEntryDate = item.STAGE_ENTRY_DATE;
			}
			if (!item.IsSTAGE_COMPLETION_DATENull())
			{
				workflowStatusInformationRow.StageCompletionDate = item.STAGE_COMPLETION_DATE;
			}
			if (!item.IsMOD_DATENull())
			{
				workflowStatusInformationRow.LastModifiedDate = item.MOD_DATE;
			}
			if (!item.IsSTAGE_INFONull())
			{
				workflowStatusInformationRow.StageInformation = item.STAGE_INFO;
			}
			if (Microsoft.Office.Project.Server.Library.Workflow.IsInStage((Microsoft.Office.Project.Server.Library.Workflow.StageStatus)item.STAGE_STATUS))
			{
				currentWorkflowStage = item.STAGE_UID;
			}
			workflowStatusInformationRow.StageStatus = item.STAGE_STATUS;
			reportingWorkflowStatusInformationDataSet.WorkflowStatusInformation.Rows.Add(workflowStatusInformationRow);
		}
		m_context.Dal.BeginTransaction();
		try
		{
			reportingWorkflow.SetEnterpriseProjectTypeForProject(workflowInfoSyncMessage.ProjectUID, currentEptUid, eNTERPRISE_PROJECT_TYPE_NAME);
			reportingWorkflow.DeleteProjectWorkflowInformation(workflowInfoSyncMessage.ProjectUID);
			try
			{
				reportingWorkflow.SetWorkflowStatusInformation(reportingWorkflowStatusInformationDataSet);
			}
			catch (SqlException ex3)
			{
				if (ex3.IsForeignKeyConstraintViolation())
				{
					if (ex3.Message.Contains("FK_MSP_EpmWorkflowStatusInformation_MSP_EpmWorkflowStage"))
					{
						throw new ReportNeedsToWaitException((WaitReason)7, string.Format(CultureInfo.InvariantCulture, "Workflow metadata missing while transfering workflow information for project '{0}'", new object[1] { workflowInfoSyncMessage.ProjectUID }), (Exception)ex3);
					}
					if (ex3.Message.Contains("FK_MSP_EpmWorkflowStatusInformation_MSP_EpmProject"))
					{
						throw new ReportNeedsToWaitException((WaitReason)8, string.Format(CultureInfo.InvariantCulture, "Project row is missing while transferring workflow metadata for Project UID = '{0}'", new object[1] { workflowInfoSyncMessage.ProjectUID }), (Exception)ex3);
					}
				}
				throw;
			}
			m_context.Dal.CommitTransaction();
		}
		catch
		{
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	internal void FirePostSyncEvent(Guid projectUID, Guid currentWfStage, Guid currentEnterpriseProjectType)
	{
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireProjectWorkflowInformationChanged(m_context, new ReportingPostProjectWorkflowInformationChangedEventArgs(projectUID, currentWfStage, currentEnterpriseProjectType));
		}
		catch (Exception ex)
		{
			m_context.Error.SendEventWithExceptionTag(963196776u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "ProjectWorkflowInformationSynced", string.Format(CultureInfo.InvariantCulture, "Project = {0}", new object[1] { projectUID }), ex);
		}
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

	private static bool GetMessage(object msgBody, out ReportWorkflowProjectDataSyncMessage msg)
	{
		msg = msgBody as ReportWorkflowProjectDataSyncMessage;
		return msg != null;
	}
}
