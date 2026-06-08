using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PropertyQueryScopeRule : ScopeRule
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
			ULS.SendTraceTag(1684878437u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, base.LogPrefix + "changing filter behavior to '{0}'", Enum.GetName(typeof(ScopeRuleFilterBehavior), value));
			if (value != filterBehavior)
			{
				isChanged = true;
				filterBehavior = value;
			}
		}
	}

	public ManagedPropertyInfo Property
	{
		get
		{
			return property;
		}
		set
		{
			ThrowIfNotBacked();
			DataVerification.ThrowIfNull(value, "Property");
			ULS.SendTraceTag(1684878438u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, base.LogPrefix + "changing property to '{0}'", value.Name);
			if (property == null || value.Pid != property.Pid)
			{
				isChanged = true;
				property = value;
			}
		}
	}

	public string Value
	{
		get
		{
			return userValue;
		}
		set
		{
			ThrowIfNotBacked();
			DataVerification.ThrowIfInvalidString(value, "Value", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeTooLong, ScopesManager.MaxCharactersInUrl);
			string normalizedValue = GetNormalizedValue(property, value);
			ULS.SendTraceTag(1684878439u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, base.LogPrefix + "setting value to '{0}'", normalizedValue);
			if (normalizedValue != userValue)
			{
				isChanged = true;
				userValue = normalizedValue;
			}
		}
	}

	public override int Count
	{
		get
		{
			ThrowIfNotBacked();
			return parentScope.Parent.GetPropertyQueryRuleCount(this);
		}
	}

	internal PropertyQueryScopeRule(Scope parentScope, ScopeRuleFilterBehavior filterBehavior, ManagedPropertyInfo property, string value)
		: base(parentScope, filterBehavior, ScopeRuleType.PropertyQuery, UrlScopeRuleType.Folder, property, GetNormalizedValue(property, value))
	{
	}

	private static string GetNormalizedValue(ManagedPropertyInfo property, string value)
	{
		if (property.ManagedType == ManagedDataType.YesNo)
		{
			if (string.Equals(value, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "yes", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "1", StringComparison.Ordinal))
			{
				return "1";
			}
			return "0";
		}
		return value;
	}
}
