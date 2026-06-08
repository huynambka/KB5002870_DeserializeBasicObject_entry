using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x020015D0 RID: 5584
	internal class ScriptSafeLoader
	{
		// Token: 0x0600E3DF RID: 58335 RVA: 0x00599130 File Offset: 0x00597330
		internal static List<string> LoadValues(SPSite site, ScriptSafeRecordTypes type)
		{
			string text = ((type == ScriptSafeRecordTypes.InternalPage) ? "__ScriptSafeInternalPages" : "__ScriptSafeDomains");
			List<string> list2;
			try
			{
				List<string> list = ScriptSafeLoader.GetCacheEntry<List<string>>("SP-ScriptSafeRecords-" + text + site.ID, null);
				if (list == null)
				{
					list = ScriptSafeLoader.LoadListFromProperty(site, type, text);
					ScriptSafeLoader.AddCacheEntry<List<string>>("SP-ScriptSafeRecords-" + text + site.ID, list);
				}
				list2 = list ?? new List<string>();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(70934U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unexpected error when creating the Script safe list from property {0} in site {1}. Details: {2}", new object[]
				{
					text,
					site.ID,
					ex.ToString()
				});
				throw;
			}
			return list2;
		}

		// Token: 0x0600E3E0 RID: 58336 RVA: 0x005991F4 File Offset: 0x005973F4
		internal static void UpdateItems(SPSite site, List<string> values, ScriptSafeRecordTypes type)
		{
			string text = ((type == ScriptSafeRecordTypes.InternalPage) ? "__ScriptSafeInternalPages" : "__ScriptSafeDomains");
			bool allowUnsafeUpdates = site.AllowUnsafeUpdates;
			try
			{
				site.RootWeb.AllowUnsafeUpdates = true;
				site.RootWeb.AllProperties[text] = ScriptSafeLoader.CreateStringFromList(values);
				site.RootWeb.Update();
			}
			finally
			{
				site.RootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			ScriptSafeLoader.RemoveCacheEntry("SP-ScriptSafeRecords-" + text + site.ID);
		}

		// Token: 0x0600E3E1 RID: 58337 RVA: 0x005992DC File Offset: 0x005974DC
		internal static ScriptSafeExternalEmbedding GetExternalEmbedding(SPSite site)
		{
			try
			{
				object cacheEntry = ScriptSafeLoader.GetCacheEntry<object>("SP-ScriptSafeSetting-" + site.ID, null);
				if (cacheEntry != null)
				{
					return (ScriptSafeExternalEmbedding)cacheEntry;
				}
			}
			catch (InvalidCastException)
			{
			}
			ScriptSafeExternalEmbedding result = ScriptSafeExternalEmbedding.AllowedDomains;
			SPSecurity.RunWithElevatedSiteAndWeb(site.RootWeb, delegate(SPSite elevatedSite, SPWeb web)
			{
				try
				{
					object obj = web.AllProperties["__AllowExternalEmbedding"];
					if (obj != null)
					{
						result = (ScriptSafeExternalEmbedding)obj;
					}
					else
					{
						ScriptSafeLoader.SetExternalEmbedding(elevatedSite, result);
					}
				}
				catch (InvalidCastException)
				{
				}
			});
			ScriptSafeLoader.AddCacheEntry<ScriptSafeExternalEmbedding>("SP-ScriptSafeSetting-" + site.ID, result);
			return result;
		}

		// Token: 0x0600E3E2 RID: 58338 RVA: 0x00599374 File Offset: 0x00597574
		internal static void SetExternalEmbedding(SPSite site, ScriptSafeExternalEmbedding value)
		{
			bool allowUnsafeUpdates = site.RootWeb.AllowUnsafeUpdates;
			try
			{
				site.RootWeb.AllowUnsafeUpdates = true;
				site.RootWeb.AllProperties["__AllowExternalEmbedding"] = (int)value;
				site.RootWeb.Update();
			}
			finally
			{
				site.RootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			ScriptSafeLoader.RemoveCacheEntry("SP-ScriptSafeSetting-" + site.ID);
		}

		// Token: 0x0600E3E3 RID: 58339 RVA: 0x005993F8 File Offset: 0x005975F8
		private static void RemoveCacheEntry(string key)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.Items.Remove(key);
			}
		}

		// Token: 0x0600E3E4 RID: 58340 RVA: 0x0059941C File Offset: 0x0059761C
		private static void AddCacheEntry<T>(string key, T value)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.Items[key] = value;
			}
		}

		// Token: 0x0600E3E5 RID: 58341 RVA: 0x00599444 File Offset: 0x00597644
		private static T GetCacheEntry<T>(string key, T defaultValue)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				object obj = httpContext.Items[key];
				if (obj != null)
				{
					try
					{
						return (T)((object)obj);
					}
					catch (InvalidCastException)
					{
					}
					return defaultValue;
				}
			}
			return defaultValue;
		}

		// Token: 0x0600E3E6 RID: 58342 RVA: 0x00599748 File Offset: 0x00597948
		private static List<string> LoadListFromProperty(SPSite site, ScriptSafeRecordTypes type, string propertyToRead)
		{
			ULS.SendTraceTag(70929U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Loading script safe records from property {0} for site {1}", new object[] { propertyToRead, site.ID });
			List<string> result = null;
			SPSecurity.RunWithElevatedSiteAndWeb(site.RootWeb, delegate(SPSite elevatedSite, SPWeb web)
			{
				string text = web.AllProperties[propertyToRead] as string;
				bool flag = SPKillSwitch.IsActivated(ScriptSafeLoader.customizedDomainImprovementSafeKillSwitch, "07/15/2017", "Use customized domain allow list with more rules.");
				if (text != null && (flag || site.RootWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages) || type == ScriptSafeRecordTypes.CustomizedExternalDomain))
				{
					result = ScriptSafeLoader.CreateListFromString(text);
					return;
				}
				ULS.SendTraceTag(70933U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Script safe property {0} was not found in site {1}... Creating it", new object[] { propertyToRead, site.ID });
				result = new List<string>();
				if (type == ScriptSafeRecordTypes.ExternalDomain || (!flag && type == ScriptSafeRecordTypes.CustomizedExternalDomain))
				{
					result.Add("youtube.com");
					result.Add("youtube-nocookie.com");
					result.Add("player.vimeo.com");
					result.Add("bing.com");
					result.Add("office.microsoft.com");
					result.Add("officeclient.microsoft.com");
					result.Add("store.office.com");
					result.Add("skydrive.live.com");
					result.Add("powerbi.com");
					result.Add("sway.com");
					result.Add("docs.com");
					result.Add("microsoftstream.com");
					result.Add("powerapps.com");
					result.Add("flow.microsoft.com");
					result.Add("app.smartsheet.com");
					result.Add("publish.smartsheet.com");
					result.Add("www.slideshare.net");
					result.Add("youtu.be");
					result.Add("read.amazon.com");
					result.Add("onedrive.live.com");
					result.Add("www.microsoft.com");
					result.Add("forms.office365.us");
					result.Add("support.office.com");
					result.Add("embed.ted.com");
					result.Add("channel9.msdn.com");
					result.Add("forms.office.com");
					result.Add("videoplayercdn.osi.office.net");
				}
				else if (type == ScriptSafeRecordTypes.InternalPage)
				{
					result.Add("WopiFrame.aspx");
				}
				web.AllProperties[propertyToRead] = ScriptSafeLoader.CreateStringFromList(result);
			});
			ULS.SendTraceTag(131363U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Script safe list loaded from property {0} in site {1} with {1} value(s).", new object[] { propertyToRead, site.ID, result.Count });
			return result;
		}

		// Token: 0x0600E3E7 RID: 58343 RVA: 0x00599820 File Offset: 0x00597A20
		private static List<string> CreateListFromString(string value)
		{
			return value.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries).ToList<string>();
		}

		// Token: 0x0600E3E8 RID: 58344 RVA: 0x00599848 File Offset: 0x00597A48
		private static string CreateStringFromList(IEnumerable<string> values)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in values)
			{
				stringBuilder.Append(text);
				stringBuilder.Append(';');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04008F5D RID: 36701
		private const string ExternalDomainsProperty = "__ScriptSafeDomains";

		// Token: 0x04008F5E RID: 36702
		private const string InternalPagesProperty = "__ScriptSafeInternalPages";

		// Token: 0x04008F5F RID: 36703
		private const string AllowExternalEmbeddingProperty = "__AllowExternalEmbedding";

		// Token: 0x04008F60 RID: 36704
		private const string ScriptSafeRecordsCacheKey = "SP-ScriptSafeRecords-";

		// Token: 0x04008F61 RID: 36705
		private const string ScriptSafeSettingCacheKey = "SP-ScriptSafeSetting-";

		// Token: 0x04008F62 RID: 36706
		private static readonly Guid customizedDomainImprovementSafeKillSwitch = new Guid("{20736DE8-17C0-42A0-A02F-C913A05CADEE}");
	}
}
