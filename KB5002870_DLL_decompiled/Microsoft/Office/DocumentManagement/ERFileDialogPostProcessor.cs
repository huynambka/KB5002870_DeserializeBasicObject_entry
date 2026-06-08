using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.MetadataNavigation;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement;

[ClassInterface(ClassInterfaceType.None)]
[Guid("F68E6D4E-383A-4c8d-BA4D-D2139F164281")]
internal sealed class ERFileDialogPostProcessor : MarshalByRefObject, IFileDialogPostProcessor2, IFileDialogPostProcessor
{
	private enum FilterLevel
	{
		NoFilter,
		Filter
	}

	private enum RouterPage
	{
		SiteContent,
		DropOffZone,
		OtherList,
		ListFolder,
		Error
	}

	private const string UnpatchedVistaUserAgent = "non-browser";

	private const string DropOffZoneListUrl = "DropOffLibrary";

	private const string LeftRightMargin = "margin-left:2px; margin-right:8px";

	private const string RowClass = "ms-alternating";

	private const string ColumnClass = "ms-webviewinfobar";

	private const string AttrSortingFields = "SORTINGFIELDS";

	private const string MiddleAlignedImageClass = "ms-middleimg";

	private const string HiddenClass = "Hidden";

	private const string AttrOnMouseDown = "onmousedown";

	private const string AttrOnDblClick = "ondblclick";

	private const string AttrOnClick = "onclick";

	private const string AttrDepth = "depth";

	private const string AttrState = "state";

	private const string CollapsedRow = "collapsed";

	private const string ExpandedRow = "expanded";

	private const string TableWidth = "100%";

	private const string ShowTreeQuery = "ShowTree=1";

	private const string FontFamilySize = "font-family: Tahoma; font-size: 13px;";

	private const string InfobarTextBoldStyle = "font-weight: bold; margin: 0, 0, 0, 10;";

	private const string InfobarImageStyle = "margin-right: 10px";

	private const string InfobarTextNonBoldStyle = "margin: 0, 0, 0, 10;";

	private const string expandToSelectedJS = "\r\n                var selected = document.getElementById('SelectedNode');\r\n                if(selected != null)\r\n                {\r\n                    selected.firstChild.fireEvent('onmousedown');\r\n                    \r\n                    while(selected.depth > 1)\r\n                    {\r\n                        var parentDepth = selected.depth - 1;\r\n                        while(selected.depth != parentDepth)\r\n                            selected = selected.previousSibling;\r\n                        selected.state = 'expanded';\r\n                        openRow(selected);\r\n                        selected.childNodes[0].childNodes[0].src = '/_layouts/images/MDNExpanded.png';\r\n                    }\r\n                }";

	private const string ScriptTags = "<script type=\"text/javascript\" src=\"/_layouts/{0}/TaxTreeView.js\"></script><style type=\"text/css\">.ms-middleimg {{vertical-align: middle;}}.ms-fileDlgSwitchBtn {{ FONT-SIZE: 8pt; COLOR: #003759; FONT-FAMILY: tahoma; LETTER-SPACING: 0.1em; padding: 5px; border: 1px solid #F9F9F9;}}.ms-fileDlgBtnSelected {{ FONT-SIZE: 8pt; COLOR: #003759; FONT-FAMILY: tahoma; LETTER-SPACING: 0.1em; padding: 5px; background: #D6EFFF url(/_layouts/images/selbg.png) repeat-x left top; border: 1px solid #98d6fd;}}.ms-odtree {{margin:0px; padding 0px;}}.ms-odcatcell {{width:100%; height: 1.2em; font-size:11px; font-family: Tahoma;}}.Hidden {{display:none;}}</style>";

	private string m_hostName;

	private SPSite m_site;

	private string m_queryParams;

	private CultureInfo currentCulture;

	private Guid m_webId;

	private Guid m_listId;

	private static Regex dolRegex = new Regex("<tr\\s*?class=\"(ms-alternating)?\"\\s*?fileattribute=\"folder\"\\s*?id=\"[^\"]*?/DropOffLibrary(\"|/\").*?</tr>", RegexOptions.IgnoreCase | RegexOptions.Singleline);

	private static Regex removeDOLRegex = new Regex("(.*?)(<tr\\s*?class=\"(ms-alternating)?\"\\s*?fileattribute=\"folder\"\\s*?id=\"[^\"]*?/DropOffLibrary(\"|/\").*?</tr>)(.*)", RegexOptions.IgnoreCase | RegexOptions.Singleline);

	private static Regex insertSubmissionSectionRegex = new Regex("(.*?)(<TR\\s*?ID=\"LibrarySection\".*)", RegexOptions.IgnoreCase | RegexOptions.Singleline);

	private static Regex folderMatchRegex = new Regex("<tr\\s*?class=\"(ms-alternating)?\"\\s*?fileattribute=\"folder\"\\s*?id=\"(.*?)\".*?</tr>", RegexOptions.IgnoreCase | RegexOptions.Singleline);

	private static Regex replaceDocLibsRegex = new Regex("(.*?)(<TR\\s*?ID=\"LibrarySection\".*?</TR>).*", RegexOptions.IgnoreCase | RegexOptions.Singleline);

	private static Regex removeDocLibsRegex = new Regex("(.*?)<TR\\s*?ID=\"LibrarySection\".*", RegexOptions.IgnoreCase | RegexOptions.Singleline);

	private static Regex libSectionRegex = new Regex("<TR\\s*?ID=\"LibrarySection\"", RegexOptions.IgnoreCase | RegexOptions.Singleline);

