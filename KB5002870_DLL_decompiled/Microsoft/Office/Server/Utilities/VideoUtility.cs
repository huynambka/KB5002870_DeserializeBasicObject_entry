using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

internal static class VideoUtility
{
	internal static string GetVideoEmbedSource(SPListItem item, bool autoplay = true)
	{
		if (item == null)
		{
			return string.Empty;
		}
		SPList parentList = item.ParentList;
		SPWeb parentWeb = parentList.ParentWeb;
		SPSite site = parentWeb.Site;
		Guid uniqueId = item.UniqueId;
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("site", site.ID.ToString("N", CultureInfo.InvariantCulture));
		nameValueCollection.Add("web", parentWeb.ID.ToString("N", CultureInfo.InvariantCulture));
		nameValueCollection.Add("folder", uniqueId.ToString("N", CultureInfo.InvariantCulture));
		if (autoplay)
		{
			nameValueCollection.Add("auto", "1");
		}
		return SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "videoembedplayer.aspx" + ToQueryString(nameValueCollection, appendToExistingQueryString: false));
	}

	internal static string ToQueryString(NameValueCollection nvc, bool appendToExistingQueryString)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
		{
			appendToExistingQueryString ? "&" : "?",
			string.Join("&", Array.ConvertAll(nvc.AllKeys, (string key) => string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2]
			{
				HttpUtility.UrlEncode(key),
				SPHttpUtility.UrlKeyValueEncode(nvc[key])
			})))
		});
	}

	internal static bool IsVideoSet(string progID)
	{
		return "Sharepoint.VideoSet".Equals(progID, StringComparison.OrdinalIgnoreCase);
	}

	internal static Uri GetDefaultRendition(SPListItem videoSet)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		Uri result = null;
		string text = ((SPItem)videoSet)["VideoSetDefaultEncoding"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			SPFieldUrlValue val = new SPFieldUrlValue(text);
			result = new Uri(val.Url);
		}
		return result;
	}
}
