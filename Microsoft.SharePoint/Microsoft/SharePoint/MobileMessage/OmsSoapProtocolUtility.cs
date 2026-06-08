using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001583 RID: 5507
	internal class OmsSoapProtocolUtility
	{
		// Token: 0x0600E160 RID: 57696 RVA: 0x0058D5C8 File Offset: 0x0058B7C8
		public void AddCookiesToHttpHeader(WebRequest webRequest, string rawCookiesAsText)
		{
			List<string> list = new List<string>();
			list.AddRange(this.ParseRawCookies(rawCookiesAsText));
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in list)
			{
				stringBuilder.Append(text);
			}
			webRequest.Headers.Add(HttpRequestHeader.Cookie, stringBuilder.ToString());
		}

		// Token: 0x0600E161 RID: 57697 RVA: 0x0058D644 File Offset: 0x0058B844
		private List<string> ParseRawCookies(string serviceTokens)
		{
			string[] array = new string[] { "\r\n" };
			string[] array2 = serviceTokens.Split(array, StringSplitOptions.RemoveEmptyEntries);
			List<string> list = new List<string>();
			string text = "Cookie:";
			foreach (string text2 in array2)
			{
				if (text2.StartsWith(text, StringComparison.InvariantCultureIgnoreCase))
				{
					list.Add(text2.Substring(text.Length).Trim());
				}
			}
			return list;
		}

		// Token: 0x04008D8D RID: 36237
		public const string CONNECTION_GROUP_NAME = "OmsSoapProtocol";
	}
}
