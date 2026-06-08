using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Microsoft.SharePoint.MobileMessage;

internal class OmsSoapProtocolUtility
{
	public const string CONNECTION_GROUP_NAME = "OmsSoapProtocol";

	public void AddCookiesToHttpHeader(WebRequest webRequest, string rawCookiesAsText)
	{
		List<string> list = new List<string>();
		list.AddRange(ParseRawCookies(rawCookiesAsText));
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string item in list)
		{
			stringBuilder.Append(item);
		}
		webRequest.Headers.Add(HttpRequestHeader.Cookie, stringBuilder.ToString());
	}

	private List<string> ParseRawCookies(string serviceTokens)
	{
		string[] separator = new string[1] { "\r\n" };
		string[] array = serviceTokens.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		List<string> list = new List<string>();
		string text = "Cookie:";
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (text2.StartsWith(text, StringComparison.InvariantCultureIgnoreCase))
			{
				list.Add(text2.Substring(text.Length).Trim());
			}
		}
		return list;
	}
}