	private static Regex siteSectionRegex = new Regex("<TR\\s*?ID=\"SitesSection\"", RegexOptions.IgnoreCase | RegexOptions.Singleline);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Process(Guid siteId, Guid webId, Guid listId, WffRequestType type, string location, string defaultPresentation, ref string alternatePresentation)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Process(Guid siteId, Guid webId, Guid listId, WffRequestType type, string location, string url, bool largeListThrottled, int lcid, string userAgent, Hashtable webProps, string defaultPresentation, ref string alternatePresentation)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Invalid comparison between Unknown and I4
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected O, but got Unknown
		//IL_0158: Expected O, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Invalid comparison between Unknown and I4
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(1651782517u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "ERFileDialogPostProcessor Render {0} webview for url: {1} start", ((int)type == 1) ? "Save" : "Open", url);
		if (((int)type != 1 && (int)type != 0) || (userAgent != null && (int)type == 0 && userAgent.Equals("non-browser")) || siteId == Guid.Empty || webId == Guid.Empty)
		{
			ULS.SendTraceTag(1651782518u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "ERFileDialogPostProcessor Render {0} webview for url: {1} end", ((int)type == 1) ? "Save" : "Open", url);
			return;
		}
		MetadataNavigationHints? metadataNavigationHintsForListStatic = MetadataNavigationContext.GetMetadataNavigationHintsForListStatic(webId, webProps, listId);
		if ((int)type == 0 && metadataNavigationHintsForListStatic.HasValue)
		{
			MetadataNavigationHints? metadataNavigationHints = (MetadataNavigationHints?)((uint?)metadataNavigationHintsForListStatic & 1u);
			if (metadataNavigationHints.GetValueOrDefault() == MetadataNavigationHints.NoSettings && metadataNavigationHints.HasValue)
			{
				ULS.SendTraceTag(1702191669u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "ERFileDialogPostProcessor Render normal Open webview no MDN tree[{0}] for url: {1} end", metadataNavigationHintsForListStatic.Value.ToString(), url);
				return;
			}
		}
		m_webId = webId;
		m_listId = listId;
		SPSite val = new SPSite(siteId);
		SPSite val2 = val;
		m_site = val;
		SPSite val3 = val2;
		try
		{
			SPWeb val4 = m_site.OpenWeb(webId);
			try
			{
				m_hostName = url.Substring(0, url.IndexOf("_vti_bin", StringComparison.Ordinal));
				currentCulture = new CultureInfo(lcid);
				if ((int)type == 0)
				{
					alternatePresentation = ProcessOpenView(val4, listId, url, location, largeListThrottled, defaultPresentation);
				}
				else if ((int)type == 1)
				{
					alternatePresentation = ProcessSaveView(val4, listId, location, largeListThrottled, defaultPresentation);
				}
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		ULS.SendTraceTag(1651782519u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "ERFileDialogPostProcessor Render {0} webview for url: {1} end", ((int)type == 1) ? "Save" : "Open", url);
	}

	private string ProcessSaveView(SPWeb web, Guid listId, string location, bool largeListThrottled, string defaultPresentation)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(web);
		if (ecmDocumentRoutingWeb.IsRoutingEnabled)
		{
			SPList val = null;
			if (listId != Guid.Empty)
			{
				SPListCollection lists = web.Lists;
				val = lists[listId];
				if ((int)val.BaseType != 1)
				{
					return null;
				}
			}
			if (largeListThrottled)
			{
				return WriteThrottleLink(val, web, saveDialog: true, defaultPresentation);
			}
			RouterPage routerPage = GetRouterPage(val, location);
			if (routerPage == RouterPage.SiteContent)
			{
				if (ecmDocumentRoutingWeb.EnforceRouting)
				{
					return RemoveDocLibs(defaultPresentation, web, ecmDocumentRoutingWeb);
				}
				return PromoteDropOffLibrary(defaultPresentation);
			}
			if (!InsideDocSet(web, location) && routerPage == RouterPage.DropOffZone)
			{
				return InsertDropOffZoneString(defaultPresentation);
			}
		}
		return null;
	}

