using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPClientVersionBlockingSettings : SPAutoSerializingObject
{
	[Persisted]
	private List<SPClientVersionBlockingRule> m_clientVersionBlockingRules = new List<SPClientVersionBlockingRule>();

	public ReadOnlyCollection<SPClientVersionBlockingRule> ClientVersionBlockingRules
	{
		get
		{
			if (m_clientVersionBlockingRules == null)
			{
				return null;
			}
			int index = 0;
			return new ReadOnlyCollection<SPClientVersionBlockingRule>(m_clientVersionBlockingRules.Select((SPClientVersionBlockingRule entry) => new SPClientVersionBlockingRule(entry.UserAgentPatternRegex, entry.LowerBoundVersion, entry.UpperBoundVersion, index++, entry.IsValid)).ToList());
		}
	}

	public SPClientVersionBlockingSettings()
	{
	}

	internal SPClientVersionBlockingSettings(List<SPClientVersionBlockingRule> initialRules)
	{
		foreach (SPClientVersionBlockingRule initialRule in initialRules)
		{
			m_clientVersionBlockingRules.Add(initialRule);
		}
	}

	internal bool IsCurrentClientBlockedByRules()
	{
		return IsClientBlockedByRules(SPUserEngagement.GetUserAgent());
	}

	internal bool IsClientBlockedByRules(string userAgent)
	{
		if (m_clientVersionBlockingRules == null)
		{
			m_clientVersionBlockingRules = new List<SPClientVersionBlockingRule>();
		}
		if (!string.IsNullOrEmpty(userAgent))
		{
			foreach (SPClientVersionBlockingRule clientVersionBlockingRule in m_clientVersionBlockingRules)
			{
				if (clientVersionBlockingRule.DoesRuleBlockClient(userAgent))
				{
					return true;
				}
			}
		}
		return false;
	}

	public SPClientVersionBlockingRule InsertClientVersionBlockingRuleAt(int index, string userAgentPattern, string lowerBoundsVersionString, string upperBoundVersionString)
	{
		if (m_clientVersionBlockingRules == null)
		{
			m_clientVersionBlockingRules = new List<SPClientVersionBlockingRule>();
		}
		Regex userAgentPattern2 = new Regex(userAgentPattern, RegexOptions.Compiled, TimeSpan.FromMilliseconds(50.0));
		Version lowerBoundVersion = (string.IsNullOrEmpty(lowerBoundsVersionString) ? null : Version.Parse(lowerBoundsVersionString));
		Version upperBoundVersion = (string.IsNullOrEmpty(upperBoundVersionString) ? null : Version.Parse(upperBoundVersionString));
		int num = ((index > m_clientVersionBlockingRules.Count) ? m_clientVersionBlockingRules.Count : index);
		SPClientVersionBlockingRule sPClientVersionBlockingRule = new SPClientVersionBlockingRule(userAgentPattern2, lowerBoundVersion, upperBoundVersion, num);
		m_clientVersionBlockingRules.Insert(num, sPClientVersionBlockingRule);
		return sPClientVersionBlockingRule;
	}

	public bool TryRemoveClientVersionBlockingRuleAt(int index)
	{
		if (m_clientVersionBlockingRules == null)
		{
			m_clientVersionBlockingRules = new List<SPClientVersionBlockingRule>();
		}
		if (index >= m_clientVersionBlockingRules.Count)
		{
			return false;
		}
		m_clientVersionBlockingRules.RemoveAt(index);
		return true;
	}
}
