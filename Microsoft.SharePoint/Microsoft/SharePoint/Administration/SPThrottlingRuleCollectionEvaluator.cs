using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B1F RID: 2847
	internal class SPThrottlingRuleCollectionEvaluator : SPRequestManagementRuleEvaluator<SPThrottlingRule>
	{
		// Token: 0x06007A1F RID: 31263 RVA: 0x0038581F File Offset: 0x00383A1F
		public SPThrottlingRuleCollectionEvaluator(SPRequestManagementSettings settings)
			: base(settings)
		{
		}

		// Token: 0x06007A20 RID: 31264 RVA: 0x00385828 File Offset: 0x00383A28
		internal SPRoutingTargetCollection EvaluateThrottlingRules(HttpRequest request, SPRoutingTargetCollection targets)
		{
			bool flag = false;
			if (targets.Count == 0)
			{
				return targets;
			}
			SPRoutingTargetCollection sproutingTargetCollection = new SPRoutingTargetCollection();
			int num = int.MaxValue;
			using (new SPMonitoredScope("Throttling Evaluation"))
			{
				num = this.GetThreshold(request, ref flag);
			}
			ULS.SendTraceTag(2229786U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Lowest threshold after evaluating rules '{0}'", new object[] { num });
			string text = null;
			if (num != 0)
			{
				using (IEnumerator<SPRoutingMachineInfo> enumerator = targets.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPRoutingMachineInfo sproutingMachineInfo = enumerator.Current;
						SPRoutingMachineHealthData healthDataForMachine = this.m_Settings.RoutingMachineHealth.GetHealthDataForMachine(sproutingMachineInfo);
						if (healthDataForMachine != null && healthDataForMachine.MachineHealth >= num)
						{
							text = string.Format("Type=\"{0}\", Threshold=\"{1}\", Health=\"{2}\"", "RequestManagement", num, healthDataForMachine.MachineHealth);
							ULS.SendTraceTag(2229787U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Throttling machine '{0}' with health score '{1}' based on threshold value of '{2}'", new object[] { sproutingMachineInfo.Name, healthDataForMachine.MachineHealth, num });
						}
						else
						{
							sproutingTargetCollection.Ensure(sproutingMachineInfo);
						}
					}
					goto IL_0143;
				}
			}
			if (flag)
			{
				text = "Type=\"RequestManagement_SQL\", Threshold=0";
			}
			else
			{
				text = "Type=\"RequestManagement\", Threshold=0";
			}
			IL_0143:
			if (sproutingTargetCollection.Count == 0 && SPRequestUsageMonitoredScope.Local != null)
			{
				SPRequestUsageMonitoredScope.Local.UsageLimitData = text;
			}
			return sproutingTargetCollection;
		}

		// Token: 0x06007A21 RID: 31265 RVA: 0x003859B0 File Offset: 0x00383BB0
		internal bool ShouldTrottleHelper(HttpRequest request, int healthScore)
		{
			bool flag = false;
			int threshold = this.GetThreshold(request, ref flag);
			return SPThrottlingRuleCollectionEvaluator.ShouldThrottle(threshold, healthScore, flag);
		}

		// Token: 0x06007A22 RID: 31266 RVA: 0x003859D4 File Offset: 0x00383BD4
		internal static bool ShouldThrottle(int lowestThreshold, int healthScore, bool isSQLThrottlingRequest)
		{
			ULS.SendTraceTag(25262043U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Lowest threshold after evaluating rules '{0}'", new object[] { lowestThreshold });
			if (lowestThreshold == 0)
			{
				string text;
				if (isSQLThrottlingRequest)
				{
					text = string.Format(CultureInfo.InvariantCulture, "Type=\"RequestManagement_SQL\", Threshold=\"0\", Health=\"{0}\"", new object[] { healthScore });
				}
				else
				{
					text = string.Format(CultureInfo.InvariantCulture, "Type=\"RequestManagement\", Threshold=\"0\", Health=\"{0}\"", new object[] { healthScore });
				}
				SPRequestUsageMonitoredScope.Local.UsageLimitData = text;
				return true;
			}
			if (healthScore >= lowestThreshold)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Type=\"{0}\", Threshold=\"{1}\", Health=\"{2}\"", new object[] { "RequestManagement", lowestThreshold, healthScore });
				ULS.SendTraceTag(25262044U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Current request matches the throttling rules, the lowestThreshold is {0}", new object[] { lowestThreshold });
				SPRequestUsageMonitoredScope.Local.UsageLimitData = text;
				return true;
			}
			return false;
		}

		// Token: 0x06007A23 RID: 31267 RVA: 0x00385AD8 File Offset: 0x00383CD8
		internal int GetThreshold(HttpRequest request, ref bool isSQLThrottlingRequest)
		{
			base.EnsureFreshData();
			int num = int.MaxValue;
			isSQLThrottlingRequest = false;
			foreach (int num2 in this.m_LookupHelpers.Keys)
			{
				ULS.SendTraceTag(1120195U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Evaluating rules for execution group '{0}'", new object[] { num2 });
				SPThrottlingRuleLookupHelper spthrottlingRuleLookupHelper = this.m_LookupHelpers[num2] as SPThrottlingRuleLookupHelper;
				if (spthrottlingRuleLookupHelper != null)
				{
					num = spthrottlingRuleLookupHelper.GetThreshold(request);
					if (num != 2147483647)
					{
						ULS.SendTraceTag(1120196U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found matching rule in execution group '{0}'", new object[] { num2 });
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x06007A24 RID: 31268 RVA: 0x00385BC0 File Offset: 0x00383DC0
		protected override SPRequestManagementRuleLookupHelper<SPThrottlingRule> CreateLookupHelper()
		{
			return new SPThrottlingRuleLookupHelper(this.m_Settings);
		}

		// Token: 0x06007A25 RID: 31269 RVA: 0x00385BCD File Offset: 0x00383DCD
		protected override SPRequestManagementRuleCollection<SPThrottlingRule> GetPersistedRules()
		{
			return this.m_Settings.ThrottlingRules;
		}

		// Token: 0x06007A26 RID: 31270 RVA: 0x00385BDA File Offset: 0x00383DDA
		protected override bool IsUpdateEnabled()
		{
			return this.m_Settings.ThrottlingEnabled && this.m_Settings.IsRequestManagementServiceOnline();
		}
	}
}
