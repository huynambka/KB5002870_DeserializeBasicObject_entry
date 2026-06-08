using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchQuerySuggestionCandidates")]
internal sealed class GetSearchQuerySuggestionCandidates : SPGetCmdletBase<string>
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

	[Alias(new string[] { "o" })]
	[Parameter(Mandatory = true)]
	public SearchObjectOwner Owner { get; set; }

	[Parameter(Mandatory = false)]
	public Guid SourceId
	{
		get
		{
			if (((SPCmdlet)this).Fields["SourceId"] == null)
			{
				return Guid.Empty;
			}
			return (Guid)((SPCmdlet)this).Fields["SourceId"];
		}
		set
		{
			((SPCmdlet)this).Fields["SourceId"] = value;
		}
	}

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
	}

	protected override IEnumerable<string> RetrieveDataObjects()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		if (base.DataObject != null)
		{
			return new string[1] { base.DataObject };
		}
		Ranking val = new Ranking(searchApp, (RankingFilter)0, Owner);
		return ((RankingManager)val).GetQuerySuggestionCandidates(SourceId);
	}
}
