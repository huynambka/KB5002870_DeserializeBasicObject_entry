using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

internal class ScriptSafeLoader
{
	private const string ExternalDomainsProperty = "__ScriptSafeDomains";

	private const string InternalPagesProperty = "__ScriptSafeInternalPages";

	private const string AllowExternalEmbeddingProperty = "__AllowExternalEmbedding";

	private const string ScriptSafeRecordsCacheKey = "SP-ScriptSafeRecords-";

	private const string ScriptSafeSettingCacheKey = "SP-ScriptSafeSetting-";

	private static readonly Guid customizedDomainImprovementSafeKillSwitch = new Guid("{20736DE8-17C0-42A0-A02F-C913A05CADEE}");

	internal static List<string> LoadValues(SPSite site, ScriptSafeRecordTypes type)
	{
		string text = ((type == ScriptSafeRecordTypes.InternalPage) ? "__ScriptSafeInternalPages" : "__ScriptSafeDomains");
		try
		{
			List<string> list = GetCacheEntry<List<string>>("SP-ScriptSafeRecords-" + text + site.ID, null);
			if (list == null)
			{
				list = LoadListFromProperty(site, type, text);
				AddCacheEntry("SP-ScriptSafeRecords-" + text + site.ID, list);
			}
			return list ?? new List<string>();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(70934u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unexpected error when creating the Script safe list from property {0} in site {1}. Details: {2}", text, site.ID, ex.ToString());
			throw;
		}
	}

	internal static void UpdateItems(SPSite site, List<string> values, ScriptSafeRecordTypes type)
	{
		string text = ((type == ScriptSafeRecordTypes.InternalPage) ? "__ScriptSafeInternalPages" : "__ScriptSafeDomains");
		bool allowUnsafeUpdates = site.AllowUnsafeUpdates;
		try
		{
			site.RootWeb.AllowUnsafeUpdates = true;
			site.RootWeb.AllProperties[text] = CreateStringFromList(values);
			site.RootWeb.Update();
		}
		finally
		{
			site.RootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		RemoveCacheEntry("SP-ScriptSafeRecords-" + text + site.ID);
	}

	internal static ScriptSafeExternalEmbedding GetExternalEmbedding(SPSite site)
	{
		try
		{
			object cacheEntry = GetCacheEntry<object>("SP-ScriptSafeSetting-" + site.ID, null);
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
					SetExternalEmbedding(elevatedSite, result);
				}
			}
			catch (InvalidCastException)
			{
			}
		});
		AddCacheEntry("SP-ScriptSafeSetting-" + site.ID, result);
		return result;
	}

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
		RemoveCacheEntry("SP-ScriptSafeSetting-" + site.ID);
	}

	private static void RemoveCacheEntry(string key)
	{
		HttpContext.Current?.Items.Remove(key);
	}

	private static void AddCacheEntry<T>(string key, T value)
	{
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			current.Items[key] = value;
		}
	}

	private static T GetCacheEntry<T>(string key, T defaultValue)
	{
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			object obj = current.Items[key];
			if (obj != null)
			{
				try
				{
					return (T)obj;
				}
				catch (InvalidCastException)
				{
				}
			}
		}
		return defaultValue;
	}

	private static List<string> LoadListFromProperty(SPSite site, ScriptSafeRecordTypes type, string propertyToRead)
	{
		ULS.SendTraceTag(70929u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Loading script safe records from property {0} for site {1}", propertyToRead, site.ID);
		List<string> result = null;
		SPSecurity.RunWithElevatedSiteAndWeb(site.RootWeb, delegate(SPSite elevatedSite, SPWeb web)
		{
			string text = web.AllProperties[propertyToRead] as string;
			bool flag = SPKillSwitch.IsActivated(customizedDomainImprovementSafeKillSwitch, "07/15/2017", "Use customized domain allow list with more rules.");
			if (text != null && (flag || site.RootWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages) || type == ScriptSafeRecordTypes.CustomizedExternalDomain))
			{
				result = CreateListFromString(text);
			}
			else
			{
				ULS.SendTraceTag(70933u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Script safe property {0} was not found in site {1}... Creating it", propertyToRead, site.ID);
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
				web.AllProperties[propertyToRead] = CreateStringFromList(result);
			}
		});
		ULS.SendTraceTag(131363u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Script safe list loaded from property {0} in site {1} with {1} value(s).", propertyToRead, site.ID, result.Count);
		return result;
	}

	private static List<string> CreateListFromString(string value)
	{
		return value.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries).ToList();
	}

	private static string CreateStringFromList(IEnumerable<string> values)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string value in values)
		{
			stringBuilder.Append(value);
			stringBuilder.Append(';');
		}
		return stringBuilder.ToString();
	}
}
