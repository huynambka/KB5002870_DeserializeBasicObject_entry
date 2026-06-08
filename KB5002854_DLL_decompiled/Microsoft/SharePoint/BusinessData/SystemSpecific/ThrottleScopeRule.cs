using System;
using System.Collections.Generic;
using Microsoft.BusinessData.SystemSpecific;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific;

internal class ThrottleScopeRule
{
	private object syncRoot = new object();

	private IDictionary<ThrottleType, IDictionary<Guid, ThrottleConfigValues>> proxyThrottlingConfigValues = new Dictionary<ThrottleType, IDictionary<Guid, ThrottleConfigValues>>(1);

	public ICollection<ThrottleType> ThrottleTypes => proxyThrottlingConfigValues.Keys;

	public ThrottleConfigValues GetConfigValues(Guid proxyId, ThrottleType throttleType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!proxyThrottlingConfigValues.ContainsKey(throttleType))
		{
			throw new ArgumentException("throttleType");
		}
		IDictionary<Guid, ThrottleConfigValues> dictionary = proxyThrottlingConfigValues[throttleType];
		if (dictionary.ContainsKey(proxyId))
		{
			return dictionary[proxyId];
		}
		return dictionary[Guid.Empty];
	}

	internal void AddRule(Guid proxyId, ThrottleType throttleType, ThrottleConfigValues configValues)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		IDictionary<Guid, ThrottleConfigValues> dictionary = null;
		lock (syncRoot)
		{
			if (proxyThrottlingConfigValues.ContainsKey(throttleType))
			{
				dictionary = proxyThrottlingConfigValues[throttleType];
			}
			else
			{
				dictionary = new Dictionary<Guid, ThrottleConfigValues>(2);
				dictionary[Guid.Empty] = configValues;
				proxyThrottlingConfigValues[throttleType] = dictionary;
			}
			dictionary[proxyId] = configValues;
		}
	}

	internal void RemoveRule(Guid proxyId, ThrottleType throttleType)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		lock (syncRoot)
		{
			if (proxyThrottlingConfigValues.ContainsKey(throttleType))
			{
				IDictionary<Guid, ThrottleConfigValues> dictionary = proxyThrottlingConfigValues[throttleType];
				if (dictionary.ContainsKey(proxyId))
				{
					dictionary.Remove(proxyId);
				}
				if (dictionary.Count == 0)
				{
					proxyThrottlingConfigValues.Remove(throttleType);
				}
			}
		}
	}

	internal void SetDefaultLimit(Guid proxyId, ThrottleType throttleType, int limit)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!proxyThrottlingConfigValues.ContainsKey(throttleType))
		{
			throw new ArgumentException("throttleType");
		}
		IDictionary<Guid, ThrottleConfigValues> dictionary = proxyThrottlingConfigValues[throttleType];
		lock (syncRoot)
		{
			ThrottleConfigValues throttleConfigValues = dictionary[Guid.Empty];
			if (dictionary.ContainsKey(proxyId))
			{
				throttleConfigValues = dictionary[proxyId];
			}
			ThrottleConfigValues value = new ThrottleConfigValues(throttleConfigValues.Max, limit, throttleConfigValues.Enabled, throttleConfigValues.ProxyId);
			dictionary[proxyId] = value;
		}
	}

	internal bool IsEnabled(Guid proxyId, ThrottleType throttleType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!proxyThrottlingConfigValues.ContainsKey(throttleType))
		{
			return false;
		}
		IDictionary<Guid, ThrottleConfigValues> dictionary = proxyThrottlingConfigValues[throttleType];
		bool enabled = dictionary[Guid.Empty].Enabled;
		lock (syncRoot)
		{
			if (dictionary.ContainsKey(proxyId))
			{
				enabled = dictionary[proxyId].Enabled;
			}
		}
		return enabled;
	}
}
