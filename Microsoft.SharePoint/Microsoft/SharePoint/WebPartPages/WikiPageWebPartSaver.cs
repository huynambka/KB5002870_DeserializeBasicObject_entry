using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FDE RID: 12254
	internal static class WikiPageWebPartSaver
	{
		// Token: 0x0601DA7F RID: 121471 RVA: 0x00A39EAC File Offset: 0x00A380AC
		private static string RemoveWebpartsRenderingCore(IDictionary<string, WebPart> mpid2wp, string newWebPartId, string strHtml)
		{
			MatchCollection matchCollection = Regex.Matches(strHtml, WikiPageWebPartSaver.s_rxWebParts);
			int num = 0;
			char[] array = strHtml.ToCharArray();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				int num2 = match.Index;
				while (num2 < array.Length && array[num2] != '>')
				{
					num2++;
				}
				num2++;
				stringBuilder.Append(array, num, num2 - num);
				string text = match.Value.Substring(17);
				string text2 = "g_" + text.Replace("-", "_");
				if (mpid2wp.ContainsKey(text2) || text2 == newWebPartId)
				{
					int num3 = strHtml.IndexOf("vid_" + text, num2, StringComparison.Ordinal);
					if (num3 >= 0)
					{
						num2 = strHtml.LastIndexOf("</div>", num3, StringComparison.OrdinalIgnoreCase);
					}
				}
				num = num2;
			}
			if (num < array.Length)
			{
				stringBuilder.Append(array, num, array.Length - num);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601DA80 RID: 121472 RVA: 0x00A39FE0 File Offset: 0x00A381E0
		internal static string RemoveWebPartsRendering(SPWebPartManager mgr, string strHtml)
		{
			if (mgr == null)
			{
				return strHtml;
			}
			WebPartZone webPartZone = mgr.FindWikiWebPartZone();
			if (webPartZone == null)
			{
				return strHtml;
			}
			string text = null;
			if (mgr.Page != null && mgr.Page.Request != null)
			{
				Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(mgr.Page.Request, "_wpcmWpid", SPRequestParameterSource.Form);
				if (guid != null)
				{
					text = Utility.StorageKeyToID(guid.Value);
				}
			}
			WebPartCollection webParts = webPartZone.WebParts;
			IDictionary<string, WebPart> dictionary = new Dictionary<string, WebPart>();
			foreach (object obj in webParts)
			{
				WebPart webPart = (WebPart)obj;
				dictionary[webPart.ID] = webPart;
			}
			return WikiPageWebPartSaver.RemoveWebpartsRenderingCore(dictionary, text, strHtml);
		}

		// Token: 0x0601DA81 RID: 121473 RVA: 0x00A3A0B4 File Offset: 0x00A382B4
		internal static string RemoveWebPartPlaceHolder(string str, Guid wpid)
		{
			string text = wpid.ToString();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(WikiPageWebPartSaver.s_wikiWebPartPlaceHolder);
			stringBuilder.Append(text);
			stringBuilder.Append("\" id=\"div_");
			stringBuilder.Append(text);
			int num = str.IndexOf(stringBuilder.ToString(), StringComparison.Ordinal);
			if (num < 0)
			{
				return str;
			}
			stringBuilder.Length = 0;
			stringBuilder.Append("vid_");
			stringBuilder.Append(text);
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

		// Token: 0x0601DA82 RID: 121474 RVA: 0x00A3A19C File Offset: 0x00A3839C
		internal static bool ShouldRichTextFieldIgnoreWebPartDeletion(Page p)
		{
			object obj = p.Items["ShouldRichTextFieldIgnoreWebPartDeletion"];
			return obj is bool && (bool)obj;
		}

		// Token: 0x0601DA83 RID: 121475 RVA: 0x00A3A1CA File Offset: 0x00A383CA
		private static void SetShouldRichTextFieldIgnoreWebPartDeletion(Page p, bool ignore)
		{
			p.Items["ShouldRichTextFieldIgnoreWebPartDeletion"] = ignore;
		}

		// Token: 0x0601DA84 RID: 121476 RVA: 0x00A3A1E4 File Offset: 0x00A383E4
		internal static int SaveWebPartsInRichText(SPWebPartManager wpmgr)
		{
			string value = SPRequestParameterUtility.GetValue<string>(wpmgr.Page.Request, "wpcmVal", SPRequestParameterSource.Form);
			WikiPageWebPartSaver.SetShouldRichTextFieldIgnoreWebPartDeletion(wpmgr.Page, true);
			try
			{
				string[] array = value.Split(new string[] { "$$__WPCM__$$" }, StringSplitOptions.None);
				foreach (string text in array)
				{
					WikiPageWebPartSaver.SaveWebPart(wpmgr, text);
				}
			}
			finally
			{
				WikiPageWebPartSaver.SetShouldRichTextFieldIgnoreWebPartDeletion(wpmgr.Page, false);
			}
			return 0;
		}

		// Token: 0x0601DA85 RID: 121477 RVA: 0x00A3A270 File Offset: 0x00A38470
		private static void SaveWebPart(SPWebPartManager wpmgr, string strWpc)
		{
			int num = strWpc.IndexOf("#", StringComparison.Ordinal);
			if (num < 0)
			{
				return;
			}
			string text = strWpc.Substring(0, num);
			string text2 = strWpc.Substring(num + 1);
			int num2 = int.Parse(text, CultureInfo.InvariantCulture);
			int num3 = num2;
			if (num3 != 4)
			{
				return;
			}
			WikiPageWebPartSaver.DeleteWebPart(wpmgr, text2);
		}

		// Token: 0x0601DA86 RID: 121478 RVA: 0x00A3A2C0 File Offset: 0x00A384C0
		private static void DeleteWebPart(SPWebPartManager wpmgr, string strXml)
		{
			Guid guid = new Guid(strXml);
			string text = Utility.StorageKeyToID(guid);
			WebPart webPart = wpmgr.FindWebPartByID(text);
			if (webPart != null)
			{
				wpmgr.DeleteWebPart(webPart);
			}
		}

		// Token: 0x04018CD8 RID: 101592
		private static readonly string s_rxWebParts = "ms-rtestate-read [0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}";

		// Token: 0x04018CD9 RID: 101593
		internal static string s_wikiWebPartPlaceHolder = "<div class=\"ms-rtestate-read ms-rte-wpbox\"><div class=\"ms-rtestate-read ";
	}
}
