using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchQueryScopeRule", SupportsShouldProcess = true)]
[Obsolete("Search Scopes are obsolete, use Result Sources instead")]
internal sealed class SetSearchQueryScopeRule : SPSetCmdletBase<ScopeRule>
{
	private SearchServiceApplication searchApp;

	private Uri validatedUrl;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public ScopeRulePipeBind Identity
	{
		get
		{
			return (ScopeRulePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchApplication"] = value;
		}
	}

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

	[Alias(new string[] { "n" })]
	[Parameter(Mandatory = false)]
	public ScopePipeBind Scope
	{
		get
		{
			return (ScopePipeBind)((SPCmdlet)this).Fields["Scope"];
		}
		set
		{
			((SPCmdlet)this).Fields["Scope"] = value;
		}
	}

	[Alias(new string[] { "f" })]
	[Parameter(Mandatory = false)]
	public string FilterBehavior
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["FilterBehavior"];
		}
		set
		{
			((SPCmdlet)this).Fields["FilterBehavior"] = value;
		}
	}

	[Alias(new string[] { "ut" })]
	[Parameter(Mandatory = false)]
	public string UrlScopeRuleType
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["UrlScopeRuleType"];
		}
		set
		{
			((SPCmdlet)this).Fields["UrlScopeRuleType"] = value;
		}
	}

	[Alias(new string[] { "text" })]
	[Parameter(Mandatory = false)]
	public string MatchingString
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["MatchingString"];
		}
		set
		{
			((SPCmdlet)this).Fields["MatchingString"] = value;
		}
	}

	[Alias(new string[] { "value" })]
	[Parameter(Mandatory = false)]
	public string PropertyValue
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["PropertyValue"];
		}
		set
		{
			((SPCmdlet)this).Fields["PropertyValue"] = value;
		}
	}

	[Alias(new string[] { "mname" })]
	[Parameter(Mandatory = false)]
	public string ManagedPropertyName
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["ManagedPropertyName"];
		}
		set
		{
			((SPCmdlet)this).Fields["ManagedPropertyName"] = value;
		}
	}

	protected override void InternalValidate()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		base.DataObject = Identity.Read(SearchApplication, Url, Scope);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		searchApp = ((Scopes)base.DataObject.parentScope.Parent).Parent;
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		if (Url != null)
		{
			SiteSettings.ThrowIfUpgraded(Url, StringResourceManager.GetString((LocStringId)4102));
			bool flag = false;
			if (!string.IsNullOrEmpty(FilterBehavior))
			{
				base.DataObject.FilterBehavior = (ScopeRuleFilterBehavior)Enum.Parse(((object)(ScopeRuleFilterBehavior)0).GetType(), FilterBehavior);
				flag = true;
			}
			if (!string.IsNullOrEmpty(UrlScopeRuleType))
			{
				ScopeRule dataObject = base.DataObject;
				UrlScopeRule val = (UrlScopeRule)(object)((dataObject is UrlScopeRule) ? dataObject : null);
				if (val != null)
				{
					val.UrlRuleType = (UrlScopeRuleType)Enum.Parse(typeof(UrlScopeRuleType), UrlScopeRuleType, ignoreCase: false);
					flag = true;
				}
			}
			if (!string.IsNullOrEmpty(MatchingString))
			{
				ScopeRule dataObject2 = base.DataObject;
				UrlScopeRule val2 = (UrlScopeRule)(object)((dataObject2 is UrlScopeRule) ? dataObject2 : null);
				if (val2 != null)
				{
					val2.MatchingString = MatchingString;
					flag = true;
				}
			}
			if (!string.IsNullOrEmpty(ManagedPropertyName))
			{
				Schema val3 = new Schema(searchApp);
				ScopeRule dataObject3 = base.DataObject;
				PropertyQueryScopeRule val4 = (PropertyQueryScopeRule)(object)((dataObject3 is PropertyQueryScopeRule) ? dataObject3 : null);
				if (val4 != null)
				{
					val4.Property = new ManagedPropertyInfo(val3.AllManagedProperties[ManagedPropertyName]);
					flag = true;
				}
			}
			if (!string.IsNullOrEmpty(PropertyValue))
			{
				ScopeRule dataObject4 = base.DataObject;
				PropertyQueryScopeRule val5 = (PropertyQueryScopeRule)(object)((dataObject4 is PropertyQueryScopeRule) ? dataObject4 : null);
				if (val5 != null)
				{
					val5.Value = PropertyValue;
					flag = true;
				}
			}
			if (flag)
			{
				base.DataObject.Update();
			}
			return;
		}
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)4102));
	}
}
