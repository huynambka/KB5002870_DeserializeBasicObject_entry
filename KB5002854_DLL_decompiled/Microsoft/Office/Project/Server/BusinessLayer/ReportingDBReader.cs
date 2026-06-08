using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ReportingDBReader
{
	public class ColumnInfo
	{
		public string StrColumnName;

		public string StrType;

		public ColumnInfo(string strColumnName, string strType)
		{
			StrColumnName = strColumnName;
			StrType = strType;
		}
	}

	public IPlatformContext Context { get; set; }

	public ReportingTimeByDayDataSet GetTimeData()
	{
		return Context.Dal.Reporting.ReportingFiscalPeriod.GetTimeData();
	}

	public ReportingLookupTableMetadataDataSet GetAllLookupTablesMetadata()
	{
		return Context.Dal.Reporting.ReportingLookupTable.GetAllLookupTablesMetadata();
	}

	public ReportingLookupTableMetadataDataSet GetLookupTableMetadata(Guid lookupTableUID)
	{
		return Context.Dal.Reporting.ReportingLookupTable.GetLookupTableMetadata(lookupTableUID);
	}

	public ReportingLookupTableDataSet GetLookupTableMembersData(Guid lookupTableUID)
	{
		return Context.Dal.Reporting.ReportingLookupTable.GetLookupTableMembersData(lookupTableUID);
	}

	public ReportingCustomFieldMetadataDataSet GetAllCustomFieldMetadata()
	{
		return Context.Dal.Reporting.ReportingMetadata.GetAllCustomFieldMetadata();
	}

	public ReportingCustomFieldMetadataDataSet GetAllTimesheetCustomFieldMetadata()
	{
		return Context.Dal.Reporting.ReportingMetadata.GetAllTimesheetCustomFieldMetadata();
	}

	public ReportingCustomFieldMetadataDataSet GetTimesheetCustomFieldMetadata(Guid customFieldUID)
	{
		return Context.Dal.Reporting.ReportingMetadata.GetTimesheetCustomFieldMetadata(customFieldUID);
	}

	public ReportingCustomFieldMetadataDataSet GetCustomFieldMetadata(Guid customFieldUID)
	{
		return Context.Dal.Reporting.ReportingMetadata.GetCustomFieldMetadata(customFieldUID);
	}

	public ReportingMetadataOlapSettingsDataSet GetMetadataAttributeOlapSettings(Guid customFieldUID)
	{
		return Context.Dal.Reporting.ReportingMetadata.GetMetadataAttributeOlapSettings(customFieldUID);
	}

	public void GetAssignmentCustomFieldSuffix(out string assignmentTaskSuffix, out string assignmentResourceSuffix)
	{
		Context.Dal.Reporting.ReportingMetadata.GetAssignmentCustomFieldSuffix(out assignmentTaskSuffix, out assignmentResourceSuffix);
	}

	public void GetTimesheetCustomFieldSuffix(out string taskSuffix, out string resourceSuffix, out string assignmentTaskSuffix, out string assignmentResourceSuffix)
	{
		Context.Dal.Reporting.ReportingMetadata.GetTimesheetCustomFieldSuffix(out taskSuffix, out resourceSuffix, out assignmentTaskSuffix, out assignmentResourceSuffix);
	}

	public ReportingProjectsListDataSet GetProjectList()
	{
		return Context.Dal.Reporting.ReportingProject.GetListOfAllProjects();
	}

	public ReportingProjectCommitDataSet GetSolutionCommitData(Guid solutionUID)
	{
		return Context.Dal.Reporting.ReportingProject.GetReportingSolutionCommitData(solutionUID);
	}

	public ReportingProjectCommitDataSet GetAllCommitData()
	{
		return Context.Dal.Reporting.ReportingProject.GetReportingProjectCommitData(null);
	}

	public RDBValidationMethods.ProjectIntrinsicData GetProjectIntrinsicData(Guid projectUID)
	{
		RDBValidationMethods.ProjectIntrinsicData projectIntrinsicData = new RDBValidationMethods.ProjectIntrinsicData();
		projectIntrinsicData.projectData = Context.Dal.Reporting.ReportingProject.GetReportingProjectData(projectUID);
		projectIntrinsicData.projectCommitData = Context.Dal.Reporting.ReportingProject.GetReportingProjectCommitData(projectUID);
		projectIntrinsicData.projectChildren = Context.Dal.Reporting.ReportingProject.GetProjectChildren(projectUID);
		projectIntrinsicData.projectParents = Context.Dal.Reporting.ReportingProject.GetProjectParents(projectUID);
		projectIntrinsicData.assignmentsData = Context.Dal.Reporting.ReportingProject.GetReportingAssignmentData(projectUID);
		projectIntrinsicData.assignmentsBaselineData = Context.Dal.Reporting.ReportingProject.GetReportingAssignmentBaselineData2(projectUID);
		projectIntrinsicData.assignmentsTimephasedData = Context.Dal.Reporting.ReportingProject.GetReportingAssignmentTimephasedData2(projectUID);
		projectIntrinsicData.assignmentsBaselineTimephasedData = Context.Dal.Reporting.ReportingProject.GetReportingAssignmentBaselineTimephasedData2(projectUID);
		projectIntrinsicData.tasksData = Context.Dal.Reporting.ReportingProject.GetReportingTaskData(projectUID);
		projectIntrinsicData.tasksBaselineData = Context.Dal.Reporting.ReportingProject.GetReportingTaskBaselineData2(projectUID);
		projectIntrinsicData.tasksTimephasedData = Context.Dal.Reporting.ReportingProject.GetReportingTaskTimephasedData2(projectUID);
		projectIntrinsicData.tasksBaselineTimephasedData = Context.Dal.Reporting.ReportingProject.GetReportingTaskBaselineTimephasedData2(projectUID);
		return projectIntrinsicData;
	}

	public string GetTimesheetProjectName()
	{
		return Context.Dal.Reporting.ReportingProject.GetTimesheetProjectName();
	}

	public RDBValidationMethods.TimesheetProjectIntrinsicData GetTimesheetProjectIntrinsicData()
	{
		Guid const_ProjectTimesheetAdminUID = Microsoft.Office.Project.Server.Library.Reporting.const_ProjectTimesheetAdminUID;
		RDBValidationMethods.TimesheetProjectIntrinsicData timesheetProjectIntrinsicData = new RDBValidationMethods.TimesheetProjectIntrinsicData();
		timesheetProjectIntrinsicData.assignmentsData = Context.Dal.Reporting.ReportingProject.GetReportingAssignmentData(const_ProjectTimesheetAdminUID);
		timesheetProjectIntrinsicData.assignmentsTimephasedData = Context.Dal.Reporting.ReportingProject.GetReportingAssignmentTimephasedData2(const_ProjectTimesheetAdminUID);
		timesheetProjectIntrinsicData.tasksData = Context.Dal.Reporting.ReportingProject.GetReportingTaskData(const_ProjectTimesheetAdminUID);
		timesheetProjectIntrinsicData.tasksTimephasedData = Context.Dal.Reporting.ReportingProject.GetReportingTaskTimephasedData2(const_ProjectTimesheetAdminUID);
		return timesheetProjectIntrinsicData;
	}

	public void CorrectTaskUid(ReportingTaskDataSet taskData)
	{
		foreach (ReportingTaskDataSet.TaskDataRow row in taskData.TaskData.Rows)
		{
			if (row.TaskOutlineLevel == 2)
			{
				Guid taskParentUID = row.TaskParentUID;
				Guid classUid = (Guid)row["TaskClassUID"];
				Guid taskUIDForAdminClassTask = Context.Dal.Reporting.ReportingProject.GetTaskUIDForAdminClassTask(taskParentUID, classUid);
				row.TaskUID = taskUIDForAdminClassTask;
			}
		}
		taskData.TaskData.Columns.Remove(taskData.TaskData.Columns["TaskClassUID"]);
	}

	public ReportingResourceDataSet GetAllResourcesData()
	{
		return Context.Dal.Reporting.ReportingResource.GetReportingAllResourcesData();
	}

	public ReportingResourceDataSet GetResourceData(Guid resourceUID)
	{
		return Context.Dal.Reporting.ReportingResource.GetReportingResourceData(resourceUID);
	}

	public ReportingWorkflowPhaseDataSet GetPhaseMetadata(Guid phaseUID)
	{
		return Context.Dal.Reporting.ReportingWorkflow.GetWorkflowPhaseData(phaseUID);
	}

	public ReportingWorkflowStageDataSet GetStageMetadata(Guid stageUID)
	{
		return Context.Dal.Reporting.ReportingWorkflow.GetWorkflowStageData(stageUID);
	}

	public ReportingEnterpriseProjectTypeDataSet GetEptMetadata(Guid eptUID)
	{
		return Context.Dal.Reporting.ReportingWorkflow.GetEptData(eptUID);
	}

	public ReportingWorkflowPhaseDataSet GetAllPhasesMetadata()
	{
		return Context.Dal.Reporting.ReportingWorkflow.GetAllWorkflowPhasesData();
	}

	public ReportingWorkflowStageDataSet GetAllStagesMetadata()
	{
		return Context.Dal.Reporting.ReportingWorkflow.GetAllWorkflowStagesData();
	}

	public ReportingEnterpriseProjectTypeDataSet GetAllEptsMetadata()
	{
		return Context.Dal.Reporting.ReportingWorkflow.GetAllEptsData();
	}

	public ReportingWorkflowStatusInformationDataSet GetProjectWorkflowStatusInformation(Guid projUID)
	{
		return Context.Dal.Reporting.ReportingWorkflow.GetWorkflowStatusInformationForProject(projUID);
	}

	public ReportingResourceTimephasedDataSet GetResourceCapacityData(Guid resourceUID)
	{
		return Context.Dal.Reporting.ReportingResource.GetResourceCapacityData(resourceUID);
	}

	public ReportingCustomFieldVariantDataSet GetResourceCustomFieldValues(Guid resourceUID)
	{
		return Context.Dal.Reporting.ReportingResource.GetResourceCustomFieldValues(resourceUID);
	}

	public ReportingCustomFieldVariantDataSet GetTimesheetCustomFieldValues(Guid timesheetUID)
	{
		return Context.Dal.Reporting.ReportingTimesheet.GetTimesheetCustomFieldValues(timesheetUID);
	}

	public ReportingCustomFieldVariantDataSet GetProjectCustomFieldValues(Guid projectUID)
	{
		return Context.Dal.Reporting.ReportingProject.GetProjectCustomFieldValues(projectUID);
	}

	public ReportingCustomFieldVariantDataSet GetTaskCustomFieldValues(Guid projectUID)
	{
		return Context.Dal.Reporting.ReportingProject.GetTaskCustomFieldValuesForProject(projectUID);
	}

	public ReportingCustomFieldVariantDataSet GetAssignmentCustomFieldValues(Guid projectUID)
	{
		return Context.Dal.Reporting.ReportingProject.GetAssignmentCustomFieldValuesForProject(projectUID);
	}

	public ReportingTimesheetDataSet GetReportingAllTimesheets()
	{
		return Context.Dal.Reporting.ReportingTimesheet.GetReportingTimesheetData(Guid.Empty);
	}

	public ReportingTimesheetLineDataSet GetReportingAllTimesheetLines(Guid timesheetUID)
	{
		return Context.Dal.Reporting.ReportingTimesheet.GetReportingAllTimesheetLinesData(timesheetUID);
	}

	public ReportingTimesheetActualDataSet GetReportingTimesheetActual(Guid timesheetUID)
	{
		return Context.Dal.Reporting.ReportingTimesheet.GetReportingTimesheetActualData2(timesheetUID);
	}

	public ReportingTimesheetAdjustmentDataSet GetReportingTimesheetAdjustment(Guid timesheetUID)
	{
		return Context.Dal.Reporting.ReportingTimesheet.GetReportingTimesheetAdjustmentData2(timesheetUID);
	}

	public ReportingTimesheetClassDataSet GetReportingAllTimesheetClasses()
	{
		return Context.Dal.Reporting.ReportingTimesheet.GetReportingAllTimesheetClassesData();
	}

	public ReportingTimesheetPeriodDataSet GetReportingAllTimesheetPeriods()
	{
		return Context.Dal.Reporting.ReportingTimesheet.GetReportingAllTimesheetPeriodsData();
	}

	public ReportingTimesheetPeriodStatusDataSet GetReportingAllTimesheetPeriodStatus()
	{
		return Context.Dal.Reporting.ReportingTimesheet.GetReportingAllTimesheetPeriodStatusData();
	}

	public ReportingTimesheetStatusDataSet GetReportingAllTimesheetStatuses()
	{
		return Context.Dal.Reporting.ReportingTimesheet.GetReportingAllTimesheetStatusesData();
	}

	public ReportingProjectsListDataSet GetProjectListHavingWorkspace()
	{
		return Context.Dal.Reporting.ReportingProject.GetListOfAllProjectsHavingWorkspace();
	}

	public ReportingProjectsListDataSet GetWSSProjectList()
	{
		return Context.Dal.Reporting.ReportingProject.GetWSSListOfAllProjects();
	}

	public DataSet GetReportingProjectWSSListData(Guid projectUID, DataSet wssListDataSet)
	{
		return Context.Dal.Reporting.ReportingWss.GetReportingProjectWSSListData(projectUID, wssListDataSet);
	}

	public Dictionary<string, ColumnInfo> GetColumnInfoList(string databaseTableName)
	{
		Dictionary<string, ColumnInfo> dictionary = new Dictionary<string, ColumnInfo>();
		using IProjectServerDataReader projectServerDataReader = Context.Dal.Reporting.ReportingMetadata.GetColumnInfoList(databaseTableName);
		while (projectServerDataReader.Read())
		{
			ColumnInfo columnInfo = new ColumnInfo(projectServerDataReader.GetString(0), projectServerDataReader.GetString(1));
			dictionary.Add(columnInfo.StrColumnName, columnInfo);
		}
		return dictionary;
	}

	public ReportingWSSListItemAssociationDataSet GetReportingWSSListItemAssociations(Guid projectUID)
	{
		return Context.Dal.Reporting.ReportingWss.GetReportingWSSListItemAssociationData(projectUID);
	}

	public DateTime GetReportingWSSListLastSyncDate(Guid projectUID, int wssListType)
	{
		return Context.Dal.Reporting.ReportingWss.GetSPListLastSyncDate(projectUID, wssListType);
	}

	public bool MustValidateTimephasedData(Guid projectUID)
	{
		ValidationOptions instance = ValidationOptions.GetInstance(Context);
		if (instance.IsTimesheetValidationDisabledByCaller)
		{
			Context.Error.SendTraceTag(1664117352u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[SYSVAL INFO] Timephased data validation was disabled by the caller for the project with UID = '{0}'", new object[1] { projectUID }));
			return false;
		}
		if (instance.IsAutoValidate && Context.Dal.Reporting.ReportingProject.WillValidationTakeLongForProject(projectUID))
		{
			Context.Error.SendTraceTag(1664117353u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[SYSVAL INFO] Timephased data validation was disabled for the project with UID = '{0}' because the project data was determined to be too large", new object[1] { projectUID }));
			return false;
		}
		return true;
	}
}
