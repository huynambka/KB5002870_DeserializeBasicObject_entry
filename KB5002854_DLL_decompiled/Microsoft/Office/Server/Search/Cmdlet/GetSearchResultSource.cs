using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchResultSource")]
internal sealed class GetSearchResultSource : SPGetCmdletBase<Source>
{
	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = false, Position = 0)]
	public ResultSourcePipeBind Identity
	{
		get
		{
			return (ResultSourcePipeBind)((SPCmdlet)this).Fields["Identity"];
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

	[Alias(new string[] { "o" })]
	[Parameter(Mandatory = true)]
	public SearchObjectOwner Owner { get; set; }

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication, Owner);
		}
	}

	protected override IEnumerable<Source> RetrieveDataObjects()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		if (base.DataObject != null || Identity != null)
		{
			return (IEnumerable<Source>)(object)new Source[1] { base.DataObject };
		}
		FederationManager val = new FederationManager(searchApp);
		return val.ListSources(new SearchObjectFilter(Owner), true);
	}
}
