using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing;

internal sealed class MigrationUrlMap
{
	private static Dictionary<string, string> siteUrlMap;

	private static object creationLock = new object();

	internal static Dictionary<string, string> GetUrlMap(string requestUrl)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		CodeToRunElevated val = null;
		CommonUtilities.ConfirmNotNullOrEmptyString(requestUrl, "requestUrl");
		if (siteUrlMap == null)
		{
			lock (creationLock)
			{
				if (siteUrlMap == null)
				{
					ULS.SendTraceTag(909260149u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Initializes Migration URL map. Triggered by request url {0}", requestUrl);
					siteUrlMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							SPWebApplication val2 = SPWebApplication.Lookup(new Uri(requestUrl));
							if ((SPPersistedObject)(object)val2 != (SPPersistedObject)null && !(val2 is SPAdministrationWebApplication))
							{
								PopulateMapForWebApplication(val2);
							}
							ULS.SendTraceTag(909260150u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Initialization of Migration URL map is done.");
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val);
				}
			}
		}
		return siteUrlMap;
	}

	private static void PopulateMapForWebApplication(SPWebApplication webApplication)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(webApplication, "webApplication");
		SPSite val = null;
		try
		{
			foreach (SPSite item in (SPBaseCollection)webApplication.Sites)
			{
				SPSite val2 = item;
				val = val2;
				SPWeb rootWeb = val2.RootWeb;
				try
				{
					SPList val3 = null;
					try
					{
						SPListCollection lists = rootWeb.Lists;
						val3 = lists[MigrationUrlRedirection.UrlRedirectListName];
						ULS.SendTraceTag(909260151u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Site {0} is a migrated site with UrlRedirection enabled.", val2.Url);
					}
					catch (ArgumentException)
					{
						goto end_IL_0035;
					}
					Guid sourceFieldGuid = val3.Fields["Source"].Id;
					Guid destFieldGuid = val3.Fields["Destination"].Id;
					ContentIterator contentIterator = new ContentIterator();
					string key;
					contentIterator.ProcessListItems(val3, delegate(SPListItem item)
					{
						key = CommonUtilities.GetTextFieldValue(item, sourceFieldGuid);
						if (!siteUrlMap.ContainsKey(key))
						{
							siteUrlMap.Add(key, CommonUtilities.GetUrlFieldValue(item, destFieldGuid));
						}
					}, null);
					goto IL_00e3;
					end_IL_0035:;
				}
				finally
				{
					((IDisposable)rootWeb)?.Dispose();
				}
				continue;
				IL_00e3:
				if (val != null)
				{
					val.Close();
					val = null;
				}
			}
		}
		finally
		{
			if (val != null)
			{
				val.Close();
				val = null;
			}
		}
	}
}
