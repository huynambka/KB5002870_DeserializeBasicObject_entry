using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal static class WikiPageWebPartSaver
{
	private static readonly string s_rxWebParts = "ms-rtestate-read [0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}";

	internal static string s_wikiWebPartPlaceHolder = "<div class=\"ms-rtestate-read ms-rte-wpbox\"><div class=\"ms-rtestate-read ";

	private static string RemoveWebpartsRenderingCore(IDictionary<string, System.Web.UI.WebControls.WebParts.WebPart> mpid2wp, string newWebPartId, string strHtml)
	{
		MatchCollection matchCollection = Regex.Matches(strHtml, s_rxWebParts);
		int num = 0;
		char[] array = strHtml.ToCharArray();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Match item in matchCollection)
		{
			int i;
			for (i = item.Index; i < array.Length && array[i] != '>'; i++)
			{
			}
			i++;
			stringBuilder.Append(array, num, i - num);
			string text = item.Value.Substring(17);
			string text2 = "g_" + text.Replace("-", "_");
			if (mpid2wp.ContainsKey(text2) || text2 == newWebPartId)
			{
				int num2 = strHtml.IndexOf("vid_" + text, i, StringComparison.Ordinal);
				if (num2 >= 0)
				{
					i = strHtml.LastIndexOf("</div>", num2, StringComparison.OrdinalIgnoreCase);
				}
			}
			num = i;
		}
		if (num < array.Length)
		{
			stringBuilder.Append(array, num, array.Length - num);
		}
		return stringBuilder.ToString();
	}

	internal static string RemoveWebPartsRendering(SPWebPartManager mgr, string strHtml)
	{
		if (mgr == null)
		{
			return strHtml;
		}
		WebPartZone webPartZone = mgr.FindWikiWebPartZone();
		WebPartCollection webPartCollection = null;
		if (webPartZone == null)
		{
			return strHtml;
		}
		string newWebPartId = null;
		if (mgr.Page != null && mgr.Page.Request != null)
		{
			Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(mgr.Page.Request, "_wpcmWpid", SPRequestParameterSource.Form);
			if (guid.HasValue)
			{
				newWebPartId = Utility.StorageKeyToID(guid.Value);
			}
		}
		webPartCollection = webPartZone.WebParts;
		IDictionary<string, System.Web.UI.WebControls.WebParts.WebPart> dictionary = new Dictionary<string, System.Web.UI.WebControls.WebParts.WebPart>();
		foreach (System.Web.UI.WebControls.WebParts.WebPart item in webPartCollection)
		{
			dictionary[item.ID] = item;
		}
		return RemoveWebpartsRenderingCore(dictionary, newWebPartId, strHtml);
	}

	internal static string RemoveWebPartPlaceHolder(string str, Guid wpid)
	{
		string value = wpid.ToString();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(s_wikiWebPartPlaceHolder);
		stringBuilder.Append(value);
		stringBuilder.Append("\" id=\"div_");
		stringBuilder.Append(value);
		int num = str.IndexOf(stringBuilder.ToString(), StringComparison.Ordinal);
		if (num < 0)
		{
			return str;
		}
		stringBuilder.Length = 0;
		stringBuilder.Append("vid_");
		stringBuilder.Append(value);
		int num2 = str.IndexOf(stringBuilder.ToString(), StringComparison.Ordinal) + stringBuilder.Length;
		if (num2 > 0)
		{
			num2 = str.IndexOf("</div>", num2, StringComparison.Ordinal) + 6;
		}
		if (num2 > 0)
		{
			num2 = str.IndexOf("</div>", num2, StringComparison.Ordinal) + 6;
		}
		if (num > 0 && num2 > num)
		{
			stringBuilder.Length = 0;
			stringBuilder.Append(str, 0, num);
			stringBuilder.Append(str, num2, str.Length - num2);
			return stringBuilder.ToString();
		}
		return str;
	}

	internal static bool ShouldRichTextFieldIgnoreWebPartDeletion(Page p)
	{
		object obj = p.Items["ShouldRichTextFieldIgnoreWebPartDeletion"];
		if (obj is bool)
		{
			return (bool)obj;
		}
		return false;
	}

	private static void SetShouldRichTextFieldIgnoreWebPartDeletion(Page p, bool ignore)
	{
		p.Items["ShouldRichTextFieldIgnoreWebPartDeletion"] = ignore;
	}

	internal static int SaveWebPartsInRichText(SPWebPartManager wpmgr)
	{
		string value = SPRequestParameterUtility.GetValue<string>(wpmgr.Page.Request, "wpcmVal", SPRequestParameterSource.Form);
		SetShouldRichTextFieldIgnoreWebPartDeletion(wpmgr.Page, ignore: true);
		try
		{
			string[] array = value.Split(new string[1] { "$$__WPCM__$$" }, StringSplitOptions.None);
			string[] array2 = array;
			foreach (string strWpc in array2)
			{
				SaveWebPart(wpmgr, strWpc);
			}
		}
		finally
		{
			SetShouldRichTextFieldIgnoreWebPartDeletion(wpmgr.Page, ignore: false);
		}
		return 0;
	}

	private static void SaveWebPart(SPWebPartManager wpmgr, string strWpc)
	{
		int num = strWpc.IndexOf("#", StringComparison.Ordinal);
		if (num >= 0)
		{
			string s = strWpc.Substring(0, num);
			string strXml = strWpc.Substring(num + 1);
			int num2 = int.Parse(s, CultureInfo.InvariantCulture);
			int num3 = num2;
			if (num3 == 4)
			{
				DeleteWebPart(wpmgr, strXml);
			}
		}
	}

	private static void DeleteWebPart(SPWebPartManager wpmgr, string strXml)
	{
		Guid storageKey = new Guid(strXml);
		string iD = Utility.StorageKeyToID(storageKey);
		System.Web.UI.WebControls.WebParts.WebPart webPart = wpmgr.FindWebPartByID(iD);
		if (webPart != null)
		{
			wpmgr.DeleteWebPart(webPart);
		}
	}
}
