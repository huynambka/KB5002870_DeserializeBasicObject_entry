using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.ExpressLane;

public class SPDLPExpressLaneTask : ExpressLaneTask
{
	private List<SPListItemComplianceItem> complianceItems;

	internal List<SPListItemComplianceItem> ComplianceItems
	{
		get
		{
			if (complianceItems == null)
			{
				complianceItems = new List<SPListItemComplianceItem>();
			}
			return complianceItems;
		}
	}

	public SPDLPExpressLaneTask(SPContentDatabase contentDatabase, Guid tenantId, List<SPListItemComplianceItem> complianceItems)
		: base(contentDatabase)
	{
		base.TenantId = tenantId;
		this.complianceItems = complianceItems;
	}

	public override void Execute()
	{
		IList<PolicyConfigurationEntry> policyConfiguration = ExpressLaneUtil.LoadPolicyConfigurations(base.TenantId.ToString(), base.ContentDatabase);
		ExpressLaneUtil.EvaluateItems(base.TenantId.ToString(), policyConfiguration, ComplianceItems, PolicyApplicationMode.ExecuteAction, base.CorrelationId.ToString("D"));
		ExpressLaneUtil.EvaluateItems(base.TenantId.ToString(), policyConfiguration, ComplianceItems, PolicyApplicationMode.UnExecuteAction, base.CorrelationId.ToString("D"));
	}
}
