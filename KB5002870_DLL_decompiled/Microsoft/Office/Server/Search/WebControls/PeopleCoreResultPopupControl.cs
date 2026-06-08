using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.Xsl;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:PeopleCoreResultPopupControl")]
public sealed class PeopleCoreResultPopupControl : WebControl, INamingContainer, IPostBackEventHandler
{
	internal enum QueryMode
	{
		Unspecified,
		KeywordRelated,
		RecentlyUpdated
	}

	private const string PropNameTitle = "Title";

	private const string PropNameContentClass = "ContentClass";

	private const string PropNameHitHighlightedProperties = "HitHighlightedProperties";

	private const string PropNameHitHighlightedSummary = "HitHighlightedSummary";

	private const string PropNamePath = "Path";

	private const string PropNameIsDocument = "IsDocument";

	private const string PostbackArgumentPrefix = "__PeopleCoreResultPopupControl__;";

	private const string PostbackKeywordRelatedCommand = "__KeywordRelated__;";

	private const string PostbackRecentlyUpdatedCommand = "__RecentlyUpdated__;";

	private const string PostbackUserNameCommand = "__SetUserName__;";

	private const string HHXSLT = "\r\n<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\">\r\n  <xsl:template match=\"/root\">\r\n    <xsl:apply-templates select=\"HHTitle\"/>\r\n  </xsl:template>\r\n  <xsl:template match=\"ddd\">\r\n    &#8230;\r\n  </xsl:template>\r\n  <xsl:template match=\"c0\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c1\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c2\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c3\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c4\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c5\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c6\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c7\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c8\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c9\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n</xsl:stylesheet>\r\n";

	private static XslCompiledTransform HHTransformer;

	private bool isSearchProviderInitialized;

	private QueryMode actualMode;

	private string moreLinkUrl = string.Empty;

	private KeywordQueryReader queryReader;

	private string queryTermOnly;

	private SearchServiceApplicationProxy searchAppProxy;

	private SearchProvider defaultSearchProvider = SearchProvider.SharepointSearch;

	private Location searchLocation;

	private static Regex regexRemoveQuerySyntax;

	internal string UserName
	{
		get
		{
			return ViewState["UserName"] as string;
		}
		set
		{
			ViewState["UserName"] = value;
		}
	}

	internal QueryMode RequestedMode
	{
		get
		{
			object obj = ViewState["RequestedMode"];
			if (obj != null)
			{
				return (QueryMode)obj;
			}
			return QueryMode.Unspecified;
		}
		set
		{
			ViewState["RequestedMode"] = value;
		}
	}

	private KeywordQueryReader QueryReader
	{
		get
		{
			if (queryReader == null)
			{
				queryReader = KeywordQueryReader.GetInstance(Page);
				SearchFeaturesUtility.ConfirmNotNull(queryReader, "this.queryReader");
			}
			return queryReader;
		}
	}

	private string QueryTermOnly
	{
		get
		{
			if (string.IsNullOrEmpty(queryTermOnly))
			{
				queryTermOnly = NormalizeQuery(QueryReader.Keywords);
			}
			return queryTermOnly;
		}
	}

