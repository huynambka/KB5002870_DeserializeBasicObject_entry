using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchQueryScopeRule", SupportsShouldProcess = true)]
[Obsolete("Search Scopes are obsolete, use Result Sources instead")]
internal sealed class NewSearchQueryScopeRule : SPNewCmdletBase<ScopeRule>
{
	private Scope scope;

	private ScopeRuleType scopeRuleType;

	private ManagedProperty managedProperty;

	private ScopeRuleFilterBehavior filterBehavior;

	private UrlScopeRuleType urlScopeRuleType;

	private Uri validatedUrl;

	[Parameter(Mandatory = false)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Alias(new string[] { "u" })]
	[Parameter(Mandatory = true)]
	public Uri Url
	{
		get
		{
			return validatedUrl;
		}
		set
		{
			if (value != null)
			{
				validatedUrl = new Uri(value.ToString());
			}
			else
			{
				validatedUrl = null;
			}
		}
	}

	[Alias(new string[] { "s" })]
	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public ScopePipeBind Scope { get; set; }

	[Alias(new string[] { "type" })]
	[Parameter(Mandatory = true)]
	public string RuleType { get; set; }

	[Alias(new string[] { "f" })]
	[Parameter(Mandatory = false)]
	public string FilterBehavior { get; set; }

	[Alias(new string[] { "ut" })]
	[Parameter(Mandatory = false)]
	public string UrlScopeRuleType { get; set; }

	[Alias(new string[] { "text" })]
	[Parameter(Mandatory = false)]
	public string MatchingString { get; set; }

	[Alias(new string[] { "value" })]
	[Parameter(Mandatory = false)]
	public string PropertyValue { get; set; }

	[Alias(new string[] { "mname" })]
	[Parameter(Mandatory = false)]
	public ManagedPropertyPipeBind ManagedProperty { get; set; }

	protected override void InternalValidate()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Invalid comparison between Unknown and I4
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		scope = Scope.Read(SearchApplication, Url);
		scopeRuleType = (ScopeRuleType)Enum.Parse(typeof(ScopeRuleType), RuleType, ignoreCase: true);
		if ((int)scopeRuleType == 1)
		{
			if (FilterBehavior == null || MatchingString == null || UrlScopeRuleType == null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2092));
			}
			filterBehavior = (ScopeRuleFilterBehavior)Enum.Parse(typeof(ScopeRuleFilterBehavior), FilterBehavior, ignoreCase: true);
			urlScopeRuleType = (UrlScopeRuleType)Enum.Parse(typeof(UrlScopeRuleType), UrlScopeRuleType, ignoreCase: true);
		}
		else if ((int)scopeRuleType == 2)
		{
			if (FilterBehavior == null || ManagedProperty == null || PropertyValue == null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2093));
			}
			filterBehavior = (ScopeRuleFilterBehavior)Enum.Parse(typeof(ScopeRuleFilterBehavior), FilterBehavior, ignoreCase: true);
			managedProperty = ManagedProperty.Read(SearchApplication);
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override ScopeRule CreateDataObject()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected I4, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (Url != null)
		{
			SiteSettings.ThrowIfUpgraded(Url, StringResourceManager.GetString((LocStringId)4102));
			ScopeRuleCollection rules = scope.Rules;
			ScopeRule result = null;
			ScopeRuleType val = scopeRuleType;
			switch ((int)val)
			{
			case 0:
				result = (ScopeRule)(object)rules.CreateAllContentRule();
				break;
			case 1:
				result = (ScopeRule)(object)rules.CreateUrlRule(filterBehavior, urlScopeRuleType, MatchingString);
				break;
			case 2:
				result = (ScopeRule)(object)rules.CreatePropertyQueryRule(filterBehavior, managedProperty, PropertyValue);
				break;
			}
			return result;
		}
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)4102));
	}
}
