using System;
using System.Data.Services.Providers;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal abstract class EntityStorageInfo : EntityStorageInfoBase
{
	protected EntityStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context, ResourceType entityType)
	{
		OdataResourceManager instance = OdataResourceManager.Instance;
		return instance.GetResourceIdForString(entityType.Name, context.LanguageCulture) switch
		{
			"ODATA_RESOURCE_Project" => ODATA_RESOURCE_ProjectStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_ProjectBaseline" => ODATA_RESOURCE_ProjectBaselineStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_AssignmentBaseline" => ODATA_RESOURCE_AssignmentBaselineStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_AssignmentBaselineTimephasedData" => ODATA_RESOURCE_AssignmentBaselineTimephasedDataStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_AssignmentTimephasedData" => ODATA_RESOURCE_AssignmentTimephasedDataStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_Deliverable" => ODATA_RESOURCE_DeliverableStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_Issue" => ODATA_RESOURCE_IssueStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_IssueTaskAssociation" => ODATA_RESOURCE_IssueTaskAssociationStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_RiskTaskAssociation" => ODATA_RESOURCE_RiskTaskAssociationStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_ProjectWorkflowStageData" => ODATA_RESOURCE_ProjectWorkflowStageDataStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_ResourceTimephasedData" => ODATA_RESOURCE_ResourceTimephasedDataStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_Risk" => ODATA_RESOURCE_RiskStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_TaskBaseline" => ODATA_RESOURCE_TaskBaselineStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_TaskBaselineTimephasedData" => ODATA_RESOURCE_TaskBaselineTimephasedDataStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_TaskTimephasedData" => ODATA_RESOURCE_TaskTimephasedDataStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_FiscalPeriod" => ODATA_RESOURCE_FiscalPeriodStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_Time" => ODATA_RESOURCE_TimeStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_TimesheetLine" => ODATA_RESOURCE_TimesheetLineStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_TimesheetLineActualData" => ODATA_RESOURCE_TimesheetLineActualDataStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_Assignment" => ODATA_RESOURCE_AssignmentStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_Resource" => ODATA_RESOURCE_ResourceStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_Timesheet" => ODATA_RESOURCE_TimesheetStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_TimesheetClass" => ODATA_RESOURCE_TimesheetClassStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_TimesheetPeriod" => ODATA_RESOURCE_TimesheetPeriodStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_Task" => ODATA_RESOURCE_TaskStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_BusinessDriver" => ODATA_RESOURCE_BusinessDriverStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_BusinessDriverDepartment" => ODATA_RESOURCE_BusinessDriverDepartmentStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_Prioritization" => ODATA_RESOURCE_PrioritizationStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_PrioritizationDriver" => ODATA_RESOURCE_PrioritizationDriverStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_PrioritizationDriverRelation" => ODATA_RESOURCE_PrioritizationDriverRelationStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_PortfolioAnalysis" => ODATA_RESOURCE_PortfolioAnalysisStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_PortfolioAnalysisProject" => ODATA_RESOURCE_PortfolioAnalysisProjectStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_CostConstraintScenario" => ODATA_RESOURCE_CostConstraintScenarioStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_ResourceConstraintScenario" => ODATA_RESOURCE_ResourceConstraintScenarioStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_CostScenarioProject" => ODATA_RESOURCE_CostScenarioProjectStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_ResourceScenarioProject" => ODATA_RESOURCE_ResourceScenarioProjectStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_Engagement" => ODATA_RESOURCE_EngagementStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_EngagementTimephasedData" => ODATA_RESOURCE_EngagementTimephasedDataStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_EngagementComment" => ODATA_RESOURCE_EngagementCommentStorageInfo.GetInstance(context), 
			"ODATA_RESOURCE_ResourceDemandTimephasedData" => ODATA_RESOURCE_ResourceDemandTimephasedDataStorageInfo.GetInstance(context), 
			_ => throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unexpected entity type: {0}", new object[1] { entityType.FullName })), 
		};
	}
}
