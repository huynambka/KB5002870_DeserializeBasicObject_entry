using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class DemotedPipeBind : SPCmdletPipeBind<DemotedSite>
{
	private Uri url;

	private DemotedSite pipedObject;

	public DemotedPipeBind(string stringValue)
	{
		url = new Uri(stringValue);
	}

	public DemotedPipeBind(DemotedSite inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(DemotedSite demotedSite)
	{
		url = demotedSite.Url;
		pipedObject = demotedSite;
	}

	public override DemotedSite Read()
	{
		return pipedObject;
	}

	public DemotedSite Read(SearchServiceApplicationPipeBind searchAppPipeBind, SearchObjectOwner owner)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		if (pipedObject != null)
		{
			return pipedObject;
		}
		SearchServiceApplication val = null;
		if (searchAppPipeBind != null)
		{
			val = ((SPCmdletPipeBind<SearchServiceApplication>)searchAppPipeBind).Read();
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		Ranking val2 = new Ranking(val, (RankingFilter)0, owner);
		return ((RankingManager)val2).DemotedSites[url];
	}
}
