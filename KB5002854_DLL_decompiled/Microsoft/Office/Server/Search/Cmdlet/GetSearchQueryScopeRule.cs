using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchQueryScopeRule")]
[Obsolete("Search Scopes are obsolete, use Result Sources instead")]
internal sealed class GetSearchQueryScopeRule : SPGetCmdletBase<ScopeRule>
{
	private Scope scope;

	private Uri validatedUrl;

	[Parameter(Mandatory = false, Position = 0)]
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

	[Parameter(Mandatory = false)]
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
	[Parameter(Mandatory = true, ValueFromPipeline = true)]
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

	protected override void InternalValidate()
	{
		scope = Scope.Read(SearchApplication, Url);
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication, Url, Scope);
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override IEnumerable<ScopeRule> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			yield return base.DataObject;
			yield break;
		}
		foreach (ScopeRule rule in scope.Rules)
		{
			yield return rule;
		}
	}
}
