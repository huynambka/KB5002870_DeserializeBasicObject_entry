using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web;

namespace Microsoft.SharePoint.WebControls;

internal static class Extension
{
	internal static string ToQueryString(this NameValueCollection queryParams, bool includeLeadingQuestionMark = false)
	{
		List<string> list = new List<string>();
		string[] allKeys = queryParams.AllKeys;
		foreach (string text in allKeys)
		{
			string arg = HttpUtility.UrlEncode(queryParams[text]);
			string item = $"{text}={arg}";
			list.Add(item);
		}
		string text2 = string.Join("&", list);
		if (includeLeadingQuestionMark)
		{
			text2 = "?" + text2;
		}
		return text2;
	}
}
