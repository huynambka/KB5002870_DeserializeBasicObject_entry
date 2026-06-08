using System;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Discovery;

internal sealed class PolicyDefinitionListEventReceiver : ListEventReceiverBase
{
	internal override Guid GetListId(SPPolicyStore spPolicyStore)
	{
		return spPolicyStore.PolicyDefinitionsList.ID;
	}

	internal override PolicyScenario GetObjectScenario(SPPolicyStore spPolicyStore, SPListItem listItem)
	{
		return SPComplianceUtility.GetEnumValueFromListItem<PolicyScenario>(listItem[IPFieldIds.Scenario]);
	}

	internal override PolicyConfigBase LoadPolicyConfigObject(SPPolicyStore spPolicyStore, SPListItem listItem)
	{
		return spPolicyStore.GetPolicyDefinition(SPComplianceUtility.GetGuidFromListItem(listItem[IPFieldIds.PolicyDefinitionId]));
	}
}
