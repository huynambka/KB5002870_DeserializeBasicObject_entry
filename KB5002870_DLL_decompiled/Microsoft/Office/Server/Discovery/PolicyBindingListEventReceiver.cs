using System;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Discovery;

internal sealed class PolicyBindingListEventReceiver : ListEventReceiverBase
{
	internal override Guid GetListId(SPPolicyStore spPolicyStore)
	{
		return spPolicyStore.PolicyBindingsList.ID;
	}

	internal override PolicyScenario GetObjectScenario(SPPolicyStore spPolicyStore, SPListItem listItem)
	{
		PolicyBindingConfig policyBindingConfig = LoadPolicyConfigObject(spPolicyStore, listItem) as PolicyBindingConfig;
		PolicyDefinitionConfig policyDefinition = spPolicyStore.GetPolicyDefinition(policyBindingConfig.PolicyDefinitionConfigId);
		return policyDefinition.Scenario;
	}

	internal override PolicyConfigBase LoadPolicyConfigObject(SPPolicyStore spPolicyStore, SPListItem listItem)
	{
		return spPolicyStore.GetPolicyBinding(SPComplianceUtility.GetGuidFromListItem(listItem[IPFieldIds.PolicyBindingId]));
	}
}
