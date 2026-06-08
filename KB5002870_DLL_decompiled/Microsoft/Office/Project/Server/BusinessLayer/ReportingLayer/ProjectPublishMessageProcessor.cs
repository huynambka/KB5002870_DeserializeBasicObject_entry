using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.DataEdit.Reporting;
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
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingProjectPublish, QueueConstants.QueueID.ProjectQ)]
internal class ProjectPublishMessageProcessor : ProjectSummaryPublishMessageProcessor
{
	private const int TimephasedPageSize = 10;

	private const string Deliverables = "Deliverables";

	internal static readonly Guid triggerReportingWSSSyncKillSwitch = new Guid("30b1910c-0387-43b6-b351-2aadff7bd347");

	internal static readonly Guid deletePubCustomFieldValuesShadowTableAfterReportingPublish = new Guid("9c4698f0-3e47-4857-8d71-2e14311f9bb1");

	private ReportingResourcePlanData resPlanData;

	private bool ForceFullResourcePlanSync;

	private bool ResourceDeleteLockAquired;

	private bool IsANewProject;

	private DBRevision LastKnownResPlanRevision;

	private DBRevision CurrentResPlanRevision;

	private StringBuilder PublishResPlanDSLog;

	private CalendarWeekRule? calendarWeekRule;

	private DayOfWeek? firstDayOfWeek;

	private bool? reportingTPRollupFeatureEnabled;

	private CalendarWeekRule SiteSettingsCalendarWeekRule
	{
		get
		{
			if (!calendarWeekRule.HasValue)
			{
				PopulateSiteSettingsValues();
			}
			return calendarWeekRule.Value;
		}
	}

	private DayOfWeek SiteSettingsFirstDayOfWeek
	{
		get
		{
			if (!firstDayOfWeek.HasValue)
			{
				PopulateSiteSettingsValues();
			}
			return firstDayOfWeek.Value;
		}
	}

	public bool IsReportingTPRollupFeatureEnabled
	{
		get
		{
			if (!reportingTPRollupFeatureEnabled.HasValue)
			{
				reportingTPRollupFeatureEnabled = new Admin(m_context).IsReportingRollupFeatureEnabled();
			}
			return reportingTPRollupFeatureEnabled.Value;
		}
	}

	public bool IsProjectTPModeDirty => m_context.Dal.Operational.Project.IsProjectTimephasedDataDirty(CurrentProjectUID, (int)SiteSettingsFirstDayOfWeek, (short)SiteSettingsCalendarWeekRule);

