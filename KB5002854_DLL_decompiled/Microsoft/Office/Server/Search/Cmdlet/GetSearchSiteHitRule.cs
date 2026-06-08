using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchSiteHitRule")]
internal sealed class GetSearchSiteHitRule : SPGetCmdletBase<SiteHitRule>
{
	private SearchService searchService;

	[Parameter(Mandatory = false, Position = 0)]
	public SiteHitRulePipeBind Identity
	{
		get
		{
			return (SiteHitRulePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
	public SearchServicePipeBind SearchService
	{
		get
		{
			return (SearchServicePipeBind)((SPCmdlet)this).Fields["SearchService"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchService"] = value;
		}
	}

	protected override void InternalValidate()
	{
		if (SearchService != null)
		{
			searchService = ((SPCmdletPipeBind<SearchService>)SearchService).Read();
		}
		else
		{
			SPFarm val = DataUtility.ResolveFarm();
			searchService = SearchService.GetService(val);
		}
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchService);
		}
	}

	protected override IEnumerable<SiteHitRule> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			return (IEnumerable<SiteHitRule>)(object)new SiteHitRule[1] { base.DataObject };
		}
		return (IEnumerable<SiteHitRule>)searchService.SiteHitRules;
	}
}
