using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class RDBValidationMethods
{
	private static class ValidationSteps
	{
		public static readonly string ProjHierarchy_ChildProjects = "Project hierarchy - child projects";
	}

	private delegate bool ValidateNumberOfTimephasedRowsDelegate(IPlatformContext platformContext, DataRow nonTimephasedDataRow, int numTimephasedRows);

	public class ProjectIntrinsicData
	{
		internal ReportingProjectDataSet projectData;

		internal ReportingProjectCommitDataSet projectCommitData;

		internal ReportingAssignmentDataSet assignmentsData;

		internal ReportingAssignmentBaselineDataSet assignmentsBaselineData;

		internal ReportingAssignmentTimephasedDataSet assignmentsTimephasedData;

		internal ReportingAssignmentBaselineTimephasedDataSet assignmentsBaselineTimephasedData;

		internal ReportingTaskDataSet tasksData;

		internal ReportingTaskBaselineDataSet tasksBaselineData;

		internal ReportingTaskTimephasedDataSet tasksTimephasedData;

		internal ReportingTaskBaselineTimephasedDataSet tasksBaselineTimephasedData;

		internal ProjectHierarchyDataSet projectChildren;

		internal ProjectHierarchyDataSet projectParents;
	}

	public class TimesheetProjectIntrinsicData
	{
		internal ReportingAssignmentDataSet assignmentsData;

		internal ReportingAssignmentTimephasedDataSet assignmentsTimephasedData;

		internal ReportingTaskDataSet tasksData;

		internal ReportingTaskTimephasedDataSet tasksTimephasedData;
	}

	private class ErrorExclusion
	{
		private ErrorExclusion()
		{
		}

		internal static bool TableRowCountMismatch(string comparisonName, int reportingDataTableRowCount, int comparedToDataTableRowCount)
		{
			if (comparisonName == "Timesheet Status Table" && comparedToDataTableRowCount == reportingDataTableRowCount + 1)
			{
				return true;
			}
			if (comparisonName == "Project List" && comparedToDataTableRowCount + 1 == reportingDataTableRowCount)
			{
				return true;
			}
			return false;
		}

		internal static bool DataPointMismatch(IPlatformContext context, string comparisonName, string columnName, object rdbHelperValue)
		{
			if (comparisonName == "Timesheet Project - Task data" && columnName == "FixedCostAssignmentUID")
			{
				return true;
			}
			if (comparisonName == "Timesheet Project - Task data" && columnName == "TaskClientUniqueId")
			{
				return true;
			}
			if (comparisonName == "Timesheet Project - Task data" && columnName == "TaskCreatedDate")
			{
				return true;
			}
			if (comparisonName == "Timesheet Project - Task data" && columnName == "TaskModifiedDate")
			{
				return true;
			}
			if (comparisonName == "Timesheet Project - Assignment data" && columnName == "TaskUID")
			{
				return true;
			}
			if (comparisonName == "Timesheet Project - Assignment time-phased data" && columnName == "TaskUID")
			{
				return true;
			}
			if (comparisonName == "Timesheet Project - Assignment data" && columnName == "AssignmentResourceType")
			{
				return true;
			}
			if (comparisonName == "Timesheet Project - Assignment data" && columnName == "AssignmentCreatedDate")
			{
				return true;
			}
			if (comparisonName == "Timesheet Project - Assignment data" && columnName == "AssignmentModifiedDate")
			{
				return true;
			}
			if (comparisonName == "Timesheet Status Table" && columnName == "Description")
			{
				return true;
			}
			if (comparisonName == "Project data" && columnName == "ProjectWorkspaceInternalHRef")
			{
				return true;
			}
			if (comparisonName == "Assignment baseline data" && columnName == "AssignmentType")
			{
				return true;
			}
			if (comparisonName == "Timesheets" && columnName == "ModifiedDate")
			{
				return true;
			}
			if (comparisonName == "RDB WSS Project List vs RDB EPM Project List" && (columnName == "ProjectName" || columnName == "ProjectType"))
			{
				return true;
			}
			if ((comparisonName == "Resource non time-phased data (for all resources)" || comparisonName == "Resource non time-phased data") && columnName == "ResourceBaseCalendar" && rdbHelperValue.ToString() == "FormsAdmin")
			{
				return true;
			}
			if (comparisonName == "Project data" && columnName == "EnterpriseProjectTypeUID")
			{
				ValidationOptions instance = ValidationOptions.GetInstance(context);
				if (instance.IsAutoValidate)
				{
					return true;
				}
			}
			if (comparisonName == "Custom Field Metadata - Olap Settings" && columnName == "AttributeName")
			{
				return true;
			}
			if (comparisonName == "Task time-phased data")
			{
				switch (columnName)
				{
				case "TaskIsProjectSummary":
				case "TaskCost":
				case "TaskActualCost":
				case "TaskWork":
				case "TaskOvertimeWork":
				case "TaskActualWork":
				case "TaskBudgetCost":
				case "TaskBudgetWork":
				case "TaskResourcePlanWork":
					return true;
				}
			}
			if (comparisonName == "Timesheet Project - Assignment time-phased data" && columnName == "AssignmentModifiedDate")
			{
				return true;
			}
			if (comparisonName.Contains("time-phased data") && columnName == "FiscalPeriodUID")
			{
				return true;
			}
			return false;
		}

		internal static bool RowNotOnRDB(string comparisonName, DataRow comparedToRow)
		{
			if (comparisonName == "Timesheet Status Table" && (byte)comparedToRow["TimesheetStatusID"] == 5)
			{
				return true;
			}
			return false;
		}

		internal static bool RowNotOnComparedDB(string comparisonName, DataRow rdbRow)
		{
			if (comparisonName == "Project List" && (Guid)rdbRow["ProjectUID"] == new Guid("{0000cf75-fb12-4ffc-a404-aec4f3258a9c}"))
			{
				return true;
			}
			return false;
		}
	}

	private ReportingDBReader cached_RDBReader;

	private PublishedDBReader cached_PubDBReader;

	private WssReader cached_WSSReader;

	private ReportingDBReader GetRDBReader(IPlatformContext ctx)
	{
		if (cached_RDBReader == null)
		{
			cached_RDBReader = new ReportingDBReader();
		}
		cached_RDBReader.Context = ctx;
		return cached_RDBReader;
	}

	private PublishedDBReader GetPubDBReader(IPlatformContext context)
	{
		if (cached_PubDBReader == null)
		{
			cached_PubDBReader = new PublishedDBReader();
		}
		cached_PubDBReader.Context = context;
		cached_PubDBReader.SiteUsesEngagement = Engagement.IsResourceEngagementsFeatureEnabled(context);
		return cached_PubDBReader;
	}

	private WssReader GetWssReader(IPlatformContext context)
	{
		if (cached_WSSReader == null)
		{
			cached_WSSReader = new WssReader();
		}
		cached_WSSReader.Context = context;
		return cached_WSSReader;
	}

	internal RDBValidationMethods()
	{
	}

	[ItemInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.CommitData)]
	public void ValidateProjectCommittedDecisionData(IPlatformContext ctx)
	{
		ReportingProjectCommitDataSet allCommitData = GetRDBReader(ctx).GetAllCommitData();
		ReportingProjectCommitDataSet allCommitData2 = GetPubDBReader(ctx).GetAllCommitData();
		CompareDataTable(ctx, "Project committed data", new DataColumn[1] { allCommitData.CommittedDecisionsData.ProjectUIDColumn }, allCommitData.CommittedDecisionsData.ProjectUIDColumn, allCommitData.CommittedDecisionsData, allCommitData2.CommittedDecisionsData);
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.LookupTable)]
	public void ValidateAllLookupTables(IPlatformContext ctx)
	{
		ReportingLookupTableMetadataDataSet allLookupTablesMetadata = GetRDBReader(ctx).GetAllLookupTablesMetadata();
		ReportingLookupTableMetadataDataSet allLookupTablesMetadata2 = GetPubDBReader(ctx).GetAllLookupTablesMetadata();
		CompareDataTable(ctx, "Lookup Table", new DataColumn[1] { allLookupTablesMetadata.LookupTableMetadata.LookupTableUIDColumn }, allLookupTablesMetadata.LookupTableMetadata.LookupTableNameColumn, allLookupTablesMetadata.LookupTableMetadata, allLookupTablesMetadata2.LookupTableMetadata);
		for (int i = 0; i < allLookupTablesMetadata.LookupTableMetadata.Rows.Count; i++)
		{
			ReportingLookupTableMetadataDataSet.LookupTableMetadataRow lookupTableMetadataRow = allLookupTablesMetadata.LookupTableMetadata[i];
			ValidateLookupTableMembers(ctx, lookupTableMetadataRow.LookupTableUID, lookupTableMetadataRow.LookupTableName);
		}
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.ReportingTimetable)]
	public void ValidateTimeTable(IPlatformContext ctx)
	{
		ReportingTimeByDayDataSet timeData = GetRDBReader(ctx).GetTimeData();
		ReportingTimeByDayDataSet timeData2 = GetPubDBReader(ctx).GetTimeData();
		CompareDataTable(ctx, "Time Table", new DataColumn[1] { timeData.TimeByDay.TimeByDayColumn }, null, timeData.TimeByDay, timeData2.TimeByDay);
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.CustomField)]
	public void ValidateAllCustomFields(IPlatformContext ctx)
	{
		RdbCustomFieldNameProvider instanceForAssignmentCustomFields = RdbCustomFieldNameProvider.GetInstanceForAssignmentCustomFields(ctx);
		ReportingCustomFieldMetadataDataSet allCustomFieldMetadata = GetPubDBReader(ctx).GetAllCustomFieldMetadata(instanceForAssignmentCustomFields);
		ReportingCustomFieldMetadataDataSet allCustomFieldMetadata2 = GetRDBReader(ctx).GetAllCustomFieldMetadata();
		CompareDataTable(ctx, "Custom Field Metadata", new DataColumn[1] { allCustomFieldMetadata2.CustomFieldMetadata.CustomFieldTypeUIDColumn }, allCustomFieldMetadata2.CustomFieldMetadata.CustomFieldNameColumn, allCustomFieldMetadata2.CustomFieldMetadata, allCustomFieldMetadata.CustomFieldMetadata);
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.TimesheetCustomField)]
	public void ValidateAllTimesheetCustomFields(IPlatformContext ctx)
	{
		RdbCustomFieldNameProvider instanceForTimesheetCustomFields = RdbCustomFieldNameProvider.GetInstanceForTimesheetCustomFields(ctx);
		ReportingCustomFieldMetadataDataSet allTimesheetCustomFieldMetadata = GetPubDBReader(ctx).GetAllTimesheetCustomFieldMetadata(instanceForTimesheetCustomFields);
		ReportingCustomFieldMetadataDataSet allTimesheetCustomFieldMetadata2 = GetRDBReader(ctx).GetAllTimesheetCustomFieldMetadata();
		CompareDataTable(ctx, "Timesheet Custom Field Metadata", new DataColumn[1] { allTimesheetCustomFieldMetadata2.CustomFieldMetadata.CustomFieldTypeUIDColumn }, allTimesheetCustomFieldMetadata2.CustomFieldMetadata.CustomFieldNameColumn, allTimesheetCustomFieldMetadata2.CustomFieldMetadata, allTimesheetCustomFieldMetadata.CustomFieldMetadata);
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.Resource)]
	public void ValidateAllResources(IPlatformContext ctx)
	{
		ReportingResourceDataSet allResourcesData = GetRDBReader(ctx).GetAllResourcesData();
		ReportingResourceDataSet allResourcesData2 = GetPubDBReader(ctx).GetAllResourcesData();
		CompareDataTable(ctx, "Resource non time-phased data (for all resources)", new DataColumn[1] { allResourcesData.ResourceData.ResourceUIDColumn }, allResourcesData.ResourceData.ResourceNameColumn, allResourcesData.ResourceData, allResourcesData2.ResourceData);
		for (int i = 0; i < allResourcesData.ResourceData.Rows.Count; i++)
		{
			ReportingResourceDataSet.ResourceDataRow resourceDataRow = allResourcesData.ResourceData[i];
			Comment(ctx, string.Format(CultureInfo.InvariantCulture, "Start Validate Resource UID: '{0}'. Name: '{1}'.", new object[2]
			{
				resourceDataRow.ResourceUID,
				PIIUtility.FormatForPIIScrub(resourceDataRow.ResourceName)
			}));
			try
			{
				ValidateResourceCapacity(ctx, resourceDataRow.ResourceUID, resourceDataRow.ResourceName, CheckIfResourceTypeHasTimePhasedData(resourceDataRow));
			}
			catch (Exception ex)
			{
				Fail(ctx, string.Format(CultureInfo.InvariantCulture, "Validate resource capacity failed. Error: {0}.\nStack: {1}", new object[2] { ex.Message, ex.StackTrace }));
			}
			try
			{
				ValidateCustomFieldValuesForResources(ctx, resourceDataRow.ResourceUID, resourceDataRow.ResourceName);
			}
			catch (Exception ex2)
			{
				Fail(ctx, string.Format(CultureInfo.InvariantCulture, "Validate resource custom field values failed. Error: {0}.\nStack: {1}", new object[2] { ex2.Message, ex2.StackTrace }));
			}
		}
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.ProjectData)]
	public void ValidateAllProjects(IPlatformContext ctx)
	{
		ReportingProjectsListDataSet projectList = GetRDBReader(ctx).GetProjectList();
		ReportingProjectsListDataSet projectList2 = GetPubDBReader(ctx).GetProjectList();
		CompareDataTable(ctx, "Project List", new DataColumn[1] { projectList.ListOfProjects.ProjectUIDColumn }, projectList.ListOfProjects.ProjectNameColumn, projectList.ListOfProjects, projectList2.ListOfProjects);
		ValidateIntrinsicDatasets(ctx);
		for (int i = 0; i < projectList.ListOfProjects.Rows.Count; i++)
		{
			ReportingProjectsListDataSet.ListOfProjectsRow listOfProjectsRow = projectList.ListOfProjects[i];
			try
			{
				if (listOfProjectsRow.ProjectUID == Microsoft.Office.Project.Server.Library.Reporting.const_ProjectTimesheetAdminUID)
				{
					ValidateTimesheetProject(ctx);
					continue;
				}
				Comment(ctx, string.Format(CultureInfo.InvariantCulture, "Start Validate Project UID: '{0}' ({1})", new object[2]
				{
					listOfProjectsRow.ProjectUID,
					PIIUtility.FormatForPIIScrub(listOfProjectsRow.ProjectName)
				}));
				ValidateProjectIntrinsicData(ctx, listOfProjectsRow.ProjectUID);
				ValidateProjectAllCustomFieldValues(ctx, listOfProjectsRow.ProjectUID);
			}
			catch (Exception ex)
			{
				Fail(ctx, string.Format(CultureInfo.InvariantCulture, "Validate project failed. Error: {0}.\nStack: {1}", new object[2] { ex.Message, ex.StackTrace }));
			}
		}
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.ProjectWorkflowStatusData)]
	public void ValidateAllProjectsWorkflowStatusInformation(IPlatformContext ctx)
	{
		ReportingProjectsListDataSet projectList = GetRDBReader(ctx).GetProjectList();
		ReportingProjectsListDataSet projectList2 = GetPubDBReader(ctx).GetProjectList();
		CompareDataTable(ctx, "Project List", new DataColumn[1] { projectList.ListOfProjects.ProjectUIDColumn }, projectList.ListOfProjects.ProjectNameColumn, projectList.ListOfProjects, projectList2.ListOfProjects);
		ValidateRDBDataset(ctx, new ReportingWorkflowStatusInformationDataSet(), "MSP_EpmWorkflowStatusInformation");
		for (int i = 0; i < projectList.ListOfProjects.Rows.Count; i++)
		{
			ReportingProjectsListDataSet.ListOfProjectsRow listOfProjectsRow = projectList.ListOfProjects[i];
			try
			{
				if (listOfProjectsRow.ProjectUID != Microsoft.Office.Project.Server.Library.Reporting.const_ProjectTimesheetAdminUID)
				{
					Comment(ctx, string.Format(CultureInfo.InvariantCulture, "Start Validate Workflow Status Information for Project UID: '{0}' ({1})", new object[2]
					{
						listOfProjectsRow.ProjectUID,
						PIIUtility.FormatForPIIScrub(listOfProjectsRow.ProjectName)
					}));
					ValidateProjectWorkflowInfo(ctx, listOfProjectsRow.ProjectUID);
				}
			}
			catch (Exception ex)
			{
				Fail(ctx, string.Format(CultureInfo.InvariantCulture, "Validate projects workflow information failed. Error: {0}.\nStack: {1}", new object[2] { ex.Message, ex.StackTrace }));
			}
		}
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.Timesheet)]
	public void ValidateAllTimesheets(IPlatformContext ctx)
	{
		bool flag = true;
		foreach (TimesheetEnum.ValidationType value in Enum.GetValues(typeof(TimesheetEnum.ValidationType)))
		{
			switch (value)
			{
			case TimesheetEnum.ValidationType.Unverified:
			case TimesheetEnum.ValidationType.Verified:
			case TimesheetEnum.ValidationType.ProjectLevel:
				Comment(ctx, string.Format(CultureInfo.InvariantCulture, "Validation type {0} was known when RDS-Timesheet code was written", new object[1] { value }));
				break;
			default:
				Fail(ctx, string.Format(CultureInfo.InvariantCulture, "Validation type {0} is a value not handled by RDS-Timesheet. This is probably a member newly added to ValidationType and needs review", new object[1] { value }));
				flag = false;
				break;
			}
		}
		if (flag)
		{
			Pass(ctx, string.Format(CultureInfo.InvariantCulture, "End Compare Timesheet Line Validation Types. Compare OK."));
		}
		ReportingTimesheetDataSet reportingAllTimesheets = GetRDBReader(ctx).GetReportingAllTimesheets();
		ReportingTimesheetDataSet reportingAllTimesheets2 = GetPubDBReader(ctx).GetReportingAllTimesheets();
		CompareDataTable(ctx, "Timesheets", new DataColumn[1] { reportingAllTimesheets.TimesheetData.TimesheetUIDColumn }, reportingAllTimesheets.TimesheetData.TimesheetNameColumn, reportingAllTimesheets.TimesheetData, reportingAllTimesheets2.TimesheetData);
		for (int i = 0; i < reportingAllTimesheets.TimesheetData.Rows.Count; i++)
		{
			try
			{
				ValidateTimesheet(ctx, reportingAllTimesheets.TimesheetData[i].TimesheetUID);
			}
			catch (Exception ex)
			{
				Fail(ctx, string.Format(CultureInfo.InvariantCulture, "Validate timesheet failed. Error: {0}.\nStack: {1}", new object[2] { ex.Message, ex.StackTrace }));
			}
		}
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.TimesheetClass)]
	public void ValidateTimesheetClasses(IPlatformContext ctx)
	{
		ReportingTimesheetClassDataSet reportingAllTimesheetClasses = GetRDBReader(ctx).GetReportingAllTimesheetClasses();
		ReportingTimesheetClassDataSet reportingAllTimesheetClasses2 = GetPubDBReader(ctx).GetReportingAllTimesheetClasses();
		CompareDataTable(ctx, "Timesheet Classes", new DataColumn[1] { reportingAllTimesheetClasses.TimesheetClassData.ClassUIDColumn }, reportingAllTimesheetClasses.TimesheetClassData.ClassNameColumn, reportingAllTimesheetClasses.TimesheetClassData, reportingAllTimesheetClasses2.TimesheetClassData);
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.TimesheetStatus)]
	public void ValidateTimesheetStatuses(IPlatformContext ctx)
	{
		ReportingTimesheetStatusDataSet reportingAllTimesheetStatuses = GetRDBReader(ctx).GetReportingAllTimesheetStatuses();
		ReportingTimesheetStatusDataSet reportingAllTimesheetStatuses2 = PublishedDBReader.GetReportingAllTimesheetStatuses();
		if (reportingAllTimesheetStatuses.TimesheetStatusData.Rows.Count == 0 && reportingAllTimesheetStatuses2.TimesheetStatusData.Rows.Count == 0)
		{
			Fail(ctx, string.Format(CultureInfo.InvariantCulture, "Compare Timesheet Statuses. No status data found."));
			return;
		}
		CompareDataTable(ctx, "Timesheet Status Table", new DataColumn[1] { reportingAllTimesheetStatuses.TimesheetStatusData.TimesheetStatusIDColumn }, reportingAllTimesheetStatuses.TimesheetStatusData.TimesheetStatusIDColumn, reportingAllTimesheetStatuses.TimesheetStatusData, reportingAllTimesheetStatuses2.TimesheetStatusData);
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.TimesheetPeriod)]
	public void ValidateTimesheetPeriods(IPlatformContext ctx)
	{
		ReportingTimesheetPeriodDataSet reportingAllTimesheetPeriods = GetRDBReader(ctx).GetReportingAllTimesheetPeriods();
		ReportingTimesheetPeriodDataSet reportingAllTimesheetPeriods2 = GetPubDBReader(ctx).GetReportingAllTimesheetPeriods();
		CompareDataTable(ctx, "Timesheet Periods", new DataColumn[1] { reportingAllTimesheetPeriods.TimesheetPeriodData.PeriodUIDColumn }, reportingAllTimesheetPeriods.TimesheetPeriodData.PeriodNameColumn, reportingAllTimesheetPeriods.TimesheetPeriodData, reportingAllTimesheetPeriods2.TimesheetPeriodData);
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.TimesheetPeriodStatus)]
	public void ValidateTimesheetPeriodStatus(IPlatformContext ctx)
	{
		ReportingTimesheetPeriodStatusDataSet reportingAllTimesheetPeriodStatus = GetRDBReader(ctx).GetReportingAllTimesheetPeriodStatus();
		ReportingTimesheetPeriodStatusDataSet reportingAllTimesheetPeriodStatus2 = PublishedDBReader.GetReportingAllTimesheetPeriodStatus();
		if (reportingAllTimesheetPeriodStatus.TimesheetPeriodStatusData.Rows.Count == 0 && reportingAllTimesheetPeriodStatus2.TimesheetPeriodStatusData.Rows.Count == 0)
		{
			Comment(ctx, string.Format(CultureInfo.InvariantCulture, "End compare Period Statuses. No data found."));
		}
		else if (reportingAllTimesheetPeriodStatus.TimesheetPeriodStatusData.Count != reportingAllTimesheetPeriodStatus2.TimesheetPeriodStatusData.Rows.Count)
		{
			Fail(ctx, string.Format(CultureInfo.InvariantCulture, "Different row count while comparing Period Statuses. On Reporting DB: {0}. On Published DB: {1}.", new object[2]
			{
				reportingAllTimesheetPeriodStatus.TimesheetPeriodStatusData.Count,
				reportingAllTimesheetPeriodStatus2.TimesheetPeriodStatusData.Count
			}));
		}
		else
		{
			Pass(ctx, string.Format(CultureInfo.InvariantCulture, "End compare Period Statuses. Compare OK. {0} rows compared.", new object[1] { reportingAllTimesheetPeriodStatus.TimesheetPeriodStatusData.Rows.Count }));
		}
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.ProjectWssData)]
	public void ValidateProjectsWssData(IPlatformContext ctx)
	{
		ReportingProjectsListDataSet wSSProjectList = GetRDBReader(ctx).GetWSSProjectList();
		ReportingProjectsListDataSet projectListHavingWorkspace = GetRDBReader(ctx).GetProjectListHavingWorkspace();
		CompareDataTable(ctx, "RDB WSS Project List vs RDB EPM Project List", "Reporting EPM", new DataColumn[1] { wSSProjectList.ListOfProjects.ProjectUIDColumn }, wSSProjectList.ListOfProjects.ProjectNameColumn, wSSProjectList.ListOfProjects, projectListHavingWorkspace.ListOfProjects, null);
		for (int i = 0; i < projectListHavingWorkspace.ListOfProjects.Rows.Count; i++)
		{
			try
			{
				ValidateProjectWssData(ctx, projectListHavingWorkspace.ListOfProjects[i].ProjectUID);
			}
			catch (Exception ex)
			{
				Fail(ctx, string.Format(CultureInfo.InvariantCulture, "Validate Projects WSS Data failed. Error: {0}.\nStack: {1}", new object[2] { ex.Message, ex.StackTrace }));
			}
		}
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.WorkflowPhases)]
	public void ValidateAllPhaseData(IPlatformContext ctx)
	{
		ValidateRDBDataset(ctx, new ReportingWorkflowPhaseDataSet(), "MSP_EpmWorkflowPhase");
		ReportingWorkflowPhaseDataSet allPhasesMetadata = GetRDBReader(ctx).GetAllPhasesMetadata();
		ReportingWorkflowPhaseDataSet allPhasesMetadata2 = GetPubDBReader(ctx).GetAllPhasesMetadata();
		CompareDataTable(ctx, "Workflow Phase", new DataColumn[1] { allPhasesMetadata.WorkflowPhase.PhaseUIDColumn }, allPhasesMetadata.WorkflowPhase.PhaseNameColumn, allPhasesMetadata.WorkflowPhase, allPhasesMetadata2.WorkflowPhase);
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.WorkflowStages)]
	public void ValidateAllStageData(IPlatformContext ctx)
	{
		ValidateRDBDataset(ctx, new ReportingWorkflowStageDataSet(), "MSP_EpmWorkflowStage");
		ReportingWorkflowStageDataSet allStagesMetadata = GetRDBReader(ctx).GetAllStagesMetadata();
		ReportingWorkflowStageDataSet allStagesMetadata2 = GetPubDBReader(ctx).GetAllStagesMetadata();
		CompareDataTable(ctx, "Workflow Stage", new DataColumn[2]
		{
			allStagesMetadata.WorkflowStage.StageUIDColumn,
			allStagesMetadata.WorkflowStage.PhaseUIDColumn
		}, allStagesMetadata.WorkflowStage.StageNameColumn, allStagesMetadata.WorkflowStage, allStagesMetadata2.WorkflowStage);
	}

	[GenericInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.EnterpriseProjectTypes)]
	public void ValidateAllEptData(IPlatformContext ctx)
	{
		ValidateRDBDataset(ctx, new ReportingEnterpriseProjectTypeDataSet(), "MSP_EpmEnterpriseProjectType");
		ReportingEnterpriseProjectTypeDataSet allEptsMetadata = GetRDBReader(ctx).GetAllEptsMetadata();
		ReportingEnterpriseProjectTypeDataSet allEptsMetadata2 = GetPubDBReader(ctx).GetAllEptsMetadata();
		CompareDataTable(ctx, "Enterprise Project Type", new DataColumn[1] { allEptsMetadata.EnterpriseProjectType.EnterpriseProjectTypeUIDColumn }, allEptsMetadata.EnterpriseProjectType.EnterpriseProjectTypeNameColumn, allEptsMetadata.EnterpriseProjectType, allEptsMetadata2.EnterpriseProjectType);
	}

	[ItemInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.CommitData)]
	public void ValidateSolutionCommittedDecisionData(IPlatformContext ctx, Guid solutionUID)
	{
		ReportingProjectCommitDataSet solutionCommitData = GetRDBReader(ctx).GetSolutionCommitData(solutionUID);
		ReportingProjectCommitDataSet solutionCommitData2 = GetPubDBReader(ctx).GetSolutionCommitData(solutionUID);
		CompareDataTable(ctx, "Solution committed data", new DataColumn[1] { solutionCommitData.CommittedDecisionsData.ProjectUIDColumn }, solutionCommitData.CommittedDecisionsData.ProjectUIDColumn, solutionCommitData.CommittedDecisionsData, solutionCommitData2.CommittedDecisionsData);
	}

	[ItemInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.LookupTable)]
	public void ValidateLookupTable(IPlatformContext ctx, Guid lookupTableUID)
	{
		ReportingLookupTableMetadataDataSet lookupTableMetadata = GetRDBReader(ctx).GetLookupTableMetadata(lookupTableUID);
		ReportingLookupTableMetadataDataSet lookupTableMetadata2 = GetPubDBReader(ctx).GetLookupTableMetadata(lookupTableUID);
		CompareDataTable(ctx, "Lookup Table", new DataColumn[1] { lookupTableMetadata.LookupTableMetadata.LookupTableUIDColumn }, lookupTableMetadata.LookupTableMetadata.LookupTableNameColumn, lookupTableMetadata.LookupTableMetadata, lookupTableMetadata2.LookupTableMetadata);
		if (lookupTableMetadata.LookupTableMetadata.Rows.Count > 0)
		{
			string lookupTableName = lookupTableMetadata.LookupTableMetadata[0].LookupTableName;
			ValidateLookupTableMembers(ctx, lookupTableUID, lookupTableName);
		}
	}

	[ItemInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.CustomField)]
	public void ValidateCustomField(IPlatformContext ctx, Guid customFieldUID)
	{
		RdbCustomFieldNameProvider instanceForAssignmentCustomFields = RdbCustomFieldNameProvider.GetInstanceForAssignmentCustomFields(ctx);
		ReportingCustomFieldMetadataDataSet customFieldMetadata = GetPubDBReader(ctx).GetCustomFieldMetadata(customFieldUID, instanceForAssignmentCustomFields);
		ReportingCustomFieldMetadataDataSet customFieldMetadata2 = GetRDBReader(ctx).GetCustomFieldMetadata(customFieldUID);
		CompareDataTable(ctx, "Custom Field Metadata", new DataColumn[1] { customFieldMetadata2.CustomFieldMetadata.CustomFieldTypeUIDColumn }, customFieldMetadata2.CustomFieldMetadata.CustomFieldNameColumn, customFieldMetadata2.CustomFieldMetadata, customFieldMetadata.CustomFieldMetadata);
		ReportingMetadataOlapSettingsDataSet metadataAttributeOlapSettings = GetPubDBReader(ctx).GetMetadataAttributeOlapSettings(customFieldUID);
		ReportingMetadataOlapSettingsDataSet metadataAttributeOlapSettings2 = GetRDBReader(ctx).GetMetadataAttributeOlapSettings(customFieldUID);
		CompareDataTable(ctx, "Custom Field Metadata - Olap Settings", new DataColumn[4]
		{
			metadataAttributeOlapSettings2.OlapSettings.OlapDatabaseUIDColumn,
			metadataAttributeOlapSettings2.OlapSettings.AttributeTypeUIDColumn,
			metadataAttributeOlapSettings2.OlapSettings.OlapEntityOwnerColumn,
			metadataAttributeOlapSettings2.OlapSettings.OlapRoleColumn
		}, metadataAttributeOlapSettings2.OlapSettings.AttributeNameColumn, metadataAttributeOlapSettings2.OlapSettings, metadataAttributeOlapSettings.OlapSettings);
	}

	[ItemInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.TimesheetCustomField)]
	public void ValidateTimesheetCustomField(IPlatformContext ctx, Guid customFieldUID)
	{
		RdbCustomFieldNameProvider instanceForTimesheetCustomFields = RdbCustomFieldNameProvider.GetInstanceForTimesheetCustomFields(ctx);
		ReportingCustomFieldMetadataDataSet timesheetCustomFieldMetadata = GetRDBReader(ctx).GetTimesheetCustomFieldMetadata(customFieldUID);
		if (timesheetCustomFieldMetadata.CustomFieldMetadata.Count == 0)
		{
			Fail(ctx, string.Format(CultureInfo.InvariantCulture, "Timesheet custom field '{0}' doesn't exists in Reporting DB", new object[1] { customFieldUID }));
			return;
		}
		Guid customFieldTypeUID = timesheetCustomFieldMetadata.CustomFieldMetadata[0].CustomFieldTypeUID;
		ReportingCustomFieldMetadataDataSet timesheetCustomFieldMetadata2 = GetPubDBReader(ctx).GetTimesheetCustomFieldMetadata(customFieldTypeUID, instanceForTimesheetCustomFields);
		CompareDataTable(ctx, "Timesheet Custom Field Metadata", new DataColumn[1] { timesheetCustomFieldMetadata.CustomFieldMetadata.CustomFieldTypeUIDColumn }, timesheetCustomFieldMetadata.CustomFieldMetadata.CustomFieldNameColumn, timesheetCustomFieldMetadata.CustomFieldMetadata, timesheetCustomFieldMetadata2.CustomFieldMetadata);
	}

	[ItemInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.Calendar)]
	public void ValidateAllResourcesUsingBaseCalendar(IPlatformContext ctx, Guid baseCalendarUID)
	{
		ReportingResourceDataSet allResourcesUsingBaseCalendarData = GetPubDBReader(ctx).GetAllResourcesUsingBaseCalendarData(baseCalendarUID);
		for (int i = 0; i < allResourcesUsingBaseCalendarData.ResourceData.Rows.Count; i++)
		{
			ReportingResourceDataSet.ResourceDataRow resourceDataRow = allResourcesUsingBaseCalendarData.ResourceData[i];
			Comment(ctx, string.Format(CultureInfo.InvariantCulture, "Start Validate Resource UID: '{0}. Name: '{1}'.", new object[2]
			{
				resourceDataRow.ResourceUID,
				PIIUtility.FormatForPIIScrub(resourceDataRow.ResourceName)
			}));
			try
			{
				ValidateResourceCapacity(ctx, resourceDataRow.ResourceUID, resourceDataRow.ResourceName, CheckIfResourceTypeHasTimePhasedData(resourceDataRow));
			}
			catch (Exception ex)
			{
				Fail(ctx, string.Format(CultureInfo.InvariantCulture, "Validate resource capacity failed. Error: {0}.\nStack: {1}", new object[2] { ex.Message, ex.StackTrace }));
			}
			try
			{
				ValidateCustomFieldValuesForResources(ctx, resourceDataRow.ResourceUID, resourceDataRow.ResourceName);
			}
			catch (Exception ex2)
			{
				Fail(ctx, string.Format(CultureInfo.InvariantCulture, "Validate resource custom field values failed. Error: {0}.\nStack: {1}", new object[2] { ex2.Message, ex2.StackTrace }));
			}
		}
	}

	[ItemInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.Resource)]
	public void ValidateResource(IPlatformContext ctx, Guid resourceUID)
	{
		ReportingResourceDataSet resourceData = GetRDBReader(ctx).GetResourceData(resourceUID);
		ReportingResourceDataSet resourceData2 = GetPubDBReader(ctx).GetResourceData(resourceUID);
		CompareDataTable(ctx, "Resource non time-phased data", new DataColumn[1] { resourceData.ResourceData.ResourceUIDColumn }, resourceData.ResourceData.ResourceNameColumn, resourceData.ResourceData, resourceData2.ResourceData);
		if (resourceData.ResourceData.Rows.Count > 0)
		{
			string resourceName = resourceData.ResourceData[0].ResourceName;
			try
			{
				ValidateResourceCapacity(ctx, resourceUID, resourceName, CheckIfResourceTypeHasTimePhasedData(resourceData.ResourceData[0]));
			}
			catch (Exception ex)
			{
				Fail(ctx, string.Format(CultureInfo.InvariantCulture, "Validate resource capacity failed. Error: {0}.\nStack: {1}", new object[2] { ex.Message, ex.StackTrace }));
			}
			try
			{
				ValidateCustomFieldValuesForResources(ctx, resourceUID, resourceName);
			}
			catch (Exception ex2)
			{
				Fail(ctx, string.Format(CultureInfo.InvariantCulture, "Validate resource custom field values failed. Error: {0}.\nStack: {1}", new object[2] { ex2.Message, ex2.StackTrace }));
			}
		}
	}

	[ItemInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.ProjectData)]
	public void ValidateProject(IPlatformContext ctx, Guid projectUID)
	{
		if (projectUID == Microsoft.Office.Project.Server.Library.Reporting.const_ProjectTimesheetAdminUID)
		{
			ValidateTimesheetProject(ctx);
			return;
		}
		ValidateIntrinsicDatasets(ctx);
		ValidateProjectIntrinsicData(ctx, projectUID);
		ValidateProjectAllCustomFieldValues(ctx, projectUID);
	}

	[ItemInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.WorkflowPhases)]
	public void ValidatePhaseData(IPlatformContext ctx, Guid phaseUID)
	{
		ReportingWorkflowPhaseDataSet phaseMetadata = GetRDBReader(ctx).GetPhaseMetadata(phaseUID);
		ReportingWorkflowPhaseDataSet phaseMetadata2 = GetPubDBReader(ctx).GetPhaseMetadata(phaseUID);
		CompareDataTable(ctx, "Workflow Phase", new DataColumn[1] { phaseMetadata.WorkflowPhase.PhaseUIDColumn }, phaseMetadata.WorkflowPhase.PhaseNameColumn, phaseMetadata.WorkflowPhase, phaseMetadata2.WorkflowPhase);
	}

	[ItemInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.WorkflowStages)]
	public void ValidateStageData(IPlatformContext ctx, Guid stageUID)
	{
		ReportingWorkflowStageDataSet stageMetadata = GetRDBReader(ctx).GetStageMetadata(stageUID);
		ReportingWorkflowStageDataSet stageMetadata2 = GetPubDBReader(ctx).GetStageMetadata(stageUID);
		CompareDataTable(ctx, "Workflow Stage", new DataColumn[2]
		{
			stageMetadata.WorkflowStage.StageUIDColumn,
			stageMetadata.WorkflowStage.PhaseUIDColumn
		}, stageMetadata.WorkflowStage.StageNameColumn, stageMetadata.WorkflowStage, stageMetadata2.WorkflowStage);
	}

	[ItemInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.EnterpriseProjectTypes)]
	public void ValidateEptData(IPlatformContext ctx, Guid stageUID)
	{
		ReportingEnterpriseProjectTypeDataSet eptMetadata = GetRDBReader(ctx).GetEptMetadata(stageUID);
		ReportingEnterpriseProjectTypeDataSet eptMetadata2 = GetPubDBReader(ctx).GetEptMetadata(stageUID);
		CompareDataTable(ctx, "Enterprise Project Type", new DataColumn[1] { eptMetadata.EnterpriseProjectType.EnterpriseProjectTypeUIDColumn }, eptMetadata.EnterpriseProjectType.EnterpriseProjectTypeNameColumn, eptMetadata.EnterpriseProjectType, eptMetadata2.EnterpriseProjectType);
	}

	[ItemInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.ProjectWorkflowStatusData)]
	public void ValidateProjectWorkflowInfo(IPlatformContext ctx, Guid projectUID)
	{
		ReportingWorkflowStatusInformationDataSet projectWorkflowStatusInformation = GetRDBReader(ctx).GetProjectWorkflowStatusInformation(projectUID);
		ReportingWorkflowStatusInformationDataSet projectWorkflowStatusInformation2 = GetPubDBReader(ctx).GetProjectWorkflowStatusInformation(projectUID);
		CompareDataTable(ctx, "Project Workflow Information", new DataColumn[2]
		{
			projectWorkflowStatusInformation.WorkflowStatusInformation.ProjectUIDColumn,
			projectWorkflowStatusInformation.WorkflowStatusInformation.StageUIDColumn
		}, null, projectWorkflowStatusInformation.WorkflowStatusInformation, projectWorkflowStatusInformation2.WorkflowStatusInformation);
	}

	private void ValidateTimesheetProject(IPlatformContext ctx)
	{
		Comment(ctx, "Start validate the Timesheet Project UID");
		TimesheetProjectIntrinsicData timesheetProjectIntrinsicData = GetRDBReader(ctx).GetTimesheetProjectIntrinsicData();
		TimesheetProjectIntrinsicData timesheetProjectIntrinsicData2 = GetPubDBReader(ctx).GetTimesheetProjectIntrinsicData(ctx);
		GetRDBReader(ctx).CorrectTaskUid(timesheetProjectIntrinsicData2.tasksData);
		ReportingTaskDataSet.TaskDataRow taskDataRow = timesheetProjectIntrinsicData2.tasksData.TaskData.FindByTaskUID(Microsoft.Office.Project.Server.Library.Reporting.const_ProjectTimesheetAdminSummaryTaskUID);
		taskDataRow.TaskName = GetRDBReader(ctx).GetTimesheetProjectName();
		CompareDataTable(ctx, "Timesheet Project - Assignment data", new DataColumn[1] { timesheetProjectIntrinsicData.assignmentsData.AssignmentData.AssignmentUIDColumn }, null, timesheetProjectIntrinsicData.assignmentsData.AssignmentData, timesheetProjectIntrinsicData2.assignmentsData.AssignmentData);
		CompareDataTable(ctx, "Timesheet Project - Assignment time-phased data", new DataColumn[2]
		{
			timesheetProjectIntrinsicData.assignmentsTimephasedData.AssignmentTimephasedData.AssignmentUIDColumn,
			timesheetProjectIntrinsicData.assignmentsTimephasedData.AssignmentTimephasedData.TimeByDayColumn
		}, null, timesheetProjectIntrinsicData.assignmentsTimephasedData.AssignmentTimephasedData, timesheetProjectIntrinsicData2.assignmentsTimephasedData.AssignmentTimephasedData);
		CompareDataTable(ctx, "Timesheet Project - Task data", new DataColumn[1] { timesheetProjectIntrinsicData.tasksData.TaskData.TaskUIDColumn }, timesheetProjectIntrinsicData.tasksData.TaskData.TaskNameColumn, timesheetProjectIntrinsicData.tasksData.TaskData, timesheetProjectIntrinsicData2.tasksData.TaskData);
		if (timesheetProjectIntrinsicData.tasksTimephasedData.TaskTimephasedData.Rows.Count != 0)
		{
			Fail(ctx, string.Format(CultureInfo.InvariantCulture, "The Timesheet Project in RDB should not contain any time-phased task rows. It contains {0} rows.", new object[1] { timesheetProjectIntrinsicData.tasksTimephasedData.TaskTimephasedData.Rows.Count }));
		}
	}

	[ItemInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.ProjectWssData)]
	public void ValidateProjectWssData(IPlatformContext ctx, Guid projectUID)
	{
		SPWeb sPWebByProjectUid = GetWssReader(ctx).GetSPWebByProjectUid(projectUID);
		try
		{
			foreach (object wSSList in GetWssReader(ctx).WssTransferMetadata.WSSLists)
			{
				ValidateWssListData(ctx, projectUID, sPWebByProjectUid, (WssReader.WSSListMetadata)wSSList);
			}
			ValidateWssListItemAssociations(ctx, projectUID);
		}
		finally
		{
			((IDisposable)sPWebByProjectUid)?.Dispose();
		}
	}

	[ItemInvariantValidation(ValidationStore.ReportingStore, ValidationItemType.Timesheet)]
	public void ValidateTimesheet(IPlatformContext ctx, Guid timesheetUID)
	{
		ValidateTimesheetLines(ctx, timesheetUID);
		ValidateTimesheetActual(ctx, timesheetUID);
		ValidateTimesheetAdjustments(ctx, timesheetUID);
		ValidateCustomFieldValuesForTimesheet(ctx, timesheetUID);
	}

	private static int CalculateNumberOfExpectedTimephasedRows(DateTime start, DateTime end)
	{
		return (int)Math.Ceiling((end.Date - start.Date).TotalDays) + System.Convert.ToInt32(end > end.Date);
	}

	private static void CompareDataTable(IPlatformContext context, string comparisonName, DataColumn[] primaryKeyColumns, DataColumn helperColumn, DataTable reportingDataTable, DataTable publishedDataTable)
	{
		CompareDataTable(context, comparisonName, "Published DB", primaryKeyColumns, helperColumn, reportingDataTable, publishedDataTable, null);
	}

	private static void CompareDataTable(IPlatformContext context, string comparisonName, string strComparisonDB, DataColumn[] primaryKeyColumns, DataColumn helperColumn, DataTable reportingDataTable, DataTable comparedToDataTable, object lastSyncDate)
	{
		int num = context.Error.GetAllErrors().Length;
		int num2 = 0;
		Comment(context, string.Format(CultureInfo.InvariantCulture, "Start Compare {0}", new object[1] { comparisonName }));
		if (!CompareDataTablesSchema(context, comparisonName, reportingDataTable, comparedToDataTable, strComparisonDB))
		{
			return;
		}
		if (reportingDataTable.Rows.Count == 0 && comparedToDataTable.Rows.Count == 0)
		{
			Comment(context, string.Format(CultureInfo.InvariantCulture, "End compare {0}. No data found.", new object[1] { comparisonName }));
			return;
		}
		if (reportingDataTable.Rows.Count != comparedToDataTable.Rows.Count && !ErrorExclusion.TableRowCountMismatch(comparisonName, reportingDataTable.Rows.Count, comparedToDataTable.Rows.Count))
		{
			if (strComparisonDB == "WSS")
			{
				Warn(context, string.Format(CultureInfo.InvariantCulture, "Different row count while comparing {0}. On Reporting DB: {1}. On {2}: {3}. This is an ERROR only when at least one of the next row by row comparions returns an ERROR! The project may be up to date with the WSS changes, if published.", comparisonName, reportingDataTable.Rows.Count, strComparisonDB, comparedToDataTable.Rows.Count));
			}
			else if (strComparisonDB == ValidationSteps.ProjHierarchy_ChildProjects)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Different row count while comparing {0}. On Reporting DB: {1}. On {2}: {3}.This may be due to a race condition, if the Master and the child projects are attempted to be sync'ed at the same time", comparisonName, reportingDataTable.Rows.Count, strComparisonDB, comparedToDataTable.Rows.Count);
				if (ValidationOptions.GetInstance(context).IsAutoValidate)
				{
					Warn(context, message);
				}
				else
				{
					Fail(context, message);
				}
			}
			else
			{
				Fail(context, string.Format(CultureInfo.InvariantCulture, "Different row count while comparing {0}. On Reporting DB: {1}. On {2}: {3}", comparisonName, reportingDataTable.Rows.Count, strComparisonDB, comparedToDataTable.Rows.Count));
			}
		}
		foreach (DataRow row in reportingDataTable.Rows)
		{
			object[] array = new object[primaryKeyColumns.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = row[primaryKeyColumns[i].Ordinal];
			}
			DataRow dataRow2 = comparedToDataTable.Rows.Find(array);
			if (dataRow2 == null)
			{
				if (!ErrorExclusion.RowNotOnComparedDB(comparisonName, row))
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("Row not found on " + strComparisonDB + " while comparing " + comparisonName + ". On Reporting DB:");
					for (int j = 0; j < array.Length; j++)
					{
						stringBuilder.Append(" column " + primaryKeyColumns[j].ColumnName);
						stringBuilder.Append(" value='" + row[primaryKeyColumns[j].Ordinal].ToString() + "'");
					}
					if (helperColumn != null)
					{
						object obj = row[helperColumn.Ordinal];
						stringBuilder.Append(" column " + helperColumn.ColumnName + " value='" + obj.ToString() + "'");
					}
					if (strComparisonDB == "WSS")
					{
						stringBuilder.Append(". This is not necessarily an error. The project may be up to date with the WSS changes, if published.");
						Warn(context, stringBuilder.ToString());
					}
					else
					{
						Fail(context, stringBuilder.ToString());
					}
				}
				continue;
			}
			foreach (DataColumn column in reportingDataTable.Columns)
			{
				object obj2 = row[column.Ordinal];
				object obj3 = dataRow2[column.Ordinal];
				if (CompareValues(context, obj2, obj3))
				{
					num2++;
					continue;
				}
				object obj4 = null;
				if (helperColumn != null)
				{
					obj4 = row[helperColumn.Ordinal];
				}
				if (ErrorExclusion.DataPointMismatch(context, comparisonName, column.ColumnName, obj4) || (comparisonName == "Lookup table members" && column.ColumnName == "MemberDescription" && obj3 == DBNull.Value && System.Convert.ToString(dataRow2[primaryKeyColumns[0].ColumnName], CultureInfo.InvariantCulture) == System.Convert.ToString(LookupTables.ReportingLookupTableMemberNotSetUid, CultureInfo.InvariantCulture)))
				{
					continue;
				}
				if (comparisonName == "Timesheet Lines" && column.ColumnName == "TimesheetLineStatus" && (int)obj3 == 3)
				{
					int num3 = reportingDataTable.Columns.IndexOf("TimesheetLineType");
					if (num3 >= 0 && (int)row[num3] == 2)
					{
						Warn(context, string.Format(CultureInfo.InvariantCulture, "TimesheetLine status column is different (PubDB value = {0}, RDB value = {1}). If this is an upgraded server this may be ok!", new object[2] { obj3, obj2 }));
						continue;
					}
				}
				string text = "null";
				if (obj2 != null)
				{
					text = obj2.ToString();
					if (obj2 == DBNull.Value)
					{
						text = "NULL";
					}
				}
				string text2 = "null";
				if (obj3 != null)
				{
					text2 = obj3.ToString();
					if (obj3 == DBNull.Value)
					{
						text2 = "NULL";
					}
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("Mismatch found while comparing " + comparisonName + " in column " + column.ColumnName + ". ");
				stringBuilder2.Append("RDB Column Value: '" + text + "'. " + strComparisonDB + " Column Value: '" + text2 + "'.");
				stringBuilder2.Append(" Context: ");
				for (int k = 0; k < array.Length; k++)
				{
					stringBuilder2.Append(" PK column " + primaryKeyColumns[k].ColumnName);
					stringBuilder2.Append(" value: '" + row[primaryKeyColumns[k].Ordinal].ToString() + "'");
				}
				if (helperColumn != null)
				{
					stringBuilder2.Append(" column " + helperColumn.ColumnName + " value: '" + ((obj4 == null) ? "<NULL>" : obj4.ToString()) + "'");
				}
				if (strComparisonDB == "WSS")
				{
					if (lastSyncDate != null)
					{
						DateTime columnAsDateTime = PSDataTable.GetColumnAsDateTime(dataRow2, "ModifiedDate");
						stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, " WSS item modified date: {0}. RDB last WSS list successful syncronization date: {1}", new object[2] { columnAsDateTime, lastSyncDate }));
						if (columnAsDateTime.CompareTo(lastSyncDate) > 0)
						{
							stringBuilder2.Append(". The project may be up to date with the WSS changes, if published.");
							Warn(context, stringBuilder2.ToString());
						}
						else
						{
							Fail(context, stringBuilder2.ToString());
						}
					}
					else
					{
						stringBuilder2.Append(". The project may be up to date with the WSS changes, if published.");
						Warn(context, stringBuilder2.ToString());
					}
				}
				else
				{
					Fail(context, stringBuilder2.ToString());
				}
			}
		}
		foreach (DataRow row2 in comparedToDataTable.Rows)
		{
			object[] array2 = new object[primaryKeyColumns.Length];
			for (int l = 0; l < array2.Length; l++)
			{
				array2[l] = row2[primaryKeyColumns[l].Ordinal];
			}
			DataRow dataRow4 = reportingDataTable.Rows.Find(array2);
			if (dataRow4 != null || ErrorExclusion.RowNotOnRDB(comparisonName, row2))
			{
				continue;
			}
			StringBuilder stringBuilder3 = new StringBuilder();
			stringBuilder3.Append("Row not found on RDB while comparing " + comparisonName + ". On " + strComparisonDB + ":");
			for (int m = 0; m < array2.Length; m++)
			{
				stringBuilder3.Append(" column " + primaryKeyColumns[m].ColumnName);
				stringBuilder3.Append(" value='" + row2[primaryKeyColumns[m].Ordinal].ToString() + "'");
			}
			if (helperColumn != null)
			{
				object obj5 = row2[helperColumn.Ordinal];
				stringBuilder3.Append(" column " + helperColumn.ColumnName + " value='" + obj5.ToString() + "'");
			}
			if (strComparisonDB == "WSS")
			{
				if (lastSyncDate != null)
				{
					DateTime columnAsDateTime2 = PSDataTable.GetColumnAsDateTime(row2, "CreatedDate");
					stringBuilder3.Append(string.Format(CultureInfo.InvariantCulture, " WSS item created date: {0}. RDB last WSS list successful syncronization date: {1}", new object[2] { columnAsDateTime2, lastSyncDate }));
					if (columnAsDateTime2.CompareTo(lastSyncDate) > 0)
					{
						stringBuilder3.Append(". The project may be up to date with the WSS changes, if published.");
						Warn(context, stringBuilder3.ToString());
					}
					else
					{
						Fail(context, stringBuilder3.ToString());
					}
				}
				else
				{
					stringBuilder3.Append(". The project may be up to date with the WSS changes, if published.");
					Warn(context, stringBuilder3.ToString());
				}
			}
			else
			{
				Fail(context, stringBuilder3.ToString());
			}
		}
		int num4 = context.Error.GetAllErrors().Length;
		if (num == num4)
		{
			Pass(context, string.Format(CultureInfo.InvariantCulture, "End compare {0}. Compare OK. {1} rows compared. {2} data points validated.", new object[3]
			{
				comparisonName,
				reportingDataTable.Rows.Count,
				num2
			}));
		}
		else
		{
			Comment(context, string.Format(CultureInfo.InvariantCulture, "End compare {0}. {1} rows compared. {2} errors found.", new object[3]
			{
				comparisonName,
				reportingDataTable.Rows.Count,
				num4 - num
			}));
		}
	}

	private static bool CompareDataTablesSchema(IPlatformContext context, string comparisonName, DataTable reportingDataTable, DataTable comparedToDataTable, string strComparisonDB)
	{
		if (reportingDataTable.Columns.Count != comparedToDataTable.Columns.Count)
		{
			Fail(context, string.Format(CultureInfo.InvariantCulture, "While comparing {0}. The tables from {1} and RDB do not have the same number of columns. The RDB data table {2} has {3} columns. The {1} data table has {4} columns.", comparisonName, strComparisonDB, reportingDataTable.TableName, reportingDataTable.Columns.Count, comparedToDataTable.Columns.Count));
			return false;
		}
		bool result = true;
		for (int i = 0; i < reportingDataTable.Columns.Count; i++)
		{
			if (reportingDataTable.Columns[i].ColumnName != comparedToDataTable.Columns[i].ColumnName)
			{
				Fail(context, string.Format(CultureInfo.InvariantCulture, "The tables from {0} and RDB have a mismatch in the order of columns. Column {1}: RDB column name = '{2}', {0} column name = '{3}'", new object[3]
				{
					strComparisonDB,
					reportingDataTable.Columns[i].ColumnName,
					comparedToDataTable.Columns[i].ColumnName
				}));
				result = false;
			}
			if (reportingDataTable.Columns[i].Ordinal != comparedToDataTable.Columns[i].Ordinal)
			{
				Fail(context, string.Format(CultureInfo.InvariantCulture, "The tables from {0} and RDB have a mismatch in the order of columns. Column {1}: RDB column ordinal = '{2}', {0} column ordinal = '{3}'", new object[3]
				{
					strComparisonDB,
					reportingDataTable.Columns[i].Ordinal,
					comparedToDataTable.Columns[i].Ordinal
				}));
				result = false;
			}
		}
		return result;
	}

	private void ValidateLookupTableMembers(IPlatformContext ctx, Guid lookupTableUID, string lookupTableName)
	{
		if (lookupTableName != null)
		{
			Comment(ctx, string.Format(CultureInfo.InvariantCulture, "Start validate members for lookup table: '{0}' UID: '{1}'", new object[2]
			{
				PIIUtility.FormatForPIIScrub(lookupTableName),
				lookupTableUID
			}));
		}
		else
		{
			Comment(ctx, string.Format(CultureInfo.InvariantCulture, "Start validate members for lookup table UID: '{0}'", new object[1] { lookupTableUID }));
		}
		try
		{
			ReportingLookupTableDataSet lookupTableMembersData = GetRDBReader(ctx).GetLookupTableMembersData(lookupTableUID);
			ReportingLookupTableDataSet lookupTableMembersData2 = GetPubDBReader(ctx).GetLookupTableMembersData(lookupTableUID);
			CompareDataTable(ctx, "Lookup table members", new DataColumn[1] { lookupTableMembersData.LookupTableData.MemberUIDColumn }, lookupTableMembersData.LookupTableData.MemberValueColumn, lookupTableMembersData.LookupTableData, lookupTableMembersData2.LookupTableData);
		}
		catch (Exception ex)
		{
			Fail(ctx, string.Format(CultureInfo.InvariantCulture, "Validate lookup table members failed. Error: {0}.\nStack: {1}", new object[2] { ex.Message, ex.StackTrace }));
		}
	}

	private void ValidateResourceCapacity(IPlatformContext ctx, Guid resourceUID, string resourceName, bool canHaveCapacity)
	{
		Comment(ctx, string.Format(CultureInfo.InvariantCulture, "Start validate resource capacity for resource: '{0}' UID: '{1}'", new object[2]
		{
			PIIUtility.FormatForPIIScrub(resourceName),
			resourceUID
		}));
		ReportingResourceTimephasedDataSet resourceCapacityData = GetRDBReader(ctx).GetResourceCapacityData(resourceUID);
		ReportingResourceTimephasedDataSet reportingResourceTimephasedDataSet = (canHaveCapacity ? GetPubDBReader(ctx).GetResourceCapacityData(resourceUID) : new ReportingResourceTimephasedDataSet());
		CompareDataTable(ctx, "resource capacity", new DataColumn[2]
		{
			resourceCapacityData.ResourceTimephasedData.ResourceUIDColumn,
			resourceCapacityData.ResourceTimephasedData.TimeByDayColumn
		}, null, resourceCapacityData.ResourceTimephasedData, reportingResourceTimephasedDataSet.ResourceTimephasedData);
	}

	private void ValidateCustomFieldValuesForResources(IPlatformContext ctx, Guid resourceUID, string resourceName)
	{
		ReportingCustomFieldVariantDataSet resourceCustomFieldValues = GetRDBReader(ctx).GetResourceCustomFieldValues(resourceUID);
		ReportingCustomFieldVariantDataSet resourceCustomFieldValues2 = GetPubDBReader(ctx).GetResourceCustomFieldValues(resourceUID);
		CompareDataTable(ctx, string.Concat("Resource custom field values for resource '", resourceName, "' resource UID: '", resourceUID, "'"), new DataColumn[1] { resourceCustomFieldValues.CustomFieldValueData.CustomFieldValueUIDColumn }, resourceCustomFieldValues.CustomFieldValueData.CFValueColumn, resourceCustomFieldValues.CustomFieldValueData, resourceCustomFieldValues2.CustomFieldValueData);
	}

	private void ValidateCustomFieldValuesForTimesheet(IPlatformContext ctx, Guid timesheetUID)
	{
		ReportingCustomFieldVariantDataSet timesheetCustomFieldValues = GetRDBReader(ctx).GetTimesheetCustomFieldValues(timesheetUID);
		ReportingCustomFieldVariantDataSet timesheetCustomFieldValues2 = GetPubDBReader(ctx).GetTimesheetCustomFieldValues(timesheetUID);
		CompareDataTable(ctx, string.Format(CultureInfo.InvariantCulture, "Timesheet custom field values for timesheet UID: '{0}'", new object[1] { timesheetUID }), new DataColumn[1] { timesheetCustomFieldValues.CustomFieldValueData.CustomFieldValueUIDColumn }, timesheetCustomFieldValues.CustomFieldValueData.CFValueColumn, timesheetCustomFieldValues.CustomFieldValueData, timesheetCustomFieldValues2.CustomFieldValueData);
	}

	private static Dictionary<Guid, Guid> GetFixedCostAssignmentUidMapping(ReportingTaskDataSet tasksData)
	{
		Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
		for (int i = 0; i < tasksData.TaskData.Count; i++)
		{
			dictionary.Add(tasksData.TaskData[i].TaskUID, tasksData.TaskData[i].FixedCostAssignmentUID);
		}
		return dictionary;
	}

	private void ValidateRDBDataset(IPlatformContext ctx, DataSet rdbDataset, string databaseTableName)
	{
		Dictionary<string, ReportingDBReader.ColumnInfo> columnInfoList = GetRDBReader(ctx).GetColumnInfoList(databaseTableName);
		foreach (DataColumn column in rdbDataset.Tables[0].Columns)
		{
			if (!columnInfoList.ContainsKey(column.ColumnName))
			{
				Fail(ctx, string.Format(CultureInfo.InvariantCulture, "RDB schema and RDB dataset mismatch. Typed dataset: '{0}'. Column name: '{1}' not found in the RDB table '{2}'.", new object[3]
				{
					rdbDataset.GetType().Name,
					column.ColumnName,
					databaseTableName
				}));
			}
		}
		int num = 0;
		foreach (string key in columnInfoList.Keys)
		{
			if (!DatabaseColumnExcludedFromDataset(databaseTableName, key))
			{
				num++;
				if (rdbDataset.Tables[0].Columns.IndexOf(key) < 0)
				{
					Fail(ctx, string.Format(CultureInfo.InvariantCulture, "RDB schema and RDB dataset mismatch. RDB table: '{0}'. Column name: '{1}' not found in the typed dataset: '{2}'.", new object[3]
					{
						databaseTableName,
						key,
						rdbDataset.GetType().Name
					}));
				}
			}
		}
		if (rdbDataset.Tables[0].Columns.Count != num)
		{
			Fail(ctx, string.Format(CultureInfo.InvariantCulture, "RDB schema and RDB dataset mismatch. RDB table: '{0}'. Column count: {1}. RDB datset: '{2}'. Column count: {3}.", databaseTableName, num, rdbDataset.GetType().Name, rdbDataset.Tables[0].Columns.Count));
		}
		foreach (DataColumn column2 in rdbDataset.Tables[0].Columns)
		{
			if (columnInfoList.TryGetValue(column2.ColumnName, out var value))
			{
				string sqlTypeNameOfDatasetColumn = GetSqlTypeNameOfDatasetColumn(column2.DataType);
				if (!CompareDataType(value.StrType, sqlTypeNameOfDatasetColumn))
				{
					Fail(ctx, string.Format(CultureInfo.InvariantCulture, "RDB schema and RDB dataset mismatch. RDB table: '{0}'. RDB Column name: '{1}'. RDB column type: '{2}'. Typed dataset: '{3}'. Dataset column type: '{4}'.", databaseTableName, value.StrColumnName, value.StrType, rdbDataset.GetType().Name, column2.DataType.ToString()));
				}
			}
		}
	}

	private void ValidateIntrinsicDatasets(IPlatformContext ctx)
	{
		ValidateRDBDataset(ctx, new ReportingProjectDataSet(), "MSP_EpmProject");
		ValidateRDBDataset(ctx, new ReportingAssignmentDataSet(), "MSP_EpmAssignment");
		ValidateRDBDataset(ctx, new ReportingAssignmentBaselineDataSet(), "MSP_EpmAssignmentBaseline");
		ValidateRDBDataset(ctx, new ReportingAssignmentTimephasedDataSet(), "MSP_EpmAssignmentByDay");
		ValidateRDBDataset(ctx, new ReportingAssignmentBaselineTimephasedDataSet(), "MSP_EpmAssignmentBaselineByDay");
		ValidateRDBDataset(ctx, new ReportingTaskDataSet(), "MSP_EpmTask");
		ValidateRDBDataset(ctx, new ReportingTaskBaselineDataSet(), "MSP_EpmTaskBaseline");
		ValidateRDBDataset(ctx, new ReportingTaskTimephasedDataSet(), "MSP_EpmTaskByDay");
		ValidateRDBDataset(ctx, new ReportingTaskBaselineTimephasedDataSet(), "MSP_EpmTaskBaselineByDay");
	}

	private void ValidateProjectIntrinsicData(IPlatformContext ctx, Guid projectUID)
	{
		ProjectIntrinsicData projectIntrinsicData = GetRDBReader(ctx).GetProjectIntrinsicData(projectUID);
		Dictionary<Guid, Guid> fixedCostAssignmentUidMapping = GetFixedCostAssignmentUidMapping(projectIntrinsicData.tasksData);
		ProjectIntrinsicData projectIntrinsicData2 = GetPubDBReader(ctx).GetProjectIntrinsicData(ctx, projectUID, fixedCostAssignmentUidMapping);
		ValidateTimephasedAssignmentData(ctx, projectUID, projectIntrinsicData);
		ValidateTimephasedAssignmentBaselineData(ctx, projectUID, projectIntrinsicData);
		ValidateTimephasedTaskData(ctx, projectUID, projectIntrinsicData);
		ValidateTimephasedTaskBaselineData(ctx, projectUID, projectIntrinsicData);
		CompareDataTable(ctx, "Project data", new DataColumn[1] { projectIntrinsicData.projectData.ProjectData.ProjectUIDColumn }, projectIntrinsicData.projectData.ProjectData.ProjectNameColumn, projectIntrinsicData.projectData.ProjectData, projectIntrinsicData2.projectData.ProjectData);
		CompareDataTable(ctx, "Project committed data", new DataColumn[1] { projectIntrinsicData.projectData.ProjectData.ProjectUIDColumn }, projectIntrinsicData.projectCommitData.CommittedDecisionsData.ProjectUIDColumn, projectIntrinsicData.projectCommitData.CommittedDecisionsData, projectIntrinsicData2.projectCommitData.CommittedDecisionsData);
		CompareDataTable(ctx, "Project hierarchy - parent projects", new DataColumn[1] { projectIntrinsicData.projectChildren.ProjectHierarchy.ProjectHierarchyUIDColumn }, null, projectIntrinsicData.projectChildren.ProjectHierarchy, projectIntrinsicData2.projectChildren.ProjectHierarchy);
		CompareDataTable(ctx, ValidationSteps.ProjHierarchy_ChildProjects, new DataColumn[1] { projectIntrinsicData.projectParents.ProjectHierarchy.ProjectHierarchyUIDColumn }, null, projectIntrinsicData.projectParents.ProjectHierarchy, projectIntrinsicData2.projectParents.ProjectHierarchy);
		CompareDataTable(ctx, "Assignment data", new DataColumn[1] { projectIntrinsicData.assignmentsData.AssignmentData.AssignmentUIDColumn }, null, projectIntrinsicData.assignmentsData.AssignmentData, projectIntrinsicData2.assignmentsData.AssignmentData);
		CompareDataTable(ctx, "Assignment baseline data", new DataColumn[2]
		{
			projectIntrinsicData.assignmentsBaselineData.AssignmentBaselineData.AssignmentUIDColumn,
			projectIntrinsicData.assignmentsBaselineData.AssignmentBaselineData.BaselineNumberColumn
		}, null, projectIntrinsicData.assignmentsBaselineData.AssignmentBaselineData, projectIntrinsicData2.assignmentsBaselineData.AssignmentBaselineData);
		bool flag = GetRDBReader(ctx).MustValidateTimephasedData(projectUID);
		if (flag)
		{
			CompareDataTable(ctx, "Assignment time-phased data", new DataColumn[2]
			{
				projectIntrinsicData.assignmentsTimephasedData.AssignmentTimephasedData.AssignmentUIDColumn,
				projectIntrinsicData.assignmentsTimephasedData.AssignmentTimephasedData.TimeByDayColumn
			}, null, projectIntrinsicData.assignmentsTimephasedData.AssignmentTimephasedData, projectIntrinsicData2.assignmentsTimephasedData.AssignmentTimephasedData);
			CompareDataTable(ctx, "Assignment time-phased baseline data", new DataColumn[3]
			{
				projectIntrinsicData.assignmentsBaselineTimephasedData.AssignmentTimephasedBaselineData.AssignmentUIDColumn,
				projectIntrinsicData.assignmentsBaselineTimephasedData.AssignmentTimephasedBaselineData.TimeByDayColumn,
				projectIntrinsicData.assignmentsBaselineTimephasedData.AssignmentTimephasedBaselineData.BaselineNumberColumn
			}, null, projectIntrinsicData.assignmentsBaselineTimephasedData.AssignmentTimephasedBaselineData, projectIntrinsicData2.assignmentsBaselineTimephasedData.AssignmentTimephasedBaselineData);
		}
		CompareDataTable(ctx, "Task data", new DataColumn[1] { projectIntrinsicData.tasksData.TaskData.TaskUIDColumn }, projectIntrinsicData.tasksData.TaskData.TaskNameColumn, projectIntrinsicData.tasksData.TaskData, projectIntrinsicData2.tasksData.TaskData);
		CompareDataTable(ctx, "Task baseline data", new DataColumn[2]
		{
			projectIntrinsicData.tasksBaselineData.TaskBaselineData.TaskUIDColumn,
			projectIntrinsicData.tasksBaselineData.TaskBaselineData.BaselineNumberColumn
		}, null, projectIntrinsicData.tasksBaselineData.TaskBaselineData, projectIntrinsicData2.tasksBaselineData.TaskBaselineData);
		if (flag)
		{
			CompareDataTable(ctx, "Task time-phased data", new DataColumn[2]
			{
				projectIntrinsicData.tasksTimephasedData.TaskTimephasedData.TaskUIDColumn,
				projectIntrinsicData.tasksTimephasedData.TaskTimephasedData.TimeByDayColumn
			}, null, projectIntrinsicData.tasksTimephasedData.TaskTimephasedData, projectIntrinsicData2.tasksTimephasedData.TaskTimephasedData);
			CompareDataTable(ctx, "Task time-phased baseline data", new DataColumn[3]
			{
				projectIntrinsicData.tasksBaselineTimephasedData.TaskTimephasedBaselineData.TaskUIDColumn,
				projectIntrinsicData.tasksBaselineTimephasedData.TaskTimephasedBaselineData.TimeByDayColumn,
				projectIntrinsicData.tasksBaselineTimephasedData.TaskTimephasedBaselineData.BaselineNumberColumn
			}, null, projectIntrinsicData.tasksBaselineTimephasedData.TaskTimephasedBaselineData, projectIntrinsicData2.tasksBaselineTimephasedData.TaskTimephasedBaselineData);
		}
	}

	private void ValidateTimephasedTaskData(IPlatformContext ctx, Guid projectUID, ProjectIntrinsicData reportingProjectData)
	{
		DataTable expectedData = new DataTable();
		ctx.Dal.RunInNonTransactionedSession(delegate(IProjectServerSqlSession session)
		{
			string cmdText = "SELECT\r\n                        TD.TaskUID,\r\n                        TD.TimeByDay,\r\n                        SUM (ISNULL(AD.AssignmentCost, 0)) AS TaskCost,\r\n                        SUM (ISNULL(AD.AssignmentActualCost, 0)) AS TaskActualCost,\r\n                        SUM (ISNULL(AD.AssignmentWork, 0)) AS TaskWork,\r\n                        SUM (ISNULL(AD.AssignmentOvertimeWork, 0)) AS TaskOvertimeWork,\r\n                        SUM (ISNULL(AD.AssignmentActualWork, 0)) AS TaskActualWork,\r\n                        SUM (ISNULL(AD.AssignmentBudgetCost, 0)) AS TaskBudgetCost,\r\n                        SUM (ISNULL(AD.AssignmentBudgetWork, 0)) AS TaskBudgetWork,\r\n                        SUM (ISNULL(AD.AssignmentResourcePlanWork, 0)) AS TaskResourcePlanWork\r\n                    FROM pjrep.MSP_TVF_EpmTaskByDay(@siteId) TD\r\n                    INNER JOIN\r\n                        (\r\n                        SELECT\r\n                            TDD.TaskUID AS ParentID,\r\n                            CT.TaskUID AS TaskUID,\r\n                            CT.ProjectUID AS ProjectUID\r\n                        FROM pjrep.MSP_TVF_EpmTask(@siteId) TDD\r\n                        OUTER APPLY pjrep.MFN_Epm_GetChildrenActiveTasks(@siteId, @ProjectUID, TDD.TaskUID) AS CT\r\n                        WHERE CT.ProjectUID = @ProjectUID\r\n                        ) AS TT\r\n                        ON TD.TaskUID = TT.ParentID\r\n                    INNER JOIN pjrep.MSP_TVF_EpmAssignmentByDay(@siteId) AS AD\r\n                        ON AD.ProjectUID = TT.ProjectUID\r\n                        AND AD.TaskUID = TT.TaskUID\r\n                        AND AD.TimeByDay = TD.TimeByDay\r\n                    WHERE TD.ProjectUID = @ProjectUID\r\n                        AND TaskCost + TaskActualCost + TaskWork + TaskOvertimeWork + TaskActualWork + TaskBudgetCost + TaskBudgetWork + TaskResourcePlanWork > 0\r\n                    GROUP BY TD.TaskUID, TD.TimeByDay";
			IProjectServerDataReader projectServerDataReader = session.ExecuteCommandDataReader(new SqlCommand(cmdText)
			{
				Parameters = 
				{
					new SqlParameter("@siteId", ctx.SiteId),
					new SqlParameter("@ProjectUID", projectUID)
				}
			});
			if (projectServerDataReader.HasRows)
			{
				expectedData.Load(projectServerDataReader);
			}
			ULS.SendTraceTag(20722767u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Loaded {0} rows in expectedData table", expectedData.Rows.Count);
		});
		DataRow[] array = reportingProjectData.tasksTimephasedData.TaskTimephasedData.Select("TaskCost + TaskActualCost + TaskWork + TaskOvertimeWork + TaskActualWork + TaskBudgetCost + TaskBudgetWork + TaskResourcePlanWork > 0");
		DataTable dataTable = ((array.Length > 0) ? array.CopyToDataTable() : new DataTable());
		if (dataTable.Rows.Count != expectedData.Rows.Count)
		{
			string message = $"Found {dataTable.Rows.Count} TaskByDay rows. Expected {expectedData.Rows.Count}";
			Fail(ctx, message);
		}
		else
		{
			ULS.SendTraceTag(20722768u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "{0} task rows match", expectedData.Rows.Count);
		}
		string[] array2 = new string[8] { "TaskCost", "TaskActualCost", "TaskWork", "TaskOvertimeWork", "TaskActualWork", "TaskBudgetCost", "TaskBudgetWork", "TaskResourcePlanWork" };
		foreach (DataRow row in dataTable.Rows)
		{
			Guid guid = (Guid)row["TaskUID"];
			DateTime dateTime = (DateTime)row["TimeByDay"];
			DataRow dataRow2 = expectedData.Select(string.Format(CultureInfo.InvariantCulture, "TaskUID = '{0}' and TimeByDay = '{1}'", new object[2] { guid, dateTime }))[0];
			string[] array3 = array2;
			foreach (string text in array3)
			{
				decimal num2 = 0m;
				decimal num3 = 0m;
				if (row[text].GetType() == typeof(decimal))
				{
					num2 = (decimal)row[text];
				}
				if (dataRow2[text].GetType() == typeof(decimal))
				{
					num3 = (decimal)dataRow2[text];
				}
				if (num2 != num3)
				{
					string message2 = $"Column [{text}] for row [{guid}][{dateTime}] did not match. Expected: {num3} Actual: {num2}";
					Fail(ctx, message2);
				}
			}
		}
	}

	private void ValidateTimesheetLines(IPlatformContext ctx, Guid timesheetUID)
	{
		ReportingTimesheetLineDataSet reportingAllTimesheetLines = GetRDBReader(ctx).GetReportingAllTimesheetLines(timesheetUID);
		ReportingTimesheetLineDataSet reportingAllTimesheetLines2 = GetPubDBReader(ctx).GetReportingAllTimesheetLines(timesheetUID);
		CompareDataTable(ctx, "Timesheet Lines", new DataColumn[1] { reportingAllTimesheetLines.TimesheetLineData.TimesheetLineUIDColumn }, null, reportingAllTimesheetLines.TimesheetLineData, reportingAllTimesheetLines2.TimesheetLineData);
	}

	private void ValidateTimesheetActual(IPlatformContext ctx, Guid timesheetUID)
	{
		ReportingTimesheetActualDataSet reportingTimesheetActual = GetRDBReader(ctx).GetReportingTimesheetActual(timesheetUID);
		ReportingTimesheetActualDataSet reportingTimesheetActual2 = GetPubDBReader(ctx).GetReportingTimesheetActual(timesheetUID);
		CompareDataTable(ctx, "Timesheet Actual", new DataColumn[2]
		{
			reportingTimesheetActual.TimesheetActualData.TimesheetLineUIDColumn,
			reportingTimesheetActual.TimesheetActualData.TimeByDayColumn
		}, null, reportingTimesheetActual.TimesheetActualData, reportingTimesheetActual2.TimesheetActualData);
	}

	private void ValidateTimesheetAdjustments(IPlatformContext ctx, Guid timesheetUID)
	{
		ReportingTimesheetAdjustmentDataSet reportingTimesheetAdjustment = GetRDBReader(ctx).GetReportingTimesheetAdjustment(timesheetUID);
		ReportingTimesheetAdjustmentDataSet reportingTimesheetAdjustment2 = GetPubDBReader(ctx).GetReportingTimesheetAdjustment(timesheetUID);
		CompareDataTable(ctx, "Timesheet Adjustments", new DataColumn[3]
		{
			reportingTimesheetAdjustment.TimesheetAdjustmentData.AdjustmentUIDColumn,
			reportingTimesheetAdjustment.TimesheetAdjustmentData.TimesheetLineUIDColumn,
			reportingTimesheetAdjustment.TimesheetAdjustmentData.TimeByDayColumn
		}, null, reportingTimesheetAdjustment.TimesheetAdjustmentData, reportingTimesheetAdjustment2.TimesheetAdjustmentData);
	}

	private void ValidateWssListData(IPlatformContext ctx, Guid projectUID, SPWeb sharepointWeb, WssReader.WSSListMetadata wssList)
	{
		try
		{
			DateTime reportingWSSListLastSyncDate = GetRDBReader(ctx).GetReportingWSSListLastSyncDate(projectUID, wssList.ListType);
			DataSet reportingProjectWSSListData = GetRDBReader(ctx).GetReportingProjectWSSListData(projectUID, wssList.WSSListDataSet);
			DataSet reportingProjectWSSListData2 = GetWssReader(ctx).GetReportingProjectWSSListData(projectUID, sharepointWeb, wssList);
			CompareDataTable(ctx, wssList.RDBTableName, "WSS", new DataColumn[2]
			{
				reportingProjectWSSListData.Tables[0].Columns[0],
				reportingProjectWSSListData.Tables[0].Columns[1]
			}, null, reportingProjectWSSListData.Tables[0], reportingProjectWSSListData2.Tables[0], reportingWSSListLastSyncDate);
		}
		catch (Exception)
		{
			throw;
		}
	}

	private void ValidateWssListItemAssociations(IPlatformContext ctx, Guid projectUID)
	{
		ReportingWSSListItemAssociationDataSet reportingWSSListItemAssociations = GetRDBReader(ctx).GetReportingWSSListItemAssociations(projectUID);
		ReportingWSSListItemAssociationDataSet reportingWSSListItemAssociations2 = GetPubDBReader(ctx).GetReportingWSSListItemAssociations(projectUID);
		CompareDataTable(ctx, "WSS ListItemAssociation", "WSS", new DataColumn[9]
		{
			reportingWSSListItemAssociations.WSSListItemAssociationData.Object1ProjectUIDColumn,
			reportingWSSListItemAssociations.WSSListItemAssociationData.Object1TypeColumn,
			reportingWSSListItemAssociations.WSSListItemAssociationData.Object1ProjectItemUIDColumn,
			reportingWSSListItemAssociations.WSSListItemAssociationData.Object1SPItemIDColumn,
			reportingWSSListItemAssociations.WSSListItemAssociationData.Object2ProjectUIDColumn,
			reportingWSSListItemAssociations.WSSListItemAssociationData.Object2TypeColumn,
			reportingWSSListItemAssociations.WSSListItemAssociationData.Object2ProjectItemUIDColumn,
			reportingWSSListItemAssociations.WSSListItemAssociationData.Object2SPItemIDColumn,
			reportingWSSListItemAssociations.WSSListItemAssociationData.RelationshipTypeIDColumn
		}, null, reportingWSSListItemAssociations.WSSListItemAssociationData, reportingWSSListItemAssociations2.WSSListItemAssociationData, null);
	}

	private void ValidateCustomFieldValuesForProject(IPlatformContext ctx, Guid projectUID)
	{
		ReportingCustomFieldVariantDataSet projectCustomFieldValues = GetRDBReader(ctx).GetProjectCustomFieldValues(projectUID);
		ReportingCustomFieldVariantDataSet projectCustomFieldValues2 = GetPubDBReader(ctx).GetProjectCustomFieldValues(projectUID);
		CompareDataTable(ctx, "Project custom field values", new DataColumn[1] { projectCustomFieldValues.CustomFieldValueData.CustomFieldValueUIDColumn }, projectCustomFieldValues.CustomFieldValueData.CFValueColumn, projectCustomFieldValues.CustomFieldValueData, projectCustomFieldValues2.CustomFieldValueData);
	}

	private void ValidateCustomFieldValuesForTasks(IPlatformContext ctx, Guid projectUID)
	{
		ReportingCustomFieldVariantDataSet taskCustomFieldValues = GetRDBReader(ctx).GetTaskCustomFieldValues(projectUID);
		ReportingCustomFieldVariantDataSet taskCustomFieldValues2 = GetPubDBReader(ctx).GetTaskCustomFieldValues(projectUID);
		CompareDataTable(ctx, "Task custom field values", new DataColumn[1] { taskCustomFieldValues.CustomFieldValueData.CustomFieldValueUIDColumn }, taskCustomFieldValues.CustomFieldValueData.CFValueColumn, taskCustomFieldValues.CustomFieldValueData, taskCustomFieldValues2.CustomFieldValueData);
	}

	private void ValidateCustomFieldValuesForAssignments(IPlatformContext ctx, Guid projectUID)
	{
		ReportingCustomFieldVariantDataSet assignmentCustomFieldValues = GetRDBReader(ctx).GetAssignmentCustomFieldValues(projectUID);
		ReportingCustomFieldVariantDataSet assignmentCustomFieldValues2 = GetPubDBReader(ctx).GetAssignmentCustomFieldValues(projectUID);
		CompareDataTable(ctx, "Assignment custom field values", new DataColumn[1] { assignmentCustomFieldValues.CustomFieldValueData.CustomFieldValueUIDColumn }, assignmentCustomFieldValues.CustomFieldValueData.CFValueColumn, assignmentCustomFieldValues.CustomFieldValueData, assignmentCustomFieldValues2.CustomFieldValueData);
	}

	private void ValidateProjectAllCustomFieldValues(IPlatformContext ctx, Guid projectUID)
	{
		ValidateCustomFieldValuesForProject(ctx, projectUID);
		ValidateCustomFieldValuesForTasks(ctx, projectUID);
		ValidateCustomFieldValuesForAssignments(ctx, projectUID);
	}

	private static bool ValidateNumberOfTimephasedRowsForAssignmentData(IPlatformContext platformContext, DataRow nonTimephasedDataRow, int numTimephasedRows)
	{
		Guid guid = (Guid)nonTimephasedDataRow["ProjectUID"];
		Guid guid2 = (Guid)nonTimephasedDataRow["AssignmentUID"];
		int num = (int)nonTimephasedDataRow["AssignmentType"];
		if (num == 2 || num == 4)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Table MSP_EpmAssignment: ProjectUID {0}, AssignmentUID {1} - AssignmentType is {2}, skipping validation for this assignment type.", new object[3]
			{
				guid.ToString(string.Empty, CultureInfo.InvariantCulture),
				guid2.ToString(string.Empty, CultureInfo.InvariantCulture),
				num.ToString(CultureInfo.InvariantCulture)
			});
			Warn(platformContext, message);
			return false;
		}
		object obj = nonTimephasedDataRow["AssignmentStartDate"];
		object obj2 = nonTimephasedDataRow["AssignmentFinishDate"];
		if (obj.Equals(DBNull.Value) || obj2.Equals(DBNull.Value))
		{
			string message2 = string.Format(CultureInfo.InvariantCulture, "Table MSP_EpmAssignment: ProjectUID {0}, AssignmentUID {1} - one of start date and end date is null", new object[2]
			{
				guid.ToString(string.Empty, CultureInfo.InvariantCulture),
				guid2.ToString(string.Empty, CultureInfo.InvariantCulture)
			});
			Warn(platformContext, message2);
			return false;
		}
		int num2 = CalculateNumberOfExpectedTimephasedRows((DateTime)obj, (DateTime)obj2);
		if (numTimephasedRows != num2)
		{
			string message3 = string.Format(CultureInfo.InvariantCulture, "Table MSP_EpmAssignment: ProjectUID {0}, AssignmentUID {1} - duration of non-timephased row is {2}, where as there are {3} rows in timephased data table MSP_EpmAssignmentByDay.", guid.ToString(string.Empty, CultureInfo.InvariantCulture), guid2.ToString(string.Empty, CultureInfo.InvariantCulture), num2.ToString(CultureInfo.InvariantCulture), numTimephasedRows.ToString(CultureInfo.InvariantCulture));
			Fail(platformContext, message3);
			return false;
		}
		return true;
	}

	private static bool ValidateNumberOfTimephasedRowsForAssignmentBaselineData(IPlatformContext platformContext, DataRow nonTimephasedDataRow, int numTimephasedRows)
	{
		ReportingAssignmentBaselineDataSet.AssignmentBaselineDataRow assignmentBaselineDataRow = nonTimephasedDataRow as ReportingAssignmentBaselineDataSet.AssignmentBaselineDataRow;
		int baselineNumber = assignmentBaselineDataRow.BaselineNumber;
		Guid assignmentUID = assignmentBaselineDataRow.AssignmentUID;
		Guid projectUID = assignmentBaselineDataRow.ProjectUID;
		if (assignmentBaselineDataRow.IsAssignmentBaselineStartDateNull() || assignmentBaselineDataRow.IsAssignmentBaselineFinishDateNull())
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Table MSP_EpmAssignmentBaseline: BaselineNumber {0}, AssignmentUID {1}, ProjectUID {2} - one of start date and end date is null", new object[3]
			{
				baselineNumber.ToString(CultureInfo.InvariantCulture),
				assignmentUID.ToString(string.Empty, CultureInfo.InvariantCulture),
				projectUID.ToString(string.Empty, CultureInfo.InvariantCulture)
			});
			Warn(platformContext, message);
			return false;
		}
		int num = CalculateNumberOfExpectedTimephasedRows(assignmentBaselineDataRow.AssignmentBaselineStartDate, assignmentBaselineDataRow.AssignmentBaselineFinishDate);
		decimal num2 = 0m;
		if (!assignmentBaselineDataRow.IsAssignmentBaselineCostNull())
		{
			num2 += assignmentBaselineDataRow.AssignmentBaselineCost;
		}
		if (!assignmentBaselineDataRow.IsAssignmentBaselineBudgetCostNull())
		{
			num2 += assignmentBaselineDataRow.AssignmentBaselineBudgetCost;
		}
		if (!assignmentBaselineDataRow.IsAssignmentBaselineWorkNull())
		{
			num2 += assignmentBaselineDataRow.AssignmentBaselineWork;
		}
		if (!assignmentBaselineDataRow.IsAssignmentBaselineMaterialWorkNull())
		{
			num2 += assignmentBaselineDataRow.AssignmentBaselineMaterialWork;
		}
		if (!assignmentBaselineDataRow.IsAssignmentBaselineBudgetWorkNull())
		{
			num2 += assignmentBaselineDataRow.AssignmentBaselineBudgetWork;
		}
		if (!assignmentBaselineDataRow.IsAssignmentBaselineBudgetMaterialWorkNull())
		{
			num2 += assignmentBaselineDataRow.AssignmentBaselineBudgetMaterialWork;
		}
		if (!assignmentBaselineDataRow.IsAssignmentBaselineBudgetMaterialWorkNull())
		{
			num2 += assignmentBaselineDataRow.AssignmentBaselineBudgetMaterialWork;
		}
		if (num2 == 0m && numTimephasedRows == 0)
		{
			return true;
		}
		if (numTimephasedRows != num)
		{
			string message2 = string.Format(CultureInfo.InvariantCulture, "Table MSP_EpmAssignmentBaseline: BaselineNumber {0}, AssignmentUID {1}, ProjectUID {2} - duration of non-timephased row is {3}, where as there are {4} rows in timephased data table MSP_EpmAssignmentBaselineByDay.", baselineNumber, assignmentUID, projectUID, num, numTimephasedRows);
			Fail(platformContext, message2);
			return false;
		}
		return true;
	}

	private static bool ValidateNumberOfTimephasedRowsForTaskBaselineData(IPlatformContext platformContext, DataRow nonTimephasedDataRow, int numTimephasedRows)
	{
		int num = (int)nonTimephasedDataRow["BaselineNumber"];
		Guid guid = (Guid)nonTimephasedDataRow["TaskUID"];
		Guid guid2 = (Guid)nonTimephasedDataRow["ProjectUID"];
		object obj = nonTimephasedDataRow["TaskBaselineStartDate"];
		object obj2 = nonTimephasedDataRow["TaskBaselineFinishDate"];
		if (obj.Equals(DBNull.Value) || obj2.Equals(DBNull.Value))
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Table MSP_EpmTaskBaseline: BaselineNumber {0}, ProjectUID {1}, TaskUID {2} - one of start date and end date is null", new object[3]
			{
				num.ToString(CultureInfo.InvariantCulture),
				guid2.ToString(string.Empty, CultureInfo.InvariantCulture),
				guid.ToString(string.Empty, CultureInfo.InvariantCulture)
			});
			Warn(platformContext, message);
			return false;
		}
		int num2 = CalculateNumberOfExpectedTimephasedRows((DateTime)obj, (DateTime)obj2);
		if (numTimephasedRows != num2)
		{
			string message2 = string.Format(CultureInfo.InvariantCulture, "Table MSP_EpmTaskBaseline: BaselineNumber {0}, ProjectUID {1}, TaskUID {2} - duration of non-timephased row is {3}, where as there are {4} rows in timephased data table MSP_EpmTaskBaselineByDay.", num.ToString(CultureInfo.InvariantCulture), guid2.ToString(string.Empty, CultureInfo.InvariantCulture), guid.ToString(string.Empty, CultureInfo.InvariantCulture), num2.ToString(CultureInfo.InvariantCulture), numTimephasedRows.ToString(CultureInfo.InvariantCulture));
			Fail(platformContext, message2);
			return false;
		}
		return true;
	}

	private static void ValidateTimephasedAssignmentData(IPlatformContext platformContext, Guid projectUid, ProjectIntrinsicData reportingProjectData)
	{
		ValidateNumberOfTimephasedRowsDelegate validateNumberOfTimephasedRowsDelegate = ValidateNumberOfTimephasedRowsForAssignmentData;
		ValidateTimephasedData(platformContext, projectUid, reportingProjectData.assignmentsData.AssignmentData, reportingProjectData.assignmentsTimephasedData.AssignmentTimephasedData, new string[1] { "AssignmentUID" }, new string[1] { "{0} = '{1}'" }, new string[14]
		{
			"AssignmentCost", "AssignmentOvertimeCost", "AssignmentActualCost", "AssignmentActualOvertimeCost", "AssignmentWork", "AssignmentOvertimeWork", "AssignmentActualWork", "AssignmentActualOvertimeWork", "AssignmentMaterialWork", "AssignmentMaterialActualWork",
			"AssignmentBudgetCost", "AssignmentBudgetWork", "AssignmentBudgetMaterialWork", "AssignmentResourcePlanWork"
		}, new decimal[14]
		{
			0.01m, 0.01m, 0.01m, 0.01m, 0.01m, 0.01m, 0.01m, 0.01m, 0.01m, 0.01m,
			0.01m, 0.01m, 0.01m, 0.01m
		}, validateNumberOfTimephasedRowsDelegate);
	}

	private static void ValidateTimephasedAssignmentBaselineData(IPlatformContext platformContext, Guid projectUid, ProjectIntrinsicData reportingProjectData)
	{
		ValidateNumberOfTimephasedRowsDelegate validateNumberOfTimephasedRowsDelegate = ValidateNumberOfTimephasedRowsForAssignmentBaselineData;
		ValidateTimephasedData(platformContext, projectUid, reportingProjectData.assignmentsBaselineData.AssignmentBaselineData, reportingProjectData.assignmentsBaselineTimephasedData.AssignmentTimephasedBaselineData, new string[2] { "AssignmentUID", "BaselineNumber" }, new string[2] { "{0} = '{1}'", "{0} = {1}" }, new string[6] { "AssignmentBaselineCost", "AssignmentBaselineWork", "AssignmentBaselineMaterialWork", "AssignmentBaselineBudgetCost", "AssignmentBaselineBudgetWork", "AssignmentBaselineBudgetMaterialWork" }, new decimal[6] { 0.01m, 0.01m, 0.01m, 0.01m, 0.01m, 0.01m }, validateNumberOfTimephasedRowsDelegate);
	}

	private static void ValidateTimephasedTaskBaselineData(IPlatformContext platformContext, Guid projectUid, ProjectIntrinsicData reportingProjectData)
	{
		ValidateNumberOfTimephasedRowsDelegate validateNumberOfTimephasedRowsDelegate = ValidateNumberOfTimephasedRowsForTaskBaselineData;
		ValidateTimephasedData(platformContext, projectUid, reportingProjectData.tasksBaselineData.TaskBaselineData, reportingProjectData.tasksBaselineTimephasedData.TaskTimephasedBaselineData, new string[2] { "TaskUID", "BaselineNumber" }, new string[2] { "{0} = '{1}'", "{0} = {1}" }, new string[5] { "TaskBaselineCost", "TaskBaselineFixedCost", "TaskBaselineWork", "TaskBaselineBudgetCost", "TaskBaselineBudgetWork" }, new decimal[5] { 0.01m, 0.01m, 0.01m, 0.01m, 0.01m }, validateNumberOfTimephasedRowsDelegate);
	}

	private static void ValidateTimephasedData(IPlatformContext platformContext, Guid projectUid, DataTable nonTimephasedDataTable, DataTable timephasedDataTable, string[] selectColumnNames, string[] selectColumnNameFormatStrings, string[] validationColumnNames, decimal[] delta, ValidateNumberOfTimephasedRowsDelegate validateNumberOfTimephasedRowsDelegate)
	{
		foreach (DataRow row in nonTimephasedDataTable.Rows)
		{
			string filterExpression = GetFilterExpression(row, selectColumnNames, selectColumnNameFormatStrings);
			DataRow[] array = timephasedDataTable.Select(filterExpression);
			if (!validateNumberOfTimephasedRowsDelegate(platformContext, row, array.Length))
			{
				continue;
			}
			decimal[] array2 = new decimal[validationColumnNames.Length];
			DataRow[] array3 = array;
			foreach (DataRow dataRow2 in array3)
			{
				for (int j = 0; j < validationColumnNames.Length; j++)
				{
					array2[j] += (decimal)dataRow2[validationColumnNames[j]];
				}
			}
			for (int k = 0; k < validationColumnNames.Length; k++)
			{
				if (!EqualWithinDelta(array2[k], (decimal)row[validationColumnNames[k]], delta[k]))
				{
					string message = string.Format(CultureInfo.InvariantCulture, "ProjectUID {0}, FilterExpression {1}, table {2} column {3} = {4} where as in table {5} sum of timephased column {3} is {6}", projectUid.ToString(string.Empty, CultureInfo.InvariantCulture), filterExpression, nonTimephasedDataTable.TableName, validationColumnNames[k], row[validationColumnNames[k]].ToString(), timephasedDataTable.TableName, array2[k].ToString(CultureInfo.InvariantCulture));
					Fail(platformContext, message);
				}
			}
		}
	}

	private static string GetFilterExpression(DataRow dataRow, string[] selectColumnNames, string[] selectColumnNameFormatStrings)
	{
		if (selectColumnNames.Length == 0 || selectColumnNameFormatStrings.Length == 0 || selectColumnNames.Length != selectColumnNameFormatStrings.Length)
		{
			throw new ArgumentException("Improper selectColumnNames or selectColumnNameFormatStrings arguments!");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(selectColumnNameFormatStrings[0], selectColumnNames[0], dataRow[selectColumnNames[0]].ToString());
		for (int i = 1; i < selectColumnNames.Length; i++)
		{
			stringBuilder.AppendFormat(" AND " + selectColumnNameFormatStrings[i], selectColumnNames[i], dataRow[selectColumnNames[i]].ToString());
		}
		return stringBuilder.ToString();
	}

	private static bool EqualWithinDelta(decimal a, decimal b, decimal delta)
	{
		if (Math.Abs(a - b) < delta)
		{
			return true;
		}
		return false;
	}

	private static bool CompareDataType(string databaseColumnTypeName, string datasetTypeName)
	{
		return databaseColumnTypeName.ToUpperInvariant() switch
		{
			"UNIQUEIDENTIFIER" => string.Compare(datasetTypeName, "system.guid", StringComparison.OrdinalIgnoreCase) == 0, 
			"NVARCHAR" => string.Compare(datasetTypeName, "system.string", StringComparison.OrdinalIgnoreCase) == 0, 
			"DATETIME" => string.Compare(datasetTypeName, "system.datetime", StringComparison.OrdinalIgnoreCase) == 0, 
			"BIT" => string.Compare(datasetTypeName, "system.boolean", StringComparison.OrdinalIgnoreCase) == 0, 
			"INT" => string.Compare(datasetTypeName, "system.int32", StringComparison.OrdinalIgnoreCase) == 0, 
			"DECIMAL" => string.Compare(datasetTypeName, "system.decimal", StringComparison.OrdinalIgnoreCase) == 0, 
			"SMALLINT" => string.Compare(datasetTypeName, "system.int16", StringComparison.OrdinalIgnoreCase) == 0, 
			"NTEXT" => string.Compare(datasetTypeName, "system.string", StringComparison.OrdinalIgnoreCase) == 0, 
			_ => string.Compare(databaseColumnTypeName, datasetTypeName, StringComparison.OrdinalIgnoreCase) == 0, 
		};
	}

	private static string GetSqlTypeNameOfDatasetColumn(Type dataType)
	{
		return dataType.ToString();
	}

	private static bool DatabaseColumnExcludedFromDataset(string databaseTableName, string databaseColumnName)
	{
		if (databaseColumnName == "SiteId")
		{
			return true;
		}
		return false;
	}

	private static bool CompareValues(IPlatformContext context, object reportingValue, object comparedToValue)
	{
		try
		{
			if (reportingValue.GetType() == typeof(decimal))
			{
				decimal num = (decimal)reportingValue;
				decimal num2 = ((comparedToValue.GetType() == typeof(DBNull)) ? 0m : ((decimal)comparedToValue));
				decimal num3 = num - num2;
				return num3 > -0.00001m && num3 < 0.00001m;
			}
			return comparedToValue.Equals(reportingValue);
		}
		catch (Exception ex)
		{
			Fail(context, string.Format(CultureInfo.InvariantCulture, "Value comparision failed with exception [{0}] error: {1}", new object[2]
			{
				ex.GetType(),
				ex.Message
			}));
			return false;
		}
	}

	private static bool CheckIfResourceTypeHasTimePhasedData(ReportingResourceDataSet.ResourceDataRow resRow)
	{
		bool flag = (resRow.ResourceType != 2 && resRow.ResourceType != 20) || (!resRow.IsResourceIsTeamNull() && resRow.ResourceIsTeam);
		return !flag;
	}

	private static void Comment(IPlatformContext context, string message)
	{
		context.Error.SendTraceTag(1635017578u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "[SYSVAL INFO] {0}", new object[1] { message }));
	}

	private static void Pass(IPlatformContext context, string message)
	{
		context.Error.SendTraceTag(1635017828u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[SYSVAL PASS] {0}", new object[1] { message }));
	}

	private static void Warn(IPlatformContext context, string message)
	{
		context.Error.SendTraceTag(1635017829u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[SYSVAL WARNING] {0}", new object[1] { message }));
	}

	private static void Fail(IPlatformContext context, string message)
	{
		context.Error.AddGeneralErrorTag(1635017830u, ULSCat.msoulscat_Unknown, string.Empty, PSErrorID.ValidationMethodFailed, message);
	}
}
