using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchQueryScope")]
[Obsolete("Search Scopes are obsolete, use Result Sources instead")]
internal sealed class GetSearchQueryScope : SPGetCmdletBase<Scope>
{
	private SearchServiceApplication searchApp;

	private Uri validatedUrl;

	[Parameter(Mandatory = false, Position = 0)]
	public ScopePipeBind Identity
	{
		get
		{
			return (ScopePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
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

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication, Url);
		}
	}

	protected override IEnumerable<Scope> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			yield return base.DataObject;
			yield break;
		}
		Scopes scopes = new Scopes(searchApp);
		if (Url != null)
		{
			foreach (Scope item in ((ScopesManager)scopes).GetScopesForSite(Url))
			{
				yield return item;
			}
			yield break;
		}
		foreach (Scope allScope in ((ScopesManager)scopes).AllScopes)
		{
			yield return allScope;
		}
	}
}
