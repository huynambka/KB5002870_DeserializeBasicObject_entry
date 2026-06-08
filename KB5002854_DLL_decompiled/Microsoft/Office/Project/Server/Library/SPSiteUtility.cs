using System;
using System.IO;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.Library;

public static class SPSiteUtility
{
	internal static bool DoActionForPwaWeb(SPSite site, Action<SPWeb> action)
	{
		if (site.RootWeb.WebTemplateId == 6221)
		{
			action(site.RootWeb);
			return true;
		}
		foreach (SPWebInfo item in site.AllWebs.WebsInfo)
		{
			try
			{
				if (item.WebTemplateId == 6221)
				{
					SPWeb val = site.AllWebs[item.Id];
					try
					{
						action(val);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					return true;
				}
			}
			catch (FileNotFoundException)
			{
			}
		}
		return false;
	}

	internal static string GetPwaWebServerRelativeUrl(SPSite site)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SPSite val = new SPSite(site.ID, site.Zone, SPUserToken.SystemAccount);
		try
		{
			string serverRelativeUrl = null;
			DoActionForPwaWeb(val, delegate(SPWeb pwaWeb)
			{
				serverRelativeUrl = pwaWeb.ServerRelativeUrl;
			});
			return serverRelativeUrl;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
