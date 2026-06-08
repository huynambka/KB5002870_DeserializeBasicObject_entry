using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_ProjectStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_ProjectStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_ProjectStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_Project", "MSP_EpmProject", context, "ProjectUID", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectUID"
		}));
	}

	public override bool TryGetColumnRef(string propertyName, out SqlColumnReferenceBase sqlColumnRef)
	{
		if (base.TryGetColumnRef(propertyName, out sqlColumnRef))
		{
			return true;
		}
		IOdataResourceManager instance = OdataResourceManager.Instance;
		switch (instance.GetResourceIdForString(propertyName, context.LanguageCulture))
		{
		case "ODATA_RESOURCE_ProjectId":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_EnterpriseProjectTypeDescription":
			sqlColumnRef = AddPropertyReference(propertyName, "EnterpriseProjectTypeDescription", "MSP_EpmEnterpriseProjectType", null);
			break;
		case "ODATA_RESOURCE_EnterpriseProjectTypeId":
			sqlColumnRef = AddPropertyReference(propertyName, "EnterpriseProjectTypeUID", "MSP_EpmEnterpriseProjectType", null);
			break;
		case "ODATA_RESOURCE_EnterpriseProjectTypeIsDefault":
			sqlColumnRef = AddPropertyReference(propertyName, "IsDefault", "MSP_EpmEnterpriseProjectType", null);
			break;
		case "ODATA_RESOURCE_EnterpriseProjectTypeName":
			sqlColumnRef = AddPropertyReference(propertyName, "EnterpriseProjectTypeName", "MSP_EpmEnterpriseProjectType", null);
			break;
		case "ODATA_RESOURCE_OptimizerCommitDate":
			sqlColumnRef = AddPropertyReference(propertyName, "OptimizerCommitDate", "MSP_EpmProjectCommit", null);
			break;
		case "ODATA_RESOURCE_OptimizerDecisionAliasLookupTableId":
			sqlColumnRef = AddPropertyReference(propertyName, "OptimizerDecisionAliasLookupTableUID", "MSP_EpmProjectCommit", null);
			break;
		case "ODATA_RESOURCE_OptimizerDecisionAliasLookupTableValueId":
			sqlColumnRef = AddPropertyReference(propertyName, "OptimizerDecisionAliasMemberUID", "MSP_EpmProjectCommit", null);
			break;
		case "ODATA_RESOURCE_OptimizerDecisionID":
			sqlColumnRef = AddPropertyReference(propertyName, "OptimizerDecisionID", "MSP_EpmOptimizerDecisionType", null);
			break;
		case "ODATA_RESOURCE_OptimizerDecisionName":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_OptimizerDecisionName", "OptimizerDecisionName", "ISNULL({0}, {1})", BuildColumnReference("MemberValue", "MSP_EpmLookupTable", "OptimizerLTAlias"), BuildColumnReference("OptimizerDecisionName", "MSP_EpmOptimizerDecisionType", null));
			break;
		case "ODATA_RESOURCE_OptimizerSolutionName":
			sqlColumnRef = AddPropertyReference(propertyName, "OptimizerSolutionName", "MSP_EpmProjectCommit", null);
			break;
		case "ODATA_RESOURCE_ParentProjectId":
			sqlColumnRef = AddPropertyReference(propertyName, "ParentProjectUID", "MSP_EpmInternalProjectHierarchies", null);
			break;
		case "ODATA_RESOURCE_PlannerCommitDate":
			sqlColumnRef = AddPropertyReference(propertyName, "PlannerCommitDate", "MSP_EpmProjectCommit", null);
			break;
		case "ODATA_RESOURCE_PlannerDecisionAliasLookupTableId":
			sqlColumnRef = AddPropertyReference(propertyName, "PlannerDecisionAliasLookupTableUID", "MSP_EpmProjectCommit", null);
			break;
		case "ODATA_RESOURCE_PlannerDecisionAliasLookupTableValueId":
			sqlColumnRef = AddPropertyReference(propertyName, "PlannerDecisionAliasMemberUID", "MSP_EpmProjectCommit", null);
			break;
		case "ODATA_RESOURCE_PlannerDecisionID":
			sqlColumnRef = AddPropertyReference(propertyName, "PlannerDecisionID", "MSP_EpmPlannerDecisionType", null);
			break;
		case "ODATA_RESOURCE_PlannerDecisionName":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_PlannerDecisionName", "PlannerDecisionName", "ISNULL({0}, {1})", BuildColumnReference("MemberValue", "MSP_EpmLookupTable", "PlannerLTAlias"), BuildColumnReference("PlannerDecisionName", "MSP_EpmPlannerDecisionType", null));
			break;
		case "ODATA_RESOURCE_PlannerEndDate":
			sqlColumnRef = AddPropertyReference(propertyName, "PlannerEndDate", "MSP_EpmProjectCommit", null);
			break;
		case "ODATA_RESOURCE_PlannerSolutionName":
			sqlColumnRef = AddPropertyReference(propertyName, "PlannerSolutionName", "MSP_EpmProjectCommit", null);
			break;
		case "ODATA_RESOURCE_PlannerStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "PlannerStartDate", "MSP_EpmProjectCommit", null);
			break;
		case "ODATA_RESOURCE_ProjectActualCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualCost", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectActualDuration":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualDuration", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectActualFinishDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualFinishDate", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectActualOvertimeCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualOvertimeCost", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectActualOvertimeWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualOvertimeWork", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectActualRegularCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectActualRegularCost", "ProjectActualRegularCost", "{0} - {1}", BuildColumnReference("TaskActualCost", "MSP_EpmTask", null), BuildColumnReference("TaskActualOvertimeCost", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_ProjectActualRegularWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectActualRegularWork", "ProjectActualRegularWork", "{0} - {1}", BuildColumnReference("TaskActualWork", "MSP_EpmTask", null), BuildColumnReference("TaskActualOvertimeWork", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_ProjectActualStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualStartDate", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectActualWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualWork", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectACWP":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskACWP", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectAuthorName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectAuthorName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectBCWP":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBCWP", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectBCWS":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBCWS", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectBudgetCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBudgetCost", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectBudgetWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBudgetWork", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectCalculationsAreStale":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectCalculationsAreStale", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectCalendarDuration":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectCalendarDuration", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectCategoryName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectCategoryName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectCompanyName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectCompanyName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskCost", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectCostVariance":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskCostVariance", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectCPI":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskCPI", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectCreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectCreatedDate", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectCurrency":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectCurrency", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectCV":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskCV", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectCVP":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectCVP", "ProjectCVP", "CASE {0} WHEN 0 THEN 0 ELSE {1}/{0} END", BuildColumnReference("TaskBCWP", "MSP_EpmTask", null), BuildColumnReference("TaskCV", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_ProjectDescription":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectDescription", "ProjectDescription", "CAST({0} AS NVARCHAR(MAX))", BuildColumnReference("ProjectDescription", "MSP_EpmProject", null));
			break;
		case "ODATA_RESOURCE_ProjectDuration":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskDuration", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectDurationVariance":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskDurationVariance", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectEAC":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskEAC", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectEarlyFinish":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskEarlyFinish", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectEarlyStart":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskEarlyStart", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectEarnedValueIsStale":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectEarnedValueIsStale", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectEnterpriseFeatures":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectEnterpriseFeatures", "ProjectVisibilityMode", "CONVERT(BIT, CASE {0} WHEN 0 THEN 1 ELSE 0 END)", BuildColumnReference("ProjectVisibilityMode", "MSP_EpmProject", null));
			break;
		case "ODATA_RESOURCE_ProjectFinishDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectFinishDate", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectFinishVariance":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskFinishVariance", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectFixedCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskFixedCost", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectIdentifier":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectIdentifier", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectKeywords":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectKeywords", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectLateFinish":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskLateFinish", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectLateStart":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskLateStart", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectLastPublishedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectLastPublishedDate", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectManagerName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectManagerName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectModifiedDate", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectOvertimeCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskOvertimeCost", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectOvertimeWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskOvertimeWork", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectOwnerId":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectOwnerResourceUID", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectOwnerName":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceName", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ProjectPercentCompleted":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskPercentCompleted", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectPercentWorkCompleted":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskPercentWorkCompleted", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectRegularCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectRegularCost", "ProjectRegularCost", "{0} - {1}", BuildColumnReference("TaskCost", "MSP_EpmTask", null), BuildColumnReference("TaskOvertimeCost", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_ProjectRegularWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectRegularWork", "ProjectRegularWork", "{0} - {1}", BuildColumnReference("TaskWork", "MSP_EpmTask", null), BuildColumnReference("TaskOvertimeWork", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_ProjectRemainingCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectRemainingCost", "ProjectRemainingCost", "{0} - {1}", BuildColumnReference("TaskCost", "MSP_EpmTask", null), BuildColumnReference("TaskActualCost", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_ProjectRemainingDuration":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectRemainingDuration", "ProjectRemainingDuration", "{0} - {1}", BuildColumnReference("TaskDuration", "MSP_EpmTask", null), BuildColumnReference("TaskActualDuration", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_ProjectRemainingOvertimeCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectRemainingOvertimeCost", "ProjectRemainingOvertimeCost", "{0} - {1}", BuildColumnReference("TaskOvertimeCost", "MSP_EpmTask", null), BuildColumnReference("TaskActualOvertimeCost", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_ProjectRemainingOvertimeWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectRemainingOvertimeWork", "ProjectRemainingOvertimeWork", "{0} - {1}", BuildColumnReference("TaskOvertimeWork", "MSP_EpmTask", null), BuildColumnReference("TaskActualOvertimeWork", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_ProjectRemainingRegularCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectRemainingRegularCost", "ProjectRemainingRegularCost", "({0} - {1}) - ({2} - {3})", BuildColumnReference("TaskCost", "MSP_EpmTask", null), BuildColumnReference("TaskOvertimeCost", "MSP_EpmTask", null), BuildColumnReference("TaskActualCost", "MSP_EpmTask", null), BuildColumnReference("TaskActualOvertimeCost", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_ProjectRemainingRegularWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectRemainingRegularWork", "ProjectRemainingRegularWork", "({0} - {1}) - ({2} - {3})", BuildColumnReference("TaskWork", "MSP_EpmTask", null), BuildColumnReference("TaskOvertimeWork", "MSP_EpmTask", null), BuildColumnReference("TaskActualWork", "MSP_EpmTask", null), BuildColumnReference("TaskActualOvertimeWork", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_ProjectRemainingWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectRemainingWork", "ProjectRemainingWork", "{0} - {1}", BuildColumnReference("TaskWork", "MSP_EpmTask", null), BuildColumnReference("TaskActualWork", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_ProjectResourcePlanWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskResourcePlanWork", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectSPI":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskSPI", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectStartDate", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectStartVariance":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskStartVariance", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectStatusDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectStatusDate", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectSubject":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectSubject", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectSV":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskSV", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectSVP":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectSVP", "TaskSVP", "CASE {0} WHEN 0 THEN 0 ELSE {1}/{0} END", BuildColumnReference("TaskBCWS", "MSP_EpmTask", null), BuildColumnReference("TaskSV", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_ProjectTCPI":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskTCPI", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectTimephased":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_ProjectTimephased", "TimePhased", "(CASE {0} WHEN 0 THEN 'Disabled' WHEN 1 THEN 'Daily' WHEN 2 THEN 'Weekly' WHEN 3 THEN 'Monthly' WHEN 4 THEN 'By Fiscal Period' ELSE NULL END)", BuildColumnReference("TimePhased", "MSP_ProjectTimephasedRollupInfo_ODATAView", null));
			break;
		case "ODATA_RESOURCE_ProjectTitle":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectTitle", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectType":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectType", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectVAC":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskVAC", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskWork", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ProjectWorkspaceInternalUrl":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectWorkspaceInternalHRef", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProjectWorkVariance":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskWorkVariance", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ResourcePlanUtilizationDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourcePlanUtilizationDate", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ResourcePlanUtilizationType":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourcePlanUtilizationType", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_WorkflowCreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "WorkflowCreated", "MSP_EpmWorkflowInstance_UserView", null);
			break;
		case "ODATA_RESOURCE_WorkflowError":
			sqlColumnRef = AddPropertyReference(propertyName, "WorkflowError", "MSP_EpmWorkflowInstance_UserView", null);
			break;
		case "ODATA_RESOURCE_WorkflowErrorResponseCode":
			sqlColumnRef = AddPropertyReference(propertyName, "WorkflowErrorResponseCode", "MSP_EpmWorkflowInstance_UserView", null);
			break;
		case "ODATA_RESOURCE_WorkflowInstanceId":
			sqlColumnRef = AddPropertyReference(propertyName, "WorkflowInstanceId", "MSP_EpmWorkflowInstance_UserView", null);
			break;
		case "ODATA_RESOURCE_WorkflowOwnerId":
			sqlColumnRef = AddPropertyReference(propertyName, "WorkflowOwner", "MSP_EpmWorkflowInstance_UserView", null);
			break;
		case "ODATA_RESOURCE_WorkflowOwnerName":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceName", "MSP_EpmResource", "WFOwner");
			break;
		default:
			sqlColumnRef = null;
			return false;
		}
		return true;
	}

	public override void ExecuteForEachProperty(Action<string, SqlColumnReferenceBase> methodToExecuteForEachProperty)
	{
		IOdataResourceManager instance = OdataResourceManager.Instance;
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EnterpriseProjectTypeDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EnterpriseProjectTypeId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EnterpriseProjectTypeIsDefault", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EnterpriseProjectTypeName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_OptimizerCommitDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_OptimizerDecisionAliasLookupTableId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_OptimizerDecisionAliasLookupTableValueId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_OptimizerDecisionID", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_OptimizerDecisionName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_OptimizerSolutionName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ParentProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PlannerCommitDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PlannerDecisionAliasLookupTableId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PlannerDecisionAliasLookupTableValueId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PlannerDecisionID", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PlannerDecisionName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PlannerEndDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PlannerSolutionName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PlannerStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectActualCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectActualDuration", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectActualFinishDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectActualOvertimeCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectActualOvertimeWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectActualRegularCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectActualRegularWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectActualStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectActualWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectACWP", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectAuthorName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBCWP", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBCWS", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBudgetCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBudgetWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectCalculationsAreStale", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectCalendarDuration", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectCategoryName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectCompanyName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectCostVariance", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectCPI", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectCreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectCurrency", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectCV", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectCVP", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectDuration", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectDurationVariance", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectEAC", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectEarlyFinish", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectEarlyStart", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectEarnedValueIsStale", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectEnterpriseFeatures", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectFinishDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectFinishVariance", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectFixedCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectIdentifier", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectKeywords", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectLateFinish", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectLateStart", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectLastPublishedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectManagerName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectOvertimeCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectOvertimeWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectOwnerId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectOwnerName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectPercentCompleted", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectPercentWorkCompleted", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectRegularCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectRegularWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectRemainingCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectRemainingDuration", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectRemainingOvertimeCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectRemainingOvertimeWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectRemainingRegularCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectRemainingRegularWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectRemainingWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectResourcePlanWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectSPI", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectStartVariance", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectStatusDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectSubject", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectSV", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectSVP", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectTCPI", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectTimephased", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectTitle", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectType", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectVAC", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectWorkspaceInternalUrl", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectWorkVariance", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourcePlanUtilizationDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourcePlanUtilizationType", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_WorkflowCreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_WorkflowError", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_WorkflowErrorResponseCode", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_WorkflowInstanceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_WorkflowOwnerId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_WorkflowOwnerName", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		if (!context.CustomFieldDataFactory.TryGetCustomFieldData(new Guid("cecfe271-6660-4abe-97ed-208d3c71fc18"), out var customFieldData))
		{
			return null;
		}
		return customFieldData;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectId", "MSP_ProjectTimephasedRollupInfo_ODATAView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_ProjectTimephasedRollupInfo_ODATAView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_ProjectTimephasedRollupInfo_ODATAView", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("EnterpriseProjectTypeUID", "MSP_EpmProject", null), BuildColumnReference("EnterpriseProjectTypeUID", "MSP_EpmEnterpriseProjectType", null));
		sqlJoinReference = BuildJoin("MSP_EpmEnterpriseProjectType", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmEnterpriseProjectType", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_EpmProjectCommit", null));
		sqlJoinReference = BuildJoin("MSP_EpmProjectCommit", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmProjectCommit", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectOwnerResourceUID", "MSP_EpmProject", null), BuildColumnReference("ResourceUID", "MSP_EpmResource", null));
		sqlJoinReference = BuildJoin("MSP_EpmResource", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmResource", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ChildProjectUID", "MSP_EpmInternalProjectHierarchies", null));
		sqlJoinReference = BuildJoin("MSP_EpmInternalProjectHierarchies", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmInternalProjectHierarchies", sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}=1", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_EpmTask", null), BuildColumnReference("TaskIsProjectSummary", "MSP_EpmTask", null));
		sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmTask", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectId", "MSP_EpmWorkflowInstance_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmWorkflowInstance_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmWorkflowInstance_UserView", sqlJoinReference);
		instance.TryGetJoinsPath("MSP_EpmProjectCommit", out var joinsPath);
		foreach (SqlJoinReference item in joinsPath)
		{
			instance.AppendJoinToPath("MSP_EpmOptimizerDecisionType", item);
		}
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("OptimizerDecisionID", "MSP_EpmProjectCommit", null), BuildColumnReference("OptimizerDecisionID", "MSP_EpmOptimizerDecisionType", null));
		sqlJoinReference = BuildJoin("MSP_EpmOptimizerDecisionType", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmOptimizerDecisionType", sqlJoinReference);
		instance.TryGetJoinsPath("MSP_EpmProjectCommit", out joinsPath);
		foreach (SqlJoinReference item2 in joinsPath)
		{
			instance.AppendJoinToPath("MSP_EpmPlannerDecisionType", item2);
		}
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("PlannerDecisionID", "MSP_EpmProjectCommit", null), BuildColumnReference("PlannerDecisionID", "MSP_EpmPlannerDecisionType", null));
		sqlJoinReference = BuildJoin("MSP_EpmPlannerDecisionType", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmPlannerDecisionType", sqlJoinReference);
		instance.TryGetJoinsPath("MSP_EpmProjectCommit", out joinsPath);
		foreach (SqlJoinReference item3 in joinsPath)
		{
			instance.AppendJoinToPath("OptimizerLTAlias", item3);
		}
		onClause = BuildOnClause("{0}={1} AND {2}={3}", BuildColumnReference("OptimizerDecisionAliasLookupTableUID", "MSP_EpmProjectCommit", null), BuildColumnReference("LookupTableUID", "MSP_EpmLookupTable", "OptimizerLTAlias"), BuildColumnReference("OptimizerDecisionAliasMemberUID", "MSP_EpmProjectCommit", null), BuildColumnReference("MemberUID", "MSP_EpmLookupTable", "OptimizerLTAlias"));
		sqlJoinReference = BuildJoin("OptimizerLTAlias", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("OptimizerLTAlias", sqlJoinReference);
		instance.TryGetJoinsPath("MSP_EpmProjectCommit", out joinsPath);
		foreach (SqlJoinReference item4 in joinsPath)
		{
			instance.AppendJoinToPath("PlannerLTAlias", item4);
		}
		onClause = BuildOnClause("{0}={1} AND {2}={3}", BuildColumnReference("PlannerDecisionAliasLookupTableUID", "MSP_EpmProjectCommit", null), BuildColumnReference("LookupTableUID", "MSP_EpmLookupTable", "PlannerLTAlias"), BuildColumnReference("PlannerDecisionAliasMemberUID", "MSP_EpmProjectCommit", null), BuildColumnReference("MemberUID", "MSP_EpmLookupTable", "PlannerLTAlias"));
		sqlJoinReference = BuildJoin("PlannerLTAlias", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("PlannerLTAlias", sqlJoinReference);
		instance.TryGetJoinsPath("MSP_EpmWorkflowInstance_UserView", out joinsPath);
		foreach (SqlJoinReference item5 in joinsPath)
		{
			instance.AppendJoinToPath("WFOwner", item5);
		}
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("WorkflowOwner", "MSP_EpmWorkflowInstance_UserView", null), BuildColumnReference("ResourceUID", "MSP_EpmResource", "WFOwner"));
		sqlJoinReference = BuildJoin("WFOwner", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("WFOwner", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaseline", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_AssignmentBaselines", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmAssignment", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Assignments", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_WssDeliverable", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Deliverables", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}=14", BuildColumnReference("ListItemUID", "MSP_WssListItemAssociation", null), BuildColumnReference("DeliverableUniqueID", "MSP_WssDeliverable", null), BuildColumnReference("RelationshipTypeID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssListItemAssociation", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Dependencies", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("RelatedProjectUID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Dependencies", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_WssIssue", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Issues", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_WssRisk", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Risks", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectId", "MSP_EpmProjectWorkflowStatusInformation_UserView", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_StagesInfo", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmTask", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Tasks", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
