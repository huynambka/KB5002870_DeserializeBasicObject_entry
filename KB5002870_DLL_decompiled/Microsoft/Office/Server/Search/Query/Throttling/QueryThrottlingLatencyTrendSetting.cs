using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingLatencyTrendSetting : QueryThrottlingSetting
{
	private class TenantSetting
	{
		private Dictionary<QueryThrottlingTier, int> m_tenantIdToMultiplierMap = new Dictionary<QueryThrottlingTier, int>();

		internal int BaseValueSeconds { get; private set; }

		internal TenantSetting()
		{
		}

		internal void SetGoal(int goal)
		{
			BaseValueSeconds = goal;
		}

		internal int GetGoal()
		{
			return BaseValueSeconds;
		}

		internal void SetMultiplier(QueryThrottlingTier tier, int multiplier)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			m_tenantIdToMultiplierMap[tier] = multiplier;
		}

		internal int GetMultiplier(QueryThrottlingTier tier)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			int value = -1;
			m_tenantIdToMultiplierMap.TryGetValue(tier, out value);
			return value;
		}
	}

	private Dictionary<Guid, TenantSetting> m_tenantSettingsMap = new Dictionary<Guid, TenantSetting>();

	internal QueryThrottlingLatencyTrendSetting(ThrottlingGateType gateType)
		: base(gateType)
	{
	}

	public override void Accept(QueryThrottlingSettingRuleVisitor visitor)
	{
		visitor.Visit(this);
	}

	internal IEnumerable<Guid> GetTenants()
	{
		return m_tenantSettingsMap.Keys;
	}

	internal void SetGoal(int goal)
	{
		SetGoal(QueryThrottlingConstants.GenericTenantId, goal);
	}

	internal void SetGoal(Guid tenantId, int goal)
	{
		TenantSetting value = null;
		if (!m_tenantSettingsMap.TryGetValue(tenantId, out value))
		{
			value = new TenantSetting();
			m_tenantSettingsMap[tenantId] = value;
		}
		value.SetGoal(goal);
	}

	internal int GetGoal()
	{
		return GetGoal(QueryThrottlingConstants.GenericTenantId);
	}

	internal int GetGoal(Guid tenantId)
	{
		int result = -1;
		TenantSetting value = null;
		if (m_tenantSettingsMap.TryGetValue(tenantId, out value))
		{
			result = value.GetGoal();
		}
		return result;
	}

	internal void SetMultiplier(QueryThrottlingTier tier, int multiplier)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SetMultiplier(QueryThrottlingConstants.GenericTenantId, tier, multiplier);
	}

	internal void SetMultiplier(Guid tenantId, QueryThrottlingTier tier, int multiplier)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		TenantSetting value = null;
		if (!m_tenantSettingsMap.TryGetValue(tenantId, out value))
		{
			value = new TenantSetting();
			m_tenantSettingsMap[tenantId] = value;
		}
		value.SetMultiplier(tier, multiplier);
	}

	internal int GetMultiplier(QueryThrottlingTier tier)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GetMultiplier(QueryThrottlingConstants.GenericTenantId, tier);
	}

	internal int GetMultiplier(Guid tenantId, QueryThrottlingTier tier)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		int result = -1;
		TenantSetting value = null;
		if (m_tenantSettingsMap.TryGetValue(tenantId, out value))
		{
			result = value.GetMultiplier(tier);
		}
		return result;
	}

	public override string PrintSetting()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("Setting for \"{0}\": ", base.GateType.ToString());
		foreach (Guid key in m_tenantSettingsMap.Keys)
		{
			stringBuilder.AppendFormat("TenantId={0} ", key.ToString());
			TenantSetting tenantSetting = m_tenantSettingsMap[key];
			stringBuilder.AppendFormat("Goal={0} ", tenantSetting.GetGoal());
			foreach (QueryThrottlingTier value in Enum.GetValues(typeof(QueryThrottlingTier)))
			{
				stringBuilder.AppendFormat("Tier={0};Multiplier={1} ", ((object)value).ToString(), tenantSetting.GetMultiplier(value));
			}
		}
		return stringBuilder.ToString();
	}
}
