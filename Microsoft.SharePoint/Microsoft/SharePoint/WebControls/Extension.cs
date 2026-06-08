using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D8E RID: 3470
	internal static class Extension
	{
		// Token: 0x060095D3 RID: 38355 RVA: 0x004039E8 File Offset: 0x00401BE8
		internal static string ToQueryString(this NameValueCollection queryParams, bool includeLeadingQuestionMark = false)
		{
			List<string> list = new List<string>();
			foreach (string text in queryParams.AllKeys)
			{
				string text2 = HttpUtility.UrlEncode(queryParams[text]);
				string text3 = string.Format("{0}={1}", text, text2);
				list.Add(text3);
			}
			string text4 = string.Join("&", list);
			if (includeLeadingQuestionMark)
			{
				text4 = "?" + text4;
			}
			return text4;
		}
	}
}
