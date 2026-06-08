using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class DemotedSiteCollection : IEnumerable<DemotedSite>, IEnumerable
{
	private List<DemotedSite> demotedSites;

	internal RankingManager parent;

	public int Count => demotedSites.Count;

	public DemotedSite this[int index] => demotedSites[index];

	public DemotedSite this[Uri url]
	{
		get
		{
			string message;
			if (url != null)
			{
				foreach (DemotedSite demotedSite in demotedSites)
				{
					if (string.Equals(url.AbsoluteUri, demotedSite.Url.AbsoluteUri, StringComparison.OrdinalIgnoreCase))
					{
						return demotedSite;
					}
				}
				ULS.SendTraceTag(1684878137u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "DemotedSite not found: {0}", "<PII url>");
				message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundExceptionMessage), new object[1] { url.ToString() });
			}
			else
			{
				ULS.SendTraceTag(1684878177u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "(null) is not a valid url for a Demoted Site");
				message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundExceptionMessage), new object[1] { string.Empty });
			}
			throw new KeyNotFoundException(message);
		}
	}

	internal DemotedSiteCollection(RankingManager parent)
	{
		demotedSites = new List<DemotedSite>();
		this.parent = parent;
		RefreshDemotedSitesList();
	}

	private void RefreshDemotedSitesList()
	{
		List<DemotedSite> list = parent.GetDemotedSites();
		List<DemotedSite> list2 = new List<DemotedSite>();
		foreach (DemotedSite newDemotedSite in list)
		{
			newDemotedSite.parent = this;
			List<DemotedSite> list3 = demotedSites;
			Predicate<DemotedSite> match = (DemotedSite s) => s.Url == newDemotedSite.Url;
			DemotedSite demotedSite = list3.Find(match);
			if (demotedSite != null)
			{
				list2.Add(demotedSite);
			}
			else
			{
				list2.Add(newDemotedSite);
			}
		}
		demotedSites = list2;
	}

	internal void Remove(DemotedSite demotedSite)
	{
		parent.DeleteDemotedSite(demotedSite.Url.OriginalString);
		demotedSites.Remove(demotedSite);
	}

	IEnumerator<DemotedSite> IEnumerable<DemotedSite>.GetEnumerator()
	{
		return demotedSites.GetEnumerator();
	}

	public IEnumerator GetEnumerator()
	{
		return demotedSites.GetEnumerator();
	}

	public DemotedSite Create(Uri url)
	{
		string url2 = ((url != null) ? url.ToString().ToLower() : null);
		parent.AddDemotedSite(url2);
		DemotedSite demotedSite = new DemotedSite(url2, this);
		demotedSites.Add(demotedSite);
		return demotedSite;
	}
}
