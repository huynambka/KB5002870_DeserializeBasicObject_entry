using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Reporting.ReportingSystemMetadata;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ReportingPlatformReaderDal : ReportingPlatformReaderDalBase
{
	internal ReportingPlatformReaderDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
		if (store != DataStoreEnum.ReportingStore)
		{
			throw new ArgumentException("ReportingPlatformReaderDal can only be created on Reporting Store. This is a request to create ReportingPlatformReaderDal on " + store);
		}
	}

	internal Microsoft.Office.Project.Server.Library.Project.ProjectType GetProjectData(Guid projectUID, ReportingProjectData prjData, DBRevision reportingLastKnownRevisionCounter, Microsoft.Office.Project.Server.BusinessLayer.Reporting reporting, bool isFullRefresh, bool isSummaryPublish)
	{
		Microsoft.Office.Project.Server.Library.Project.ProjectType result = Microsoft.Office.Project.Server.Library.Project.ProjectType.Void;
		prjData.m_projectData = _dal.Operational.Project.GetProjectData(projectUID);
		if (!isSummaryPublish)
		{
			Guid guid = new Guid("9b128c36-7dc3-4d94-b236-85a686a0a1b8");
			if (SPKillSwitch.IsActivated(guid, "5/22/2017", "ProjectHierarchyReportingPublish ignores rev counter") || !ReportPublishHierarchyRevCounterDatabaseUpgrade.IsInstalled(_dal))
			{
				prjData.m_projectHierarchyData = _dal.Operational.Project.GetProjectHierarchyUpdatedPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
			}
			else
			{
				prjData.m_projectHierarchyData = _dal.Operational.Project.GetProjectHierarchyUpdated(projectUID);
			}
			prjData.m_projectHierarchyDeletedData = (isFullRefresh ? null : _dal.Operational.Project.GetProjectHierarchyDeletedPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter));
			if (prjData.m_projectHierarchyDeletedData != null)
			{
				prjData.m_projectHierarchyDeletedData.Locale = CultureInfo.InvariantCulture;
			}
		}
		if (prjData.m_projectData != null && prjData.m_projectData.ProjectCoreData.Count > 0)
		{
			string projectWorkspaceInternalHRef = reporting.GetProjectWorkspaceInternalHRef(projectUID);
			if (string.IsNullOrEmpty(projectWorkspaceInternalHRef))
			{
				prjData.m_projectData.ProjectCoreData[0].SetProjectWorkspaceInternalHRefNull();
			}
			else
			{
				prjData.m_projectData.ProjectCoreData[0].ProjectWorkspaceInternalHRef = projectWorkspaceInternalHRef;
			}
			if (!prjData.m_projectData.ProjectCoreData[0].IsProjectTypeNull())
			{
				result = (Microsoft.Office.Project.Server.Library.Project.ProjectType)prjData.m_projectData.ProjectCoreData[0].ProjectType;
			}
		}
		return result;
	}

	internal void GetDeletedAssignmentsData(Guid projectUID, ReportingProjectData prjData, DBRevision reportingLastKnownRevisionCounter, bool isFullRefresh)
	{
		if (isFullRefresh)
		{
			prjData.m_deletedRegularAssignmentsList = null;
			prjData.m_deletedRegularAssignmentBaselineData = null;
		}
		else
		{
			prjData.m_deletedRegularAssignmentsList = _dal.Operational.Assignment.GetDeletedAssignmentsPostRevisionTyped(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
			prjData.m_deletedRegularAssignmentBaselineData = _dal.Operational.Assignment.GetDeletedAssignmentBaselineDataPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		}
		CalculateGeneratedAssignmentsNonTimephased(projectUID, prjData);
	}

	internal void GetDeletedTasksData(Guid projectUID, ReportingProjectData prjData, DBRevision reportingLastKnownRevisionCounter, bool isFullRefresh)
	{
		if (isFullRefresh)
		{
			prjData.m_deletedTasksList = null;
			prjData.m_deletedTaskBaselineData = null;
		}
		else
		{
			prjData.m_deletedTasksList = _dal.Operational.Task.GetDeletedTasksPostRevisionTyped(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
			prjData.m_deletedTaskBaselineData = _dal.Operational.Task.GetDeletedTaskBaselineDataPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		}
		CalculateGeneratedBaselineAssignmentsNonTimephased(projectUID, prjData);
	}

	internal void GetUpdatedAssignmentsData(Guid projectUID, ReportingProjectData prjData, DBRevision reportingLastKnownRevisionCounter, bool isFullRefresh)
	{
		prjData.m_changedAssignmentsBudgetData = _dal.Operational.Assignment.GetChangedAssignmentBudgetDataPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_changedAssignmentBudgetBaselineData = _dal.Operational.Assignment.GetChangedAssignmentBudgetBaselineDataPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		if (isFullRefresh)
		{
			prjData.m_updatedAssignmentsData = null;
			prjData.m_updatedAssignmentBaselineData = null;
		}
		else
		{
			prjData.m_updatedAssignmentsData = _dal.Operational.Assignment.GetUpdatedAssignmentDataPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
			prjData.m_updatedAssignmentBaselineData = _dal.Operational.Assignment.GetUpdatedAssignmentBaselineDataPostRevision2(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		}
	}

	internal void GetInsertedAssignmentsData(Guid projectUID, ReportingProjectData prjData, DBRevision reportingLastKnownRevisionCounter)
	{
		prjData.m_insertedAssignmentsData = _dal.Operational.Assignment.GetInsertedAssignmentDataPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_insertedAssignmentBaselineData = _dal.Operational.Assignment.GetInsertedAssignmentBaselineDataPostRevision2(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
	}

	internal void GetUpdatedTasksData(Guid projectUID, ReportingProjectData prjData, DBRevision reportingLastKnownRevisionCounter, bool isFullRefresh)
	{
		prjData.m_updatedTaskPositionalFields = _dal.Operational.Project.GetTaskPositionalFieldsPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_changedTasksBudgetData = _dal.Operational.Task.GetChangedTaskBudgetDataPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_changedTaskBudgetBaselineData = _dal.Operational.Task.GetChangedTaskBudgetBaselineDataPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		if (isFullRefresh)
		{
			prjData.m_updatedTasksData = null;
			prjData.m_updatedTaskBaselineData = null;
			prjData.m_updatedTaskStatusManagerData = null;
			return;
		}
		prjData.m_updatedTasksData = _dal.Operational.Task.GetUpdatedTaskDataPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_updatedTaskBaselineData = _dal.Operational.Task.GetUpdatedTaskBaselineDataPostRevision2(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		if (!FixupTaskStatusManagerEpmTaskDatabaseUpgrade.IsInstalled(_dal))
		{
			return;
		}
		try
		{
			prjData.m_updatedTaskStatusManagerData = _dal.Operational.Task.GetUpdatedTaskStatusManagerDataPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		}
		catch
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Unexpected, "GetUpdatedTaskStatusManagerDataPostRevision failed for ProjectUID: {0}", projectUID);
		}
	}

	internal void GetInsertedTasksData(Guid projectUID, ReportingProjectData prjData, DBRevision reportingLastKnownRevisionCounter)
	{
		prjData.m_insertedTasksData = _dal.Operational.Task.GetInsertedTaskDataPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_insertedTaskBaselineData = _dal.Operational.Task.GetInsertedTaskBaselineDataPostRevision2(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
	}

	internal void GetOnlyProjectCustomFieldsValues(Guid projectUID, ReportingProjectData prjData, int summaryRevisionCounter)
	{
		if (ShouldUseNewReportingSprocToReadNullCustomFieldValuesAsDeleted(_dal))
		{
			prjData.m_customFieldValuesDeletedProjectCode = _dal.Operational.Project.GetProjectCF_ValueDeleted(projectUID, summaryRevisionCounter);
		}
		else
		{
			prjData.m_customFieldValuesDeletedProjectCode = _dal.Operational.Project.GetProjectCF_ValueDeleted_Obsolete(projectUID, summaryRevisionCounter);
		}
		prjData.m_customFieldValuesProjectCode = _dal.Operational.Project.GetProjectCF_CODEValues(projectUID, summaryRevisionCounter);
		prjData.m_customFieldValuesProjectDate = _dal.Operational.Project.GetProjectCF_DATEValues(projectUID, summaryRevisionCounter);
		prjData.m_customFieldValuesProjectDuration = _dal.Operational.Project.GetProjectCF_DURATIONValues(projectUID, summaryRevisionCounter);
		prjData.m_customFieldValuesProjectFlag = _dal.Operational.Project.GetProjectCF_FLAGValues(projectUID, summaryRevisionCounter);
		prjData.m_customFieldValuesProjectNumber = _dal.Operational.Project.GetProjectCF_NUMBERValues(projectUID, summaryRevisionCounter);
		prjData.m_customFieldValuesProjectText = _dal.Operational.Project.GetProjectCF_TEXTValues(projectUID, summaryRevisionCounter);
	}

	internal void GetProjectCustomFieldsValues(Guid projectUID, ReportingProjectData prjData, DBRevision reportingLastKnownRevisionCounter)
	{
		GetOnlyProjectCustomFieldsValues(projectUID, prjData, reportingLastKnownRevisionCounter.SummaryRevisionCounter);
		prjData.m_customFieldValuesDeletedAssignmentCode = _dal.Operational.Assignment.GetAssignmentCF_ValueDeleted(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		if (ShouldUseNewReportingSprocToReadNullCustomFieldValuesAsDeleted(_dal))
		{
			prjData.m_customFieldValuesDeletedTaskCode = _dal.Operational.Task.GetTaskCF_ValueDeleted(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		}
		else
		{
			prjData.m_customFieldValuesDeletedTaskCode = _dal.Operational.Task.GetTaskCF_ValueDeleted_Obsolete(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		}
		prjData.m_customFieldValuesAssignmentCode = _dal.Operational.Assignment.GetAssignmentCF_CODEValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_customFieldValuesAssignmentDate = _dal.Operational.Assignment.GetAssignmentCF_DATEValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_customFieldValuesAssignmentDuration = _dal.Operational.Assignment.GetAssignmentCF_DURATIONValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_customFieldValuesAssignmentFlag = _dal.Operational.Assignment.GetAssignmentCF_FLAGValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_customFieldValuesAssignmentNumber = _dal.Operational.Assignment.GetAssignmentCF_NUMBERValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_customFieldValuesAssignmentText = _dal.Operational.Assignment.GetAssignmentCF_TEXTValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_customFieldValuesTaskCode = _dal.Operational.Task.GetTaskCF_CODEValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_customFieldValuesTaskDate = _dal.Operational.Task.GetTaskCF_DATEValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_customFieldValuesTaskDuration = _dal.Operational.Task.GetTaskCF_DURATIONValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_customFieldValuesTaskFlag = _dal.Operational.Task.GetTaskCF_FLAGValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_customFieldValuesTaskNumber = _dal.Operational.Task.GetTaskCF_NUMBERValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_customFieldValuesTaskText = _dal.Operational.Task.GetTaskCF_TEXTValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
	}

	internal void GetDeletedAssignmentsTimephasedData(Guid projectUID, ReportingProjectData prjData, DBRevision reportingLastKnownRevisionCounter)
	{
		prjData.m_assignmentGuidListForTimephasedDataChanges = _dal.Operational.Assignment.GetAssignmentUIDListForTPDataChangesPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter, 0);
		prjData.m_projSummaryAssignmentGuidListForTimephasedDataChanges = _dal.Operational.Assignment.GetAssignmentUIDListForTPDataChangesPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter, 1);
		prjData.m_assignmentGuidListForTimephasedBaselineDataChanges = new ReportingBaselineAssignmentUidListDataSet();
		GetReportingAssignmentUidListDataSet(prjData.m_assignmentGuidListForTimephasedBaselineDataChanges, prjData.m_insertedAssignmentBaselineData.AssignmentBaselineData);
		if (prjData.m_updatedAssignmentBaselineData != null)
		{
			GetReportingAssignmentUidListDataSet(prjData.m_assignmentGuidListForTimephasedBaselineDataChanges, prjData.m_updatedAssignmentBaselineData.AssignmentBaselineData);
		}
	}

	internal void GetDeletedTasksTimephasedData(Guid projectUID, ReportingProjectData prjData, DBRevision reportingLastKnownRevisionCounter)
	{
		prjData.m_taskGuidListForTimephasedDataChanges = _dal.Operational.Task.GetTaskUIDListForTPDataChangesPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		prjData.m_taskGuidListForTimephasedBaselineDataChanges = new ReportingBaselineTaskUidListDataSet();
		GetReportingTaskUidListDataSet(prjData.m_taskGuidListForTimephasedBaselineDataChanges, prjData.m_insertedTaskBaselineData.TaskBaselineData);
		if (prjData.m_updatedTaskBaselineData != null)
		{
			GetReportingTaskUidListDataSet(prjData.m_taskGuidListForTimephasedBaselineDataChanges, prjData.m_updatedTaskBaselineData.TaskBaselineData);
		}
	}

	internal static void CalculateGeneratedAssignmentsNonTimephased(Guid projectUID, ReportingProjectData projectData)
	{
		projectData.m_resetedFixedCostAssignmentsList = new ReportingTaskUidPKListDataSet();
		projectData.m_taskWithFixedCost = new ReportingTaskUidPKListDataSet();
		projectData.m_fixedCostAssignmentsData = new ReportingAssignmentFixedCostDataSet();
		if (projectData.m_insertedTasksData != null)
		{
			for (int i = 0; i < projectData.m_insertedTasksData.TaskData.Rows.Count; i++)
			{
				ReportingTaskCoreDataSet.TaskDataRow taskDataRow = projectData.m_insertedTasksData.TaskData[i];
				if (TransferFixedCostData(projectData, taskDataRow, fIsInsertedTask: true))
				{
					projectData.m_taskWithFixedCost.TaskUidList.AddTaskUidListRow(taskDataRow.ProjectUID, taskDataRow.TaskUID);
				}
			}
		}
		if (projectData.m_updatedTasksData == null)
		{
			return;
		}
		for (int j = 0; j < projectData.m_updatedTasksData.TaskData.Rows.Count; j++)
		{
			ReportingTaskCoreDataSet.TaskDataRow taskDataRow2 = projectData.m_updatedTasksData.TaskData[j];
			if (TransferFixedCostData(projectData, taskDataRow2, fIsInsertedTask: false))
			{
				projectData.m_taskWithFixedCost.TaskUidList.AddTaskUidListRow(taskDataRow2.ProjectUID, taskDataRow2.TaskUID);
			}
		}
	}

	private static bool TransferFixedCostData(ReportingProjectData projectData, ReportingTaskCoreDataSet.TaskDataRow taskRow, bool fIsInsertedTask)
	{
		decimal num;
		if (taskRow.IsTaskFixedCostNull() || taskRow.TaskFixedCost == 0m)
		{
			num = 0m;
		}
		else if (IsFixedCostValueBelowTheZeroThreshold(taskRow.TaskFixedCost))
		{
			ULS.SendTraceTag(6297408u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Unexpected, "The task fixed cost is a very small value less than {0} when it should be 0 [TaskUID:{1}][ProjectUID:{2}][TaskFixedCost:{3}]", 0.005m, taskRow.TaskUID, taskRow.ProjectUID, taskRow.TaskFixedCost);
			num = 0m;
		}
		else
		{
			num = taskRow.TaskFixedCost;
		}
		if (num != 0m)
		{
			ReportingAssignmentFixedCostDataSet.FixedCostAssignmentDataRow fixedCostAssignmentDataRow = projectData.m_fixedCostAssignmentsData.FixedCostAssignmentData.NewFixedCostAssignmentDataRow();
			fixedCostAssignmentDataRow.ProjectUID = taskRow.ProjectUID;
			fixedCostAssignmentDataRow.ResourceUID = Microsoft.Office.Project.Server.Library.Resource.ReportingUnassignedResourceUID;
			fixedCostAssignmentDataRow.TaskUID = taskRow.TaskUID;
			fixedCostAssignmentDataRow.AssignmentCost = num;
			fixedCostAssignmentDataRow.AssignmentActualCost = (taskRow.IsTaskActualFixedCostNull() ? 0m : taskRow.TaskActualFixedCost);
			fixedCostAssignmentDataRow["AssignmentStartDate"] = taskRow["TaskStartDate"];
			fixedCostAssignmentDataRow["AssignmentFinishDate"] = taskRow["TaskFinishDate"];
			fixedCostAssignmentDataRow["AssignmentActualStartDate"] = taskRow["TaskActualStartDate"];
			fixedCostAssignmentDataRow["AssignmentActualFinishDate"] = taskRow["TaskActualFinishDate"];
			fixedCostAssignmentDataRow["AssignmentStartVariance"] = taskRow["TaskStartVariance"];
			fixedCostAssignmentDataRow["AssignmentFinishVariance"] = taskRow["TaskFinishVariance"];
			fixedCostAssignmentDataRow.AssignmentCreatedRevisionCounter = taskRow.TaskCreatedRevisionCounter;
			fixedCostAssignmentDataRow.AssignmentModifiedRevisionCounter = taskRow.TaskModifiedRevisionCounter;
			fixedCostAssignmentDataRow.AssignmentCreatedDate = taskRow.TaskCreatedDate;
			fixedCostAssignmentDataRow.AssignmentModifiedDate = taskRow.TaskModifiedDate;
			projectData.m_fixedCostAssignmentsData.FixedCostAssignmentData.AddFixedCostAssignmentDataRow(fixedCostAssignmentDataRow);
			return true;
		}
		if (!fIsInsertedTask)
		{
			projectData.m_resetedFixedCostAssignmentsList.TaskUidList.AddTaskUidListRow(taskRow.ProjectUID, taskRow.TaskUID);
		}
		return false;
	}

	private static void CalculateGeneratedBaselineAssignmentsNonTimephased(Guid projectUID, ReportingProjectData projectData)
	{
		projectData.m_resetedFixedCostAssignmentBaselineData = new ReportingBaselineDeletedDataSet();
		projectData.m_taskBaselineWithFixedCost = new ReportingBaselineTaskUidPKListDataSet();
		projectData.m_fixedCostAssignmentBaselineData = new ReportingAssignmentFixedCostBaselineDataSet();
		if (projectData.m_insertedTaskBaselineData != null)
		{
			for (int i = 0; i < projectData.m_insertedTaskBaselineData.TaskBaselineData.Rows.Count; i++)
			{
				ReportingTaskCoreBaselineDataSet.TaskBaselineDataRow taskBaselineDataRow = projectData.m_insertedTaskBaselineData.TaskBaselineData[i];
				if (TransferBaselineFixedCostData(projectData, taskBaselineDataRow, fIsInsertedTask: true))
				{
					projectData.m_taskBaselineWithFixedCost.TaskBaselineDataset.AddTaskBaselineDatasetRow(taskBaselineDataRow.ProjectUID, taskBaselineDataRow.TaskUID, taskBaselineDataRow.BaselineNumber);
				}
			}
		}
		if (projectData.m_updatedTaskBaselineData == null)
		{
			return;
		}
		for (int j = 0; j < projectData.m_updatedTaskBaselineData.TaskBaselineData.Rows.Count; j++)
		{
			ReportingTaskCoreBaselineDataSet.TaskBaselineDataRow taskBaselineDataRow2 = projectData.m_updatedTaskBaselineData.TaskBaselineData[j];
			if (TransferBaselineFixedCostData(projectData, taskBaselineDataRow2, fIsInsertedTask: false))
			{
				projectData.m_taskBaselineWithFixedCost.TaskBaselineDataset.AddTaskBaselineDatasetRow(taskBaselineDataRow2.ProjectUID, taskBaselineDataRow2.TaskUID, taskBaselineDataRow2.BaselineNumber);
			}
		}
	}

	private static bool TransferBaselineFixedCostData(ReportingProjectData projectData, ReportingTaskCoreBaselineDataSet.TaskBaselineDataRow taskBaselineRow, bool fIsInsertedTask)
	{
		decimal num;
		if (taskBaselineRow.IsTaskBaselineFixedCostNull() || taskBaselineRow.TaskBaselineFixedCost == 0m)
		{
			num = 0m;
		}
		else if (IsFixedCostValueBelowTheZeroThreshold(taskBaselineRow.TaskBaselineFixedCost))
		{
			ULS.SendTraceTag(6297409u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Unexpected, "The task baseline fixed cost is a very small value less than {0} when it should be 0 [TaskUID:{1}][BaselineNum:{2}][ProjectUID:{3}][TaskFixedCost:{4}]", 0.005m, taskBaselineRow.TaskUID, taskBaselineRow.BaselineNumber, taskBaselineRow.ProjectUID, taskBaselineRow.TaskBaselineFixedCost);
			num = 0m;
		}
		else
		{
			num = taskBaselineRow.TaskBaselineFixedCost;
		}
		if (num != 0m)
		{
			ReportingAssignmentFixedCostBaselineDataSet.AssignmentFixedCostBaselineDataRow assignmentFixedCostBaselineDataRow = projectData.m_fixedCostAssignmentBaselineData.AssignmentFixedCostBaselineData.NewAssignmentFixedCostBaselineDataRow();
			assignmentFixedCostBaselineDataRow.ProjectUID = taskBaselineRow.ProjectUID;
			assignmentFixedCostBaselineDataRow.TaskUID = taskBaselineRow.TaskUID;
			assignmentFixedCostBaselineDataRow.BaselineNumber = taskBaselineRow.BaselineNumber;
			assignmentFixedCostBaselineDataRow.AssignmentBaselineCost = taskBaselineRow.TaskBaselineFixedCost;
			assignmentFixedCostBaselineDataRow["AssignmentBaselineStartDate"] = taskBaselineRow["TaskBaselineStartDate"];
			assignmentFixedCostBaselineDataRow["AssignmentBaselineFinishDate"] = taskBaselineRow["TaskBaselineFinishDate"];
			projectData.m_fixedCostAssignmentBaselineData.AssignmentFixedCostBaselineData.AddAssignmentFixedCostBaselineDataRow(assignmentFixedCostBaselineDataRow);
			return true;
		}
		if (!fIsInsertedTask)
		{
			projectData.m_resetedFixedCostAssignmentBaselineData.DeletedBaselineDataset.AddDeletedBaselineDatasetRow(taskBaselineRow.ProjectUID, taskBaselineRow.TaskUID, taskBaselineRow.BaselineNumber);
		}
		return false;
	}

	private static bool IsFixedCostValueBelowTheZeroThreshold(decimal fixedCostValue)
	{
		return Math.Abs(fixedCostValue) < 0.005m;
	}

	internal void GetResPlanData(Guid projectUID, ReportingResourcePlanData resPlanData, DBRevision reportingLastKnownRevisionCounter)
	{
		_dal.Operational.ResourcePlan.GetResourcePlanDataTyped(projectUID, out resPlanData.m_resourcePlanUtilizationType, out resPlanData.m_resourcePlanUtilizationDate);
	}

	internal void GetResPlanAssignmentsData(Guid projectUID, ReportingResourcePlanData resPlanData, DBRevision reportingLastKnownRevisionCounter, bool isFullRefresh)
	{
		resPlanData.m_insertedResourcePlanAssignmentsData = _dal.Operational.ResourcePlan.GetInsertedResourcePlanDataPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		if (isFullRefresh)
		{
			resPlanData.m_updatedResourcePlanAssignmentsData = null;
			resPlanData.m_deletedResourcePlanAssignmentsList = null;
		}
		else
		{
			resPlanData.m_updatedResourcePlanAssignmentsData = _dal.Operational.ResourcePlan.GetUpdatedResourcePlanDataPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
			resPlanData.m_deletedResourcePlanAssignmentsList = _dal.Operational.ResourcePlan.GetDeletedResourcePlanPostRevisionTyped(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		}
	}

	internal void GetResPlanCustomFieldsValues(Guid projectUID, ReportingResourcePlanData resPlanData, DBRevision reportingLastKnownRevisionCounter)
	{
		resPlanData.m_customFieldValuesDeleted = _dal.Operational.ResourcePlan.GetResourcePlanCF_ValueDeleted(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		resPlanData.m_customFieldValuesCode = _dal.Operational.ResourcePlan.GetResourcePlanCF_CODEValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		resPlanData.m_customFieldValuesDate = _dal.Operational.ResourcePlan.GetResourcePlanCF_DATEValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		resPlanData.m_customFieldValuesDuration = _dal.Operational.ResourcePlan.GetResourcePlanCF_DURATIONValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		resPlanData.m_customFieldValuesFlag = _dal.Operational.ResourcePlan.GetResourcePlanCF_FLAGValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		resPlanData.m_customFieldValuesNumber = _dal.Operational.ResourcePlan.GetResourcePlanCF_NUMBERValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
		resPlanData.m_customFieldValuesText = _dal.Operational.ResourcePlan.GetResourcePlanCF_TEXTValues(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
	}

	internal void ValidateRevisionCounter(Guid projectUID, DBRevision revision)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		_dal.Operational.ResourcePlan.GetLatestRevisionCounter(projectUID, out var revRank, out var revCount);
		if (revision.RevisionRank != revRank)
		{
			throw new ReportException(string.Concat("The revision rank before and after loading resource plan data is not the same. Project UID: '", projectUID, "'. Initial Revision Rank: ", revision.RevisionRank, ". Final Revision Rank: ", revRank));
		}
		if (revision.RevisionCounter != revCount)
		{
			throw new ReportException(string.Concat("The revision counter before and after loading resource plan data is not the same. Project UID: '", projectUID, "'. Initial Revision Counter: ", revision.RevisionCounter, ". Final Revision Counter: ", revCount));
		}
	}

	internal void GetResourcePlanAssignmentsTimephasedData(Guid projectUID, ReportingResourcePlanData resPlanData, DBRevision reportingLastKnownRevisionCounter)
	{
		resPlanData.m_resourcePlanAssignmentGuidListForTimephasedDataChanges = _dal.Operational.ResourcePlan.GetResourcePlanUIDListForTPDataChangesPostRevision(projectUID, reportingLastKnownRevisionCounter.RevisionCounter);
	}

	internal ReportingProjectsListDataSet GetListOfAllProjects()
	{
		return _dal.Operational.Project.GetListOfAllProjects();
	}

	internal DBRevision GetPublishedProjectRevision(Guid projectUID)
	{
		_dal.Operational.Project.GetLatestSummaryRevisionCounter(projectUID, out var sumSeed, out var revRank);
		_dal.Operational.Project.GetLatestRevisionCounter(projectUID, out var revSeed, out revRank);
		return new DBRevision(revRank, revSeed, sumSeed);
	}

	internal DBRevision GetPublishedProjectResourcePlanRevision(Guid projectUID)
	{
		_dal.Operational.ResourcePlan.GetLatestRevisionCounter(projectUID, out var revRank, out var revCount);
		return new DBRevision(revRank, revCount, -1);
	}

	private static void GetReportingTaskUidListDataSet(ReportingBaselineTaskUidListDataSet guidListForTimephasedBaselineDataChanges, DataTable baselineData)
	{
		for (int i = 0; i < baselineData.Rows.Count; i++)
		{
			DataRow dataRow = baselineData.Rows[i];
			guidListForTimephasedBaselineDataChanges.TaskBaselineDataset.AddTaskBaselineDatasetRow((Guid)dataRow[2], (Guid)dataRow[1], (int)dataRow[0], (DateTime)dataRow["TaskBaselineModifiedDate"]);
		}
	}

	private static void GetReportingAssignmentUidListDataSet(ReportingBaselineAssignmentUidListDataSet guidListForTimephasedBaselineDataChanges, DataTable baselineData)
	{
		for (int i = 0; i < baselineData.Rows.Count; i++)
		{
			DataRow dataRow = baselineData.Rows[i];
			guidListForTimephasedBaselineDataChanges.AssignmentBaselineDataset.AddAssignmentBaselineDatasetRow((Guid)dataRow[2], (Guid)dataRow[1], (int)dataRow[0]);
		}
	}

	internal bool GetLookupTableInfoPostRevision(Guid lookupTableGuid, DBRevision reportingLastKnownRevision, out ReportingLookupTableMetadataDataSet lookupTableMetadataDataset, out ReportingLookupTableData lookupTableData)
	{
		DAL dal = _dal;
		try
		{
			dal.BeginTransaction(IsolationLevel.RepeatableRead);
			lookupTableMetadataDataset = dal.LookupTable.GetLookupTableReportingMetadata(lookupTableGuid);
			if (lookupTableMetadataDataset.LookupTableMetadata.Rows.Count == 0)
			{
				lookupTableData = null;
				return false;
			}
			if (lookupTableMetadataDataset.LookupTableMetadata.Rows.Count != 1)
			{
				throw new Exception("Invalid data retrieved for lookup table UID: '" + lookupTableGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "' when calling GetLookupTableMetadata. DataSet row count=" + lookupTableMetadataDataset.LookupTableMetadata.Rows.Count.ToString(CultureInfo.InvariantCulture));
			}
			dal.LookupTable.GetLatestRevisionCounter(lookupTableGuid, out var revRank, out var revCount);
			lookupTableData = new ReportingLookupTableData(new DBRevision(revRank, revCount, -1));
			lookupTableData.m_lookupTableData = dal.LookupTable.GetLookupTableData(lookupTableGuid);
		}
		finally
		{
			dal.RollbackTransaction();
		}
		return true;
	}

	internal bool GetCustomFieldMetadata2(Guid customFieldTypeGuid, out ReportingCustomFieldMetadataDataSet customFieldMetadataData, out ReportingCustomFieldMetadataDataSet secondaryCustomFieldMetadataData)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		customFieldMetadataData = null;
		secondaryCustomFieldMetadataData = null;
		DAL dal = _dal;
		customFieldMetadataData = dal.Metadata.GetCustomFieldReportingMetadata(customFieldTypeGuid, retriveSecondaryCustomField: false);
		if (customFieldMetadataData.CustomFieldMetadata.Rows.Count == 0)
		{
			return false;
		}
		if (!customFieldMetadataData.CustomFieldMetadata[0].IsSecondaryCustomFieldTypeUIDNull())
		{
			secondaryCustomFieldMetadataData = dal.Metadata.GetCustomFieldReportingMetadata(customFieldTypeGuid, retriveSecondaryCustomField: true);
			if (secondaryCustomFieldMetadataData.CustomFieldMetadata.Rows.Count == 0)
			{
				throw new ReportException("Internal error in GetCustomFieldMetadata2. Unable to retrive data for the secondary custom field associated with custom field UID: '" + customFieldTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "'");
			}
		}
		return true;
	}

	internal Dictionary<Guid, CustomField> GetCustomFieldMetadataListFromPubDB(List<Guid> transferedCustomFieldList)
	{
		Dictionary<Guid, CustomField> dictionary = new Dictionary<Guid, CustomField>();
		if (transferedCustomFieldList.Count > 0)
		{
			ReportingCustomFieldMetadataDataSet allCustomFieldsReportingMetadata = _dal.Metadata.GetAllCustomFieldsReportingMetadata();
			foreach (Guid transferedCustomField in transferedCustomFieldList)
			{
				ReportingCustomFieldMetadataDataSet.CustomFieldMetadataRow customFieldMetadataRow = allCustomFieldsReportingMetadata.CustomFieldMetadata.FindByCustomFieldTypeUID(transferedCustomField);
				if (customFieldMetadataRow != null)
				{
					CustomField reportingCustomField = ReportingMetadataDal.GetReportingCustomField(customFieldMetadataRow);
					dictionary.Add(transferedCustomField, reportingCustomField);
				}
			}
		}
		return dictionary;
	}

	internal NonTimephasedResourceData GetNonTimePhasedResourceData(Guid resourceUid, bool getCustomFields)
	{
		NonTimephasedResourceData nonTimephasedResourceData = new NonTimephasedResourceData();
		nonTimephasedResourceData.m_resourceDataset = new ReportingResourceDataSet();
		DAL dal = _dal;
		nonTimephasedResourceData.m_customFieldValuesCode = new ReportingCustomFieldCodeDataSet();
		nonTimephasedResourceData.m_customFieldValuesDate = new ReportingCustomFieldDateTimeDataSet();
		nonTimephasedResourceData.m_customFieldValuesDuration = new ReportingCustomFieldDecimalDataSet();
		nonTimephasedResourceData.m_customFieldValuesFlag = new ReportingCustomFieldBooleanDataSet();
		nonTimephasedResourceData.m_customFieldValuesNumber = new ReportingCustomFieldDecimalDataSet();
		nonTimephasedResourceData.m_customFieldValuesText = new ReportingCustomFieldStringDataSet();
		dal.Operational.Resource.GetResourceReportingDataTyped(resourceUid, nonTimephasedResourceData.m_resourceDataset);
		if (getCustomFields)
		{
			dal.Operational.Resource.GetCustomFieldDataValuesTyped(resourceUid, nonTimephasedResourceData);
		}
		return nonTimephasedResourceData;
	}

	internal ReportingResourceUIDListDataSet GetResourcesAffectedByBaseCalendar(Guid calendarUID)
	{
		return _dal.Operational.Resource.GetResourcesAffectedByBaseCalendar(calendarUID);
	}

	internal bool ResourceExists(Guid resourceUid)
	{
		return _dal.Operational.Resource.ResourceExists(resourceUid);
	}

	internal void GetTimesheetAdjustData(Guid timesheetUid, out ReportingTimesheetAdjustDataSet timesheetAdjustData, out TimesheetCustomFieldData timesheetCustomFieldData)
	{
		timesheetAdjustData = _dal.Operational.Timesheet.GetTimesheetAdjustmentData(timesheetUid);
		timesheetCustomFieldData = new TimesheetCustomFieldData();
		_dal.Operational.Timesheet.GetCustomFieldDataValuesTyped(timesheetUid, timesheetCustomFieldData);
	}

	internal void GetTimesheetData(Guid timesheetUid, out ReportingTimesheetSaveDataSet timesheetSaveDataset, out TimesheetCustomFieldData timesheetCustomFieldData)
	{
		timesheetSaveDataset = _dal.Operational.Timesheet.GetTimesheetData(timesheetUid);
		timesheetCustomFieldData = new TimesheetCustomFieldData();
		_dal.Operational.Timesheet.GetCustomFieldDataValuesTyped(timesheetUid, timesheetCustomFieldData);
	}

	internal ReportingTimesheetCustomFieldMetadataDataSet GetTimesheetCustomFieldMetadata(Guid timesheetUid)
	{
		return _dal.Operational.Timesheet.GetTimesheetCustomFieldMetadata(timesheetUid);
	}

	internal ReportingWSSObjectLinkDataSet GetWSSObjectLink(Guid projectUid, int listType)
	{
		return _dal.Operational.ObjectLinkProvider.GetWSSObjectLinks(projectUid, listType);
	}

	internal WSSTransferMetadata GetWssTransferMetadata(IPlatformContext context, Guid projectUid, WssSyncError wssSyncError)
	{
		//IL_00ad: Expected O, but got Unknown
		ReportingWssDal reportingWss = _dal.Reporting.ReportingWss;
		WSSTransferMetadata wSSTransferMetadata = new WSSTransferMetadata();
		ReportingWSSListMetadataDataSet sPLists = _dal.Operational.Admin.GetSPLists();
		for (int i = 0; i < sPLists.WSSListMetadata.Count; i++)
		{
			ReportingWSSListMetadataDataSet.WSSListMetadataRow wSSListMetadataRow = sPLists.WSSListMetadata[i];
			int wSSListType = wSSListMetadataRow.WSSListType;
			string sPQueryChangeToken = reportingWss.GetSPQueryChangeToken(projectUid, wSSListMetadataRow.WSSListType);
			ReportingWSSFieldMetadataDataSet wSSTransferMetadata2 = _dal.Operational.Admin.GetWSSTransferMetadata(wSSListMetadataRow.WSSListType);
			try
			{
				WSSListMetadata wssListMetadata = new WSSListMetadata(context, wSSListMetadataRow.WSSListType, sPQueryChangeToken, wSSListMetadataRow.DBTableName, wSSListMetadataRow.FieldUniqueIDColumnName, wSSListMetadataRow.FieldIDColumnName, wSSTransferMetadata2);
				wSSTransferMetadata.AddWssList(wssListMetadata);
			}
			catch (ReportException ex)
			{
				ReportException ex2 = ex;
				wssSyncError.SetFatalLevel(wSSListType);
				_dal.Context.Error.SendTraceTag(947154536u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to determine the RDS metadada for a SP List. SP list {0}. Error: {1}", wSSListMetadataRow.WSSListType, ex2);
			}
		}
		return wSSTransferMetadata;
	}

	internal ReportingFiscalPeriodsData GetFiscalPeriodData()
	{
		ReportingFiscalPeriodsData reportingFiscalPeriodsData = new ReportingFiscalPeriodsData();
		reportingFiscalPeriodsData.m_fiscalPeriodsDataset = _dal.Operational.Admin.GetFiscalPeriodChanges();
		return reportingFiscalPeriodsData;
	}

	private static bool ShouldUseNewReportingSprocToReadNullCustomFieldValuesAsDeleted(DAL dal)
	{
		if (NewReportingSprocToReadNullCustomFieldValuesAsDeletedDatabaseUpgrade.IsInstalled(dal))
		{
			return true;
		}
		return false;
	}
}
