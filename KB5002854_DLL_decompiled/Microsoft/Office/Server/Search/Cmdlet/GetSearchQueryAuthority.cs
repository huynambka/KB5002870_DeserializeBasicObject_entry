using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchQueryAuthority")]
internal sealed class GetSearchQueryAuthority : SPGetCmdletBase<AuthorityPage>
{
	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = false, Position = 0)]
	public AuthorityPagePipeBind Identity
	{
		get
		{
			return (AuthorityPagePipeBind)((SPCmdlet)this).Fields["Identity"];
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

	protected override IEnumerable<AuthorityPage> RetrieveDataObjects()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		if (base.DataObject != null)
		{
			return (IEnumerable<AuthorityPage>)(object)new AuthorityPage[1] { base.DataObject };
		}
		Ranking val = new Ranking(searchApp, (RankingFilter)0, Owner);
		return (IEnumerable<AuthorityPage>)((RankingManager)val).AuthorityPages;
	}
}
