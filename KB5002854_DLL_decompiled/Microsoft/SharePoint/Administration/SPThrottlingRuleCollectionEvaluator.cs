using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPThrottlingRuleCollectionEvaluator : SPRequestManagementRuleEvaluator<SPThrottlingRule>
{
	public SPThrottlingRuleCollectionEvaluator(SPRequestManagementSettings settings)
		: base(settings)
	{
	}

	internal SPRoutingTargetCollection EvaluateThrottlingRules(HttpRequest request, SPRoutingTargetCollection targets)
	{
		bool isSQLThrottlingRequest = false;
		if (targets.Count == 0)
		{
			return targets;
		}
		SPRoutingTargetCollection sPRoutingTargetCollection = new SPRoutingTargetCollection();
		int num = int.MaxValue;
		using (new SPMonitoredScope("Throttling Evaluation"))
		{
			num = GetThreshold(request, ref isSQLThrottlingRequest);
		}
		ULS.SendTraceTag(2229786u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Lowest threshold after evaluating rules '{0}'", num);
		string usageLimitData = null;
		if (num == 0)
		{
			usageLimitData = ((!isSQLThrottlingRequest) ? "Type=\"RequestManagement\", Threshold=0" : "Type=\"RequestManagement_SQL\", Threshold=0");
		}
		else
		{
			foreach (SPRoutingMachineInfo target in targets)
			{
				SPRoutingMachineHealthData healthDataForMachine = m_Settings.RoutingMachineHealth.GetHealthDataForMachine(target);
				if (healthDataForMachine != null && healthDataForMachine.MachineHealth >= num)
				{
					usageLimitData = string.Format("Type=\"{0}\", Threshold=\"{1}\", Health=\"{2}\"", "RequestManagement", num, healthDataForMachine.MachineHealth);
					ULS.SendTraceTag(2229787u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Throttling machine '{0}' with health score '{1}' based on threshold value of '{2}'", target.Name, healthDataForMachine.MachineHealth, num);
				}
				else
				{
					sPRoutingTargetCollection.Ensure(target);
				}
			}
		}
		if (sPRoutingTargetCollection.Count == 0 && SPRequestUsageMonitoredScope.Local != null)
		{
			SPRequestUsageMonitoredScope.Local.UsageLimitData = usageLimitData;
		}
		return sPRoutingTargetCollection;
	}

	internal bool ShouldTrottleHelper(HttpRequest request, int healthScore)
	{
		bool isSQLThrottlingRequest = false;
		int threshold = GetThreshold(request, ref isSQLThrottlingRequest);
		return ShouldThrottle(threshold, healthScore, isSQLThrottlingRequest);
	}

	internal static bool ShouldThrottle(int lowestThreshold, int healthScore, bool isSQLThrottlingRequest)
	{
		string text = null;
		ULS.SendTraceTag(25262043u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Lowest threshold after evaluating rules '{0}'", lowestThreshold);
		if (lowestThreshold != 0)
		{
			if (healthScore >= lowestThreshold)
			{
				text = string.Format(CultureInfo.InvariantCulture, "Type=\"{0}\", Threshold=\"{1}\", Health=\"{2}\"", new object[3] { "RequestManagement", lowestThreshold, healthScore });
				ULS.SendTraceTag(25262044u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Current request matches the throttling rules, the lowestThreshold is {0}", lowestThreshold);
				SPRequestUsageMonitoredScope.Local.UsageLimitData = text;
				return true;
			}
			return false;
		}
		text = ((!isSQLThrottlingRequest) ? string.Format(CultureInfo.InvariantCulture, "Type=\"RequestManagement\", Threshold=\"0\", Health=\"{0}\"", new object[1] { healthScore }) : string.Format(CultureInfo.InvariantCulture, "Type=\"RequestManagement_SQL\", Threshold=\"0\", Health=\"{0}\"", new object[1] { healthScore }));
		SPRequestUsageMonitoredScope.Local.UsageLimitData = text;
		return true;
	}

	internal int GetThreshold(HttpRequest request, ref bool isSQLThrottlingRequest)
	{
		EnsureFreshData();
		int num = int.MaxValue;
		isSQLThrottlingRequest = false;
		foreach (int key in m_LookupHelpers.Keys)
		{
			ULS.SendTraceTag(1120195u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Evaluating rules for execution group '{0}'", key);
			if (m_LookupHelpers[key] is SPThrottlingRuleLookupHelper sPThrottlingRuleLookupHelper)
			{
				num = sPThrottlingRuleLookupHelper.GetThreshold(request);
				if (num != int.MaxValue)
				{
					ULS.SendTraceTag(1120196u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found matching rule in execution group '{0}'", key);
					break;
				}
			}
		}
		return num;
	}

	protected override SPRequestManagementRuleLookupHelper<SPThrottlingRule> CreateLookupHelper()
	{
		return new SPThrottlingRuleLookupHelper(m_Settings);
	}

	protected override SPRequestManagementRuleCollection<SPThrottlingRule> GetPersistedRules()
	{
		return m_Settings.ThrottlingRules;
	}

	protected override bool IsUpdateEnabled()
	{
		if (m_Settings.ThrottlingEnabled)
		{
			return m_Settings.IsRequestManagementServiceOnline();
		}
		return false;
	}
}