	private string ProcessOpenView(SPWeb web, Guid listId, string url, string location, bool largeListThrottled, string defaultPresentation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		SPList val = null;
		if (listId != Guid.Empty)
		{
			SPListCollection lists = web.Lists;
			val = lists[listId];
		}
		if (val == null || (int)val.BaseType != 1)
		{
			return null;
		}
		MetadataNavigationSettings metadataNavigationSettings = MetadataNavigationSettings.GetMetadataNavigationSettings(val);
		if (metadataNavigationSettings == null || !metadataNavigationSettings.IsEnabled || web.Features[DlcFeatureIds.MetadataNav] == null || !HasTaxonomyOrContentTypeFields(metadataNavigationSettings.ConfiguredHierarchies))
		{
			return null;
		}
		if (largeListThrottled)
		{
			return WriteThrottleLink(val, web, saveDialog: false, defaultPresentation);
		}
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentException("url");
		}
		if (FilterLevelFromURL(url) == FilterLevel.NoFilter)
		{
			if (url.Contains("ShowTree=1"))
			{
				ULS.SendTraceTag(3547462u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "FeatureUsageEvent: ERFileDialogPostProcessor Render MDN Tree webview for url: {0}", url);
				return WriteTagTreeControlPage(val, defaultPresentation, metadataNavigationSettings, url);
			}
			RouterPage routerPage = GetRouterPage(val, location);
			if (routerPage != RouterPage.ListFolder)
			{
				return WriteInfoBarWithButton(url, defaultPresentation, folderView: true);
			}
			return null;
		}
		ULS.SendTraceTag(3547463u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "FeatureUsageEvent: ERFileDialogPostProcessor Render Filtered MDN Tree webview for url: {0}", url);
		return WriteInfoBarWithButton(url, defaultPresentation, folderView: false);
	}

	private string UrlQueryDecode(Match m)
	{
		return "FilterField1=" + SPHttpUtility.UrlKeyValueDecode(m.Groups[1].Value) + "&amp;FilterValue1=" + SPHttpUtility.UrlKeyValueDecode(m.Groups[2].Value) + m.Groups[3].Value + m_queryParams;
	}

	private static RouterPage GetRouterPage(SPList list, string location)
	{
		if (list == null)
		{
			return RouterPage.SiteContent;
		}
		if (string.IsNullOrEmpty(location))
		{
			throw new ArgumentException("location");
		}
		string url = EcmCommonUrls.GetUrl(list.ParentWeb, EcmCommonUrls.Id.DropOffZone);
		string[] array = location.Split('/', '\\');
		string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(list.RootFolder.ServerRelativePath);
		if (string.Compare(url, decodedUrlOrDefault, StringComparison.OrdinalIgnoreCase) == 0 || array[array.Length - 1] == url)
		{
			return RouterPage.DropOffZone;
		}
		if (string.Compare(location, decodedUrlOrDefault, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return RouterPage.OtherList;
		}
		return RouterPage.ListFolder;
	}

	private static FilterLevel FilterLevelFromURL(string url)
	{
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		int num4 = -1;
		num2 = url.IndexOf("FilterField1=", StringComparison.OrdinalIgnoreCase);
		num = url.IndexOf("FilterValue1=", StringComparison.OrdinalIgnoreCase);
		num3 = url.LastIndexOf("location=", StringComparison.OrdinalIgnoreCase);
		num4 = url.IndexOf("location=", StringComparison.OrdinalIgnoreCase);
		if ((num == -1 || num2 == -1) && num3 == num4)
		{
			return FilterLevel.NoFilter;
		}
		return FilterLevel.Filter;
	}

	private string CreateSubmissionSection(string html)
	{
		Match match = dolRegex.Match(html);
		string text = match.ToString().Replace("ms-alternating", "");
		return string.Format(CultureInfo.InvariantCulture, "<tr ID=\"SubmissionSection\" >\n\t\t\t\t<td ID=onetidPageTitle nowrap class=\"ms-gb\" colspan=\"3\">\n\t\t\t\t\t<div class=\"ms-fileDlgSectionTitle\">\n\t\t\t\t\t{0}\t\t\t\t\t</div>\n\t\t\t\t</td>\t\t\t</tr>\n{1}", new object[2]
		{
			PolicyResourceManager.GetString(PolicyResourceManager.Ids.Routing_SiteSubmissions, currentCulture),
			text.ToString()
		});
	}

	private string PromoteDropOffLibrary(string html)
	{
		if (string.IsNullOrEmpty(html))
		{
			throw new ArgumentException("html");
		}
		string text = CreateSubmissionSection(html);
		html = removeDOLRegex.Replace(html, "$1$5");
		return insertSubmissionSectionRegex.Replace(html, string.Format(CultureInfo.InvariantCulture, "$1{0}$2", new object[1] { text }));
	}

	private string RemoveDocLibs(string html, SPWeb web, EcmDocumentRoutingWeb routingWeb)
	{
		if (string.IsNullOrEmpty(html))
		{
			throw new ArgumentException("html");
		}
		GetHtmlChunksForSiteView(html, out var preLibsChunk, out var libsChunk, out var sitesChunk);
		string text = CreateSubmissionSection(libsChunk);
		string text2 = string.Empty;
		MatchCollection matchCollection = folderMatchRegex.Matches(libsChunk);
		EcmDocumentRouterRuleCollection elevatedCachedRuleList = routingWeb.ElevatedCachedRuleList;
		string text3 = EcmCommonUrls.GetServerRelativeUrl(web, EcmCommonUrls.Id.DropOffZone);
		bool flag = !string.IsNullOrEmpty(text3);
		if (flag)
		{
			text3 = text3.TrimEnd('/');
		}
		bool flag2 = true;
		foreach (Match item in matchCollection)
		{
			Uri uri = new Uri(item.Groups[2].ToString());
			string text4 = SPHttpUtility.UrlPathDecode(uri.AbsolutePath, false);
			bool flag3 = !string.IsNullOrEmpty(text4);
			if (flag3)
			{
				text4 = text4.TrimEnd('/');
			}
			if (!flag3 || !flag || (!text4.Equals(text3, StringComparison.OrdinalIgnoreCase) && !elevatedCachedRuleList.IsTargetLibrary(text4)))
			{
				text2 = ((!flag2) ? (text2 + item.ToString().Replace("ms-alternating", "")) : (text2 + item.ToString().Replace("class=\"\"", "class=\"ms-alternating\"")));
				flag2 = !flag2;
			}
		}
		libsChunk = (string.IsNullOrEmpty(text2) ? removeDocLibsRegex.Replace(libsChunk, string.Format(CultureInfo.InvariantCulture, "$1{0}", new object[1] { text })) : replaceDocLibsRegex.Replace(libsChunk, string.Format(CultureInfo.InvariantCulture, "$1{0}$2{1}", new object[2] { text, text2 })));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(preLibsChunk);
		stringBuilder.Append(libsChunk);
		stringBuilder.Append(sitesChunk);
		return stringBuilder.ToString();
	}

	private static void GetHtmlSections(string html, out string header, out string titleArea, out string table, out string footer)
	{
		int startIndex = html.IndexOf("<body", StringComparison.OrdinalIgnoreCase);
		int num = html.IndexOf(">", startIndex, StringComparison.OrdinalIgnoreCase) + 1;
		int num2 = html.IndexOf("<table id=\"filedialogviewtable\"", StringComparison.OrdinalIgnoreCase);
		if (num2 == -1)
		{
			num2 = html.IndexOf("<!-- View table -->", StringComparison.OrdinalIgnoreCase);
			if (num2 == -1)
			{
				throw new FormatException("Cannot parse Html: Cannot find view table beginning tag.");
			}
		}
		int num3 = html.IndexOf("</body>", StringComparison.OrdinalIgnoreCase);
		if (num3 == -1)
		{
			throw new FormatException("Cannot parse Html: Cannot find body ending tag.");
		}
		header = html.Substring(0, num);
		titleArea = html.Substring(num, num2 - num);
		table = html.Substring(num2, num3 - num2);
		footer = html.Substring(num3);
	}

	private static string GetFilterField(string url)
	{
		Match match = Regex.Match(url, "FilterField1=(.*?)(&|$)", RegexOptions.Singleline);
		if (match.Success)
		{
			return match.Groups[1].ToString();
		}
		return null;
	}

	private static string GetDisplayValue(string url)
	{
		Match match = Regex.Match(url, "DisplayValue=(.*?)(&|$)", RegexOptions.Singleline);
		if (match.Success)
		{
			return HttpUtility.UrlDecode(match.Groups[1].ToString());
		}
		return null;
	}

	private static string GetFilterValue(string url)
	{
		Match match = Regex.Match(url, "FilterValue1=(.*?)(&|$)", RegexOptions.Singleline);
		if (match.Success)
		{
			return match.Groups[1].ToString();
		}
		return null;
	}

	private static string GetTermId(string url)
	{
		Match match = Regex.Match(url, "TermId=(.*?)(&|$)", RegexOptions.Singleline);
		if (match.Success)
		{
			return match.Groups[1].ToString();
		}
		return null;
	}

	private static string GetFilteredField(string url)
	{
		Match match = Regex.Match(url, "FilteredField=(.*?)(&|$)", RegexOptions.IgnoreCase | RegexOptions.Singleline);
		if (match.Success)
		{
			return match.Groups[1].ToString();
		}
		return null;
	}

	private static string GetFilteredValue(string url)
	{
		Match match = Regex.Match(url, "FilteredValue=(.*?)(&|$)", RegexOptions.IgnoreCase | RegexOptions.Singleline);
		if (match.Success)
		{
			return match.Groups[1].ToString();
		}
		return null;
	}

	private static Pair SplitTitleArea(string titleArea)
	{
		int startIndex = titleArea.LastIndexOf("</table>", StringComparison.OrdinalIgnoreCase);
		int num = titleArea.LastIndexOf("</tr>", startIndex, StringComparison.OrdinalIgnoreCase);
		return new Pair(titleArea.Substring(0, num), titleArea.Substring(num, titleArea.Length - num));
	}

	private string WriteInfoBarWithButton(string url, string html, bool folderView)
	{
		if (string.IsNullOrEmpty(html))
		{
			throw new ArgumentException("html");
		}
		GetHtmlSections(html, out var header, out var titleArea, out var table, out var footer);
		string text = null;
		string text2 = null;
		string text3 = "ShowTree=1";
		m_queryParams = string.Empty;
		if (!folderView)
		{
			text = GetFilterField(url);
			if (text != null)
			{
				string termId = GetTermId(url);
				string filterValue = GetFilterValue(url);
				text2 = GetDisplayValue(url);
				text3 += string.Format(CultureInfo.InvariantCulture, "&FilteredField={0}&FilteredValue={1}", new object[2]
				{
					text,
					string.IsNullOrEmpty(termId) ? filterValue : termId
				});
				if (termId != null)
				{
					m_queryParams = m_queryParams + "TermId=" + termId + "&FilterOp1=In&FilterLookupId1=1";
				}
				if (text2 != null)
				{
					m_queryParams = m_queryParams + "&amp;DisplayValue=" + HttpUtility.UrlEncode(text2);
				}
				if (!string.IsNullOrEmpty(m_queryParams))
				{
					m_queryParams += "&amp;";
				}
			}
		}
		table = Regex.Replace(table, "FilterField1=(.*?)&amp;FilterValue1=(.*?)(&amp;|\")", UrlQueryDecode, RegexOptions.Singleline);
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		htmlTextWriter.Write(header);
		htmlTextWriter.Write(string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\" src=\"/_layouts/{0}/TaxTreeView.js\"></script><style type=\"text/css\">.ms-middleimg {{vertical-align: middle;}}.ms-fileDlgSwitchBtn {{ FONT-SIZE: 8pt; COLOR: #003759; FONT-FAMILY: tahoma; LETTER-SPACING: 0.1em; padding: 5px; border: 1px solid #F9F9F9;}}.ms-fileDlgBtnSelected {{ FONT-SIZE: 8pt; COLOR: #003759; FONT-FAMILY: tahoma; LETTER-SPACING: 0.1em; padding: 5px; background: #D6EFFF url(/_layouts/images/selbg.png) repeat-x left top; border: 1px solid #98d6fd;}}.ms-odtree {{margin:0px; padding 0px;}}.ms-odcatcell {{width:100%; height: 1.2em; font-size:11px; font-family: Tahoma;}}.Hidden {{display:none;}}</style>", new object[1] { currentCulture.LCID }));
		Pair pair = SplitTitleArea(titleArea);
		htmlTextWriter.Write(pair.First);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, "padding: 0 20px 0 0");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Table);
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fileDlgSwitchBtn");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Nobr);
		htmlTextWriter.WriteEncodedText(PolicyResourceManager.GetString(PolicyResourceManager.Ids.MetadataNav_ArrangeBy, currentCulture));
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		if (folderView)
		{
			htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fileDlgBtnSelected");
		}
		else
		{
			htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fileDlgSwitchBtn");
			htmlTextWriter.AddAttribute("onmouseover", "this.className='ms-fileDlgBtnSelected';");
			htmlTextWriter.AddAttribute("onmouseout", "this.className='ms-fileDlgSwitchBtn'");
			htmlTextWriter.AddAttribute("SORTINGFIELDS", "&void=");
		}
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
		if (!folderView)
		{
			htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, "cursor: default");
			htmlTextWriter.AddAttribute("SORTINGFIELDS", "&void=");
		}
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Nobr);
		htmlTextWriter.WriteEncodedText(PolicyResourceManager.GetString(PolicyResourceManager.Ids.MetadataNav_Folder, currentCulture));
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fileDlgSwitchBtn");
		htmlTextWriter.AddAttribute("onmouseover", "this.className='ms-fileDlgBtnSelected';");
		htmlTextWriter.AddAttribute("onmouseout", "this.className='ms-fileDlgSwitchBtn'");
		htmlTextWriter.AddAttribute("SORTINGFIELDS", text3);
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
		htmlTextWriter.AddAttribute("SORTINGFIELDS", text3);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, "cursor: default");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Nobr);
		htmlTextWriter.WriteEncodedText(PolicyResourceManager.GetString(PolicyResourceManager.Ids.MetadataNav_Metadata, currentCulture));
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.Write(pair.Second);
		if (!folderView)
		{
			htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "s4-status-s1");
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Div);
			htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Table);
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
			htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, "padding: 5px");
			htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-titlearea");
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
			if (!string.IsNullOrEmpty(text2))
			{
				htmlTextWriter.WriteEncodedText(string.Format(CultureInfo.InvariantCulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.MetadataNav_TaggedWith, currentCulture), new object[1] { HttpUtility.UrlDecode(text2) }));
				htmlTextWriter.Write("&nbsp;");
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:");
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, "text-decoration: underline");
				htmlTextWriter.AddAttribute("SORTINGFIELDS", text3);
				htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.A);
				htmlTextWriter.WriteEncodedText(PolicyResourceManager.GetString(PolicyResourceManager.Ids.MetadataNav_ReturnToMetadata, currentCulture));
				htmlTextWriter.RenderEndTag();
			}
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.RenderEndTag();
			htmlTextWriter.RenderEndTag();
		}
		htmlTextWriter.Write(table.Replace("RootFolder=%2a", "ForceRecursive=TRUE"));
		htmlTextWriter.Write(footer);
		return stringWriter.ToString();
	}

	private string WriteTagTreeControlPage(SPList list, string html, MetadataNavigationSettings listSettings, string url)
	{
		if (string.IsNullOrEmpty(html))
		{
			throw new ArgumentException("html");
		}
		string filteredField = GetFilteredField(url);
		string filteredValue = GetFilteredValue(url);
		GetHtmlSections(html, out var header, out var titleArea, out var _, out var footer);
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		htmlTextWriter.Write(header);
		htmlTextWriter.Write(string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\" src=\"/_layouts/{0}/TaxTreeView.js\"></script><style type=\"text/css\">.ms-middleimg {{vertical-align: middle;}}.ms-fileDlgSwitchBtn {{ FONT-SIZE: 8pt; COLOR: #003759; FONT-FAMILY: tahoma; LETTER-SPACING: 0.1em; padding: 5px; border: 1px solid #F9F9F9;}}.ms-fileDlgBtnSelected {{ FONT-SIZE: 8pt; COLOR: #003759; FONT-FAMILY: tahoma; LETTER-SPACING: 0.1em; padding: 5px; background: #D6EFFF url(/_layouts/images/selbg.png) repeat-x left top; border: 1px solid #98d6fd;}}.ms-odtree {{margin:0px; padding 0px;}}.ms-odcatcell {{width:100%; height: 1.2em; font-size:11px; font-family: Tahoma;}}.Hidden {{display:none;}}</style>", new object[1] { currentCulture.LCID }));
		Pair pair = SplitTitleArea(titleArea);
		htmlTextWriter.Write(pair.First);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, "padding: 0 20px 0 0");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Table);
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fileDlgSwitchBtn");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Nobr);
		htmlTextWriter.WriteEncodedText(PolicyResourceManager.GetString(PolicyResourceManager.Ids.MetadataNav_ArrangeBy, currentCulture));
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fileDlgSwitchBtn");
		htmlTextWriter.AddAttribute("onmouseover", "this.className='ms-fileDlgBtnSelected';");
		htmlTextWriter.AddAttribute("onmouseout", "this.className='ms-fileDlgSwitchBtn'");
		htmlTextWriter.AddAttribute("SORTINGFIELDS", "&void=");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
		htmlTextWriter.AddAttribute("SORTINGFIELDS", "&void=");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, "cursor: default");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Nobr);
		htmlTextWriter.WriteEncodedText(PolicyResourceManager.GetString(PolicyResourceManager.Ids.MetadataNav_Folder, currentCulture));
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fileDlgBtnSelected");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Nobr);
		htmlTextWriter.WriteEncodedText(PolicyResourceManager.GetString(PolicyResourceManager.Ids.MetadataNav_Metadata, currentCulture));
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.Write(pair.Second);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "s4-status-s1");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Div);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Table);
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, "padding: 5px");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-titlearea");
		htmlTextWriter.AddAttribute("SORTINGFIELDS", "ShowTree=1");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
		htmlTextWriter.WriteEncodedText(PolicyResourceManager.GetString(PolicyResourceManager.Ids.MetadataNav_BrowsingByMetadata, currentCulture));
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-odcanvas");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Table);
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Id, "FileDialogViewTable");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-odtree");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Table);
		GenerateCategoryTree(htmlTextWriter, list, listSettings, filteredField, filteredValue);
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.Write(footer);
		if (!string.IsNullOrEmpty(filteredField) && !string.IsNullOrEmpty(filteredValue))
		{
			htmlTextWriter.Write(string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\">{0}</script>", new object[1] { "\r\n                var selected = document.getElementById('SelectedNode');\r\n                if(selected != null)\r\n                {\r\n                    selected.firstChild.fireEvent('onmousedown');\r\n                    \r\n                    while(selected.depth > 1)\r\n                    {\r\n                        var parentDepth = selected.depth - 1;\r\n                        while(selected.depth != parentDepth)\r\n                            selected = selected.previousSibling;\r\n                        selected.state = 'expanded';\r\n                        openRow(selected);\r\n                        selected.childNodes[0].childNodes[0].src = '/_layouts/images/MDNExpanded.png';\r\n                    }\r\n                }" }));
		}
		return stringWriter.ToString();
	}

	private void GenerateCategoryTree(HtmlTextWriter htw, SPList list, MetadataNavigationSettings listSettings, string expandField, string expandValue)
	{
		try
		{
			MetadataNavigationCollection<MetadataNavigationHierarchy> configuredHierarchies = listSettings.ConfiguredHierarchies;
			GenerateRootRow(htw, list.Title, 0, folderTree: false, configuredHierarchies.Count == 0);
			foreach (MetadataNavigationHierarchy item in configuredHierarchies)
			{
				if (item.IsFolderHierarchy)
				{
					GenerateFolderTree(htw, list);
				}
				else if (!item.IsFolderHierarchy)
				{
					GenerateFieldTree(htw, list, item.FieldId, item.FieldTitle, expandField, expandValue);
				}
			}
		}
		catch
		{
			throw;
		}
	}

	private void GenerateFolderTree(HtmlTextWriter htw, SPList list)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		Stack<SPFolderEnumerator> stack = new Stack<SPFolderEnumerator>();
		SPFolderHierarchy sPFolderHierarchy = new SPFolderHierarchy(list);
		SPFolderHierarchy subFolders = sPFolderHierarchy.GetSubFolders(SPResourcePath.GetDecodedUrlOrDefault(list.RootFolder.ServerRelativePath), recursive: false);
		if (sPFolderHierarchy.Count <= 0)
		{
			return;
		}
		GenerateRootRow(htw, Utility.GetResourceString(PolicyResourceManager.Ids.MetadataNav_Folders, currentCulture), 1, folderTree: true, leaf: false);
		stack.Push((SPFolderEnumerator)subFolders.GetEnumerator());
		while (stack.Count != 0)
		{
			SPFolderEnumerator sPFolderEnumerator = stack.Pop();
			if (sPFolderEnumerator != null && sPFolderEnumerator.MoveNext())
			{
				SPListItem current = sPFolderEnumerator.Current;
				SPFolderHierarchy subFolders2 = sPFolderHierarchy.GetSubFolders(SPResourcePath.GetDecodedUrlOrDefault(SPUrlUtility.CombineUrl(current.Web.ServerRelativePath, current.Path)));
				bool flag = subFolders2.Count > 0;
				SPContentTypeId contentTypeId = current.ContentTypeId;
				if (!((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.DocumentSet))
				{
					GenerateFolderRow(htw, current, !flag, stack.Count + 2);
				}
				else
				{
					flag = false;
				}
				stack.Push(sPFolderEnumerator);
				if (flag)
				{
					stack.Push((SPFolderEnumerator)subFolders2.GetEnumerator());
				}
			}
		}
	}

	private void GenerateFieldTree(HtmlTextWriter htw, SPList list, Guid fieldID, string displayName, string expandField, string expandValue)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		SPField val = list.Fields[fieldID];
		if (string.IsNullOrEmpty(displayName))
		{
			displayName = val.Title;
		}
		if ((int)val.Type == 25)
		{
			GenerateRootRow(htw, SPUtility.GetLocalizedString("$Resources:core,Content_Type;", (string)null, (uint)currentCulture.LCID), 1, folderTree: false, ((SPBaseCollection)list.ContentTypes).Count == 0);
			{
				foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
				{
					SPContentType val2 = item;
					if (expandField != null && string.Compare(expandField, "ContentTypeId", StringComparison.Ordinal) == 0 && expandValue != null && string.Compare(expandValue, ((object)val2.Id/*cast due to .constrained prefix*/).ToString().Substring(2), StringComparison.Ordinal) == 0)
					{
						htw.AddAttribute(HtmlTextWriterAttribute.Id, "SelectedNode");
					}
					GenerateFieldRow(htw, "ContentTypeId", val2.Name, ((object)val2.Id/*cast due to .constrained prefix*/).ToString().Substring(2), 2, leaf: true);
				}
				return;
			}
		}
		if ((val.TypeAsString == "TaxonomyFieldType" || val.TypeAsString == "TaxonomyFieldTypeMulti") && val is TaxonomyField taxField)
		{
			GenerateTaxFieldTree(htw, taxField, expandField, expandValue);
		}
	}

	private void GenerateTaxFieldTree(HtmlTextWriter htw, TaxonomyField taxField, string expandField, string expandValue)
	{
		SPSite site = m_site;
		bool flag = false;
		if (expandField != null && string.Compare(expandField, ((SPField)taxField).InternalName, StringComparison.Ordinal) == 0)
		{
			flag = true;
		}
		TaxonomySession taxonomySession = new TaxonomySession(site);
		if (taxonomySession == null)
		{
			return;
		}
		TermStore termStore = taxonomySession.TermStores[taxField.SspId];
		Term term = null;
		if (flag)
		{
			try
			{
				term = termStore.GetTerm(termId: new Guid(expandValue), termSetId: taxField.TermSetId);
			}
			catch (FormatException)
			{
			}
		}
		TermCollection terms;
		if (taxField.AnchorId != Guid.Empty)
		{
			Term term2 = termStore.GetTerm(taxField.TermSetId, taxField.AnchorId);
			if (term2 == null)
			{
				return;
			}
			terms = term2.GetTerms(Guid.Empty, int.MaxValue, includingCurrentNode: true, pagingforward: true, out var _, out var _);
			GenerateRootTaxonomyRow(htw, taxField, term2.TermSet, term2, terms.Count == 0, term != null);
		}
		else
		{
			TermSet termSet = termStore.GetTermSet(taxField.TermSetId);
			if (termSet == null)
			{
				return;
			}
			terms = termSet.GetTerms(Guid.Empty, int.MaxValue, includingCurrentNode: true, pagingforward: true, out var _, out var _);
			GenerateRootTaxonomyRow(htw, taxField, termSet, null, terms.Count == 0, term != null);
		}
		if (term == null)
		{
			return;
		}
		Stack<Term> stack = new Stack<Term>();
		stack.Push(term);
		while (stack.Peek().Parent != null)
		{
			stack.Push(stack.Peek().Parent);
		}
		Term term3 = stack.Pop();
		foreach (Term item in terms)
		{
			TaxonomyField.GetWssIdsOfTerm(site, taxField.SspId, taxField.TermSetId, item.Id, includeDescendants: true, 1);
			bool flag2 = term3.Id == item.Id;
			if (flag2 && stack.Count == 0)
			{
				htw.AddAttribute(HtmlTextWriterAttribute.Id, "SelectedNode");
			}
			GenerateTaxonomyFieldRow(htw, taxField, item, 2, item.TermsCount <= 0, flag2 && stack.Count != 0);
			if (flag2 && stack.Count != 0 && item.TermsCount > 0)
			{
				GenerateFieldRowRecursive(htw, taxField, term3, 3, stack);
			}
		}
	}

	private void GenerateFieldRowRecursive(HtmlTextWriter htw, TaxonomyField field, Term term, int depth, Stack<Term> pathToTerm)
	{
		Term term2 = pathToTerm.Pop();
		bool hasMoreItemsBefore;
		bool hasMoreItemsAfter;
		TermCollection terms = term.GetTerms(Guid.Empty, int.MaxValue, includingCurrentNode: true, pagingforward: true, out hasMoreItemsBefore, out hasMoreItemsAfter);
		foreach (Term item in terms)
		{
			bool flag = term2.Id == item.Id;
			if (flag && pathToTerm.Count == 0)
			{
				htw.AddAttribute(HtmlTextWriterAttribute.Id, "SelectedNode");
			}
			GenerateTaxonomyFieldRow(htw, field, item, depth, item.TermsCount <= 0, flag && pathToTerm.Count != 0);
			if (flag && pathToTerm.Count != 0 && item.TermsCount > 0)
			{
				GenerateFieldRowRecursive(htw, field, term2, depth + 1, pathToTerm);
			}
		}
	}

	private static void GenerateRootRow(HtmlTextWriter htw, string name, int depth, bool folderTree, bool leaf)
	{
		htw.AddAttribute("onclick", "toggle();");
		RenderUnselectableRowTag(htw, depth, (depth == 0) ? "expanded" : "collapsed");
		RenderCellTag(htw, depth);
		RenderImageTag(htw, leaf, depth != 0, addOnClick: false);
		htw.AddAttribute(HtmlTextWriterAttribute.Style, "margin-left:2px; margin-right:8px");
		htw.AddAttribute(HtmlTextWriterAttribute.Class, "ms-middleimg");
		htw.AddAttribute(HtmlTextWriterAttribute.Src, (depth == 0) ? CommonUtility.GetVersionedLayoutsImageSource("itdl.png") : (folderTree ? CommonUtility.GetVersionedLayoutsImageSource("mdnfolderslabel.png") : CommonUtility.GetVersionedLayoutsImageSource("EMMTermSet.png")));
		htw.RenderBeginTag(HtmlTextWriterTag.Img);
		htw.RenderEndTag();
		htw.WriteEncodedText(name);
		htw.RenderEndTag();
		htw.RenderEndTag();
	}

	private void GenerateRootTaxonomyRow(HtmlTextWriter htw, TaxonomyField field, TermSet termSet, Term term, bool leaf, bool collapsed)
	{
		if (term == null)
		{
			htw.AddAttribute("onclick", string.Format(CultureInfo.InvariantCulture, "toggleTaxonomy(\"{0}\",\"{1}\", null,\"{2}\",\"{3}\",\"{4}\");", field.SspId, (uint)currentCulture.LCID, termSet.Id, m_webId, m_listId));
		}
		else
		{
			htw.AddAttribute("onclick", string.Format(CultureInfo.InvariantCulture, "toggleTaxonomy(\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\");", field.SspId, (uint)currentCulture.LCID, term.Id, termSet.Id, m_webId, m_listId));
		}
		htw.AddAttribute("sspId", field.SspId.ToString());
		htw.AddAttribute("lcid", string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { (uint)currentCulture.LCID }));
		htw.AddAttribute("guid", (term != null) ? term.Id.ToString() : Guid.Empty.ToString());
		htw.AddAttribute("termsetId", termSet.Id.ToString());
		htw.AddAttribute("webId", m_webId.ToString());
		htw.AddAttribute("listId", m_listId.ToString());
		htw.AddAttribute("fieldName", ((SPField)field).InternalName);
		RenderUnselectableRowTag(htw, 1, collapsed ? "collapsed" : "notloaded");
		RenderCellTag(htw, 1);
		RenderTaxonomyImageTag(htw, field, term, leaf, addOnClick: false);
		htw.AddAttribute(HtmlTextWriterAttribute.Style, "margin-left:2px; margin-right:8px");
		htw.AddAttribute(HtmlTextWriterAttribute.Class, "ms-middleimg");
		htw.AddAttribute(HtmlTextWriterAttribute.Src, "/_layouts/images/mdnfieldlabel.png");
		htw.RenderBeginTag(HtmlTextWriterTag.Img);
		htw.RenderEndTag();
		htw.WriteEncodedText(((SPField)field).Title);
		htw.RenderEndTag();
		htw.RenderEndTag();
	}

	private void GenerateFolderRow(HtmlTextWriter htw, SPListItem folderItem, bool leaf, int depth)
	{
		htw.AddAttribute("fileattribute", "folder");
		htw.AddAttribute(HtmlTextWriterAttribute.Id, SPHttpUtility.HtmlEncode(SPUrlUtility.CombineUrl(m_hostName, SPResourcePath.GetDecodedUrlOrDefault(folderItem.Path))));
		htw.AddAttribute("onmousedown", "setsortingfields();");
		RenderRowTag(htw, depth, (!leaf) ? "collapsed" : "leafnode");
		RenderCellTag(htw, depth);
		if (!leaf)
		{
			RenderImageTag(htw, leaf, iconCollapsed: true, addOnClick: true);
			htw.AddAttribute(HtmlTextWriterAttribute.Style, "margin-left:2px; margin-right:2px");
		}
		else
		{
			htw.AddAttribute(HtmlTextWriterAttribute.Style, "margin: 2px 2px 2px 21px;");
		}
		htw.AddAttribute(HtmlTextWriterAttribute.Class, "ms-middleimg");
		htw.AddAttribute(HtmlTextWriterAttribute.Src, "/_layouts/images/folder.gif");
		htw.RenderBeginTag(HtmlTextWriterTag.Img);
		htw.RenderEndTag();
		htw.WriteEncodedText(folderItem.Name);
		htw.RenderEndTag();
		htw.RenderEndTag();
	}

	private string GetTaxonomyTermWssIds(TaxonomyField field, Term term)
	{
		int[] wssIdsOfTerm = TaxonomyField.GetWssIdsOfTerm(m_site, field.SspId, field.TermSetId, term.Id, includeDescendants: false, 500);
		string text = string.Empty;
		if (wssIdsOfTerm.Length > 0)
		{
			bool flag = true;
			int[] array = wssIdsOfTerm;
			foreach (int num in array)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					text += ",";
				}
				text += num.ToString(CultureInfo.InvariantCulture);
			}
		}
		else
		{
			text = "0";
		}
		return text;
	}

	private void GenerateTaxonomyFieldRow(HtmlTextWriter htw, TaxonomyField field, Term term, int depth, bool leaf, bool collapsed)
	{
		string taxonomyTermWssIds = GetTaxonomyTermWssIds(field, term);
		htw.AddAttribute("onmousedown", "setsortingfields();");
		htw.AddAttribute("sspId", field.SspId.ToString());
		htw.AddAttribute("lcid", string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { (uint)currentCulture.LCID }));
		htw.AddAttribute("guid", term.Id.ToString());
		htw.AddAttribute("termsetId", term.TermSet.Id.ToString());
		htw.AddAttribute("webId", m_webId.ToString());
		htw.AddAttribute("listId", m_listId.ToString());
		htw.AddAttribute("fieldName", ((SPField)field).InternalName);
		RenderRowTag(htw, depth, collapsed ? "collapsed" : "notloaded");
		htw.AddAttribute("FILTERFIELDS", string.Format(CultureInfo.InvariantCulture, "FilterField1={0}&FilterValue1={1}&ForceRecursive=TRUE&DisplayValue={2}&TermId={3}&FilterOp1=In&FilterLookupId1=1", ((SPField)field).InternalName, taxonomyTermWssIds, HttpUtility.UrlEncode(term.Name), term.Id.ToString()));
		htw.AddAttribute("ondblclick", "addAttr();");
		RenderCellTag(htw, depth);
		if (!leaf)
		{
			RenderTaxonomyImageTag(htw, field, term, leaf, addOnClick: true);
			htw.AddAttribute(HtmlTextWriterAttribute.Style, "margin-left:2px; margin-right:2px");
		}
		else
		{
			htw.AddAttribute(HtmlTextWriterAttribute.Style, "margin: 2px 2px 2px 21px;");
		}
		htw.AddAttribute(HtmlTextWriterAttribute.Class, "ms-middleimg");
		htw.AddAttribute("onmousedown", "setsortingfields(this.parentNode);");
		htw.AddAttribute(HtmlTextWriterAttribute.Src, CommonUtility.GetVersionedLayoutsImageSource("EMMTerm.png"));
		htw.RenderBeginTag(HtmlTextWriterTag.Img);
		htw.RenderEndTag();
		htw.WriteEncodedText(term.Name);
		htw.AddAttribute(HtmlTextWriterAttribute.Style, "margin-left:30px");
		htw.AddAttribute(HtmlTextWriterAttribute.Class, string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2] { "Hidden", "ms-middleimg" }));
		htw.AddAttribute("SORTINGFIELDS", string.Format(CultureInfo.InvariantCulture, "FilterField1={0}&FilterValue1={1}&ForceRecursive=TRUE&DisplayValue={2}&TermId={3}&FilterOp1=In&FilterLookupId1=1", ((SPField)field).InternalName, taxonomyTermWssIds, HttpUtility.UrlEncode(term.Name), term.Id.ToString()));
		htw.AddAttribute(HtmlTextWriterAttribute.Src, "/_layouts/images/goviewfiles.png");
		htw.RenderBeginTag(HtmlTextWriterTag.Img);
		htw.RenderEndTag();
		htw.RenderEndTag();
		htw.RenderEndTag();
	}

	private static void GenerateFieldRow(HtmlTextWriter htw, string field, string displayValue, string filterValue, int depth, bool leaf)
	{
		htw.AddAttribute("onmousedown", "setsortingfields();");
		RenderRowTag(htw, depth, (!leaf) ? "collapsed" : "leafnode");
		htw.AddAttribute("FILTERFIELDS", string.Format(CultureInfo.InvariantCulture, "FilterField1={0}&FilterValue1={1}&ForceRecursive=TRUE&DisplayValue={2}", new object[3]
		{
			field,
			filterValue,
			HttpUtility.UrlEncode(displayValue)
		}));
		htw.AddAttribute("ondblclick", "addAttr();");
		RenderCellTag(htw, depth);
		if (!leaf)
		{
			RenderImageTag(htw, leaf, iconCollapsed: true, addOnClick: true);
			htw.AddAttribute(HtmlTextWriterAttribute.Style, "margin-left:2px; margin-right:2px");
		}
		else
		{
			htw.AddAttribute(HtmlTextWriterAttribute.Style, "margin: 2px 2px 2px 21px;");
		}
		htw.AddAttribute(HtmlTextWriterAttribute.Class, "ms-middleimg");
		htw.AddAttribute("onmousedown", "setsortingfields(this.parentNode);");
		htw.AddAttribute(HtmlTextWriterAttribute.Src, CommonUtility.GetVersionedLayoutsImageSource("EMMTerm.png"));
		htw.RenderBeginTag(HtmlTextWriterTag.Img);
		htw.RenderEndTag();
		htw.WriteEncodedText(displayValue);
		htw.AddAttribute(HtmlTextWriterAttribute.Style, "margin-left:30px");
		htw.AddAttribute(HtmlTextWriterAttribute.Class, string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2] { "Hidden", "ms-middleimg" }));
		htw.AddAttribute("SORTINGFIELDS", string.Format(CultureInfo.InvariantCulture, "FilterField1={0}&FilterValue1={1}&ForceRecursive=TRUE&DisplayValue={2}", new object[3]
		{
			field,
			filterValue,
			HttpUtility.UrlEncode(displayValue)
		}));
		htw.AddAttribute(HtmlTextWriterAttribute.Src, "/_layouts/images/goviewfiles.png");
		htw.RenderBeginTag(HtmlTextWriterTag.Img);
		htw.RenderEndTag();
		htw.RenderEndTag();
		htw.RenderEndTag();
	}

	private void RenderTaxonomyImageTag(HtmlTextWriter htw, TaxonomyField field, Term term, bool leaf, bool addOnClick)
	{
		htw.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		htw.AddAttribute(HtmlTextWriterAttribute.Class, "ms-middleimg");
		htw.AddAttribute(HtmlTextWriterAttribute.Src, leaf ? "/_layouts/images/tvblank.gif" : "/_layouts/images/MDNCollapsed.png");
		if (addOnClick && term != null)
		{
			htw.AddAttribute("onclick", string.Format(CultureInfo.InvariantCulture, "toggleTaxonomy(\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\");", field.SspId, (uint)currentCulture.LCID, term.Id, term.TermSet.Id, m_webId, m_listId));
		}
		htw.AddAttribute(HtmlTextWriterAttribute.Style, "margin-left:4px");
		htw.RenderBeginTag(HtmlTextWriterTag.Img);
		htw.RenderEndTag();
	}

	private static void RenderImageTag(HtmlTextWriter htw, bool leaf, bool iconCollapsed, bool addOnClick)
	{
		htw.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		htw.AddAttribute(HtmlTextWriterAttribute.Class, "ms-middleimg");
		htw.AddAttribute(HtmlTextWriterAttribute.Src, leaf ? "/_layouts/images/tvblank.gif" : (iconCollapsed ? "/_layouts/images/MDNCollapsed.png" : "/_layouts/images/MDNExpanded.png"));
		if (addOnClick)
		{
			htw.AddAttribute("onclick", "toggle();");
		}
		htw.AddAttribute(HtmlTextWriterAttribute.Style, "margin-left:4px");
		htw.RenderBeginTag(HtmlTextWriterTag.Img);
		htw.RenderEndTag();
	}

	private static void RenderRowTag(HtmlTextWriter htw, int depth, string state)
	{
		if (depth > 1)
		{
			htw.AddAttribute(HtmlTextWriterAttribute.Class, "Hidden");
		}
		else
		{
			htw.AddAttribute(HtmlTextWriterAttribute.Class, "");
		}
		htw.AddAttribute("depth", depth.ToString(CultureInfo.InvariantCulture));
		htw.AddAttribute("state", state);
		htw.RenderBeginTag(HtmlTextWriterTag.Tr);
	}

	private static void RenderUnselectableRowTag(HtmlTextWriter htw, int depth, string state)
	{
		if (depth > 1)
		{
			htw.AddAttribute(HtmlTextWriterAttribute.Class, "Hidden");
		}
		else
		{
			htw.AddAttribute(HtmlTextWriterAttribute.Class, "");
		}
		htw.AddAttribute("depth", depth.ToString(CultureInfo.InvariantCulture));
		htw.AddAttribute("state", state);
		htw.RenderBeginTag(HtmlTextWriterTag.Tr);
	}

	private static void RenderCellTag(HtmlTextWriter htw, int depth)
	{
		htw.AddAttribute(HtmlTextWriterAttribute.Class, "ms-odcatcell");
		htw.AddAttribute(HtmlTextWriterAttribute.Style, string.Format(CultureInfo.InvariantCulture, "padding-left: {0} !important", new object[1] { (21 * depth).ToString(CultureInfo.InvariantCulture) }));
		htw.RenderBeginTag(HtmlTextWriterTag.Td);
	}

	private string InsertDropOffZoneString(string html)
	{
		if (string.IsNullOrEmpty(html))
		{
			throw new ArgumentException("html");
		}
		GetHtmlSections(html, out var header, out var titleArea, out var table, out var footer);
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		htmlTextWriter.Write(header);
		htmlTextWriter.Write(string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\" src=\"/_layouts/{0}/TaxTreeView.js\"></script><style type=\"text/css\">.ms-middleimg {{vertical-align: middle;}}.ms-fileDlgSwitchBtn {{ FONT-SIZE: 8pt; COLOR: #003759; FONT-FAMILY: tahoma; LETTER-SPACING: 0.1em; padding: 5px; border: 1px solid #F9F9F9;}}.ms-fileDlgBtnSelected {{ FONT-SIZE: 8pt; COLOR: #003759; FONT-FAMILY: tahoma; LETTER-SPACING: 0.1em; padding: 5px; background: #D6EFFF url(/_layouts/images/selbg.png) repeat-x left top; border: 1px solid #98d6fd;}}.ms-odtree {{margin:0px; padding 0px;}}.ms-odcatcell {{width:100%; height: 1.2em; font-size:11px; font-family: Tahoma;}}.Hidden {{display:none;}}</style>", new object[1] { currentCulture.LCID }));
		htmlTextWriter.Write(titleArea);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "s4-status-s1");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Div);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Table);
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Style, "padding: 5px");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-titlearea");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.B);
		htmlTextWriter.Write(string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.Routing_ContentOrganizer, currentCulture))));
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.Write("&nbsp;");
		htmlTextWriter.Write("&nbsp;");
		htmlTextWriter.Write(string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.Routing_WebViewRouteInfo, currentCulture))));
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.Write(table);
		htmlTextWriter.Write(footer);
		return stringWriter.ToString();
	}

	private string WriteThrottleLink(SPList list, SPWeb web, bool saveDialog, string html)
	{
		if (string.IsNullOrEmpty(html))
		{
			throw new ArgumentException("html");
		}
		GetHtmlSections(html, out var header, out var titleArea, out var _, out var footer);
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		htmlTextWriter.Write(header);
		htmlTextWriter.Write(string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\" src=\"/_layouts/{0}/TaxTreeView.js\"></script><style type=\"text/css\">.ms-middleimg {{vertical-align: middle;}}.ms-fileDlgSwitchBtn {{ FONT-SIZE: 8pt; COLOR: #003759; FONT-FAMILY: tahoma; LETTER-SPACING: 0.1em; padding: 5px; border: 1px solid #F9F9F9;}}.ms-fileDlgBtnSelected {{ FONT-SIZE: 8pt; COLOR: #003759; FONT-FAMILY: tahoma; LETTER-SPACING: 0.1em; padding: 5px; background: #D6EFFF url(/_layouts/images/selbg.png) repeat-x left top; border: 1px solid #98d6fd;}}.ms-odtree {{margin:0px; padding 0px;}}.ms-odcatcell {{width:100%; height: 1.2em; font-size:11px; font-family: Tahoma;}}.Hidden {{display:none;}}</style>", new object[1] { currentCulture.LCID }));
		htmlTextWriter.Write(titleArea);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Table);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-alternating");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Tr);
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webviewinfobar");
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Td);
		htmlTextWriter.Write(string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.MetadataNav_ThrottleError, currentCulture))));
		htmlTextWriter.Write("<br>");
		htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Href, m_site.MakeFullUrl(list.DefaultViewUrl));
		htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.A);
		htmlTextWriter.Write(string.Format(CultureInfo.InvariantCulture, "{0} - {1}", new object[2] { web.Title, list.Title }));
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.Write("<br>");
		if (saveDialog)
		{
			htmlTextWriter.Write(string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.Routing_ThrottleError, currentCulture))));
		}
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.RenderEndTag();
		htmlTextWriter.Write(footer);
		return stringWriter.ToString();
	}

	private static bool HasTaxonomyOrContentTypeFields(MetadataNavigationCollection<MetadataNavigationHierarchy> configedHierarchies)
	{
		foreach (MetadataNavigationHierarchy configedHierarchy in configedHierarchies)
		{
			if (configedHierarchy.IsTaxonomyField || configedHierarchy.IsContentTypeField)
			{
				return true;
			}
		}
		return false;
	}

	private static void GetHtmlChunksForSiteView(string html, out string preLibsChunk, out string libsChunk, out string sitesChunk)
	{
		Match match = libSectionRegex.Match(html);
		Match match2 = siteSectionRegex.Match(html, match.Index);
		preLibsChunk = html.Substring(0, match.Index);
		libsChunk = html.Substring(match.Index, match2.Index - match.Index);
		sitesChunk = html.Substring(match2.Index);
	}

	private static bool InsideDocSet(SPWeb web, string location)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(location))
		{
			throw new ArgumentException("location");
		}
		SPListItem listItem = web.GetListItem(location);
		if (listItem != null)
		{
			SPContentTypeId contentTypeId = listItem.ContentTypeId;
			if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.DocumentSet))
			{
				return true;
			}
		}
		return false;
	}
}
