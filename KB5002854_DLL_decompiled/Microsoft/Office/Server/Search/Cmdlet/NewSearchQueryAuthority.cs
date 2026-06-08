using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchQueryAuthority", SupportsShouldProcess = true)]
internal sealed class NewSearchQueryAuthority : SPNewCmdletBase<AuthorityPage>
{
	private SearchServiceApplication searchApp;

	private float level;

	[Parameter(Mandatory = true, Position = 0)]
	public string Url { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Alias(new string[] { "l" })]
	[Parameter(Mandatory = true)]
	public float Level
	{
		get
		{
			return level;
		}
		set
		{
			if (value >= 0f && value <= 2f)
			{
				level = value;
				return;
			}
			throw new Exception(StringResourceManager.GetString((LocStringId)2077));
		}
	}

	[Alias(new string[] { "o" })]
	[Parameter(Mandatory = true)]
	public SearchObjectOwner Owner { get; set; }

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
	}

	protected override AuthorityPage CreateDataObject()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		Ranking val = new Ranking(searchApp, (RankingFilter)0, Owner);
		return ((RankingManager)val).AuthorityPages.Create(new Uri(Url), Level);
	}
}
