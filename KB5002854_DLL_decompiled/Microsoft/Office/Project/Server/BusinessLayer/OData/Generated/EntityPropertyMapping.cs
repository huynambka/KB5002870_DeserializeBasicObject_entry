using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal static class EntityPropertyMapping
{
	internal static Dictionary<string, HashSet<string>> mapping = new Dictionary<string, HashSet<string>>
	{
		{
			"ODATA_RESOURCE_Project",
			new HashSet<string>
			{
				"ODATA_RESOURCE_EnterpriseProjectTypeDescription", "ODATA_RESOURCE_EnterpriseProjectTypeId", "ODATA_RESOURCE_EnterpriseProjectTypeIsDefault", "ODATA_RESOURCE_EnterpriseProjectTypeName", "ODATA_RESOURCE_OptimizerCommitDate", "ODATA_RESOURCE_OptimizerDecisionAliasLookupTableId", "ODATA_RESOURCE_OptimizerDecisionAliasLookupTableValueId", "ODATA_RESOURCE_OptimizerDecisionID", "ODATA_RESOURCE_OptimizerDecisionName", "ODATA_RESOURCE_OptimizerSolutionName",
				"ODATA_RESOURCE_ParentProjectId", "ODATA_RESOURCE_PlannerCommitDate", "ODATA_RESOURCE_PlannerDecisionAliasLookupTableId", "ODATA_RESOURCE_PlannerDecisionAliasLookupTableValueId", "ODATA_RESOURCE_PlannerDecisionID", "ODATA_RESOURCE_PlannerDecisionName", "ODATA_RESOURCE_PlannerEndDate", "ODATA_RESOURCE_PlannerSolutionName", "ODATA_RESOURCE_PlannerStartDate", "ODATA_RESOURCE_ProjectActualCost",
				"ODATA_RESOURCE_ProjectActualDuration", "ODATA_RESOURCE_ProjectActualFinishDate", "ODATA_RESOURCE_ProjectActualOvertimeCost", "ODATA_RESOURCE_ProjectActualOvertimeWork", "ODATA_RESOURCE_ProjectActualRegularCost", "ODATA_RESOURCE_ProjectActualRegularWork", "ODATA_RESOURCE_ProjectActualStartDate", "ODATA_RESOURCE_ProjectActualWork", "ODATA_RESOURCE_ProjectACWP", "ODATA_RESOURCE_ProjectAuthorName",
				"ODATA_RESOURCE_ProjectBCWP", "ODATA_RESOURCE_ProjectBCWS", "ODATA_RESOURCE_ProjectBudgetCost", "ODATA_RESOURCE_ProjectBudgetWork", "ODATA_RESOURCE_ProjectCalculationsAreStale", "ODATA_RESOURCE_ProjectCalendarDuration", "ODATA_RESOURCE_ProjectCategoryName", "ODATA_RESOURCE_ProjectCompanyName", "ODATA_RESOURCE_ProjectCost", "ODATA_RESOURCE_ProjectCostVariance",
				"ODATA_RESOURCE_ProjectCPI", "ODATA_RESOURCE_ProjectCreatedDate", "ODATA_RESOURCE_ProjectCurrency", "ODATA_RESOURCE_ProjectCV", "ODATA_RESOURCE_ProjectCVP", "ODATA_RESOURCE_ProjectDescription", "ODATA_RESOURCE_ProjectDuration", "ODATA_RESOURCE_ProjectDurationVariance", "ODATA_RESOURCE_ProjectEAC", "ODATA_RESOURCE_ProjectEarlyFinish",
				"ODATA_RESOURCE_ProjectEarlyStart", "ODATA_RESOURCE_ProjectEarnedValueIsStale", "ODATA_RESOURCE_ProjectEnterpriseFeatures", "ODATA_RESOURCE_ProjectFinishDate", "ODATA_RESOURCE_ProjectFinishVariance", "ODATA_RESOURCE_ProjectFixedCost", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectIdentifier", "ODATA_RESOURCE_ProjectKeywords", "ODATA_RESOURCE_ProjectLateFinish",
				"ODATA_RESOURCE_ProjectLateStart", "ODATA_RESOURCE_ProjectLastPublishedDate", "ODATA_RESOURCE_ProjectManagerName", "ODATA_RESOURCE_ProjectModifiedDate", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_ProjectOvertimeCost", "ODATA_RESOURCE_ProjectOvertimeWork", "ODATA_RESOURCE_ProjectOwnerId", "ODATA_RESOURCE_ProjectOwnerName", "ODATA_RESOURCE_ProjectPercentCompleted",
				"ODATA_RESOURCE_ProjectPercentWorkCompleted", "ODATA_RESOURCE_ProjectRegularCost", "ODATA_RESOURCE_ProjectRegularWork", "ODATA_RESOURCE_ProjectRemainingCost", "ODATA_RESOURCE_ProjectRemainingDuration", "ODATA_RESOURCE_ProjectRemainingOvertimeCost", "ODATA_RESOURCE_ProjectRemainingOvertimeWork", "ODATA_RESOURCE_ProjectRemainingRegularCost", "ODATA_RESOURCE_ProjectRemainingRegularWork", "ODATA_RESOURCE_ProjectRemainingWork",
				"ODATA_RESOURCE_ProjectResourcePlanWork", "ODATA_RESOURCE_ProjectSPI", "ODATA_RESOURCE_ProjectStartDate", "ODATA_RESOURCE_ProjectStartVariance", "ODATA_RESOURCE_ProjectStatusDate", "ODATA_RESOURCE_ProjectSubject", "ODATA_RESOURCE_ProjectSV", "ODATA_RESOURCE_ProjectSVP", "ODATA_RESOURCE_ProjectTCPI", "ODATA_RESOURCE_ProjectTimephased",
				"ODATA_RESOURCE_ProjectTitle", "ODATA_RESOURCE_ProjectType", "ODATA_RESOURCE_ProjectVAC", "ODATA_RESOURCE_ProjectWork", "ODATA_RESOURCE_ProjectWorkspaceInternalUrl", "ODATA_RESOURCE_ProjectWorkVariance", "ODATA_RESOURCE_ResourcePlanUtilizationDate", "ODATA_RESOURCE_ResourcePlanUtilizationType", "ODATA_RESOURCE_WorkflowCreatedDate", "ODATA_RESOURCE_WorkflowError",
				"ODATA_RESOURCE_WorkflowErrorResponseCode", "ODATA_RESOURCE_WorkflowInstanceId", "ODATA_RESOURCE_WorkflowOwnerId", "ODATA_RESOURCE_WorkflowOwnerName", "ODATA_RESOURCE_AssignmentBaselines", "ODATA_RESOURCE_Assignments", "ODATA_RESOURCE_Deliverables", "ODATA_RESOURCE_Dependencies", "ODATA_RESOURCE_Issues", "ODATA_RESOURCE_Risks",
				"ODATA_RESOURCE_StagesInfo", "ODATA_RESOURCE_Tasks"
			}
		},
		{
			"ODATA_RESOURCE_ProjectBaseline",
			new HashSet<string>
			{
				"ODATA_RESOURCE_BaselineNumber", "ODATA_RESOURCE_ProjectBaselineBudgetCost", "ODATA_RESOURCE_ProjectBaselineBudgetWork", "ODATA_RESOURCE_ProjectBaselineCost", "ODATA_RESOURCE_ProjectBaselineDeliverableFinishDate", "ODATA_RESOURCE_ProjectBaselineDeliverableStartDate", "ODATA_RESOURCE_ProjectBaselineDuration", "ODATA_RESOURCE_ProjectBaselineDurationString", "ODATA_RESOURCE_ProjectBaselineFinishDate", "ODATA_RESOURCE_ProjectBaselineFinishDateString",
				"ODATA_RESOURCE_ProjectBaselineFixedCost", "ODATA_RESOURCE_ProjectBaselineModifiedDate", "ODATA_RESOURCE_ProjectBaselineStartDate", "ODATA_RESOURCE_ProjectBaselineStartDateString", "ODATA_RESOURCE_ProjectBaselineWork", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_TaskId", "ODATA_RESOURCE_Project"
			}
		},
		{
			"ODATA_RESOURCE_AssignmentBaseline",
			new HashSet<string>
			{
				"ODATA_RESOURCE_AssignmentBaselineBudgetCost", "ODATA_RESOURCE_AssignmentBaselineBudgetMaterialWork", "ODATA_RESOURCE_AssignmentBaselineBudgetWork", "ODATA_RESOURCE_AssignmentBaselineCost", "ODATA_RESOURCE_AssignmentBaselineFinishDate", "ODATA_RESOURCE_AssignmentBaselineMaterialWork", "ODATA_RESOURCE_AssignmentBaselineModifiedDate", "ODATA_RESOURCE_AssignmentBaselineStartDate", "ODATA_RESOURCE_AssignmentBaselineWork", "ODATA_RESOURCE_AssignmentId",
				"ODATA_RESOURCE_AssignmentType", "ODATA_RESOURCE_BaselineNumber", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_TaskId", "ODATA_RESOURCE_TaskName", "ODATA_RESOURCE_Assignment", "ODATA_RESOURCE_AssignmentBaselineTimephasedDataSet", "ODATA_RESOURCE_Project", "ODATA_RESOURCE_Task"
			}
		},
		{
			"ODATA_RESOURCE_AssignmentBaselineTimephasedData",
			new HashSet<string>
			{
				"ODATA_RESOURCE_AssignmentBaselineBudgetCost", "ODATA_RESOURCE_AssignmentBaselineBudgetMaterialWork", "ODATA_RESOURCE_AssignmentBaselineBudgetWork", "ODATA_RESOURCE_AssignmentBaselineCost", "ODATA_RESOURCE_AssignmentBaselineMaterialWork", "ODATA_RESOURCE_AssignmentBaselineModifiedDate", "ODATA_RESOURCE_AssignmentBaselineWork", "ODATA_RESOURCE_AssignmentId", "ODATA_RESOURCE_BaselineNumber", "ODATA_RESOURCE_FiscalPeriodId",
				"ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_ResourceId", "ODATA_RESOURCE_TaskId", "ODATA_RESOURCE_TaskName", "ODATA_RESOURCE_TimeByDay", "ODATA_RESOURCE_Assignment", "ODATA_RESOURCE_Baseline", "ODATA_RESOURCE_Project", "ODATA_RESOURCE_Tasks",
				"ODATA_RESOURCE_Time"
			}
		},
		{
			"ODATA_RESOURCE_AssignmentTimephasedData",
			new HashSet<string>
			{
				"ODATA_RESOURCE_AssignmentActualCost", "ODATA_RESOURCE_AssignmentActualOvertimeCost", "ODATA_RESOURCE_AssignmentActualOvertimeWork", "ODATA_RESOURCE_AssignmentActualRegularCost", "ODATA_RESOURCE_AssignmentActualRegularWork", "ODATA_RESOURCE_AssignmentActualWork", "ODATA_RESOURCE_AssignmentBudgetCost", "ODATA_RESOURCE_AssignmentBudgetMaterialWork", "ODATA_RESOURCE_AssignmentBudgetWork", "ODATA_RESOURCE_AssignmentCombinedWork",
				"ODATA_RESOURCE_AssignmentCost", "ODATA_RESOURCE_AssignmentId", "ODATA_RESOURCE_AssignmentMaterialActualWork", "ODATA_RESOURCE_AssignmentMaterialWork", "ODATA_RESOURCE_AssignmentModifiedDate", "ODATA_RESOURCE_AssignmentOvertimeCost", "ODATA_RESOURCE_AssignmentOvertimeWork", "ODATA_RESOURCE_AssignmentRegularCost", "ODATA_RESOURCE_AssignmentRegularWork", "ODATA_RESOURCE_AssignmentRemainingCost",
				"ODATA_RESOURCE_AssignmentRemainingOvertimeCost", "ODATA_RESOURCE_AssignmentRemainingOvertimeWork", "ODATA_RESOURCE_AssignmentRemainingRegularCost", "ODATA_RESOURCE_AssignmentRemainingRegularWork", "ODATA_RESOURCE_AssignmentRemainingWork", "ODATA_RESOURCE_AssignmentResourcePlanWork", "ODATA_RESOURCE_AssignmentWork", "ODATA_RESOURCE_FiscalPeriodId", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName",
				"ODATA_RESOURCE_ResourceId", "ODATA_RESOURCE_TaskId", "ODATA_RESOURCE_TaskIsActive", "ODATA_RESOURCE_TaskName", "ODATA_RESOURCE_TimeByDay", "ODATA_RESOURCE_Assignment", "ODATA_RESOURCE_Project", "ODATA_RESOURCE_Task", "ODATA_RESOURCE_Time"
			}
		},
		{
			"ODATA_RESOURCE_Deliverable",
			new HashSet<string>
			{
				"ODATA_RESOURCE_CreateByResource", "ODATA_RESOURCE_CreatedDate", "ODATA_RESOURCE_DeliverableId", "ODATA_RESOURCE_Description", "ODATA_RESOURCE_FinishDate", "ODATA_RESOURCE_IsFolder", "ODATA_RESOURCE_ItemRelativeUrlPath", "ODATA_RESOURCE_ModifiedByResource", "ODATA_RESOURCE_ModifiedDate", "ODATA_RESOURCE_ProjectId",
				"ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_StartDate", "ODATA_RESOURCE_Title", "ODATA_RESOURCE_DependentProjects", "ODATA_RESOURCE_DependentTasks", "ODATA_RESOURCE_ParentProjects", "ODATA_RESOURCE_ParentTasks", "ODATA_RESOURCE_Project"
			}
		},
		{
			"ODATA_RESOURCE_Issue",
			new HashSet<string>
			{
				"ODATA_RESOURCE_AssignedToResource", "ODATA_RESOURCE_Category", "ODATA_RESOURCE_CreateByResource", "ODATA_RESOURCE_CreatedDate", "ODATA_RESOURCE_Discussion", "ODATA_RESOURCE_DueDate", "ODATA_RESOURCE_IsFolder", "ODATA_RESOURCE_IssueId", "ODATA_RESOURCE_ItemRelativeUrlPath", "ODATA_RESOURCE_ModifiedByResource",
				"ODATA_RESOURCE_ModifiedDate", "ODATA_RESOURCE_NumberOfAttachments", "ODATA_RESOURCE_Owner", "ODATA_RESOURCE_Priority", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_Resolution", "ODATA_RESOURCE_Status", "ODATA_RESOURCE_Title", "ODATA_RESOURCE_Project",
				"ODATA_RESOURCE_RelatedRisks", "ODATA_RESOURCE_Tasks", "ODATA_RESOURCE_SubIssues"
			}
		},
		{
			"ODATA_RESOURCE_IssueTaskAssociation",
			new HashSet<string>
			{
				"ODATA_RESOURCE_IssueId", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_RelatedProjectId", "ODATA_RESOURCE_RelatedProjectName", "ODATA_RESOURCE_RelationshipType", "ODATA_RESOURCE_TaskId", "ODATA_RESOURCE_TaskName", "ODATA_RESOURCE_Title", "ODATA_RESOURCE_Issue",
				"ODATA_RESOURCE_Task", "ODATA_RESOURCE_Project", "ODATA_RESOURCE_RelatedProject"
			}
		},
		{
			"ODATA_RESOURCE_RiskTaskAssociation",
			new HashSet<string>
			{
				"ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_RelatedProjectId", "ODATA_RESOURCE_RelatedProjectName", "ODATA_RESOURCE_RelationshipType", "ODATA_RESOURCE_RiskId", "ODATA_RESOURCE_TaskId", "ODATA_RESOURCE_TaskName", "ODATA_RESOURCE_Title", "ODATA_RESOURCE_Risk",
				"ODATA_RESOURCE_Task", "ODATA_RESOURCE_Project", "ODATA_RESOURCE_RelatedProject"
			}
		},
		{
			"ODATA_RESOURCE_ProjectWorkflowStageData",
			new HashSet<string>
			{
				"ODATA_RESOURCE_LastModifiedDate", "ODATA_RESOURCE_LCID", "ODATA_RESOURCE_PhaseDescription", "ODATA_RESOURCE_PhaseName", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_StageCompletionDate", "ODATA_RESOURCE_StageDescription", "ODATA_RESOURCE_StageEntryDate", "ODATA_RESOURCE_StageId",
				"ODATA_RESOURCE_StageInformation", "ODATA_RESOURCE_StageLastSubmittedDate", "ODATA_RESOURCE_StageName", "ODATA_RESOURCE_StageOrder", "ODATA_RESOURCE_StageStateDescription", "ODATA_RESOURCE_StageStatus", "ODATA_RESOURCE_Project"
			}
		},
		{
			"ODATA_RESOURCE_ResourceTimephasedData",
			new HashSet<string> { "ODATA_RESOURCE_BaseCapacity", "ODATA_RESOURCE_Capacity", "ODATA_RESOURCE_FiscalPeriodId", "ODATA_RESOURCE_ResourceId", "ODATA_RESOURCE_ResourceModifiedDate", "ODATA_RESOURCE_ResourceName", "ODATA_RESOURCE_TimeByDay", "ODATA_RESOURCE_Resource", "ODATA_RESOURCE_Time" }
		},
		{
			"ODATA_RESOURCE_Risk",
			new HashSet<string>
			{
				"ODATA_RESOURCE_AssignedToResource", "ODATA_RESOURCE_Category", "ODATA_RESOURCE_ContingencyPlan", "ODATA_RESOURCE_Cost", "ODATA_RESOURCE_CostExposure", "ODATA_RESOURCE_CreateByResource", "ODATA_RESOURCE_CreatedDate", "ODATA_RESOURCE_Description", "ODATA_RESOURCE_DueDate", "ODATA_RESOURCE_Exposure",
				"ODATA_RESOURCE_Impact", "ODATA_RESOURCE_IsFolder", "ODATA_RESOURCE_ItemRelativeUrlPath", "ODATA_RESOURCE_MitigationPlan", "ODATA_RESOURCE_ModifiedByResource", "ODATA_RESOURCE_ModifiedDate", "ODATA_RESOURCE_NumberOfAttachments", "ODATA_RESOURCE_Owner", "ODATA_RESOURCE_Probability", "ODATA_RESOURCE_ProjectId",
				"ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_RiskId", "ODATA_RESOURCE_Status", "ODATA_RESOURCE_Title", "ODATA_RESOURCE_TriggerDescription", "ODATA_RESOURCE_TriggerTask", "ODATA_RESOURCE_Project", "ODATA_RESOURCE_RelatedIssues", "ODATA_RESOURCE_SubRisks", "ODATA_RESOURCE_Tasks"
			}
		},
		{
			"ODATA_RESOURCE_TaskBaseline",
			new HashSet<string>
			{
				"ODATA_RESOURCE_BaselineNumber", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_TaskBaselineBudgetCost", "ODATA_RESOURCE_TaskBaselineBudgetWork", "ODATA_RESOURCE_TaskBaselineCost", "ODATA_RESOURCE_TaskBaselineDeliverableFinishDate", "ODATA_RESOURCE_TaskBaselineDeliverableStartDate", "ODATA_RESOURCE_TaskBaselineDuration", "ODATA_RESOURCE_TaskBaselineDurationString",
				"ODATA_RESOURCE_TaskBaselineFinishDate", "ODATA_RESOURCE_TaskBaselineFinishDateString", "ODATA_RESOURCE_TaskBaselineFixedCost", "ODATA_RESOURCE_TaskBaselineModifiedDate", "ODATA_RESOURCE_TaskBaselineStartDate", "ODATA_RESOURCE_TaskBaselineStartDateString", "ODATA_RESOURCE_TaskBaselineWork", "ODATA_RESOURCE_TaskId", "ODATA_RESOURCE_TaskName", "ODATA_RESOURCE_Project",
				"ODATA_RESOURCE_Task", "ODATA_RESOURCE_TaskBaselineTimephasedDataSet"
			}
		},
		{
			"ODATA_RESOURCE_TaskBaselineTimephasedData",
			new HashSet<string>
			{
				"ODATA_RESOURCE_BaselineNumber", "ODATA_RESOURCE_FiscalPeriodId", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_TaskBaselineBudgetCost", "ODATA_RESOURCE_TaskBaselineBudgetWork", "ODATA_RESOURCE_TaskBaselineCost", "ODATA_RESOURCE_TaskBaselineFixedCost", "ODATA_RESOURCE_TaskBaselineModifiedDate", "ODATA_RESOURCE_TaskBaselineWork",
				"ODATA_RESOURCE_TaskId", "ODATA_RESOURCE_TaskName", "ODATA_RESOURCE_TimeByDay", "ODATA_RESOURCE_Project", "ODATA_RESOURCE_Task", "ODATA_RESOURCE_TaskBaselines", "ODATA_RESOURCE_Time"
			}
		},
		{
			"ODATA_RESOURCE_TaskTimephasedData",
			new HashSet<string>
			{
				"ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_FiscalPeriodId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_TaskActualCost", "ODATA_RESOURCE_TaskActualWork", "ODATA_RESOURCE_TaskBudgetCost", "ODATA_RESOURCE_TaskBudgetWork", "ODATA_RESOURCE_TaskCost", "ODATA_RESOURCE_TaskId", "ODATA_RESOURCE_TaskIsActive",
				"ODATA_RESOURCE_TaskIsProjectSummary", "ODATA_RESOURCE_TaskModifiedDate", "ODATA_RESOURCE_TaskName", "ODATA_RESOURCE_TaskOvertimeWork", "ODATA_RESOURCE_TaskResourcePlanWork", "ODATA_RESOURCE_TaskWork", "ODATA_RESOURCE_TimeByDay", "ODATA_RESOURCE_Project", "ODATA_RESOURCE_Task", "ODATA_RESOURCE_Time"
			}
		},
		{
			"ODATA_RESOURCE_FiscalPeriod",
			new HashSet<string> { "ODATA_RESOURCE_FiscalPeriodId", "ODATA_RESOURCE_FiscalPeriodName", "ODATA_RESOURCE_FiscalPeriodStart", "ODATA_RESOURCE_FiscalPeriodFinish", "ODATA_RESOURCE_FiscalPeriodQuarter", "ODATA_RESOURCE_FiscalPeriodYear", "ODATA_RESOURCE_CreatedDate", "ODATA_RESOURCE_FiscalPeriodModifiedDate" }
		},
		{
			"ODATA_RESOURCE_Time",
			new HashSet<string>
			{
				"ODATA_RESOURCE_TimeByDay", "ODATA_RESOURCE_TimeDayOfTheMonth", "ODATA_RESOURCE_TimeDayOfTheWeek", "ODATA_RESOURCE_TimeMonthOfTheYear", "ODATA_RESOURCE_TimeQuarter", "ODATA_RESOURCE_TimeWeekOfTheYear", "ODATA_RESOURCE_FiscalPeriodId", "ODATA_RESOURCE_FiscalPeriodName", "ODATA_RESOURCE_FiscalPeriodStart", "ODATA_RESOURCE_FiscalQuarter",
				"ODATA_RESOURCE_FiscalPeriodYear", "ODATA_RESOURCE_FiscalPeriodModifiedDate"
			}
		},
		{
			"ODATA_RESOURCE_TimesheetLine",
			new HashSet<string>
			{
				"ODATA_RESOURCE_ActualOvertimeWorkBillable", "ODATA_RESOURCE_ActualOvertimeWorkNonBillable", "ODATA_RESOURCE_ActualWorkBillable", "ODATA_RESOURCE_ActualWorkNonBillable", "ODATA_RESOURCE_AssignmentId", "ODATA_RESOURCE_CreatedDate", "ODATA_RESOURCE_LastSavedWork", "ODATA_RESOURCE_LCID", "ODATA_RESOURCE_ModifiedDate", "ODATA_RESOURCE_PeriodEndDate",
				"ODATA_RESOURCE_PeriodStartDate", "ODATA_RESOURCE_PlannedWork", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_TaskHierarchy", "ODATA_RESOURCE_TaskId", "ODATA_RESOURCE_TaskName", "ODATA_RESOURCE_TimesheetApproverResourceId", "ODATA_RESOURCE_TimesheetApproverResourceName", "ODATA_RESOURCE_TimesheetClassDescription",
				"ODATA_RESOURCE_TimesheetClassId", "ODATA_RESOURCE_TimesheetClassName", "ODATA_RESOURCE_TimesheetClassType", "ODATA_RESOURCE_TimesheetId", "ODATA_RESOURCE_TimesheetLineComment", "ODATA_RESOURCE_TimesheetLineId", "ODATA_RESOURCE_TimesheetLineStatus", "ODATA_RESOURCE_TimesheetLineStatusId", "ODATA_RESOURCE_TimesheetName", "ODATA_RESOURCE_TimesheetOwner",
				"ODATA_RESOURCE_TimesheetOwnerId", "ODATA_RESOURCE_TimesheetPeriodId", "ODATA_RESOURCE_TimesheetPeriodName", "ODATA_RESOURCE_TimesheetPeriodStatus", "ODATA_RESOURCE_TimesheetPeriodStatusId", "ODATA_RESOURCE_TimesheetStatus", "ODATA_RESOURCE_TimesheetStatusId", "ODATA_RESOURCE_Actuals", "ODATA_RESOURCE_ApproverResource", "ODATA_RESOURCE_Timesheet",
				"ODATA_RESOURCE_TimesheetClass"
			}
		},
		{
			"ODATA_RESOURCE_TimesheetLineActualData",
			new HashSet<string>
			{
				"ODATA_RESOURCE_ActualOvertimeWorkBillable", "ODATA_RESOURCE_ActualOvertimeWorkNonBillable", "ODATA_RESOURCE_ActualWorkBillable", "ODATA_RESOURCE_ActualWorkNonBillable", "ODATA_RESOURCE_AdjustmentIndex", "ODATA_RESOURCE_Comment", "ODATA_RESOURCE_CreatedDate", "ODATA_RESOURCE_LastChangedResourceName", "ODATA_RESOURCE_PlannedWork", "ODATA_RESOURCE_ResourceName",
				"ODATA_RESOURCE_TimeByDay", "ODATA_RESOURCE_TimeByDay_DayOfMonth", "ODATA_RESOURCE_TimeByDay_DayOfWeek", "ODATA_RESOURCE_TimesheetLineId", "ODATA_RESOURCE_TimesheetLineModifiedDate", "ODATA_RESOURCE_LastChangedByResource", "ODATA_RESOURCE_Time", "ODATA_RESOURCE_TimesheetLine"
			}
		},
		{
			"ODATA_RESOURCE_Assignment",
			new HashSet<string>
			{
				"ODATA_RESOURCE_AssignmentActualCost", "ODATA_RESOURCE_AssignmentActualFinishDate", "ODATA_RESOURCE_AssignmentActualOvertimeCost", "ODATA_RESOURCE_AssignmentActualOvertimeWork", "ODATA_RESOURCE_AssignmentActualRegularCost", "ODATA_RESOURCE_AssignmentActualRegularWork", "ODATA_RESOURCE_AssignmentActualStartDate", "ODATA_RESOURCE_AssignmentActualWork", "ODATA_RESOURCE_AssignmentACWP", "ODATA_RESOURCE_AssignmentAllUpdatesApplied",
				"ODATA_RESOURCE_AssignmentBCWP", "ODATA_RESOURCE_AssignmentBCWS", "ODATA_RESOURCE_AssignmentBookingDescription", "ODATA_RESOURCE_AssignmentBookingId", "ODATA_RESOURCE_AssignmentBookingName", "ODATA_RESOURCE_AssignmentBudgetCost", "ODATA_RESOURCE_AssignmentBudgetMaterialWork", "ODATA_RESOURCE_AssignmentBudgetWork", "ODATA_RESOURCE_AssignmentCost", "ODATA_RESOURCE_AssignmentCostVariance",
				"ODATA_RESOURCE_AssignmentCreatedDate", "ODATA_RESOURCE_AssignmentCreatedRevisionCounter", "ODATA_RESOURCE_AssignmentCV", "ODATA_RESOURCE_AssignmentDelay", "ODATA_RESOURCE_AssignmentFinishDate", "ODATA_RESOURCE_AssignmentFinishVariance", "ODATA_RESOURCE_AssignmentId", "ODATA_RESOURCE_AssignmentIsOverallocated", "ODATA_RESOURCE_AssignmentIsPublished", "ODATA_RESOURCE_AssignmentMaterialActualWork",
				"ODATA_RESOURCE_AssignmentMaterialWork", "ODATA_RESOURCE_AssignmentModifiedDate", "ODATA_RESOURCE_AssignmentModifiedRevisionCounter", "ODATA_RESOURCE_AssignmentOvertimeCost", "ODATA_RESOURCE_AssignmentOvertimeWork", "ODATA_RESOURCE_AssignmentPeakUnits", "ODATA_RESOURCE_AssignmentPercentWorkCompleted", "ODATA_RESOURCE_AssignmentRegularCost", "ODATA_RESOURCE_AssignmentRegularWork", "ODATA_RESOURCE_AssignmentRemainingCost",
				"ODATA_RESOURCE_AssignmentRemainingOvertimeCost", "ODATA_RESOURCE_AssignmentRemainingOvertimeWork", "ODATA_RESOURCE_AssignmentRemainingRegularCost", "ODATA_RESOURCE_AssignmentRemainingRegularWork", "ODATA_RESOURCE_AssignmentRemainingWork", "ODATA_RESOURCE_AssignmentResourcePlanWork", "ODATA_RESOURCE_AssignmentResourceType", "ODATA_RESOURCE_AssignmentStartDate", "ODATA_RESOURCE_AssignmentStartVariance", "ODATA_RESOURCE_AssignmentSV",
				"ODATA_RESOURCE_AssignmentType", "ODATA_RESOURCE_AssignmentUpdatesAppliedDate", "ODATA_RESOURCE_AssignmentVAC", "ODATA_RESOURCE_AssignmentWork", "ODATA_RESOURCE_AssignmentWorkVariance", "ODATA_RESOURCE_IsPublic", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_ResourceId", "ODATA_RESOURCE_ResourceName",
				"ODATA_RESOURCE_TaskId", "ODATA_RESOURCE_TaskIsActive", "ODATA_RESOURCE_TaskName", "ODATA_RESOURCE_TimesheetClassId", "ODATA_RESOURCE_TypeDescription", "ODATA_RESOURCE_TypeName", "ODATA_RESOURCE_Baseline", "ODATA_RESOURCE_Project", "ODATA_RESOURCE_Resource", "ODATA_RESOURCE_Task",
				"ODATA_RESOURCE_TimephasedData"
			}
		},
		{
			"ODATA_RESOURCE_Resource",
			new HashSet<string>
			{
				"ODATA_RESOURCE_ResourceBaseCalendar", "ODATA_RESOURCE_ResourceBookingType", "ODATA_RESOURCE_ResourceCanLevel", "ODATA_RESOURCE_ResourceCode", "ODATA_RESOURCE_ResourceCostCenter", "ODATA_RESOURCE_ResourceCostPerUse", "ODATA_RESOURCE_ResourceCreatedDate", "ODATA_RESOURCE_ResourceEarliestAvailableFrom", "ODATA_RESOURCE_ResourceEmailAddress", "ODATA_RESOURCE_ResourceGroup",
				"ODATA_RESOURCE_ResourceHyperlink", "ODATA_RESOURCE_ResourceHyperlinkHref", "ODATA_RESOURCE_ResourceId", "ODATA_RESOURCE_ResourceInitials", "ODATA_RESOURCE_ResourceIsActive", "ODATA_RESOURCE_ResourceIsGeneric", "ODATA_RESOURCE_ResourceIsTeam", "ODATA_RESOURCE_ResourceLatestAvailableTo", "ODATA_RESOURCE_ResourceMaterialLabel", "ODATA_RESOURCE_ResourceMaxUnits",
				"ODATA_RESOURCE_ResourceModifiedDate", "ODATA_RESOURCE_ResourceName", "ODATA_RESOURCE_ResourceNTAccount", "ODATA_RESOURCE_ResourceOvertimeRate", "ODATA_RESOURCE_ResourceStandardRate", "ODATA_RESOURCE_ResourceStatusId", "ODATA_RESOURCE_ResourceStatusName", "ODATA_RESOURCE_ResourceTimesheetManageId", "ODATA_RESOURCE_ResourceType", "ODATA_RESOURCE_ResourceWorkgroup",
				"ODATA_RESOURCE_TypeDescription", "ODATA_RESOURCE_TypeName", "ODATA_RESOURCE_Assignments", "ODATA_RESOURCE_TimephasedInfoDataSet", "ODATA_RESOURCE_ResourceDemandTimephasedInfo"
			}
		},
		{
			"ODATA_RESOURCE_Timesheet",
			new HashSet<string>
			{
				"ODATA_RESOURCE_Comment", "ODATA_RESOURCE_Description", "ODATA_RESOURCE_EndDate", "ODATA_RESOURCE_ModifiedDate", "ODATA_RESOURCE_PeriodId", "ODATA_RESOURCE_PeriodName", "ODATA_RESOURCE_PeriodStatusId", "ODATA_RESOURCE_StartDate", "ODATA_RESOURCE_StatusDescription", "ODATA_RESOURCE_TimesheetId",
				"ODATA_RESOURCE_TimesheetName", "ODATA_RESOURCE_TimesheetOwner", "ODATA_RESOURCE_TimesheetOwnerId", "ODATA_RESOURCE_TimesheetStatusId", "ODATA_RESOURCE_Lines", "ODATA_RESOURCE_Periods"
			}
		},
		{
			"ODATA_RESOURCE_TimesheetClass",
			new HashSet<string> { "ODATA_RESOURCE_DepartmentId", "ODATA_RESOURCE_DepartmentName", "ODATA_RESOURCE_Description", "ODATA_RESOURCE_LCID", "ODATA_RESOURCE_TimesheetClassId", "ODATA_RESOURCE_TimesheetClassName", "ODATA_RESOURCE_TimesheetClassType" }
		},
		{
			"ODATA_RESOURCE_TimesheetPeriod",
			new HashSet<string> { "ODATA_RESOURCE_Description", "ODATA_RESOURCE_EndDate", "ODATA_RESOURCE_LCID", "ODATA_RESOURCE_PeriodId", "ODATA_RESOURCE_PeriodName", "ODATA_RESOURCE_PeriodStatusId", "ODATA_RESOURCE_StartDate" }
		},
		{
			"ODATA_RESOURCE_Task",
			new HashSet<string>
			{
				"ODATA_RESOURCE_ParentTaskId", "ODATA_RESOURCE_ParentTaskName", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_TaskActualCost", "ODATA_RESOURCE_TaskActualDuration", "ODATA_RESOURCE_TaskActualFinishDate", "ODATA_RESOURCE_TaskActualFixedCost", "ODATA_RESOURCE_TaskActualOvertimeCost", "ODATA_RESOURCE_TaskActualOvertimeWork",
				"ODATA_RESOURCE_TaskActualRegularCost", "ODATA_RESOURCE_TaskActualRegularWork", "ODATA_RESOURCE_TaskActualStartDate", "ODATA_RESOURCE_TaskActualWork", "ODATA_RESOURCE_TaskACWP", "ODATA_RESOURCE_TaskBCWP", "ODATA_RESOURCE_TaskBCWS", "ODATA_RESOURCE_TaskBudgetCost", "ODATA_RESOURCE_TaskBudgetWork", "ODATA_RESOURCE_TaskClientUniqueId",
				"ODATA_RESOURCE_TaskCost", "ODATA_RESOURCE_TaskCostVariance", "ODATA_RESOURCE_TaskCPI", "ODATA_RESOURCE_TaskCreatedDate", "ODATA_RESOURCE_TaskCreatedRevisionCounter", "ODATA_RESOURCE_TaskCV", "ODATA_RESOURCE_TaskCVP", "ODATA_RESOURCE_TaskDeadline", "ODATA_RESOURCE_TaskDeliverableFinishDate", "ODATA_RESOURCE_TaskDeliverableStartDate",
				"ODATA_RESOURCE_TaskDuration", "ODATA_RESOURCE_TaskDurationIsEstimated", "ODATA_RESOURCE_TaskDurationString", "ODATA_RESOURCE_TaskDurationVariance", "ODATA_RESOURCE_TaskEAC", "ODATA_RESOURCE_TaskEarlyFinish", "ODATA_RESOURCE_TaskEarlyStart", "ODATA_RESOURCE_TaskFinishDate", "ODATA_RESOURCE_TaskFinishDateString", "ODATA_RESOURCE_TaskFinishVariance",
				"ODATA_RESOURCE_TaskFixedCost", "ODATA_RESOURCE_TaskFixedCostAssignmentId", "ODATA_RESOURCE_TaskFreeSlack", "ODATA_RESOURCE_TaskHyperLinkAddress", "ODATA_RESOURCE_TaskHyperLinkFriendlyName", "ODATA_RESOURCE_TaskHyperLinkSubAddress", "ODATA_RESOURCE_TaskId", "ODATA_RESOURCE_TaskIgnoresResourceCalendar", "ODATA_RESOURCE_TaskIndex", "ODATA_RESOURCE_TaskIsActive",
				"ODATA_RESOURCE_TaskIsCritical", "ODATA_RESOURCE_TaskIsEffortDriven", "ODATA_RESOURCE_TaskIsExternal", "ODATA_RESOURCE_TaskIsManuallyScheduled", "ODATA_RESOURCE_TaskIsMarked", "ODATA_RESOURCE_TaskIsMilestone", "ODATA_RESOURCE_TaskIsOverallocated", "ODATA_RESOURCE_TaskIsProjectSummary", "ODATA_RESOURCE_TaskIsRecurring", "ODATA_RESOURCE_TaskIsSummary",
				"ODATA_RESOURCE_TaskLateFinish", "ODATA_RESOURCE_TaskLateStart", "ODATA_RESOURCE_TaskLevelingDelay", "ODATA_RESOURCE_TaskModifiedDate", "ODATA_RESOURCE_TaskModifiedRevisionCounter", "ODATA_RESOURCE_TaskName", "ODATA_RESOURCE_TaskOutlineLevel", "ODATA_RESOURCE_TaskOutlineNumber", "ODATA_RESOURCE_TaskOvertimeCost", "ODATA_RESOURCE_TaskOvertimeWork",
				"ODATA_RESOURCE_TaskPercentCompleted", "ODATA_RESOURCE_TaskPercentWorkCompleted", "ODATA_RESOURCE_TaskPhysicalPercentCompleted", "ODATA_RESOURCE_TaskPriority", "ODATA_RESOURCE_TaskRegularCost", "ODATA_RESOURCE_TaskRegularWork", "ODATA_RESOURCE_TaskRemainingCost", "ODATA_RESOURCE_TaskRemainingDuration", "ODATA_RESOURCE_TaskRemainingOvertimeCost", "ODATA_RESOURCE_TaskRemainingOvertimeWork",
				"ODATA_RESOURCE_TaskRemainingRegularCost", "ODATA_RESOURCE_TaskRemainingRegularWork", "ODATA_RESOURCE_TaskRemainingWork", "ODATA_RESOURCE_TaskResourcePlanWork", "ODATA_RESOURCE_TaskSPI", "ODATA_RESOURCE_TaskStartDate", "ODATA_RESOURCE_TaskStartDateString", "ODATA_RESOURCE_TaskStartVariance", "ODATA_RESOURCE_TaskStatusManagerUID", "ODATA_RESOURCE_TaskSV",
				"ODATA_RESOURCE_TaskSVP", "ODATA_RESOURCE_TaskTCPI", "ODATA_RESOURCE_TaskTotalSlack", "ODATA_RESOURCE_TaskVAC", "ODATA_RESOURCE_TaskWBS", "ODATA_RESOURCE_TaskWork", "ODATA_RESOURCE_TaskWorkVariance", "ODATA_RESOURCE_Assignments", "ODATA_RESOURCE_AssignmentsBaselines", "ODATA_RESOURCE_AssignmentsBaselineTimephasedData",
				"ODATA_RESOURCE_Baselines", "ODATA_RESOURCE_BaselinesTimephasedDataSet", "ODATA_RESOURCE_Issues", "ODATA_RESOURCE_Project", "ODATA_RESOURCE_Risks", "ODATA_RESOURCE_TimephasedInfo"
			}
		},
		{
			"ODATA_RESOURCE_BusinessDriver",
			new HashSet<string>
			{
				"ODATA_RESOURCE_BusinessDriverCreatedDate", "ODATA_RESOURCE_BusinessDriverDescription", "ODATA_RESOURCE_BusinessDriverId", "ODATA_RESOURCE_BusinessDriverIsActive", "ODATA_RESOURCE_BusinessDriverModifiedDate", "ODATA_RESOURCE_BusinessDriverName", "ODATA_RESOURCE_CreatedByResourceId", "ODATA_RESOURCE_CreatedByResourceName", "ODATA_RESOURCE_ImpactDescriptionExtreme", "ODATA_RESOURCE_ImpactDescriptionLow",
				"ODATA_RESOURCE_ImpactDescriptionModerate", "ODATA_RESOURCE_ImpactDescriptionNone", "ODATA_RESOURCE_ImpactDescriptionStrong", "ODATA_RESOURCE_ModifiedByResourceId", "ODATA_RESOURCE_ModifiedByResourceName", "ODATA_RESOURCE_CreatedByResource", "ODATA_RESOURCE_Departments", "ODATA_RESOURCE_ModifiedByResource"
			}
		},
		{
			"ODATA_RESOURCE_BusinessDriverDepartment",
			new HashSet<string> { "ODATA_RESOURCE_BusinessDriverId", "ODATA_RESOURCE_BusinessDriverName", "ODATA_RESOURCE_DepartmentId", "ODATA_RESOURCE_DepartmentName", "ODATA_RESOURCE_BusinessDriver" }
		},
		{
			"ODATA_RESOURCE_Prioritization",
			new HashSet<string>
			{
				"ODATA_RESOURCE_ConsistencyRatio", "ODATA_RESOURCE_CreatedByResourceId", "ODATA_RESOURCE_CreatedByResourceName", "ODATA_RESOURCE_DepartmentId", "ODATA_RESOURCE_DepartmentName", "ODATA_RESOURCE_ModifiedByResourceId", "ODATA_RESOURCE_ModifiedByResourceName", "ODATA_RESOURCE_PrioritizationCreatedDate", "ODATA_RESOURCE_PrioritizationDescription", "ODATA_RESOURCE_PrioritizationId",
				"ODATA_RESOURCE_PrioritizationIsManual", "ODATA_RESOURCE_PrioritizationModifiedDate", "ODATA_RESOURCE_PrioritizationName", "ODATA_RESOURCE_CreatedByResource", "ODATA_RESOURCE_ModifiedByResource", "ODATA_RESOURCE_PrioritizationDrivers", "ODATA_RESOURCE_PrioritizationDriverRelations"
			}
		},
		{
			"ODATA_RESOURCE_PrioritizationDriver",
			new HashSet<string> { "ODATA_RESOURCE_BusinessDriverId", "ODATA_RESOURCE_BusinessDriverName", "ODATA_RESOURCE_BusinessDriverPriority", "ODATA_RESOURCE_PrioritizationId", "ODATA_RESOURCE_PrioritizationName", "ODATA_RESOURCE_Prioritization", "ODATA_RESOURCE_BusinessDriver" }
		},
		{
			"ODATA_RESOURCE_PrioritizationDriverRelation",
			new HashSet<string> { "ODATA_RESOURCE_BusinessDriver1Id", "ODATA_RESOURCE_BusinessDriver1Name", "ODATA_RESOURCE_BusinessDriver2Id", "ODATA_RESOURCE_BusinessDriver2Name", "ODATA_RESOURCE_PrioritizationId", "ODATA_RESOURCE_PrioritizationName", "ODATA_RESOURCE_RelationValue", "ODATA_RESOURCE_Prioritization", "ODATA_RESOURCE_BusinessDriver1", "ODATA_RESOURCE_BusinessDriver2" }
		},
		{
			"ODATA_RESOURCE_PortfolioAnalysis",
			new HashSet<string>
			{
				"ODATA_RESOURCE_AlternateProjectEndDateCustomFieldId", "ODATA_RESOURCE_AlternateProjectEndDateCustomFieldName", "ODATA_RESOURCE_AlternateProjectStartDateCustomFieldId", "ODATA_RESOURCE_AlternateProjectStartDateCustomFieldName", "ODATA_RESOURCE_AnalysisDescription", "ODATA_RESOURCE_AnalysisId", "ODATA_RESOURCE_AnalysisName", "ODATA_RESOURCE_AnalysisType", "ODATA_RESOURCE_BookingType", "ODATA_RESOURCE_CreatedByResourceId",
				"ODATA_RESOURCE_CreatedByResourceName", "ODATA_RESOURCE_CreatedDate", "ODATA_RESOURCE_DepartmentId", "ODATA_RESOURCE_DepartmentName", "ODATA_RESOURCE_FilterResourcesByDepartment", "ODATA_RESOURCE_FilterResourcesByRBS", "ODATA_RESOURCE_FilterResourcesByRBSValueId", "ODATA_RESOURCE_FilterResourcesByRBSValueText", "ODATA_RESOURCE_ForcedInAliasLookupTableId", "ODATA_RESOURCE_ForcedInAliasLookupTableName",
				"ODATA_RESOURCE_ForcedOutAliasLookupTableId", "ODATA_RESOURCE_ForcedOutAliasLookupTableName", "ODATA_RESOURCE_HardConstraintCustomFieldId", "ODATA_RESOURCE_HardConstraintCustomFieldName", "ODATA_RESOURCE_ModifiedByResourceId", "ODATA_RESOURCE_ModifiedByResourceName", "ODATA_RESOURCE_ModifiedDate", "ODATA_RESOURCE_PlanningHorizonEndDate", "ODATA_RESOURCE_PlanningHorizonStartDate", "ODATA_RESOURCE_PrioritizationId",
				"ODATA_RESOURCE_PrioritizationName", "ODATA_RESOURCE_PrioritizationType", "ODATA_RESOURCE_RoleCustomFieldId", "ODATA_RESOURCE_RoleCustomFieldName", "ODATA_RESOURCE_TimeScale", "ODATA_RESOURCE_UseAlternateProjectDatesForResourcePlans", "ODATA_RESOURCE_CreatedByResource", "ODATA_RESOURCE_ModifiedByResource", "ODATA_RESOURCE_Prioritization", "ODATA_RESOURCE_AnalysisProjects",
				"ODATA_RESOURCE_CostConstraintScenarios", "ODATA_RESOURCE_ResourceConstraintScenarios"
			}
		},
		{
			"ODATA_RESOURCE_PortfolioAnalysisProject",
			new HashSet<string>
			{
				"ODATA_RESOURCE_AbsolutePriority", "ODATA_RESOURCE_AnalysisId", "ODATA_RESOURCE_AnalysisName", "ODATA_RESOURCE_Duration", "ODATA_RESOURCE_FinishNoLaterThan", "ODATA_RESOURCE_Locked", "ODATA_RESOURCE_OriginalEndDate", "ODATA_RESOURCE_OriginalStartDate", "ODATA_RESOURCE_Priority", "ODATA_RESOURCE_ProjectId",
				"ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_StartDate", "ODATA_RESOURCE_StartNoEarlierThan", "ODATA_RESOURCE_Analysis", "ODATA_RESOURCE_Project"
			}
		},
		{
			"ODATA_RESOURCE_CostConstraintScenario",
			new HashSet<string>
			{
				"ODATA_RESOURCE_AnalysisId", "ODATA_RESOURCE_AnalysisName", "ODATA_RESOURCE_CreatedByResourceId", "ODATA_RESOURCE_CreatedByResourceName", "ODATA_RESOURCE_CreatedDate", "ODATA_RESOURCE_ModifiedByResourceId", "ODATA_RESOURCE_ModifiedByResourceName", "ODATA_RESOURCE_ModifiedDate", "ODATA_RESOURCE_ScenarioDescription", "ODATA_RESOURCE_ScenarioId",
				"ODATA_RESOURCE_ScenarioName", "ODATA_RESOURCE_SelectedProjectsCost", "ODATA_RESOURCE_SelectedProjectsPriority", "ODATA_RESOURCE_UnselectedProjectsCost", "ODATA_RESOURCE_UnselectedProjectsPriority", "ODATA_RESOURCE_UseDependencies", "ODATA_RESOURCE_CreatedByResource", "ODATA_RESOURCE_ModifiedByResource", "ODATA_RESOURCE_Analysis", "ODATA_RESOURCE_ResourceConstraintScenarios",
				"ODATA_RESOURCE_CostScenarioProjects"
			}
		},
		{
			"ODATA_RESOURCE_ResourceConstraintScenario",
			new HashSet<string>
			{
				"ODATA_RESOURCE_AllocationThreshold", "ODATA_RESOURCE_AnalysisId", "ODATA_RESOURCE_AnalysisName", "ODATA_RESOURCE_ConstraintType", "ODATA_RESOURCE_ConstraintValue", "ODATA_RESOURCE_CostConstraintScenarioId", "ODATA_RESOURCE_CostConstraintScenarioName", "ODATA_RESOURCE_CreatedByResourceId", "ODATA_RESOURCE_CreatedByResourceName", "ODATA_RESOURCE_CreatedDate",
				"ODATA_RESOURCE_EnforceProjectDependencies", "ODATA_RESOURCE_EnforceSchedulingConstraints", "ODATA_RESOURCE_HiringType", "ODATA_RESOURCE_ModifiedByResourceId", "ODATA_RESOURCE_ModifiedByResourceName", "ODATA_RESOURCE_ModifiedDate", "ODATA_RESOURCE_RateTable", "ODATA_RESOURCE_ScenarioDescription", "ODATA_RESOURCE_ScenarioId", "ODATA_RESOURCE_ScenarioName",
				"ODATA_RESOURCE_CreatedByResource", "ODATA_RESOURCE_ModifiedByResource", "ODATA_RESOURCE_Analysis", "ODATA_RESOURCE_CostConstraintScenario", "ODATA_RESOURCE_ResourceScenarioProjects"
			}
		},
		{
			"ODATA_RESOURCE_CostScenarioProject",
			new HashSet<string>
			{
				"ODATA_RESOURCE_AbsolutePriority", "ODATA_RESOURCE_AnalysisId", "ODATA_RESOURCE_AnalysisName", "ODATA_RESOURCE_ForceAliasLookupTableId", "ODATA_RESOURCE_ForceAliasLookupTableName", "ODATA_RESOURCE_ForceStatus", "ODATA_RESOURCE_HardConstraintValue", "ODATA_RESOURCE_Priority", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName",
				"ODATA_RESOURCE_ScenarioId", "ODATA_RESOURCE_ScenarioName", "ODATA_RESOURCE_Status", "ODATA_RESOURCE_Project", "ODATA_RESOURCE_Analysis", "ODATA_RESOURCE_CostConstraintScenario"
			}
		},
		{
			"ODATA_RESOURCE_ResourceScenarioProject",
			new HashSet<string>
			{
				"ODATA_RESOURCE_AbsolutePriority", "ODATA_RESOURCE_AnalysisId", "ODATA_RESOURCE_AnalysisName", "ODATA_RESOURCE_CostConstraintScenarioId", "ODATA_RESOURCE_CostConstraintScenarioName", "ODATA_RESOURCE_ForceAliasLookupTableId", "ODATA_RESOURCE_ForceAliasLookupTableName", "ODATA_RESOURCE_ForceStatus", "ODATA_RESOURCE_HardConstraintValue", "ODATA_RESOURCE_NewStartDate",
				"ODATA_RESOURCE_Priority", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_ResourceCost", "ODATA_RESOURCE_ResourceWork", "ODATA_RESOURCE_ScenarioId", "ODATA_RESOURCE_ScenarioName", "ODATA_RESOURCE_Status", "ODATA_RESOURCE_Project", "ODATA_RESOURCE_Analysis",
				"ODATA_RESOURCE_CostConstraintScenario", "ODATA_RESOURCE_ResourceConstraintScenario"
			}
		},
		{
			"ODATA_RESOURCE_Engagement",
			new HashSet<string>
			{
				"ODATA_RESOURCE_CommittedFinishDate", "ODATA_RESOURCE_CommittedMaxUnits", "ODATA_RESOURCE_CommittedStartDate", "ODATA_RESOURCE_CommittedWork", "ODATA_RESOURCE_EngagementCreatedDate", "ODATA_RESOURCE_EngagementId", "ODATA_RESOURCE_EngagementModifiedDate", "ODATA_RESOURCE_EngagementName", "ODATA_RESOURCE_EngagementReviewedDate", "ODATA_RESOURCE_EngagementStatus",
				"ODATA_RESOURCE_EngagementSubmittedDate", "ODATA_RESOURCE_ModifiedByResourceId", "ODATA_RESOURCE_ModifiedByResourceName", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_ProposedFinishDate", "ODATA_RESOURCE_ProposedMaxUnits", "ODATA_RESOURCE_ProposedStartDate", "ODATA_RESOURCE_ProposedWork", "ODATA_RESOURCE_ResourceId",
				"ODATA_RESOURCE_ResourceName", "ODATA_RESOURCE_ReviewedByResourceId", "ODATA_RESOURCE_ReviewedByResourceName", "ODATA_RESOURCE_SubmittedByResourceId", "ODATA_RESOURCE_SubmittedByResourceName", "ODATA_RESOURCE_TimephasedInfo", "ODATA_RESOURCE_Comment"
			}
		},
		{
			"ODATA_RESOURCE_EngagementTimephasedData",
			new HashSet<string>
			{
				"ODATA_RESOURCE_CommittedMaxUnits", "ODATA_RESOURCE_CommittedWork", "ODATA_RESOURCE_EngagementId", "ODATA_RESOURCE_EngagementModifiedDate", "ODATA_RESOURCE_EngagementName", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_ProposedMaxUnits", "ODATA_RESOURCE_ProposedWork", "ODATA_RESOURCE_ResourceId",
				"ODATA_RESOURCE_ResourceName", "ODATA_RESOURCE_TimeByDay", "ODATA_RESOURCE_Engagement"
			}
		},
		{
			"ODATA_RESOURCE_EngagementComment",
			new HashSet<string> { "ODATA_RESOURCE_EngagementId", "ODATA_RESOURCE_EngagementName", "ODATA_RESOURCE_CommentId", "ODATA_RESOURCE_CommentMessage", "ODATA_RESOURCE_CommentCreatedDate", "ODATA_RESOURCE_AuthorId", "ODATA_RESOURCE_AuthorName", "ODATA_RESOURCE_Engagement" }
		},
		{
			"ODATA_RESOURCE_ResourceDemandTimephasedData",
			new HashSet<string>
			{
				"ODATA_RESOURCE_FiscalPeriodId", "ODATA_RESOURCE_ProjectId", "ODATA_RESOURCE_ProjectName", "ODATA_RESOURCE_ResourceDemand", "ODATA_RESOURCE_ResourceDemandModifiedDate", "ODATA_RESOURCE_ResourceId", "ODATA_RESOURCE_ResourceName", "ODATA_RESOURCE_ResourcePlanUtilizationDate", "ODATA_RESOURCE_ResourcePlanUtilizationType", "ODATA_RESOURCE_TimeByDay",
				"ODATA_RESOURCE_Resource", "ODATA_RESOURCE_Project", "ODATA_RESOURCE_Time"
			}
		}
	};
}
