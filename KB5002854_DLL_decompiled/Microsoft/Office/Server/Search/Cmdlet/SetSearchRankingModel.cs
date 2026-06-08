using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchRankingModel", SupportsShouldProcess = true)]
internal sealed class SetSearchRankingModel : SPSetCmdletBase<RankingModel>
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public RankingModelPipeBind Identity
	{
		get
		{
			return (RankingModelPipeBind)((SPCmdlet)this).Fields["Identity"];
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

	[Alias(new string[] { "o" })]
	[Parameter(Mandatory = true)]
	public SearchObjectOwner Owner { get; set; }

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

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(SearchApplication, Owner);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override void UpdateDataObject()
	{
		base.DataObject.RankingModelXML = RankingModelXML;
		base.DataObject.Update();
	}
}
