using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.Caching;
using System.Web.UI;
using System.Xml;
using System.Xml.Xsl;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SearchRSS : Control
{
	private const string LAYOUTS_PATH = "template\\layouts";

	private const string FASTSearchDefaultScopeTitle = "FASTSearchDefaultScope";

	private SPWeb contextWeb;

	private SPSite contextSite;

	private static readonly string DefaultScopeTitle = "DefaultScope";

	private readonly string DefaultPeopleScopeTitle = SearchCommon.GetScopeNameByScopeID(0);

	private SearchRssHiddenObject srchHiddenObject;

	private bool noiseIgnored = true;

	private bool noiseIgnoredSet;

	private bool duplicatesRemoved = true;

	private bool duplicatesRemovedSet;

	private bool stemmingEnabled;

	private bool stemmingEnabledSet;

	private bool phoneticEnabled;

	private bool phoneticEnabledSet;

	private bool nicknamesEnabled;

	private bool nicknamesEnabledSet;

	private ResultsView view;

	private bool viewSet;

	private short resultsPerPage = 10;

	private bool resultsPerPageSet;

	private short sentencesInSummary = 3;

	private bool sentencesInSummarySet;

	private short highestResultPage = 1000;

	private bool highestResultPageSet;

	private bool enableUrlSmashing = true;

	private bool enableUrlSmashingSet;

	private string selectColumnsXml = string.Empty;

	private Dictionary<string, StringCollection> columnsByScope = new Dictionary<string, StringCollection>(StringComparer.CurrentCultureIgnoreCase);

	private SearchRssHiddenObject SrchHiddenObject
	{
		get
		{
			if (srchHiddenObject == null)
			{
				srchHiddenObject = SearchRssHiddenObject.GetSRHDC(this, QueryId.Query1);
			}
			if (srchHiddenObject == null)
			{
				throw new InvalidOperationException(WebPartPlatform.Current.GetLocResourceString(LocStringId.Search_NoHiddenObject_Error));
			}
			return srchHiddenObject;
		}
	}

	public bool NoiseIgnored
	{
		get
		{
			return noiseIgnored;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			noiseIgnored = value;
			noiseIgnoredSet = true;
		}
	}

	public bool DuplicatesRemoved
	{
		get
		{
			return duplicatesRemoved;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			duplicatesRemoved = value;
			duplicatesRemovedSet = true;
		}
	}

	public bool StemmingEnabled
	{
		get
		{
			return stemmingEnabled;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			stemmingEnabled = value;
			stemmingEnabledSet = true;
		}
	}

	public bool PhoneticEnabled
	{
		get
		{
			return phoneticEnabled;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			phoneticEnabled = value;
			phoneticEnabledSet = true;
		}
	}

	public bool NicknamesEnabled
	{
		get
		{
			return nicknamesEnabled;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			nicknamesEnabled = value;
			nicknamesEnabledSet = true;
		}
	}

	public ResultsView View
	{
		get
		{
			return view;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			view = value;
			viewSet = true;
		}
	}

	public short ResultsPerPage
	{
		get
		{
			return resultsPerPage;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			if (value < 1 || value > 50)
			{
				throw new ArgumentException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRPerPage_Error));
			}
			resultsPerPage = value;
			resultsPerPageSet = true;
		}
	}

	public short SentencesInSummary
	{
		get
		{
			return sentencesInSummary;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			if (value < 1 || value > 10)
			{
				throw new ArgumentException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRSentInSummary_Error));
			}
			sentencesInSummary = value;
			sentencesInSummarySet = true;
		}
	}

	public short HighestResultPage
	{
		get
		{
			return highestResultPage;
		}
		set
		{
			if (value < 1 || value > 10000)
			{
				throw new ArgumentException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRHighestPage_Error));
			}
			highestResultPage = value;
			highestResultPageSet = true;
		}
	}

	public bool EnableUrlSmashing
	{
		get
		{
			return enableUrlSmashing;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			enableUrlSmashing = value;
			enableUrlSmashingSet = true;
		}
	}

	public string SelectColumns
	{
		get
		{
			return selectColumnsXml;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				using XmlReader reader = XmlReader.Create(new StringReader(value));
				xmlDocument.Load(reader);
			}
			catch (XmlException ex)
			{
				ULS.SendTraceTag(1684943667u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Loading \"SelectColumns\" property xml failed: {0}", ex.GetType());
				return;
			}
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("SelectColumns");
			if (elementsByTagName != null)
			{
				foreach (XmlElement item in elementsByTagName)
				{
					if (item == null)
					{
						continue;
					}
					string text = item.GetAttribute("Scope");
					if (text == null)
					{
						text = string.Empty;
					}
					if ("$$DefaultPeopleScopeTitle$$".Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						text = DefaultPeopleScopeTitle;
					}
					if ("$$DefaultScopeTitle$$".Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						text = DefaultScopeTitle;
					}
					if ("$$FASTSearchDefaultScopeTitle$$".Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						text = "FASTSearchDefaultScope";
					}
					StringCollection stringCollection = null;
					if (columnsByScope.ContainsKey(text))
					{
						stringCollection = columnsByScope[text];
					}
					else
					{
						stringCollection = new StringCollection();
						columnsByScope.Add(text, stringCollection);
					}
					foreach (XmlElement childNode in item.ChildNodes)
					{
						if (childNode != null)
						{
							string attribute = childNode.GetAttribute("Name");
							if (!string.IsNullOrEmpty(attribute))
							{
								stringCollection.Add(attribute);
							}
						}
					}
				}
			}
			selectColumnsXml = value;
		}
	}

	public SearchRSS()
	{
		if (WebPartPlatform.Current == null)
		{
			throw new ArgumentNullException("WebPartPlatform.Current");
		}
		SPContext current = SPContext.Current;
		if (current == null)
		{
			throw new ArgumentNullException("SPContext.Current");
		}
		contextWeb = current.Web;
		if (contextWeb == null)
		{
			throw new ArgumentNullException("SPContext.Current.Web");
		}
		contextSite = current.Site;
		if (contextSite == null)
		{
			throw new ArgumentNullException("SPContext.Current.Web");
		}
		string queryStringVal = GetQueryStringVal(HttpContext.Current, "ep");
		if (queryStringVal != null && queryStringVal == "1")
		{
			phoneticEnabled = true;
			phoneticEnabledSet = true;
		}
		string queryStringVal2 = GetQueryStringVal(HttpContext.Current, "en");
		if (queryStringVal2 != null && queryStringVal2 == "1")
		{
			nicknamesEnabled = true;
			nicknamesEnabledSet = true;
		}
		string queryStringVal3 = GetQueryStringVal(HttpContext.Current, "es");
		if (queryStringVal3 != null && queryStringVal3 == "1")
		{
			stemmingEnabled = true;
			stemmingEnabledSet = true;
		}
	}

	private short GetCountFromUrl()
	{
		short result = 0;
		WebPartPlatform.Current.DemandPermission();
		string queryStringVal = GetQueryStringVal(HttpContext.Current, "count");
		if (string.IsNullOrEmpty(queryStringVal))
		{
			return result;
		}
		try
		{
			result = Convert.ToInt16(queryStringVal);
		}
		catch (FormatException)
		{
			result = 10;
		}
		catch (OverflowException)
		{
			result = 10;
		}
		if (result > 100)
		{
			result = 100;
		}
		if (result < 1)
		{
			result = 10;
		}
		return result;
	}

	private string GetLangFromUrl()
	{
		WebPartPlatform.Current.DemandPermission();
		string queryStringVal = GetQueryStringVal(HttpContext.Current, "lang");
		if (string.IsNullOrEmpty(queryStringVal))
		{
			return null;
		}
		return queryStringVal;
	}

	private string GetQueryStringVal(HttpContext context, string queryStringKey)
	{
		if (context == null)
		{
			throw new ArgumentNullException("HttpContext.Current");
		}
		HttpRequest request = context.Request;
		if (request == null)
		{
			throw new ArgumentNullException("HttpContext.Current.Request");
		}
		NameValueCollection queryString = request.QueryString;
		if (queryString == null)
		{
			throw new ArgumentNullException("HttpContext.Current.Request.QueryString");
		}
		return queryString.Get(queryStringKey);
	}

	private void SetPropertiesOnHiddenObject()
	{
		SrchHiddenObject.NeedCoreResults = true;
		short countFromUrl = GetCountFromUrl();
		string langFromUrl = GetLangFromUrl();
		if (noiseIgnoredSet)
		{
			SrchHiddenObject.NoiseIgnored = NoiseIgnored;
		}
		if (duplicatesRemovedSet)
		{
			SrchHiddenObject.DuplicatesRemoved = DuplicatesRemoved;
		}
		if (stemmingEnabledSet)
		{
			SrchHiddenObject.StemmingEnabled = StemmingEnabled;
		}
		if (phoneticEnabledSet)
		{
			SrchHiddenObject.PhoneticEnabled = PhoneticEnabled;
		}
		if (nicknamesEnabledSet)
		{
			SrchHiddenObject.NicknamesEnabled = NicknamesEnabled;
		}
		if (viewSet)
		{
			SrchHiddenObject.ResultView = View;
		}
		if (!string.IsNullOrEmpty(langFromUrl))
		{
			try
			{
				SrchHiddenObject.ClientLanguage = new CultureInfo(langFromUrl);
			}
			catch (ArgumentException)
			{
			}
		}
		if (countFromUrl > 0)
		{
			SrchHiddenObject.ResultsRequested = countFromUrl;
		}
		else if (resultsPerPageSet)
		{
			SrchHiddenObject.ResultsRequested = ResultsPerPage;
		}
		if (sentencesInSummarySet)
		{
			SrchHiddenObject.SummaryLength = (short)(SentencesInSummary * 90);
		}
		if (highestResultPageSet)
		{
			SrchHiddenObject.HighestResultsPage = HighestResultPage;
		}
		if (enableUrlSmashingSet)
		{
			SrchHiddenObject.EnableUrlSmashing = EnableUrlSmashing;
		}
		string queryStringVal = GetQueryStringVal(HttpContext.Current, "provider");
		if (!string.IsNullOrEmpty(queryStringVal) && queryStringVal.ToLowerInvariant().CompareTo(LocationType.FASTSearch.ToString("G").ToLowerInvariant()) == 0)
		{
			SrchHiddenObject.SearchProvider = SearchProvider.FASTSearch;
			if (contextWeb != null)
			{
				SrchHiddenObject.UserContextGroupID = contextSite.ID.ToString();
			}
			string queryStringVal2 = GetQueryStringVal(HttpContext.Current, "v");
			if (!string.IsNullOrEmpty(queryStringVal2))
			{
				SrchHiddenObject.DynamicSorting = queryStringVal2;
			}
		}
		StringCollection stringCollection = null;
		string text = GetQueryStringVal(HttpContext.Current, "s");
		if (text == null)
		{
			text = string.Empty;
		}
		if (columnsByScope.ContainsKey(text))
		{
			stringCollection = columnsByScope[text];
		}
		if (stringCollection == null)
		{
			stringCollection = ((queryStringVal == null || queryStringVal.ToLowerInvariant().CompareTo(LocationType.FASTSearch.ToString("G").ToLowerInvariant()) != 0) ? columnsByScope[DefaultScopeTitle] : columnsByScope["FASTSearchDefaultScope"]);
		}
		SrchHiddenObject.SearchRequestProperties = stringCollection;
		SrchHiddenObject.SiteUrl = new Uri(WebPartPlatform.Current.SiteUrl);
		SrchHiddenObject.SiteCulture = WebPartPlatform.Current.SiteCulture;
		SrchHiddenObject.ImageIconUrl = "/" + WebPartPlatform.Current.SharedImagePathRelativeToSite;
		string queryStringVal3 = GetQueryStringVal(HttpContext.Current, "rm");
		SrchHiddenObject.IsRssQuery = true;
		if (!string.IsNullOrEmpty(queryStringVal3))
		{
			SrchHiddenObject.RankingModelID = queryStringVal3;
		}
		if (DefaultPeopleScopeTitle.Equals(text, StringComparison.OrdinalIgnoreCase))
		{
			SearcherInfo searcherInfo = SearcherInfo.GetSearcherInfo();
			if (searcherInfo != null)
			{
				SrchHiddenObject.CurrentSearcherInfo = searcherInfo;
			}
		}
	}

	protected override void OnInit(EventArgs e)
	{
		if (!((SPSecurableObject)contextWeb).DoesUserHavePermissions((SPBasePermissions)65536))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		SQM.DpIncrementOne(SQMDP.DATAID_SEARCHRSSHITCOUNT);
		try
		{
			SetPropertiesOnHiddenObject();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684943668u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Creating search query object failed while generating search RSS feed. {0}", ex.GetType());
		}
		Page page = Page;
		if (page != null)
		{
			HttpResponse response = page.Response;
			if (response != null)
			{
				response.ContentType = "text/xml";
			}
		}
		base.OnInit(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		XmlDocument xmlDocument = null;
		bool fetchResultsFail = false;
		try
		{
			xmlDocument = SrchHiddenObject.CoreResults;
		}
		catch (Exception ex)
		{
			if (!(ex is AllNoiseQueryException))
			{
				fetchResultsFail = true;
			}
			ULS.SendTraceTag(1684943669u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Getting search result failed while generating search RSS feed. {0}", ex.GetType());
		}
		if (xmlDocument == null)
		{
			GenerateFailureRSS(writer, fetchResultsFail);
		}
		else
		{
			GenerateRSSFeed(writer, xmlDocument);
		}
	}

	private void GenerateFailureRSS(HtmlTextWriter output, bool fetchResultsFail)
	{
		if (fetchResultsFail)
		{
			Page page = Page;
			if (page != null)
			{
				HttpResponse response = page.Response;
				if (response != null)
				{
					response.StatusCode = 503;
				}
			}
		}
		string queryStringVal = GetQueryStringVal(HttpContext.Current, "source");
		output.Write("<rss version=\"2.0\"><channel>");
		output.Write("<title>" + WebPartPlatform.Current.GetLocResourceString(LocStringId.Search_SearchResultRSS_Error) + "</title>");
		if (!string.IsNullOrEmpty(queryStringVal))
		{
			output.Write("<link>" + SPHttpUtility.HtmlUrlAttributeEncode(queryStringVal) + "</link>");
		}
		output.Write("</channel></rss>");
		output.Flush();
	}

	private object GetCacheVal(HttpContext context, string cacheKey)
	{
		if (context == null)
		{
			throw new ArgumentNullException("HttpContext.Current");
		}
		Cache cache = context.Cache;
		if (cache == null)
		{
			throw new ArgumentNullException("HttpContext.Current.Cache");
		}
		return cache[cacheKey];
	}

	private XmlDocument GetStyleSheet()
	{
		XmlDocument xmlDocument = null;
		try
		{
			using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
			{
				string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\layouts\\srchrssgen.xsl", SPUtility.ContextCompatibilityLevel);
				if (versionedGenericSetupPath == null || versionedGenericSetupPath.Length < 1)
				{
					ULS.SendTraceTag(1684943670u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Failed to get srchrssgen.xsl file path.");
					return null;
				}
				if (GetCacheVal(HttpContext.Current, versionedGenericSetupPath) is XmlDocument result)
				{
					return result;
				}
				xmlDocument = new XmlDocument();
				using (StreamReader input = File.OpenText(versionedGenericSetupPath))
				{
					using XmlReader reader = XmlReader.Create(input);
					xmlDocument.Load(reader);
				}
				CacheDependency dependencies = new CacheDependency(versionedGenericSetupPath);
				HttpContext.Current.Cache.Add(versionedGenericSetupPath, xmlDocument, dependencies, DateTime.MaxValue, TimeSpan.Zero, CacheItemPriority.Normal, null);
				return xmlDocument;
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	private void GenerateRSSFeed(HtmlTextWriter output, XmlDocument srchResultXml)
	{
		XmlDocument xmlDocument = null;
		try
		{
			xmlDocument = GetStyleSheet();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684943671u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Loading \"srchrssgen.xsl\" failed while generating search RSS feed. {0}", ex.GetType());
			GenerateFailureRSS(output, fetchResultsFail: false);
			return;
		}
		if (xmlDocument == null)
		{
			ULS.SendTraceTag(1684943672u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Loading \"srchrssgen.xsl\" failed while generating search RSS feed.");
			GenerateFailureRSS(output, fetchResultsFail: false);
			return;
		}
		XslCompiledTransform xslCompiledTransform = new XslCompiledTransform(enableDebug: false);
		xslCompiledTransform.Load(xmlDocument, new XsltSettings(), null);
		string text = GetQueryStringVal(HttpContext.Current, "k");
		string text2 = GetQueryStringVal(HttpContext.Current, "s");
		string text3 = GetQueryStringVal(HttpContext.Current, "source");
		if (text == null)
		{
			text = string.Empty;
		}
		if (text2 == null)
		{
			text2 = string.Empty;
		}
		if (text3 == null)
		{
			text3 = string.Empty;
		}
		string parameter = string.Empty;
		string text4 = string.Empty;
		string text5 = string.Empty;
		string text6 = string.Empty;
		string text7 = string.Empty;
		try
		{
			text7 = contextWeb.Language.ToString(NumberFormatInfo.CurrentInfo);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684943673u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Ignored unexpected error while trying to get language for search RSS generation: {0}", ex2.GetType());
		}
		try
		{
			CultureInfo locale = contextWeb.Locale;
			if (locale == null)
			{
				throw new ArgumentNullException("SPContext.Current.Web.Locale");
			}
			parameter = locale.Name;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1684943713u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Ignored unexpected error while trying to get locale for search RSS generation: {0}", ex3.GetType());
		}
		try
		{
			text4 = contextWeb.Url + "/_layouts/images/homepage.gif";
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(1684943714u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Ignored unexpected error while trying to get portal image url for search RSS generation: {0}", ex4.GetType());
		}
		try
		{
			text5 = contextWeb.Url + "/_layouts/RssXslt.aspx";
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(1684943715u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Ignored unexpected error while trying to get portal image url for search RSS generation: {0}", ex5.GetType());
		}
		try
		{
			text6 = contextSite.Url;
		}
		catch (Exception ex6)
		{
			ULS.SendTraceTag(1684943716u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Ignored unexpected error while trying to get site Url for search RSS generation: {0}", ex6.GetType());
		}
		string parameter2 = DateTime.UtcNow.ToString("r", DateTimeFormatInfo.InvariantInfo);
		string text8 = null;
		try
		{
			XsltArgumentList xsltArgumentList = new XsltArgumentList();
			xsltArgumentList.AddParam("channelTitle", string.Empty, string.Format(CultureInfo.CurrentUICulture, WebPartPlatform.Current.GetLocResourceString(LocStringId.Search_SearchResultRSS_Title), new object[1] { text }));
			xsltArgumentList.AddParam("channelDescription", string.Empty, WebPartPlatform.Current.GetLocResourceString(LocStringId.Search_SearchResultRSS_Description));
			xsltArgumentList.AddParam("channelDescriptionNoResults", string.Empty, WebPartPlatform.Current.GetLocResourceString(LocStringId.Search_SearchResultRSS_DescriptionNoResult));
			xsltArgumentList.AddParam("rssGenerator", string.Empty, WebPartPlatform.Current.GetLocResourceString(LocStringId.Search_SearchResultRSS_Generator));
			xsltArgumentList.AddParam("noTitle", string.Empty, WebPartPlatform.Current.GetLocResourceString(LocStringId.Search_SearchResultRSS_NoTitle));
			xsltArgumentList.AddParam("queryKeyword", string.Empty, text);
			xsltArgumentList.AddParam("queryScope", string.Empty, text2);
			xsltArgumentList.AddParam("srchResultPage", string.Empty, SPHttpUtility.HtmlUrlAttributeEncode(text3));
			xsltArgumentList.AddParam("locale", string.Empty, parameter);
			xsltArgumentList.AddParam("channelImageUrl", string.Empty, SPHttpUtility.HtmlUrlAttributeEncode(text4));
			xsltArgumentList.AddParam("lastBuildDate", string.Empty, parameter2);
			xsltArgumentList.AddParam("clientTransformStyleSheet", string.Empty, SPHttpUtility.HtmlUrlAttributeEncode(text5));
			xsltArgumentList.AddParam("siteUrl", string.Empty, SPHttpUtility.HtmlUrlAttributeEncode(text6));
			xsltArgumentList.AddParam("styleSheetLink", string.Empty, SPHttpUtility.HtmlUrlAttributeEncode(text6 + "/_layouts/" + text7 + "/styles/search.css"));
			xsltArgumentList.AddParam("defaultpeoplescopetitle", string.Empty, DefaultPeopleScopeTitle);
			RSSTransformRuntime extension = new RSSTransformRuntime();
			xsltArgumentList.AddExtensionObject("http://schemas.microsoft.com/WebParts/v3/srchrss/runtime", extension);
			text8 = TransformResultsToRss(srchResultXml, xslCompiledTransform, xsltArgumentList);
		}
		catch (Exception ex7)
		{
			ULS.SendTraceTag(1684943717u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "RSS transform failed for search RSS feed. {0}", ex7.GetType());
			GenerateFailureRSS(output, fetchResultsFail: false);
			return;
		}
		if (string.IsNullOrEmpty(text8))
		{
			ULS.SendTraceTag(1684943718u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "RSS transform returned null or empty string for search RSS feed.");
			GenerateFailureRSS(output, fetchResultsFail: false);
		}
		else
		{
			output.Write(text8);
			output.Flush();
		}
		output.Flush();
	}

	private static string TransformResultsToRss(XmlDocument srchResultXml, XslCompiledTransform transform, XsltArgumentList args)
	{
		string text = null;
		MemoryStream memoryStream = new MemoryStream();
		using StreamReader streamReader = new StreamReader(memoryStream, detectEncodingFromByteOrderMarks: true);
		using (XmlWriter results = XmlWriter.Create(memoryStream, transform.OutputSettings))
		{
			transform.Transform(srchResultXml, args, results, null);
		}
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return streamReader.ReadToEnd();
	}
}
