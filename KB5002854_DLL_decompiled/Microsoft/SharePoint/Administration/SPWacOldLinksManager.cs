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

namespace Microsoft.SharePoint.Administration;

internal class SPWacOldLinksManager
{
	private const string WacOldLinkRedirectionXML = "<?xml version=\"1.0\"?> \r\n<appredir>\r\n  <redirection page=\"wordviewer.aspx\" fileid=\"id\" action=\"view\"/>\r\n  <redirection page=\"wordeditor.aspx\" fileid=\"id\" action=\"edit\"/>\r\n  <redirection page=\"onenote.aspx\" fileid=\"id\" action=\"edit\"/>\r\n  <redirection page=\"onenote.aspx\" fileid=\"d\" action=\"edit\"/>\r\n  <redirection page=\"powerpoint.aspx\" fileid=\"PresentationId\" matchparam=\"PowerPointView\" matchparamvalue=\"ReadingView\" action=\"view\"/>\r\n  <redirection page=\"powerpoint.aspx\" fileid=\"PresentationId\" matchparam=\"PowerPointView\" matchparamvalue=\"EditView\" action=\"edit\" />\r\n  <redirection page=\"xlviewer.aspx\" fileid=\"id\" action=\"view\" />\r\n  <redirection page=\"xlviewer.aspx\" fileid=\"id\" matchparam=\"edit\" matchparamvalue=\"0\" action=\"view\" />\r\n  <redirection page=\"xlviewer.aspx\" fileid=\"id\" matchparam=\"edit\" matchparamvalue=\"1\" action=\"edit\" />\r\n  <redirection page=\"mxl.aspx\" fileid=\"doc\" action=\"mobileview\" />\r\n  <redirection page=\"mword.aspx\" fileid=\"doc\" action=\"mobileview\" />\r\n  <redirection page=\"mppt.aspx\" fileid=\"doc\" action=\"mobileview\" />\r\n</appredir>\r\n";

	private static List<RedirectionEntry> wacOldLinkRedirectionEntries = null;

	private static Encoding redirectionXMLEncoding = Encoding.ASCII;

	private static bool initialized = false;

	private static object initializationLock = new object();

	private static bool EnsureInitialized()
	{
		if (initialized)
		{
			return true;
		}
		lock (initializationLock)
		{
			if (initialized)
			{
				return true;
			}
			wacOldLinkRedirectionEntries = GetRedirectionEntriesFromString("<?xml version=\"1.0\"?> \r\n<appredir>\r\n  <redirection page=\"wordviewer.aspx\" fileid=\"id\" action=\"view\"/>\r\n  <redirection page=\"wordeditor.aspx\" fileid=\"id\" action=\"edit\"/>\r\n  <redirection page=\"onenote.aspx\" fileid=\"id\" action=\"edit\"/>\r\n  <redirection page=\"onenote.aspx\" fileid=\"d\" action=\"edit\"/>\r\n  <redirection page=\"powerpoint.aspx\" fileid=\"PresentationId\" matchparam=\"PowerPointView\" matchparamvalue=\"ReadingView\" action=\"view\"/>\r\n  <redirection page=\"powerpoint.aspx\" fileid=\"PresentationId\" matchparam=\"PowerPointView\" matchparamvalue=\"EditView\" action=\"edit\" />\r\n  <redirection page=\"xlviewer.aspx\" fileid=\"id\" action=\"view\" />\r\n  <redirection page=\"xlviewer.aspx\" fileid=\"id\" matchparam=\"edit\" matchparamvalue=\"0\" action=\"view\" />\r\n  <redirection page=\"xlviewer.aspx\" fileid=\"id\" matchparam=\"edit\" matchparamvalue=\"1\" action=\"edit\" />\r\n  <redirection page=\"mxl.aspx\" fileid=\"doc\" action=\"mobileview\" />\r\n  <redirection page=\"mword.aspx\" fileid=\"doc\" action=\"mobileview\" />\r\n  <redirection page=\"mppt.aspx\" fileid=\"doc\" action=\"mobileview\" />\r\n</appredir>\r\n", redirectionXMLEncoding);
			if (wacOldLinkRedirectionEntries == null)
			{
				SendTraceTag(0u, ULSTraceLevel.Unexpected, "SPWacOldLinksManager EnsureInitialized: initializing redirection entries returns NULL.");
				return false;
			}
			initialized = true;
			return true;
		}
	}

