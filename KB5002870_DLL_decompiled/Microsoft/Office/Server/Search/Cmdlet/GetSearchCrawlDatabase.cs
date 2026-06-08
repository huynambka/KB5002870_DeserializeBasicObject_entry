using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchCrawlDatabase")]
internal sealed class GetSearchCrawlDatabase : SPGetCmdletBase<CrawlStore>
{
	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = false, Position = 0)]
	public CrawlStorePipeBind Identity
	{
		get
		{
			return (CrawlStorePipeBind)((SPCmdlet)this).Fields["Identity"];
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

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication);
		}
	}

	protected override IEnumerable<CrawlStore> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			return (IEnumerable<CrawlStore>)(object)new CrawlStore[1] { base.DataObject };
		}
		return (IEnumerable<CrawlStore>)searchApp.CrawlStores;
	}
}
