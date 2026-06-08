using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Topology;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingSettingRuleVisitor
{
	private QueryThrottlingComponent ThrottlingComponent { get; set; }

	internal QueryThrottlingSettingRuleVisitor(QueryThrottlingComponent throttlingComponent)
	{
		ThrottlingComponent = throttlingComponent;
	}

	internal void Visit(QueryThrottlingLatencyTrendSetting setting)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected I4, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		List<IQueryThrottlingRule> list = new List<IQueryThrottlingRule>();
		foreach (Guid tenant in setting.GetTenants())
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1439394u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Reading QueryThrottlingLatencyTrendSetting for TenantId={0}", tenant.ToString());
			}
			int num = setting.GetGoal(tenant) * 1000;
			foreach (QueryThrottlingTier value in Enum.GetValues(typeof(QueryThrottlingTier)))
			{
				int multiplier = setting.GetMultiplier(tenant, value);
				int num2 = multiplier * num;
				int num3 = Enum.GetNames(typeof(QueryThrottlingTier)).Length - 1;
				for (int num4 = (int)value; num4 >= 0; num4--)
				{
					QueryThrottlingTier val2 = (QueryThrottlingTier)num4;
					QueryThrottlingTier val3 = (QueryThrottlingTier)num3;
					ULS.SendTraceTag(1439395u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "QueryThrottlingTrendSetting - Gate: {0}, InputTier={1}, Threshold={2} ThrottleTier={3}", setting.GateType.ToString(), ((object)val2).ToString(), num2, ((object)val3).ToString());
					QueryThrottlingRule queryThrottlingRule = new QueryThrottlingRule((tenant == QueryThrottlingConstants.GenericTenantId) ? new QueryThrottlingTrendCondition(val2, num2) : new QueryThrottlingTrendCondition(tenant, val2, num2), new QueryThrottlingAction(QueryThrottlingAction.ActionType.Same, QueryThrottlingAction.ActionType.Specified, Guid.Empty, val3));
					list.Add(queryThrottlingRule);
					ULS.SendTraceTag(1439424u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "Created throttling rule with Condition={0} Action={1}", queryThrottlingRule.Condition.ToString(), queryThrottlingRule.Action.ToString());
					num3--;
				}
			}
		}
		IQueryThrottlingGate throttlingGate = ThrottlingComponent.GetThrottlingGate(setting.GateType);
		((throttlingGate != null) ? (throttlingGate as QueryThrottlingTrendGate) : null)?.UpdateRules(list);
		ThrottlingComponent.UpdateThrottlingSetting(setting);
	}

	internal void Visit(QueryThrottlingMachineHealthSetting setting)
	{
		ULS.SendTraceTag(1439425u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "QueryThrottlingMachineHealthSetting - Gate: {0} Threshold:{1}", setting.GateType.ToString(), setting.ThresholdValue);
		QueryThrottlingRule queryThrottlingRule = new QueryThrottlingRule(new QueryThrottlingMachineHealthCondition(setting.ThresholdValue), new QueryThrottlingAction(QueryThrottlingAction.ActionType.All, QueryThrottlingAction.ActionType.Specified, Guid.Empty, (QueryThrottlingTier)2));
		IQueryThrottlingGate throttlingGate = ThrottlingComponent.GetThrottlingGate(setting.GateType);
		((throttlingGate != null) ? (throttlingGate as QueryThrottlingMachineHealthGate) : null)?.UpdateRules(new List<IQueryThrottlingRule> { queryThrottlingRule });
		ULS.SendTraceTag(1439426u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "Created throttling rule with Condition={0} Action={1}", queryThrottlingRule.Condition.ToString(), queryThrottlingRule.Action.ToString());
		ThrottlingComponent.UpdateThrottlingSetting(setting);
	}

	internal void Visit(QueryThrottlingLoadSetting setting)
	{
		ISearchTopology activeTopology = ThrottlingComponent.SearchApplication.ActiveTopology;
		IEnumerable<IndexComponent> source = activeTopology.GetComponents().OfType<IndexComponent>();
		int num = (from c in source
			group c by c.IndexPartitionOrdinal).FirstOrDefault().Count();
		int num2 = setting.ThresholdValue * num;
		ULS.SendTraceTag(1439427u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "QueryThrottlingLoadSetting Gate={0} Threshold={1} Number of index rows={2} Computed threshold={3}", setting.GateType.ToString(), setting.ThresholdValue, num, num2);
		QueryThrottlingRule queryThrottlingRule = new QueryThrottlingRule(new QueryThrottlingTrendCondition(num2), new QueryThrottlingAction(QueryThrottlingAction.ActionType.Same, QueryThrottlingAction.ActionType.All));
		ULS.SendTraceTag(1439428u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Medium, "Created throttling rule with Condition={0} Action={1}", queryThrottlingRule.Condition.ToString(), queryThrottlingRule.Action.ToString());
		IQueryThrottlingGate throttlingGate = ThrottlingComponent.GetThrottlingGate(setting.GateType);
		if (throttlingGate is QueryThrottlingTrendGate queryThrottlingTrendGate)
		{
			queryThrottlingTrendGate.UpdateRules(new List<IQueryThrottlingRule> { queryThrottlingRule });
		}
		ThrottlingComponent.UpdateThrottlingSetting(setting);
	}
}