	private SearchServiceApplicationProxy SearchAppProxy
	{
		get
		{
			if ((SPPersistedObject)(object)searchAppProxy == (SPPersistedObject)null)
			{
				searchAppProxy = SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current) as SearchServiceApplicationProxy;
			}
			SearchFeaturesUtility.ConfirmNotNull(searchAppProxy, "this.searchAppProxy");
			return searchAppProxy;
		}
	}

	private SearchProvider DefaultSearchProvider
	{
		get
		{
			if (!isSearchProviderInitialized)
			{
				SearchServiceApplicationInfo cachedSearchServiceApplicationInfo = SearchAppProxy.GetCachedSearchServiceApplicationInfo();
				if (cachedSearchServiceApplicationInfo != null)
				{
					defaultSearchProvider = cachedSearchServiceApplicationInfo.DefaultSearchProvider;
				}
				isSearchProviderInitialized = true;
			}
			return defaultSearchProvider;
		}
	}

	private Location SearchLocation
	{
		get
		{
			if (searchLocation == null)
			{
				if (DefaultSearchProvider == SearchProvider.FASTSearch)
				{
					searchLocation = new Location("FASTSearch", SearchAppProxy);
				}
				else
				{
					searchLocation = new Location("LocalSearchIndex", SearchAppProxy);
				}
				searchLocation.StartItem = 1;
				searchLocation.ItemsPerPage = 5;
				searchLocation.TrimDuplicates = true;
				searchLocation.IgnoreAllNoiseQuery = true;
				searchLocation.EnableStemming = false;
				searchLocation.EnableNicknames = false;
				searchLocation.EnablePhonetic = false;
				SearchFeaturesUtility.ConfirmNotNull(searchLocation.RequestedProperties, "this.searchLocation.RequestedProperties");
				searchLocation.RequestedProperties.Add("Title");
				searchLocation.RequestedProperties.Add("ContentClass");
				searchLocation.RequestedProperties.Add("HitHighlightedProperties");
				searchLocation.RequestedProperties.Add("HitHighlightedSummary");
				searchLocation.RequestedProperties.Add("Path");
				searchLocation.RequestedProperties.Add("IsDocument");
			}
			return searchLocation;
		}
	}

	static PeopleCoreResultPopupControl()
	{
		HHTransformer = null;
		regexRemoveQuerySyntax = new Regex("(?<del>(-|\\+)?((\\w+)|(\"(((\"\")|[^\"])*)\"))((<>)|(>=)|(<=)|:|=|>|<)((\"([^\"]+)\")|([^\\s\\(\\)]+)))|([^\\s\"\\(\\)]+)", RegexOptions.ExplicitCapture | RegexOptions.Compiled);
		HHTransformer = new XslCompiledTransform();
		using XmlReader stylesheet = XmlReader.Create(new StringReader("\r\n<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\">\r\n  <xsl:template match=\"/root\">\r\n    <xsl:apply-templates select=\"HHTitle\"/>\r\n  </xsl:template>\r\n  <xsl:template match=\"ddd\">\r\n    &#8230;\r\n  </xsl:template>\r\n  <xsl:template match=\"c0\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c1\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c2\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c3\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c4\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c5\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c6\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c7\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c8\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n  <xsl:template match=\"c9\">\r\n    <b>\r\n      <xsl:value-of select=\".\"/>\r\n    </b>\r\n  </xsl:template>\r\n</xsl:stylesheet>\r\n"));
		HHTransformer.Load(stylesheet, new XsltSettings(), null);
	}

	protected override void OnPreRender(EventArgs e)
	{
		string script = "\r\n<script type=\"text/javascript\" >\r\n    var UserNamePostbackPrefix='__PeopleCoreResultPopupControl__;__SetUserName__;'\r\n</script>\r\n";
		Page.ClientScript.RegisterStartupScript(GetType(), "startupscript", script);
		base.OnPreRender(e);
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		string valueAfterPrefix = GetValueAfterPrefix(eventArgument, "__PeopleCoreResultPopupControl__;");
		if (valueAfterPrefix == null)
		{
			ULS.SendTraceTag(1714778225u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Received unrecognized post back event argument \"{0}\".", eventArgument);
			return;
		}
		string valueAfterPrefix2 = GetValueAfterPrefix(valueAfterPrefix, "__SetUserName__;");
		if (valueAfterPrefix2 != null)
		{
			UserName = valueAfterPrefix2;
			RequestedMode = QueryMode.Unspecified;
			return;
		}
		valueAfterPrefix2 = GetValueAfterPrefix(valueAfterPrefix, "__KeywordRelated__;");
		if (valueAfterPrefix2 != null)
		{
			RequestedMode = QueryMode.KeywordRelated;
			return;
		}
		valueAfterPrefix2 = GetValueAfterPrefix(valueAfterPrefix, "__RecentlyUpdated__;");
		if (valueAfterPrefix2 != null)
		{
			RequestedMode = QueryMode.RecentlyUpdated;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write("<input type=\"hidden\" value=\"");
		writer.Write(HttpEncodingUtility.HtmlAttributeEncode(UniqueID));
		writer.Write("\"");
		writer.Write(" id=\"ControlUniqueID\" />");
		StringBuilder stringBuilder = new StringBuilder();
		RenderResultPortion(stringBuilder);
		string text = null;
		bool flag = !string.IsNullOrEmpty(QueryTermOnly);
		writer.Write("<ul id=\"TabList\">");
		if (flag)
		{
			writer.Write("<li id=\"TabKeywordRelated\"");
			if (actualMode == QueryMode.KeywordRelated)
			{
				writer.Write(" class=\"psrch-TabSelected\"");
			}
			writer.Write("><a href=\"");
			text = Page.ClientScript.GetPostBackClientHyperlink(this, "__PeopleCoreResultPopupControl__;__KeywordRelated__;");
			writer.Write(HttpEncodingUtility.HtmlAttributeEncode(text));
			writer.Write("\">");
			writer.Write(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.SearchResults_KeywordRelated), new object[1] { QueryTermOnly })));
			writer.Write("</a></li>");
		}
		writer.Write("<li id=\"TabRecentlyUpdated\"");
		if (actualMode == QueryMode.RecentlyUpdated || !flag)
		{
			writer.Write(" class=\"psrch-TabSelected\"");
		}
		writer.Write("><a id=\"LinkRecentlyUpdated\" href=\"");
		text = Page.ClientScript.GetPostBackClientHyperlink(this, "__PeopleCoreResultPopupControl__;__RecentlyUpdated__;");
		writer.Write(HttpEncodingUtility.HtmlAttributeEncode(text));
		writer.Write("\">");
		writer.Write(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchResults_MostRecentUpdated), new object[1] { UserName })));
		writer.Write("</a></li>");
		writer.Write("<li id=\"Close\"><a href=\"javascript:if(AjaxControlToolkit.PopupControlBehavior.__VisiblePopup)AjaxControlToolkit.PopupControlBehavior.__VisiblePopup.hidePopupReturnFocus()\" title=\"");
		writer.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.SearchResults_DialogClose)));
		writer.Write("\"><img src=\"/_layouts/images/close_rest_dark.gif\" alt=\"");
		writer.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.SearchResults_DialogClose)));
		writer.Write("\" /></a></li>");
		writer.Write("</ul><div id=\"Clear\"><img src='/_layouts/images/blank.gif' alt=''/></div>");
		writer.Write("<div class=\"psrch-ResultWrapper\" id=\"");
		writer.Write(HttpEncodingUtility.HtmlAttributeEncode(ClientID));
		writer.Write("\">");
		writer.Write(stringBuilder.ToString());
		writer.Write("</div>");
		writer.Write("<a id=\"MoreLink\" target=\"_blank\" href=\"");
		writer.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(moreLinkUrl)));
		writer.Write("\">");
		if (!string.IsNullOrEmpty(moreLinkUrl))
		{
			writer.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.SearchResults_CRMoreResults)));
		}
		writer.Write("</a>");
	}

	private static string ReplaceKeywords(Match match)
	{
		if (!string.IsNullOrEmpty(match.Groups["del"].Value))
		{
			return string.Empty;
		}
		return match.Value;
	}

	private static string NormalizeQuery(string searchQuery)
	{
		return regexRemoveQuerySyntax.Replace(searchQuery, ReplaceKeywords);
	}

	private void RenderResultPortion(StringBuilder writer)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PeopleCoreResultPopupControl.RenderResultPortion");
		try
		{
			if (string.IsNullOrEmpty(UserName))
			{
				return;
			}
			if (DefaultSearchProvider == SearchProvider.FASTSearch)
			{
				using (ILocationRuntime locationRuntime = new FASTSearchRuntime(SearchAppProxy))
				{
					locationRuntime.Location = SearchLocation;
					RenderResultPortionHelper(writer, locationRuntime);
					return;
				}
			}
			using ILocationRuntime locationRuntime2 = new SharePointSearchRuntime(SearchAppProxy);
			locationRuntime2.Location = SearchLocation;
			RenderResultPortionHelper(writer, locationRuntime2);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void RenderResultPortionHelper(StringBuilder writer, ILocationRuntime searchOM)
	{
		if (RequestedMode == QueryMode.Unspecified)
		{
			int num = IssueQueryAndRenderResult(writer, searchOM, QueryMode.KeywordRelated);
			if (num > 0)
			{
				actualMode = QueryMode.KeywordRelated;
				if (num < 5)
				{
					moreLinkUrl = string.Empty;
				}
			}
			else
			{
				if (IssueQueryAndRenderResult(writer, searchOM, QueryMode.RecentlyUpdated) < 5)
				{
					moreLinkUrl = string.Empty;
				}
				actualMode = QueryMode.RecentlyUpdated;
			}
		}
		else if (RequestedMode == QueryMode.KeywordRelated)
		{
			if (IssueQueryAndRenderResult(writer, searchOM, QueryMode.KeywordRelated) < 5)
			{
				moreLinkUrl = string.Empty;
			}
			actualMode = QueryMode.KeywordRelated;
		}
		else
		{
			if (IssueQueryAndRenderResult(writer, searchOM, QueryMode.RecentlyUpdated) < 5)
			{
				moreLinkUrl = string.Empty;
			}
			actualMode = QueryMode.RecentlyUpdated;
		}
	}

	private int IssueQueryAndRenderResult(StringBuilder writer, ILocationRuntime searchOM, QueryMode mode)
	{
		writer.Length = 0;
		string empty = string.Empty;
		string text = UserName;
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Replace('"', ' ');
		}
		if (mode == QueryMode.KeywordRelated)
		{
			empty = QueryTermOnly;
			empty = empty + " author:\"" + text + "\"";
		}
		else
		{
			empty = "author:\"" + text + "\"";
		}
		moreLinkUrl = "results.aspx?k=" + SPHttpUtility.UrlKeyValueEncode(empty);
		ResultTableCollection resultTableCollection = null;
		FASTSearchRuntime fASTSearchRuntime = searchOM as FASTSearchRuntime;
		SharePointSearchRuntime sharePointSearchRuntime = searchOM as SharePointSearchRuntime;
		if (fASTSearchRuntime != null)
		{
			resultTableCollection = fASTSearchRuntime.GetQueryResult(empty);
		}
		else if (sharePointSearchRuntime != null)
		{
			resultTableCollection = sharePointSearchRuntime.GetQueryResult(empty);
		}
		if (resultTableCollection == null)
		{
			return 0;
		}
		try
		{
			if (!resultTableCollection.Exists(ResultType.RelevantResults))
			{
				return 0;
			}
			ResultTable resultTable = resultTableCollection[ResultType.RelevantResults];
			if (resultTable == null || resultTable.RowCount < 1)
			{
				writer.Append("<div id=\"NoResult\">");
				writer.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.SearchResults_PopupEmptyResult)));
				writer.Append("</div>");
				return 0;
			}
			writer.Append("<ul id=\"PopupResults\">");
			while (resultTable.Read())
			{
				RenderOneResultRow(writer, resultTable);
			}
			writer.Append("</ul>");
			return resultTable.RowCount;
		}
		finally
		{
			foreach (ResultTable item in resultTableCollection)
			{
				item?.Close();
			}
		}
	}

	private static void RenderOneResultRow(StringBuilder writer, ResultTable result)
	{
		string stringValue = GetStringValue(result, "Title");
		string stringValue2 = GetStringValue(result, "ContentClass");
		string stringValue3 = GetStringValue(result, "Path");
		long int64Value = GetInt64Value(result, "IsDocument");
		string strIconDescription;
		string itemIconUrl = SearchCommon.GetItemIconUrl(HttpContext.Current.Cache, stringValue2, stringValue3, 1 == int64Value, 16, out strIconDescription);
		writer.Append("<li>");
		if (!string.IsNullOrEmpty(itemIconUrl))
		{
			writer.Append("<a href=\"");
			writer.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(stringValue3)));
			writer.Append("\" title=\"");
			writer.Append(HttpEncodingUtility.HtmlAttributeEncode(stringValue));
			writer.Append("\"><img id=\"LinkImg\" src=\"");
			writer.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(itemIconUrl)));
			writer.Append("\" /></a>");
		}
		string hHTitle = GetHHTitle(result);
		if (!string.IsNullOrEmpty(hHTitle))
		{
			writer.Append("<a href=\"");
			writer.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(stringValue3)));
			writer.Append("\" title=\"");
			writer.Append(HttpEncodingUtility.HtmlAttributeEncode(stringValue));
			writer.Append("\"><span id=\"LinkText\">");
			writer.Append(hHTitle);
			writer.Append("</span></a>");
		}
		writer.Append("</li>");
	}

	private static bool HasPrefix(string prefixAndValue, string prefix)
	{
		if (string.IsNullOrEmpty(prefix) || string.IsNullOrEmpty(prefixAndValue))
		{
			return false;
		}
		if (prefix.Length > prefixAndValue.Length)
		{
			return false;
		}
		if (prefixAndValue.IndexOf(prefix, StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}

	private static string GetValueAfterPrefix(string prefixAndValue, string prefix)
	{
		if (!HasPrefix(prefixAndValue, prefix))
		{
			return null;
		}
		if (prefix.Length == prefixAndValue.Length)
		{
			return string.Empty;
		}
		return prefixAndValue.Substring(prefix.Length);
	}

	private static string GetStringValue(ResultTable result, string colName)
	{
		try
		{
			int ordinal = result.GetOrdinal(colName);
			return result.GetString(ordinal);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684943156u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Getting string value for column \"{0}\" failed with exception: {1}", "<PII colName>", ex.GetType());
		}
		return null;
	}

	private static long GetInt64Value(ResultTable result, string colName)
	{
		try
		{
			int ordinal = result.GetOrdinal(colName);
			return result.GetInt64(ordinal);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684943157u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Getting Int64 value for column \"{0}\" failed with exception: {1}", "<PII colName>", ex.GetType());
		}
		return -1L;
	}

	private static string GetHHTitle(ResultTable result)
	{
		string stringValue = GetStringValue(result, "hithighlightedproperties");
		if (string.IsNullOrEmpty(stringValue))
		{
			return string.Empty;
		}
		try
		{
			stringValue = "<root>" + stringValue + "</root>";
			using XmlReader input = XmlReader.Create(new StringReader(stringValue));
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.ConformanceLevel = ConformanceLevel.Fragment;
			xmlWriterSettings.OmitXmlDeclaration = true;
			StringBuilder stringBuilder = new StringBuilder();
			using XmlWriter results = XmlWriter.Create(stringBuilder, xmlWriterSettings);
			HHTransformer.Transform(input, new XsltArgumentList(), results, null);
			return stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684943158u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Transforming hit highlight title \"{0}\" failed with the following exception: {1}", "<PII HHProps>", ex.GetType());
			return string.Empty;
		}
	}
}
