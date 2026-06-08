using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ScopeRuleCollection : IEnumerable
{
	private IDictionary<int, ScopeRule> rules;

	private Scope parentScope;

	private bool isPopulated;

	public ScopeRule this[int id]
	{
		get
		{
			if (rules.ContainsKey(id))
			{
				return rules[id];
			}
			ScopeRule ruleInfo = parentScope.GetRuleInfo(id);
			if (ruleInfo == null)
			{
				throw new KeyNotFoundException();
			}
			rules.Add(ruleInfo.ID, ruleInfo);
			return ruleInfo;
		}
	}

	public int Count
	{
		get
		{
			if (!isPopulated)
			{
				return parentScope.Parent.GetRulesCount(parentScope);
			}
			return rules.Count;
		}
	}

	private string LogPrefix => $"'{parentScope.Parent.SearchApplicationDisplayName}', scope '{parentScope.Name}': ";

	public AllContentScopeRule CreateAllContentRule()
	{
		parentScope.ThrowIfNotAdmin(sspAdminAlwaysAllowed: false);
		ULS.SendTraceTag(1684878440u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "creating all content rule");
		AllContentScopeRule allContentScopeRule = new AllContentScopeRule(parentScope);
		ThrowIfDupRuleExists(allContentScopeRule);
		parentScope.ScopesManager.AddRule(allContentScopeRule);
		rules.Add(allContentScopeRule.ID, allContentScopeRule);
		parentScope.OnRulesChanged();
		return allContentScopeRule;
	}

	public UrlScopeRule CreateUrlRule(ScopeRuleFilterBehavior filterBehavior, UrlScopeRuleType urlRuleType, string matchingText)
	{
		parentScope.ThrowIfNotAdmin(sspAdminAlwaysAllowed: false);
		ScopeRule.ThrowIfInvalidScopeRuleFilterBehavior(filterBehavior, "filterBehavior");
		UrlScopeRule.ThrowIfInvalidUrlScopeRuleType(urlRuleType, "urlRuleType");
		DataVerification.ThrowIfInvalidString(matchingText, "matchingText", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInUrl);
		ULS.SendTraceTag(1684878441u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "creating URL rule");
		UrlScopeRule urlScopeRule = new UrlScopeRule(parentScope, filterBehavior, urlRuleType, matchingText);
		ThrowIfDupRuleExists(urlScopeRule);
		parentScope.ScopesManager.AddRule(urlScopeRule);
		rules.Add(urlScopeRule.ID, urlScopeRule);
		parentScope.OnRulesChanged();
		return urlScopeRule;
	}

	public PropertyQueryScopeRule CreatePropertyQueryRule(ScopeRuleFilterBehavior filterBehavior, ManagedProperty property, string value)
	{
		DataVerification.ThrowIfNull(property, "property");
		return CreatePropertyQueryRule(filterBehavior, new ManagedPropertyInfo(property), value);
	}

	public PropertyQueryScopeRule CreatePropertyQueryRule(ScopeRuleFilterBehavior filterBehavior, ManagedPropertyInfo property, string value)
	{
		parentScope.ThrowIfNotAdmin(sspAdminAlwaysAllowed: false);
		ScopeRule.ThrowIfInvalidScopeRuleFilterBehavior(filterBehavior, "filterBehavior");
		DataVerification.ThrowIfNull(property, "property");
		ScopeRule.ThrowIfUnscopifiedProperty(property, "property");
		DataVerification.ThrowIfInvalidString(value, "value", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInUrl);
		ULS.SendTraceTag(1684878442u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "creating property query rule");
		PropertyQueryScopeRule propertyQueryScopeRule = new PropertyQueryScopeRule(parentScope, filterBehavior, property, value);
		ThrowIfDupRuleExists(propertyQueryScopeRule);
		parentScope.ScopesManager.AddRule(propertyQueryScopeRule);
		rules.Add(propertyQueryScopeRule.ID, propertyQueryScopeRule);
		parentScope.OnRulesChanged();
		return propertyQueryScopeRule;
	}

	public IEnumerator GetEnumerator()
	{
		return new ScopeRulesEnumerator(this);
	}

	internal ScopeRuleCollection(Scope parentScope)
	{
		this.parentScope = parentScope;
		rules = new Dictionary<int, ScopeRule>();
	}

	internal IEnumerator<KeyValuePair<int, ScopeRule>> GetEnumeratorInternal()
	{
		EnsurePopulated();
		return rules.GetEnumerator();
	}

	internal void Remove(ScopeRule rule)
	{
		rules.Remove(rule.id);
		parentScope.OnRulesChanged();
	}

	private void EnsurePopulated()
	{
		if (!isPopulated)
		{
			Populate();
		}
	}

	private void Populate()
	{
		ULS.SendTraceTag(1684878443u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "populating");
		rules = parentScope.GetRulesInfo();
		isPopulated = true;
	}

	internal void ThrowIfDupRuleExists(ScopeRule newrule)
	{
		DataVerification.ThrowIfNull(newrule, "newrule");
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ScopeRule scopeRule = (ScopeRule)enumerator.Current;
				if ((newrule.id == -1 || newrule.id != scopeRule.ID) && scopeRule.IsEqualRule(newrule))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ScopeRuleDuplicated)));
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}
}
