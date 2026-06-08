using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.OpenWebApplication;

internal class RedirectionEntry
{
	private const string RedirectionXMLRoot = "appredir";

	private const string RedirectionNode = "redirection";

	private const string RedirectionActionAttr = "action";

	private const string RedirectionPageAttr = "page";

	internal const string RedirectionFileIdAttr = "fileid";

	private const string RedirectionMatchParamAttr = "matchparam";

	private const string RedirectionMatchParamValueAttr = "matchparamvalue";

	public string Page { get; set; }

	public string FileId { get; set; }

	public Dictionary<string, string> MatchParamPairs { get; private set; }

	public WopiAction WopiAction { get; set; }

	internal RedirectionEntry(string page, string fileId, Dictionary<string, string> matchParamPairs, WopiAction wopiAction)
	{
		Page = page;
		FileId = fileId;
		if (matchParamPairs != null)
		{
			MatchParamPairs = matchParamPairs;
		}
		else
		{
			MatchParamPairs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}
		WopiAction = wopiAction;
	}

	internal static Predicate<RedirectionEntry> FindPage(string oldPage)
	{
		return (RedirectionEntry redirectionEntry) => oldPage.Equals(redirectionEntry.Page, StringComparison.OrdinalIgnoreCase);
	}

	internal static RedirectionEntry FindBestMatch(List<RedirectionEntry> allEntries, string oldPage, NameValueCollection queryParams)
	{
		List<RedirectionEntry> list = allEntries.FindAll(FindRedirectionEntry(oldPage, queryParams));
		if (list.Count == 0)
		{
			return null;
		}
		int num = -1;
		RedirectionEntry result = null;
		foreach (RedirectionEntry item in list)
		{
			if (item.MatchParamPairs.Count > num)
			{
				num = item.MatchParamPairs.Count;
				result = item;
			}
		}
		return result;
	}

	private static Predicate<RedirectionEntry> FindRedirectionEntry(string oldPage, NameValueCollection queryParams)
	{
		return delegate(RedirectionEntry redirectionEntry)
		{
			if (!oldPage.Equals(redirectionEntry.Page, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (queryParams == null || queryParams.Count == 0)
			{
				return false;
			}
			if (queryParams[redirectionEntry.FileId] == null)
			{
				return false;
			}
			foreach (KeyValuePair<string, string> matchParamPair in redirectionEntry.MatchParamPairs)
			{
				string key = matchParamPair.Key;
				string value = matchParamPair.Value;
				if (queryParams[key] == null || !queryParams[key].Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
			}
			return true;
		};
	}

	internal static List<RedirectionEntry> ParseRedirectionEntries(XmlReader xmlReader)
	{
		List<RedirectionEntry> list = null;
		XPathDocument xPathDocument = new XPathDocument(xmlReader);
		XPathNavigator xPathNavigator = xPathDocument.CreateNavigator();
		xPathNavigator.MoveToRoot();
		xPathNavigator.MoveToFirstChild();
		if (string.Compare(xPathNavigator.LocalName, "appredir", StringComparison.OrdinalIgnoreCase) != 0)
		{
			return list;
		}
		if (!xPathNavigator.MoveToChild("redirection", ""))
		{
			return list;
		}
		do
		{
			XPathNavigator xPathNavigator2 = xPathNavigator.Clone();
			string page = string.Empty;
			WopiAction action = WopiAction.Invalid;
			string fileId = string.Empty;
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			if (!xPathNavigator2.MoveToFirstAttribute())
			{
				return list;
			}
			do
			{
				string name = xPathNavigator2.Name;
				string value = xPathNavigator2.Value;
				if (string.IsNullOrEmpty(value))
				{
					continue;
				}
				if (name.Equals("action", StringComparison.OrdinalIgnoreCase))
				{
					if (WopiOM.TryParseAction(value, out action))
					{
					}
				}
				else if (name.Equals("page", StringComparison.OrdinalIgnoreCase))
				{
					page = value;
				}
				else if (name.Equals("matchparam", StringComparison.OrdinalIgnoreCase))
				{
					string key = value;
					if (xPathNavigator2.MoveToNextAttribute() && xPathNavigator2.Name.Equals("matchparamvalue", StringComparison.OrdinalIgnoreCase))
					{
						string value2 = xPathNavigator2.Value;
						dictionary[key] = value2;
					}
				}
				else if (name.Equals("fileid", StringComparison.OrdinalIgnoreCase))
				{
					fileId = value;
				}
			}
			while (xPathNavigator2.MoveToNextAttribute());
			RedirectionEntry item = new RedirectionEntry(page, fileId, dictionary, action);
			if (list == null)
			{
				list = new List<RedirectionEntry>();
			}
			list.Add(item);
		}
		while (xPathNavigator.MoveToNext());
		return list;
	}

	internal static string AppendQueryParams(string wopiUrl, RedirectionEntry mapping, NameValueCollection queryParams)
	{
		if (string.IsNullOrEmpty(wopiUrl))
		{
			return wopiUrl;
		}
		string[] allKeys = queryParams.AllKeys;
		foreach (string text in allKeys)
		{
			if (!text.Equals(mapping.FileId, StringComparison.OrdinalIgnoreCase) && !mapping.MatchParamPairs.ContainsKey(text) && !text.Equals("action", StringComparison.OrdinalIgnoreCase))
			{
				wopiUrl = string.Format(CultureInfo.InvariantCulture, "{0}&{1}", new object[2]
				{
					wopiUrl,
					SPHttpUtility.UrlKeyValueEncode(text, SPHttpUtility.UrlKeyValueDecode(queryParams[text]))
				});
			}
		}
		return wopiUrl;
	}
}