	public ProjectPublishMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		//IL_00bd: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		if (!GetMessage(msg.MessageBody, out var msg2))
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Invalid message body received: '{0}' could not be converted to 'ReportProjectPublishMessageEx'", new object[1] { msg.MessageBody.GetType().Name }));
		}
		try
		{
			Utils.LogStartRDSMessage(jobTicket, msg, m_context.Error);
			if (!CheckIfAllowedToProceed(msg2, mContext, messageGroup, jobTicket))
			{
				return;
			}
			if (!runRDSTransformation(msg2))
			{
				m_context.Error.SendTraceTag(1668839984u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] ReportingProjectChangeMessage found no diference in the revision counters, so it will succesfully terminate");
				mContext.ReturnValue = QueueProcReturnType.Success;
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
				m_context.Error.SendTraceTag(1635022696u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Message {0} cannot be executed yet. The RDS operation has slept for {1} minutes by now and it will wake up again in {2} minutes. Reason: {3}", msg.MessageBody.GetType().Name, num.ToString(), SleepParameters.TimeIncrement.ToString(), ex2);
				mContext.WakeupTime = new TimeSpan(0, SleepParameters.TimeIncrement, 0);
				mContext.SetQueueLocalStorage(num + SleepParameters.TimeIncrement);
			}
			else
			{
				m_context.Error.AddGeneralErrorTag(1635022697u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingProjectChangeMessageFailed, msg2.ToString(), ((Exception)(object)ex2).Message);
			}
		}
		catch (ReportingProjectDoesNotExistException ex3)
		{
			flag = true;
			m_context.Error.SendTraceTag(19724306u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Project has been deleted and reportingprojectpublish job should be done. {0}", ex3);
		}
		catch (Exception ex4)
		{
			m_context.Error.AddGeneralErrorTag(1635022698u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingProjectChangeMessageFailed, msg2.ToString(), GetSafeExceptionMessage(ex4));
			m_context.Error.SendTraceTag(1635022706u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Monitorable, "[RDS] ULS Event: ReportingProjectChangeMessageFailed was associated with exception: {0}", ex4);
			flag = false;
		}
		mContext.ReturnValue = (flag ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	internal bool runRDSTransformation(ReportProjectPublishMessageEx projectChangeMessage)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Expected O, but got Unknown
		CurrentProjectUID = projectChangeMessage.ProjectUID;
		InitDalObjects();
		IsANewProject = false;
		projectData = new ReportingProjectData();
		resPlanData = new ReportingResourcePlanData();
		string transferPhase = "Start runRDSTransformation";
		IsSiteUsingEngagements = Engagement.IsResourceEngagementsFeatureEnabled(m_context);
		bool flag = (projectChangeMessage.ProjectPublishType & ReportingProjectPublishType.ProjectPublish) != 0;
		bool flag2 = (projectChangeMessage.ProjectPublishType & ReportingProjectPublishType.ResourcePlanPublish) != 0 && !IsSiteUsingEngagements;
		bool flag3 = true;
		bool flag4 = true;
		TaskByDayCache taskByDayLeafs = new TaskByDayCache(m_context);
		using (DAL.IAppLockScope scope = m_context.Dal.GetAppLockScope())
		{
			try
			{
				SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Saving project non time-phased data for ProjectUID = {0}", new object[1] { CurrentProjectUID }));
				try
				{
					AquireDeleteResourcesLock(scope);
					if (flag)
					{
						m_context.Error.SendTraceTag(1110803u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Beginning to process the RerpotingProjectPublish message");
						GetProjectRevisionCounters();
						flag3 = CurrentProjectRevision.RevisionRank == LastKnownProjectRevision.RevisionRank && CurrentProjectRevision.RevisionCounter == LastKnownProjectRevision.RevisionCounter && CurrentProjectRevision.SummaryRevisionCounter == LastKnownProjectRevision.SummaryRevisionCounter;
						if (IsReportingTPRollupFeatureEnabled && IsProjectTPModeDirty)
						{
							flag3 = false;
						}
						if (!flag3)
						{
							m_context.Error.SendTraceTag(1110804u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Project is not up to date. Attempting a full refresh.");
							MarkReportingPublishHasStarted();
							if (LastKnownProjectRevision.RevisionRank == -1 || LastKnownProjectRevision.RevisionRank != CurrentProjectRevision.RevisionRank)
							{
								ForceFullProjectSync = true;
								LastKnownProjectRevision = new DBRevision(-1, -1, -1);
							}
							IsANewProject = reportingProjectDal.IsNewProject(CurrentProjectUID);
							if (ForceFullProjectSync && !IsANewProject)
							{
								m_context.Dal.BeginTransaction();
								try
								{
									IsANewProject = true;
									reportingProjectDal.DeleteProject(CurrentProjectUID);
									reportingProjectDal.SaveReportingLastKnownProjectRevision(CurrentProjectUID, new DBRevision(-1, -1, -1));
									m_context.Dal.CommitTransaction();
									if (!IsSiteUsingEngagements)
									{
										flag2 = true;
									}
								}
								catch (Exception ex)
								{
									m_context.Dal.RollbackTransaction();
									m_context.Error.SendTraceTag(1110805u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Monitorable, "Failed to delete project data and force full project sync. {0}", ex);
									throw;
								}
							}
							else if (!IsANewProject && LastKnownProjectRevision.SummaryRevisionCounter == -1)
							{
								m_context.Dal.BeginTransaction();
								try
								{
									reportingProjectDal.DeleteProjectCustomFieldValues(CurrentProjectUID);
									m_context.Dal.CommitTransaction();
								}
								catch (Exception ex2)
								{
									m_context.Dal.RollbackTransaction();
									m_context.Error.SendTraceTag(1110806u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Monitorable, "Failed to transfer the custom fields to correct the previous failed summary publish. {0}", ex2);
									throw;
								}
							}
							TransferProjectNonTimephasedData(ref transferPhase);
						}
					}
					if (flag2)
					{
						GetResPlanRevisionCounters();
						flag4 = CurrentResPlanRevision.RevisionRank == LastKnownResPlanRevision.RevisionRank && CurrentResPlanRevision.RevisionCounter == LastKnownResPlanRevision.RevisionCounter && CurrentResPlanRevision.SummaryRevisionCounter == LastKnownResPlanRevision.SummaryRevisionCounter;
						if (IsReportingTPRollupFeatureEnabled && IsProjectTPModeDirty)
						{
							flag4 = false;
							ForceFullResourcePlanSync = true;
							LastKnownResPlanRevision = new DBRevision(-1, -1, -1);
						}
						if (!flag4)
						{
							if (ForceFullProjectSync || LastKnownResPlanRevision.RevisionRank == -1 || LastKnownResPlanRevision.RevisionRank != CurrentResPlanRevision.RevisionRank)
							{
								ForceFullResourcePlanSync = true;
								LastKnownResPlanRevision = new DBRevision(-1, -1, -1);
							}
							if (ForceFullResourcePlanSync)
							{
								m_context.Dal.BeginTransaction();
								try
								{
									reportingProjectDal.DeleteResourcePlan(CurrentProjectUID);
									reportingProjectDal.SaveReportingLastKnownResourcePlanRevision(CurrentProjectUID, new DBRevision(-1, -1, -1));
									m_context.Dal.CommitTransaction();
								}
								catch
								{
									m_context.Dal.RollbackTransaction();
									throw;
								}
							}
							TransferResPlanNonTimephasedData(ref transferPhase);
						}
					}
					if (flag3 && flag4)
					{
						if (flag && !projectChangeMessage.IsRefreshItem)
						{
							PostSecondarySyncMessages();
						}
						return false;
					}
					if (flag3)
					{
						flag = false;
					}
					if (flag4)
					{
						flag2 = false;
					}
					AquireProjectMetadataLock(scope);
					TransferCustomFieldsValuesForProjectAndResourcePlan(flag, flag2, ref transferPhase);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				if (flag)
				{
					transferPhase = "Start Time-Phased data transfer";
					SPMonitoredScope val2 = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Saving project time-phased data for ProjectUID = {0}", new object[1] { CurrentProjectUID }));
					try
					{
						SaveProjectTimephasedData(ref transferPhase, ref taskByDayLeafs);
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
					transferPhase = "Project data final adjustments";
					SaveProjectFinalAdjustments();
					SaveProjectRevisionCounter();
					if (!SPKillSwitch.IsActivated(deletePubCustomFieldValuesShadowTableAfterReportingPublish, "4/12/2018", "ProjectServer_DeletePubCustomFieldValuesShadowTableAfterReportingPublish"))
					{
						m_context.Dal.Operational.Project.DeletePublishedProjectCustomFieldValuesShadowTables(CurrentProjectUID, LastKnownProjectRevision.RevisionCounter);
					}
					m_context.Error.SendTraceTag(1635022707u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Project data transfer stats: " + PublishProjDSLog.ToString());
					PublishProjDSLog = null;
				}
				if (flag2)
				{
					transferPhase = "Start Time-Phased data transfer";
					SaveResPlanTimephaseData(ref transferPhase);
				}
				if (flag2)
				{
					transferPhase = "Resource plan adjustments";
					m_context.Dal.BeginTransaction();
					try
					{
						reportingProjectDal.AdjustSummaryTaskResourcePlanValues(CurrentProjectUID);
						m_context.Dal.CommitTransaction();
					}
					catch
					{
						m_context.Dal.RollbackTransaction();
						throw;
					}
					SaveResPlanRevisionCounter();
					if (!SPKillSwitch.IsActivated(deletePubCustomFieldValuesShadowTableAfterReportingPublish, "4/12/2018", "ProjectServer_DeletePubCustomFieldValuesShadowTableAfterReportingPublish"))
					{
						m_context.Dal.Operational.Project.DeletePublishedProjectResourcePlanCustomFieldValuesShadowTables(CurrentProjectUID, LastKnownResPlanRevision.RevisionCounter);
					}
					m_context.Error.SendTraceTag(1635022956u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Resource plan data transfer stats: " + PublishResPlanDSLog.ToString());
					PublishResPlanDSLog = null;
				}
				if (IsSiteUsingEngagements)
				{
					m_context.Error.SendTraceTag(7868933u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "[RDS] Deleting Resource plan data for Project : {0}", CurrentProjectUID);
					m_context.Dal.Reporting.ReportingProject.DeleteResourcePlan(CurrentProjectUID);
				}
				if (IsReportingTPRollupFeatureEnabled && IsProjectTPModeDirty)
				{
					m_context.Dal.Operational.Project.SetProjectTimephasedFlags(CurrentProjectUID, (int)SiteSettingsCalendarWeekRule, (short)SiteSettingsFirstDayOfWeek);
				}
			}
			catch (Exception ex3)
			{
				m_context.Error.SendTraceTag(1635022957u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportProjectPublishMessage for project {0} failed. Error: {1}. Phase: {2}", CurrentProjectUID, ex3, transferPhase);
				throw;
			}
			finally
			{
				try
				{
					ReleaseAllLocks(scope);
				}
				catch (Exception ex4)
				{
					m_context.Error.SendTraceTag(963327087u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to release application locks when running [{0}] for ProjectUID = {1}. Exception: {2}", GetType().Name, CurrentProjectUID, ex4);
				}
			}
		}
		if (IsANewProject)
		{
			ReportingPostProjectCreatedEventArgs e = new ReportingPostProjectCreatedEventArgs(CurrentProjectUID);
			try
			{
				ServerEventManager.GetServerEventManager(m_context).Reporting.FireProjectCreated(m_context, e);
			}
			catch (Exception ex5)
			{
				m_context.Error.SendEventWithExceptionTag(1635022963u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "ProjectCreated", e.ToString(), ex5);
			}
		}
		else
		{
			ReportingPostProjectChangedEventArgs e2 = new ReportingPostProjectChangedEventArgs(CurrentProjectUID);
			try
			{
				ServerEventManager.GetServerEventManager(m_context).Reporting.FireProjectChanged(m_context, e2);
			}
			catch (Exception ex6)
			{
				m_context.Error.SendEventWithExceptionTag(1635022968u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "ProjectChanged", e2.ToString(), ex6);
			}
		}
		if (flag && !projectChangeMessage.IsRefreshItem)
		{
			RdsProjectEptSync rdsProjectEptSync = new RdsProjectEptSync(m_context, CurrentProjectUID);
			rdsProjectEptSync.Sync();
			PostSecondarySyncMessages();
		}
		if (!IsANewProject && flag)
		{
			BackFillProjectForNullWssItems();
		}
		return true;
	}

	private void BackFillProjectForNullWssItems()
	{
		if (!KillSwitch.BackfillNullOwnerWssItems_IsActivated && AddOwnerUserClaimsAccountDatabaseUpgrade.IsInstalled(m_context.Dal))
		{
			bool flag = false;
			if (m_context.Dal.Reporting.ReportingProject.CheckProjectHasNullOwnerWssItems(CurrentProjectUID))
			{
				Project project = new Project(m_context);
				Guid guid = PSUtility.NewSequentialUid();
				ULS.SendTraceTag(36741536u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Project {0} needs to back fill wss items. Triggerring QueueSynchronizeProjectWorkspace with JobUid {1}", CurrentProjectUID, guid);
				project.QueueSynchronizeProjectWorkspace(guid, CurrentProjectUID, forceFullSync: true);
			}
			else
			{
				ULS.SendTraceTag(36741537u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Project {0} does not need to back fill wss items", CurrentProjectUID);
			}
		}
	}

	private void PostSecondarySyncMessages()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Invalid comparison between Unknown and I4
		if (SPKillSwitch.IsActivated(triggerReportingWSSSyncKillSwitch, "9/10/2016", "ProjectServer_TriggerReportingWSSSyncForPublish"))
		{
			QueueSystem.SendSynchronizeProjectWorkspaceMessage(PSUtility.NewSequentialUid(), m_context, CurrentProjectUID, forceFullSync: false);
			return;
		}
		try
		{
			string webUrlByProjectUid = RdsWssSyncProcessor.GetWebUrlByProjectUid(m_context, CurrentProjectUID);
			bool flag = false;
			if (!string.IsNullOrEmpty(webUrlByProjectUid))
			{
				SPSite val = new SPSite(webUrlByProjectUid);
				try
				{
					if (val != null)
					{
						SPWeb val2 = val.OpenWeb();
						try
						{
							if ((val2 != null) & (val2.Lists != null))
							{
								if (!KillSwitch.DeliverableListKillSwitch_IsActivated)
								{
									foreach (SPList item in (SPBaseCollection)val2.Lists)
									{
										SPList val3 = item;
										if ((int)val3.BaseTemplate == 1104 && val3.ItemCount > 0)
										{
											flag = true;
											break;
										}
									}
								}
								else if (val2.Lists["Deliverables"] != null && val2.Lists["Deliverables"].ItemCount > 0)
								{
									flag = true;
								}
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			if (!flag && !SPKillSwitch.IsActivated(new Guid("5c26ecec-b38c-4265-9299-d2aff9018bb0"), "1/29/2018", "VSO_2055360_dependencies_not_syncing"))
			{
				DataSet dataSet = m_context.Dal.Operational.ObjectLinkProvider.ReadProjectLinkedWebObjectsDenormalized(CurrentProjectUID, "6");
				flag = dataSet != null && dataSet.Tables[0].Rows.Count > 0;
			}
			if (!flag && TriggerDeliverablesSyncJobDatabaseUpgrade.IsInstalled(m_context.Dal))
			{
				flag = m_context.Dal.Reporting.ReportingProject.DeliverablesForProjectExists(CurrentProjectUID);
			}
			if (flag)
			{
				QueueSystem.SendSynchronizeProjectWorkspaceMessage(PSUtility.NewSequentialUid(), m_context, CurrentProjectUID, forceFullSync: false, Microsoft.Office.Project.Server.Library.Reporting.WSSReportingSyncTypes.Deliverables, isPartOfRefresh: false, Guid.Empty);
				m_context.Error.SendTraceTag(20047009u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] The site's issue/risk/doc has synced when editing it, so we just trigger deliverables sycn during publish");
			}
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(20272139u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Trigger ReportingWSSDeliverableSync Job Failed: {0}", ex);
		}
	}

	private void LoadProjectNonTimephaseData(ref string transferPhase)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		transferPhase = "Start Transfer Non-Timephased Data";
		Microsoft.Office.Project.Server.Library.Project.ProjectType projectType = reportingPlatformReaderDal.GetProjectData(CurrentProjectUID, projectData, LastKnownProjectRevision, new Reporting(m_context), ForceFullProjectSync, isSummaryPublish: false);
		if (projectData.m_projectData.ProjectCoreData.Count == 0)
		{
			throw new ReportingProjectDoesNotExistException(string.Format(CultureInfo.InvariantCulture, "ProjectUID = '{0}' does not exist in Published DB", new object[1] { CurrentProjectUID }));
		}
		if (!ProjectSummaryPublishMessageProcessor.ValidateProjectType(projectType))
		{
			throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Invalid project type [{0}]. This type of project cannot be transferred to reporting database", new object[1] { projectType.ToString() }));
		}
		reportingPlatformReaderDal.GetInsertedTasksData(CurrentProjectUID, projectData, LastKnownProjectRevision);
		reportingPlatformReaderDal.GetInsertedAssignmentsData(CurrentProjectUID, projectData, LastKnownProjectRevision);
		reportingPlatformReaderDal.GetUpdatedTasksData(CurrentProjectUID, projectData, LastKnownProjectRevision, ForceFullProjectSync);
		reportingPlatformReaderDal.GetUpdatedAssignmentsData(CurrentProjectUID, projectData, LastKnownProjectRevision, ForceFullProjectSync);
		reportingPlatformReaderDal.GetDeletedAssignmentsData(CurrentProjectUID, projectData, LastKnownProjectRevision, ForceFullProjectSync);
		reportingPlatformReaderDal.GetDeletedTasksData(CurrentProjectUID, projectData, LastKnownProjectRevision, ForceFullProjectSync);
		LogProjectNonTimephasedData();
	}

	private void TransferProjectNonTimephasedData(ref string transferPhase)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		LoadProjectNonTimephaseData(ref transferPhase);
		try
		{
			SaveProjectData(ref transferPhase, IsANewProject, isSummaryPublish: false);
			SaveDeletedAssignments(ref transferPhase);
			SaveDeletedTasks(ref transferPhase);
			SaveInsertedAndUpdatedTasks(ref transferPhase);
			SaveInsertedAndUpdatedAssignments(ref transferPhase);
		}
		catch (SqlException ex)
		{
			if (ex.IsForeignKeyConstraintViolation() && ex.Message.Contains("FK_MSP_EpmAssignment_ResourceUID"))
			{
				throw new ReportNeedsToWaitException((WaitReason)5, string.Format(CultureInfo.InvariantCulture, "Cannot transfer project : '{0}'. A FK constraint was thrown.", new object[1] { CurrentProjectUID }), (Exception)ex);
			}
			throw;
		}
		reportingProjectDal.TransferPositionalFields(CurrentProjectUID, projectData);
	}

	private void SaveDeletedAssignments(ref string transferPhase)
	{
		m_context.Dal.BeginTransaction();
		try
		{
			reportingProjectDal.DeleteAssignmentsData(CurrentProjectUID, projectData, ref transferPhase);
			m_context.Dal.CommitTransaction();
		}
		catch
		{
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	private void SaveDeletedTasks(ref string transferPhase)
	{
		m_context.Dal.BeginTransaction();
		try
		{
			reportingProjectDal.DeleteTasksData(CurrentProjectUID, projectData, ref transferPhase);
			m_context.Dal.CommitTransaction();
		}
		catch
		{
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	private void SaveInsertedAndUpdatedTasks(ref string transferPhase)
	{
		m_context.Dal.BeginTransaction();
		try
		{
			reportingProjectDal.InsertTasksData(CurrentProjectUID, projectData, ref transferPhase);
			reportingProjectDal.UpdateTasksData(CurrentProjectUID, projectData, ref transferPhase);
			m_context.Dal.CommitTransaction();
		}
		catch
		{
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	private void SaveInsertedAndUpdatedAssignments(ref string transferPhase)
	{
		m_context.Dal.BeginTransaction();
		try
		{
			reportingProjectDal.InsertAssignmentsData(CurrentProjectUID, projectData, ref transferPhase);
			reportingProjectDal.UpdateAssignmentsData(CurrentProjectUID, projectData, ref transferPhase);
			m_context.Dal.CommitTransaction();
		}
		catch
		{
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	private void SaveProjectFinalAdjustments()
	{
		reportingProjectDal.SaveProjectFinalAdjustments(CurrentProjectUID);
	}

	private void CleanupProjectTimephasedData(ref string transferPhase)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Deleting old time-phased data for ProjectUID={0}", new object[1] { CurrentProjectUID }));
		try
		{
			reportingPlatformReaderDal.GetDeletedAssignmentsTimephasedData(CurrentProjectUID, projectData, LastKnownProjectRevision);
			LogProjectInfo("AssignmentGuidListForTimephasedDataChangesRows", projectData.m_assignmentGuidListForTimephasedDataChanges.AssignmentUidList.Count);
			LogProjectInfo("ProjSummaryAssignmentGuidListForTimephasedDataChangesRows", projectData.m_projSummaryAssignmentGuidListForTimephasedDataChanges.AssignmentUidList.Count);
			reportingProjectDal.DeleteAssignmentsTimephasedData(CurrentProjectUID, projectData, ref transferPhase);
			reportingProjectDal.DeleteUnassignedAssignmentsTimephasedData(CurrentProjectUID);
			reportingPlatformReaderDal.GetDeletedTasksTimephasedData(CurrentProjectUID, projectData, LastKnownProjectRevision);
			LogProjectInfo("TaskGuidListForTimephasedDataChangesRows", projectData.m_taskGuidListForTimephasedDataChanges.TaskUidList.Count);
			reportingProjectDal.DeleteTasksTimephasedData(CurrentProjectUID, projectData, ref transferPhase);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void SaveProjectTimephasedData(ref string transferPhase, ref TaskByDayCache taskByDayLeafs)
	{
		ReportingData reportingData = new ReportingData(m_context.Dal, CurrentProjectUID, isResourcePlan: false, bUseProjectResources: true);
		if (IsReportingTPRollupFeatureEnabled)
		{
			ULS.SendTraceTag(22816320u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "StartingTimephased data sync for project{0} and with sync mode {1}.", CurrentProjectUID, reportingData.ReportingTimephasedMode);
			if (IsProjectTPModeDirty)
			{
				ReportingProjectData reportingProjectData = projectData;
				DBRevision lastKnownProjectRevision = LastKnownProjectRevision;
				ULS.SendTraceTag(22816321u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Reporting Timephased sync mode is dirty for project{0} and current sync mode is {1}", CurrentProjectUID, reportingData.ReportingTimephasedMode);
				LastKnownProjectRevision = new DBRevision(-1, -1, -1);
				LoadProjectNonTimephaseData(ref transferPhase);
				ULS.SendTraceTag(22816322u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Cleaning up existing Timephased data in the db for project{0} new sync mode to {1}.", CurrentProjectUID, reportingData.ReportingTimephasedMode);
				CleanupProjectTimephasedData(ref transferPhase);
				if (!reportingData.ReportingTimephasedModeDisabled)
				{
					ULS.SendTraceTag(22816323u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Saving all Time phased data in the db for project{0} for mode {1}", CurrentProjectUID, reportingData.ReportingTimephasedMode);
					SaveProjectTimephaseDataInternal(reportingData, ref transferPhase, ref taskByDayLeafs);
				}
				projectData = reportingProjectData;
				LastKnownProjectRevision = lastKnownProjectRevision;
			}
			else if (reportingData.ReportingTimephasedModeDisabled)
			{
				ULS.SendTraceTag(22816324u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Reporting Timephased sync is disabled for site {0}, skipping the Timephased sync.", m_context.Site.Url);
			}
			else
			{
				CleanupProjectTimephasedData(ref transferPhase);
				SaveProjectTimephaseDataInternal(reportingData, ref transferPhase, ref taskByDayLeafs);
			}
		}
		else
		{
			CleanupProjectTimephasedData(ref transferPhase);
			SaveProjectTimephaseDataInternal(reportingData, ref transferPhase, ref taskByDayLeafs);
		}
	}

	private void SaveProjectTimephaseDataInternal(ReportingData timephasedReportingData, ref string transferPhase, ref TaskByDayCache taskByDayLeafs)
	{
		if (ReportingProjectDal.IsFastReportingPublishEnabled())
		{
			ProjectDal.DataEditCaching.FlushCache(m_context);
			ProjectDal.DataEditCaching.SetCachingForRequest(m_context, enable: true);
			timephasedReportingData.PreloadNCData(projectData);
		}
		reportingProjectDal.UpdateAssignmentsTimephasedData(CurrentProjectUID, projectData, timephasedReportingData, 10, ref transferPhase, LogProjectInfo, ref taskByDayLeafs);
		List<List<Guid>> taskBatchList = new List<List<Guid>>();
		reportingProjectDal.UpdateTasksTimephasedData(CurrentProjectUID, projectData, timephasedReportingData, 10, ref transferPhase, LogProjectInfo, out taskBatchList, ref taskByDayLeafs);
		reportingProjectDal.UpdateTasksWorkCostSummaryTimephasedData(CurrentProjectUID, taskBatchList);
	}

	private void PopulateSiteSettingsValues()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SPSite val = new SPSite(m_context.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(m_context.PWAWebId);
				try
				{
					calendarWeekRule = (CalendarWeekRule)val2.RegionalSettings.FirstWeekOfYear;
					firstDayOfWeek = (DayOfWeek)val2.RegionalSettings.FirstDayOfWeek;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	private void TransferCustomFieldsValuesForProjectAndResourcePlan(bool executeProjectPublish, bool executeResourcePlanPublish, ref string transferPhase)
	{
		transferPhase = "Start Custom Fields transfer";
		List<Guid> transferedCustomFieldList = new List<Guid>();
		if (executeProjectPublish)
		{
			reportingPlatformReaderDal.GetProjectCustomFieldsValues(CurrentProjectUID, projectData, LastKnownProjectRevision);
			BuildCustomFieldListInvolvedInProjectTransfer(projectData, transferedCustomFieldList);
			LogProjectCustomFieldsData();
		}
		if (executeResourcePlanPublish)
		{
			reportingPlatformReaderDal.GetResPlanCustomFieldsValues(CurrentProjectUID, resPlanData, LastKnownResPlanRevision);
			BuildCustomFieldListInvolvedInResourcePlanTransfer(resPlanData, transferedCustomFieldList);
			LogResPlanCustomFieldsData();
		}
		CheckCustomFieldsMetadata(transferedCustomFieldList);
		m_context.Dal.BeginTransaction();
		try
		{
			if (executeProjectPublish)
			{
				reportingProjectDal.UpdateProjectCustomFieldData(projectData, ref transferPhase);
			}
			if (executeResourcePlanPublish)
			{
				reportingProjectDal.UpdateResPlanCustomFieldData(resPlanData, ref transferPhase);
			}
			m_context.Dal.CommitTransaction();
		}
		catch
		{
			m_context.Dal.RollbackTransaction();
			throw;
		}
		projectData.FreeCustomFieldsDataSets();
		resPlanData.FreeCustomFieldsDataSets();
	}

	private void TransferResPlanNonTimephasedData(ref string transferPhase)
	{
		transferPhase = "Start Transfer Non-Timephased Data";
		LoadResPlanNonTimephasedData(ref transferPhase, LastKnownResPlanRevision);
		SaveResPlanData(ref transferPhase);
		SaveResPlanAssignments(ref transferPhase);
	}

	private void LoadResPlanNonTimephasedData(ref string transferPhase, DBRevision resPlanRevision)
	{
		reportingPlatformReaderDal.GetResPlanData(CurrentProjectUID, resPlanData, resPlanRevision);
		reportingPlatformReaderDal.GetResPlanAssignmentsData(CurrentProjectUID, resPlanData, resPlanRevision, ForceFullResourcePlanSync);
		reportingPlatformReaderDal.ValidateRevisionCounter(CurrentProjectUID, CurrentResPlanRevision);
		reportingPlatformReaderDal.GetResourcePlanAssignmentsTimephasedData(CurrentProjectUID, resPlanData, resPlanRevision);
		LogResPlanNonTimephasedData();
	}

	private void SaveResPlanData(ref string transferPhase)
	{
		m_context.Dal.BeginTransaction();
		try
		{
			reportingProjectDal.TransferResourcePlanData(CurrentProjectUID, resPlanData);
			m_context.Dal.CommitTransaction();
		}
		catch
		{
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	private void SaveResPlanAssignments(ref string transferPhase)
	{
		m_context.Dal.BeginTransaction();
		try
		{
			reportingProjectDal.TransferResourcePlanAssignmentNTPData(CurrentProjectUID, resPlanData, ref transferPhase);
			m_context.Dal.CommitTransaction();
		}
		catch
		{
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	private void SaveResPlanTimephaseData(ref string transferPhase)
	{
		reportingProjectDal.SaveResourcePlanTimephasedData(CurrentProjectUID, resPlanData, ref transferPhase, 10, LogResPlanInfo);
	}

	private void AquireDeleteResourcesLock(DAL.IAppLockScope scope)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (ResourceDeleteLockAquired)
		{
			return;
		}
		try
		{
			scope.AcquireSessionAppLock(DAL.AppLockType.MSP_Resource_Delete, DAL.AppLockMode.Shared);
			ResourceDeleteLockAquired = true;
		}
		catch (Exception ex)
		{
			throw new ReportException(string.Concat("Failed to aquire ResourceDelete application lock. Project UID='", CurrentProjectUID, "."), ex);
		}
	}

	protected override void ReleaseAllLocks(DAL.IAppLockScope scope)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (ProjectMedatadataLockAquired)
			{
				scope.ReleaseSessionAppLock(DAL.AppLockType.MSP_Project_Metadata);
				ProjectMedatadataLockAquired = false;
			}
			if (ResourceDeleteLockAquired)
			{
				scope.ReleaseSessionAppLock(DAL.AppLockType.MSP_Resource_Delete);
				ResourceDeleteLockAquired = false;
			}
		}
		catch (Exception ex)
		{
			throw new ReportException(string.Concat("Failed to release application locks. Project UID='", CurrentProjectUID, "."), ex);
		}
	}

	protected override void MarkReportingPublishHasStarted()
	{
		reportingProjectDal.SaveReportingLastKnownProjectRevision(CurrentProjectUID, new DBRevision(-1, -1, -1));
	}

	private void GetResPlanRevisionCounters()
	{
		LastKnownResPlanRevision = reportingProjectDal.GetReportingLastKnownResourcePlanRevision(CurrentProjectUID);
		CurrentResPlanRevision = reportingPlatformReaderDal.GetPublishedProjectResourcePlanRevision(CurrentProjectUID);
		m_context.Dal.BeginTransaction();
		try
		{
			reportingProjectDal.SaveReportingLastKnownResourcePlanRevision(CurrentProjectUID, new DBRevision(-1, -1, -1));
			m_context.Dal.CommitTransaction();
		}
		catch
		{
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	private void SaveResPlanRevisionCounter()
	{
		m_context.Dal.BeginTransaction();
		try
		{
			reportingProjectDal.SaveReportingLastKnownResourcePlanRevision(CurrentProjectUID, CurrentResPlanRevision);
			m_context.Dal.CommitTransaction();
		}
		catch
		{
			m_context.Dal.RollbackTransaction();
			throw;
		}
	}

	protected override void BuildCustomFieldListInvolvedInProjectTransfer(ReportingProjectData projectData, List<Guid> transferedCustomFieldList)
	{
		base.BuildCustomFieldListInvolvedInProjectTransfer(projectData, transferedCustomFieldList);
		if (projectData.m_customFieldValuesAssignmentCode.CustomFieldCodeData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesAssignmentCode, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesAssignmentDate.CustomFieldDateTimeData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesAssignmentDate, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesAssignmentDuration.CustomFieldDecimalData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesAssignmentDuration, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesAssignmentFlag.CustomFieldBooleanData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesAssignmentFlag, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesAssignmentNumber.CustomFieldDecimalData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesAssignmentNumber, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesAssignmentText.CustomFieldStringData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesAssignmentText, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesTaskCode.CustomFieldCodeData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesTaskCode, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesTaskDate.CustomFieldDateTimeData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesTaskDate, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesTaskDuration.CustomFieldDecimalData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesTaskDuration, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesTaskFlag.CustomFieldBooleanData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesTaskFlag, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesTaskNumber.CustomFieldDecimalData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesTaskNumber, transferedCustomFieldList);
		}
		if (projectData.m_customFieldValuesTaskText.CustomFieldStringData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(projectData.m_customFieldValuesTaskText, transferedCustomFieldList);
		}
	}

	private static void BuildCustomFieldListInvolvedInResourcePlanTransfer(ReportingResourcePlanData resourcePlanData, List<Guid> transferedCustomFieldList)
	{
		if (resourcePlanData.m_customFieldValuesCode.CustomFieldCodeData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(resourcePlanData.m_customFieldValuesCode, transferedCustomFieldList);
		}
		if (resourcePlanData.m_customFieldValuesDate.CustomFieldDateTimeData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(resourcePlanData.m_customFieldValuesDate, transferedCustomFieldList);
		}
		if (resourcePlanData.m_customFieldValuesDuration.CustomFieldDecimalData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(resourcePlanData.m_customFieldValuesDuration, transferedCustomFieldList);
		}
		if (resourcePlanData.m_customFieldValuesFlag.CustomFieldBooleanData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(resourcePlanData.m_customFieldValuesFlag, transferedCustomFieldList);
		}
		if (resourcePlanData.m_customFieldValuesNumber.CustomFieldDecimalData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(resourcePlanData.m_customFieldValuesNumber, transferedCustomFieldList);
		}
		if (resourcePlanData.m_customFieldValuesText.CustomFieldStringData.Rows.Count > 0)
		{
			ReportingMetadataDal.BuildCustomFieldListInvolvedInDataTransfer(resourcePlanData.m_customFieldValuesText, transferedCustomFieldList);
		}
	}

	private static bool GetMessage(object msgBody, out ReportProjectPublishMessageEx msg)
	{
		msg = msgBody as ReportProjectPublishMessageEx;
		return msg != null;
	}

	protected override void LogProjectCustomFieldsData()
	{
		base.LogProjectCustomFieldsData();
		try
		{
			LogProjectInfo("CustomFieldValuesDeletedAssignmentCodeRows", projectData.m_customFieldValuesDeletedAssignmentCode.CustomFieldDeletedData.Count);
			LogProjectInfo("CustomFieldValuesAssignmentCodeRows", projectData.m_customFieldValuesAssignmentCode.CustomFieldCodeData.Count);
			LogProjectInfo("CustomFieldValuesAssignmentDateRows", projectData.m_customFieldValuesAssignmentDate.CustomFieldDateTimeData.Count);
			LogProjectInfo("CustomFieldValuesAssignmentDurationRows", projectData.m_customFieldValuesAssignmentDuration.CustomFieldDecimalData.Count);
			LogProjectInfo("CustomFieldValuesAssignmentFlagRows", projectData.m_customFieldValuesAssignmentFlag.CustomFieldBooleanData.Count);
			LogProjectInfo("CustomFieldValuesAssignmentNumberRows", projectData.m_customFieldValuesAssignmentNumber.CustomFieldDecimalData.Count);
			LogProjectInfo("CustomFieldValuesAssignmentTextRows", projectData.m_customFieldValuesAssignmentText.CustomFieldStringData.Count);
			LogProjectInfo("CustomFieldValuesDeletedTaskCodeRows", projectData.m_customFieldValuesDeletedTaskCode.CustomFieldDeletedData.Count);
			LogProjectInfo("CustomFieldValuesTaskCodeRows", projectData.m_customFieldValuesTaskCode.CustomFieldCodeData.Count);
			LogProjectInfo("CustomFieldValuesTaskDateRows", projectData.m_customFieldValuesTaskDate.CustomFieldDateTimeData.Count);
			LogProjectInfo("CustomFieldValuesTaskDurationRows", projectData.m_customFieldValuesTaskDuration.CustomFieldDecimalData.Count);
			LogProjectInfo("CustomFieldValuesTaskFlagRows", projectData.m_customFieldValuesTaskFlag.CustomFieldBooleanData.Count);
			LogProjectInfo("CustomFieldValuesTaskNumberRows", projectData.m_customFieldValuesTaskNumber.CustomFieldDecimalData.Count);
			LogProjectInfo("CustomFieldValuesTaskTextRows", projectData.m_customFieldValuesTaskText.CustomFieldStringData.Count);
		}
		catch
		{
		}
	}

	private void LogProjectNonTimephasedData()
	{
		try
		{
			_ = ForceFullProjectSync;
			LogProjectInfo(CurrentProjectUID, IsANewProject, isSummary: false, CurrentProjectRevision, LastKnownProjectRevision);
			LogProjectInfo("ProjectDataRows", (projectData.m_projectData != null) ? ((projectData.m_projectData.ProjectCoreData != null) ? projectData.m_projectData.ProjectCoreData.Count : 0) : 0);
			LogProjectInfo("ProjectHierarchyDataRows", (projectData.m_projectHierarchyData != null) ? ((projectData.m_projectHierarchyData.Tables.Count != 0) ? projectData.m_projectHierarchyData.Tables[0].Rows.Count : 0) : 0);
			LogProjectInfo("ProjectHierarchyDeletedDataRows", (projectData.m_projectHierarchyDeletedData != null) ? ((projectData.m_projectHierarchyDeletedData.Tables != null && projectData.m_projectHierarchyDeletedData.Tables.Count > 0) ? projectData.m_projectHierarchyDeletedData.Tables[0].Rows.Count : 0) : 0);
			LogProjectInfo("FixedCostAssignmentsRows", (projectData.m_fixedCostAssignmentBaselineData != null) ? ((projectData.m_fixedCostAssignmentBaselineData.AssignmentFixedCostBaselineData != null) ? projectData.m_fixedCostAssignmentBaselineData.AssignmentFixedCostBaselineData.Count : 0) : 0);
			LogProjectInfo("InsertedAssignmentsDataRows", (projectData.m_insertedAssignmentsData != null) ? ((projectData.m_insertedAssignmentsData.AssignmentData != null) ? projectData.m_insertedAssignmentsData.AssignmentData.Count : 0) : 0);
			LogProjectInfo("UpdatedAssignmentsDataRows", (projectData.m_updatedAssignmentsData != null) ? ((projectData.m_updatedAssignmentsData.AssignmentData != null) ? projectData.m_updatedAssignmentsData.AssignmentData.Count : 0) : 0);
			LogProjectInfo("ChangedAssignmentsBudgetDataRows", (projectData.m_changedAssignmentsBudgetData != null) ? ((projectData.m_changedAssignmentsBudgetData.AssignmentData != null) ? projectData.m_changedAssignmentsBudgetData.AssignmentData.Count : 0) : 0);
			LogProjectInfo("DeletedRegularAssignmentsListRows", (projectData.m_deletedRegularAssignmentsList != null) ? ((projectData.m_deletedRegularAssignmentsList.AssignmentUidList != null) ? projectData.m_deletedRegularAssignmentsList.AssignmentUidList.Count : 0) : 0);
			LogProjectInfo("ResetedFixedCostAssignmentsListRows", (projectData.m_resetedFixedCostAssignmentsList != null) ? ((projectData.m_resetedFixedCostAssignmentsList.TaskUidList != null) ? projectData.m_resetedFixedCostAssignmentsList.TaskUidList.Count : 0) : 0);
			LogProjectInfo("TaskWithFixedCost", (projectData.m_taskWithFixedCost != null) ? ((projectData.m_taskWithFixedCost.TaskUidList != null) ? projectData.m_taskWithFixedCost.TaskUidList.Count : 0) : 0);
			LogProjectInfo("FixedCostAssignmentsDataRows", (projectData.m_fixedCostAssignmentsData != null) ? ((projectData.m_fixedCostAssignmentsData.FixedCostAssignmentData != null) ? projectData.m_fixedCostAssignmentsData.FixedCostAssignmentData.Count : 0) : 0);
			LogProjectInfo("InsertedTasksDataRows", (projectData.m_insertedTasksData != null) ? ((projectData.m_insertedTasksData.TaskData != null) ? projectData.m_insertedTasksData.TaskData.Count : 0) : 0);
			LogProjectInfo("UpdatedTasksDataRows", (projectData.m_updatedTasksData != null) ? ((projectData.m_updatedTasksData.TaskData != null) ? projectData.m_updatedTasksData.TaskData.Count : 0) : 0);
			LogProjectInfo("UpdatedTaskStatusManagerDataRows", (projectData.m_updatedTaskStatusManagerData != null) ? ((projectData.m_updatedTaskStatusManagerData.TaskData != null) ? projectData.m_updatedTaskStatusManagerData.TaskData.Count : 0) : 0);
			LogProjectInfo("ChangedTasksBudgetDataRows", (projectData.m_changedTasksBudgetData != null) ? ((projectData.m_changedTasksBudgetData.TaskData != null) ? projectData.m_changedTasksBudgetData.TaskData.Count : 0) : 0);
			LogProjectInfo("DeletedTasksListRows", (projectData.m_deletedTasksList != null) ? ((projectData.m_deletedTasksList.DeletedTaskData != null) ? projectData.m_deletedTasksList.DeletedTaskData.Count : 0) : 0);
			LogProjectInfo("InsertedAssignmentBaselineDataRows", (projectData.m_insertedAssignmentBaselineData != null) ? ((projectData.m_insertedAssignmentBaselineData.AssignmentBaselineData != null) ? projectData.m_insertedAssignmentBaselineData.AssignmentBaselineData.Count : 0) : 0);
			LogProjectInfo("UpdatedAssignmentBaselineDataRows", (projectData.m_updatedAssignmentBaselineData != null) ? ((projectData.m_updatedAssignmentBaselineData.AssignmentBaselineData != null) ? projectData.m_updatedAssignmentBaselineData.AssignmentBaselineData.Count : 0) : 0);
			LogProjectInfo("DeletedRegularAssignmentBaselineData", (projectData.m_deletedRegularAssignmentBaselineData != null) ? ((projectData.m_deletedRegularAssignmentBaselineData.DeletedBaselineDataset != null) ? projectData.m_deletedRegularAssignmentBaselineData.DeletedBaselineDataset.Count : 0) : 0);
			LogProjectInfo("ResetedFixedCostAssignmentBaselineData", (projectData.m_resetedFixedCostAssignmentBaselineData != null) ? ((projectData.m_resetedFixedCostAssignmentBaselineData.DeletedBaselineDataset != null) ? projectData.m_resetedFixedCostAssignmentBaselineData.DeletedBaselineDataset.Count : 0) : 0);
			LogProjectInfo("TaskBaselineWithFixedCost", (projectData.m_taskBaselineWithFixedCost != null) ? ((projectData.m_taskBaselineWithFixedCost.TaskBaselineDataset != null) ? projectData.m_taskBaselineWithFixedCost.TaskBaselineDataset.Count : 0) : 0);
			LogProjectInfo("InsertedTaskBaselineDataRows", (projectData.m_insertedTaskBaselineData != null) ? ((projectData.m_insertedTaskBaselineData.TaskBaselineData != null) ? projectData.m_insertedTaskBaselineData.TaskBaselineData.Count : 0) : 0);
			LogProjectInfo("UpdatedTaskBaselineDataRows", (projectData.m_updatedTaskBaselineData != null) ? ((projectData.m_updatedTaskBaselineData.TaskBaselineData != null) ? projectData.m_updatedTaskBaselineData.TaskBaselineData.Count : 0) : 0);
			LogProjectInfo("DeletedTaskBaselineDataRows", (projectData.m_deletedTaskBaselineData != null) ? ((projectData.m_deletedTaskBaselineData.DeletedBaselineDataset != null) ? projectData.m_deletedTaskBaselineData.DeletedBaselineDataset.Count : 0) : 0);
			LogProjectInfo("UpdatedTaskPositionalFieldsRows", (projectData.m_updatedTaskPositionalFields != null) ? ((projectData.m_updatedTaskPositionalFields.TaskPositionalData != null) ? projectData.m_updatedTaskPositionalFields.TaskPositionalData.Count : 0) : 0);
			LogProjectInfo("ChangedAssignmentBudgetBaselineDataRows", (projectData.m_changedAssignmentBudgetBaselineData != null) ? ((projectData.m_changedAssignmentBudgetBaselineData.AssignmentCoreBudgetBaselineData != null) ? projectData.m_changedAssignmentBudgetBaselineData.AssignmentCoreBudgetBaselineData.Count : 0) : 0);
			LogProjectInfo("ChangedTaskBudgetBaselineDataRows", (projectData.m_changedTaskBudgetBaselineData != null) ? ((projectData.m_changedTaskBudgetBaselineData.TaskBaselineData != null) ? projectData.m_changedTaskBudgetBaselineData.TaskBaselineData.Count : 0) : 0);
		}
		catch
		{
		}
	}

	private void LogResPlanInfo(Guid projectGuid, bool isNew, DBRevision pubRev, DBRevision repRev)
	{
		try
		{
			if (PublishResPlanDSLog == null)
			{
				PublishResPlanDSLog = new StringBuilder();
			}
			else
			{
				PublishResPlanDSLog.Remove(0, PublishResPlanDSLog.Length);
			}
			PublishResPlanDSLog.AppendFormat(CultureInfo.InvariantCulture, "ProjectUID={0} New={1} Transfered Revision={{R:{2}, C:{3}}} Current Revision={{R:{4}, C:{5}}}", projectGuid, isNew.ToString(), pubRev.RevisionRank, pubRev.RevisionCounter, repRev.RevisionRank, repRev.RevisionCounter);
		}
		catch
		{
		}
	}

	private void LogResPlanInfo(string tableLabel, int tableRowCount)
	{
		try
		{
			PublishResPlanDSLog.AppendFormat(CultureInfo.InvariantCulture, " {0}={1}", new object[2] { tableLabel, tableRowCount });
		}
		catch
		{
		}
	}

	private void LogResPlanCustomFieldsData()
	{
		try
		{
			LogResPlanInfo("CustomFieldValuesDeletedRows", resPlanData.m_customFieldValuesDeleted.CustomFieldDeletedData.Count);
			LogResPlanInfo("CustomFieldValuesCodeRows", resPlanData.m_customFieldValuesCode.CustomFieldCodeData.Count);
			LogResPlanInfo("CustomFieldValuesDateRows", resPlanData.m_customFieldValuesDate.CustomFieldDateTimeData.Count);
			LogResPlanInfo("CustomFieldValuesDurationRows", resPlanData.m_customFieldValuesDuration.CustomFieldDecimalData.Count);
			LogResPlanInfo("CustomFieldValuesFlagRows", resPlanData.m_customFieldValuesFlag.CustomFieldBooleanData.Count);
			LogResPlanInfo("CustomFieldValuesNumberRows", resPlanData.m_customFieldValuesNumber.CustomFieldDecimalData.Count);
			LogResPlanInfo("CustomFieldValuesTextRows", resPlanData.m_customFieldValuesText.CustomFieldStringData.Count);
		}
		catch
		{
		}
	}

	private void LogResPlanNonTimephasedData()
	{
		try
		{
			reportingPlatformReaderDal.ValidateRevisionCounter(CurrentProjectUID, CurrentResPlanRevision);
			LogResPlanInfo(CurrentProjectUID, IsANewProject, CurrentResPlanRevision, LastKnownResPlanRevision);
			LogResPlanInfo("InsertedResourcePlanAssignmentsDataRows", resPlanData.m_insertedResourcePlanAssignmentsData.AssignmentData.Count);
			if (!ForceFullResourcePlanSync)
			{
				LogResPlanInfo("UpdatedResourcePlanAssignmentsDataRows", resPlanData.m_updatedResourcePlanAssignmentsData.AssignmentData.Count);
				LogResPlanInfo("DeletedResourcePlanAssignmentsListRows", resPlanData.m_deletedResourcePlanAssignmentsList.DeletedAssignmentData.Count);
			}
			LogResPlanInfo("ResourcePlanAssignmentGuidListForTimephasedDataChangesRows", resPlanData.m_resourcePlanAssignmentGuidListForTimephasedDataChanges.AssignmentUidList.Count);
		}
		catch
		{
		}
	}
}
