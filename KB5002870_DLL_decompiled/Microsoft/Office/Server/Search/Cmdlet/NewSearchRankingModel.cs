using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchRankingModel", SupportsShouldProcess = true)]
internal sealed class NewSearchRankingModel : SPNewCmdletBase<RankingModel>
{
	private SearchServiceApplication searchApp;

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

	[Parameter(Mandatory = true)]
	public string RankingModelXML
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["RankingModelXML"];
		}
		set
		{
			((SPCmdlet)this).Fields["RankingModelXML"] = value;
		}
	}

	[Alias(new string[] { "o" })]
	[Parameter(Mandatory = true)]
	public SearchObjectOwner Owner { get; set; }

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
	}

	protected override RankingModel CreateDataObject()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		Ranking val = new Ranking(searchApp, (RankingFilter)0, Owner);
		return ((RankingManager)val).RankingModels.CreateFromXML(RankingModelXML);
	}
}
