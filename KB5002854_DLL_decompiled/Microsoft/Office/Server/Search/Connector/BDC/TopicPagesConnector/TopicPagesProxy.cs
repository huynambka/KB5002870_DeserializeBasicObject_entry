using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

public class TopicPagesProxy : IDisposable
{
	private string path;

	private string crawlTarget;

	private bool useSslWithCT;

	private bool useCTForIntranet;

	private static Random randomGen = new Random();

	private IConnectionContext connectionContext;

	private int dataTimeout = SearchRegistryConfig.Instance.DataTimeout;

	public TopicPagesProxy(IConnectionContext currentConnectionContext)
	{
		connectionContext = currentConnectionContext;
	}

	public void connect(string folderpath)
	{
		path = folderpath;
	}

	public void SetCrawlTarget(string crawlTarget, bool useSslWithCT, bool useCTForIntranet)
	{
		this.crawlTarget = crawlTarget;
		this.useSslWithCT = useSslWithCT;
		this.useCTForIntranet = useCTForIntranet;
	}

	internal void SetProxyServerInfo(string proxyServerName, string bypassList, bool bypassProxyForLocalAddress)
	{
	}

	private static string GetServerUrl(string path)
	{
		UriBuilder uriBuilder = new UriBuilder(ConnectorUrlMapper.GetDisplayUrl(path));
		uriBuilder.Query = string.Empty;
		uriBuilder.Path = string.Empty;
		return uriBuilder.Uri.ToString();
	}

	private TaxonomyWebServiceCaller CreateCaller()
	{
		return new TaxonomyWebServiceCaller(GetServerUrl(path), crawlTarget, useSslWithCT, useCTForIntranet, connectionContext, dataTimeout);
	}

	[Browsable(true)]
	public TaxonomyRootWeb[] GetRoots()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TPConnector-GetRoots", TaggingUtilities.ReserveTag(6338690u), TaggingUtilities.ReserveTag(6338691u), TaggingUtilities.ReserveTag(6338692u), (SPLogType)0);
		TaxonomyRootWeb[] array = null;
		try
		{
			TaxonomyWebServiceCaller taxonomyWebServiceCaller = CreateCaller();
			array = taxonomyWebServiceCaller.GetRoots(path);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6338693u), ex);
			throw;
		}
		ULS.SendTraceTag(901519u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.Medium, "TopicPagesProxy.GetRoots : Returning '{0}' roots.", (array != null) ? array.Length : 0);
		sPReliabilityMonitor.Success();
		return array;
	}

	[Browsable(true)]
	public TaxonomyRootWeb GetSpecifiedTaxonomyRootWeb(string webPath)
	{
		TaxonomyWebServiceCaller taxonomyWebServiceCaller = CreateCaller();
		return taxonomyWebServiceCaller.GetSpecifiedRoot(webPath);
	}

	[Browsable(true)]
	public TaxonomyWeb[] GetTaxonomyWebs(string rootPath, ref string SyncCookie)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TPConnector-GetTaxonomyWebs", TaggingUtilities.ReserveTag(6338694u), TaggingUtilities.ReserveTag(6338695u), TaggingUtilities.ReserveTag(6338696u), (SPLogType)0);
		List<TaxonomyWeb> list = new List<TaxonomyWeb>();
		try
		{
			TaxonomyWebServiceCaller taxonomyWebServiceCaller = CreateCaller();
			ConnectorUrlMapper.ParseUrl(rootPath, out var properties);
			Guid guid = Guid.Parse(properties.ContentDbId);
			if (string.IsNullOrEmpty(SyncCookie))
			{
				try
				{
					list = taxonomyWebServiceCaller.GetAllTaxonomyWebs(rootPath, guid, ref SyncCookie);
				}
				catch (Exception arg)
				{
					string message = $"RootPath = '{rootPath}', dbId = '{guid}', Exception = '{arg}'";
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6338697u), message);
					throw;
				}
			}
			else
			{
				try
				{
					list = taxonomyWebServiceCaller.GetChangedTaxonomyWebs(rootPath, guid, ref SyncCookie);
				}
				catch (Exception arg2)
				{
					string message2 = $"RootPath = '{rootPath}', dbId = '{guid}', Exception = '{arg2}'";
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6338698u), message2);
					throw;
				}
			}
		}
		catch (Exception arg3)
		{
			string message3 = $"RootPath = '{rootPath}', Exception = '{arg3}'";
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6338699u), message3);
			throw;
		}
		sPReliabilityMonitor.Success();
		return list.ToArray();
	}

	[Browsable(true)]
	public TaxonomyWeb GetSpecifiedTaxonomyWeb(string webPath)
	{
		TaxonomyWebServiceCaller taxonomyWebServiceCaller = CreateCaller();
		return taxonomyWebServiceCaller.GetSpecifiedTaxonomyWeb(webPath);
	}

	[Browsable(true)]
	public TaxonomyTerm[] GetAllTerms(string webPath, ref string SyncCookie)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TPConnector-GetAllTerms", TaggingUtilities.ReserveTag(6338700u), TaggingUtilities.ReserveTag(6338701u), TaggingUtilities.ReserveTag(6338702u), (SPLogType)0);
		List<TaxonomyTerm> list = new List<TaxonomyTerm>();
		try
		{
			TaxonomyWebServiceCaller taxonomyWebServiceCaller = CreateCaller();
			list = taxonomyWebServiceCaller.GetAllTerms(webPath);
		}
		catch (Exception arg)
		{
			string message = $"WebPath = '{webPath}', Exception = '{arg}'";
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6338703u), message);
			throw;
		}
		sPReliabilityMonitor.Success();
		return list.ToArray();
	}

	[Browsable(true)]
	public TaxonomyTerm[] GetAllChangedTerms(string webPath, ref string SyncCookie)
	{
		TaxonomyWebServiceCaller taxonomyWebServiceCaller = CreateCaller();
		List<TaxonomyTerm> list = new List<TaxonomyTerm>();
		if (!string.IsNullOrEmpty(SyncCookie))
		{
			list = taxonomyWebServiceCaller.GetAllTerms(webPath);
		}
		return list.ToArray();
	}

	[Browsable(true)]
	public TaxonomyTerm GetSpecifiedTerm(string termpath)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TPConnector-GetSpecifiedTerm", TaggingUtilities.ReserveTag(6338704u), TaggingUtilities.ReserveTag(6338705u), TaggingUtilities.ReserveTag(6338706u), (SPLogType)0);
		TaxonomyTerm taxonomyTerm = null;
		try
		{
			TaxonomyWebServiceCaller taxonomyWebServiceCaller = CreateCaller();
			taxonomyTerm = taxonomyWebServiceCaller.GetSpecifiedTerm(termpath);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6338707u), ex);
			throw;
		}
		sPReliabilityMonitor.Success();
		return taxonomyTerm;
	}

	public void Dispose()
	{
	}
}
