using System;
using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPResourceTrackingSettings : SPAutoSerializingObject
{
	[Persisted]
	private SPResourceTrackingRuleDictionary m_rules;

	[Persisted]
	private TimeSpan m_windowSize;

	[Persisted]
	private int m_windowCount;

	[Persisted]
	private bool m_useFarmWideTally;

	private SPFarm m_farm;

	public SPResourceTrackingRuleCollection Rules
	{
		get
		{
			bool readWrite = m_farm.CurrentUserIsAdministrator();
			return new SPResourceTrackingRuleCollection(m_rules, this, readWrite);
		}
	}

	public TimeSpan WindowSize
	{
		get
		{
			return m_windowSize;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_windowSize = value;
			InvalidateCache();
		}
	}

	public int WindowCount
	{
		get
		{
			return m_windowCount;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_windowCount = value;
			InvalidateCache();
		}
	}

	internal bool UseFarmWideTally
	{
		get
		{
			return m_useFarmWideTally;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_useFarmWideTally = value;
			InvalidateCache();
		}
	}

	public SPResourceTrackingSettings()
	{
	}

	internal SPResourceTrackingSettings(SPFarm farm)
		: this()
	{
		m_rules = new SPResourceTrackingRuleDictionary();
		m_farm = farm;
	}

	internal void Init(TimeSpan windowSize, int windowCount, IDictionary<SPResourceKind, SPResourceTrackingRuleValue> rules)
	{
		m_windowSize = windowSize;
		m_windowCount = windowCount;
		m_rules = new SPResourceTrackingRuleDictionary();
		if (rules == null)
		{
			return;
		}
		foreach (KeyValuePair<SPResourceKind, SPResourceTrackingRuleValue> rule in rules)
		{
			m_rules.Add(new SPResourceTrackingRuleKey(rule.Key, null), rule.Value);
		}
	}

	protected override void OnDeserialization()
	{
		m_farm = m_ContainingObject.Farm;
		base.OnDeserialization();
		InvalidateCache();
	}

	private void AssertCurrentUserIsAdministrator()
	{
		if (!m_farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
	}

	protected internal virtual void InvalidateCache()
	{
	}
}