	private static List<RedirectionEntry> GetRedirectionEntriesFromString(string input, Encoding encoding)
	{
		MemoryStream memoryStream = null;
		try
		{
			memoryStream = new MemoryStream(encoding.GetBytes(input));
			memoryStream.Position = 0L;
			using StreamReader input2 = new StreamReader(memoryStream);
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
			using XmlReader xmlReader = XmlReader.Create(input2, xmlReaderSettings);
			return RedirectionEntry.ParseRedirectionEntries(xmlReader);
		}
		finally
		{
			memoryStream?.Dispose();
		}
	}

	internal static string FindRedirectUrl(Uri uri)
	{
		if (!EnsureInitialized())
		{
			return string.Empty;
		}
		return FindRedirectUrlInternal(uri, null);
	}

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
		string extension = string.Empty;
		string progId = string.Empty;
		if (mapping.Page.Equals("onenote.aspx", StringComparison.OrdinalIgnoreCase))
		{
			progId = "OneNote.Notebook";
		}
		else
		{
			int num = text.LastIndexOf('.');
			if (num <= 0)
			{
				SendTraceTag(1434571u, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "WAC old link redirection: Fail to find extension or prog id for page {0} and source doc {1}", new object[2] { mapping.Page, text }));
				return string.Empty;
			}
			extension = text.Substring(num + 1);
		}
		SPWOPIAction spWOPIAction = SPWOPIAction.Default;
		if (!SPWOPIHost.TryGetSPWopiAction(mapping.WopiAction, out spWOPIAction))
		{
			return string.Empty;
		}
		if (SPWOPIHost.IsWOPIEnabled(extension, progId, mapping.WopiAction))
		{
			string wopiUrl = ((!string.IsNullOrEmpty(text2)) ? SPWOPIHost.GetFrameUrlWithFileRep(webUrl, text2, spWOPIAction) : SPWOPIHost.GetFrameUrl(webUrl, text, spWOPIAction));
			return RedirectionEntry.AppendQueryParams(wopiUrl, mapping, queryParams);
		}
		return string.Empty;
	}

	private static void SendTraceTag(uint tagID, ULSTraceLevel level, string output, params object[] data)
	{
		ULS.SendTraceTag(tagID, ULSCat.msoulscat_WSS_WOPI, level, output, data);
	}

	private static string FindRedirectUrlInternal(Uri uri, SPListItem listItem)
	{
		if (wacOldLinkRedirectionEntries == null)
		{
			return string.Empty;
		}
		string text = uri.Segments[uri.Segments.Length - 1];
		if (wacOldLinkRedirectionEntries.FindAll(RedirectionEntry.FindPage(text)).Count == 0)
		{
			SendTraceTag(2117659u, ULSTraceLevel.Verbose, "WAC Old Link Manager - Failed to find page: {0}", text);
			return string.Empty;
		}
		string query = uri.Query;
		string[] array = query.Split('?', '&', '=');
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
		RedirectionEntry redirectionEntry = RedirectionEntry.FindBestMatch(wacOldLinkRedirectionEntries, text, nameValueCollection);
		if (redirectionEntry == null)
		{
			SendTraceTag(2117660u, ULSTraceLevel.Medium, "WAC Old Link Manager - Failed to find mapping for url: {0}", uri.ToString());
			return string.Empty;
		}
		if (listItem != null)
		{
			SendTraceTag(0u, ULSTraceLevel.Monitorable, "List item should be NULL in SharePoint old link redirection");
		}
		string text2 = uri.ToString().Substring(0, SPUtilityInternal.StsBinaryCompareIndexOf(uri.ToString(), "/_layouts/"));
		if (string.IsNullOrEmpty(text2))
		{
			SendTraceTag(2117661u, ULSTraceLevel.Medium, "WAC Old Link Manager - Web URL was empty");
			return string.Empty;
		}
		string wOPILink = GetWOPILink(redirectionEntry, nameValueCollection, text2);
		SendTraceTag(2117662u, ULSTraceLevel.VerboseEx, "WAC Old Link Manager - Found wopi link: {0}", wOPILink);
		return wOPILink;
	}
}
