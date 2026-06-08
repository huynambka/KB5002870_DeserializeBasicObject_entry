using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.SharePoint;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

internal sealed class SPBindingEvaluator : BindingEvaluatorBase
{
	public SPBindingEvaluator(PolicyConfigProvider crudMgr, PolicyScenario scenario)
		: base(crudMgr, scenario)
	{
	}

	protected internal override bool Evaluate(BindingEvaluationContext context, PolicyBindingConfig binding)
	{
		BindingMetadata scope = binding.Scope;
		SPListItemComplianceItem sPListItemComplianceItem = context.SourceItem as SPListItemComplianceItem;
		switch (scope.Type)
		{
		case PolicyBindingTypes.IndividualResource:
		{
			SPContainerId sPContainerId = SPContainerId.Create(scope.ImmutableIdentity);
			if (sPContainerId.ContainerType != SPContainerType.Site)
			{
				context.TraceAndLogInformation("container type is not supported: {0}", sPContainerId.ContainerType);
				return false;
			}
			return sPListItemComplianceItem.ListItem.Web.Site.ID == sPContainerId.SiteId;
		}
		case PolicyBindingTypes.Tenant:
			if (!SPGlobal.IsSPO)
			{
				return true;
			}
			return sPListItemComplianceItem.WorkloadIdentifier == SPComplianceUtility.LogicalWorkloadSearchValueMapping[scope.Workload];
		default:
			context.TraceAndLogInformation("binding type is not supported: {0}", scope.Type);
			return false;
		}
	}
}
