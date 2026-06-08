using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingSettingsFactory
{
	private delegate QueryThrottlingSetting CreateSettingDelegate(ThrottlingGateType gateType);

	private Dictionary<ThrottlingGateType, CreateSettingDelegate> m_createSettingDelegates;

	internal QueryThrottlingComponent ThrottlingComponent { get; private set; }

	internal QueryThrottlingSettingsFactory(QueryThrottlingComponent component)
	{
		ThrottlingComponent = component;
		m_createSettingDelegates = new Dictionary<ThrottlingGateType, CreateSettingDelegate>
		{
			{
				ThrottlingGateType.Latency,
				CreateLatencySetting
			},
			{
				ThrottlingGateType.CpuQueryProcessing,
				CreateCpuMachineHealthSetting
			},
			{
				ThrottlingGateType.CpuIndex,
				CreateCpuMachineHealthSetting
			},
			{
				ThrottlingGateType.Load,
				CreateMaxConcurrentQueriesSetting
			}
		};
	}

	internal QueryThrottlingSetting CreateSetting(ThrottlingGateType gateType)
	{
		CreateSettingDelegate createSettingDelegate = m_createSettingDelegates[gateType];
		return createSettingDelegate(gateType);
	}

	private QueryThrottlingSetting CreateLatencySetting(ThrottlingGateType gateType)
	{
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		QueryThrottlingLatencyTrendSetting queryThrottlingLatencyTrendSetting = ThrottlingComponent.GetThrottlingSetting(gateType) as QueryThrottlingLatencyTrendSetting;
		HashSet<Guid> queryThrottlingLatencyTenants = ThrottlingComponent.ThrottlingCache.GetQueryThrottlingLatencyTenants();
		if (queryThrottlingLatencyTrendSetting == null)
		{
			flag = true;
		}
		else
		{
			IEnumerable<Guid> tenants = queryThrottlingLatencyTrendSetting.GetTenants();
			if (queryThrottlingLatencyTenants.Count() != tenants.Count())
			{
				flag = true;
			}
			else
			{
				foreach (Guid item in queryThrottlingLatencyTenants)
				{
					if (!tenants.Contains(item))
					{
						flag = true;
						break;
					}
					if (queryThrottlingLatencyTrendSetting.GetGoal(item) != ThrottlingComponent.ThrottlingCache.GetQueryThrottlingLatencyGoal(item))
					{
						flag = true;
						break;
					}
					foreach (QueryThrottlingTier value in Enum.GetValues(typeof(QueryThrottlingTier)))
					{
						int multiplier = queryThrottlingLatencyTrendSetting.GetMultiplier(item, value);
						int queryThrottlingLatencyMultiplier = ThrottlingComponent.ThrottlingCache.GetQueryThrottlingLatencyMultiplier(value, item);
						if (multiplier != queryThrottlingLatencyMultiplier)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
		}
		QueryThrottlingLatencyTrendSetting queryThrottlingLatencyTrendSetting2 = null;
		if (flag)
		{
			queryThrottlingLatencyTrendSetting2 = new QueryThrottlingLatencyTrendSetting(gateType);
			foreach (Guid item2 in queryThrottlingLatencyTenants)
			{
				queryThrottlingLatencyTrendSetting2.SetGoal(item2, ThrottlingComponent.ThrottlingCache.GetQueryThrottlingLatencyGoal(item2));
				foreach (QueryThrottlingTier value2 in Enum.GetValues(typeof(QueryThrottlingTier)))
				{
					int queryThrottlingLatencyMultiplier2 = ThrottlingComponent.ThrottlingCache.GetQueryThrottlingLatencyMultiplier(value2, item2);
					queryThrottlingLatencyTrendSetting2.SetMultiplier(item2, value2, queryThrottlingLatencyMultiplier2);
				}
			}
		}
		else if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439391u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Setting not changed, not updating {0}", gateType.ToString());
		}
		return queryThrottlingLatencyTrendSetting2;
	}

	private QueryThrottlingSetting CreateCpuMachineHealthSetting(ThrottlingGateType gateType)
	{
		bool flag = true;
		QueryThrottlingMachineHealthSetting result = null;
		if (ThrottlingComponent.GetThrottlingSetting(gateType) is QueryThrottlingMachineHealthSetting queryThrottlingMachineHealthSetting && queryThrottlingMachineHealthSetting.ThresholdValue == ThrottlingComponent.ThrottlingCache.GetCPUQueryThrottlingThreshold())
		{
			flag = false;
		}
		if (flag)
		{
			result = new QueryThrottlingMachineHealthSetting(gateType, ThrottlingComponent.ThrottlingCache.GetCPUQueryThrottlingThreshold());
		}
		else if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439392u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Setting not changed, not updating {0}", gateType.ToString());
		}
		return result;
	}

	private QueryThrottlingSetting CreateMaxConcurrentQueriesSetting(ThrottlingGateType gateType)
	{
		bool flag = true;
		QueryThrottlingLoadSetting result = null;
		IQueryThrottlingSetting throttlingSetting = ThrottlingComponent.GetThrottlingSetting(gateType);
		if (throttlingSetting != null && throttlingSetting is QueryThrottlingLoadSetting queryThrottlingLoadSetting && queryThrottlingLoadSetting.ThresholdValue == ThrottlingComponent.ThrottlingCache.GetLoadBasedQueryThrottlingThreshold())
		{
			flag = false;
		}
		if (flag)
		{
			result = new QueryThrottlingLoadSetting(gateType, ThrottlingComponent.ThrottlingCache.GetLoadBasedQueryThrottlingThreshold());
		}
		else if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439393u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Setting not changed, not updating {0}", gateType.ToString());
		}
		return result;
	}
}
