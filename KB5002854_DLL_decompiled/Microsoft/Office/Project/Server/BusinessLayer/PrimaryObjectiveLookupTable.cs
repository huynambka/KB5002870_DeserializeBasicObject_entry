using System.Globalization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PrimaryObjectiveLookupTable : LookupTableDefinition
{
	public PrimaryObjectiveLookupTable(CultureInfo currentCulture)
		: base(currentCulture, Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.LookupTables.PrimaryObjectiveLTUid, "WORKFLOW_SAMPLE_WORKFLOW_CF_LT_PRIMARY_OBJECTIVE_NAME", new LookupTableItem(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.LookupTables.PrimaryObjectiveRegulatoryLTValueUid, "WORKFLOW_SAMPLE_WORKFLOW_CF_LT_PRIMARY_OBJECTIVE_REGULATORY_NAME"), new LookupTableItem(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.LookupTables.PrimaryObjectiveBusinessGrowthLTValueUid, "WORKFLOW_SAMPLE_WORKFLOW_CF_LT_PRIMARY_OBJECTIVE_BUSSINESS_GROWTH_NAME"), new LookupTableItem(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.LookupTables.PrimaryObjectiveInfrastructureLTValueUid, "WORKFLOW_SAMPLE_WORKFLOW_CF_LT_PRIMARY_OBJECTIVE_INFRASTRUCTURE_NAME"), new LookupTableItem(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.LookupTables.PrimaryObjectiveDevelopmentLTValueUid, "WORKFLOW_SAMPLE_WORKFLOW_CF_LT_PRIMARY_OBJECTIVE_DEVELOPMENT_NAME"), new LookupTableItem(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.LookupTables.PrimaryObjectiveEnhancementsLTValueUid, "WORKFLOW_SAMPLE_WORKFLOW_CF_LT_PRIMARY_OBJECTIVE_ENHANCEMENT_NAME"), new LookupTableItem(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.LookupTables.PrimaryObjectiveInternalEfficienciesLTValueUid, "WORKFLOW_SAMPLE_WORKFLOW_CF_LT_PRIMARY_OBJECTIVE_INTERNAL_EFFICIENCIES_NAME"), new LookupTableItem(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.LookupTables.PrimaryObjectiveOtherLTValueUid, "WORKFLOW_SAMPLE_WORKFLOW_CF_LT_PRIMARY_OBJECTIVE_OTHER_NAME"))
	{
	}
}
