using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingSummaryPublish, QueueConstants.QueueID.ProjectQ)]
internal class ProjectSummaryPublishMessageProcessor : RDSBaseMessageProcessor
{
	protected ReportingProjectDal reportingProjectDal;

	protected ReportingMetadataDal reportingMetadataDal;

	protected ReportingPlatformReaderDal reportingPlatformReaderDal;

	protected ReportingProjectData projectData;

	protected Guid CurrentProjectUID = Guid.Empty;

	protected bool ForceFullProjectSync;

	protected DBRevision LastKnownProjectRevision;

	protected DBRevision CurrentProjectRevision;

	protected bool ProjectMedatadataLockAquired;

	protected StringBuilder PublishProjDSLog;

	protected bool IsSiteUsingEngagements;

	public ProjectSummaryPublishMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		//IL_00c7: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		if (!GetMessage(msg.MessageBody, out var msg2))
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Invalid message body received: '{0}' could not be converted to 'ReportSummaryProjectPublishMessageEx'", new object[1] { msg.MessageBody.GetType().Name }));
		}
		try
		{
			Utils.LogStartRDSMessage(jobTicket, msg, m_context.Error);
			if (!CheckIfAllowedToProceed(msg2, mContext, messageGroup, jobTicket))
			{
				return;
			}
			if (!runRDSTransformation(msg2, ref mContext, jobTicket))
			{
				Message msg3 = new Message(msg.MessageId, new ReportProjectPublishMessageEx(msg2.ProjectUID, ReportingProjectPublishType.All, msg2.IsRefreshItem));
				ProjectPublishMessageProcessor projectPublishMessageProcessor = new ProjectPublishMessageProcessor(m_context);
				projectPublishMessageProcessor.HandleMessage(msg3, messageGroup, jobTicket, mContext);
				return;
			}
			flag = true;
		}
		catch (ReportNeedsToWaitException ex)
		{
			ReportNeedsToWaitException ex2 = ex;
			flag = false;
			int num = 0;
			object queueLocalStorage = mContext.GetQueueLocalStorage();
			if (queueLocalStorage != null)
			{
				num = (int)queueLocalStorage;
			}
			if (num <= SleepParameters.MaxTime)
			{
				m_context.Error.SendTraceTag(963327088u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Message {0} cannot be executed yet. The RDS operation has slept for {1} minutes by now and it will wake up again in {2} minutes. Reason: {3}", msg.MessageBody.GetType().Name, num.ToString(), SleepParameters.TimeIncrement.ToString(), ex2);
				mContext.WakeupTime = new TimeSpan(0, SleepParameters.TimeIncrement, 0);
				mContext.SetQueueLocalStorage(num + SleepParameters.TimeIncrement);
			}
			else
			{
				m_context.Error.AddGeneralErrorTag(963327089u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingSummaryProjectPublishMessageFailed, msg2.ToString(), ((Exception)(object)ex2).Message);
			}
		}
		catch (Exception ex3)
		{
			m_context.Error.AddGeneralErrorTag(963327090u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingSummaryProjectPublishMessageFailed, msg2.ToString(), GetSafeExceptionMessage(ex3));
			m_context.Error.SendTraceTag(963327091u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingSummaryProjectPublishMessageFailed was associated with exception: {0}", ex3);
			flag = false;
		}
		mContext.ReturnValue = (flag ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	private bool runRDSTransformation(ReportSummaryProjectPublishMessageEx projectSummaryChangeMessage, ref MessageContext mContext, JobTicket jobTicket)
	{
		CurrentProjectUID = projectSummaryChangeMessage.ProjectUID;
		InitDalObjects();
		projectData = new ReportingProjectData();
		string transferPhase = "Start runRDSTransformation";
		using (DAL.IAppLockScope scope = m_context.Dal.GetAppLockScope())
		{
			try
			{
				IsSiteUsingEngagements = Engagement.IsResourceEngagementsFeatureEnabled(m_context);
				GetProjectRevisionCounters();
				MarkReportingPublishHasStarted();
				if (LastKnownProjectRevision.RevisionRank == -1 || LastKnownProjectRevision.RevisionRank != CurrentProjectRevision.RevisionRank)
				{
					m_context.Error.SendTraceTag(1668839985u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "The message detected an invalid revision counter (for project={0}) and it is switching to a normal reporting publish to make sure the data is synchronized properly", new object[1] { CurrentProjectUID }));
					return false;
				}
				ForceFullProjectSync = projectSummaryChangeMessage.IsFull || LastKnownProjectRevision.SummaryRevisionCounter == -1;
				if (reportingProjectDal.IsNewProject(CurrentProjectUID))
				{
					m_context.Error.SendTraceTag(1668839986u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "The message detected the project {0} is not in RDB and it is doing a normal reporting publish to make sure the data is synchronized properly"), CurrentProjectUID);
					return false;
				}
				if (ForceFullProjectSync)
				{
					m_context.Dal.BeginTransaction();
					try
					{
						reportingProjectDal.DeleteProjectCustomFieldValues(CurrentProjectUID);
						m_context.Dal.CommitTransaction();
					}
					catch (Exception ex)
					{
						m_context.Dal.RollbackTransaction();
						m_context.Error.SendTraceTag(22074317u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Monitorable, "Failed to delete project custom fields data and force full project sync. {0}", ex);
						throw;
					}
				}
				TransferProjectNonTimephasedData(ref transferPhase);
				AquireProjectMetadataLock(scope);
				TransferCustomFieldsValues(ref transferPhase);
				SaveProjectRevisionCounter();
				m_context.Error.SendTraceTag(963327094u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Project Summary data transfer stats: " + PublishProjDSLog.ToString());
				PublishProjDSLog = null;
			}
			catch (Exception ex2)
			{
				m_context.Error.SendTraceTag(963327095u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportProjectPublishMessage for project {0} failed. Error: {1}. Phase: {2}", CurrentProjectUID, ex2, transferPhase);
				throw;
			}
			finally
			{
				try
				{
					ReleaseAllLocks(scope);
				}
				catch (Exception ex3)
				{
					m_context.Error.SendTraceTag(963327096u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to release application locks when running [{0}] for ProjectUID = {1}. Exception: {2}", GetType().Name, CurrentProjectUID, ex3);
				}
			}
		}
		ReportingPostProjectChangedEventArgs e = new ReportingPostProjectChangedEventArgs(CurrentProjectUID);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireProjectSummaryChanged(m_context, e);
		}
		catch (Exception ex4)
		{
			m_context.Error.SendEventWithExceptionTag(963327097u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "ProjectSummaryChanged", e.ToString(), ex4);
		}
		return true;
	}

	private void TransferProjectNonTimephasedData(ref string transferPhase)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		transferPhase = "Start Transfer Non-Timephased Data";
		Microsoft.Office.Project.Server.Library.Project.ProjectType projectType = reportingPlatformReaderDal.GetProjectData(CurrentProjectUID, projectData, LastKnownProjectRevision, new Reporting(m_context), ForceFullProjectSync, isSummaryPublish: true);
		if (!ValidateProjectType(projectType))
		{
			throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Invalid project type {0}. This type of project cannot be transferred to reporting database", new object[1] { projectType.ToString() }));
		}
		LogProjectNonTimephasedData();
		try
		{
			SaveProjectData(ref transferPhase, isNewProject: false, isSummaryPublish: true);
		}
		catch (SqlException ex)
		{
			if (ex.IsForeignKeyConstraintViolation() && ex.Message.Contains("FK_MSP_EpmAssignment_ResourceUID"))
			{
				throw new ReportNeedsToWaitException((WaitReason)5, string.Format(CultureInfo.InvariantCulture, "Cannot transfer project : '{0}'. A FK constraint was thrown.", new object[1] { CurrentProjectUID }), (Exception)ex);
			}
			throw;
		}
	}

	protected virtual void SaveProjectData(ref string transferPhase, bool isNewProject, bool isSummaryPublish)
	{
		m_context.Dal.BeginTransaction();
		try
		{
			if (IsSiteUsingEngagements)
			{
				reportingProjectDal.UpdateProjectData(CurrentProjectUID, projectData, isNewProject && !isSummaryPublish, isSummaryPublish, ref transferPhase);
			}
			else
			{
				reportingProjectDal.UpdateProjectData_NotEngagementAware(CurrentProjectUID, projectData, isNewProject && !isSummaryPublish, isSummaryPublish, ref transferPhase);
			}
			m_context.Dal.CommitTransaction();
		}
		catch
		{
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	private void TransferCustomFieldsValues(ref string transferPhase)
	{
		transferPhase = "Start Custom Fields transfer";
		List<Guid> transferedCustomFieldList = new List<Guid>();
		reportingPlatformReaderDal.GetOnlyProjectCustomFieldsValues(CurrentProjectUID, projectData, LastKnownProjectRevision.SummaryRevisionCounter);
		BuildCustomFieldListInvolvedInProjectTransfer(projectData, transferedCustomFieldList);
		LogProjectCustomFieldsData();
		CheckCustomFieldsMetadata(transferedCustomFieldList);
		m_context.Dal.BeginTransaction();
		try
		{
			reportingProjectDal.UpdateProjectCustomFieldData(projectData, ref transferPhase);
			m_context.Dal.CommitTransaction();
		}
		catch
		{
			m_context.Dal.RollbackTransaction();
			throw;
		}
		projectData.FreeCustomFieldsDataSets();
	}

	protected virtual void AquireProjectMetadataLock(DAL.IAppLockScope scope)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (ProjectMedatadataLockAquired)
		{
			return;
		}
		try
		{
			scope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Metadata, DAL.AppLockMode.Shared);
			ProjectMedatadataLockAquired = true;
		}
		catch (Exception ex)
		{
			ProjectMedatadataLockAquired = false;
			throw new ReportException(string.Concat("Failed to aquire ProjectMetadata application lock. Project UID='", CurrentProjectUID, "."), ex);
		}
	}

	protected virtual void ReleaseAllLocks(DAL.IAppLockScope scope)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			scope.ReleaseSessionAppLock(DAL.AppLockType.MSP_Project_Metadata);
			ProjectMedatadataLockAquired = false;
		}
		catch (Exception ex)
		{
			throw new ReportException(string.Concat("Failed to release application locks. Project UID='", CurrentProjectUID, "."), ex);
		}
	}

	protected virtual void GetProjectRevisionCounters()
	{
		LastKnownProjectRevision = reportingProjectDal.GetReportingLastKnownProjectRevision(CurrentProjectUID);
		CurrentProjectRevision = reportingPlatformReaderDal.GetPublishedProjectRevision(CurrentProjectUID);
	}

	protected virtual void MarkReportingPublishHasStarted()
	{
		reportingProjectDal.SaveReportingLastKnownProjectRevision(CurrentProjectUID, new DBRevision(LastKnownProjectRevision.RevisionRank, LastKnownProjectRevision.RevisionCounter, -1));
	}

	protected virtual void SaveProjectRevisionCounter()
	{
		reportingProjectDal.SaveReportingLastKnownProjectRevision(CurrentProjectUID, CurrentProjectRevision);
	}

	protected virtual void InitDalObjects()
	{
		reportingProjectDal = m_context.Dal.Reporting.ReportingProject;
		reportingMetadataDal = m_context.Dal.Reporting.ReportingMetadata;
		reportingPlatformReaderDal = m_context.Dal.Reporting.ReportingPlatformReader;
	}

	protected virtual void BuildCustomFieldListInvolvedInProjectTransfer(ReportingProjectData projectData, List<Guid> transferedCustomFieldList)
	{
		if (projectData.m_customFieldValuesProjectCode.CustomFieldCodeData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesProjectCode, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesProjectDate.CustomFieldDateTimeData.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesProjectDate, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesProjectDuration.CustomFieldDecimalData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesProjectDuration, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesProjectFlag.CustomFieldBooleanData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesProjectFlag, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesProjectNumber.CustomFieldDecimalData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesProjectNumber, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesProjectText.CustomFieldStringData.Rows.Count > 0)
		{
			projectData.m_customFieldValuesProjectText.CustomFieldStringData.Rows.OfType<DataRow>().Apply(delegate(DataRow row)
			{
				row["CustomFieldValue"] = HTMLTagsRemovalUtils.StripHTMLToPlainText((string)row["CustomFieldValue"]);
			});
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesProjectText, transferedCustomFieldList);
		}
	}

	protected virtual void CheckCustomFieldsMetadata(List<Guid> transferedCustomFieldList)
	{
		Utils.CheckCustomFieldsMetadata(transferedCustomFieldList, reportingMetadataDal, reportingPlatformReaderDal, m_context.Error, m_context.Dal, CurrentProjectUID);
	}

	private static bool GetMessage(object msgBody, out ReportSummaryProjectPublishMessageEx msg)
	{
		msg = msgBody as ReportSummaryProjectPublishMessageEx;
		return msg != null;
	}

	public static bool ValidateProjectType(Microsoft.Office.Project.Server.Library.Project.ProjectType projType)
	{
		switch (projType)
		{
		case Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue:
		case Microsoft.Office.Project.Server.Library.Project.ProjectType.InsertedProject:
		case Microsoft.Office.Project.Server.Library.Project.ProjectType.MasterProject:
			return true;
		default:
			return false;
		}
	}

	protected void LogProjectInfo(Guid projectGuid, bool isNew, bool isSummary, DBRevision pubRev, DBRevision repRev)
	{
		try
		{
			if (PublishProjDSLog == null)
			{
				PublishProjDSLog = new StringBuilder();
			}
			else
			{
				PublishProjDSLog.Remove(0, PublishProjDSLog.Length);
			}
			PublishProjDSLog.AppendFormat(CultureInfo.InvariantCulture, "ProjectUID={0} New={1} Transfer Type={2} Transfered Revision={{R:{3}, C:{4}, SC:{5}}} Current Revision={{R:{6}, C:{7}, SC:{8}}}", projectGuid, isNew.ToString(), isSummary ? "Summary" : "Normal", pubRev.RevisionRank, pubRev.RevisionCounter, pubRev.SummaryRevisionCounter, repRev.RevisionRank, repRev.RevisionCounter, repRev.SummaryRevisionCounter);
		}
		catch
		{
		}
	}

	protected virtual void LogProjectInfo(string tableLabel, int tableRowCount)
	{
		try
		{
			PublishProjDSLog.AppendFormat(" {0}={1}", tableLabel, tableRowCount);
		}
		catch
		{
		}
	}

	protected virtual void LogProjectCustomFieldsData()
	{
		try
		{
			LogProjectInfo("CustomFieldValuesDeletedProjectCodeRows", projectData.m_customFieldValuesDeletedProjectCode.CustomFieldDeletedData.Count);
			LogProjectInfo("CustomFieldValuesProjectCodeRows", projectData.m_customFieldValuesProjectCode.CustomFieldCodeData.Count);
			LogProjectInfo("CustomFieldValuesProjectDateRows", projectData.m_customFieldValuesProjectDate.CustomFieldDateTimeData.Count);
			LogProjectInfo("CustomFieldValuesProjectDurationRows", projectData.m_customFieldValuesProjectDuration.CustomFieldDecimalData.Count);
			LogProjectInfo("CustomFieldValuesProjectFlagRows", projectData.m_customFieldValuesProjectFlag.CustomFieldBooleanData.Count);
			LogProjectInfo("CustomFieldValuesProjectNumberRows", projectData.m_customFieldValuesProjectNumber.CustomFieldDecimalData.Count);
			LogProjectInfo("CustomFieldValuesProjectTextRows", projectData.m_customFieldValuesProjectText.CustomFieldStringData.Count);
		}
		catch
		{
		}
	}

	private void LogProjectNonTimephasedData()
	{
		try
		{
			LogProjectInfo(CurrentProjectUID, isNew: false, isSummary: true, CurrentProjectRevision, LastKnownProjectRevision);
			LogProjectInfo("ProjectDataRows", (projectData.m_projectData != null) ? ((projectData.m_projectData.ProjectCoreData != null) ? projectData.m_projectData.ProjectCoreData.Count : 0) : 0);
		}
		catch
		{
		}
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}
}
