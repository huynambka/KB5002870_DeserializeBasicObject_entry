using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A62 RID: 2658
	internal class SPWacOldLinksManager
	{
		// Token: 0x06006EB8 RID: 28344 RVA: 0x0033AA58 File Offset: 0x00338C58
		private static bool EnsureInitialized()
		{
			if (SPWacOldLinksManager.initialized)
			{
				return true;
			}
			bool flag2;
			lock (SPWacOldLinksManager.initializationLock)
			{
				if (SPWacOldLinksManager.initialized)
				{
					flag2 = true;
				}
				else
				{
					SPWacOldLinksManager.wacOldLinkRedirectionEntries = SPWacOldLinksManager.GetRedirectionEntriesFromString("<?xml version=\"1.0\"?> \r\n<appredir>\r\n  <redirection page=\"wordviewer.aspx\" fileid=\"id\" action=\"view\"/>\r\n  <redirection page=\"wordeditor.aspx\" fileid=\"id\" action=\"edit\"/>\r\n  <redirection page=\"onenote.aspx\" fileid=\"id\" action=\"edit\"/>\r\n  <redirection page=\"onenote.aspx\" fileid=\"d\" action=\"edit\"/>\r\n  <redirection page=\"powerpoint.aspx\" fileid=\"PresentationId\" matchparam=\"PowerPointView\" matchparamvalue=\"ReadingView\" action=\"view\"/>\r\n  <redirection page=\"powerpoint.aspx\" fileid=\"PresentationId\" matchparam=\"PowerPointView\" matchparamvalue=\"EditView\" action=\"edit\" />\r\n  <redirection page=\"xlviewer.aspx\" fileid=\"id\" action=\"view\" />\r\n  <redirection page=\"xlviewer.aspx\" fileid=\"id\" matchparam=\"edit\" matchparamvalue=\"0\" action=\"view\" />\r\n  <redirection page=\"xlviewer.aspx\" fileid=\"id\" matchparam=\"edit\" matchparamvalue=\"1\" action=\"edit\" />\r\n  <redirection page=\"mxl.aspx\" fileid=\"doc\" action=\"mobileview\" />\r\n  <redirection page=\"mword.aspx\" fileid=\"doc\" action=\"mobileview\" />\r\n  <redirection page=\"mppt.aspx\" fileid=\"doc\" action=\"mobileview\" />\r\n</appredir>\r\n", SPWacOldLinksManager.redirectionXMLEncoding);
					if (SPWacOldLinksManager.wacOldLinkRedirectionEntries == null)
					{
						SPWacOldLinksManager.SendTraceTag(0U, ULSTraceLevel.Unexpected, "SPWacOldLinksManager EnsureInitialized: initializing redirection entries returns NULL.", new object[0]);
						flag2 = false;
					}
					else
					{
						SPWacOldLinksManager.initialized = true;
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x06006EB9 RID: 28345 RVA: 0x0033AAE0 File Offset: 0x00338CE0
		private static List<RedirectionEntry> GetRedirectionEntriesFromString(string input, Encoding encoding)
		{
			MemoryStream memoryStream = null;
			List<RedirectionEntry> list;
			try
			{
				memoryStream = new MemoryStream(encoding.GetBytes(input));
				memoryStream.Position = 0L;
				using (StreamReader streamReader = new StreamReader(memoryStream))
				{
					using (XmlReader xmlReader = XmlReader.Create(streamReader, new XmlReaderSettings
					{
						DtdProcessing = DtdProcessing.Prohibit
					}))
					{
						list = RedirectionEntry.ParseRedirectionEntries(xmlReader);
					}
				}
			}
			finally
			{
				if (memoryStream != null)
				{
					memoryStream.Dispose();
				}
			}
			return list;
		}

		// Token: 0x06006EBA RID: 28346 RVA: 0x0033AB74 File Offset: 0x00338D74
		internal static string FindRedirectUrl(Uri uri)
		{
			if (!SPWacOldLinksManager.EnsureInitialized())
			{
				return string.Empty;
			}
			return SPWacOldLinksManager.FindRedirectUrlInternal(uri, null);
		}

		// Token: 0x06006EBB RID: 28347 RVA: 0x0033AB8C File Offset: 0x00338D8C
		private static string GetWOPILink(RedirectionEntry mapping, NameValueCollection queryParams, string webUrl)
		{
			string text = SPHttpUtility.UrlKeyValueDecode(queryParams[mapping.FileId]);
			string text2 = string.Empty;
			if (mapping.FileId.Equals("d", StringComparison.OrdinalIgnoreCase))
			{
				text2 = text;
				text = string.Empty;
			}
			else if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			string text3 = string.Empty;
			string text4 = string.Empty;
			if (mapping.Page.Equals("onenote.aspx", StringComparison.OrdinalIgnoreCase))
			{
				text4 = "OneNote.Notebook";
			}
			else
			{
				int num = text.LastIndexOf('.');
				if (num <= 0)
				{
					SPWacOldLinksManager.SendTraceTag(1434571U, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "WAC old link redirection: Fail to find extension or prog id for page {0} and source doc {1}", new object[] { mapping.Page, text }), new object[0]);
					return string.Empty;
				}
				text3 = text.Substring(num + 1);
			}
			SPWOPIAction spwopiaction = SPWOPIAction.Default;
			if (!SPWOPIHost.TryGetSPWopiAction(mapping.WopiAction, out spwopiaction))
			{
				return string.Empty;
			}
			if (SPWOPIHost.IsWOPIEnabled(text3, text4, mapping.WopiAction, false))
			{
				string text5 = ((!string.IsNullOrEmpty(text2)) ? SPWOPIHost.GetFrameUrlWithFileRep(webUrl, text2, spwopiaction) : SPWOPIHost.GetFrameUrl(webUrl, text, spwopiaction, null, null));
				return RedirectionEntry.AppendQueryParams(text5, mapping, queryParams);
			}
			return string.Empty;
		}

		// Token: 0x06006EBC RID: 28348 RVA: 0x0033ACB6 File Offset: 0x00338EB6
		private static void SendTraceTag(uint tagID, ULSTraceLevel level, string output, params object[] data)
		{
			ULS.SendTraceTag(tagID, ULSCat.msoulscat_WSS_WOPI, level, output, data);
		}

		// Token: 0x06006EBD RID: 28349 RVA: 0x0033ACD0 File Offset: 0x00338ED0
		private static string FindRedirectUrlInternal(Uri uri, SPListItem listItem)
		{
			if (SPWacOldLinksManager.wacOldLinkRedirectionEntries == null)
			{
				return string.Empty;
			}
			string text = uri.Segments[uri.Segments.Length - 1];
			if (SPWacOldLinksManager.wacOldLinkRedirectionEntries.FindAll(RedirectionEntry.FindPage(text)).Count == 0)
			{
				SPWacOldLinksManager.SendTraceTag(2117659U, ULSTraceLevel.Verbose, "WAC Old Link Manager - Failed to find page: {0}", new object[] { text });
				return string.Empty;
			}
			string query = uri.Query;
			string[] array = query.Split(new char[] { '?', '&', '=' });
			NameValueCollection nameValueCollection = new NameValueCollection(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					if (i >= array.Length - 1)
					{
						break;
					}
					nameValueCollection[array[i]] = array[i + 1];
					i++;
				}
			}
			RedirectionEntry redirectionEntry = RedirectionEntry.FindBestMatch(SPWacOldLinksManager.wacOldLinkRedirectionEntries, text, nameValueCollection);
			if (redirectionEntry == null)
			{
				SPWacOldLinksManager.SendTraceTag(2117660U, ULSTraceLevel.Medium, "WAC Old Link Manager - Failed to find mapping for url: {0}", new object[] { uri.ToString() });
				return string.Empty;
			}
			if (listItem != null)
			{
				SPWacOldLinksManager.SendTraceTag(0U, ULSTraceLevel.Monitorable, "List item should be NULL in SharePoint old link redirection", new object[0]);
			}
			string text2 = uri.ToString().Substring(0, SPUtilityInternal.StsBinaryCompareIndexOf(uri.ToString(), "/_layouts/"));
			if (string.IsNullOrEmpty(text2))
			{
				SPWacOldLinksManager.SendTraceTag(2117661U, ULSTraceLevel.Medium, "WAC Old Link Manager - Web URL was empty", new object[0]);
				return string.Empty;
			}
			string wopilink = SPWacOldLinksManager.GetWOPILink(redirectionEntry, nameValueCollection, text2);
			SPWacOldLinksManager.SendTraceTag(2117662U, ULSTraceLevel.VerboseEx, "WAC Old Link Manager - Found wopi link: {0}", new object[] { wopilink });
			return wopilink;
		}

		// Token: 0x0400409A RID: 16538
		private const string WacOldLinkRedirectionXML = "<?xml version=\"1.0\"?> \r\n<appredir>\r\n  <redirection page=\"wordviewer.aspx\" fileid=\"id\" action=\"view\"/>\r\n  <redirection page=\"wordeditor.aspx\" fileid=\"id\" action=\"edit\"/>\r\n  <redirection page=\"onenote.aspx\" fileid=\"id\" action=\"edit\"/>\r\n  <redirection page=\"onenote.aspx\" fileid=\"d\" action=\"edit\"/>\r\n  <redirection page=\"powerpoint.aspx\" fileid=\"PresentationId\" matchparam=\"PowerPointView\" matchparamvalue=\"ReadingView\" action=\"view\"/>\r\n  <redirection page=\"powerpoint.aspx\" fileid=\"PresentationId\" matchparam=\"PowerPointView\" matchparamvalue=\"EditView\" action=\"edit\" />\r\n  <redirection page=\"xlviewer.aspx\" fileid=\"id\" action=\"view\" />\r\n  <redirection page=\"xlviewer.aspx\" fileid=\"id\" matchparam=\"edit\" matchparamvalue=\"0\" action=\"view\" />\r\n  <redirection page=\"xlviewer.aspx\" fileid=\"id\" matchparam=\"edit\" matchparamvalue=\"1\" action=\"edit\" />\r\n  <redirection page=\"mxl.aspx\" fileid=\"doc\" action=\"mobileview\" />\r\n  <redirection page=\"mword.aspx\" fileid=\"doc\" action=\"mobileview\" />\r\n  <redirection page=\"mppt.aspx\" fileid=\"doc\" action=\"mobileview\" />\r\n</appredir>\r\n";

		// Token: 0x0400409B RID: 16539
		private static List<RedirectionEntry> wacOldLinkRedirectionEntries = null;

		// Token: 0x0400409C RID: 16540
		private static Encoding redirectionXMLEncoding = Encoding.ASCII;

		// Token: 0x0400409D RID: 16541
		private static bool initialized = false;

		// Token: 0x0400409E RID: 16542
		private static object initializationLock = new object();
	}
}
