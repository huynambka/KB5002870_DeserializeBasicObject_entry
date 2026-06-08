using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

internal static class SiteToDatabaseMapper
{
	private static Dictionary<string, DatabaseWithTime> s_SiteToDatabase = new Dictionary<string, DatabaseWithTime>();

	public static string GetContentDatabase(string strSiteID, CSTS3Helper helper, string strSiteURL)
	{
		DatabaseWithTime value;
		lock (s_SiteToDatabase)
		{
			if (s_SiteToDatabase.TryGetValue(strSiteID, out value))
			{
				if (DateTime.UtcNow.Subtract(value.CreateTime).CompareTo(TimeSpan.FromSeconds(600.0)) < 0)
				{
					return value.ContentDatabaseID;
				}
				ULS.SendTraceTag(4072349u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Medium, "Site {0} too old in the cache", strSiteURL);
			}
		}
		Initialize(helper, strSiteURL);
		lock (s_SiteToDatabase)
		{
			if (s_SiteToDatabase.TryGetValue(strSiteID, out value))
			{
				return value.ContentDatabaseID;
			}
			throw new CrawlException("Cannot retrieve content DB for the site collection");
		}
	}

	private static void Initialize(CSTS3Helper helper, string strSiteURL)
	{
		uint num = 0u;
		num = helper.GetContentDatabases(strSiteURL, "", out var vContentDatabases);
		if (num != 0)
		{
			helper.GetLastError(out var strLastError);
			ULS.SendTraceTag(4072350u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "SiteData fails to enumerate content DBs for web application {0} Error {1} {2}", strSiteURL, num, strLastError);
			return;
		}
		for (int i = 0; i < vContentDatabases.Length; i++)
		{
			num = helper.GetSites(strSiteURL, vContentDatabases[i].ID, "", out var vSites);
			if (num != 0)
			{
				helper.GetLastError(out var strLastError2);
				ULS.SendTraceTag(4072351u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "SiteData fails to enumerate sites in content DB {0} {1} Error {2} {3}", strSiteURL, vContentDatabases[i].ID, num, strLastError2);
				continue;
			}
			lock (s_SiteToDatabase)
			{
				for (int j = 0; j < vSites.Length; j++)
				{
					DatabaseWithTime value = new DatabaseWithTime(vContentDatabases[i].ID);
					s_SiteToDatabase[vSites[j].ID] = value;
				}
			}
		}
	}
}
