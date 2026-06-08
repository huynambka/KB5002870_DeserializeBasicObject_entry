using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPRequestManagementRuleLookupHelper<T> where T : SPRequestManagementRule
{
	internal struct SPRequestManagementPropertyValueKey
	{
		public SPRequestManagementRulePropertyType PropertyType;

		public SPRequestManagementRuleMatchType MatchType;

		public bool CaseSensitive;

		public string CustomHeader;

		public int SubstringLength;

		public SPRequestManagementPropertyValueKey(SPRequestManagementRulePropertyType propertyType, SPRequestManagementRuleMatchType matchType, bool caseSensitive, string customHeader)
			: this(propertyType, matchType, caseSensitive, customHeader, 0)
		{
		}

		public SPRequestManagementPropertyValueKey(SPRequestManagementRulePropertyType propertyType, SPRequestManagementRuleMatchType matchType, bool caseSensitive, string customHeader, int substringLength)
		{
			PropertyType = propertyType;
			MatchType = matchType;
			CaseSensitive = caseSensitive;
			CustomHeader = customHeader ?? string.Empty;
			SubstringLength = substringLength;
		}

		public override bool Equals(object obj)
		{
			bool result = false;
			if (obj is SPRequestManagementPropertyValueKey sPRequestManagementPropertyValueKey)
			{
				result = PropertyType == sPRequestManagementPropertyValueKey.PropertyType && MatchType == sPRequestManagementPropertyValueKey.MatchType && CaseSensitive == sPRequestManagementPropertyValueKey.CaseSensitive && string.Equals(CustomHeader, sPRequestManagementPropertyValueKey.CustomHeader, StringComparison.Ordinal) && SubstringLength == sPRequestManagementPropertyValueKey.SubstringLength;
			}
			return result;
		}

		public override int GetHashCode()
		{
			return PropertyType.GetHashCode() ^ MatchType.GetHashCode() ^ CaseSensitive.GetHashCode() ^ CustomHeader.GetHashCode() ^ SubstringLength.GetHashCode();
		}
	}

	protected Dictionary<SPRequestManagementPropertyValueKey, Dictionary<string, List<T>>> m_CriteriaLookup = new Dictionary<SPRequestManagementPropertyValueKey, Dictionary<string, List<T>>>();

	protected List<T> m_StandardRules = new List<T>();

	protected SPRequestManagementSettings m_RequestManagementSettings;

	public SPRequestManagementRuleLookupHelper(SPRequestManagementSettings settings)
	{
		m_RequestManagementSettings = settings;
	}

	internal void Add(T rule)
	{
		if (rule == null)
		{
			throw new ArgumentNullException("rule");
		}
		int num = rule.Criteria.Count();
		if (num != 1)
		{
			ULS.SendTraceTag(104644u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Lookup helper adding standard rule '{0}' with criteria count '{1}'", rule.Name, num);
			m_StandardRules.Add(rule);
			return;
		}
		SPRequestManagementRuleCriteria sPRequestManagementRuleCriteria = rule.Criteria.First();
		SPRequestManagementPropertyValueKey key = new SPRequestManagementPropertyValueKey(sPRequestManagementRuleCriteria.PropertyType, sPRequestManagementRuleCriteria.MatchType, sPRequestManagementRuleCriteria.CaseSensitive, sPRequestManagementRuleCriteria.CustomHeaderName);
		if (sPRequestManagementRuleCriteria.MatchType == SPRequestManagementRuleMatchType.Regex || sPRequestManagementRuleCriteria.MatchType == SPRequestManagementRuleMatchType.Contains || sPRequestManagementRuleCriteria.MatchType == SPRequestManagementRuleMatchType.NotContains)
		{
			ULS.SendTraceTag(104645u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Lookup helper adding {0} rule '{1}'", sPRequestManagementRuleCriteria.MatchType, rule.Name);
			m_StandardRules.Add(rule);
			return;
		}
		if (sPRequestManagementRuleCriteria.MatchType == SPRequestManagementRuleMatchType.StartsWith || sPRequestManagementRuleCriteria.MatchType == SPRequestManagementRuleMatchType.EndsWith)
		{
			key.SubstringLength = sPRequestManagementRuleCriteria.Value.Length;
		}
		string text = sPRequestManagementRuleCriteria.Value;
		if (!key.CaseSensitive)
		{
			text = text.ToUpperInvariant();
		}
		if (!m_CriteriaLookup.ContainsKey(key))
		{
			m_CriteriaLookup.Add(key, new Dictionary<string, List<T>>());
		}
		if (!m_CriteriaLookup[key].ContainsKey(text))
		{
			m_CriteriaLookup[key][text] = new List<T>();
		}
		m_CriteriaLookup[key][text].Add(rule);
	}

	internal List<T> GetMatchingRulesForRequest(HttpRequest request)
	{
		List<T> list = new List<T>();
		foreach (T standardRule in m_StandardRules)
		{
			T current = standardRule;
			if (current.EvaluateRule(request))
			{
				list.Add(current);
			}
		}
		foreach (KeyValuePair<SPRequestManagementPropertyValueKey, Dictionary<string, List<T>>> item in m_CriteriaLookup)
		{
			string criteriaValueFromRequest = SPRequestManagementRuleCriteria.GetCriteriaValueFromRequest(request, item.Key.PropertyType, item.Key.CustomHeader);
			string text = criteriaValueFromRequest;
			if (criteriaValueFromRequest.Length > item.Key.SubstringLength)
			{
				if (item.Key.MatchType == SPRequestManagementRuleMatchType.StartsWith)
				{
					text = criteriaValueFromRequest.Substring(0, item.Key.SubstringLength);
				}
				else if (item.Key.MatchType == SPRequestManagementRuleMatchType.EndsWith)
				{
					text = criteriaValueFromRequest.Substring(criteriaValueFromRequest.Length - item.Key.SubstringLength);
				}
			}
			if (!item.Key.CaseSensitive)
			{
				text = text.ToUpperInvariant();
			}
			if (!item.Value.ContainsKey(text))
			{
				continue;
			}
			ULS.SendTraceTag(1120155u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Found set of rules that match against header '{0}' with match type '{1}' and value '{2}'", string.IsNullOrEmpty(item.Key.CustomHeader) ? item.Key.PropertyType.ToString() : item.Key.CustomHeader, item.Key.MatchType.ToString(), criteriaValueFromRequest);
			if (item.Value[text] == null)
			{
				continue;
			}
			foreach (T item2 in item.Value[text])
			{
				T current3 = item2;
				if (current3 == null || current3.Expiration < DateTime.Now)
				{
					ULS.SendTraceTag(1622677u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Routing rule is null or expired with name '{0}'", (current3 == null) ? "(null)" : current3.Name);
				}
				else if (!SPKillSwitch.IsActivated(SPRequestManagementRule.AppNameThrottling, "11/2/2017", "AppNameThrottling") && current3.RequiresAuthentication && !SPAppRequestContext.IsInitialized)
				{
					ULS.SendTraceTag(25262039u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Bypassing rule that requires auth '{0}'", current3.Name);
				}
				else
				{
					ULS.SendTraceTag(2229782u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Rule '{0}' matched request", current3.Name);
					list.Add(current3);
				}
			}
		}
		return list;
	}
}
