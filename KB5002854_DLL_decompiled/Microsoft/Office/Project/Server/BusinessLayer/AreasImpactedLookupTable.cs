using System.Globalization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class AreasImpactedLookupTable : LookupTableDefinition
{
	public AreasImpactedLookupTable(CultureInfo currentCulture)
		: base(currentCulture, Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.LookupTables.AreasImpactedLTUid, "WORKFLOW_SAMPLE_WORKFLOW_CF_LT_AREAS_IMPACTED_NAME", new LookupTableItem(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.LookupTables.AreasImpactedFinanceLTValueUid, "WORKFLOW_SAMPLE_WORKFLOW_CF_LT_AREAS_IMPACTED_FINANCE_NAME"), new LookupTableItem(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.LookupTables.AreasImpactedHRLTValueUid, "WORKFLOW_SAMPLE_WORKFLOW_CF_LT_AREAS_IMPACTED_HR_NAME"), new LookupTableItem(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.LookupTables.AreasImpactedMarketingLTValueUid, "WORKFLOW_SAMPLE_WORKFLOW_CF_LT_AREAS_IMPACTED_MARKETING_NAME"), new LookupTableItem(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.LookupTables.AreasImpactedProductDevelopmentLTValueUid, "WORKFLOW_SAMPLE_WORKFLOW_CF_LT_AREAS_IMPACTED_PRODUCT_DEVELOPMENT_NAME"), new LookupTableItem(Microsoft.Office.Project.Server.Library.Workflow.SampleWorkflow.LookupTables.AreasImpactedSalesLTValueUid, "WORKFLOW_SAMPLE_WORKFLOW_CF_LT_AREAS_IMPACTED_SALES_NAME"))
	{
	}
}
