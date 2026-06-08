using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.lib.OM.Analytics;

public sealed class ContentSignalStoreClient : IContentSignalStoreClient
{
	private readonly IAnalyticsServiceApplication _ssaProxy;

	private readonly IInsertedSignalsLogSessionFactory _factory;

	internal static readonly InsertionPoint SharePointSignalInsertionPoint = InsertionPoint.InternalFrontEnd;

	public ContentSignalStoreClient()
		: this(GetSsaProxy(), new InsertedSignalsLogSessionFactory(SharePointSignalInsertionPoint, new InsertedSignalsSlapiLogger()))
	{
	}

	public ContentSignalStoreClient(IAnalyticsServiceApplication ssaProxy)
		: this(ssaProxy, new InsertedSignalsLogSessionFactory(SharePointSignalInsertionPoint, new InsertedSignalsSlapiLogger()))
	{
	}

	internal ContentSignalStoreClient(IAnalyticsServiceApplication ssaProxy, IInsertedSignalsLogSessionFactory factory)
	{
		if (ssaProxy == null)
		{
			ULS.SendTraceTag(6570267u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "IAnalyticsServiceApplication is null");
			throw new NullReferenceException("SearchServiceApplications proxy is null");
		}
		_ssaProxy = ssaProxy;
		_factory = factory;
	}

	private static IAnalyticsServiceApplication GetSsaProxy()
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(6570268u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "SPFarm.Local is null");
			throw new NullReferenceException("SPFarm.Local");
		}
		SearchQueryAndSiteSettingsServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SearchQueryAndSiteSettingsServiceProxy>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(6570269u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "WebServiceProxy is null");
			throw new NullReferenceException("WebServiceProxy");
		}
		IAnalyticsServiceApplication analyticsServiceApplication = (IAnalyticsServiceApplication)((IEnumerable<SPServiceApplicationProxy>)((SPServiceProxy)value).ApplicationProxies).FirstOrDefault((SPServiceApplicationProxy proxy) => proxy is SearchServiceApplicationProxy);
		if (analyticsServiceApplication == null)
		{
			ULS.SendTraceTag(6570270u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "Could not find any SearchServiceApplicationProxy");
			throw new InvalidOperationException("SearchServiceApplicationProxy not found");
		}
		return analyticsServiceApplication;
	}

	public void SendAnalyticsSignals(IList<AnalyticsSignal> signals)
	{
		InsertedSignalsLogSession insertedSignalsLogSession = _factory.CreateLogSession(signals);
		try
		{
			_ssaProxy.SendAnalyticsSignals(signals);
		}
		catch (Exception exception)
		{
			insertedSignalsLogSession.ReadException(exception);
			throw;
		}
		finally
		{
			insertedSignalsLogSession.Log();
		}
	}
}
