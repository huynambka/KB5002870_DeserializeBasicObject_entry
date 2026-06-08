using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchQueryDemoted")]
internal sealed class GetSearchQueryDemoted : SPGetCmdletBase<DemotedSite>
{
	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = false, Position = 0)]
	public DemotedPipeBind Identity
	{
		get
		{
			return (DemotedPipeBind)((SPCmdlet)this).Fields["Identity"];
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
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication, Owner);
		}
	}

	protected override IEnumerable<DemotedSite> RetrieveDataObjects()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		if (base.DataObject != null)
		{
			return (IEnumerable<DemotedSite>)(object)new DemotedSite[1] { base.DataObject };
		}
		Ranking val = new Ranking(searchApp, (RankingFilter)0, Owner);
		return (IEnumerable<DemotedSite>)((RankingManager)val).DemotedSites;
	}
}
