using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.DataEdit.Reporting;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Reporting.ReportingSystemMetadata;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PublishedDBReader
{
	private IPlatformContext _context;

	private WinProjReader Winproj;

	public IPlatformContext Context
	{
		get
		{
			return _context;
		}
		set
		{
			_context = value;
			object customPropertyValue = Context.GetCustomPropertyValue("INVARIANT_VALIDATION_CONTEXT");
			if (customPropertyValue != null)
			{
				string text = ((string)customPropertyValue).ToUpper(CultureInfo.InvariantCulture);
				if (text.Contains("USEWINPROJ"))
				{
					Winproj = new WinProjReader(value);
				}
			}
		}
	}

	public bool SiteUsesEngagement { get; set; }

	public ReportingTimeByDayDataSet GetTimeData()
	{
		return Context.Dal.Metadata.GetTimeData();
	}

	public ReportingLookupTableMetadataDataSet GetAllLookupTablesMetadata()
	{
		ReportingLookupTableMetadataDataSet allLookupTablesMetadata = Context.Dal.Metadata.GetAllLookupTablesMetadata();
		ConvertMemberTypeToRDBValues(allLookupTablesMetadata);
		return allLookupTablesMetadata;
	}

	public ReportingLookupTableMetadataDataSet GetLookupTableMetadata(Guid lookupTableUID)
	{
		ReportingLookupTableMetadataDataSet lookupTableMetadata = Context.Dal.Metadata.GetLookupTableMetadata(lookupTableUID);
		ConvertMemberTypeToRDBValues(lookupTableMetadata);
		return lookupTableMetadata;
	}

	public ReportingWorkflowPhaseDataSet GetPhaseMetadata(Guid phaseUID)
	{
		return Context.Dal.Operational.Workflow.GetWorkflowPhaseDataForReporting(phaseUID);
	}

	public ReportingWorkflowStageDataSet GetStageMetadata(Guid stageUID)
	{
		return Context.Dal.Operational.Workflow.GetWorkflowStageDataForReporting(stageUID);
	}

	public ReportingEnterpriseProjectTypeDataSet GetEptMetadata(Guid eptUID)
	{
		return Context.Dal.Operational.Workflow.GetEptDataForReporting(eptUID, PsSharePointUtils.GetWssLayoutsFolder(Context.Site));
	}

	public ReportingWorkflowPhaseDataSet GetAllPhasesMetadata()
	{
		return Context.Dal.Operational.Workflow.GetAllWorkflowPhasesDataForReporting();
	}

	public ReportingWorkflowStageDataSet GetAllStagesMetadata()
	{
		return Context.Dal.Operational.Workflow.GetAllWorkflowStagesDataForReporting();
	}

	public ReportingEnterpriseProjectTypeDataSet GetAllEptsMetadata()
	{
		return Context.Dal.Operational.Workflow.GetAllEptsDataForReporting(PsSharePointUtils.GetWssLayoutsFolder(Context.Site));
	}

	public ReportingWorkflowStatusInformationDataSet GetProjectWorkflowStatusInformation(Guid projUID)
	{
		return Context.Dal.Operational.Workflow.GetWorkflowStatusInformationForProjectForReporting(projUID);
	}

	public ReportingLookupTableDataSet GetLookupTableMembersData(Guid lookupTableUID)
	{
		ReportingLookupTableDataSet lookupTableData = Context.Dal.LookupTable.GetLookupTableData(lookupTableUID);
		ReportingLookupTableDataSet.LookupTableDataRow lookupTableDataRow = lookupTableData.LookupTableData.NewLookupTableDataRow();
		lookupTableDataRow.LookupTableUID = lookupTableUID;
		lookupTableDataRow.MemberUID = LookupTables.ReportingLookupTableMemberNotSetUid;
		lookupTableDataRow.SetMemberValueNull();
		lookupTableDataRow.SetParentMemberUIDNull();
		lookupTableDataRow.SetMemberDescriptionNull();
		lookupTableData.LookupTableData.AddLookupTableDataRow(lookupTableDataRow);
		return lookupTableData;
	}

	public ReportingCustomFieldMetadataDataSet GetAllCustomFieldMetadata(RdbCustomFieldNameProvider nameProvider)
	{
		DataSet allCustomFieldsMetadata = Context.Dal.Metadata.GetAllCustomFieldsMetadata();
		allCustomFieldsMetadata.Locale = CultureInfo.InvariantCulture;
		return AdjustCustomFieldName(allCustomFieldsMetadata, nameProvider);
	}

	public ReportingCustomFieldMetadataDataSet GetAllTimesheetCustomFieldMetadata(RdbCustomFieldNameProvider nameProvider)
	{
		DataSet allTimesheetCustomFieldMetadata = Context.Dal.Metadata.GetAllTimesheetCustomFieldMetadata();
		allTimesheetCustomFieldMetadata.Locale = CultureInfo.InvariantCulture;
		return AdjustTimesheetCustomFieldName(allTimesheetCustomFieldMetadata, nameProvider);
	}

	public ReportingCustomFieldMetadataDataSet GetTimesheetCustomFieldMetadata(Guid customFieldUID, RdbCustomFieldNameProvider nameProvider)
	{
		DataSet specificTimesheetCustomFieldMetadata = Context.Dal.Operational.Timesheet.GetSpecificTimesheetCustomFieldMetadata(customFieldUID);
		specificTimesheetCustomFieldMetadata.Locale = CultureInfo.InvariantCulture;
		return AdjustTimesheetCustomFieldName(specificTimesheetCustomFieldMetadata, nameProvider);
	}

	public ReportingCustomFieldMetadataDataSet GetCustomFieldMetadata(Guid customFieldUID, RdbCustomFieldNameProvider nameProvider)
	{
		DataSet customFieldMetadata = Context.Dal.Metadata.GetCustomFieldMetadata(customFieldUID);
		customFieldMetadata.Locale = CultureInfo.InvariantCulture;
		return AdjustCustomFieldName(customFieldMetadata, nameProvider);
	}

	public ReportingMetadataOlapSettingsDataSet GetMetadataAttributeOlapSettings(Guid customFieldUID)
	{
		return Context.Dal.Metadata.GetReportingMetadataAttributeOlapSettings(customFieldUID);
	}

	private ReportingProjectDataSet GetProjectNonTimephasedData(Guid projectUID)
	{
		ReportingProjectDataSet reportingProjectDataSet = ((!SiteUsesEngagement) ? Context.Dal.Operational.Project.GetProjectDataForReporting(projectUID) : Context.Dal.Operational.Project.GetProjectDataForReportingWithNewUtilColumns(projectUID));
		if (reportingProjectDataSet.ProjectData.Rows.Count > 0)
		{
			ReportingProjectDataSet.ProjectDataRow projectDataRow = reportingProjectDataSet.ProjectData.FindByProjectUID(projectUID);
			if (projectDataRow != null)
			{
				Admin admin = new Admin(Context);
				if (!admin.TryGetServerRootURL(projectUID, out var wssServerRootUrl, out var webName))
				{
					projectDataRow.SetProjectWorkspaceInternalHRefNull();
				}
				else
				{
					projectDataRow.ProjectWorkspaceInternalHRef = wssServerRootUrl + "/" + webName;
				}
			}
		}
		return reportingProjectDataSet;
	}

	private ReportingAssignmentDataSet GetRegularAndBudgetAssignmentNonTimephasedData(Guid projectUID)
	{
		return Context.Dal.Operational.Project.GetRegularAssignmentData(projectUID);
	}

	private List<Guid> GetResourcePlanAssignmentNonTimephasedData(Guid projectUID, ref ReportingAssignmentDataSet assignmentData)
	{
		ReportingAssignmentResourcePlanDataSet resourcePlanAssignmentNonTimephasedData = Context.Dal.Operational.Assignment.GetResourcePlanAssignmentNonTimephasedData(projectUID);
		List<Guid> list = new List<Guid>();
		for (int i = 0; i < resourcePlanAssignmentNonTimephasedData.AssignmentData.Rows.Count; i++)
		{
			list.Add(resourcePlanAssignmentNonTimephasedData.AssignmentData[i].AssignmentUID);
			ReportingAssignmentDataSet.AssignmentDataRow assignmentDataRow = assignmentData.AssignmentData.NewAssignmentDataRow();
			assignmentDataRow.AssignmentUID = resourcePlanAssignmentNonTimephasedData.AssignmentData[i].AssignmentUID;
			assignmentDataRow.ProjectUID = resourcePlanAssignmentNonTimephasedData.AssignmentData[i].ProjectUID;
			assignmentDataRow.ResourceUID = resourcePlanAssignmentNonTimephasedData.AssignmentData[i].ResourceUID;
			assignmentDataRow.TaskUID = resourcePlanAssignmentNonTimephasedData.AssignmentData[i].TaskUID;
			assignmentDataRow.ResourceOwnerUID = Microsoft.Office.Project.Server.Library.Resource.ReportingUnassignedResourceUID;
			assignmentDataRow.AssignmentCost = 0m;
			assignmentDataRow.AssignmentOvertimeCost = 0m;
			assignmentDataRow.AssignmentActualCost = 0m;
			assignmentDataRow.AssignmentActualOvertimeCost = 0m;
			assignmentDataRow.AssignmentWork = 0m;
			assignmentDataRow.AssignmentOvertimeWork = 0m;
			assignmentDataRow.AssignmentActualWork = 0m;
			assignmentDataRow.AssignmentActualOvertimeWork = 0m;
			assignmentDataRow.AssignmentMaterialWork = 0m;
			assignmentDataRow.AssignmentMaterialActualWork = 0m;
			assignmentDataRow.AssignmentPercentWorkCompleted = 0;
			assignmentDataRow.AssignmentStartDate = resourcePlanAssignmentNonTimephasedData.AssignmentData[i].AssignmentStartDate;
			assignmentDataRow.AssignmentFinishDate = resourcePlanAssignmentNonTimephasedData.AssignmentData[i].AssignmentFinishDate;
			assignmentDataRow.SetAssignmentActualStartDateNull();
			assignmentDataRow.SetAssignmentActualFinishDateNull();
			assignmentDataRow.AssignmentDelay = 0m;
			assignmentDataRow.AssignmentStartVariance = 0m;
			assignmentDataRow.AssignmentFinishVariance = 0m;
			assignmentDataRow.AssignmentACWP = 0m;
			assignmentDataRow.AssignmentBCWP = 0m;
			assignmentDataRow.AssignmentBCWS = 0m;
			assignmentDataRow.AssignmentBookingID = resourcePlanAssignmentNonTimephasedData.AssignmentData[i].AssignmentBookingID;
			assignmentDataRow.AssignmentType = 101;
			assignmentDataRow.AssignmentResourceType = resourcePlanAssignmentNonTimephasedData.AssignmentData[i].AssignmentResourceType;
			assignmentDataRow.IsPublic = true;
			assignmentDataRow.AssignmentIsPublished = false;
			assignmentDataRow.AssignmentCostVariance = 0m;
			assignmentDataRow.AssignmentWorkVariance = 0m;
			assignmentDataRow.AssignmentCV = 0m;
			assignmentDataRow.AssignmentSV = 0m;
			assignmentDataRow.AssignmentVAC = 0m;
			assignmentDataRow.AssignmentIsOverallocated = resourcePlanAssignmentNonTimephasedData.AssignmentData[i].AssignmentIsOverallocated;
			assignmentDataRow.AssignmentPeakUnits = 0m;
			assignmentDataRow.AssignmentCreatedRevisionCounter = resourcePlanAssignmentNonTimephasedData.AssignmentData[i].AssignmentCreatedRevisionCounter;
			assignmentDataRow.AssignmentModifiedRevisionCounter = resourcePlanAssignmentNonTimephasedData.AssignmentData[i].AssignmentModifiedRevisionCounter;
			assignmentDataRow.AssignmentCreatedDate = resourcePlanAssignmentNonTimephasedData.AssignmentData[i].AssignmentCreatedDate;
			assignmentDataRow.AssignmentModifiedDate = resourcePlanAssignmentNonTimephasedData.AssignmentData[i].AssignmentModifiedDate;
			assignmentDataRow.AssignmentBudgetCost = 0m;
			assignmentDataRow.AssignmentBudgetWork = 0m;
			assignmentDataRow.AssignmentBudgetMaterialWork = 0m;
			assignmentDataRow.AssignmentResourcePlanWork = resourcePlanAssignmentNonTimephasedData.AssignmentData[i].AssignmentResourcePlanWork;
			assignmentDataRow.TaskIsActive = true;
			assignmentDataRow.TimesheetClassUID = Microsoft.Office.Project.Server.Library.Reporting.const_NoClassTimesheetUID;
			assignmentData.AssignmentData.AddAssignmentDataRow(assignmentDataRow);
		}
		return list;
	}

	private ReportingAssignmentDataSet GetFixedCostAssignmentNonTimephasedData(Guid projectUID)
	{
		return Context.Dal.Operational.Assignment.GetFixedCostAssignmentNonTimephasedData(projectUID);
	}

	private List<BaselineEntity> GetRegularBaselineAssignmentNonTimephasedData(Guid projectUID, ref ReportingAssignmentBaselineDataSet assignmentBaselineData)
	{
		ReportingAssignmentCoreBaselineDataSet regularAssignmentBaselineData = Context.Dal.Operational.Assignment.GetRegularAssignmentBaselineData2(projectUID);
		List<BaselineEntity> list = new List<BaselineEntity>();
		for (int i = 0; i < regularAssignmentBaselineData.AssignmentBaselineData.Rows.Count; i++)
		{
			list.Add(new BaselineEntity(regularAssignmentBaselineData.AssignmentBaselineData[i].AssignmentUID, regularAssignmentBaselineData.AssignmentBaselineData[i].BaselineNumber));
			ReportingAssignmentBaselineDataSet.AssignmentBaselineDataRow assignmentBaselineDataRow = assignmentBaselineData.AssignmentBaselineData.NewAssignmentBaselineDataRow();
			ReportingAssignmentCoreBaselineDataSet.AssignmentBaselineDataRow assignmentBaselineDataRow2 = regularAssignmentBaselineData.AssignmentBaselineData[i];
			assignmentBaselineDataRow.BaselineNumber = assignmentBaselineDataRow2.BaselineNumber;
			assignmentBaselineDataRow.AssignmentUID = assignmentBaselineDataRow2.AssignmentUID;
			assignmentBaselineDataRow.ProjectUID = assignmentBaselineDataRow2.ProjectUID;
			assignmentBaselineDataRow.TaskUID = assignmentBaselineDataRow2.TaskUID;
			assignmentBaselineDataRow.AssignmentType = assignmentBaselineDataRow2.AssignmentType;
			assignmentBaselineDataRow.AssignmentBaselineCost = assignmentBaselineDataRow2.AssignmentBaselineCost;
			assignmentBaselineDataRow.AssignmentBaselineWork = assignmentBaselineDataRow2.AssignmentBaselineWork;
			assignmentBaselineDataRow.AssignmentBaselineMaterialWork = assignmentBaselineDataRow2.AssignmentBaselineMaterialWork;
			assignmentBaselineDataRow.AssignmentBaselineBudgetCost = 0m;
			assignmentBaselineDataRow.AssignmentBaselineBudgetWork = 0m;
			assignmentBaselineDataRow.AssignmentBaselineBudgetMaterialWork = 0m;
			assignmentBaselineDataRow["AssignmentBaselineStartDate"] = assignmentBaselineDataRow2["AssignmentBaselineStartDate"];
			assignmentBaselineDataRow["AssignmentBaselineFinishDate"] = assignmentBaselineDataRow2["AssignmentBaselineFinishDate"];
			assignmentBaselineData.AssignmentBaselineData.AddAssignmentBaselineDataRow(assignmentBaselineDataRow);
		}
		return list;
	}

	private List<BaselineEntity> GetBudgetBaselineAssignmentNonTimephasedData(Guid projectUID, ref ReportingAssignmentBaselineDataSet assignmentBaselineData)
	{
		ReportingAssignmentBudgetBaselineDataSet budgetBaselineAssignmentNonTimephasedData = Context.Dal.Operational.Assignment.GetBudgetBaselineAssignmentNonTimephasedData(projectUID);
		List<BaselineEntity> list = new List<BaselineEntity>();
		for (int i = 0; i < budgetBaselineAssignmentNonTimephasedData.Tables[0].Rows.Count; i++)
		{
			list.Add(new BaselineEntity(budgetBaselineAssignmentNonTimephasedData.AssignmentBudgetBaselineData[i].AssignmentUID, budgetBaselineAssignmentNonTimephasedData.AssignmentBudgetBaselineData[i].BaselineNumber));
			ReportingAssignmentBaselineDataSet.AssignmentBaselineDataRow assignmentBaselineDataRow = assignmentBaselineData.AssignmentBaselineData.NewAssignmentBaselineDataRow();
			ReportingAssignmentBudgetBaselineDataSet.AssignmentBudgetBaselineDataRow assignmentBudgetBaselineDataRow = budgetBaselineAssignmentNonTimephasedData.AssignmentBudgetBaselineData[i];
			assignmentBaselineDataRow.BaselineNumber = assignmentBudgetBaselineDataRow.BaselineNumber;
			assignmentBaselineDataRow.AssignmentUID = assignmentBudgetBaselineDataRow.AssignmentUID;
			assignmentBaselineDataRow.ProjectUID = assignmentBudgetBaselineDataRow.ProjectUID;
			assignmentBaselineDataRow.TaskUID = assignmentBudgetBaselineDataRow.TaskUID;
			assignmentBaselineDataRow.AssignmentType = assignmentBudgetBaselineDataRow.AssignmentType;
			assignmentBaselineDataRow.AssignmentBaselineCost = 0m;
			assignmentBaselineDataRow.AssignmentBaselineWork = 0m;
			assignmentBaselineDataRow.AssignmentBaselineMaterialWork = 0m;
			assignmentBaselineDataRow.AssignmentBaselineBudgetCost = assignmentBudgetBaselineDataRow.AssignmentBaselineBudgetCost;
			assignmentBaselineDataRow.AssignmentBaselineBudgetWork = assignmentBudgetBaselineDataRow.AssignmentBaselineBudgetWork;
			assignmentBaselineDataRow.AssignmentBaselineBudgetMaterialWork = assignmentBudgetBaselineDataRow.AssignmentBaselineBudgetMaterialWork;
			assignmentBaselineDataRow["AssignmentBaselineStartDate"] = assignmentBudgetBaselineDataRow["AssignmentBaselineStartDate"];
			assignmentBaselineDataRow["AssignmentBaselineFinishDate"] = assignmentBudgetBaselineDataRow["AssignmentBaselineFinishDate"];
			assignmentBaselineData.AssignmentBaselineData.AddAssignmentBaselineDataRow(assignmentBaselineDataRow);
		}
		return list;
	}

	private DataSet GetFixedCostBaselineAssignmentNonTimephasedData(Guid projectUID)
	{
		return Context.Dal.Operational.Assignment.GetFixedCostBaselineAssignmentNonTimephasedData(projectUID);
	}

	private ReportingTaskDataSet GetTaskNonTimephasedData(Guid projectUID, Dictionary<Guid, Guid> fixedCostAssignmentUIDMapping)
	{
		ReportingTaskDataSet reportingTaskDataSet = ((!SiteUsesEngagement) ? Context.Dal.Operational.Task.GetTaskNonTimephasedData(projectUID) : Context.Dal.Operational.Task.GetTaskNonTimephasedDataWithoutResPlanWork(projectUID));
		for (int i = 0; i < reportingTaskDataSet.TaskData.Count; i++)
		{
			if (fixedCostAssignmentUIDMapping.TryGetValue(reportingTaskDataSet.TaskData[i].TaskUID, out var value))
			{
				reportingTaskDataSet.TaskData[i].FixedCostAssignmentUID = value;
			}
		}
		return reportingTaskDataSet;
	}

	private ReportingBaselineTaskUidListDataSet GetTaskBaselineBudgetRows(Guid projectUID)
	{
		return Context.Dal.Operational.Task.GetTaskBaselineBudgetRows(projectUID);
	}

	private ReportingTaskBaselineDataSet GetTaskBaselineNonTimephasedData(Guid projectUID)
	{
		return Context.Dal.Operational.Task.GetTaskBaselineNonTimephasedData2(projectUID);
	}

	private ProjectHierarchyDataSet GetProjectHierarchy(Guid projectUID, bool children)
	{
		return Context.Dal.Operational.Project.GetProjectHierarchy(projectUID, children);
	}

	public ReportingResourceDataSet GetAllResourcesData()
	{
		return Context.Dal.Operational.Resource.GetAllResourcesData();
	}

	public ReportingResourceDataSet GetAllResourcesUsingBaseCalendarData(Guid baseCalendarUID)
	{
		return Context.Dal.Operational.Resource.GetAllResourcesUsingBaseCalendarData(baseCalendarUID);
	}

	public ReportingResourceDataSet GetResourceData(Guid resourceUID)
	{
		return Context.Dal.Operational.Resource.GetResourceData(resourceUID);
	}

	public ReportingCustomFieldVariantDataSet GetResourceCustomFieldValues(Guid resourceUID)
	{
		ReportingCustomFieldVariantDataSet reportingCustomFieldVariantDataSet = new ReportingCustomFieldVariantDataSet();
		using IProjectServerDataReader projectServerDataReader = Context.Dal.Operational.Resource.GetResourceCustomFieldValues(resourceUID);
		while (projectServerDataReader.Read())
		{
			Guid guid = projectServerDataReader.GetGuid(0);
			Guid guid2 = projectServerDataReader.GetGuid(1);
			Guid guid3 = projectServerDataReader.GetGuid(2);
			object customFieldValueFromRow = GetCustomFieldValueFromRow(projectServerDataReader);
			reportingCustomFieldVariantDataSet.CustomFieldValueData.AddCustomFieldValueDataRow(guid, guid2, guid3, customFieldValueFromRow);
		}
		return reportingCustomFieldVariantDataSet;
	}

	public ReportingCustomFieldVariantDataSet GetTimesheetCustomFieldValues(Guid timesheetUID)
	{
		ReportingCustomFieldVariantDataSet reportingCustomFieldVariantDataSet = new ReportingCustomFieldVariantDataSet();
		using IProjectServerDataReader projectServerDataReader = Context.Dal.Operational.Timesheet.GetTimesheetCustomFieldValues(timesheetUID);
		while (projectServerDataReader.Read())
		{
			Guid guid = projectServerDataReader.GetGuid(0);
			Guid guid2 = projectServerDataReader.GetGuid(1);
			Guid guid3 = projectServerDataReader.GetGuid(2);
			object customFieldValueFromRow = GetCustomFieldValueFromRow(projectServerDataReader);
			reportingCustomFieldVariantDataSet.CustomFieldValueData.AddCustomFieldValueDataRow(guid, guid2, guid3, customFieldValueFromRow);
		}
		return reportingCustomFieldVariantDataSet;
	}

	public ReportingCustomFieldVariantDataSet GetAssignmentCustomFieldValues(Guid projectUID)
	{
		ReportingCustomFieldVariantDataSet reportingCustomFieldVariantDataSet = new ReportingCustomFieldVariantDataSet();
		using (IProjectServerDataReader projectServerDataReader = Context.Dal.Operational.Assignment.GetAssignmentCustomFieldValues(projectUID))
		{
			while (projectServerDataReader.Read())
			{
				Guid guid = projectServerDataReader.GetGuid(0);
				Guid guid2 = projectServerDataReader.GetGuid(1);
				Guid guid3 = projectServerDataReader.GetGuid(2);
				object customFieldValueFromRow = GetCustomFieldValueFromRow(projectServerDataReader);
				reportingCustomFieldVariantDataSet.CustomFieldValueData.AddCustomFieldValueDataRow(guid, guid2, guid3, customFieldValueFromRow);
			}
		}
		if (!SiteUsesEngagement)
		{
			using IProjectServerDataReader projectServerDataReader2 = Context.Dal.Operational.Assignment.GetResourcePlanAssignmentCustomFieldValues(projectUID);
			while (projectServerDataReader2.Read())
			{
				Guid guid4 = projectServerDataReader2.GetGuid(0);
				Guid guid5 = projectServerDataReader2.GetGuid(1);
				Guid guid6 = projectServerDataReader2.GetGuid(2);
				object customFieldValueFromRow2 = GetCustomFieldValueFromRow(projectServerDataReader2);
				reportingCustomFieldVariantDataSet.CustomFieldValueData.AddCustomFieldValueDataRow(guid4, guid5, guid6, customFieldValueFromRow2);
			}
		}
		return reportingCustomFieldVariantDataSet;
	}

	public ReportingTimesheetDataSet GetReportingAllTimesheets()
	{
		return Context.Dal.Operational.Timesheet.GetReportingAllTimesheets();
	}

	public ReportingTimesheetLineDataSet GetReportingAllTimesheetLines(Guid timesheetUID)
	{
		return Context.Dal.Operational.Timesheet.GetReportingAllTimesheetLines(timesheetUID);
	}

	public ReportingTimesheetActualDataSet GetReportingTimesheetActual(Guid timesheetUID)
	{
		return Context.Dal.Operational.Timesheet.GetReportingTimesheetActual2(timesheetUID);
	}

	public ReportingTimesheetAdjustmentDataSet GetReportingTimesheetAdjustment(Guid timesheetUID)
	{
		return Context.Dal.Operational.Timesheet.GetReportingTimesheetAdjustment2(timesheetUID);
	}

	public ReportingTimesheetClassDataSet GetReportingAllTimesheetClasses()
	{
		return Context.Dal.Operational.Timesheet.GetReportingAllTimesheetClasses();
	}

	public ReportingTimesheetPeriodDataSet GetReportingAllTimesheetPeriods()
	{
		return Context.Dal.Operational.Timesheet.GetReportingAllTimesheetPeriods();
	}

	public ReportingWSSListItemAssociationDataSet GetReportingWSSListItemAssociations(Guid projectUID)
	{
		return Context.Dal.Metadata.GetReportingWSSListItemAssociations(projectUID);
	}

	public ReportingCustomFieldVariantDataSet GetProjectCustomFieldValues(Guid projectUID)
	{
		ReportingCustomFieldVariantDataSet reportingCustomFieldVariantDataSet = new ReportingCustomFieldVariantDataSet();
		using IProjectServerDataReader projectServerDataReader = Context.Dal.Operational.Project.GetProjectCustomFieldValues(projectUID);
		while (projectServerDataReader.Read())
		{
			Guid guid = projectServerDataReader.GetGuid(0);
			Guid guid2 = projectServerDataReader.GetGuid(1);
			Guid guid3 = projectServerDataReader.GetGuid(2);
			object customFieldValueFromRow = GetCustomFieldValueFromRow(projectServerDataReader);
			if (customFieldValueFromRow != null)
			{
				reportingCustomFieldVariantDataSet.CustomFieldValueData.AddCustomFieldValueDataRow(guid, guid2, guid3, customFieldValueFromRow);
			}
		}
		return reportingCustomFieldVariantDataSet;
	}

	public ReportingCustomFieldVariantDataSet GetTaskCustomFieldValues(Guid projectUID)
	{
		ReportingCustomFieldVariantDataSet reportingCustomFieldVariantDataSet = new ReportingCustomFieldVariantDataSet();
		using IProjectServerDataReader projectServerDataReader = Context.Dal.Operational.Task.GetTaskCustomFieldValues(projectUID);
		while (projectServerDataReader.Read())
		{
			Guid guid = projectServerDataReader.GetGuid(0);
			Guid guid2 = projectServerDataReader.GetGuid(1);
			Guid guid3 = projectServerDataReader.GetGuid(2);
			object customFieldValueFromRow = GetCustomFieldValueFromRow(projectServerDataReader);
			reportingCustomFieldVariantDataSet.CustomFieldValueData.AddCustomFieldValueDataRow(guid, guid2, guid3, customFieldValueFromRow);
		}
		return reportingCustomFieldVariantDataSet;
	}

	public ReportingProjectsListDataSet GetProjectList()
	{
		return Context.Dal.Operational.Project.GetProjectList();
	}

	private ReportingAssignmentDataSet GetAssignmentNonTimephasedData(Guid projectUID, Dictionary<Guid, Guid> fixedCostAssignmentUidMapping, out List<Guid> resourceplanAssignmentUidList)
	{
		ReportingAssignmentDataSet assignmentData = GetRegularAndBudgetAssignmentNonTimephasedData(projectUID);
		if (SiteUsesEngagement)
		{
			resourceplanAssignmentUidList = new List<Guid>();
		}
		else
		{
			resourceplanAssignmentUidList = GetResourcePlanAssignmentNonTimephasedData(projectUID, ref assignmentData);
		}
		AppendRows(assignmentData.AssignmentData, GetFixedCostAssignmentNonTimephasedData(projectUID).AssignmentData);
		for (int i = 0; i < assignmentData.AssignmentData.Count; i++)
		{
			if (fixedCostAssignmentUidMapping.TryGetValue(assignmentData.AssignmentData[i].AssignmentUID, out var value))
			{
				assignmentData.AssignmentData[i].AssignmentUID = value;
			}
		}
		return assignmentData;
	}

	private ReportingAssignmentBaselineDataSet GetAssignmentBaselineNonTimephasedData(Guid projectUID, Dictionary<Guid, Guid> fixedCostAssignmentUidMapping, out List<BaselineEntity> regularAssignmentBaselineEntityList, out List<BaselineEntity> projSummaryAssignmentBaselineEntityList)
	{
		ReportingAssignmentBaselineDataSet assignmentBaselineData = new ReportingAssignmentBaselineDataSet();
		regularAssignmentBaselineEntityList = GetRegularBaselineAssignmentNonTimephasedData(projectUID, ref assignmentBaselineData);
		projSummaryAssignmentBaselineEntityList = GetBudgetBaselineAssignmentNonTimephasedData(projectUID, ref assignmentBaselineData);
		AppendRows(assignmentBaselineData.Tables[0], GetFixedCostBaselineAssignmentNonTimephasedData(projectUID).Tables[0]);
		for (int i = 0; i < assignmentBaselineData.AssignmentBaselineData.Count; i++)
		{
			if (fixedCostAssignmentUidMapping.TryGetValue(assignmentBaselineData.AssignmentBaselineData[i].AssignmentUID, out var value))
			{
				assignmentBaselineData.AssignmentBaselineData[i].AssignmentUID = value;
			}
		}
		return assignmentBaselineData;
	}

	public RDBValidationMethods.TimesheetProjectIntrinsicData GetTimesheetProjectIntrinsicData(IPlatformContext ctx)
	{
		RDBValidationMethods.TimesheetProjectIntrinsicData timesheetProjectIntrinsicData = new RDBValidationMethods.TimesheetProjectIntrinsicData();
		timesheetProjectIntrinsicData.assignmentsData = Context.Dal.Operational.Assignment.GetTimesheetProjectAssignmentData();
		timesheetProjectIntrinsicData.assignmentsTimephasedData = Context.Dal.Operational.Assignment.GetTimesheetProjectAssignmentTimephasedData();
		timesheetProjectIntrinsicData.tasksData = Context.Dal.Operational.Task.GetTimesheetProjectTaskDataTyped();
		return timesheetProjectIntrinsicData;
	}

	public ReportingProjectCommitDataSet GetSolutionCommitData(Guid solutionUID)
	{
		return Context.Dal.Operational.Project.GetCommittedDataBySolution(solutionUID);
	}

	public ReportingProjectCommitDataSet GetAllCommitData()
	{
		return Context.Dal.Operational.Project.GetReportingProjectCommittedData(null);
	}

	public RDBValidationMethods.ProjectIntrinsicData GetProjectIntrinsicData(IPlatformContext ctx, Guid projectUID, Dictionary<Guid, Guid> fixedCostAssignmentUidMapping)
	{
		ReportingData timephasedReportingSerializerForProject = null;
		ReportingData timephasedReportingSerializerForResourcePlan = null;
		bool flag = Winproj == null;
		if (flag)
		{
			timephasedReportingSerializerForResourcePlan = new ReportingData(Context.Dal, projectUID, isResourcePlan: true, bUseProjectResources: false);
			timephasedReportingSerializerForProject = new ReportingData(Context.Dal, projectUID, isResourcePlan: false, bUseProjectResources: true);
		}
		RDBValidationMethods.ProjectIntrinsicData projectIntrinsicData = new RDBValidationMethods.ProjectIntrinsicData();
		projectIntrinsicData.projectData = GetProjectNonTimephasedData(projectUID);
		projectIntrinsicData.projectCommitData = Context.Dal.Operational.Project.GetReportingProjectCommittedData(projectUID);
		projectIntrinsicData.projectChildren = GetProjectHierarchy(projectUID, children: true);
		projectIntrinsicData.projectParents = GetProjectHierarchy(projectUID, children: false);
		projectIntrinsicData.tasksData = GetTaskNonTimephasedData(projectUID, fixedCostAssignmentUidMapping);
		projectIntrinsicData.tasksBaselineData = GetTaskBaselineNonTimephasedData(projectUID);
		projectIntrinsicData.assignmentsData = GetAssignmentNonTimephasedData(projectUID, fixedCostAssignmentUidMapping, out var resourceplanAssignmentUidList);
		projectIntrinsicData.assignmentsBaselineData = GetAssignmentBaselineNonTimephasedData(projectUID, fixedCostAssignmentUidMapping, out var regularAssignmentBaselineEntityList, out var projSummaryAssignmentBaselineEntityList);
		if (!flag)
		{
			ReportingProjectDataSet.ProjectDataRow projectDataRow = projectIntrinsicData.projectData.ProjectData.FindByProjectUID(projectUID);
			if (!Winproj.LaunchWinproj(projectDataRow.ProjectName))
			{
				throw new ArgumentException("Timephased validation was requested using WinProj, but either WinProj cannot be launched or the project cannot be opened in WinProj.");
			}
		}
		ReportingTaskCoreTimephasedDataSet taskCoreTimephasedDataset = null;
		Guid[] array = new Guid[projectIntrinsicData.tasksData.TaskData.Rows.Count];
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		Dictionary<Guid, DateTime> dictionary2 = new Dictionary<Guid, DateTime>();
		for (int i = 0; i < projectIntrinsicData.tasksData.TaskData.Rows.Count; i++)
		{
			ref Guid reference = ref array[i];
			reference = projectIntrinsicData.tasksData.TaskData[i].TaskUID;
			dictionary[projectIntrinsicData.tasksData.TaskData[i].TaskUID] = projectIntrinsicData.tasksData.TaskData[i].TaskIsActive;
			dictionary2[projectIntrinsicData.tasksData.TaskData[i].TaskUID] = projectIntrinsicData.tasksData.TaskData[i].TaskModifiedDate;
		}
		BaselineEntity[] array2 = new BaselineEntity[projectIntrinsicData.tasksBaselineData.TaskBaselineData.Rows.Count];
		Dictionary<BaselineEntity, DateTime> dictionary3 = new Dictionary<BaselineEntity, DateTime>();
		for (int j = 0; j < projectIntrinsicData.tasksBaselineData.TaskBaselineData.Rows.Count; j++)
		{
			array2[j] = new BaselineEntity(projectIntrinsicData.tasksBaselineData.TaskBaselineData[j].TaskUID, projectIntrinsicData.tasksBaselineData.TaskBaselineData[j].BaselineNumber);
			dictionary3[array2[j]] = projectIntrinsicData.tasksBaselineData.TaskBaselineData[j].TaskBaselineModifiedDate;
		}
		ReportingBaselineTaskUidListDataSet taskBaselineBudgetRows = GetTaskBaselineBudgetRows(projectUID);
		BaselineEntity[] array3 = new BaselineEntity[taskBaselineBudgetRows.TaskBaselineDataset.Rows.Count];
		Dictionary<BaselineEntity, DateTime> dictionary4 = new Dictionary<BaselineEntity, DateTime>();
		for (int k = 0; k < taskBaselineBudgetRows.TaskBaselineDataset.Rows.Count; k++)
		{
			array3[k] = new BaselineEntity(taskBaselineBudgetRows.TaskBaselineDataset[k].TaskUID, taskBaselineBudgetRows.TaskBaselineDataset[k].BaselineNumber);
			dictionary4[array3[k]] = taskBaselineBudgetRows.TaskBaselineDataset[k].TaskBaselineModifiedDate;
		}
		if (flag)
		{
			projectIntrinsicData.tasksTimephasedData = GetTaskTimephasedDataUsingSerializer(timephasedReportingSerializerForProject, array, dictionary, dictionary2, out taskCoreTimephasedDataset);
			projectIntrinsicData.tasksBaselineTimephasedData = GetTaskBaselineTimephasedDataUsingSerializer(timephasedReportingSerializerForProject, array2, array3, dictionary3, dictionary4);
		}
		else
		{
			projectIntrinsicData.tasksTimephasedData = Winproj.GetTaskTimephasedData(projectUID, array, out taskCoreTimephasedDataset);
			projectIntrinsicData.tasksBaselineTimephasedData = Winproj.GetTaskBaselineTimephasedData(projectUID, array2, array3);
		}
		Guid guid = Guid.Empty;
		for (int l = 0; l < projectIntrinsicData.tasksData.TaskData.Rows.Count; l++)
		{
			if (projectIntrinsicData.tasksData.TaskData[l].TaskIsProjectSummary)
			{
				if (guid != Guid.Empty)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "More than one project summary tasks identified in the current project."));
				}
				guid = projectIntrinsicData.tasksData.TaskData[l].TaskUID;
			}
		}
		List<Guid> list = new List<Guid>();
		List<Guid> list2 = new List<Guid>();
		Dictionary<Guid, DateTime> dictionary5 = new Dictionary<Guid, DateTime>();
		for (int m = 0; m < projectIntrinsicData.assignmentsData.AssignmentData.Rows.Count; m++)
		{
			if (projectIntrinsicData.assignmentsData.AssignmentData[m].TaskUID == guid)
			{
				list.Add(projectIntrinsicData.assignmentsData.AssignmentData[m].AssignmentUID);
			}
			else if (projectIntrinsicData.assignmentsData.AssignmentData[m].AssignmentType != 2 && projectIntrinsicData.assignmentsData.AssignmentData[m].AssignmentType != 4)
			{
				list2.Add(projectIntrinsicData.assignmentsData.AssignmentData[m].AssignmentUID);
			}
			dictionary5[projectIntrinsicData.assignmentsData.AssignmentData[m].AssignmentUID] = projectIntrinsicData.assignmentsData.AssignmentData[m].AssignmentModifiedDate;
		}
		Dictionary<BaselineEntity, DateTime> dictionary6 = new Dictionary<BaselineEntity, DateTime>();
		for (int n = 0; n < projectIntrinsicData.assignmentsBaselineData.AssignmentBaselineData.Rows.Count; n++)
		{
			dictionary6[new BaselineEntity(projectIntrinsicData.assignmentsBaselineData.AssignmentBaselineData[n].AssignmentUID, projectIntrinsicData.assignmentsBaselineData.AssignmentBaselineData[n].BaselineNumber)] = projectIntrinsicData.assignmentsBaselineData.AssignmentBaselineData[n].AssignmentBaselineModifiedDate;
		}
		if (flag)
		{
			projectIntrinsicData.assignmentsTimephasedData = GetAssignmentTimephasedDataUsingSerializer(timephasedReportingSerializerForProject, timephasedReportingSerializerForResourcePlan, list2, dictionary, dictionary5, list, resourceplanAssignmentUidList, projectIntrinsicData.tasksData, taskCoreTimephasedDataset, guid, fixedCostAssignmentUidMapping);
			projectIntrinsicData.assignmentsBaselineTimephasedData = GetAssignmentBaselineTimephasedDataUsingSerializer(timephasedReportingSerializerForProject, regularAssignmentBaselineEntityList, projSummaryAssignmentBaselineEntityList, projectIntrinsicData.tasksBaselineData, projectIntrinsicData.tasksBaselineTimephasedData, fixedCostAssignmentUidMapping, dictionary6);
		}
		else
		{
			projectIntrinsicData.assignmentsTimephasedData = Winproj.GetAssignmentTimephasedData(projectUID, list2, list, taskCoreTimephasedDataset, fixedCostAssignmentUidMapping);
			projectIntrinsicData.assignmentsBaselineTimephasedData = Winproj.GetAssignmentBaselineTimephasedData(projectUID, regularAssignmentBaselineEntityList, projSummaryAssignmentBaselineEntityList, projectIntrinsicData.tasksBaselineTimephasedData, fixedCostAssignmentUidMapping);
		}
		if (!flag)
		{
			Winproj.Shutdown();
		}
		return projectIntrinsicData;
	}

	public static ReportingTimesheetPeriodStatusDataSet GetReportingAllTimesheetPeriodStatus()
	{
		ReportingTimesheetPeriodStatusDataSet reportingTimesheetPeriodStatusDataSet = new ReportingTimesheetPeriodStatusDataSet();
		foreach (TimesheetEnum.PeriodState value in Enum.GetValues(typeof(TimesheetEnum.PeriodState)))
		{
			if (value != TimesheetEnum.PeriodState.All)
			{
				reportingTimesheetPeriodStatusDataSet.TimesheetPeriodStatusData.AddTimesheetPeriodStatusDataRow(System.Convert.ToByte(value, CultureInfo.InvariantCulture), System.Convert.ToString(value, CultureInfo.InvariantCulture));
			}
		}
		reportingTimesheetPeriodStatusDataSet.AcceptChanges();
		return reportingTimesheetPeriodStatusDataSet;
	}

	public static ReportingTimesheetStatusDataSet GetReportingAllTimesheetStatuses()
	{
		ReportingTimesheetStatusDataSet reportingTimesheetStatusDataSet = new ReportingTimesheetStatusDataSet();
		foreach (TimesheetEnum.Status value in Enum.GetValues(typeof(TimesheetEnum.Status)))
		{
			reportingTimesheetStatusDataSet.TimesheetStatusData.AddTimesheetStatusDataRow(System.Convert.ToByte(value, CultureInfo.InvariantCulture), System.Convert.ToString(value, CultureInfo.InvariantCulture));
		}
		reportingTimesheetStatusDataSet.AcceptChanges();
		return reportingTimesheetStatusDataSet;
	}

	private static void ConvertMemberTypeToRDBValues(ReportingLookupTableMetadataDataSet lookupTableMedatataData)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		foreach (ReportingLookupTableMetadataDataSet.LookupTableMetadataRow lookupTableMetadatum in lookupTableMedatataData.LookupTableMetadata)
		{
			lookupTableMetadatum.MemberType = (int)GetRDBLookupTableMember((LookupTables.MaskSequence)lookupTableMetadatum.MemberType);
		}
	}

	private static RDBLookupTableMemberType GetRDBLookupTableMember(LookupTables.MaskSequence publishedMemberType)
	{
		switch (publishedMemberType)
		{
		case LookupTables.MaskSequence.NUMBER_TEXT:
		case LookupTables.MaskSequence.UPPERCASE:
		case LookupTables.MaskSequence.LOWERCASE:
		case LookupTables.MaskSequence.CHARACTERS:
			return (RDBLookupTableMemberType)0;
		case LookupTables.MaskSequence.DATE:
			return (RDBLookupTableMemberType)4;
		case LookupTables.MaskSequence.COST:
			return (RDBLookupTableMemberType)5;
		case LookupTables.MaskSequence.DURATION:
			return (RDBLookupTableMemberType)6;
		case LookupTables.MaskSequence.NUMBER_DECIMAL:
			return (RDBLookupTableMemberType)7;
		case LookupTables.MaskSequence.FLAG:
			return (RDBLookupTableMemberType)8;
		default:
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid call to GetRDBLookupTableMember. Member type as read from the published database is invalid: {0}", new object[1] { publishedMemberType }));
		}
	}

	private static ReportingCustomFieldMetadataDataSet AdjustCustomFieldName(DataSet pubDbCustomFieldMetadataData, RdbCustomFieldNameProvider nameProvider)
	{
		ReportingCustomFieldMetadataDataSet reportingCustomFieldMetadataDataSet = new ReportingCustomFieldMetadataDataSet();
		foreach (DataRow row in pubDbCustomFieldMetadataData.Tables[0].Rows)
		{
			ReportingCustomFieldMetadataDataSet.CustomFieldMetadataRow customFieldMetadataRow = reportingCustomFieldMetadataDataSet.CustomFieldMetadata.NewCustomFieldMetadataRow();
			customFieldMetadataRow["CustomFieldTypeUID"] = row["CustomFieldTypeUID"];
			customFieldMetadataRow["SecondaryCustomFieldTypeUID"] = row["SecondaryCustomFieldTypeUID"];
			customFieldMetadataRow["ParentEntityTypeGuid"] = row["ParentEntityTypeGuid"];
			customFieldMetadataRow["CustomFieldName"] = row["CustomFieldName"];
			customFieldMetadataRow["CustomFieldType"] = row["CustomFieldType"];
			customFieldMetadataRow["LookupTableUID"] = row["LookupTableUID"];
			customFieldMetadataRow["IsMultiValueEnabled"] = row["IsMultiValueEnabled"];
			customFieldMetadataRow["HasWeights"] = row["HasWeights"];
			customFieldMetadataRow["AssignmentRollDown"] = row["AssignmentRollDown"];
			customFieldMetadataRow["CreatedDate"] = row["CreatedDate"];
			customFieldMetadataRow["ModificationDate"] = row["ModificationDate"];
			string strA = ((Guid)row["PrimaryParentEntityTypeGuid"]).ToString(string.Empty, CultureInfo.InvariantCulture);
			if (string.Compare(customFieldMetadataRow.ParentEntityTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture), EntityCollection.Entities.AssignmentEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (string.Compare(strA, EntityCollection.Entities.TaskEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
				{
					customFieldMetadataRow["CustomFieldName"] = nameProvider.GetAdjustedCustomFieldName((string)customFieldMetadataRow["CustomFieldName"], Microsoft.Office.Project.Server.Library.Reporting.TimesheetCustomFieldOrigin.AssignmentTask);
				}
				if (string.Compare(strA, EntityCollection.Entities.ResourceEntity.UniqueId, StringComparison.OrdinalIgnoreCase) == 0)
				{
					customFieldMetadataRow["CustomFieldName"] = nameProvider.GetAdjustedCustomFieldName((string)customFieldMetadataRow["CustomFieldName"], Microsoft.Office.Project.Server.Library.Reporting.TimesheetCustomFieldOrigin.AssignmentResource);
				}
			}
			reportingCustomFieldMetadataDataSet.CustomFieldMetadata.AddCustomFieldMetadataRow(customFieldMetadataRow);
		}
		return reportingCustomFieldMetadataDataSet;
	}

	private static ReportingCustomFieldMetadataDataSet AdjustTimesheetCustomFieldName(DataSet pubDbCustomFieldMetadataData, RdbCustomFieldNameProvider nameProvider)
	{
		ReportingCustomFieldMetadataDataSet reportingCustomFieldMetadataDataSet = new ReportingCustomFieldMetadataDataSet();
		foreach (DataRow row in pubDbCustomFieldMetadataData.Tables[0].Rows)
		{
			ReportingCustomFieldMetadataDataSet.CustomFieldMetadataRow customFieldMetadataRow = reportingCustomFieldMetadataDataSet.CustomFieldMetadata.NewCustomFieldMetadataRow();
			customFieldMetadataRow.CustomFieldTypeUID = (Guid)row["CustomFieldTypeUID"];
			customFieldMetadataRow["SecondaryCustomFieldTypeUID"] = DBNull.Value;
			customFieldMetadataRow["ParentEntityTypeGuid"] = row["ParentEntityTypeGuid"];
			Microsoft.Office.Project.Server.Library.Reporting.TimesheetCustomFieldOrigin origin;
			try
			{
				origin = (Microsoft.Office.Project.Server.Library.Reporting.TimesheetCustomFieldOrigin)System.Convert.ToInt32(row["TimesheetCustomFieldOrigin"]);
			}
			catch (Exception innerException)
			{
				throw new ArgumentOutOfRangeException(string.Format("The column TimesheetCustomFieldOrigin contains an invalid integer value ({0}) for the timesheet with Guid = {1}", row["TimesheetCustomFieldOrigin"], row["CustomFieldTypeUID"]), innerException);
			}
			customFieldMetadataRow.CustomFieldName = nameProvider.GetAdjustedCustomFieldName((string)row["CustomFieldName"], origin);
			customFieldMetadataRow["CustomFieldType"] = row["CustomFieldType"];
			customFieldMetadataRow["LookupTableUID"] = row["LookupTableUID"];
			customFieldMetadataRow["IsMultiValueEnabled"] = row["IsMultiValueEnabled"];
			customFieldMetadataRow["HasWeights"] = 0;
			customFieldMetadataRow["AssignmentRollDown"] = 0;
			customFieldMetadataRow["CreatedDate"] = row["CreatedDate"];
			customFieldMetadataRow["ModificationDate"] = row["ModificationDate"];
			reportingCustomFieldMetadataDataSet.CustomFieldMetadata.AddCustomFieldMetadataRow(customFieldMetadataRow);
		}
		return reportingCustomFieldMetadataDataSet;
	}

	private static void AppendRows(DataTable destination, DataTable source)
	{
		foreach (DataRow row in source.Rows)
		{
			destination.ImportRow(row);
		}
	}

	private static object GetCustomFieldValueFromRow(IProjectServerDataReader customFieldValuesDataReader)
	{
		object result = null;
		if (!customFieldValuesDataReader.IsDBNull(3))
		{
			result = customFieldValuesDataReader.GetGuid(3);
		}
		else
		{
			PSDataType pSDataType = (PSDataType)customFieldValuesDataReader.GetByte(4);
			switch (pSDataType)
			{
			case PSDataType.YESNO:
				if (!customFieldValuesDataReader.IsDBNull(5))
				{
					result = customFieldValuesDataReader.GetBoolean(5);
				}
				break;
			case PSDataType.DURATION:
				if (!customFieldValuesDataReader.IsDBNull(6))
				{
					result = (decimal)customFieldValuesDataReader.GetInt32(6) / Microsoft.Office.Project.Server.Library.Reporting.Duration;
				}
				break;
			case PSDataType.COST:
				if (!customFieldValuesDataReader.IsDBNull(7))
				{
					result = customFieldValuesDataReader.GetDecimal(7) / Microsoft.Office.Project.Server.Library.Reporting.Cost;
				}
				break;
			case PSDataType.NUMBER:
				if (!customFieldValuesDataReader.IsDBNull(7))
				{
					result = customFieldValuesDataReader.GetDecimal(7);
				}
				break;
			case PSDataType.DATE:
				if (!customFieldValuesDataReader.IsDBNull(8))
				{
					result = customFieldValuesDataReader.GetDateTime(8);
				}
				break;
			case PSDataType.STRING:
				if (!customFieldValuesDataReader.IsDBNull(9))
				{
					result = customFieldValuesDataReader.GetString(9);
				}
				break;
			default:
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "GetCustomFieldValueFromRow found a custom field value with an unhandled FIELD_TYPE_ENUM: {0}", new object[1] { pSDataType }));
			}
		}
		return result;
	}

	public ReportingResourceTimephasedDataSet GetResourceCapacityData(Guid resourceUID)
	{
		TimeRange resourceCapacityTimeRange = Context.Dal.Reporting.ReportingResource.GetResourceCapacityTimeRange();
		if (resourceCapacityTimeRange == null)
		{
			throw new InvalidOperationException("Resource capacity time range is not defined on RDB");
		}
		ArrayList arrayList = new ArrayList();
		arrayList.Add(resourceCapacityTimeRange);
		IReportingResourceSerializer reportingResourceSerializer = new ReportingResourceSerializer(Context.Dal.Operational.Dataedit);
		Guid[] resourceUIDs = new Guid[1] { resourceUID };
		bool[] validResourceFlagArray = new bool[1];
		ReportingResourceTimephasedDataSet resourceTimephasedData = reportingResourceSerializer.GetResourceTimephasedData(resourceUIDs, validResourceFlagArray, ReportingResourceChangeType.TimePhasedCapacity, arrayList, 1440);
		foreach (ReportingResourceTimephasedDataSet.ResourceTimephasedDataRow resourceTimephasedDatum in resourceTimephasedData.ResourceTimephasedData)
		{
			resourceTimephasedDatum.BaseCapacity /= 600000m;
			resourceTimephasedDatum.Capacity /= 600000m;
		}
		return resourceTimephasedData;
	}

	private static ReportingTaskTimephasedDataSet GetTaskTimephasedDataUsingSerializer(ReportingData timephasedReportingSerializerForProject, Guid[] taskUidArray, Dictionary<Guid, bool> TaskIsActiveDictionary, Dictionary<Guid, DateTime> TaskModifiedDateDictionary, out ReportingTaskCoreTimephasedDataSet taskCoreTimephasedDataSet)
	{
		taskCoreTimephasedDataSet = timephasedReportingSerializerForProject.GetTaskCoreTimephasedDataSet(taskUidArray, 1440);
		ReportingTaskTimephasedDataSet reportingTaskTimephasedDataSet = new ReportingTaskTimephasedDataSet();
		for (int i = 0; i < taskCoreTimephasedDataSet.TaskTimephasedData.Rows.Count; i++)
		{
			ReportingTaskTimephasedDataSet.TaskTimephasedDataRow taskTimephasedDataRow = reportingTaskTimephasedDataSet.TaskTimephasedData.NewTaskTimephasedDataRow();
			taskTimephasedDataRow.TaskUID = taskCoreTimephasedDataSet.TaskTimephasedData[i].TaskUID;
			taskTimephasedDataRow.TimeByDay = taskCoreTimephasedDataSet.TaskTimephasedData[i].TimeByDay;
			taskTimephasedDataRow.ProjectUID = taskCoreTimephasedDataSet.TaskTimephasedData[i].ProjectUID;
			taskTimephasedDataRow.TaskIsActive = TaskIsActiveDictionary[taskCoreTimephasedDataSet.TaskTimephasedData[i].TaskUID];
			taskTimephasedDataRow.TaskModifiedDate = TaskModifiedDateDictionary[taskCoreTimephasedDataSet.TaskTimephasedData[i].TaskUID];
			reportingTaskTimephasedDataSet.TaskTimephasedData.Rows.Add(taskTimephasedDataRow);
		}
		return reportingTaskTimephasedDataSet;
	}

	private static ReportingTaskBaselineTimephasedDataSet GetTaskBaselineTimephasedDataUsingSerializer(ReportingData timephasedReportingSerializerForProject, BaselineEntity[] taskBaselineArray, BaselineEntity[] taskBudgetBaselineArray, Dictionary<BaselineEntity, DateTime> TaskBaselineModifiedDateDictionary, Dictionary<BaselineEntity, DateTime> TaskBudgetBaselineModifiedDateDictionary)
	{
		ReportingTaskCoreBaselineTimephasedDataSet taskBaselineCoreTimephasedDataSet = timephasedReportingSerializerForProject.GetTaskBaselineCoreTimephasedDataSet(taskBaselineArray, 1440);
		ReportingTaskBaselineTimephasedDataSet reportingTaskBaselineTimephasedDataSet = new ReportingTaskBaselineTimephasedDataSet();
		for (int i = 0; i < taskBaselineCoreTimephasedDataSet.TaskTimephasedBaselineData.Rows.Count; i++)
		{
			reportingTaskBaselineTimephasedDataSet.TaskTimephasedBaselineData.AddTaskTimephasedBaselineDataRow(taskBaselineCoreTimephasedDataSet.TaskTimephasedBaselineData[i].ProjectUID, taskBaselineCoreTimephasedDataSet.TaskTimephasedBaselineData[i].TaskUID, taskBaselineCoreTimephasedDataSet.TaskTimephasedBaselineData[i].TimeByDay, taskBaselineCoreTimephasedDataSet.TaskTimephasedBaselineData[i].BaselineNumber, taskBaselineCoreTimephasedDataSet.TaskTimephasedBaselineData[i].TaskBaselineCost /= Microsoft.Office.Project.Server.Library.Reporting.Cost, taskBaselineCoreTimephasedDataSet.TaskTimephasedBaselineData[i].TaskBaselineFixedCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, taskBaselineCoreTimephasedDataSet.TaskTimephasedBaselineData[i].TaskBaselineWork /= Microsoft.Office.Project.Server.Library.Reporting.Work, 0m, 0m, TaskBaselineModifiedDateDictionary[new BaselineEntity(taskBaselineCoreTimephasedDataSet.TaskTimephasedBaselineData[i].TaskUID, taskBaselineCoreTimephasedDataSet.TaskTimephasedBaselineData[i].BaselineNumber)], taskBaselineCoreTimephasedDataSet.TaskTimephasedBaselineData[i].FiscalPeriodUID);
		}
		ReportingTaskBudgetBaselineTimephasedDataSet taskBudgetBaselineTimephasedDataSet = timephasedReportingSerializerForProject.GetTaskBudgetBaselineTimephasedDataSet(taskBudgetBaselineArray, 1440);
		for (int j = 0; j < taskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData.Rows.Count; j++)
		{
			Guid taskUID = taskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData[j].TaskUID;
			DateTime timeByDay = taskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData[j].TimeByDay;
			int baselineNumber = taskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData[j].BaselineNumber;
			ReportingTaskBaselineTimephasedDataSet.TaskTimephasedBaselineDataRow taskTimephasedBaselineDataRow = reportingTaskBaselineTimephasedDataSet.TaskTimephasedBaselineData.FindByTaskUIDTimeByDayBaselineNumber(taskUID, timeByDay, baselineNumber);
			if (taskTimephasedBaselineDataRow != null)
			{
				taskTimephasedBaselineDataRow.TaskBaselineBudgetCost = taskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData[j].TaskBaselineBudgetCost / Microsoft.Office.Project.Server.Library.Reporting.Cost;
				taskTimephasedBaselineDataRow.TaskBaselineBudgetWork = taskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData[j].TaskBaselineBudgetWork / Microsoft.Office.Project.Server.Library.Reporting.Work;
			}
			else
			{
				reportingTaskBaselineTimephasedDataSet.TaskTimephasedBaselineData.AddTaskTimephasedBaselineDataRow(taskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData[j].ProjectUID, taskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData[j].TaskUID, taskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData[j].TimeByDay, taskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData[j].BaselineNumber, 0m, 0m, 0m, taskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData[j].TaskBaselineBudgetCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, taskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData[j].TaskBaselineBudgetWork / Microsoft.Office.Project.Server.Library.Reporting.Work, TaskBudgetBaselineModifiedDateDictionary[new BaselineEntity(taskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData[j].TaskUID, taskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData[j].BaselineNumber)], taskBudgetBaselineTimephasedDataSet.TaskTimephasedBaselineData[j].FiscalPeriodUID);
			}
		}
		return reportingTaskBaselineTimephasedDataSet;
	}

	private static void GetRegularAssignmentTimephasedData(ReportingData timephasedReportingSerializerForProject, List<Guid> regularAssignmentGuidList, Dictionary<Guid, bool> TaskIsActiveDictionary, Dictionary<Guid, DateTime> AssignmentModifiedDateDictionary, ref ReportingAssignmentTimephasedDataSet assignmentTimephasedData)
	{
		ReportingAssignmentCoreTimephasedDataSet assignmentCoreTimephasedDataSet = timephasedReportingSerializerForProject.GetAssignmentCoreTimephasedDataSet(regularAssignmentGuidList.ToArray(), 1440);
		for (int i = 0; i < assignmentCoreTimephasedDataSet.AssignmentTimephasedData.Rows.Count; i++)
		{
			assignmentTimephasedData.AssignmentTimephasedData.AddAssignmentTimephasedDataRow(assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].AssignmentUID, assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].TimeByDay, assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].ProjectUID, assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].TaskUID, assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].AssignmentCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].AssignmentOvertimeCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].AssignmentActualCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].AssignmentActualOvertimeCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].AssignmentWork / Microsoft.Office.Project.Server.Library.Reporting.Work, assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].AssignmentOvertimeWork / Microsoft.Office.Project.Server.Library.Reporting.Work, assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].AssignmentActualWork / Microsoft.Office.Project.Server.Library.Reporting.Work, assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].AssignmentActualOvertimeWork / Microsoft.Office.Project.Server.Library.Reporting.Work, assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].AssignmentMaterialWork / Microsoft.Office.Project.Server.Library.Reporting.Work, assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].AssignmentMaterialActualWork / Microsoft.Office.Project.Server.Library.Reporting.Work, 0m, 0m, 0m, 0m, TaskIsActiveDictionary[assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].TaskUID], AssignmentModifiedDateDictionary[assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].AssignmentUID], assignmentCoreTimephasedDataSet.AssignmentTimephasedData[i].FiscalPeriodUID);
		}
	}

	private static void GetFixedCostAssignmentTimephasedData(Hashtable listOfTasksWithFixedCost, Dictionary<Guid, bool> TaskIsActiveDictionary, Dictionary<Guid, DateTime> AssignmentModifiedDateDictionary, ReportingTaskCoreTimephasedDataSet taskCoreTimephasedDataSet, ref ReportingAssignmentTimephasedDataSet assignmentTimephasedData, Dictionary<Guid, Guid> fixedCostAssignmentUidMapping)
	{
		for (int i = 0; i < taskCoreTimephasedDataSet.TaskTimephasedData.Rows.Count; i++)
		{
			ReportingTaskCoreTimephasedDataSet.TaskTimephasedDataRow taskTimephasedDataRow = taskCoreTimephasedDataSet.TaskTimephasedData[i];
			Guid taskUID = taskTimephasedDataRow.TaskUID;
			if (listOfTasksWithFixedCost.ContainsKey(taskUID))
			{
				Guid value = Guid.Empty;
				DateTime value2 = DateTime.UtcNow;
				fixedCostAssignmentUidMapping.TryGetValue(taskTimephasedDataRow.TaskUID, out value);
				AssignmentModifiedDateDictionary.TryGetValue(value, out value2);
				assignmentTimephasedData.AssignmentTimephasedData.AddAssignmentTimephasedDataRow(value, taskTimephasedDataRow.TimeByDay, taskTimephasedDataRow.ProjectUID, taskTimephasedDataRow.TaskUID, taskTimephasedDataRow.TaskFixedCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, 0m, taskTimephasedDataRow.TaskActualFixedCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, TaskIsActiveDictionary[taskTimephasedDataRow.TaskUID], value2, taskTimephasedDataRow.FiscalPeriodUID);
			}
		}
	}

	private static void GetBudgetAssignmentTimephasedData(ReportingData timephasedReportingSerializerForProject, List<Guid> projSummaryAssignmentUidList, Dictionary<Guid, DateTime> AssignmentModifiedDateDictionary, ref ReportingAssignmentTimephasedDataSet assignmentTimephasedData)
	{
		ReportingAssignmentBudgetTimephasedDataSet assignmentBudgetTimephasedDataSet = timephasedReportingSerializerForProject.GetAssignmentBudgetTimephasedDataSet(projSummaryAssignmentUidList.ToArray(), 1440);
		for (int i = 0; i < assignmentBudgetTimephasedDataSet.AssignmentTimephasedData.Rows.Count; i++)
		{
			assignmentTimephasedData.AssignmentTimephasedData.AddAssignmentTimephasedDataRow(assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].AssignmentUID, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].TimeByDay, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].ProjectUID, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].TaskUID, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].AssignmentCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].AssignmentOvertimeCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].AssignmentActualCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].AssignmentActualOvertimeCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].AssignmentWork / Microsoft.Office.Project.Server.Library.Reporting.Work, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].AssignmentOvertimeWork / Microsoft.Office.Project.Server.Library.Reporting.Work, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].AssignmentActualWork / Microsoft.Office.Project.Server.Library.Reporting.Work, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].AssignmentActualOvertimeWork / Microsoft.Office.Project.Server.Library.Reporting.Work, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].AssignmentMaterialWork / Microsoft.Office.Project.Server.Library.Reporting.Work, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].AssignmentMaterialActualWork / Microsoft.Office.Project.Server.Library.Reporting.Work, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].AssignmentBudgetCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].AssignmentBudgetWork / Microsoft.Office.Project.Server.Library.Reporting.Work, assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].AssignmentBudgetMaterialWork / Microsoft.Office.Project.Server.Library.Reporting.Work, 0m, TaskIsActive: true, AssignmentModifiedDateDictionary[assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].AssignmentUID], assignmentBudgetTimephasedDataSet.AssignmentTimephasedData[i].FiscalPeriodUID);
		}
	}

	private static void GetResourcePlanAssignmentTimephasedData(ReportingData timephasedReportingSerializerForResourcePlan, List<Guid> resourceplanAssignmentGuidList, Dictionary<Guid, DateTime> AssignmentModifiedDateDictionary, ref ReportingAssignmentTimephasedDataSet assignmentTimephasedData, Guid projectSummaryTaskUid)
	{
		ReportingAssignmentResourcePlanTimephasedDataSet assignmentResourcePlanTimephasedDataSet = timephasedReportingSerializerForResourcePlan.GetAssignmentResourcePlanTimephasedDataSet(resourceplanAssignmentGuidList.ToArray(), 1440);
		for (int i = 0; i < assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData.Rows.Count; i++)
		{
			assignmentTimephasedData.AssignmentTimephasedData.AddAssignmentTimephasedDataRow(assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData[i].AssignmentUID, assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData[i].TimeByDay, assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData[i].ProjectUID, projectSummaryTaskUid, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData[i].AssignmentResourcePlanWork / Microsoft.Office.Project.Server.Library.Reporting.Work, TaskIsActive: true, AssignmentModifiedDateDictionary[assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData[i].AssignmentUID], assignmentResourcePlanTimephasedDataSet.AssignmentTimephasedData[i].FiscalPeriodUID);
		}
	}

	private ReportingAssignmentTimephasedDataSet GetAssignmentTimephasedDataUsingSerializer(ReportingData timephasedReportingSerializerForProject, ReportingData timephasedReportingSerializerForResourcePlan, List<Guid> regularAssignmentUidList, Dictionary<Guid, bool> TaskIsActiveDictionary, Dictionary<Guid, DateTime> AssignmentModifiedDateDictionary, List<Guid> projSummaryAssignmentUidList, List<Guid> resourceplanAssignmentUidList, ReportingTaskDataSet tasksData, ReportingTaskCoreTimephasedDataSet taskCoreTimephasedDataSet, Guid projectSummaryTaskUID, Dictionary<Guid, Guid> fixedCostAssignmentUidMapping)
	{
		ReportingAssignmentTimephasedDataSet assignmentTimephasedData = new ReportingAssignmentTimephasedDataSet();
		GetRegularAssignmentTimephasedData(timephasedReportingSerializerForProject, regularAssignmentUidList, TaskIsActiveDictionary, AssignmentModifiedDateDictionary, ref assignmentTimephasedData);
		Hashtable hashtable = new Hashtable();
		for (int i = 0; i < tasksData.TaskData.Rows.Count; i++)
		{
			if (tasksData.TaskData[i].TaskFixedCost != 0m)
			{
				hashtable.Add(tasksData.TaskData[i].TaskUID, 1);
			}
		}
		GetFixedCostAssignmentTimephasedData(hashtable, TaskIsActiveDictionary, AssignmentModifiedDateDictionary, taskCoreTimephasedDataSet, ref assignmentTimephasedData, fixedCostAssignmentUidMapping);
		GetBudgetAssignmentTimephasedData(timephasedReportingSerializerForProject, projSummaryAssignmentUidList, AssignmentModifiedDateDictionary, ref assignmentTimephasedData);
		if (!SiteUsesEngagement)
		{
			GetResourcePlanAssignmentTimephasedData(timephasedReportingSerializerForResourcePlan, resourceplanAssignmentUidList, AssignmentModifiedDateDictionary, ref assignmentTimephasedData, projectSummaryTaskUID);
		}
		return assignmentTimephasedData;
	}

	private static void GetRegularAssignmentBaselineTimephasedData(ReportingData timephasedReportingSerializerForProject, List<BaselineEntity> regularAssignmentBaselineEntityList, Dictionary<BaselineEntity, DateTime> AssignmentBaselineModifiedDateDictionary, ref ReportingAssignmentBaselineTimephasedDataSet assignmentBaselineTimephasedData)
	{
		ReportingAssignmentCoreBaselineTimephasedDataSet assignmentCoreBaselineTimephasedDataSet = timephasedReportingSerializerForProject.GetAssignmentCoreBaselineTimephasedDataSet(regularAssignmentBaselineEntityList.ToArray(), 1440);
		for (int i = 0; i < assignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineData.Rows.Count; i++)
		{
			assignmentBaselineTimephasedData.AssignmentTimephasedBaselineData.AddAssignmentTimephasedBaselineDataRow(assignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineData[i].BaselineNumber, assignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineData[i].AssignmentUID, assignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineData[i].TimeByDay, assignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineData[i].ProjectUID, assignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineData[i].TaskUID, assignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineData[i].AssignmentBaselineCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, assignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineData[i].AssignmentBaselineWork / Microsoft.Office.Project.Server.Library.Reporting.Work, assignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineData[i].AssignmentBaselineMaterialWork / Microsoft.Office.Project.Server.Library.Reporting.Work, 0m, 0m, 0m, AssignmentBaselineModifiedDateDictionary[new BaselineEntity(assignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineData[i].AssignmentUID, assignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineData[i].BaselineNumber)], assignmentCoreBaselineTimephasedDataSet.AssignmentTimephasedBaselineData[i].FiscalPeriodUID);
		}
	}

	private static void GetFixedCostAssignmentBaselineTimephasedData(Hashtable listOfTasksWithBaselineFixedCost, ReportingTaskBaselineTimephasedDataSet tasksBaselineTimephasedData, Dictionary<BaselineEntity, DateTime> AssignmentBaselineModifiedDateDictionary, ref ReportingAssignmentBaselineTimephasedDataSet assignmentBaselineTimephasedData, Dictionary<Guid, Guid> fixedCostAssignmentUidMapping)
	{
		for (int i = 0; i < tasksBaselineTimephasedData.TaskTimephasedBaselineData.Rows.Count; i++)
		{
			ReportingTaskBaselineTimephasedDataSet.TaskTimephasedBaselineDataRow taskTimephasedBaselineDataRow = tasksBaselineTimephasedData.TaskTimephasedBaselineData[i];
			Guid taskUID = taskTimephasedBaselineDataRow.TaskUID;
			int baselineNumber = taskTimephasedBaselineDataRow.BaselineNumber;
			if (listOfTasksWithBaselineFixedCost.ContainsKey(taskUID.ToString(string.Empty, CultureInfo.InvariantCulture) + baselineNumber.ToString(CultureInfo.InvariantCulture)))
			{
				if (!fixedCostAssignmentUidMapping.TryGetValue(taskTimephasedBaselineDataRow.TaskUID, out var value))
				{
					value = Guid.Empty;
				}
				assignmentBaselineTimephasedData.AssignmentTimephasedBaselineData.AddAssignmentTimephasedBaselineDataRow(taskTimephasedBaselineDataRow.BaselineNumber, value, taskTimephasedBaselineDataRow.TimeByDay, taskTimephasedBaselineDataRow.ProjectUID, taskTimephasedBaselineDataRow.TaskUID, taskTimephasedBaselineDataRow.TaskBaselineFixedCost, 0m, 0m, 0m, 0m, 0m, AssignmentBaselineModifiedDateDictionary[new BaselineEntity(value, taskTimephasedBaselineDataRow.BaselineNumber)], taskTimephasedBaselineDataRow.FiscalPeriodUID);
			}
		}
	}

	private static void GetBudgetAssignmentBaselineTimephasedData(ReportingData timephasedReportingSerializerForProject, List<BaselineEntity> projSummaryAssignmentBaselineEntityList, Dictionary<BaselineEntity, DateTime> AssignmentBaselineModifiedDateDictionary, ref ReportingAssignmentBaselineTimephasedDataSet assignmentBaselineTimephasedData)
	{
		ReportingAssignmentBudgetBaselineTimephasedDataSet assignmentBudgetBaselineTimephasedDataSet = timephasedReportingSerializerForProject.GetAssignmentBudgetBaselineTimephasedDataSet(projSummaryAssignmentBaselineEntityList.ToArray(), 1440);
		foreach (ReportingAssignmentBudgetBaselineTimephasedDataSet.AssignmentTimephasedBaselineDataRow assignmentTimephasedBaselineDatum in assignmentBudgetBaselineTimephasedDataSet.AssignmentTimephasedBaselineData)
		{
			int baselineNumber = assignmentTimephasedBaselineDatum.BaselineNumber;
			Guid assignmentUID = assignmentTimephasedBaselineDatum.AssignmentUID;
			Guid projectUID = assignmentTimephasedBaselineDatum.ProjectUID;
			Guid taskUID = assignmentTimephasedBaselineDatum.TaskUID;
			DateTime timeByDay = assignmentTimephasedBaselineDatum.TimeByDay;
			ReportingAssignmentBaselineTimephasedDataSet.AssignmentTimephasedBaselineDataRow assignmentTimephasedBaselineDataRow2 = assignmentBaselineTimephasedData.AssignmentTimephasedBaselineData.FindByAssignmentUIDTimeByDayBaselineNumber(assignmentUID, timeByDay, baselineNumber);
			if (assignmentTimephasedBaselineDataRow2 != null)
			{
				assignmentTimephasedBaselineDataRow2.AssignmentBaselineBudgetCost = assignmentTimephasedBaselineDatum.AssignmentBaselineBudgetCost / Microsoft.Office.Project.Server.Library.Reporting.Cost;
				assignmentTimephasedBaselineDataRow2.AssignmentBaselineBudgetMaterialWork = assignmentTimephasedBaselineDatum.AssignmentBaselineBudgetMaterialWork / Microsoft.Office.Project.Server.Library.Reporting.Work;
				assignmentTimephasedBaselineDataRow2.AssignmentBaselineBudgetWork = assignmentTimephasedBaselineDatum.AssignmentBaselineBudgetWork / Microsoft.Office.Project.Server.Library.Reporting.Work;
			}
			else
			{
				assignmentTimephasedBaselineDataRow2 = assignmentBaselineTimephasedData.AssignmentTimephasedBaselineData.AddAssignmentTimephasedBaselineDataRow(baselineNumber, assignmentUID, timeByDay, projectUID, taskUID, 0m, 0m, 0m, assignmentTimephasedBaselineDatum.AssignmentBaselineBudgetCost / Microsoft.Office.Project.Server.Library.Reporting.Cost, assignmentTimephasedBaselineDatum.AssignmentBaselineBudgetWork / Microsoft.Office.Project.Server.Library.Reporting.Work, assignmentTimephasedBaselineDatum.AssignmentBaselineBudgetMaterialWork / Microsoft.Office.Project.Server.Library.Reporting.Work, AssignmentBaselineModifiedDateDictionary[new BaselineEntity(assignmentUID, baselineNumber)], assignmentTimephasedBaselineDatum.FiscalPeriodUID);
			}
		}
	}

	private static ReportingAssignmentBaselineTimephasedDataSet GetAssignmentBaselineTimephasedDataUsingSerializer(ReportingData timephasedReportingSerializerForProject, List<BaselineEntity> regularAssignmentBaselineEntityList, List<BaselineEntity> projSummaryAssignmentBaselineEntityList, ReportingTaskBaselineDataSet tasksBaselineData, ReportingTaskBaselineTimephasedDataSet tasksBaselineTimephasedData, Dictionary<Guid, Guid> fixedCostAssignmentUidMapping, Dictionary<BaselineEntity, DateTime> AssignmentBaselineModifiedDateDictionary)
	{
		ReportingAssignmentBaselineTimephasedDataSet assignmentBaselineTimephasedData = new ReportingAssignmentBaselineTimephasedDataSet();
		GetRegularAssignmentBaselineTimephasedData(timephasedReportingSerializerForProject, regularAssignmentBaselineEntityList, AssignmentBaselineModifiedDateDictionary, ref assignmentBaselineTimephasedData);
		Hashtable hashtable = new Hashtable();
		for (int i = 0; i < tasksBaselineData.TaskBaselineData.Rows.Count; i++)
		{
			if (tasksBaselineData.TaskBaselineData[i].TaskBaselineFixedCost != 0m)
			{
				string key = tasksBaselineData.TaskBaselineData[i].TaskUID.ToString(string.Empty, CultureInfo.InvariantCulture) + tasksBaselineData.TaskBaselineData[i].BaselineNumber.ToString(CultureInfo.InvariantCulture);
				hashtable.Add(key, 1);
			}
		}
		GetFixedCostAssignmentBaselineTimephasedData(hashtable, tasksBaselineTimephasedData, AssignmentBaselineModifiedDateDictionary, ref assignmentBaselineTimephasedData, fixedCostAssignmentUidMapping);
		GetBudgetAssignmentBaselineTimephasedData(timephasedReportingSerializerForProject, projSummaryAssignmentBaselineEntityList, AssignmentBaselineModifiedDateDictionary, ref assignmentBaselineTimephasedData);
		return assignmentBaselineTimephasedData;
	}
}
