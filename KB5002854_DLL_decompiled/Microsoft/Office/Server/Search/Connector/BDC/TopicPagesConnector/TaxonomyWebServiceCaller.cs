using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Services.Protocols;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

internal class TaxonomyWebServiceCaller
{
	internal const string NoIndexName = "ROBOTS";

	internal const string NoIndexValue = "noindex";

	private const int NumberOfRetries = 3;

	private PublishingServiceImpl publishingServiceCaller;

	public TaxonomyWebServiceCaller(string serverUrl, string crawlTarget, bool useSslWithCT, bool useCTForIntranet, IConnectionContext connectionContext, int dataTimeout)
	{
		publishingServiceCaller = new PublishingServiceImpl(serverUrl, crawlTarget, useSslWithCT, useCTForIntranet);
		publishingServiceCaller.Credentials = CredentialCache.DefaultCredentials;
		publishingServiceCaller.Timeout = dataTimeout * 1000;
		if (connectionContext == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(connectionContext.UserAgent))
		{
			publishingServiceCaller.UserAgent = connectionContext.UserAgent;
		}
		IProxyInfo proxyInfo = connectionContext.ProxyInfo;
		if (proxyInfo == null)
		{
			return;
		}
		string proxyBypassList = proxyInfo.ProxyBypassList;
		if (!string.IsNullOrEmpty(proxyBypassList))
		{
			proxyBypassList.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		}
		WebProxy webProxy = GetWebProxy(connectionContext);
		if (webProxy == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(proxyInfo.ProxyUserName) && !string.IsNullOrEmpty(proxyInfo.ProxyPassword))
		{
			int num = proxyInfo.ProxyUserName.IndexOf('\\');
			if (num != -1)
			{
				string userName = proxyInfo.ProxyUserName.Substring(num + 1);
				string domain = proxyInfo.ProxyUserName.Substring(0, num);
				webProxy.Credentials = new NetworkCredential(userName, proxyInfo.ProxyPassword, domain);
			}
			else
			{
				webProxy.Credentials = new NetworkCredential(proxyInfo.ProxyUserName, proxyInfo.ProxyPassword);
			}
		}
		publishingServiceCaller.Proxy = webProxy;
	}

	private static TaxonomyProperty GetNoIndexProperty()
	{
		return new TaxonomyProperty("ROBOTS", "NoIndex", ConnectorConstants.PropertySetGuidForNoIndex);
	}

	private static WebProxy GetWebProxy(IConnectionContext connectionContext)
	{
		WebProxy webProxy = null;
		IProxyInfo proxyInfo = connectionContext.ProxyInfo;
		if (proxyInfo != null && !string.IsNullOrEmpty(proxyInfo.ProxyServer))
		{
			string[] source = new string[0];
			string proxyBypassList = proxyInfo.ProxyBypassList;
			if (!string.IsNullOrEmpty(proxyBypassList))
			{
				source = proxyBypassList.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			}
			source = source.Select((string pattern) => string.Join(".*", pattern.Split('*').Select(Regex.Escape))).ToArray();
			webProxy = new WebProxy(proxyInfo.ProxyServer, proxyInfo.BypassProxyForLocalAddress, source);
			if (!string.IsNullOrEmpty(proxyInfo.ProxyUserName) && !string.IsNullOrEmpty(proxyInfo.ProxyPassword))
			{
				int num = proxyInfo.ProxyUserName.IndexOf('\\');
				if (num != -1)
				{
					string userName = proxyInfo.ProxyUserName.Substring(num + 1);
					string domain = proxyInfo.ProxyUserName.Substring(0, num);
					webProxy.Credentials = new NetworkCredential(userName, proxyInfo.ProxyPassword, domain);
				}
				else
				{
					webProxy.Credentials = new NetworkCredential(proxyInfo.ProxyUserName, proxyInfo.ProxyPassword);
				}
			}
		}
		return webProxy;
	}

