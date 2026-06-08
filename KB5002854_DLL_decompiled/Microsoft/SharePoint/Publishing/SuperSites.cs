using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing;

internal class SuperSites
{
	private const int averageNumSites = 4;

	private Dictionary<Guid, SPSite> superSites;

	private SuperSites()
	{
		superSites = new Dictionary<Guid, SPSite>(4);
	}

	internal SPSite Get(Guid siteId)
	{
		SPSite result = null;
		if (superSites != null && superSites.ContainsKey(siteId))
		{
			result = superSites[siteId];
		}
		return result;
	}

	private void Put(SPSite site)
	{
		if (superSites != null && site != null)
		{
			if (!superSites.ContainsKey(site.ID))
			{
				superSites[site.ID] = site;
				return;
			}
			ULS.SendTraceTag(6369624u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "SuperSite.Put failed for siteId = '{0}' because it already exists. Potential SPSite leak", site.ID);
		}
	}

	private void DisposeAll()
	{
		foreach (SPSite value in superSites.Values)
		{
			string text = string.Empty;
			try
			{
				text = value.Url;
				value.Dispose();
				ULS.SendTraceTag(6369625u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "SuperSite.DisposeAll. Site '{0}' disposed.", text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6369626u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "SuperSite.DisposeAll failed for site = '{0}' due to exception : '{1}').", text, ex);
			}
		}
	}

	internal static SPSite GetSuperSite(HttpContext context, Guid siteId, string superSiteType)
	{
		SPSite result = null;
		if (context != null && context.Items[superSiteType] is SuperSites superSites)
		{
			result = superSites.Get(siteId);
		}
		return result;
	}

	internal static void PutSuperSite(HttpContext context, SPSite site, string superSiteType)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		if (context != null)
		{
			SuperSites superSites = context.Items[superSiteType] as SuperSites;
			if (superSites == null)
			{
				superSites = new SuperSites();
				context.Items[superSiteType] = superSites;
			}
			superSites?.Put(site);
		}
	}

	internal static void DisposeAll(HttpContext context, string superSiteType)
	{
		if (context != null && context.Items[superSiteType] is SuperSites superSites)
		{
			superSites.DisposeAll();
			superSites.superSites.Clear();
		}
	}
}
