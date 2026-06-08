using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Office.Project.DataEdit.Reporting;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ReportingProjectDal : ReportingProjectDalBase
{
	private ReportingCustomFieldValuesDal m_reportingCustomFieldValuesDal;

	internal ReportingProjectDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
		if (store != DataStoreEnum.ReportingStore)
		{
			throw new ArgumentException("ReportingProjectDal can only be created on Reporting Store. This is a request to create ReportingProjectDal on " + store);
		}
		m_reportingCustomFieldValuesDal = dal.Reporting.ReportingCustomFieldValues;
	}

	public void TransferResourcePlanData(Guid projectUid, ReportingResourcePlanData resourcePlanData)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ResourcePlanUtilizationType", resourcePlanData.m_resourcePlanUtilizationType, SqlDbType.SmallInt, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ResourcePlanUtilizationDate", resourcePlanData.m_resourcePlanUtilizationDate, SqlDbType.DateTime, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_SetResourcePlanData", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void TransferResourcePlanAssignmentNTPData(Guid projectUID, ReportingResourcePlanData resourcePlanData, ref string transferPhase)
	{
		try
		{
			if (resourcePlanData.m_deletedResourcePlanAssignmentsList != null && resourcePlanData.m_deletedResourcePlanAssignmentsList.DeletedAssignmentData.Count > 0)
			{
				transferPhase = "DeletedResourcePlanAssignmentsList";
				Guid[] array = new Guid[resourcePlanData.m_deletedResourcePlanAssignmentsList.DeletedAssignmentData.Count];
				for (int i = 0; i < array.Length; i++)
				{
					ref Guid reference = ref array[i];
					reference = resourcePlanData.m_deletedResourcePlanAssignmentsList.DeletedAssignmentData[i].DeletedAssignmentUID;
				}
				m_reportingCustomFieldValuesDal.DeleteCustomFieldValuesForEntities(new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), array);
				TransferDataTableUsingSproc(resourcePlanData.m_deletedResourcePlanAssignmentsList.DeletedAssignmentData, "MSP_Epm_DeleteResourcePlanAssignment");
			}
			if (resourcePlanData.m_insertedResourcePlanAssignmentsData.AssignmentData.Count > 0)
			{
				transferPhase = "InsertedResourcePlanAssignmentsData";
				TransferDataTableUsingSproc(resourcePlanData.m_insertedResourcePlanAssignmentsData.AssignmentData, "MSP_Epm_InsertResourcePlanAssignment");
			}
			if (resourcePlanData.m_updatedResourcePlanAssignmentsData != null && resourcePlanData.m_updatedResourcePlanAssignmentsData.AssignmentData.Count > 0)
			{
				transferPhase = "UpdatedResourcePlanAssignmentsData";
				TransferDataTableUsingSproc(resourcePlanData.m_updatedResourcePlanAssignmentsData.AssignmentData, "MSP_Epm_UpdateResourcePlanAssignment");
			}
			if (resourcePlanData.m_resourcePlanAssignmentGuidListForTimephasedDataChanges.AssignmentUidList.Count > 0)
			{
				transferPhase = "ResourcePlanAssignmentGuidListForTimephasedDataChanges";
				TransferDataTableUsingSproc(resourcePlanData.m_resourcePlanAssignmentGuidListForTimephasedDataChanges.AssignmentUidList, "MSP_Epm_DeleteResourcePlanAssignmentByDay");
			}
		}
		catch (Exception)
		{
			_dal.Context.Error.SendTraceTag(947154537u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] TransferResourcePlanAssignmentData failed on phase: " + transferPhase);
			throw;
		}
	}

	public void AdjustSummaryTaskResourcePlanValues(Guid projectUID)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_AdjustSummaryTaskResourcePlanValues", sqlParameter);
	}

	public void DeleteResourcePlan(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_DeleteResourcePlan", sqlParameter);
	}

	public void DeleteProject(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_DeleteProject", sqlParameter);
	}

	internal void TransferPositionalFields(Guid projectUID, ReportingProjectData projectData)
	{
		if (projectData.m_updatedTaskPositionalFields.TaskPositionalData.Count > 0)
		{
			TransferDataTableUsingSproc(projectData.m_updatedTaskPositionalFields.TaskPositionalData, "MSP_Epm_UpdateTaskPositionalFields");
		}
	}

	internal void UpdateProjectData_NotEngagementAware(Guid projectUID, ReportingProjectData projectData, bool isNewProject, bool ignoreHierarchy, ref string transferPhase)
	{
		if (isNewProject)
		{
			transferPhase = "Insert project data";
			TransferDataTableUsingSproc(projectData.m_projectData.ProjectCoreData, "MSP_Epm_InsertProject", new List<string> { "ProjectUtilizationType", "ProjectUtilizationDate" });
		}
		else if (projectData.m_projectData.ProjectCoreData.Count > 0)
		{
			transferPhase = "Update project data";
			TransferDataTableUsingSproc(projectData.m_projectData.ProjectCoreData, "MSP_Epm_UpdateProject", new List<string> { "ProjectUtilizationType", "ProjectUtilizationDate" });
		}
		if (!ignoreHierarchy)
		{
			TransferProjectHierarchy(projectUID, projectData, isNewProject);
		}
	}

	internal void UpdateProjectData(Guid projectUID, ReportingProjectData projectData, bool isNewProject, bool ignoreHierarchy, ref string transferPhase)
	{
		if (isNewProject)
		{
			transferPhase = "Insert project data";
			InsertProject4(ConvertToProjectRecordsCollection3(projectData.m_projectData.ProjectCoreData));
		}
		else if (projectData.m_projectData.ProjectCoreData.Count > 0)
		{
			transferPhase = "Update project data";
			UpdateProject4(ConvertToProjectRecordsCollection3(projectData.m_projectData.ProjectCoreData));
		}
		if (!ignoreHierarchy)
		{
			TransferProjectHierarchy(projectUID, projectData, isNewProject);
		}
	}

	internal void DeleteAssignmentsData(Guid projectUID, ReportingProjectData projectData, ref string transferPhase)
	{
		if (projectData.m_deletedRegularAssignmentsList != null && projectData.m_deletedRegularAssignmentsList.AssignmentUidList.Count > 0)
		{
			transferPhase = "DeletedRegularAssignmentsList";
			Guid[] array = new Guid[projectData.m_deletedRegularAssignmentsList.AssignmentUidList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				ref Guid reference = ref array[i];
				reference = projectData.m_deletedRegularAssignmentsList.AssignmentUidList[i].AssignmentUID;
			}
			m_reportingCustomFieldValuesDal.DeleteCustomFieldValuesForEntities(new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), array);
			IEnumerable<Guid> itemUIDs = from ReportingAssignmentUidPKListDataSet.AssignmentUidListRow row in projectData.m_deletedRegularAssignmentsList.AssignmentUidList
				select row.AssignmentUID;
			DeleteReportingRows(delegate(ISet<Guid> list)
			{
				_dal.Reporting.ReportingProject.BulkDeleteAssignmentData(projectUID, list);
			}, itemUIDs);
		}
		if (projectData.m_deletedRegularAssignmentBaselineData != null && projectData.m_deletedRegularAssignmentBaselineData.DeletedBaselineDataset.Count > 0)
		{
			transferPhase = "DeletedAssignmentBaselineData";
			TransferDataTableUsingSproc(projectData.m_deletedRegularAssignmentBaselineData.DeletedBaselineDataset, "MSP_Epm_DeleteAssignmentBaseline");
		}
		if (projectData.m_resetedFixedCostAssignmentBaselineData != null && projectData.m_resetedFixedCostAssignmentBaselineData.DeletedBaselineDataset.Count > 0)
		{
			transferPhase = "Reset FixedCostBaselineAssignmentsData";
			TransferDataTableUsingSproc(projectData.m_resetedFixedCostAssignmentBaselineData.DeletedBaselineDataset, "MSP_Epm_ResetFixedCostBaselineAssignment");
		}
	}

	internal void DeleteTasksData(Guid projectUID, ReportingProjectData projectData, ref string transferPhase)
	{
		if (projectData.m_deletedTasksList != null && projectData.m_deletedTasksList.DeletedTaskData.Count > 0)
		{
			transferPhase = "DeletedTasksList";
			Guid[] array = new Guid[projectData.m_deletedTasksList.DeletedTaskData.Count];
			for (int i = 0; i < array.Length; i++)
			{
				ref Guid reference = ref array[i];
				reference = projectData.m_deletedTasksList.DeletedTaskData[i].DeletedTaskUID;
			}
			transferPhase = "DeletedTasksList-CF";
			m_reportingCustomFieldValuesDal.DeleteCustomFieldValuesForEntities(new Guid(EntityCollection.Entities.TaskEntity.UniqueId), array);
			transferPhase = "DeletedTasksList-Tasks";
			TransferDataTableUsingSproc(projectData.m_deletedTasksList.DeletedTaskData, "MSP_Epm_DeleteTaskData");
		}
		if (projectData.m_deletedTaskBaselineData != null && projectData.m_deletedTaskBaselineData.DeletedBaselineDataset.Count > 0)
		{
			transferPhase = "DeletedTaskBaselineData";
			TransferDataTableUsingSproc(projectData.m_deletedTaskBaselineData.DeletedBaselineDataset, "MSP_Epm_DeleteTaskBaseline");
		}
		if (projectData.m_resetedFixedCostAssignmentsList.TaskUidList.Count > 0)
		{
			transferPhase = "Reset FixedCostAssignmentsData";
			TransferDataTableUsingSproc(projectData.m_resetedFixedCostAssignmentsList.TaskUidList, "MSP_Epm_ResetFixedCostAssignment");
		}
	}

	internal void UpdateAssignmentsData(Guid projectUID, ReportingProjectData projectData, ref string transferPhase)
	{
		if (projectData.m_updatedAssignmentsData != null && projectData.m_updatedAssignmentsData.AssignmentData.Count > 0)
		{
			transferPhase = "UpdatedAssignmentsData";
			TransferDataTableUsingSproc(projectData.m_updatedAssignmentsData.AssignmentData, "MSP_Epm_UpdateAssignment");
		}
		if (projectData.m_changedAssignmentsBudgetData.AssignmentData.Count > 0)
		{
			transferPhase = "ChangedAssignmentsBudgetData";
			TransferDataTableUsingSproc(projectData.m_changedAssignmentsBudgetData.AssignmentData, "MSP_Epm_UpdateAssignmentBudgetData");
		}
		if (projectData.m_updatedAssignmentBaselineData != null && projectData.m_updatedAssignmentBaselineData.AssignmentBaselineData.Count > 0)
		{
			transferPhase = "UpdatedAssignmentBaselineData";
			TransferDataTableUsingSproc(projectData.m_updatedAssignmentBaselineData.AssignmentBaselineData, "MSP_Epm_UpdateAssignmentBaseline2");
		}
		if (projectData.m_changedAssignmentBudgetBaselineData != null && projectData.m_changedAssignmentBudgetBaselineData.AssignmentCoreBudgetBaselineData.Count > 0)
		{
			transferPhase = "ChangedAssignmentBudgetBaselineData";
			TransferDataTableUsingSproc(projectData.m_changedAssignmentBudgetBaselineData.AssignmentCoreBudgetBaselineData, "MSP_Epm_UpdateAssignmentBudgetBaseline");
		}
		if (projectData.m_fixedCostAssignmentsData != null && projectData.m_fixedCostAssignmentsData.FixedCostAssignmentData.Count > 0)
		{
			transferPhase = "FixedCostAssignmentsData";
			TransferDataTableUsingSproc(projectData.m_fixedCostAssignmentsData.FixedCostAssignmentData, "MSP_Epm_SetAssignmentFixedCost");
		}
		if (projectData.m_fixedCostAssignmentBaselineData != null && projectData.m_fixedCostAssignmentBaselineData.AssignmentFixedCostBaselineData.Count > 0)
		{
			transferPhase = "SetAssignmentBaselineFixedCost";
			TransferDataTableUsingSproc(projectData.m_fixedCostAssignmentBaselineData.AssignmentFixedCostBaselineData, "MSP_Epm_SetAssignmentBaselineFixedCost");
		}
	}

	internal void InsertAssignmentsData(Guid projectUID, ReportingProjectData projectData, ref string transferPhase)
	{
		if (projectData.m_insertedAssignmentsData.AssignmentData.Count > 0)
		{
			transferPhase = "InsertedAssignmentsData";
			TransferDataTableUsingSproc(projectData.m_insertedAssignmentsData.AssignmentData, "MSP_Epm_InsertAssignment");
		}
		if (projectData.m_insertedAssignmentBaselineData.AssignmentBaselineData.Count > 0)
		{
			transferPhase = "InsertedAssignmentBaselineData";
			TransferDataTableUsingSproc(projectData.m_insertedAssignmentBaselineData.AssignmentBaselineData, "MSP_Epm_InsertAssignmentBaseline2");
		}
	}

	internal void UpdateTasksData(Guid projectUID, ReportingProjectData projectData, ref string transferPhase)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Updating existing tasks non-time-phased data for ProjectUID={0}", new object[1] { projectUID }));
		try
		{
			if (projectData.m_updatedTasksData != null && projectData.m_updatedTasksData.TaskData.Count > 0)
			{
				transferPhase = "UpdatedTasksData";
				UpdateExistingProjectTasks(ConvertToRecordsCollection(projectData.m_updatedTasksData.TaskData));
			}
			if (projectData.m_changedTasksBudgetData != null && projectData.m_changedTasksBudgetData.TaskData.Count > 0)
			{
				transferPhase = "ChangedTasksBudgetData";
				TransferDataTableUsingSproc(projectData.m_changedTasksBudgetData.TaskData, "MSP_Epm_UpdateTaskBudgetData");
			}
			if (projectData.m_updatedTaskBaselineData != null && projectData.m_updatedTaskBaselineData.TaskBaselineData.Count > 0)
			{
				transferPhase = "UpdatedTaskBaselineData";
				TransferDataTableUsingSproc(projectData.m_updatedTaskBaselineData.TaskBaselineData, "MSP_Epm_UpdateTaskBaseline2");
			}
			if (projectData.m_changedTaskBudgetBaselineData != null && projectData.m_changedTaskBudgetBaselineData.TaskBaselineData.Count > 0)
			{
				transferPhase = "ChangedTaskBudgetBaselineData";
				TransferDataTableUsingSproc(projectData.m_changedTaskBudgetBaselineData.TaskBaselineData, "MSP_Epm_UpdateTaskBudgetBaseline");
			}
			if (FixupTaskStatusManagerEpmTaskDatabaseUpgrade.IsInstalled(_dal) && projectData.m_updatedTaskStatusManagerData != null && projectData.m_updatedTaskStatusManagerData.TaskData.Count > 0)
			{
				try
				{
					transferPhase = "ChangedTaskStatusManagerData";
					TransferDataTableUsingSproc(projectData.m_updatedTaskStatusManagerData.TaskData, "MSP_Epm_UpdateTaskStatusManagerData");
					return;
				}
				catch
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Unexpected, "MSP_Epm_UpdateTaskStatusManagerData in ReportingProjectDal.UpdateTasksData failed for ProjectUID: {0}", projectUID);
					return;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private IEnumerable<ReportingTaskInfoUdtRecord> ConvertToRecordsCollection(ReportingTaskCoreDataSet.TaskDataDataTable taskDataTable)
	{
		ReportingTaskInfoUdtRecord result = new ReportingTaskInfoUdtRecord();
		foreach (ReportingTaskCoreDataSet.TaskDataRow row in taskDataTable)
		{
			result.TaskUID = row.TaskUID;
			result.TaskName = row.TaskName;
			result.TaskParentUID = (row.IsTaskParentUIDNull() ? ((Guid?)null) : new Guid?(row.TaskParentUID));
			result.ProjectUID = row.ProjectUID;
			result.TaskOutlineLevel = (row.IsTaskOutlineLevelNull() ? ((short?)null) : new short?(row.TaskOutlineLevel));
			result.TaskIsProjectSummary = (row.IsTaskIsProjectSummaryNull() ? ((bool?)null) : new bool?(row.TaskIsProjectSummary));
			result.TaskIsOverallocated = (row.IsTaskIsOverallocatedNull() ? ((bool?)null) : new bool?(row.TaskIsOverallocated));
			result.TaskIsMilestone = (row.IsTaskIsMilestoneNull() ? ((bool?)null) : new bool?(row.TaskIsMilestone));
			result.TaskIsCritical = (row.IsTaskIsCriticalNull() ? ((bool?)null) : new bool?(row.TaskIsCritical));
			result.TaskIsSummary = (row.IsTaskIsSummaryNull() ? ((bool?)null) : new bool?(row.TaskIsSummary));
			result.TaskFixedCost = (row.IsTaskFixedCostNull() ? ((decimal?)null) : new decimal?(row.TaskFixedCost));
			result.TaskActualFixedCost = (row.IsTaskActualFixedCostNull() ? ((decimal?)null) : new decimal?(row.TaskActualFixedCost));
			result.TaskCost = (row.IsTaskCostNull() ? ((decimal?)null) : new decimal?(row.TaskCost));
			result.TaskOvertimeCost = (row.IsTaskOvertimeCostNull() ? ((decimal?)null) : new decimal?(row.TaskOvertimeCost));
			result.TaskActualCost = (row.IsTaskActualCostNull() ? ((decimal?)null) : new decimal?(row.TaskActualCost));
			result.TaskActualOvertimeCost = (row.IsTaskActualOvertimeCostNull() ? ((decimal?)null) : new decimal?(row.TaskActualOvertimeCost));
			result.TaskWork = (row.IsTaskWorkNull() ? ((decimal?)null) : new decimal?(row.TaskWork));
			result.TaskOvertimeWork = (row.IsTaskOvertimeWorkNull() ? ((decimal?)null) : new decimal?(row.TaskOvertimeWork));
			result.TaskActualWork = (row.IsTaskActualWorkNull() ? ((decimal?)null) : new decimal?(row.TaskActualWork));
			result.TaskActualOvertimeWork = (row.IsTaskActualOvertimeWorkNull() ? ((decimal?)null) : new decimal?(row.TaskActualOvertimeWork));
			result.TaskDurationVariance = (row.IsTaskDurationVarianceNull() ? ((decimal?)null) : new decimal?(row.TaskDurationVariance));
			result.TaskStartVariance = (row.IsTaskStartVarianceNull() ? ((decimal?)null) : new decimal?(row.TaskStartVariance));
			result.TaskFinishVariance = (row.IsTaskFinishVarianceNull() ? ((decimal?)null) : new decimal?(row.TaskFinishVariance));
			result.TaskTotalSlack = (row.IsTaskTotalSlackNull() ? ((decimal?)null) : new decimal?(row.TaskTotalSlack));
			result.TaskFreeSlack = (row.IsTaskFreeSlackNull() ? ((decimal?)null) : new decimal?(row.TaskFreeSlack));
			result.TaskDuration = (row.IsTaskDurationNull() ? ((decimal?)null) : new decimal?(row.TaskDuration));
			result.TaskDurationString = (row.IsTaskDurationStringNull() ? null : row.TaskDurationString);
			result.TaskActualDuration = (row.IsTaskActualDurationNull() ? ((decimal?)null) : new decimal?(row.TaskActualDuration));
			result.TaskStartDate = (row.IsTaskStartDateNull() ? ((DateTime?)null) : new DateTime?(row.TaskStartDate));
			result.TaskStartDateString = (row.IsTaskStartDateStringNull() ? null : row.TaskStartDateString);
			result.TaskFinishDate = (row.IsTaskFinishDateNull() ? ((DateTime?)null) : new DateTime?(row.TaskFinishDate));
			result.TaskFinishDateString = (row.IsTaskFinishDateStringNull() ? null : row.TaskFinishDateString);
			result.TaskDeliverableStartDate = (row.IsTaskDeliverableStartDateNull() ? ((DateTime?)null) : new DateTime?(row.TaskDeliverableStartDate));
			result.TaskDeliverableFinishDate = (row.IsTaskDeliverableFinishDateNull() ? ((DateTime?)null) : new DateTime?(row.TaskDeliverableFinishDate));
			result.TaskActualStartDate = (row.IsTaskActualStartDateNull() ? ((DateTime?)null) : new DateTime?(row.TaskActualStartDate));
			result.TaskActualFinishDate = (row.IsTaskActualFinishDateNull() ? ((DateTime?)null) : new DateTime?(row.TaskActualFinishDate));
			result.TaskPercentCompleted = (row.IsTaskPercentCompletedNull() ? ((short?)null) : new short?(row.TaskPercentCompleted));
			result.TaskPercentWorkCompleted = (row.IsTaskPercentWorkCompletedNull() ? ((short?)null) : new short?(row.TaskPercentWorkCompleted));
			result.TaskPhysicalPercentCompleted = (row.IsTaskPhysicalPercentCompletedNull() ? ((short?)null) : new short?(row.TaskPhysicalPercentCompleted));
			result.TaskACWP = (row.IsTaskACWPNull() ? ((decimal?)null) : new decimal?(row.TaskACWP));
			result.TaskBCWP = (row.IsTaskBCWPNull() ? ((decimal?)null) : new decimal?(row.TaskBCWP));
			result.TaskBCWS = (row.IsTaskBCWSNull() ? ((decimal?)null) : new decimal?(row.TaskBCWS));
			result.TaskLevelingDelay = (row.IsTaskLevelingDelayNull() ? ((decimal?)null) : new decimal?(row.TaskLevelingDelay));
			result.TaskPriority = (row.IsTaskPriorityNull() ? ((short?)null) : new short?(row.TaskPriority));
			result.TaskSPI = (row.IsTaskSPINull() ? ((decimal?)null) : new decimal?(row.TaskSPI));
			result.TaskTCPI = (row.IsTaskTCPINull() ? ((decimal?)null) : new decimal?(row.TaskTCPI));
			result.TaskVAC = (row.IsTaskVACNull() ? ((decimal?)null) : new decimal?(row.TaskVAC));
			result.TaskDeadline = (row.IsTaskDeadlineNull() ? ((DateTime?)null) : new DateTime?(row.TaskDeadline));
			result.TaskDurationIsEstimated = row.TaskDurationIsEstimated;
			result.TaskEAC = (row.IsTaskEACNull() ? ((decimal?)null) : new decimal?(row.TaskEAC));
			result.TaskIsEffortDriven = row.TaskIsEffortDriven;
			result.TaskIsExternal = row.TaskIsExternal;
			result.TaskIsRecurring = row.TaskIsRecurring;
			result.TaskCostVariance = (row.IsTaskCostVarianceNull() ? ((decimal?)null) : new decimal?(row.TaskCostVariance));
			result.TaskCV = (row.IsTaskCVNull() ? ((decimal?)null) : new decimal?(row.TaskCV));
			result.TaskCPI = (row.IsTaskCPINull() ? ((decimal?)null) : new decimal?(row.TaskCPI));
			result.TaskEarlyFinish = (row.IsTaskEarlyFinishNull() ? ((DateTime?)null) : new DateTime?(row.TaskEarlyFinish));
			result.TaskEarlyStart = (row.IsTaskEarlyStartNull() ? ((DateTime?)null) : new DateTime?(row.TaskEarlyStart));
			result.TaskLateFinish = (row.IsTaskLateFinishNull() ? ((DateTime?)null) : new DateTime?(row.TaskLateFinish));
			result.TaskLateStart = (row.IsTaskLateStartNull() ? ((DateTime?)null) : new DateTime?(row.TaskLateStart));
			result.TaskSV = (row.IsTaskSVNull() ? ((decimal?)null) : new decimal?(row.TaskSV));
			result.TaskWorkVariance = (row.IsTaskWorkVarianceNull() ? ((decimal?)null) : new decimal?(row.TaskWorkVariance));
			result.TaskIgnoresResourceCalendar = row.TaskIgnoresResourceCalendar;
			result.TaskClientUniqueId = row.TaskClientUniqueId;
			result.TaskIsMarked = row.TaskIsMarked;
			result.TaskIsActive = row.TaskIsActive;
			result.TaskIsManuallyScheduled = row.TaskIsManuallyScheduled;
			result.TaskCreatedRevisionCounter = row.TaskCreatedRevisionCounter;
			result.TaskModifiedRevisionCounter = row.TaskModifiedRevisionCounter;
			result.TaskCreatedDate = row.TaskCreatedDate;
			result.TaskModifiedDate = row.TaskModifiedDate;
			result.TaskHyperLinkFriendlyName = (row.IsTaskHyperLinkFriendlyNameNull() ? null : row.TaskHyperLinkFriendlyName);
			result.TaskHyperLinkAddress = (row.IsTaskHyperLinkAddressNull() ? null : row.TaskHyperLinkAddress);
			result.TaskHyperLinkSubAddress = (row.IsTaskHyperLinkSubAddressNull() ? null : row.TaskHyperLinkSubAddress);
			result.TaskStatusManagerUID = row.TaskStatusManagerUID;
			yield return result;
		}
	}

	private IEnumerable<ReportingProjectInfo3UdtRecord> ConvertToProjectRecordsCollection3(ReportingProjectCoreDataset.ProjectCoreDataDataTable projectDataTable)
	{
		ReportingProjectInfo3UdtRecord result = new ReportingProjectInfo3UdtRecord();
		foreach (ReportingProjectCoreDataset.ProjectCoreDataRow row in projectDataTable)
		{
			result.ProjectUID = row.ProjectUID;
			result.ProjectName = row.ProjectName;
			result.ProjectIdentifier = (row.IsProjectIdentifierNull() ? null : row.ProjectIdentifier);
			result.ProjectAuthorName = (row.IsProjectAuthorNameNull() ? null : row.ProjectAuthorName);
			result.ProjectOwnerResourceUID = row.ProjectOwnerResourceUID;
			result.ProjectManagerName = (row.IsProjectManagerNameNull() ? null : row.ProjectManagerName);
			result.ProjectType = row.ProjectType;
			result.ProjectStartDate = (row.IsProjectStartDateNull() ? ((DateTime?)null) : new DateTime?(row.ProjectStartDate));
			result.ProjectFinishDate = (row.IsProjectFinishDateNull() ? ((DateTime?)null) : new DateTime?(row.ProjectFinishDate));
			result.ProjectStatusDate = (row.IsProjectStatusDateNull() ? ((DateTime?)null) : new DateTime?(row.ProjectStatusDate));
			result.ProjectLastPublishedDate = (row.IsProjectLastPublishedDateNull() ? ((DateTime?)null) : new DateTime?(row.ProjectLastPublishedDate));
			result.ProjectWorkspaceInternalHRef = (row.IsProjectWorkspaceInternalHRefNull() ? null : row.ProjectWorkspaceInternalHRef);
			result.ProjectWbsIsStale = row.ProjectWbsIsStale;
			result.ProjectEarnedValueIsStale = row.ProjectEarnedValueIsStale;
			result.ProjectRollupsAreStale = row.ProjectRollupsAreStale;
			result.ProjectHierarchyNotSynchronized = row.ProjectHierarchyNotSynchronized;
			result.ProjectCalculationsAreStale = row.ProjectCalculationsAreStale;
			result.ProjectGhostTaskAreStale = row.ProjectGhostTaskAreStale;
			result.ProjectCurrency = row.ProjectCurrency;
			result.ProjectCategoryName = (row.IsProjectCategoryNameNull() ? null : row.ProjectCategoryName);
			result.ProjectCompanyName = (row.IsProjectCompanyNameNull() ? null : row.ProjectCompanyName);
			result.ProjectKeywords = (row.IsProjectKeywordsNull() ? null : row.ProjectKeywords);
			result.ProjectSubject = (row.IsProjectSubjectNull() ? null : row.ProjectSubject);
			result.ProjectTitle = (row.IsProjectTitleNull() ? null : row.ProjectTitle);
			result.ProjectDescription = (row.IsProjectDescriptionNull() ? null : row.ProjectDescription);
			result.ProjectCreatedRevisionCounter = row.ProjectCreatedRevisionCounter;
			result.ProjectModifiedRevisionCounter = row.ProjectModifiedRevisionCounter;
			result.ProjectCreatedDate = row.ProjectCreatedDate;
			result.ProjectModifiedDate = row.ProjectModifiedDate;
			result.ProjectVisibilityMode = row.ProjectVisibilityMode;
			result.ProjectUtilizationType = row.ProjectUtilizationType;
			result.ProjectUtilizationDate = (row.IsProjectUtilizationDateNull() ? ((DateTime?)null) : new DateTime?(row.ProjectUtilizationDate));
			yield return result;
		}
	}

	internal void InsertTasksData(Guid projectUID, ReportingProjectData projectData, ref string transferPhase)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Inserting new tasks non-time-phased data for ProjectUID={0}", new object[1] { projectUID }));
		try
		{
			if (projectData.m_insertedTasksData.TaskData.Count > 0)
			{
				transferPhase = "InsertedTasksData";
				InsertNewProjectTasks(ConvertToRecordsCollection(projectData.m_insertedTasksData.TaskData));
			}
			if (projectData.m_insertedTaskBaselineData.TaskBaselineData.Count > 0)
			{
				transferPhase = "InsertedTaskBaselineData";
				TransferDataTableUsingSproc(projectData.m_insertedTaskBaselineData.TaskBaselineData, "MSP_Epm_InsertTaskBaseline2");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void UpdateProjectCustomFieldData(ReportingProjectData projectData, ref string transferPhase)
	{
		try
		{
			if (projectData.m_customFieldValuesDeletedProjectCode != null && projectData.m_customFieldValuesDeletedProjectCode.CustomFieldDeletedData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesDeletedProjectCode";
				m_reportingCustomFieldValuesDal.DeleteCustomFieldValues(projectData.m_customFieldValuesDeletedProjectCode);
			}
			if (projectData.m_customFieldValuesDeletedAssignmentCode != null && projectData.m_customFieldValuesDeletedAssignmentCode.CustomFieldDeletedData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesDeletedAssignmentCode";
				m_reportingCustomFieldValuesDal.DeleteCustomFieldValues(projectData.m_customFieldValuesDeletedAssignmentCode);
			}
			if (projectData.m_customFieldValuesDeletedTaskCode != null && projectData.m_customFieldValuesDeletedTaskCode.CustomFieldDeletedData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesDeletedTaskCode";
				m_reportingCustomFieldValuesDal.DeleteCustomFieldValues(projectData.m_customFieldValuesDeletedTaskCode);
			}
			if (projectData.m_customFieldValuesProjectCode != null && projectData.m_customFieldValuesProjectCode.CustomFieldCodeData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesProjectCode";
				m_reportingCustomFieldValuesDal.TransferCustomFieldCodeData(projectData.m_customFieldValuesProjectCode);
			}
			if (projectData.m_customFieldValuesProjectDate != null && projectData.m_customFieldValuesProjectDate.CustomFieldDateTimeData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesProjectDate";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(projectData.m_customFieldValuesProjectDate);
			}
			if (projectData.m_customFieldValuesProjectDuration != null && projectData.m_customFieldValuesProjectDuration.CustomFieldDecimalData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesProjectDuration";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(projectData.m_customFieldValuesProjectDuration);
			}
			if (projectData.m_customFieldValuesProjectFlag != null && projectData.m_customFieldValuesProjectFlag.CustomFieldBooleanData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesProjectFlag";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(projectData.m_customFieldValuesProjectFlag);
			}
			if (projectData.m_customFieldValuesProjectNumber != null && projectData.m_customFieldValuesProjectNumber.CustomFieldDecimalData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesProjectNumber";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(projectData.m_customFieldValuesProjectNumber);
			}
			if (projectData.m_customFieldValuesProjectText != null && projectData.m_customFieldValuesProjectText.CustomFieldStringData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesProjectText";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(projectData.m_customFieldValuesProjectText);
			}
			if (projectData.m_customFieldValuesAssignmentCode != null && projectData.m_customFieldValuesAssignmentCode.CustomFieldCodeData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesAssignmentCode";
				m_reportingCustomFieldValuesDal.TransferCustomFieldCodeData(projectData.m_customFieldValuesAssignmentCode);
			}
			if (projectData.m_customFieldValuesAssignmentDate != null && projectData.m_customFieldValuesAssignmentDate.CustomFieldDateTimeData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesAssignmentDate";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(projectData.m_customFieldValuesAssignmentDate);
			}
			if (projectData.m_customFieldValuesAssignmentDuration != null && projectData.m_customFieldValuesAssignmentDuration.CustomFieldDecimalData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesAssignmentDuration";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(projectData.m_customFieldValuesAssignmentDuration);
			}
			if (projectData.m_customFieldValuesAssignmentFlag != null && projectData.m_customFieldValuesAssignmentFlag.CustomFieldBooleanData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesAssignmentFlag";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(projectData.m_customFieldValuesAssignmentFlag);
			}
			if (projectData.m_customFieldValuesAssignmentNumber != null && projectData.m_customFieldValuesAssignmentNumber.CustomFieldDecimalData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesAssignmentNumber";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(projectData.m_customFieldValuesAssignmentNumber);
			}
			if (projectData.m_customFieldValuesAssignmentText != null && projectData.m_customFieldValuesAssignmentText.CustomFieldStringData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesAssignmentText";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(projectData.m_customFieldValuesAssignmentText);
			}
			if (projectData.m_customFieldValuesTaskCode != null && projectData.m_customFieldValuesTaskCode.CustomFieldCodeData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesTaskCode";
				m_reportingCustomFieldValuesDal.TransferCustomFieldCodeData(projectData.m_customFieldValuesTaskCode);
			}
			if (projectData.m_customFieldValuesTaskDate != null && projectData.m_customFieldValuesTaskDate.CustomFieldDateTimeData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesTaskDate";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(projectData.m_customFieldValuesTaskDate);
			}
			if (projectData.m_customFieldValuesTaskDuration != null && projectData.m_customFieldValuesTaskDuration.CustomFieldDecimalData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesTaskDuration";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(projectData.m_customFieldValuesTaskDuration);
			}
			if (projectData.m_customFieldValuesTaskFlag != null && projectData.m_customFieldValuesTaskFlag.CustomFieldBooleanData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesTaskFlag";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(projectData.m_customFieldValuesTaskFlag);
			}
			if (projectData.m_customFieldValuesTaskNumber != null && projectData.m_customFieldValuesTaskNumber.CustomFieldDecimalData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesTaskNumber";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(projectData.m_customFieldValuesTaskNumber);
			}
			if (projectData.m_customFieldValuesTaskText != null && projectData.m_customFieldValuesTaskText.CustomFieldStringData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesTaskText";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(projectData.m_customFieldValuesTaskText);
			}
		}
		catch (Exception)
		{
			_dal.Context.Error.SendTraceTag(947154540u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] TransferCustomFieldData failed on phase: " + transferPhase);
			throw;
		}
	}

	internal void UpdateResPlanCustomFieldData(ReportingResourcePlanData resPlanData, ref string transferPhase)
	{
		try
		{
			if (resPlanData.m_customFieldValuesDeleted.CustomFieldDeletedData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesDeleted";
				m_reportingCustomFieldValuesDal.DeleteCustomFieldValues(resPlanData.m_customFieldValuesDeleted);
			}
			if (resPlanData.m_customFieldValuesCode.CustomFieldCodeData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesCode";
				m_reportingCustomFieldValuesDal.TransferCustomFieldCodeData(resPlanData.m_customFieldValuesCode);
			}
			if (resPlanData.m_customFieldValuesDate.CustomFieldDateTimeData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesDate";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(resPlanData.m_customFieldValuesDate);
			}
			if (resPlanData.m_customFieldValuesDuration.CustomFieldDecimalData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesDuration";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(resPlanData.m_customFieldValuesDuration);
			}
			if (resPlanData.m_customFieldValuesFlag.CustomFieldBooleanData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesFlag";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(resPlanData.m_customFieldValuesFlag);
			}
			if (resPlanData.m_customFieldValuesNumber.CustomFieldDecimalData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesNumber";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(resPlanData.m_customFieldValuesNumber);
			}
			if (resPlanData.m_customFieldValuesText.CustomFieldStringData.Rows.Count > 0)
			{
				transferPhase = "CustomFieldValuesText";
				m_reportingCustomFieldValuesDal.TransferCustomFieldScalarData(resPlanData.m_customFieldValuesText);
			}
		}
		catch (Exception)
		{
			_dal.Context.Error.SendTraceTag(947154538u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] TransferResourcePlanAssignmentData failed on phase: " + transferPhase);
			throw;
		}
	}

	internal void DeleteAssignmentsTimephasedData(Guid projectUID, ReportingProjectData projectData, ref string transferPhase)
	{
		if (projectData.m_assignmentGuidListForTimephasedDataChanges != null && projectData.m_assignmentGuidListForTimephasedDataChanges.AssignmentUidList.Count > 0)
		{
			transferPhase = "Clean TimephasedAssignmentsData";
			IEnumerable<Guid> itemUIDs = from ReportingAssignmentListDataSet.AssignmentUidListRow rows in projectData.m_assignmentGuidListForTimephasedDataChanges.AssignmentUidList
				select rows.AssignmentUID;
			DeleteReportingRows(delegate(ISet<Guid> list)
			{
				_dal.Reporting.ReportingProject.BulkDeleteAssignmentByDay(projectUID, list);
			}, itemUIDs);
		}
		if (projectData.m_projSummaryAssignmentGuidListForTimephasedDataChanges != null && projectData.m_projSummaryAssignmentGuidListForTimephasedDataChanges.AssignmentUidList.Count > 0)
		{
			transferPhase = "ProjSummaryAssignmentGuidListForTimephasedDataChanges";
			IEnumerable<Guid> itemUIDs2 = from ReportingAssignmentListDataSet.AssignmentUidListRow rows in projectData.m_projSummaryAssignmentGuidListForTimephasedDataChanges.AssignmentUidList
				select rows.AssignmentUID;
			DeleteReportingRows(delegate(ISet<Guid> list)
			{
				_dal.Reporting.ReportingProject.BulkDeleteAssignmentByDay(projectUID, list);
			}, itemUIDs2);
		}
		if (projectData.m_assignmentGuidListForTimephasedBaselineDataChanges != null && projectData.m_assignmentGuidListForTimephasedBaselineDataChanges.AssignmentBaselineDataset.Count > 0)
		{
			transferPhase = "DeleteAssignmentBaselineByDay";
			TransferDataTableUsingSproc(projectData.m_assignmentGuidListForTimephasedBaselineDataChanges.AssignmentBaselineDataset, "MSP_Epm_DeleteAssignmentBaselineByDay");
		}
		if (projectData.m_changedAssignmentBudgetBaselineData != null && projectData.m_changedAssignmentBudgetBaselineData.AssignmentCoreBudgetBaselineData.Count > 0)
		{
			DataTable uidListDataTable = GetUidListDataTable(projectData.m_changedAssignmentBudgetBaselineData.AssignmentCoreBudgetBaselineData, "AssignmentUID");
			if (uidListDataTable.Rows.Count > 0)
			{
				transferPhase = "DeleteAssignmentBaselineByDay";
				TransferDataTableUsingSproc(uidListDataTable, "MSP_Epm_DeleteAssignmentBaselineByDay");
			}
		}
		if (projectData.m_taskWithFixedCost == null || projectData.m_taskWithFixedCost.TaskUidList.Count <= 0)
		{
			return;
		}
		transferPhase = "Clean TimephasedFixedCostAssignmentsData";
		if (!AddCleanFixedCostAssignmentsByDayDatabaseUpgrade.IsInstalled(_dal))
		{
			string cmdText = "\r\n   DECLARE @AssignmentUID uniqueidentifier\r\n   SELECT @AssignmentUID = FixedCostAssignmentUID FROM pjrep.MSP_TVF_EpmTask(@siteId) WHERE ProjectUID=@ProjectUID AND TaskUID=@TaskUID\r\n\r\n   DELETE FROM pjrep.MSP_TVF_EpmAssignmentByDay(@siteId)\r\n   WHERE\r\n      ProjectUID        = @ProjectUID\r\n      AND AssignmentUID = @AssignmentUID\r\n";
			{
				foreach (ReportingTaskUidPKListDataSet.TaskUidListRow taskUid in projectData.m_taskWithFixedCost.TaskUidList)
				{
					SqlCommand cmd = new SqlCommand(cmdText);
					try
					{
						cmd.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input));
						cmd.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter("@TaskUID", taskUid.TaskUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input));
						_dal.RunInActiveSession(delegate(IProjectServerSqlSession session)
						{
							session.ExecuteCommandNonQuery(cmd);
						});
					}
					finally
					{
						if (cmd != null)
						{
							((IDisposable)cmd).Dispose();
						}
					}
				}
				return;
			}
		}
		TransferDataTableUsingSproc(projectData.m_taskWithFixedCost.TaskUidList, "MSP_Epm_CleanFixedCostAssignmentByDay");
	}

	internal void SaveProjectFinalAdjustments(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_SaveProjectFinalAdjustments", sqlParameter);
	}

	internal void DeleteUnassignedAssignmentsTimephasedData(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_DeleteUnassignedAssignmentsTimephasedData", sqlParameter);
	}

	internal void UpdateAssignmentsTimephasedData(Guid projectUID, ReportingProjectData projectData, ReportingData timephasedReportingData, int pageSize, ref string transferPhase, Action<string, int> logProjStats, ref TaskByDayCache taskByDayLeafs)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Updating assignments time-phased data for ProjectUID={0}", new object[1] { projectUID }));
		try
		{
			TimephasedDataSync[] array = new TimephasedDataSync[4]
			{
				new AssignmentsTimephasedDataSync(projectUID, projectData, timephasedReportingData, this, _dal.Context, logProjStats, ref taskByDayLeafs),
				new AssignmentsBudgetTimephasedDataSync(projectUID, projectData, timephasedReportingData, this, _dal.Context, logProjStats, ref taskByDayLeafs),
				new AssignmentBaselinesTimephasedDataSync(projectUID, projectData, timephasedReportingData, this, _dal.Context, logProjStats),
				new AssignmentBudgetBaselinesTimephasedDataSync(projectUID, projectData, timephasedReportingData, this, _dal.Context, logProjStats)
			};
			TimephasedDataSync[] array2 = array;
			foreach (TimephasedDataSync timephasedDataSync in array2)
			{
				timephasedDataSync.PerformSync();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static bool IsFastReportingPublishEnabled()
	{
		return !SPKillSwitch.IsActivated(new Guid("1EDB20B2-9D88-440A-AAA8-F114B16AA189"), "3/1/2017", "ProjectServer_FastReportingPublishKillSwitch");
	}

	private void DeleteReportingRows(Action<ISet<Guid>> deleteMethod, IEnumerable<Guid> itemUIDs)
	{
		_dal.Context.Error.SendTraceTag(20767841u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Deleting {0} reporting items, limit {1}", itemUIDs.Count(), 1000);
		List<Guid> source = itemUIDs.OrderBy((Guid id) => new SqlGuid(id)).ToList();
		IEnumerable<Guid> enumerable;
		for (int num = 0; num < source.Count(); num += enumerable.Count())
		{
			enumerable = source.Skip(num).Take(1000);
			for (int num2 = 3; num2 > 0; num2--)
			{
				try
				{
					deleteMethod(enumerable.ToSet());
				}
				catch (SqlException ex)
				{
					if (!ex.IsDeadlockError() || num2 <= 0)
					{
						throw;
					}
					Thread.Sleep(100);
					continue;
				}
				break;
			}
		}
	}

	internal void DeleteTasksTimephasedData(Guid projectUID, ReportingProjectData projectData, ref string transferPhase)
	{
		if (projectData.m_taskGuidListForTimephasedDataChanges.TaskUidList.Count > 0)
		{
			transferPhase = "TaskGuidListForTimephasedDataChanges";
			IEnumerable<Guid> itemUIDs = from ReportingTaskListDataSet.TaskUidListRow rows in projectData.m_taskGuidListForTimephasedDataChanges.TaskUidList
				select rows.TaskUID;
			DeleteReportingRows(delegate(ISet<Guid> list)
			{
				_dal.Reporting.ReportingProject.BulkDeleteTaskByDay(projectUID, list);
			}, itemUIDs);
		}
		if (projectData.m_taskBaselineWithFixedCost != null && projectData.m_taskBaselineWithFixedCost.TaskBaselineDataset.Count > 0)
		{
			transferPhase = "Clean AssignmentBaselineTimephasedFixedCost";
			IEnumerable<int> enumerable = (from ReportingBaselineTaskUidPKListDataSet.TaskBaselineDatasetRow rows in projectData.m_taskBaselineWithFixedCost.TaskBaselineDataset
				select rows.BaselineNumber).Distinct();
			foreach (int baseline in enumerable)
			{
				_dal.Context.Error.SendTraceTag(20767842u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Deleting for baseline {0}", baseline);
				IEnumerable<ReportingBaselineTaskUidPKListDataSet.TaskBaselineDatasetRow> source = projectData.m_taskBaselineWithFixedCost.TaskBaselineDataset.Cast<ReportingBaselineTaskUidPKListDataSet.TaskBaselineDatasetRow>();
				Func<ReportingBaselineTaskUidPKListDataSet.TaskBaselineDatasetRow, bool> predicate = (ReportingBaselineTaskUidPKListDataSet.TaskBaselineDatasetRow rows) => rows.BaselineNumber == baseline;
				IEnumerable<Guid> itemUIDs2 = from rows in source.Where(predicate)
					select rows.TaskUID;
				DeleteReportingRows(delegate(ISet<Guid> list)
				{
					_dal.Reporting.ReportingProject.BulkDeleteFixedCostAssignmentBaselineByDay(projectUID, list, baseline);
				}, itemUIDs2);
			}
		}
		if (projectData.m_taskGuidListForTimephasedBaselineDataChanges.TaskBaselineDataset.Count > 0)
		{
			transferPhase = "DeleteTaskBaselineByDay";
			IEnumerable<int> enumerable2 = (from ReportingBaselineTaskUidListDataSet.TaskBaselineDatasetRow rows in projectData.m_taskGuidListForTimephasedBaselineDataChanges.TaskBaselineDataset
				select rows.BaselineNumber).Distinct();
			foreach (int baseline2 in enumerable2)
			{
				_dal.Context.Error.SendTraceTag(20767843u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Deleting for baseline {0}", baseline2);
				IEnumerable<ReportingBaselineTaskUidListDataSet.TaskBaselineDatasetRow> source2 = projectData.m_taskGuidListForTimephasedBaselineDataChanges.TaskBaselineDataset.Cast<ReportingBaselineTaskUidListDataSet.TaskBaselineDatasetRow>();
				Func<ReportingBaselineTaskUidListDataSet.TaskBaselineDatasetRow, bool> predicate2 = (ReportingBaselineTaskUidListDataSet.TaskBaselineDatasetRow rows) => rows.BaselineNumber == baseline2;
				IEnumerable<Guid> itemUIDs3 = from rows in source2.Where(predicate2)
					select rows.TaskUID;
				DeleteReportingRows(delegate(ISet<Guid> list)
				{
					_dal.Reporting.ReportingProject.BulkDeleteTaskBaselineByDay(projectUID, list, baseline2);
				}, itemUIDs3);
			}
		}
		if (projectData.m_changedTaskBudgetBaselineData == null || projectData.m_changedTaskBudgetBaselineData.TaskBaselineData.Count <= 0)
		{
			return;
		}
		DataTable uidListDataTable = GetUidListDataTable(projectData.m_changedTaskBudgetBaselineData.TaskBaselineData, "TaskUID");
		if (uidListDataTable.Rows.Count <= 0)
		{
			return;
		}
		transferPhase = "DeleteTaskBaselineByDay";
		IEnumerable<int> enumerable3 = (from ReportingTaskBudgetBaselineDataSet.TaskBaselineDataRow rows in projectData.m_changedTaskBudgetBaselineData.TaskBaselineData
			select rows.BaselineNumber).Distinct();
		foreach (int baseline3 in enumerable3)
		{
			_dal.Context.Error.SendTraceTag(20767872u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Deleting for baseline {0}", baseline3);
			IEnumerable<ReportingTaskBudgetBaselineDataSet.TaskBaselineDataRow> source3 = projectData.m_changedTaskBudgetBaselineData.TaskBaselineData.Cast<ReportingTaskBudgetBaselineDataSet.TaskBaselineDataRow>();
			Func<ReportingTaskBudgetBaselineDataSet.TaskBaselineDataRow, bool> predicate3 = (ReportingTaskBudgetBaselineDataSet.TaskBaselineDataRow rows) => rows.BaselineNumber == baseline3;
			IEnumerable<Guid> itemUIDs4 = from rows in source3.Where(predicate3)
				select rows.TaskUID;
			DeleteReportingRows(delegate(ISet<Guid> list)
			{
				_dal.Reporting.ReportingProject.BulkDeleteTaskBaselineByDay(projectUID, list, baseline3);
			}, itemUIDs4);
		}
	}

	internal void UpdateTasksTimephasedData(Guid projectUID, ReportingProjectData projectData, ReportingData timephasedReportingData, int pageSize, ref string transferPhase, Action<string, int> logProjStats, out List<List<Guid>> taskBatchList, ref TaskByDayCache taskByDayLeafs)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Updating tasks time-phased data for ProjectUID={0}", new object[1] { projectUID }));
		try
		{
			HashSet<Guid> tasksWithFixedCost = ((projectData.m_taskWithFixedCost == null || projectData.m_taskWithFixedCost.TaskUidList == null) ? null : new HashSet<Guid>(from ReportingTaskUidPKListDataSet.TaskUidListRow row in projectData.m_taskWithFixedCost.TaskUidList.Rows
				select row.TaskUID));
			Dictionary<Guid, HashSet<int>> tasksWithFixedCost2 = ((projectData.m_taskBaselineWithFixedCost == null || projectData.m_taskBaselineWithFixedCost.TaskBaselineDataset.Count <= 0) ? null : GetBaselineTasksWithFixedCosts(projectData.m_taskBaselineWithFixedCost.TaskBaselineDataset));
			TimephasedDataSync[] array = new TimephasedDataSync[3]
			{
				new TasksTimephasedDataSync(projectUID, projectData, tasksWithFixedCost, timephasedReportingData, this, _dal.Context, logProjStats, ref taskByDayLeafs),
				new TaskBaselinesTimephasedDataSync(projectUID, projectData, tasksWithFixedCost2, timephasedReportingData, this, _dal.Context, logProjStats),
				new TaskBudgetBaselinesTimephasedDataSync(projectUID, projectData, timephasedReportingData, this, _dal.Context, logProjStats)
			};
			TimephasedDataSync[] array2 = array;
			foreach (TimephasedDataSync timephasedDataSync in array2)
			{
				timephasedDataSync.PerformSync();
			}
			taskBatchList = array[0].TaskBatchList;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void UpdateTasksWorkCostTimephasedData(Guid projectUID, List<List<Guid>> taskBatchList)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		if (!taskBatchList.Any())
		{
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Updating tasks work and cost time-phased  data for ProjectUID={0}", new object[1] { projectUID }));
		try
		{
			_dal.Transact(delegate
			{
				string sqlCommandString = string.Format(CultureInfo.InvariantCulture, "\r\n                    SET NOCOUNT ON\r\n                    CREATE TABLE #T0 (SiteID UNIQUEIDENTIFIER, ProjectUID UNIQUEIDENTIFIER, TaskUID UNIQUEIDENTIFIER)\r\n                    CREATE CLUSTERED INDEX IDX_C_T0 ON #T0(SiteID, ProjectUID, TaskUID)\r\n                    INSERT INTO #T0\r\n                        SELECT\r\n                          T.SiteId,\r\n                          T.ProjectUID,\r\n                          T.TaskUID\r\n                        FROM {0}.MSP_TVF_EpmTask(@siteId) AS T\r\n                        INNER JOIN @tasksNeedUpdate TN\r\n                        ON T.SiteId = @siteId AND T.TaskUID = TN.Item\r\n                        WHERE\r\n                            T.TaskIsSummary = 0\r\n                            AND T.ProjectUID = @ProjectUID\r\n                    CREATE TABLE #T1 (SiteID UNIQUEIDENTIFIER, ProjectUID UNIQUEIDENTIFIER, TaskUID UNIQUEIDENTIFIER)\r\n                    CREATE CLUSTERED INDEX IDX_C_T1 ON #T1(SiteID, ProjectUID, TaskUID)\r\n                    INSERT INTO #T1\r\n                        SELECT\r\n                          T.SiteId,\r\n                          T.ProjectUID,\r\n                          T.TaskUID\r\n                        FROM {0}.MSP_TVF_EpmTask(@siteId) AS T\r\n                        INNER JOIN @tasksNeedUpdate TN\r\n                        ON T.SiteId = @siteId AND T.TaskUID = TN.Item\r\n                        WHERE\r\n                            T.TaskIsSummary = 1\r\n                            AND T.ProjectUID = @ProjectUID\r\n                    CREATE TABLE #T2 (SiteID UNIQUEIDENTIFIER, ProjectUID UNIQUEIDENTIFIER,ParentID UNIQUEIDENTIFIER, TaskUID UNIQUEIDENTIFIER)\r\n                    CREATE CLUSTERED INDEX IDX_C_T2 ON #T2(SiteID, ProjectUID, ParentID, TaskUID)\r\n                    INSERT INTO #T2\r\n                        SELECT\r\n                          T1.SiteID AS SiteID,\r\n                          CT.ProjectUID AS ProjectUID,\r\n                          T1.TaskUID AS ParentID,\r\n                          CT.TaskUID AS TaskUID\r\n                        FROM #T1 T1\r\n                        OUTER APPLY {0}.MFN_Epm_GetChildrenActiveTasks(@siteId, @ProjectUID, T1.TaskUID) AS CT\r\n                        WHERE CT.ProjectUID = @ProjectUID\r\n                    UPDATE TD\r\n                    SET TD.TaskCost = ISNULL(S.TaskCost, 0),\r\n                        TD.TaskActualCost = ISNULL(S.TaskActualCost, 0),\r\n                        TD.TaskWork = ISNULL(S.TaskWork, 0),\r\n                        TD.TaskOvertimeWork = ISNULL(S.TaskOvertimeWork, 0),\r\n                        TD.TaskActualWork = ISNULL(S.TaskActualWork, 0),\r\n                        TD.TaskBudgetCost = ISNULL(S.TaskBudgetCost, 0),\r\n                        TD.TaskBudgetWork = ISNULL(S.TaskBudgetWork, 0),\r\n                        TD.TaskResourcePlanWork = ISNULL(S.TaskResourcePlanWork, 0)\r\n                    FROM {0}.MSP_TVF_EpmTaskByDay(@siteId) TD\r\n                    INNER JOIN #T0\r\n                    ON #T0.SiteID = TD.SiteID AND #T0.ProjectUID = TD.ProjectUID AND #T0.TaskUID = TD.TaskUID\r\n                    INNER JOIN\r\n                    (\r\n                        SELECT\r\n                          TDD.ProjectUID,\r\n                          TDD.TaskUID,\r\n                          TDD.TimeByDay,\r\n                          SUM (ISNULL(AD.AssignmentCost, 0)) AS TaskCost,\r\n                          SUM (ISNULL(AD.AssignmentActualCost, 0)) AS TaskActualCost,\r\n                          SUM (ISNULL(AD.AssignmentWork, 0)) AS TaskWork,\r\n                          SUM (ISNULL(AD.AssignmentOvertimeWork, 0)) AS TaskOvertimeWork,\r\n                          SUM (ISNULL(AD.AssignmentActualWork, 0)) AS TaskActualWork,\r\n                          SUM (ISNULL(AD.AssignmentBudgetCost, 0)) AS TaskBudgetCost,\r\n                          SUM (ISNULL(AD.AssignmentBudgetWork, 0)) AS TaskBudgetWork,\r\n                          SUM (ISNULL(AD.AssignmentResourcePlanWork, 0)) AS TaskResourcePlanWork\r\n                        FROM {0}.MSP_TVF_EpmTaskByDay(@siteId) TDD\r\n                        INNER JOIN #T0\r\n                        ON #T0.SiteID = TDD.SiteID AND #T0.ProjectUID = TDD.ProjectUID AND #T0.TaskUID = TDD.TaskUID\r\n                        INNER JOIN {0}.MSP_TVF_EpmAssignmentByDay(@siteId) AS AD\r\n                        ON  AD.SiteId = #T0.SiteID\r\n                            AND AD.ProjectUID = #T0.ProjectUID\r\n                            AND AD.TaskUID = #T0.TaskUID\r\n                            AND AD.TimeByDay = TDD.TimeByDay\r\n                        GROUP BY TDD.ProjectUID, TDD.TaskUID, TDD.TimeByDay\r\n                    ) AS S\r\n                    ON  S.ProjectUID = TD.ProjectUID\r\n                        AND S.TaskUID = TD.TaskUID\r\n                        AND S.TimeByDay = TD.TimeByDay\r\n                    WHERE TD.ProjectUID = @ProjectUID\r\n                    UPDATE TD\r\n                    SET TD.TaskCost = S.TaskCost,\r\n                        TD.TaskActualCost = S.TaskActualCost,\r\n                        TD.TaskWork = S.TaskWork,\r\n                        TD.TaskOvertimeWork = S.TaskOvertimeWork,\r\n                        TD.TaskActualWork = S.TaskActualWork,\r\n                        TD.TaskBudgetCost = S.TaskBudgetCost,\r\n                        TD.TaskBudgetWork = S.TaskBudgetWork,\r\n                        TD.TaskResourcePlanWork = S.TaskResourcePlanWork\r\n                    FROM {0}.MSP_TVF_EpmTaskByDay(@siteId) TD\r\n                    INNER JOIN #T1\r\n                    ON #T1.SiteID = TD.SiteID AND #T1.ProjectUID = TD.ProjectUID AND #T1.TaskUID = TD.TaskUID\r\n                    INNER JOIN\r\n                    (\r\n                        SELECT\r\n                          TDD.ProjectUID,\r\n                          TDD.TaskUID,\r\n                          TDD.TimeByDay,\r\n                          SUM (ISNULL(AD.AssignmentCost, 0)) AS TaskCost,\r\n                          SUM (ISNULL(AD.AssignmentActualCost, 0)) AS TaskActualCost,\r\n                          SUM (ISNULL(AD.AssignmentWork, 0)) AS TaskWork,\r\n                          SUM (ISNULL(AD.AssignmentOvertimeWork, 0)) AS TaskOvertimeWork,\r\n                          SUM (ISNULL(AD.AssignmentActualWork, 0)) AS TaskActualWork,\r\n                          SUM (ISNULL(AD.AssignmentBudgetCost, 0)) AS TaskBudgetCost,\r\n                          SUM (ISNULL(AD.AssignmentBudgetWork, 0)) AS TaskBudgetWork,\r\n                          SUM (ISNULL(AD.AssignmentResourcePlanWork, 0)) AS TaskResourcePlanWork\r\n                        FROM {0}.MSP_TVF_EpmTaskByDay(@siteId) TDD\r\n                        INNER JOIN  #T1\r\n                        ON #T1.SiteID = TDD.SiteID AND #T1.ProjectUID = TDD.ProjectUID AND #T1.TaskUID = TDD.TaskUID\r\n                        INNER JOIN #T2 ON #T1.SiteID = #T2.SiteID and #T1.TaskUID = #T2.ParentID\r\n                        INNER JOIN {0}.MSP_TVF_EpmAssignmentByDay(@siteId) AS AD\r\n                        ON  AD.SiteId = #T2.SiteID\r\n                            AND AD.ProjectUID = #T2.ProjectUID\r\n                            AND AD.TaskUID = #T2.TaskUID\r\n                            AND AD.TimeByDay = TDD.TimeByDay\r\n                        GROUP BY TDD.ProjectUID, TDD.TaskUID, TDD.TimeByDay\r\n                    ) AS S\r\n                    ON  S.ProjectUID = TD.ProjectUID\r\n                        AND S.TaskUID = TD.TaskUID\r\n                        AND S.TimeByDay = TD.TimeByDay\r\n                    WHERE TD.ProjectUID = @ProjectUID\r\n                    SET NOCOUNT OFF\r\n                    DROP TABLE #T0  DROP TABLE #T1 DROP TABLE #T2", new object[1] { _dal.Reporting.SchemaName });
				foreach (List<Guid> taskBatch in taskBatchList)
				{
					ULS.SendTraceTag(18958479u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Begin Incremental updating tasks work and cost time-phased  data for ProjectUID={0}, batchSize={1}", projectUID, taskBatch.Count());
					SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@siteId", _dal.Context.Site.ID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
					SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
					SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@tasksNeedUpdate", DAL.SubDal.IEnumerableToSqlDataRecords(taskBatch, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
					using (SqlCommand sqlCommand = CreateSqlCommand(sqlCommandString, sqlParameter, sqlParameter2, sqlParameter3))
					{
						ExecuteSqlCommandNoResult(sqlCommand);
					}
					ULS.SendTraceTag(18958480u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Complete Incremental updating tasks work and cost time-phased  data for ProjectUID={0}, batchSize={1}", projectUID, taskBatch.Count());
				}
			}, delegate
			{
				_dal.Context.Error.SendTraceTag(17609180u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Failed to update task work and cost by day");
			}, IsolationLevel.Serializable);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void UpdateTasksWorkCostSummaryTimephasedData(Guid projectUID, List<List<Guid>> taskBatchList)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		if (!taskBatchList.Any())
		{
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Updating tasks work and cost time-phased summary data for ProjectUID={0}", new object[1] { projectUID }));
		try
		{
			_dal.Transact(delegate
			{
				foreach (List<Guid> taskBatch in taskBatchList)
				{
					ULS.SendTraceTag(20252673u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Begin Summary updating tasks work and cost time-phased  data for ProjectUID={0}, batchSize={1}", projectUID, taskBatch.Count());
					SetTaskWorkCostByDaySummaries(projectUID, taskBatch.ToSet());
					ULS.SendTraceTag(20252674u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Complete Summary updating tasks work and cost time-phased  data for ProjectUID={0}, batchSize={1}", projectUID, taskBatch.Count());
				}
			}, delegate
			{
				_dal.Context.Error.SendTraceTag(20252675u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Failed to update task summary work and cost by day");
			}, IsolationLevel.Serializable);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static Dictionary<Guid, HashSet<int>> GetBaselineTasksWithFixedCosts(ReportingBaselineTaskUidPKListDataSet.TaskBaselineDatasetDataTable table)
	{
		Dictionary<Guid, HashSet<int>> dictionary = new Dictionary<Guid, HashSet<int>>();
		foreach (ReportingBaselineTaskUidPKListDataSet.TaskBaselineDatasetRow row in table.Rows)
		{
			if (dictionary.TryGetValue(row.TaskUID, out var value))
			{
				value.Add(row.BaselineNumber);
				continue;
			}
			HashSet<int> hashSet = new HashSet<int>();
			hashSet.Add(row.BaselineNumber);
			value = hashSet;
			dictionary.Add(row.TaskUID, value);
		}
		return dictionary;
	}

	internal void SaveResourcePlanTimephasedData(Guid projectUID, ReportingResourcePlanData resPlanData, ref string transferPhase, int pageSize, Action<string, int> logResStats)
	{
		int num = 0;
		ReportingData reportingData = new ReportingData(_dal, projectUID, isResourcePlan: true, bUseProjectResources: false);
		Guid projectSummaryTask = Guid.Empty;
		_dal.Operational.Project.GetProjectSummaryTask(projectUID, ref projectSummaryTask);
		Guid[] arrayFromDataTable = GetArrayFromDataTable(resPlanData.m_resourcePlanAssignmentGuidListForTimephasedDataChanges.AssignmentUidList, "AssignmentUID");
		for (int i = 0; i < arrayFromDataTable.Length; i += pageSize)
		{
			Guid[] array = new Guid[(i + pageSize < arrayFromDataTable.Length) ? pageSize : (arrayFromDataTable.Length - i)];
			Array.ConstrainedCopy(arrayFromDataTable, i, array, 0, array.Length);
			ReportingAssignmentResourcePlanTimephasedDataSet assignmentResourcePlanTimephasedDataSet = reportingData.GetAssignmentResourcePlanTimephasedDataSet(array, 1440);
			if (assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData.Count <= 0)
			{
				continue;
			}
			num += assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData.Count;
			for (int j = 0; j < assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData.Count; j++)
			{
				assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData[j].TaskUID = projectSummaryTask;
			}
			_dal.BeginTransaction();
			try
			{
				if (!reportingData.ReportingTPRollupFeatureEnabled)
				{
					TransferDataTableUsingSproc(assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData, "MSP_Epm_InsertResourcePlanAssignmentByDay2", new List<string>
					{
						assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData.AssignmentResourcePlanModifiedDateColumn.ColumnName,
						assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData.FiscalPeriodUIDColumn.ColumnName
					});
				}
				else
				{
					TransferDataTableUsingSproc(assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData, "MSP_Epm_InsertResourcePlanAssignmentByDay3", new List<string> { assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData.AssignmentResourcePlanModifiedDateColumn.ColumnName });
				}
				_dal.CommitTransaction();
			}
			catch
			{
				_dal.RollbackTransaction();
				throw;
			}
			_dal.Context.Error.SendTraceTag(959996470u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Resource Plan " + transferPhase + ": Page {0} transfered.", new object[1] { i / pageSize + 1 }));
		}
		logResStats?.Invoke("TimephasedResourcePlanAssignmentsDataRows", num);
	}

	private Guid[] GetArrayFromDataTable(DataTable dataTable, string guidColumnName)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		int count = dataTable.Rows.Count;
		int num = dataTable.Columns.IndexOf(guidColumnName);
		if (num < 0)
		{
			throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Cannot extract GUID array from the table {0} because the wrong column is indicated ({1}).", new object[2] { dataTable.TableName, guidColumnName }));
		}
		Guid[] array = new Guid[count];
		for (int i = 0; i < count; i++)
		{
			ref Guid reference = ref array[i];
			reference = (Guid)dataTable.Rows[i][num];
		}
		return array;
	}

	private static DataTable GetUidListDataTable(DataTable baselineData, string columnName)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("ProjectUID", typeof(Guid));
		dataTable.Columns.Add(columnName, typeof(Guid));
		dataTable.Columns.Add("BaselineNumber", typeof(int));
		for (int i = 0; i < baselineData.Rows.Count; i++)
		{
			DataRow dataRow = baselineData.Rows[i];
			dataTable.Rows.Add((Guid)dataRow[2], (Guid)dataRow[1], (int)dataRow[0]);
		}
		return dataTable;
	}

	internal bool IsNewProject(Guid projectUID)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@IsKnownProject", false, SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_IsAKnownProject", sqlParameter, sqlParameter2);
		return !(bool)sqlParameter2.Value;
	}

	private void TransferProjectHierarchy(Guid projectUID, ReportingProjectData projectData, bool fIsANewProject)
	{
		if (projectData.m_projectHierarchyDeletedData != null && projectData.m_projectHierarchyDeletedData.Tables.Count > 0 && projectData.m_projectHierarchyDeletedData.Tables[0].Rows.Count > 0)
		{
			TransferDataTableUsingSproc(projectData.m_projectHierarchyDeletedData.Tables[0], "MSP_Epm_DeleteProjectHierarchy");
		}
		if (projectData.m_projectHierarchyData.Tables[0].Rows.Count > 0)
		{
			TransferDataTableUsingSproc(projectData.m_projectHierarchyData.Tables[0], "MSP_Epm_UpdateProjectHierarchy");
		}
	}

	public DBRevision GetReportingLastKnownProjectRevision(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RevisionRank", 0, SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@RevisionCounter", 0, SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@SummaryRevisionCounter", 0, SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_GetLastKnownProjectRevision", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		int revisionRank = ((sqlParameter2.Value == DBNull.Value) ? (-1) : ((int)sqlParameter2.Value));
		int num = ((sqlParameter3.Value == DBNull.Value) ? (-1) : ((int)sqlParameter3.Value));
		int summaryRevisionCounter = ((sqlParameter4.Value == DBNull.Value) ? num : ((int)sqlParameter4.Value));
		return new DBRevision(revisionRank, num, summaryRevisionCounter);
	}

	internal void SaveReportingLastKnownProjectRevision(Guid projectUid, DBRevision transferRevision)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RevisionRank", transferRevision.RevisionRank, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@RevisionCounter", transferRevision.RevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@SummaryRevisionCounter", transferRevision.SummaryRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_SetLastKnownProjectRevision", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public DBRevision GetReportingLastKnownResourcePlanRevision(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RevisionRank", 0, SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@RevisionCounter", 0, SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_GetLastKnownResourcePlanRevision", sqlParameter, sqlParameter2, sqlParameter3);
		if (sqlParameter2.Value == DBNull.Value || sqlParameter3.Value == DBNull.Value)
		{
			return new DBRevision(0, -1, -1);
		}
		return new DBRevision((int)sqlParameter2.Value, (int)sqlParameter3.Value, -1);
	}

	internal void SaveReportingLastKnownResourcePlanRevision(Guid projectUid, DBRevision transferRevision)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RevisionRank", transferRevision.RevisionRank, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@RevisionCounter", transferRevision.RevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_SetLastKnownResourcePlanRevision", sqlParameter, sqlParameter2, sqlParameter3);
	}

	internal void AggregateTimesheetProject(Guid periodUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PeriodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_AggregateTimesheetProject", sqlParameter);
	}

	internal string GetTimesheetProjectName()
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetProjectName", 0, SqlDbType.NVarChar, 255, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_GetTimesheetProjectName", sqlParameter);
		if (sqlParameter.Value == DBNull.Value)
		{
			return "";
		}
		return (string)sqlParameter.Value;
	}

	internal Guid GetTaskUIDForAdminClassTask(Guid periodUid, Guid classUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PeriodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ClassUID", classUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@TaskUID", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_GetTaskUIDForAdminClassTask", sqlParameter, sqlParameter2, sqlParameter3);
		return (Guid)sqlParameter3.Value;
	}

	public void InsertSolutionCommitedData(ReportingProjectCommitDataSet committedDecisions)
	{
		if (committedDecisions.CommittedDecisionsData.Count > 0)
		{
			TransferDataTableUsingSproc(committedDecisions.CommittedDecisionsData, "MSP_Epm_InsertProjectCommitData");
		}
	}

	public void ClearSolutionCommittedDecisionsNoResult(Guid[] projectsList)
	{
		if (projectsList.Length >= 1)
		{
			ExecuteStoredProcedureNoResult("MSP_Epm_ClearSolutionCommittedDecisions", DAL.SubDal.CreateStoredProcedureParameter("@ProjectUIDsList", PSDBUtility.GuidArrayToCommaDelimitedString(projectsList), DbType.String, ParameterDirection.Input));
		}
	}

	public bool WillValidationTakeLongForProject(Guid projectUID)
	{
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "select [{0}].MFN_Epm_WillValidationTakeLongForProject(@siteId, @ProjectUID)", new object[1] { _store.GetSchemaName(_dal) });
			sqlCommand.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter("@siteId", _dal.Context.Site.ID, DbType.Guid, ParameterDirection.Input));
			sqlCommand.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUID, DbType.Guid, ParameterDirection.Input));
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandTimeout = _dal.Context.SqlCommandTimeout;
			using IProjectServerDataReader projectServerDataReader = ExecuteCommandDataReader(sqlCommand);
			if (projectServerDataReader.Read())
			{
				return projectServerDataReader.GetInt32(0) == 1;
			}
		}
		return false;
	}

	public ReportingProjectCommitDataSet GetReportingProjectCommitData(Guid? ProjectUID)
	{
		ReportingProjectCommitDataSet reportingProjectCommitDataSet = null;
		reportingProjectCommitDataSet = new ReportingProjectCommitDataSet();
		FillTypedDataSet(reportingProjectCommitDataSet, new string[1] { "CommittedDecisionsData" }, "MSP_Epm_ReadProjectCommitData", DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", (!ProjectUID.HasValue) ? DBNull.Value : ((object)ProjectUID), DbType.Guid, ParameterDirection.Input));
		return reportingProjectCommitDataSet;
	}

	public void UpdateAllProjectsWithDefaultEpt(Guid defaultEptUid, string defaultEptName)
	{
		ExecuteStoredProcedureNoResult("MSP_Epm_UpdateAllProjectsWithDefaultEpt", DAL.SubDal.CreateStoredProcedureParameter("@DefaultEptUid", defaultEptUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@DefaultEptName", defaultEptName, SqlDbType.NVarChar, 255, ParameterDirection.Input));
	}

	public new bool CheckProjectHasNullOwnerWssItems(Guid projUid)
	{
		if (CheckProjectOwnerNullWssItemsDatabaseUpgrade.IsInstalled(_dal))
		{
			return base.CheckProjectHasNullOwnerWssItems(projUid);
		}
		string cmdText = "\r\nIF EXISTS (\r\n    SELECT IssueUniqueId from pjrep.MSP_TVF_WssIssue(@siteId)\r\n        WHERE ProjectUID = @projUid \r\n        AND Owner IS NOT NULL \r\n        AND OwnerUserClaimsAccount IS NULL\r\n        ) OR\r\n   EXISTS (\r\n    SELECT RiskUniqueID from pjrep.MSP_TVF_WssRisk(@siteId)\r\n        WHERE ProjectUID = @projUid \r\n        AND Owner IS NOT NULL \r\n        AND OwnerUserClaimsAccount IS NULL\r\n        )\r\n    SELECT 1\r\nELSE\r\n    SELECT 0\r\n";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter("@ProjUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input));
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], sqlCommand);
		return (int)dataSet.Tables[0].Rows[0][0] == 1;
	}

	public new DataSet GetProjectsWithNullOwnerWssItems()
	{
		if (CheckProjectOwnerNullWssItemsDatabaseUpgrade.IsInstalled(_dal))
		{
			return base.GetProjectsWithNullOwnerWssItems();
		}
		string cmdText = "\r\nDECLARE @projectNeedsBackFill pjpub.UniqueGuidArray\r\n\r\nINSERT INTO @projectNeedsBackFill\r\n    SELECT DISTINCT ProjectUid from pjrep.MSP_TVF_WssIssue(@siteId)\r\n        WHERE Owner IS NOT NULL and OwnerUserClaimsAccount IS NULL\r\n    UNION \r\n        SELECT DISTINCT ProjectUid from pjrep.MSP_TVF_WssRisk(@siteId)\r\n        WHERE Owner IS NOT NULL and OwnerUserClaimsAccount IS NULL\r\n\r\n\r\nSELECT Item FROM @projectNeedsBackFill\r\n";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], sqlCommand);
		return dataSet;
	}

	public new DataSet ExportIssuesRisksDeliverablesDocuments(string resClaims)
	{
		if (!AddOwnerUserClaimsAccountDatabaseUpgrade.IsInstalled(_dal))
		{
			return base.ExportIssuesRisksDeliverablesDocuments(resClaims);
		}
		string cmdText = "\r\nDECLARE @resUid uniqueidentifier\r\n\r\n-- get resource id corresponding to the passed in claims\r\nSET @resUid = (SELECT RES_UID\r\nFROM pjpub.MSP_TVF_RESOURCES_#NOLOCK(@siteId) \r\nWHERE WRES_CLAIMS_ACCOUNT = @resClaims)\r\n\r\nDECLARE @Projects AS TABLE\r\n(\r\nPROJ_UID uniqueidentifier,\r\nPROJ_NAME nvarchar(255)\r\n);\r\n\r\nINSERT INTO @Projects\r\nSELECT PROJ_UID, PROJ_NAME\r\nFROM pjpub.MSP_TVF_PROJECTS_#NOLOCK(@siteId) \r\nWHERE WRES_UID = @resUid\r\n\r\n-- Issues\r\nDECLARE @Issues AS TABLE\r\n(IssueUniqueID uniqueidentifier);\r\n\r\nINSERT INTO @Issues\r\nSELECT IssueUniqueID\r\nFROM pjrep.MSP_TVF_WssIssue(@siteId) I\r\n  WHERE I.AssignedToUserClaimsAccount = @resClaims OR I.CreateByUserClaimsAccount = @resClaims OR I.ModifiedByUserClaimsAccount = @resClaims OR I.OwnerUserClaimsAccount = @resClaims OR ProjectUID IN (SELECT PROJ_UID FROM @Projects)\r\n\r\nSELECT\r\n  ProjectUID AS ProjectId,\r\n  P.PROJ_NAME AS ProjectName,\r\n  I.IssueUniqueID AS IssueUniqueId,\r\n  IssueID as IssueId,\r\n  Title,\r\n  AssignedToResource,\r\n  AssignedToUserClaimsAccount,\r\n  NumberOfAttachments,\r\n  DueDate,\r\n  Category,\r\n  I.Status,\r\n  I.Priority,\r\n  I.Owner,\r\n  I.OwnerUserClaimsAccount,\r\n  Discussion,\r\n  Resolution,\r\n  IsFolder,\r\n  ItemRelativeUrlPath,\r\n  CreateByResource AS CreatedByResource,\r\n  CreateByUserClaimsAccount AS CreatedByUserClaimsAccount,\r\n  CreatedDate,\r\n  ModifiedByResource,\r\n  ModifiedByUserClaimsAccount,\r\n  ModifiedDate\r\nFROM pjrep.MSP_TVF_WssIssue(@siteId) I\r\nINNER JOIN @Issues I2 ON I.IssueUniqueID = I2.IssueUniqueID\r\nLEFT JOIN pjpub.MSP_TVF_PROJECTS_#NOLOCK(@siteId) P ON P.PROJ_UID = I.ProjectUID\r\n\r\n\r\n-- Risks\r\nDECLARE @Risks AS TABLE\r\n(RiskUniqueID uniqueidentifier);\r\n\r\nINSERT INTO @Risks\r\nSELECT RiskUniqueID\r\nFROM pjrep.MSP_TVF_WssRisk(@siteId) R\r\n  WHERE R.AssignedToUserClaimsAccount = @resClaims OR R.CreateByUserClaimsAccount = @resClaims OR R.ModifiedByUserClaimsAccount = @resClaims OR R.OwnerUserClaimsAccount = @resClaims OR ProjectUID IN (SELECT PROJ_UID FROM @Projects)\r\n\r\nSELECT\r\n  ProjectUID AS ProjectId,\r\n  P.PROJ_NAME AS ProjectName,\r\n  R.RiskUniqueID AS RiskUniqueId,\r\n  RiskID as IssueId,\r\n  Title,\r\n  AssignedToResource,\r\n  AssignedToUserClaimsAccount,\r\n  NumberOfAttachments,\r\n  DueDate,\r\n  Probability,\r\n  Impact,\r\n  Exposure,\r\n  Cost,\r\n  CostExposure,\r\n  Category,\r\n  R.Status,\r\n  R.Owner,\r\n  R.OwnerUserClaimsAccount,\r\n  Description,\r\n  MitigationPlan,\r\n  ContingencyPlan,\r\n  TriggerTask,\r\n  TriggerDescription,\r\n  NumberOfAttachments,\r\n  IsFolder,\r\n  ItemRelativeUrlPath,\r\n  CreateByResource AS CreatedByResource,\r\n  CreateByUserClaimsAccount AS CreatedByUserClaimsAccount,\r\n  CreatedDate,\r\n  ModifiedByResource,\r\n  ModifiedByUserClaimsAccount,\r\n  ModifiedDate\r\nFROM pjrep.MSP_TVF_WssRisk(@siteId) R\r\n  INNER JOIN @Risks R2 ON R.RiskUniqueID = R2.RiskUniqueID\r\n  LEFT JOIN pjpub.MSP_TVF_PROJECTS_#NOLOCK(@siteId) P ON P.PROJ_UID = ProjectUID\r\n\r\n\r\n-- Deliverables\r\nDECLARE @Deliverables AS TABLE\r\n(DeliverableUniqueID uniqueidentifier);\r\n\r\nINSERT INTO @Deliverables\r\nSELECT DeliverableUniqueID\r\nFROM pjrep.MSP_TVF_WssDeliverable(@siteId) D\r\n  WHERE D.CreateByUserClaimsAccount = @resClaims OR D.ModifiedByUserClaimsAccount = @resClaims OR ProjectUID IN (SELECT PROJ_UID FROM @Projects)\r\n\r\nSELECT\r\n  ProjectUID AS ProjectId,\r\n  P.PROJ_NAME AS ProjectName,\r\n  D.DeliverableUniqueID AS DeliverableUniqueId,\r\n  DeliverableID as DeliverableId,\r\n  Title,\r\n  Description,\r\n  StartDate,\r\n  FinishDate,\r\n  IsFolder,\r\n  ItemRelativeUrlPath,\r\n  CreateByResource AS CreatedByResource,\r\n  CreateByUserClaimsAccount AS CreatedByUserClaimsAccount,\r\n  CreatedDate,\r\n  ModifiedByResource,\r\n  ModifiedByUserClaimsAccount,\r\n  ModifiedDate\r\nFROM pjrep.MSP_TVF_WssDeliverable(@siteId) D\r\n  INNER JOIN @Deliverables D2 ON D.DeliverableUniqueID = D2.DeliverableUniqueID\r\n  LEFT JOIN pjpub.MSP_TVF_PROJECTS_#NOLOCK(@siteId) P ON P.PROJ_UID = ProjectUID\r\n\r\n-- Documents\r\nDECLARE @Documents AS TABLE\r\n(DocumentUniqueID uniqueidentifier);\r\n\r\nINSERT INTO @Documents\r\nSELECT DocumentUniqueID\r\nFROM pjrep.MSP_TVF_WssDocument(@siteId) D\r\n  WHERE D.CreateByUserClaimsAccount = @resClaims OR D.ModifiedByUserClaimsAccount = @resClaims OR ProjectUID IN (SELECT PROJ_UID FROM @Projects)\r\n\r\nSELECT\r\n  ProjectUID AS ProjectId,\r\n  P.PROJ_NAME AS ProjectName,\r\n  D.DocumentUniqueID AS DocumentUniqueId,\r\n  DocumentID as DocumentId,\r\n  Title,\r\n  IsFolder,\r\n  ItemRelativeUrlPath,  \r\n  CreateByResource AS CreatedByResource,\r\n  CreateByUserClaimsAccount AS CreatedByUserClaimsAccount,\r\n  CreatedDate,\r\n  ModifiedByResource,\r\n  ModifiedByUserClaimsAccount,\r\n  ModifiedDate\r\nFROM pjrep.MSP_TVF_WssDocument(@siteId) D\r\n  INNER JOIN @Documents D2 ON D.DocumentUniqueID = D2.DocumentUniqueID\r\n  LEFT JOIN pjpub.MSP_TVF_PROJECTS_#NOLOCK(@siteId) P ON P.PROJ_UID = ProjectUID\r\n\r\n-- All issues, risks, deliverables, documents that this user can see on export\r\n DECLARE @IRDD AS TABLE\r\n(EntityUniqueId uniqueidentifier);\r\n\r\nINSERT INTO @IRDD\r\nSELECT IssueUniqueID FROM @Issues\r\nUNION\r\nSELECT RiskUniqueID FROM @Risks\r\nUNION\r\nSELECT DeliverableUniqueID FROM @Deliverables\r\nUNION\r\nSELECT DocumentUniqueID FROM @Documents\r\n\r\nDECLARE @IRDDProjAll AS TABLE\r\n(\r\nEntityUniqueId uniqueidentifier,\r\nTitle nvarchar(255)\r\n);\r\n\r\nINSERT INTO @IRDDProjAll\r\nSELECT IssueUniqueID, Title FROM pjrep.MSP_TVF_WssIssue(@siteId)\r\nUNION\r\nSELECT RiskUniqueID, Title FROM pjrep.MSP_TVF_WssRisk(@siteId)\r\nUNION\r\nSELECT DeliverableUniqueID, Title FROM pjrep.MSP_TVF_WssDeliverable(@siteId)\r\nUNION\r\nSELECT DocumentUniqueID, Title FROM pjrep.MSP_TVF_WssDocument(@siteId)\r\nUNION\r\nSELECT PROJ_UID, PROJ_NAME FROM pjpub.MSP_TVF_PROJECTS_#NOLOCK(@siteId)\r\n\r\n\r\n-- List Item Association\r\nSELECT\r\n  ProjectUID AS ProjectId,\r\n  IRDDProjAll3.Title AS ProjectName,\r\n  ListItemUID AS ListItemId,\r\n  IRDDProjAll1.Title AS ListItemName,\r\n  RelatedProjectUID AS RelatedProjectId,\r\n  IRDDProjAll4.Title AS RelatedProjectName,\r\n  RelatedItemUID AS RelatedItemId,\r\n  IRDDProjAll2.Title AS RelatedItemTitle,\r\n  LIA.RelationshipTypeID AS RelationshipTypeId,\r\n  RT.Description AS RelationshipDescription\r\nFROM pjrep.MSP_TVF_WssListItemAssociation(@siteId) LIA\r\n  JOIN pjrep.MSP_TVF_WssRelationshipType(@siteId) RT \r\n  ON LIA.RelationshipTypeID = RT.RelationshipTypeID\r\n  LEFT JOIN @IRDDProjAll IRDDProjAll1 ON IRDDProjAll1.EntityUniqueId = ListItemUID\r\n  LEFT JOIN @IRDDProjAll IRDDProjAll2 ON IRDDProjAll2.EntityUniqueId = RelatedItemUID\r\n  LEFT JOIN @IRDDProjAll IRDDProjAll3 ON IRDDProjAll3.EntityUniqueId = ProjectUID\r\n  LEFT JOIN @IRDDProjAll IRDDProjAll4 ON IRDDProjAll4.EntityUniqueId = RelatedProjectUID\r\n  LEFT JOIN @Projects P1 ON P1.PROJ_UID = ProjectUID\r\n  LEFT JOIN @Projects P2 ON P2.PROJ_UID = RelatedProjectUID\r\n  WHERE ProjectUID IN (SELECT PROJ_UID FROM @Projects) OR RelatedProjectUID IN (SELECT PROJ_UID FROM @Projects) OR ListItemUID IN (SELECT EntityUniqueId FROM @IRDD) OR RelatedItemUID IN (SELECT EntityUniqueId FROM @IRDD)\r\n";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter("@resClaims", resClaims, SqlDbType.NVarChar, 255, ParameterDirection.Input));
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], sqlCommand);
		dataSet.Tables[0].TableName = "Issues";
		dataSet.Tables[1].TableName = "Risks";
		dataSet.Tables[2].TableName = "Deliverables";
		dataSet.Tables[3].TableName = "Documents";
		dataSet.Tables[4].TableName = "ListItemAssociations";
		return dataSet;
	}
}
