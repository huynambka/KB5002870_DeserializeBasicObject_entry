using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchResultItemType")]
internal sealed class GetResultItemType : SPGetCmdletBase<ResultItemType>
{
	private ISearchSiteAdministrationServiceApplication searchApp;

	[Parameter(Mandatory = false, Position = 0)]
	public ResultItemTypePipeBind Identity
	{
		get
		{
			return (ResultItemTypePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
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

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
	public SearchServiceApplicationProxyPipeBind SearchApplicationProxy { get; set; }

	[Alias(new string[] { "o" })]
	[Parameter(Mandatory = true)]
	public SearchObjectOwner Owner { get; set; }

	protected override void InternalValidate()
	{
		if (SearchApplicationProxy != null)
		{
			searchApp = (ISearchSiteAdministrationServiceApplication)(object)((SPCmdletPipeBind<SearchServiceApplicationProxy>)SearchApplicationProxy).Read();
		}
		else if (SearchApplication != null)
		{
			searchApp = (ISearchSiteAdministrationServiceApplication)(object)((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		}
		if (Identity != null)
		{
			base.DataObject = Identity.Read(searchApp, Owner);
		}
	}

	protected override IEnumerable<ResultItemType> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			yield return base.DataObject;
			yield break;
		}
		if (searchApp == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		ResultItemTypeManager typeManager = new ResultItemTypeManager(searchApp);
		ICollection<ResultItemType> types = typeManager.GetResultItemTypes((int?)null, (Guid?)null, Owner, true);
		foreach (ResultItemType item in types)
		{
			yield return item;
		}
	}
}
