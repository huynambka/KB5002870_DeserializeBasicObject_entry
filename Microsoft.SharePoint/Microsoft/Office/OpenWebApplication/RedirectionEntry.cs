using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.OpenWebApplication
{
	// Token: 0x02002177 RID: 8567
	internal class RedirectionEntry
	{
		// Token: 0x17006474 RID: 25716
		// (get) Token: 0x06014F8A RID: 85898 RVA: 0x0081645D File Offset: 0x0081465D
		// (set) Token: 0x06014F8B RID: 85899 RVA: 0x00816465 File Offset: 0x00814665
		public string Page { get; set; }

		// Token: 0x17006475 RID: 25717
		// (get) Token: 0x06014F8C RID: 85900 RVA: 0x0081646E File Offset: 0x0081466E
		// (set) Token: 0x06014F8D RID: 85901 RVA: 0x00816476 File Offset: 0x00814676
		public string FileId { get; set; }

		// Token: 0x17006476 RID: 25718
		// (get) Token: 0x06014F8E RID: 85902 RVA: 0x0081647F File Offset: 0x0081467F
		// (set) Token: 0x06014F8F RID: 85903 RVA: 0x00816487 File Offset: 0x00814687
		public Dictionary<string, string> MatchParamPairs { get; private set; }

		// Token: 0x17006477 RID: 25719
		// (get) Token: 0x06014F90 RID: 85904 RVA: 0x00816490 File Offset: 0x00814690
		// (set) Token: 0x06014F91 RID: 85905 RVA: 0x00816498 File Offset: 0x00814698
		public WopiAction WopiAction { get; set; }

		// Token: 0x06014F92 RID: 85906 RVA: 0x008164A1 File Offset: 0x008146A1
		internal RedirectionEntry(string page, string fileId, Dictionary<string, string> matchParamPairs, WopiAction wopiAction)
		{
			this.Page = page;
			this.FileId = fileId;
			if (matchParamPairs != null)
			{
				this.MatchParamPairs = matchParamPairs;
			}
			else
			{
				this.MatchParamPairs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			}
			this.WopiAction = wopiAction;
		}

		// Token: 0x06014F93 RID: 85907 RVA: 0x008164F8 File Offset: 0x008146F8
		internal static Predicate<RedirectionEntry> FindPage(string oldPage)
		{
			return (RedirectionEntry redirectionEntry) => oldPage.Equals(redirectionEntry.Page, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06014F94 RID: 85908 RVA: 0x00816520 File Offset: 0x00814720
		internal static RedirectionEntry FindBestMatch(List<RedirectionEntry> allEntries, string oldPage, NameValueCollection queryParams)
		{
			List<RedirectionEntry> list = allEntries.FindAll(RedirectionEntry.FindRedirectionEntry(oldPage, queryParams));
			if (list.Count == 0)
			{
				return null;
			}
			int num = -1;
			RedirectionEntry redirectionEntry = null;
			foreach (RedirectionEntry redirectionEntry2 in list)
			{
				if (redirectionEntry2.MatchParamPairs.Count > num)
				{
					num = redirectionEntry2.MatchParamPairs.Count;
					redirectionEntry = redirectionEntry2;
				}
			}
			return redirectionEntry;
		}

		// Token: 0x06014F95 RID: 85909 RVA: 0x00816678 File Offset: 0x00814878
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
				foreach (KeyValuePair<string, string> keyValuePair in redirectionEntry.MatchParamPairs)
				{
					string key = keyValuePair.Key;
					string value = keyValuePair.Value;
					if (queryParams[key] == null || !queryParams[key].Equals(value, StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
				}
				return true;
			};
		}

		// Token: 0x06014F96 RID: 85910 RVA: 0x008166A8 File Offset: 0x008148A8
		internal static List<RedirectionEntry> ParseRedirectionEntries(XmlReader xmlReader)
		{
			List<RedirectionEntry> list = null;
			XPathDocument xpathDocument = new XPathDocument(xmlReader);
			XPathNavigator xpathNavigator = xpathDocument.CreateNavigator();
			xpathNavigator.MoveToRoot();
			xpathNavigator.MoveToFirstChild();
			if (string.Compare(xpathNavigator.LocalName, "appredir", StringComparison.OrdinalIgnoreCase) != 0)
			{
				return list;
			}
			if (!xpathNavigator.MoveToChild("redirection", ""))
			{
				return list;
			}
			for (;;)
			{
				XPathNavigator xpathNavigator2 = xpathNavigator.Clone();
				string text = string.Empty;
				WopiAction wopiAction = WopiAction.Invalid;
				string text2 = string.Empty;
				Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				if (!xpathNavigator2.MoveToFirstAttribute())
				{
					break;
				}
				do
				{
					string name = xpathNavigator2.Name;
					string value = xpathNavigator2.Value;
					if (!string.IsNullOrEmpty(value))
					{
						if (name.Equals("action", StringComparison.OrdinalIgnoreCase))
						{
							if (!WopiOM.TryParseAction(value, out wopiAction))
							{
							}
						}
						else if (name.Equals("page", StringComparison.OrdinalIgnoreCase))
						{
							text = value;
						}
						else if (name.Equals("matchparam", StringComparison.OrdinalIgnoreCase))
						{
							string text3 = value;
							if (xpathNavigator2.MoveToNextAttribute() && xpathNavigator2.Name.Equals("matchparamvalue", StringComparison.OrdinalIgnoreCase))
							{
								string value2 = xpathNavigator2.Value;
								dictionary[text3] = value2;
							}
						}
						else if (name.Equals("fileid", StringComparison.OrdinalIgnoreCase))
						{
							text2 = value;
						}
					}
				}
				while (xpathNavigator2.MoveToNextAttribute());
				RedirectionEntry redirectionEntry = new RedirectionEntry(text, text2, dictionary, wopiAction);
				if (list == null)
				{
					list = new List<RedirectionEntry>();
				}
				list.Add(redirectionEntry);
				if (!xpathNavigator.MoveToNext())
				{
					return list;
				}
			}
			return list;
		}

		// Token: 0x06014F97 RID: 85911 RVA: 0x00816804 File Offset: 0x00814A04
		internal static string AppendQueryParams(string wopiUrl, RedirectionEntry mapping, NameValueCollection queryParams)
		{
			if (string.IsNullOrEmpty(wopiUrl))
			{
				return wopiUrl;
			}
			foreach (string text in queryParams.AllKeys)
			{
				if (!text.Equals(mapping.FileId, StringComparison.OrdinalIgnoreCase) && !mapping.MatchParamPairs.ContainsKey(text) && !text.Equals("action", StringComparison.OrdinalIgnoreCase))
				{
					wopiUrl = string.Format(CultureInfo.InvariantCulture, "{0}&{1}", new object[]
					{
						wopiUrl,
						SPHttpUtility.UrlKeyValueEncode(text, SPHttpUtility.UrlKeyValueDecode(queryParams[text]))
					});
				}
			}
			return wopiUrl;
		}

		// Token: 0x0400DA97 RID: 55959
		private const string RedirectionXMLRoot = "appredir";

		// Token: 0x0400DA98 RID: 55960
		private const string RedirectionNode = "redirection";

		// Token: 0x0400DA99 RID: 55961
		private const string RedirectionActionAttr = "action";

		// Token: 0x0400DA9A RID: 55962
		private const string RedirectionPageAttr = "page";

		// Token: 0x0400DA9B RID: 55963
		internal const string RedirectionFileIdAttr = "fileid";

		// Token: 0x0400DA9C RID: 55964
		private const string RedirectionMatchParamAttr = "matchparam";

		// Token: 0x0400DA9D RID: 55965
		private const string RedirectionMatchParamValueAttr = "matchparamvalue";
	}
}
