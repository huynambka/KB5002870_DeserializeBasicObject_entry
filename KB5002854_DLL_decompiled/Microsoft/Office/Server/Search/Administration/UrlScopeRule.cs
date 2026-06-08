using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class UrlScopeRule : ScopeRule
{
	public override ScopeRuleFilterBehavior FilterBehavior
	{
		get
		{
			return filterBehavior;
		}
		set
		{
			ThrowIfNotBacked();
			ScopeRule.ThrowIfInvalidScopeRuleFilterBehavior(value, "FilterBehavior");
			ULS.SendTraceTag(1684878434u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, base.LogPrefix + "changing filter behavior to '{0}'", Enum.GetName(typeof(ScopeRuleFilterBehavior), value));
			if (value != filterBehavior)
			{
				isChanged = true;
				filterBehavior = value;
			}
		}
	}

	public UrlScopeRuleType UrlRuleType
	{
		get
		{
			return urlRuleType;
		}
		set
		{
			ThrowIfNotBacked();
			ThrowIfInvalidUrlScopeRuleType(value, "UrlScopeRuleType");
			ULS.SendTraceTag(1684878435u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, base.LogPrefix + "changing URL rule type to '{0}'", Enum.GetName(typeof(UrlScopeRuleType), value));
			if (value != urlRuleType)
			{
				isChanged = true;
				urlRuleType = value;
			}
		}
	}

	public string MatchingString
	{
		get
		{
			return userValue;
		}
		set
		{
			ThrowIfNotBacked();
			ULS.SendTraceTag(1684878436u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, base.LogPrefix + "changing matching string to '{0}'", value);
			if (value != userValue)
			{
				DataVerification.ThrowIfInvalidString(value, "MatchingString", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInUrl);
				isChanged = true;
				userValue = value;
			}
		}
	}

	public override int Count
	{
		get
		{
			ThrowIfNotBacked();
			return parentScope.Parent.GetUrlRuleCount(this);
		}
	}

	internal UrlScopeRule(Scope parentScope, ScopeRuleFilterBehavior filterBehavior, UrlScopeRuleType urlRuleType, string matchingString)
		: base(parentScope, filterBehavior, ScopeRuleType.Url, urlRuleType, null, matchingString)
	{
	}

	internal static void AssertValidUrlRuleType(UrlScopeRuleType type)
	{
	}

	internal static void ThrowIfInvalidUrlScopeRuleType(UrlScopeRuleType type, string parameterName)
	{
		DataVerification.ThrowIfOutOfRange((int)type, parameterName, 0, 2);
	}
}
