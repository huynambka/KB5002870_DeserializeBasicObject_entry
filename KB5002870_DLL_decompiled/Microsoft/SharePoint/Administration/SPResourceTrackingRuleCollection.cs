using System.Collections;
using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPResourceTrackingRuleCollection : IEnumerable<SPResourceTrackingRule>, IEnumerable
{
	private SPResourceTrackingSettings m_parent;

	private IDictionary<SPResourceTrackingRuleKey, SPResourceTrackingRuleValue> m_rules;

	private bool m_readWrite;

	public int Count => m_rules.Count;

	internal SPResourceTrackingRuleCollection(IDictionary<SPResourceTrackingRuleKey, SPResourceTrackingRuleValue> rules, SPResourceTrackingSettings parent, bool readWrite)
	{
		m_rules = rules;
		m_parent = parent;
		m_readWrite = readWrite;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPResourceTrackingRule> GetEnumerator()
	{
		foreach (KeyValuePair<SPResourceTrackingRuleKey, SPResourceTrackingRuleValue> ruleSettings in m_rules)
		{
			KeyValuePair<SPResourceTrackingRuleKey, SPResourceTrackingRuleValue> keyValuePair = ruleSettings;
			SPResourceTrackingRuleKey key = keyValuePair.Key;
			KeyValuePair<SPResourceTrackingRuleKey, SPResourceTrackingRuleValue> keyValuePair2 = ruleSettings;
			yield return new SPResourceTrackingRule(key, keyValuePair2.Value, m_parent);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(SPResourceKind kind, int throttlingLimit, int loggingLimit)
	{
		Add(kind, null, throttlingLimit, loggingLimit);
	}

	public void Add(SPResourceKind kind, int throttlingLimit, int loggingLimit, Dictionary<string, SPResourceThrottlingThresholds> customThrottlingLimits)
	{
		AddInternal(kind, null, throttlingLimit, loggingLimit, customThrottlingLimits);
	}

	public void Add(SPResourceKind kind, string appliesTo, int throttlingLimit, int loggingLimit, Dictionary<string, SPResourceThrottlingThresholds> customThrottlingLimits = null)
	{
		AddInternal(kind, appliesTo, throttlingLimit, loggingLimit, customThrottlingLimits);
	}

	private void AddInternal(SPResourceKind kind, string appliesTo, int throttlingLimit, int loggingLimit, Dictionary<string, SPResourceThrottlingThresholds> customThrottlingLimits = null)
	{
		AssertReadWrite();
		SPResourceTrackingRuleKey key = new SPResourceTrackingRuleKey(kind, appliesTo);
		SPResourceTrackingRuleValue value = new SPResourceTrackingRuleValue(throttlingLimit, loggingLimit, customThrottlingLimits);
		m_rules.Add(key, value);
		m_parent.InvalidateCache();
	}

	public SPResourceTrackingRule Get(SPResourceKind kind, string appliesTo)
	{
		SPResourceTrackingRuleKey sPResourceTrackingRuleKey = new SPResourceTrackingRuleKey(kind, appliesTo);
		SPResourceTrackingRuleValue ruleValue = m_rules[sPResourceTrackingRuleKey];
		return new SPResourceTrackingRule(sPResourceTrackingRuleKey, ruleValue, m_parent);
	}

	public SPResourceTrackingRule Get(SPResourceKind kind)
	{
		return Get(kind, null);
	}

	internal bool TryGetValue(SPResourceKind kind, string appliesTo, out SPResourceTrackingRule rule)
	{
		SPResourceTrackingRuleKey sPResourceTrackingRuleKey = new SPResourceTrackingRuleKey(kind, appliesTo);
		SPResourceTrackingRuleValue value = null;
		if (m_rules.TryGetValue(sPResourceTrackingRuleKey, out value))
		{
			rule = new SPResourceTrackingRule(sPResourceTrackingRuleKey, value, m_parent);
			return true;
		}
		rule = null;
		return false;
	}

	internal void Remove(SPResourceTrackingRuleKey key)
	{
		AssertReadWrite();
		m_rules.Remove(key);
		m_parent.InvalidateCache();
	}

	private void AssertReadWrite()
	{
		if (!m_readWrite)
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
	}
}
