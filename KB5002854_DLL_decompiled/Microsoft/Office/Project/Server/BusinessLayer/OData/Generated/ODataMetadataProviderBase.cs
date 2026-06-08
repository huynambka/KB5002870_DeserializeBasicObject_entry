using System.Data.Services.Providers;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODataMetadataProviderBase
{
	internal readonly IODataContext context;

	protected static readonly BijectiveMap<string, string> entitySetEntityTypeMapping = new BijectiveMap<string, string>
	{
		{ "ODATA_RESOURCE_Projects", "ODATA_RESOURCE_Project" },
		{ "ODATA_RESOURCE_ProjectBaselines", "ODATA_RESOURCE_ProjectBaseline" },
		{ "ODATA_RESOURCE_AssignmentBaselines", "ODATA_RESOURCE_AssignmentBaseline" },
		{ "ODATA_RESOURCE_AssignmentBaselineTimephasedDataSet", "ODATA_RESOURCE_AssignmentBaselineTimephasedData" },
		{ "ODATA_RESOURCE_AssignmentTimephasedDataSet", "ODATA_RESOURCE_AssignmentTimephasedData" },
		{ "ODATA_RESOURCE_Deliverables", "ODATA_RESOURCE_Deliverable" },
		{ "ODATA_RESOURCE_Issues", "ODATA_RESOURCE_Issue" },
		{ "ODATA_RESOURCE_IssueTaskAssociations", "ODATA_RESOURCE_IssueTaskAssociation" },
		{ "ODATA_RESOURCE_RiskTaskAssociations", "ODATA_RESOURCE_RiskTaskAssociation" },
		{ "ODATA_RESOURCE_ProjectWorkflowStageDataSet", "ODATA_RESOURCE_ProjectWorkflowStageData" },
		{ "ODATA_RESOURCE_ResourceTimephasedDataSet", "ODATA_RESOURCE_ResourceTimephasedData" },
		{ "ODATA_RESOURCE_Risks", "ODATA_RESOURCE_Risk" },
		{ "ODATA_RESOURCE_TaskBaselines", "ODATA_RESOURCE_TaskBaseline" },
		{ "ODATA_RESOURCE_TaskBaselineTimephasedDataSet", "ODATA_RESOURCE_TaskBaselineTimephasedData" },
		{ "ODATA_RESOURCE_TaskTimephasedDataSet", "ODATA_RESOURCE_TaskTimephasedData" },
		{ "ODATA_RESOURCE_FiscalPeriods", "ODATA_RESOURCE_FiscalPeriod" },
		{ "ODATA_RESOURCE_TimeSet", "ODATA_RESOURCE_Time" },
		{ "ODATA_RESOURCE_TimesheetLines", "ODATA_RESOURCE_TimesheetLine" },
		{ "ODATA_RESOURCE_TimesheetLineActualDataSet", "ODATA_RESOURCE_TimesheetLineActualData" },
		{ "ODATA_RESOURCE_Assignments", "ODATA_RESOURCE_Assignment" },
		{ "ODATA_RESOURCE_Resources", "ODATA_RESOURCE_Resource" },
		{ "ODATA_RESOURCE_Timesheets", "ODATA_RESOURCE_Timesheet" },
		{ "ODATA_RESOURCE_TimesheetClasses", "ODATA_RESOURCE_TimesheetClass" },
		{ "ODATA_RESOURCE_TimesheetPeriods", "ODATA_RESOURCE_TimesheetPeriod" },
		{ "ODATA_RESOURCE_Tasks", "ODATA_RESOURCE_Task" },
		{ "ODATA_RESOURCE_BusinessDrivers", "ODATA_RESOURCE_BusinessDriver" },
		{ "ODATA_RESOURCE_BusinessDriverDepartments", "ODATA_RESOURCE_BusinessDriverDepartment" },
		{ "ODATA_RESOURCE_Prioritizations", "ODATA_RESOURCE_Prioritization" },
		{ "ODATA_RESOURCE_PrioritizationDrivers", "ODATA_RESOURCE_PrioritizationDriver" },
		{ "ODATA_RESOURCE_PrioritizationDriverRelations", "ODATA_RESOURCE_PrioritizationDriverRelation" },
		{ "ODATA_RESOURCE_PortfolioAnalyses", "ODATA_RESOURCE_PortfolioAnalysis" },
		{ "ODATA_RESOURCE_PortfolioAnalysisProjects", "ODATA_RESOURCE_PortfolioAnalysisProject" },
		{ "ODATA_RESOURCE_CostConstraintScenarios", "ODATA_RESOURCE_CostConstraintScenario" },
		{ "ODATA_RESOURCE_ResourceConstraintScenarios", "ODATA_RESOURCE_ResourceConstraintScenario" },
		{ "ODATA_RESOURCE_CostScenarioProjects", "ODATA_RESOURCE_CostScenarioProject" },
		{ "ODATA_RESOURCE_ResourceScenarioProjects", "ODATA_RESOURCE_ResourceScenarioProject" },
		{ "ODATA_RESOURCE_Engagements", "ODATA_RESOURCE_Engagement" },
		{ "ODATA_RESOURCE_EngagementTimephasedDataSet", "ODATA_RESOURCE_EngagementTimephasedData" },
		{ "ODATA_RESOURCE_EngagementComments", "ODATA_RESOURCE_EngagementComment" },
		{ "ODATA_RESOURCE_ResourceDemandTimephasedDataSet", "ODATA_RESOURCE_ResourceDemandTimephasedData" }
	};

	protected ODataMetadataProviderBase(IODataContext context)
	{
		this.context = context;
	}

	protected bool TryResolveResourceTypeGenerated(string entityName, IDataServiceMetadataProvider provider, out ResourceType entityType)
	{
		entityType = null;
		IOdataResourceManager instance = OdataResourceManager.Instance;
		switch (instance.GetResourceIdForString(entityName, context.LanguageCulture))
		{
		case "ODATA_RESOURCE_Project":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_ProjectEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_ProjectBaseline":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_ProjectBaselineEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_AssignmentBaseline":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_AssignmentBaselineEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineTimephasedData":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_AssignmentBaselineTimephasedDataEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_AssignmentTimephasedData":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_AssignmentTimephasedDataEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_Deliverable":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_DeliverableEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_Issue":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_IssueEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_IssueTaskAssociation":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_IssueTaskAssociationEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_RiskTaskAssociation":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_RiskTaskAssociationEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_ProjectWorkflowStageData":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_ProjectWorkflowStageDataEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_ResourceTimephasedData":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_ResourceTimephasedDataEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_Risk":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_RiskEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_TaskBaseline":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_TaskBaselineEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_TaskBaselineTimephasedData":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_TaskBaselineTimephasedDataEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_TaskTimephasedData":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_TaskTimephasedDataEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_FiscalPeriod":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_FiscalPeriodEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_Time":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_TimeEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_TimesheetLine":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_TimesheetLineEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_TimesheetLineActualData":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_TimesheetLineActualDataEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_Assignment":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_AssignmentEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_Resource":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_ResourceEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_Timesheet":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_TimesheetEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_TimesheetClass":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_TimesheetClassEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_TimesheetPeriod":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_TimesheetPeriodEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_Task":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_TaskEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_BusinessDriver":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_BusinessDriverEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_BusinessDriverDepartment":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_BusinessDriverDepartmentEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_Prioritization":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_PrioritizationEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_PrioritizationDriver":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_PrioritizationDriverEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_PrioritizationDriverRelation":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_PrioritizationDriverRelationEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_PortfolioAnalysis":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_PortfolioAnalysisEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_PortfolioAnalysisProject":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_PortfolioAnalysisProjectEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_CostConstraintScenario":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_CostConstraintScenarioEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_ResourceConstraintScenario":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_ResourceConstraintScenarioEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_CostScenarioProject":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_CostScenarioProjectEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_ResourceScenarioProject":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_ResourceScenarioProjectEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_Engagement":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_EngagementEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_EngagementTimephasedData":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_EngagementTimephasedDataEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_EngagementComment":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_EngagementCommentEntityType(provider, context, provider.ContainerName, entityName);
			break;
		case "ODATA_RESOURCE_ResourceDemandTimephasedData":
			entityType = (ResourceType)(object)new ODATA_RESOURCE_ResourceDemandTimephasedDataEntityType(provider, context, provider.ContainerName, entityName);
			break;
		default:
			return false;
		}
		entityType.SetReadOnly();
		return true;
	}
}
