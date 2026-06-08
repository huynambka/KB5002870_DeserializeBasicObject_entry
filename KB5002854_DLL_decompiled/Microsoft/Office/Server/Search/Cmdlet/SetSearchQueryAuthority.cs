using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchQueryAuthority", SupportsShouldProcess = true)]
internal sealed class SetSearchQueryAuthority : SPSetCmdletBase<AuthorityPage>
{
	private SearchServiceApplication searchApp;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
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

	[Alias(new string[] { "l" })]
	[Parameter(Mandatory = false)]
	public float? Level
	{
		get
		{
			return (float?)((SPCmdlet)this).Fields["Level"];
		}
		set
		{
			float? num = value;
			if (num.GetValueOrDefault() >= 0f && num.HasValue && value <= 2f)
			{
				((SPCmdlet)this).Fields["Level"] = value;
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		Ranking val = new Ranking(searchApp, (RankingFilter)0, Owner);
		Uri url = base.DataObject.Url;
		float num = base.DataObject.Level;
		if (Level.HasValue)
		{
			num = Level.Value;
		}
		base.DataObject.Delete();
		base.DataObject = ((RankingManager)val).AuthorityPages.Create(url, num);
		((RankingManager)val).AuthorityPages.Refresh();
	}
}