	public TaxonomyRootWeb[] GetRoots(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			throw new ArgumentNullException(path);
		}
		ULS.SendTraceTag(901465u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "TaxonomyWebServiceCaller.GetRoots : Entering with path = '{0}'.", path);
		List<TaxonomyRootWeb> list = new List<TaxonomyRootWeb>();
		ContentSlice[] array = null;
		try
		{
			array = publishingServiceCaller.GetAllContentSlices();
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(901466u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "TaxonomyWebServiceCaller.GetRoots : Obtained 0 rootwebs for path = '{0}'. Exception = {1}", path, ex);
		}
		Uri uri = new Uri(HttpUtility.UrlDecode(path));
		Guid sPOContentDbId = PropertiesInUrl.GetSPOContentDbId(uri.Query);
		if (array != null && array.Length > 0)
		{
			ContentDbsCache.PopulateCache(array);
			list = new List<TaxonomyRootWeb>();
			for (int i = 0; i < array.Length; i++)
			{
				TaxonomyRootWeb taxonomyRootWebFromContentSlice = GetTaxonomyRootWebFromContentSlice(array[i], path);
				if (sPOContentDbId != Guid.Empty)
				{
					if (array[i].Id == sPOContentDbId)
					{
						list.Add(taxonomyRootWebFromContentSlice);
					}
				}
				else
				{
					list.Add(taxonomyRootWebFromContentSlice);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(1709534u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "TaxonomyWebServiceCaller.GetRoots : Obtained 0 rootwebs for path = '{0}'.", path);
		}
		ULS.SendTraceTag(901467u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "TaxonomyWebServiceCaller.GetRoots : Leaving.path = '{0}' Count of root webs = '{1}.", path, list.Count);
		return list.ToArray();
	}

	public TaxonomyRootWeb GetSpecifiedRoot(string webPath)
	{
		ULS.SendTraceTag(901468u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "TaxonomyWebServiceCaller.GetSpecifiedRoot : Entering. Path = '{0}'.", webPath);
		TaxonomyRootWeb taxonomyRootWeb = new TaxonomyRootWeb();
		taxonomyRootWeb.Name = Guid.NewGuid().ToString();
		taxonomyRootWeb.Path = webPath;
		new Uri(webPath);
		taxonomyRootWeb.ChangeLogCrawlRole = 1;
		taxonomyRootWeb.OtherProperties = new TaxonomyProperty[1];
		taxonomyRootWeb.OtherProperties[0] = GetNoIndexProperty();
		return taxonomyRootWeb;
	}

	public List<TaxonomyWeb> GetAllTaxonomyWebs(string rootPath, Guid dbId, ref string SyncCookie)
	{
		ULS.SendTraceTag(901469u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "TaxonomyWebServiceCaller.GetAllTaxonomyWebs : Entering. Path = '{0}', dbId = '{1}', SyncCookie = '{2}'.", rootPath, dbId, string.IsNullOrEmpty(SyncCookie) ? "(empty)" : SyncCookie);
		List<TaxonomyWeb> list = new List<TaxonomyWeb>();
		List<FriendlyUrlBasedWeb> allWebs = GetAllWebs(dbId);
		if (allWebs != null && allWebs.Count > 0)
		{
			foreach (FriendlyUrlBasedWeb item in allWebs)
			{
				TaxonomyWeb taxonomyWebFromFriendlyUrlBasedWeb = GetTaxonomyWebFromFriendlyUrlBasedWeb(item, rootPath);
				list.Add(taxonomyWebFromFriendlyUrlBasedWeb);
			}
		}
		SyncCookie = GetSyncCookieFromCache(dbId);
		ULS.SendTraceTag(901470u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Medium, "TaxonomyWebServiceCaller.GetAllTaxonomyWebs : Leaving. Path = '{0}', dbId = '{1}', SyncCookie = '{2}'. Number of webs = '{3}'", rootPath, dbId, string.IsNullOrEmpty(SyncCookie) ? "(empty)" : SyncCookie, list.Count);
		return list;
	}

	private List<FriendlyUrlBasedWeb> GetAllWebs(Guid dbId)
	{
		List<FriendlyUrlBasedWeb> list = new List<FriendlyUrlBasedWeb>();
		string pagingToken = string.Empty;
		FriendlyUrlBasedWeb[] array = null;
		do
		{
			try
			{
				array = publishingServiceCaller.GetFriendlyUrlBasedWebs(dbId, ref pagingToken);
				if (array != null && array.Length > 0)
				{
					for (int i = 0; i < array.Length; i++)
					{
						list.Add(array[i]);
					}
				}
			}
			catch (SoapException ex)
			{
				ULS.SendTraceTag(901471u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "TaxonomyWebServiceCaller.GetAllWebs ('{0}'): Failed. Exception : {1}.", dbId, ex.ToString());
				throw;
			}
			catch (WebException ex2)
			{
				ULS.SendTraceTag(5587870u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "TaxonomyWebServiceCaller.GetAllWebs : Failed. Exception : {0}.", ex2.Message);
				throw;
			}
		}
		while (!string.IsNullOrEmpty(pagingToken) && array != null && array.Length > 0);
		return list;
	}

	public List<TaxonomyWeb> GetChangedTaxonomyWebs(string rootPath, Guid dbId, ref string SyncCookie)
	{
		ULS.SendTraceTag(901472u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "TaxonomyWebServiceCaller.GetChangedTaxonomyWebs : Entering. Path = '{0}', dbId = '{1}', SyncCookie = '{2}'.", rootPath, dbId, string.IsNullOrEmpty(SyncCookie) ? "(empty)" : SyncCookie);
		List<TaxonomyWeb> list = new List<TaxonomyWeb>();
		List<FriendlyUrlBasedWeb> changedWebsFromWebService = GetChangedWebsFromWebService(dbId, SyncCookie);
		if (changedWebsFromWebService != null && changedWebsFromWebService.Count > 0)
		{
			foreach (FriendlyUrlBasedWeb item in changedWebsFromWebService)
			{
				TaxonomyWeb taxonomyWebFromFriendlyUrlBasedWeb = GetTaxonomyWebFromFriendlyUrlBasedWeb(item, rootPath);
				list.Add(taxonomyWebFromFriendlyUrlBasedWeb);
			}
		}
		SyncCookie = GetSyncCookieFromCache(dbId);
		ULS.SendTraceTag(901473u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Medium, "TaxonomyWebServiceCaller.GetChangedTaxonomyWebs : Leaving. Path = '{0}', dbId = '{1}', SyncCookie = '{2}'. Number of webs = '{3}'", rootPath, dbId, string.IsNullOrEmpty(SyncCookie) ? "(empty)" : SyncCookie, list.Count);
		return list;
	}

	private static TaxonomyWeb GetTaxonomyWebFromFriendlyUrlBasedWeb(FriendlyUrlBasedWeb web, string rootPath)
	{
		TaxonomyWeb taxonomyWeb = new TaxonomyWeb();
		PropertiesInUrl propertiesInUrl = new PropertiesInUrl();
		propertiesInUrl.WebId = web.WebId.ToString();
		propertiesInUrl.SiteId = web.SiteId.ToString();
		propertiesInUrl.RelativeUrl = "/";
		taxonomyWeb.Name = Guid.NewGuid().ToString();
		taxonomyWeb.Path = ConnectorUrlMapper.GetAccessUrl(rootPath, "taxonomyweb", propertiesInUrl);
		taxonomyWeb.ChangeType = GetChangeType(web.TypeOfChange);
		taxonomyWeb.ChangeLogCrawlRole = 2;
		taxonomyWeb.OtherProperties = new TaxonomyProperty[1];
		taxonomyWeb.OtherProperties[0] = GetNoIndexProperty();
		taxonomyWeb.ParentId = rootPath;
		return taxonomyWeb;
	}

	private static TaxonomyRootWeb GetTaxonomyRootWebFromContentSlice(ContentSlice slice, string path)
	{
		PropertiesInUrl propertiesInUrl = new PropertiesInUrl();
		propertiesInUrl.ContentDbId = slice.Id.ToString();
		propertiesInUrl.RelativeUrl = "/";
		TaxonomyRootWeb taxonomyRootWeb = new TaxonomyRootWeb();
		taxonomyRootWeb.Name = Guid.NewGuid().ToString();
		taxonomyRootWeb.Path = ConnectorUrlMapper.GetAccessUrl(path, "taxonomyrootweb", propertiesInUrl);
		taxonomyRootWeb.ChangeLogCrawlRole = 1;
		taxonomyRootWeb.LastModified = DateTime.Now.ToUniversalTime();
		taxonomyRootWeb.ParentId = string.Empty;
		taxonomyRootWeb.OtherProperties = new TaxonomyProperty[1];
		taxonomyRootWeb.OtherProperties[0] = GetNoIndexProperty();
		return taxonomyRootWeb;
	}

	private List<FriendlyUrlBasedWeb> GetChangedWebsFromWebService(Guid dbId, string SyncCookie)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TPConnector-GetChangedWebsFromWS", TaggingUtilities.ReserveTag(6108949u), TaggingUtilities.ReserveTag(6108950u), TaggingUtilities.ReserveTag(6108951u), (SPLogType)0);
		List<FriendlyUrlBasedWeb> list = new List<FriendlyUrlBasedWeb>();
		string pagingToken = string.Empty;
		FriendlyUrlBasedWeb[] array = null;
		do
		{
			try
			{
				array = publishingServiceCaller.GetChangedFriendlyUrlBasedWebs(dbId, SyncCookie, ref pagingToken);
				if (array != null && array.Length > 0)
				{
					for (int i = 0; i < array.Length; i++)
					{
						list.Add(array[i]);
					}
				}
			}
			catch (SoapException ex)
			{
				ULS.SendTraceTag(901474u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "TaxonomyWebServiceCaller.GetChangedWebs ('{0}'): Failed. Exception : {1}.", dbId, ex.ToString());
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6108952u), ex);
				throw;
			}
			catch (WebException ex2)
			{
				ULS.SendTraceTag(5587871u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "TaxonomyWebServiceCaller.GetChangedWebs ('{0}'): Failed. Exception : {1}.", dbId, ex2.ToString());
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6108953u), ex2);
				throw;
			}
			catch (Exception ex3)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6108954u), ex3);
				throw;
			}
		}
		while (!string.IsNullOrEmpty(pagingToken) && array != null && array.Length > 0);
		sPReliabilityMonitor.Success();
		return list;
	}

	public TaxonomyWeb GetSpecifiedTaxonomyWeb(string webPath)
	{
		if (string.IsNullOrEmpty(webPath))
		{
			throw new ArgumentNullException("webPath");
		}
		TaxonomyWeb taxonomyWeb = new TaxonomyWeb();
		taxonomyWeb.Name = Guid.NewGuid().ToString();
		taxonomyWeb.Path = webPath;
		taxonomyWeb.ChangeLogCrawlRole = 2;
		taxonomyWeb.OtherProperties = new TaxonomyProperty[1];
		taxonomyWeb.OtherProperties[0] = GetNoIndexProperty();
		new Uri(webPath);
		ULS.SendTraceTag(901475u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "TaxonomyWebServiceCaller.GetSpecifiedTaxonomyWeb : Leaving.webPath = '{0}'.", webPath);
		return taxonomyWeb;
	}

	public List<TaxonomyTerm> GetAllTerms(string topicPagesWebPath)
	{
		if (string.IsNullOrEmpty(topicPagesWebPath))
		{
			throw new ArgumentNullException("topicPagesWebPath");
		}
		ULS.SendTraceTag(901504u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "TaxonomyWebServiceCaller.GetAllTerms : Entering.topicPagesWebPath = '{0}'.", topicPagesWebPath);
		List<TaxonomyTerm> list = new List<TaxonomyTerm>();
		ConnectorUrlMapper.GetDisplayUrl(topicPagesWebPath);
		ConnectorUrlMapper.ParseUrl(topicPagesWebPath, out var properties);
		List<FriendlyUrl> allFriendlyUrls = GetAllFriendlyUrls(Guid.Parse(properties.SiteId), Guid.Parse(properties.WebId));
		if (allFriendlyUrls != null)
		{
			foreach (FriendlyUrl item in allFriendlyUrls)
			{
				TaxonomyTerm taxonomyTermFromFriendlyUrl = GetTaxonomyTermFromFriendlyUrl(item, topicPagesWebPath, setParentPath: true);
				if (taxonomyTermFromFriendlyUrl != null)
				{
					list.Add(taxonomyTermFromFriendlyUrl);
				}
			}
		}
		ULS.SendTraceTag(901505u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "TaxonomyWebServiceCaller.GetAllTerms : Leaving.topicPagesWebPath = '{0}'. Count of Urls returned = '{1}'", topicPagesWebPath, allFriendlyUrls?.Count ?? 0);
		return list;
	}

	private List<FriendlyUrl> GetAllFriendlyUrls(Guid siteId, Guid webId)
	{
		List<FriendlyUrl> list = new List<FriendlyUrl>();
		string pagingToken = string.Empty;
		FriendlyUrl[] array = null;
		do
		{
			try
			{
				array = GetFriendlyUrlsWithRetry(siteId, webId, isIncremental: false, ref pagingToken);
				if (!string.IsNullOrEmpty(pagingToken))
				{
					ULS.SendTraceTag(901506u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Medium, "TaxonomyWebServiceCaller.GetAllFriendlyUrls : WS returned non-empty paging token so we would need page.web url = '{0}' Paging Token = '{1}'.", webId, pagingToken);
				}
				if (array != null && array.Length > 0)
				{
					for (int i = 0; i < array.Length; i++)
					{
						list.Add(array[i]);
					}
				}
				ULS.SendTraceTag(901507u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "TaxonomyWebServiceCaller.GetAllFriendlyUrls : WS returned '{0}' friendly Urls.web url = '{1}'.", (array != null) ? array.Length : 0, webId);
			}
			catch (SoapException ex)
			{
				ULS.SendTraceTag(901508u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "TaxonomyWebServiceCaller.GetAllFriendlyUrls ('{0}'): Failed. Exception : {1}.", webId, ex.ToString());
				throw;
			}
			catch (WebException ex2)
			{
				ULS.SendTraceTag(5587872u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "TaxonomyWebServiceCaller.GetAllFriendlyUrls : Failed. Exception : {0}.", ex2.Message);
				throw;
			}
		}
		while (!string.IsNullOrEmpty(pagingToken) && array != null && array.Length > 0);
		return list;
	}

	private FriendlyUrl[] GetFriendlyUrlsWithRetry(Guid siteId, Guid webId, bool isIncremental, ref string pagingToken)
	{
		FriendlyUrl[] array = null;
		int num = 0;
		while (true)
		{
			try
			{
				ULS.SendTraceTag(901509u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Medium, "TaxonomyWebServiceCaller.GetAllFriendlyUrlsWithRetry('{0}'): pagingToken = {1}.", webId, string.IsNullOrEmpty(pagingToken) ? "(empty)" : pagingToken);
				if (!isIncremental)
				{
					return publishingServiceCaller.GetAllFriendlyUrls(siteId, webId, ref pagingToken);
				}
				return publishingServiceCaller.GetChangedFriendlyUrls(siteId, webId, ref pagingToken);
			}
			catch (SoapException ex)
			{
				ULS.SendTraceTag(901511u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "TaxonomyWebServiceCaller.GetAllFriendlyUrls('{0}'): Soap Exception : {1}.", webId, ex);
				throw;
			}
			catch (WebException ex2)
			{
				if (num >= 2)
				{
					ULS.SendTraceTag(7893277u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "TaxonomyWebServiceCaller.GetAllFriendlyUrlsWithRetry('{0}'): Last retry failed. Web Exception : {1}.", webId, ex2);
					throw;
				}
				ULS.SendTraceTag(901510u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Medium, "TaxonomyWebServiceCaller.GetAllFriendlyUrlsWithRetry('{0}'): Retry Number {1}. Web Exception : {2}.", webId, num + 1, ex2);
			}
			num++;
		}
	}

	public List<TaxonomyTerm> GetChangedTerms(string topicPagesWebPath)
	{
		if (string.IsNullOrEmpty(topicPagesWebPath))
		{
			throw new ArgumentNullException("topicPagesWebPath");
		}
		ULS.SendTraceTag(901512u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "TaxonomyWebServiceCaller.GetChangedTerms : Entering.topicPagesWebPath = '{0}'.", topicPagesWebPath);
		List<TaxonomyTerm> list = new List<TaxonomyTerm>();
		ConnectorUrlMapper.GetDisplayUrl(topicPagesWebPath);
		ConnectorUrlMapper.ParseUrl(topicPagesWebPath, out var properties);
		List<FriendlyUrl> changedFriendlyUrls = GetChangedFriendlyUrls(Guid.Parse(properties.SiteId), Guid.Parse(properties.WebId));
		if (changedFriendlyUrls != null)
		{
			foreach (FriendlyUrl item in changedFriendlyUrls)
			{
				TaxonomyTerm taxonomyTermFromFriendlyUrl = GetTaxonomyTermFromFriendlyUrl(item, topicPagesWebPath, setParentPath: true);
				if (taxonomyTermFromFriendlyUrl != null)
				{
					list.Add(taxonomyTermFromFriendlyUrl);
				}
			}
		}
		ULS.SendTraceTag(901513u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "TaxonomyWebServiceCaller.GetChangedTerms : Leaving.topicPagesWebPath = '{0}'. Count of Urls returned = '{1}'", topicPagesWebPath, changedFriendlyUrls?.Count ?? 0);
		return list;
	}

	private List<FriendlyUrl> GetChangedFriendlyUrls(Guid siteId, Guid webId)
	{
		List<FriendlyUrl> list = new List<FriendlyUrl>();
		string pagingToken = string.Empty;
		FriendlyUrl[] array = null;
		do
		{
			try
			{
				array = GetFriendlyUrlsWithRetry(siteId, webId, isIncremental: true, ref pagingToken);
				if (!string.IsNullOrEmpty(pagingToken))
				{
					ULS.SendTraceTag(901514u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Medium, "TaxonomyWebServiceCaller.GetChangedFriendlyUrls : WS returned non-empty paging token so we would need page.web url = '{0}' Paging Token = '{1}'.", webId, pagingToken);
				}
				if (array != null && array.Length > 0)
				{
					for (int i = 0; i < array.Length; i++)
					{
						list.Add(array[i]);
					}
				}
				ULS.SendTraceTag(901515u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Verbose, "TaxonomyWebServiceCaller.GetChangedFriendlyUrls : WS returned '{0}' friendly Urls.web url = '{1}'.", (array != null) ? array.Length : 0, webId);
			}
			catch (SoapException ex)
			{
				ULS.SendTraceTag(901516u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "TaxonomyWebServiceCaller.GetChangedFriendlyUrls ('{0}'): Failed. Exception : {1}.", webId, ex.ToString());
				throw;
			}
			catch (WebException ex2)
			{
				ULS.SendTraceTag(5587874u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "TaxonomyWebServiceCaller.GetChangedFriendlyUrls : Failed. Exception : {0}.", ex2.Message);
				throw;
			}
		}
		while (!string.IsNullOrEmpty(pagingToken) && array != null && array.Length > 0);
		return list;
	}

	public TaxonomyTerm GetSpecifiedTerm(string friendlyUrlPath)
	{
		TaxonomyTerm taxonomyTerm = null;
		ULS.SendTraceTag(901517u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Medium, "TaxonomyWebServiceCaller.GetSpecifiedTerm : Path = '{0}'. This method should get called very infrequently.", friendlyUrlPath);
		int num = 0;
		while (true)
		{
			string displayUrl = ConnectorUrlMapper.GetDisplayUrl(friendlyUrlPath);
			try
			{
				FriendlyUrl friendlyUrl = publishingServiceCaller.GetFriendlyUrl(displayUrl);
				taxonomyTerm = GetTaxonomyTermFromFriendlyUrl(friendlyUrl, friendlyUrlPath, setParentPath: false);
				ULS.SendTraceTag(901518u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Medium, "TaxonomyWebServiceCaller.GetSpecifiedTerm : LeavingPath = '{0}'. Friendly Url path = '{1}'. Term = '{2}' ", friendlyUrlPath, (friendlyUrl == null || friendlyUrl.Path == null) ? "(friendlyUrl is null)" : friendlyUrl.Path, (taxonomyTerm == null || taxonomyTerm.Path == null) ? "(term is null)" : taxonomyTerm.Path);
				return taxonomyTerm;
			}
			catch (SoapException ex)
			{
				ULS.SendTraceTag(5587875u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "TaxonomyWebServiceCaller.GetSpecifiedTerm('{0}'): Failed. Soap Exception : {1}.", friendlyUrlPath, ex);
				throw;
			}
			catch (WebException ex2)
			{
				if (num >= 2)
				{
					ULS.SendTraceTag(5587904u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, "TaxonomyWebServiceCaller.GetSpecifiedTerm('{0}') : Last retry failed. Web Exception : {1}.", friendlyUrlPath, ex2);
					throw;
				}
				Thread.Sleep(1000);
				ULS.SendTraceTag(7455168u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Medium, "TaxonomyWebServiceCaller.GetSpecifiedTerm('{0}') : Network retry number {1}. Web Exception : {2}.", friendlyUrlPath, num + 1, ex2);
			}
			num++;
		}
	}

	private static TaxonomyTerm GetTaxonomyTermFromFriendlyUrl(FriendlyUrl friendlyUrl, string parentPath, bool setParentPath)
	{
		TaxonomyTerm taxonomyTerm = null;
		if (friendlyUrl != null && !string.IsNullOrEmpty(friendlyUrl.SearchUrl))
		{
			taxonomyTerm = new TaxonomyTerm();
			PropertiesInUrl propertiesInUrl = new PropertiesInUrl();
			propertiesInUrl.ProtocolParameter = GetProtocolParameter(friendlyUrl);
			propertiesInUrl.RelativeUrl = friendlyUrl.ServerRelativeUrl;
			propertiesInUrl.HostHeaderName = friendlyUrl.HostName;
			taxonomyTerm.Path = ConnectorUrlMapper.GetAccessUrl(ConnectorUrlMapper.ConcatUrls(parentPath, friendlyUrl.ServerRelativeUrl), "taxonomyterm", propertiesInUrl);
			taxonomyTerm.Name = string.Empty;
			taxonomyTerm.SecurityDescriptor = friendlyUrl.SecurityDescriptor;
			taxonomyTerm.CustomProperty = friendlyUrl.CustomProperty;
			taxonomyTerm.Extension = ".aspx";
			taxonomyTerm.Title = friendlyUrl.Title;
			taxonomyTerm.UniqueWebId = friendlyUrl.UniqueId;
			taxonomyTerm.LastModified = DateTime.Now.ToUniversalTime();
			taxonomyTerm.ChangeLogCrawlRole = 2;
			taxonomyTerm.ChangeType = GetChangeType(friendlyUrl.TypeOfChange);
			if (setParentPath)
			{
				taxonomyTerm.ParentId = parentPath;
			}
			taxonomyTerm.OtherProperties = GetTaxonomyProperties(friendlyUrl, taxonomyTerm);
		}
		return taxonomyTerm;
	}

	private static string GetProtocolParameter(FriendlyUrl friendlyUrl)
	{
		string result = "topicpages";
		if (friendlyUrl != null && friendlyUrl.SearchUrl != null && friendlyUrl.SearchUrl.StartsWith("sts4s", StringComparison.OrdinalIgnoreCase))
		{
			result = "topicpagess";
		}
		return result;
	}

	private static TaxonomyProperty[] GetTaxonomyProperties(FriendlyUrl friendlyUrl, TaxonomyTerm term)
	{
		List<TaxonomyProperty> list = new List<TaxonomyProperty>();
		if ((friendlyUrl != null) & (friendlyUrl.SearchUrl != null))
		{
			list.Add(new TaxonomyProperty("LINK.OFFICECHILD", friendlyUrl.SearchUrl, ConnectorConstants.OfficeChildPropertySetGuid));
		}
		if (!string.IsNullOrWhiteSpace(friendlyUrl.Name))
		{
			list.Add(new TaxonomyProperty("TermTitle", friendlyUrl.Name, ConnectorConstants.SEORobotsPropertiesGuid));
		}
		if (!string.IsNullOrEmpty(friendlyUrl.SeoPropertyChangeFrequency))
		{
			list.Add(new TaxonomyProperty("ows_q_CHCS_TermSitemapChangeFrequency", friendlyUrl.SeoPropertyChangeFrequency, ConnectorConstants.AutoCreateManagedPropertiesGuid));
		}
		if (!string.IsNullOrEmpty(friendlyUrl.SeoPropertyBrowserTitle))
		{
			list.Add(new TaxonomyProperty("ows_q_TEXT_SeoBrowserTitle", friendlyUrl.SeoPropertyBrowserTitle, ConnectorConstants.AutoCreateManagedPropertiesGuid));
		}
		if (!string.IsNullOrEmpty(friendlyUrl.SeoPropertyKeywords))
		{
			list.Add(new TaxonomyProperty("ows_q_TEXT_SeoKeywords", friendlyUrl.SeoPropertyKeywords, ConnectorConstants.AutoCreateManagedPropertiesGuid));
		}
		if (!string.IsNullOrEmpty(friendlyUrl.SeoPropertyDescription))
		{
			list.Add(new TaxonomyProperty("ows_q_TEXT_SeoMetaDescription", friendlyUrl.SeoPropertyDescription, ConnectorConstants.AutoCreateManagedPropertiesGuid));
		}
		if (!string.IsNullOrEmpty(friendlyUrl.SeoPropertyPriority))
		{
			list.Add(new TaxonomyProperty("ows_q_NMBR_TermSitemapPriority", friendlyUrl.SeoPropertyPriority, ConnectorConstants.AutoCreateManagedPropertiesGuid));
		}
		if (!string.IsNullOrEmpty(friendlyUrl.SeoPropertyInternetSearchEngineInclusion))
		{
			list.Add(new TaxonomyProperty("ows_RobotsNoIndex", friendlyUrl.SeoPropertyInternetSearchEngineInclusion, ConnectorConstants.SEORobotsPropertiesGuid));
		}
		return list.ToArray();
	}

	private static int GetChangeType(ChangeType changeType)
	{
		int result = 0;
		switch (changeType)
		{
		case ChangeType.Add:
			result = 0;
			break;
		case ChangeType.Delete:
			result = 1;
			break;
		case ChangeType.Update:
			result = 2;
			break;
		}
		return result;
	}

	internal string GetSyncCookieFromCache(Guid dbId)
	{
		string value = null;
		try
		{
			value = ContentDbsCache.GetChangeId(dbId);
		}
		catch (KeyNotFoundException)
		{
		}
		if (string.IsNullOrEmpty(value))
		{
			ContentSlice[] allContentSlices = publishingServiceCaller.GetAllContentSlices();
			ContentDbsCache.PopulateCache(allContentSlices);
		}
		return ContentDbsCache.GetChangeId(dbId);
	}
}
