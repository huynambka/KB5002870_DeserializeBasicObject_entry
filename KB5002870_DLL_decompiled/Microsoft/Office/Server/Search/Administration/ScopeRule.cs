using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ScopeRule
{
	internal int id;

	internal Scope parentScope;

	internal ScopeRuleFilterBehavior filterBehavior;

	internal ScopeRuleType ruleType;

	internal UrlScopeRuleType urlRuleType;

	internal ManagedPropertyInfo property;

	internal string userValue;

	internal bool isChanged;

	internal bool isBacked;

	public int ID
	{
		get
		{
			ThrowIfNotBacked();
			return id;
		}
	}

	public abstract ScopeRuleFilterBehavior FilterBehavior { get; set; }

	public ScopeRuleType RuleType => ruleType;

	public abstract int Count { get; }

	internal Scope Parent => parentScope;

	internal Scope Scope => parentScope;

	protected string LogPrefix => $"'{parentScope.Parent.SearchApplicationDisplayName}', scope '{parentScope.Name}', rule '{id}': ";

	public void Delete()
	{
		ThrowIfNotBacked();
		ULS.SendTraceTag(1684878390u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "deleting");
		Parent.ScopesManager.DropRule(this);
		isBacked = false;
		parentScope.Rules.Remove(this);
	}

	public void Update()
	{
		ThrowIfNotBacked();
		ULS.SendTraceTag(1684878391u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "updating");
		if (isChanged)
		{
			Parent.Rules.ThrowIfDupRuleExists(this);
			Parent.ScopesManager.SetRuleInfo(this);
			isChanged = false;
		}
	}

	protected ScopeRule(Scope parentScope, ScopeRuleFilterBehavior filterBehavior, ScopeRuleType ruleType, UrlScopeRuleType urlRuleType, ManagedPropertyInfo property, string userValue)
	{
		this.parentScope = parentScope;
		this.filterBehavior = filterBehavior;
		this.ruleType = ruleType;
		this.urlRuleType = urlRuleType;
		this.property = property;
		this.userValue = userValue;
		id = -1;
	}

	protected void ThrowIfNotBacked()
	{
		if (!isBacked)
		{
			ULS.SendTraceTag(1684878392u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "using deleted object {0}", id.ToString(CultureInfo.InvariantCulture));
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ObjectDeletedException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.ScopeRule_Name),
				id.ToString(CultureInfo.CurrentCulture)
			}));
		}
	}

	internal static void AssertValidFilterBehavior(ScopeRuleFilterBehavior behavior)
	{
	}

	internal static void ThrowIfInvalidScopeRuleFilterBehavior(ScopeRuleFilterBehavior behavior, string parameterName)
	{
		DataVerification.ThrowIfOutOfRange((int)behavior, parameterName, 0, 2);
	}

	internal static void ThrowIfUnscopifiedProperty(ManagedPropertyInfo property, string parameterName)
	{
		if (!property.EnabledForScoping)
		{
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidPropertyMessage), new object[1] { property.Name });
			ULS.SendTraceTag(1684878393u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error: property '{0}' is not enabled for scoping", property.Name);
			throw new ArgumentOutOfRangeException(parameterName, message);
		}
	}

	internal static void AssertValidRuleType(ScopeRuleType type)
	{
	}

	public bool IsEqualRule(ScopeRule cmpRule)
	{
		if (cmpRule == null)
		{
			return false;
		}
		if (Scope == cmpRule.Scope && RuleType == cmpRule.RuleType && urlRuleType == cmpRule.urlRuleType && FilterBehavior == cmpRule.FilterBehavior && ((property == null && cmpRule.property == null) || (property != null && cmpRule.property != null && property.Pid == cmpRule.property.Pid)) && string.Equals(userValue, cmpRule.userValue, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}
}
