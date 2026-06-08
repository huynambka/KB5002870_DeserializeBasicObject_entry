using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using Microsoft.PerformancePoint.Scorecards.Analytics;
using Microsoft.PerformancePoint.Scorecards.Extensions;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards;

[DebuggerStepThrough]
[WebServiceBinding(Name = "BIMonitoringAuthoringServiceSoap", Namespace = "https://www.microsoft.com/performancepoint/scorecards")]
public class BIMonitoringAuthoringServiceProxy : SoapHttpClientProtocol, IBIMonitoringAuthoring, IBIMonitoringAuthoringSupport, IBIMonitoringStore
{
	private const string AcceptLanguage = "Accept-Language";

	private CultureInfo storedCurrentUICulture;

	public new string Url
	{
		get
		{
			return base.Url;
		}
		set
		{
			if (string.IsNullOrEmpty(value) || !BpmPropertyLinkBase.ValidateHyperlink(value))
			{
				throw new BpmException(Helper.GetString("InvalidServerUri", Helper.GetCurrentUICulture()), ErrorCode.InvalidUrl);
			}
			base.Url = value;
			AuthenticationManager.Instance.AuthenticateWebService(this);
		}
	}

	private BIMonitoringAuthoringServiceProxy()
	{
	}

	protected override WebRequest GetWebRequest(Uri uri)
	{
		string name = storedCurrentUICulture.Name;
		WebRequest webRequest = base.GetWebRequest(uri);
		webRequest.Headers["Accept-Language"] = name;
		return webRequest;
	}

	public static IBIMonitoringAuthoring CreateInstance(string properties)
	{
		return CreateInstance(properties, -1, CultureInfo.CurrentUICulture);
	}

	public static IBIMonitoringAuthoring CreateInstance(string serviceURL, int timeout, CultureInfo storedCurentUICultureInfo)
	{
		BIMonitoringAuthoringServiceProxy bIMonitoringAuthoringServiceProxy = new BIMonitoringAuthoringServiceProxy();
		try
		{
			bIMonitoringAuthoringServiceProxy.Url = serviceURL;
			bIMonitoringAuthoringServiceProxy.EnableDecompression = true;
			if (timeout >= 0)
			{
				bIMonitoringAuthoringServiceProxy.Timeout = timeout;
			}
			bIMonitoringAuthoringServiceProxy.storedCurrentUICulture = storedCurentUICultureInfo;
			return bIMonitoringAuthoringServiceProxy;
		}
		catch (Exception)
		{
			throw new BpmException(Helper.GetString("InvalidServerUri", Helper.GetCurrentUICulture()), ErrorCode.InvalidUrl);
		}
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/CreateDataSource", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataSource CreateDataSource(string listUrl, DataSource dataSource)
	{
		object[] array = Invoke("CreateDataSource", new object[2] { listUrl, dataSource });
		return (DataSource)array[0];
	}

	public IAsyncResult BeginCreateDataSource(string listUrl, DataSource dataSource, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CreateDataSource", new object[2] { listUrl, dataSource }, callback, asyncState);
	}

	public DataSource EndCreateDataSource(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (DataSource)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/UpdateDataSource", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataSource UpdateDataSource(DataSource dataSource)
	{
		object[] array = Invoke("UpdateDataSource", new object[1] { dataSource });
		return (DataSource)array[0];
	}

	public IAsyncResult BeginUpdateDataSource(DataSource dataSource, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateDataSource", new object[1] { dataSource }, callback, asyncState);
	}

	public DataSource EndUpdateDataSource(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (DataSource)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetDataSource", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataSource GetDataSource(RepositoryLocation location)
	{
		object[] array = Invoke("GetDataSource", new object[1] { location });
		return (DataSource)array[0];
	}

	public IAsyncResult BeginGetDataSource(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetDataSource", new object[1] { location }, callback, asyncState);
	}

	public DataSource EndGetDataSource(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (DataSource)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/DeleteDataSource", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void DeleteDataSource(RepositoryLocation location)
	{
		Invoke("DeleteDataSource", new object[1] { location });
	}

	public IAsyncResult BeginDeleteDataSource(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteDataSource", new object[1] { location }, callback, asyncState);
	}

	public void EndDeleteDataSource(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/CreateKpi", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Kpi CreateKpi(string listUrl, Kpi kpi)
	{
		object[] array = Invoke("CreateKpi", new object[2] { listUrl, kpi });
		return (Kpi)array[0];
	}

	public IAsyncResult BeginCreateKpi(string listUrl, Kpi kpi, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CreateKpi", new object[2] { listUrl, kpi }, callback, asyncState);
	}

	public Kpi EndCreateKpi(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Kpi)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/UpdateKpi", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Kpi UpdateKpi(Kpi kpi)
	{
		object[] array = Invoke("UpdateKpi", new object[1] { kpi });
		return (Kpi)array[0];
	}

	public IAsyncResult BeginUpdateKpi(Kpi kpi, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateKpi", new object[1] { kpi }, callback, asyncState);
	}

	public Kpi EndUpdateKpi(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Kpi)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetKpi", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Kpi GetKpi(RepositoryLocation location)
	{
		object[] array = Invoke("GetKpi", new object[1] { location });
		return (Kpi)array[0];
	}

	public IAsyncResult BeginGetKpi(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetKpi", new object[1] { location }, callback, asyncState);
	}

	public Kpi EndGetKpi(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Kpi)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/DeleteKpi", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void DeleteKpi(RepositoryLocation location)
	{
		Invoke("DeleteKpi", new object[1] { location });
	}

	public IAsyncResult BeginDeleteKpi(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteKpi", new object[1] { location }, callback, asyncState);
	}

	public void EndDeleteKpi(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetKpisFromScorecard", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public KpiCollection GetKpisFromScorecard(RepositoryLocation scorecardLocation)
	{
		object[] array = Invoke("GetKpisFromScorecard", new object[1] { scorecardLocation });
		return (KpiCollection)array[0];
	}

	public IAsyncResult BeginGetKpisFromScorecard(RepositoryLocation scorecardLocation, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetKpisFromScorecard", new object[1] { scorecardLocation }, callback, asyncState);
	}

	public KpiCollection EndGetKpisFromScorecard(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (KpiCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/CreateScorecard", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Scorecard CreateScorecard(string listUrl, Scorecard scorecard)
	{
		object[] array = Invoke("CreateScorecard", new object[2] { listUrl, scorecard });
		return (Scorecard)array[0];
	}

	public IAsyncResult BeginCreateScorecard(string listUrl, Scorecard scorecard, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CreateScorecard", new object[2] { listUrl, scorecard }, callback, asyncState);
	}

	public Scorecard EndCreateScorecard(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Scorecard)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/UpdateScorecard", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Scorecard UpdateScorecard(Scorecard scorecard)
	{
		object[] array = Invoke("UpdateScorecard", new object[1] { scorecard });
		return (Scorecard)array[0];
	}

	public IAsyncResult BeginUpdateScorecard(Scorecard scorecard, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateScorecard", new object[1] { scorecard }, callback, asyncState);
	}

	public Scorecard EndUpdateScorecard(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Scorecard)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetScorecard", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Scorecard GetScorecard(RepositoryLocation location)
	{
		object[] array = Invoke("GetScorecard", new object[1] { location });
		return (Scorecard)array[0];
	}

	public IAsyncResult BeginGetScorecard(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetScorecard", new object[1] { location }, callback, asyncState);
	}

	public Scorecard EndGetScorecard(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Scorecard)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/DeleteScorecard", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void DeleteScorecard(RepositoryLocation location)
	{
		Invoke("DeleteScorecard", new object[1] { location });
	}

	public IAsyncResult BeginDeleteScorecard(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteScorecard", new object[1] { location }, callback, asyncState);
	}

	public void EndDeleteScorecard(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/CreateIndicator", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Indicator CreateIndicator(string listUrl, Indicator indicator)
	{
		object[] array = Invoke("CreateIndicator", new object[2] { listUrl, indicator });
		return (Indicator)array[0];
	}

	public IAsyncResult BeginCreateIndicator(string listUrl, Indicator indicator, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CreateIndicator", new object[2] { listUrl, indicator }, callback, asyncState);
	}

	public Indicator EndCreateIndicator(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Indicator)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/UpdateIndicator", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Indicator UpdateIndicator(Indicator indicator)
	{
		object[] array = Invoke("UpdateIndicator", new object[1] { indicator });
		return (Indicator)array[0];
	}

	public IAsyncResult BeginUpdateIndicator(Indicator indicator, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateIndicator", new object[1] { indicator }, callback, asyncState);
	}

	public Indicator EndUpdateIndicator(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Indicator)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetIndicator", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Indicator GetIndicator(RepositoryLocation location)
	{
		object[] array = Invoke("GetIndicator", new object[1] { location });
		return (Indicator)array[0];
	}

	public IAsyncResult BeginGetIndicator(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetIndicator", new object[1] { location }, callback, asyncState);
	}

	public Indicator EndGetIndicator(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Indicator)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/DeleteIndicator", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void DeleteIndicator(RepositoryLocation location)
	{
		Invoke("DeleteIndicator", new object[1] { location });
	}

	public IAsyncResult BeginDeleteIndicator(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteIndicator", new object[1] { location }, callback, asyncState);
	}

	public void EndDeleteIndicator(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/CreateFilter", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Filter CreateFilter(string listUrl, Filter filter)
	{
		object[] array = Invoke("CreateFilter", new object[2] { listUrl, filter });
		return (Filter)array[0];
	}

	public IAsyncResult BeginCreateFilter(string listUrl, Filter filter, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CreateFilter", new object[2] { listUrl, filter }, callback, asyncState);
	}

	public Filter EndCreateFilter(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Filter)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/UpdateFilter", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Filter UpdateFilter(Filter filter)
	{
		object[] array = Invoke("UpdateFilter", new object[1] { filter });
		return (Filter)array[0];
	}

	public IAsyncResult BeginUpdateFilter(Filter element, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateFilter", new object[1] { element }, callback, asyncState);
	}

	public Filter EndUpdateFilter(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Filter)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetFilter", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Filter GetFilter(RepositoryLocation location)
	{
		object[] array = Invoke("GetFilter", new object[1] { location });
		return (Filter)array[0];
	}

	public IAsyncResult BeginGetFilter(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetFilter", new object[1] { location }, callback, asyncState);
	}

	public Filter EndGetFilter(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Filter)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/DeleteFilter", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void DeleteFilter(RepositoryLocation location)
	{
		Invoke("DeleteFilter", new object[1] { location });
	}

	public IAsyncResult BeginDeleteFilter(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteFilter", new object[1] { location }, callback, asyncState);
	}

	public void EndDeleteFilter(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/CreateReportView", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public ReportView CreateReportView(string listUrl, ReportView reportView)
	{
		object[] array = Invoke("CreateReportView", new object[2] { listUrl, reportView });
		return (ReportView)array[0];
	}

	public IAsyncResult BeginCreateReportView(string listUrl, ReportView reportView, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CreateReportView", new object[2] { listUrl, reportView }, callback, asyncState);
	}

	public ReportView EndCreateReportView(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (ReportView)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/UpdateReportView", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public ReportView UpdateReportView(ReportView reportView)
	{
		object[] array = Invoke("UpdateReportView", new object[1] { reportView });
		return (ReportView)array[0];
	}

	public IAsyncResult BeginUpdateReportView(ReportView reportView, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateReportView", new object[1] { reportView }, callback, asyncState);
	}

	public ReportView EndUpdateReportView(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (ReportView)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetReportView", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public ReportView GetReportView(RepositoryLocation location)
	{
		object[] array = Invoke("GetReportView", new object[1] { location });
		return (ReportView)array[0];
	}

	public IAsyncResult BeginGetReportView(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetReportView", new object[1] { location }, callback, asyncState);
	}

	public ReportView EndGetReportView(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (ReportView)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/DeleteReportView", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void DeleteReportView(RepositoryLocation location)
	{
		Invoke("DeleteReportView", new object[1] { location });
	}

	public IAsyncResult BeginDeleteReportView(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteReportView", new object[1] { location }, callback, asyncState);
	}

	public void EndDeleteReportView(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetMdx", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetMdx(RepositoryLocation analyticReportViewLocation)
	{
		object[] array = Invoke("GetMdx", new object[1] { analyticReportViewLocation });
		return (string)array[0];
	}

	public IAsyncResult BeginGetMdx(RepositoryLocation analyticReportViewLocation, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetMdx", new object[1] { analyticReportViewLocation }, callback, asyncState);
	}

	public string EndGetAMdx(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetAnalyticReportView", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public ReportView GetAnalyticReportView(RepositoryLocation analyticReportViewLocation)
	{
		object[] array = Invoke("GetAnalyticReportView", new object[1] { analyticReportViewLocation });
		return (ReportView)array[0];
	}

	public IAsyncResult BeginGetAnalyticReportView(RepositoryLocation analyticReportViewLocation, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetAnalyticReportView", new object[1] { analyticReportViewLocation }, callback, asyncState);
	}

	public ReportView GetAnalyticReportView(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (ReportView)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetLatestAnalyticReportVersion", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public int GetLatestAnalyticReportVersion(Guid analyticReportViewId)
	{
		object[] array = Invoke("GetLatestAnalyticReportVersion", new object[1] { analyticReportViewId });
		return (int)array[0];
	}

	public IAsyncResult BeginGetLatestAnalyticReportVersion(Guid analyticReportViewId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetLatestAnalyticReportVersion", new object[1] { analyticReportViewId }, callback, asyncState);
	}

	public int EndGetLatestAnalyticReportVersion(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (int)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/SaveTemporaryAnalyticReport", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Guid SaveTemporaryAnalyticReport(ReportView reportView)
	{
		object[] array = Invoke("SaveTemporaryAnalyticReport", new object[1] { reportView });
		return (Guid)array[0];
	}

	public IAsyncResult BeginSaveTemporaryAnalyticReport(ReportView reportView, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SaveTemporaryAnalyticReport", new object[1] { reportView }, callback, asyncState);
	}

	public Guid EndSaveTemporaryAnalyticReport(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Guid)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetQueryResultMembers", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public MemberCollection GetQueryResultMembers(RepositoryLocation analyticReportViewLocation, string formattingDimensionName)
	{
		object[] array = Invoke("GetQueryResultMembers", new object[2] { analyticReportViewLocation, formattingDimensionName });
		return (MemberCollection)array[0];
	}

	public IAsyncResult BeginGetQueryResultMembers(RepositoryLocation analyticReportViewLocation, string formattingDimensionName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetQueryResultMembers", new object[2] { analyticReportViewLocation, formattingDimensionName }, callback, asyncState);
	}

	public MemberCollection EndGetQueryResultMembers(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (MemberCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetAnnotation", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Annotation GetAnnotation(RepositoryLocation scorecardLocation, TupleCollection tupleCollection, string cellPath)
	{
		object[] array = Invoke("GetAnnotation", new object[3] { scorecardLocation, tupleCollection, cellPath });
		return (Annotation)array[0];
	}

	public IAsyncResult BeginGetAnnotation(RepositoryLocation scorecardLocation, TupleCollection tupleCollection, string cellPath, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetAnnotation", new object[3] { scorecardLocation, tupleCollection, cellPath }, callback, asyncState);
	}

	public Annotation EndGetAnnotation(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Annotation)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetAnnotationByID", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Annotation GetAnnotationByID(Guid annotationID)
	{
		object[] array = Invoke("GetAnnotationByID", new object[1] { annotationID });
		return (Annotation)array[0];
	}

	public IAsyncResult BeginGetAnnotationByID(Guid annotationID, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetAnnotationByID", new object[1] { annotationID }, callback, asyncState);
	}

	public Annotation EndGetAnnotationByID(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Annotation)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetAllAnnotationsByScorecardLocation", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public AnnotationCollection GetAllAnnotationsByScorecardLocation(RepositoryLocation scorecardLocation)
	{
		object[] array = Invoke("GetAllAnnotationsByScorecardLocation", new object[1] { scorecardLocation });
		return (AnnotationCollection)array[0];
	}

	public IAsyncResult BeginGetAllAnnotationsByScorecardLocation(RepositoryLocation scorecardLocation, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetAllAnnotationsByScorecardLocation", new object[1] { scorecardLocation }, callback, asyncState);
	}

	public AnnotationCollection EndGetAllAnnotationsByScorecardLocation(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (AnnotationCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/CreateAnnotation", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Annotation CreateAnnotation(Annotation annotation)
	{
		object[] array = Invoke("CreateAnnotation", new object[1] { annotation });
		return (Annotation)array[0];
	}

	public IAsyncResult BeginCreateAnnotation(Annotation annotation, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CreateAnnotation", new object[1] { annotation }, callback, asyncState);
	}

	public void EndCreateAnnotation(IAsyncResult asyncResult, out Annotation annotation)
	{
		object[] array = EndInvoke(asyncResult);
		annotation = (Annotation)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/UpdateAnnotation", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Annotation UpdateAnnotation(Annotation annotation)
	{
		object[] array = Invoke("UpdateAnnotation", new object[1] { annotation });
		return (Annotation)array[0];
	}

	public IAsyncResult BeginUpdateAnnotation(Annotation annotation, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateAnnotation", new object[1] { annotation }, callback, asyncState);
	}

	public void EndUpdateAnnotation(IAsyncResult asyncResult, out Annotation annotation)
	{
		object[] array = EndInvoke(asyncResult);
		annotation = (Annotation)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/DeleteAnnotation", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void DeleteAnnotation(Guid annotationID)
	{
		Invoke("DeleteAnnotation", new object[1] { annotationID });
	}

	public IAsyncResult BeginDeleteAnnotation(Guid annotationID, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteAnnotation", new object[1] { annotationID }, callback, asyncState);
	}

	public void EndDeleteAnnotation(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/TrimAnnotationByScorecardLocation", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void TrimAnnotationByScorecardLocation(RepositoryLocation scorecardLocation)
	{
		Invoke("TrimAnnotationByScorecardLocation", new object[1] { scorecardLocation });
	}

	public IAsyncResult BeginTrimAnnotationByScorecardLocation(RepositoryLocation scorecardLocation, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("TrimAnnotationByScorecardLocation", new object[1] { scorecardLocation }, callback, asyncState);
	}

	public void EndTrimAnnotationByScorecardLocation(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/TrimAnnotationByOwner", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void TrimAnnotationByOwner(string Owner)
	{
		Invoke("TrimAnnotationByOwner", new object[1] { Owner });
	}

	public IAsyncResult BeginTrimAnnotationByOwner(string Owner, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("TrimAnnotationByOwner", new object[1] { Owner }, callback, asyncState);
	}

	public void EndTrimAnnotationByOwner(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/TrimAnnotationUntouchedSince", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void TrimAnnotationUntouchedSince(DateTime untouchedSince)
	{
		Invoke("TrimAnnotationUntouchedSince", new object[1] { untouchedSince });
	}

	public IAsyncResult BeginTrimAnnotationUntouchedSince(DateTime untouchedSince, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("TrimAnnotationUntouchedSince", new object[1] { untouchedSince }, callback, asyncState);
	}

	public void EndTrimAnnotationUntouchedSince(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetDatabaseNamesFromDataSource", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string[] GetDatabaseNamesFromDataSource(DataSource dataSource)
	{
		object[] array = Invoke("GetDatabaseNamesFromDataSource", new object[1] { dataSource });
		return (string[])array[0];
	}

	public IAsyncResult BeginGetDatabaseNamesFromDataSource(DataSource dataSource, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetDatabaseNamesFromDataSource", new object[1] { dataSource }, callback, asyncState);
	}

	public string[] EndGetDatabaseNamesFromDataSource(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string[])array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetCubeNameInfos", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public NameInfoCollection GetCubeNameInfos(DataSource dataSource)
	{
		object[] array = Invoke("GetCubeNameInfos", new object[1] { dataSource });
		return (NameInfoCollection)array[0];
	}

	public IAsyncResult BeginGetCubeNameInfos(DataSource dataSource, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetCubeNameInfos", new object[1] { dataSource }, callback, asyncState);
	}

	public NameInfoCollection EndGetCubeNameInfos(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (NameInfoCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetPreviewDataSet", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataSet GetPreviewDataSet(int maxRecords, DataSource dataSource)
	{
		object[] array = Invoke("GetPreviewDataSet", new object[2] { maxRecords, dataSource });
		return (DataSet)array[0];
	}

	public IAsyncResult BeginGetPreviewDataSet(int maxRecords, DataSource dataSource, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetPreviewDataSet", new object[2] { maxRecords, dataSource }, callback, asyncState);
	}

	public DataSet EndGetPreviewDataSet(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (DataSet)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/TestConnection", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool TestConnection(DataSource dataSource)
	{
		object[] array = Invoke("TestConnection", new object[1] { dataSource });
		return (bool)array[0];
	}

	public IAsyncResult BeginTestConnection(DataSource dataSource, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("TestConnection", new object[1] { dataSource }, callback, asyncState);
	}

	public bool EndTestConnection(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (bool)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetDimensions", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DimensionCollection GetDimensions(RepositoryLocation dataSourceLocation)
	{
		object[] array = Invoke("GetDimensions", new object[1] { dataSourceLocation });
		return (DimensionCollection)array[0];
	}

	public IAsyncResult BeginGetDimensions(RepositoryLocation dataSourceLocation, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetDimensions", new object[1] { dataSourceLocation }, callback, asyncState);
	}

	public DimensionCollection EndGetDimensions(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (DimensionCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetDimensionsFromDataSource", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DimensionCollection GetDimensionsFromDataSource(DataSource dataSource)
	{
		object[] array = Invoke("GetDimensionsFromDataSource", new object[1] { dataSource });
		return (DimensionCollection)array[0];
	}

	public IAsyncResult BeginGetDimensionsFromDataSource(DataSource dataSource, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetDimensionsFromDataSource", new object[1] { dataSource }, callback, asyncState);
	}

	public DimensionCollection EndGetDimensionsFromDataSource(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (DimensionCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetCube", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Cube GetCube(RepositoryLocation dataSourceLocation)
	{
		object[] array = Invoke("GetCube", new object[1] { dataSourceLocation });
		return (Cube)array[0];
	}

	public IAsyncResult BeginGetCube(RepositoryLocation dataSourceLocation, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetCube", new object[1] { dataSourceLocation }, callback, asyncState);
	}

	public Cube EndGetCube(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Cube)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetCubeMetaData", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Cube GetCubeMetaData(RepositoryLocation dataSourceLocation)
	{
		object[] array = Invoke("GetCubeMetaData", new object[1] { dataSourceLocation });
		return (Cube)array[0];
	}

	public IAsyncResult BeginGetCubeMetaData(RepositoryLocation dataSourceLocation, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetCubeMetaData", new object[1] { dataSourceLocation }, callback, asyncState);
	}

	public Cube EndGetCubeMetaData(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Cube)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetCubeMetaDataForDataSource", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Cube GetCubeMetaDataForDataSource(DataSource dataSource)
	{
		object[] array = Invoke("GetCubeMetaDataForDataSource", new object[1] { dataSource });
		return (Cube)array[0];
	}

	public IAsyncResult BeginGetCubeMetaDataForDataSource(DataSource dataSource, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetCubeMetaDataForDataSource", new object[1] { dataSource }, callback, asyncState);
	}

	public Cube EndGetCubeMetaDataForDataSource(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Cube)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetCubeFromDataSource", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Cube GetCubeFromDataSource(DataSource dataSource)
	{
		object[] array = Invoke("GetCubeFromDataSource", new object[1] { dataSource });
		return (Cube)array[0];
	}

	public IAsyncResult BeginGetCubeFromDataSource(DataSource dataSource, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetCubeFromDataSource", new object[1] { dataSource }, callback, asyncState);
	}

	public Cube EndGetCubeFromDataSource(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Cube)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/QueryDimensionRootMembers", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public MemberCollection QueryDimensionRootMembers(RepositoryLocation dataSourceLocation, string dimensionName)
	{
		object[] array = Invoke("QueryDimensionRootMembers", new object[2] { dataSourceLocation, dimensionName });
		return (MemberCollection)array[0];
	}

	public IAsyncResult BeginQueryDimensionRootMembers(RepositoryLocation dataSourceLocation, string dimensionName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("QueryDimensionRootMembers", new object[2] { dataSourceLocation, dimensionName }, callback, asyncState);
	}

	public MemberCollection EndQueryDimensionRootMembers(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (MemberCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/QueryDimensionRootMembersFromDataSource", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public MemberCollection QueryDimensionRootMembersFromDataSource(DataSource dataSource, string dimensionName)
	{
		object[] array = Invoke("QueryDimensionRootMembersFromDataSource", new object[2] { dataSource, dimensionName });
		return (MemberCollection)array[0];
	}

	public IAsyncResult BeginQueryDimensionRootMembersFromDataSource(DataSource dataSource, string dimensionName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("QueryDimensionRootMembersFromDataSource", new object[2] { dataSource, dimensionName }, callback, asyncState);
	}

	public MemberCollection EndQueryDimensionRootMembersFromDataSource(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (MemberCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/QueryTransformMembers", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public MemberCollection QueryTransformMembers(RepositoryLocation dataSourceLocation, MemberCollection memberCollection, QueryTransformMembersType transformType)
	{
		object[] array = Invoke("QueryTransformMembers", new object[3] { dataSourceLocation, memberCollection, transformType });
		return (MemberCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/QueryChildMembers", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public MemberCollection QueryChildMembers(RepositoryLocation dataSourceLocation, string memberUniqueName)
	{
		object[] array = Invoke("QueryChildMembers", new object[2] { dataSourceLocation, memberUniqueName });
		return (MemberCollection)array[0];
	}

	public IAsyncResult BeginQueryChildMembers(RepositoryLocation dataSourceLocation, string self, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("QueryChildMembers", new object[2] { dataSourceLocation, self }, callback, asyncState);
	}

	public MemberCollection EndQueryChildMembers(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (MemberCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/QueryChildMembersFromDataSource", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public MemberCollection QueryChildMembersFromDataSource(DataSource dataSource, string memberUniqueName)
	{
		object[] array = Invoke("QueryChildMembersFromDataSource", new object[2] { dataSource, memberUniqueName });
		return (MemberCollection)array[0];
	}

	public IAsyncResult BeginQueryChildMembersFromDataSource(DataSource dataSource, string self, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("QueryChildMembersFromDataSource", new object[2] { dataSource, self }, callback, asyncState);
	}

	public MemberCollection EndQueryChildMembersFromDataSource(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (MemberCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/QueryChildMembersByRangeFromDataSource", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public MemberCollection QueryChildMembersByRangeFromDataSource(DataSource dataSource, string self, long start, long count)
	{
		object[] array = Invoke("QueryChildMembersByRangeFromDataSource", new object[4] { dataSource, self, start, count });
		return (MemberCollection)array[0];
	}

	public IAsyncResult BeginQueryChildMembersByRangeFromDataSource(DataSource dataSource, string self, long start, long count, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("QueryChildMembersByRangeFromDataSource", new object[4] { dataSource, self, start, count }, callback, asyncState);
	}

	public MemberCollection EndQueryChildMembersByRangeFromDataSource(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (MemberCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/QueryRelatedMember", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Member QueryRelatedMember(RepositoryLocation dataSourceLocation, string memberUniqueName, MemberRelationship relationship)
	{
		object[] array = Invoke("QueryRelatedMember", new object[3] { dataSourceLocation, memberUniqueName, relationship });
		return (Member)array[0];
	}

	public IAsyncResult BeginQueryRelatedMember(RepositoryLocation dataSourceLocation, string self, MemberRelationship relationship, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("QueryRelatedMember", new object[3] { dataSourceLocation, self, relationship }, callback, asyncState);
	}

	public Member EndQueryRelatedMember(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Member)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/QueryRelatedMemberFromDataSource", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Member QueryRelatedMemberFromDataSource(DataSource dataSource, string memberUniqueName, MemberRelationship relationship)
	{
		object[] array = Invoke("QueryRelatedMemberFromDataSource", new object[3] { dataSource, memberUniqueName, relationship });
		return (Member)array[0];
	}

	public IAsyncResult BeginQueryRelatedMemberFromDataSource(DataSource dataSource, string self, MemberRelationship relationship, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("QueryRelatedMemberFromDataSource", new object[3] { dataSource, self, relationship }, callback, asyncState);
	}

	public Member EndQueryRelatedMemberFromDataSource(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Member)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/QueryNamedSets", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public NamedSetCollection QueryNamedSets(RepositoryLocation dataSourceLocation)
	{
		object[] array = Invoke("QueryNamedSets", new object[1] { dataSourceLocation });
		return (NamedSetCollection)array[0];
	}

	public IAsyncResult BeginQueryNamedSets(RepositoryLocation dataSourceLocation, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("QueryNamedSets", new object[1] { dataSourceLocation }, callback, asyncState);
	}

	public NamedSetCollection EndQueryNamedSets(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (NamedSetCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/QueryNamedSetsFromDataSource", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public NamedSetCollection QueryNamedSetsFromDataSource(DataSource dataSource)
	{
		object[] array = Invoke("QueryNamedSetsFromDataSource", new object[1] { dataSource });
		return (NamedSetCollection)array[0];
	}

	public IAsyncResult BeginQueryNamedSetsFromDataSource(DataSource dataSource, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("QueryNamedSetsFromDataSource", new object[1] { dataSource }, callback, asyncState);
	}

	public NamedSetCollection EndQueryNamedSetsFromDataSource(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (NamedSetCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetAnnotationSetting", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public AnnotationSetting GetAnnotationSetting()
	{
		object[] array = Invoke("GetAnnotationSetting", new object[0]);
		return (AnnotationSetting)array[0];
	}

	public IAsyncResult BeginGetAnnotationSetting(AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetAnnotationSetting", new object[0], callback, asyncState);
	}

	public AnnotationSetting EndGetAnnotationSetting(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (AnnotationSetting)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/ValidateKpi", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string[] ValidateKpi(RepositoryLocation location)
	{
		object[] array = Invoke("ValidateKpi", new object[1] { location });
		return (string[])array[0];
	}

	public IAsyncResult BeginValidateKpi(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("ValidateKpi", new object[1] { location }, callback, asyncState);
	}

	public string[] EndValidateKpi(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string[])array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/ValidateScorecard", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string[] ValidateScorecard(RepositoryLocation location)
	{
		object[] array = Invoke("ValidateScorecard", new object[1] { location });
		return (string[])array[0];
	}

	public IAsyncResult BeginValidateScorecard(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("ValidateScorecard", new object[1] { location }, callback, asyncState);
	}

	public string[] EndValidateScorecard(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string[])array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetCurrentCultureLcid", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public int GetCurrentCultureLcid()
	{
		object[] array = Invoke("GetCurrentCultureLcid", new object[0]);
		return (int)array[0];
	}

	public IAsyncResult BeginGetCurrentCultureLcid(AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetCurrentCultureLcid", new object[0], callback, asyncState);
	}

	public int EndGetCurrentCultureLcid(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (int)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetCurrentUserInfo", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void GetCurrentUserInfo(out string userName, out string userDisplayName)
	{
		userName = string.Empty;
		userDisplayName = string.Empty;
		object[] array = Invoke("GetCurrentUserInfo", new object[2] { userName, userDisplayName });
		userName = (string)array[0];
		userDisplayName = (string)array[1];
	}

	public IAsyncResult BeginGetCurrentUserInfo(AsyncCallback callback, object asyncState)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		return BeginInvoke("GetCurrentUserInfo", new object[2] { empty, empty2 }, callback, asyncState);
	}

	public void EndGetCurrentUserInfo(IAsyncResult asyncResult, out string userName, out string userDisplayName)
	{
		object[] array = EndInvoke(asyncResult);
		userName = (string)array[0];
		userDisplayName = (string)array[1];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/ValidateSiteCollection", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public URLValidationResult ValidateSiteCollection(out string siteCollectionUrl, out string siteUrl)
	{
		siteCollectionUrl = string.Empty;
		siteUrl = string.Empty;
		object[] array = Invoke("ValidateSiteCollection", new object[2] { siteCollectionUrl, siteUrl });
		siteCollectionUrl = (string)array[1];
		siteUrl = (string)array[2];
		return (URLValidationResult)array[0];
	}

	public IAsyncResult BeginValidateSiteCollection(AsyncCallback callback, object asyncState)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		return BeginInvoke("ValidateSiteCollection", new object[2] { empty, empty2 }, callback, asyncState);
	}

	public URLValidationResult EndValidateSiteCollection(IAsyncResult asyncResult, out string siteCollectionUrl, out string siteUrl)
	{
		object[] array = EndInvoke(asyncResult);
		siteCollectionUrl = (string)array[1];
		siteUrl = (string)array[2];
		return (URLValidationResult)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GenerateView", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public GridViewData GenerateView(RepositoryLocation scorecardLocation, MemberCollection pageFilters, DictionaryWrapper<string, PropertyBag> propertyBags)
	{
		object[] array = Invoke("GenerateView", new object[3] { scorecardLocation, pageFilters, propertyBags });
		return (GridViewData)array[0];
	}

	public IAsyncResult BeginGenerateView(RepositoryLocation scorecardLocation, MemberCollection pageFilters, DictionaryWrapper<string, PropertyBag> propertyBags, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GenerateView", new object[3] { scorecardLocation, pageFilters, propertyBags }, callback, asyncState);
	}

	public GridViewData EndGenerateView(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (GridViewData)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GenerateViewDirect", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public GridViewData GenerateViewDirect(Scorecard scorecard, KpiCollection kpis, DataSourceCollection dataSources, IndicatorCollection indicators, MemberCollection pageFilters, DictionaryWrapper<string, PropertyBag> propertyBags)
	{
		object[] array = Invoke("GenerateViewDirect", new object[6] { scorecard, kpis, dataSources, indicators, pageFilters, propertyBags });
		return (GridViewData)array[0];
	}

	public IAsyncResult BeginGenerateViewDirect(Scorecard scorecard, KpiCollection kpis, DataSourceCollection dataSources, IndicatorCollection indicators, MemberCollection pageFilters, DictionaryWrapper<string, PropertyBag> propertyBags, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GenerateViewDirect", new object[6] { scorecard, kpis, dataSources, indicators, pageFilters, propertyBags }, callback, asyncState);
	}

	public GridViewData EndGenerateViewDirect(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (GridViewData)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetAsKpis", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public KpiCollection GetAsKpis(DataSource dataSource, string listUrl)
	{
		object[] array = Invoke("GetAsKpis", new object[2] { dataSource, listUrl });
		return (KpiCollection)array[0];
	}

	public IAsyncResult BeginGetAsKpis(DataSource dataSource, string listUrl, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetAsKpis", new object[2] { dataSource, listUrl }, callback, asyncState);
	}

	public KpiCollection EndGetAsKpis(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (KpiCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/CreateDashboard", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Dashboard CreateDashboard(string listUrl, Dashboard dashboard)
	{
		object[] array = Invoke("CreateDashboard", new object[2] { listUrl, dashboard });
		return (Dashboard)array[0];
	}

	public IAsyncResult BeginCreateDashboard(string listUrl, Dashboard dashboard, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CreateDashboard", new object[2] { listUrl, dashboard }, callback, asyncState);
	}

	public Dashboard EndCreateDashboard(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Dashboard)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/UpdateDashboard", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Dashboard UpdateDashboard(Dashboard dashboard)
	{
		object[] array = Invoke("UpdateDashboard", new object[1] { dashboard });
		return (Dashboard)array[0];
	}

	public IAsyncResult BeginUpdateDashboard(Dashboard dashboard, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateDashboard", new object[1] { dashboard }, callback, asyncState);
	}

	public Dashboard EndUpdateDashboard(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Dashboard)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetDashboard", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Dashboard GetDashboard(RepositoryLocation location)
	{
		object[] array = Invoke("GetDashboard", new object[1] { location });
		return (Dashboard)array[0];
	}

	public IAsyncResult BeginGetDashboard(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetDashboard", new object[1] { location }, callback, asyncState);
	}

	public Dashboard EndGetDashboard(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (Dashboard)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/DeleteDashboard", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void DeleteDashboard(RepositoryLocation location)
	{
		Invoke("DeleteDashboard", new object[1] { location });
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/ImportDashboard", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void ImportDashboard(string siteUrl, string filename, SerializableDictionary locationMap, SerializableDictionary datasourceMap, string masterPageUrl)
	{
		Invoke("ImportDashboard", new object[5] { siteUrl, filename, locationMap, datasourceMap, masterPageUrl });
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/ExportDashboard", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void ExportDashboard(string filename, string siteCollectionUrl, List<string> itemUrls)
	{
		Invoke("ExportDashboard", new object[3] { filename, siteCollectionUrl, itemUrls });
	}

	public IAsyncResult BeginDeleteDashboard(RepositoryLocation location, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteDashboard", new object[1] { location }, callback, asyncState);
	}

	public void EndDeleteDashboard(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetParameterDisplayData", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataTable GetParameterDisplayData(ParameterDefinition parameterDefinition, RepositoryLocation parameterSourceLocation, GridViewData gridViewData)
	{
		object[] array = Invoke("GetParameterDisplayData", new object[3] { parameterDefinition, parameterSourceLocation, gridViewData });
		return (DataTable)array[0];
	}

	public IAsyncResult BeginGetParameterDisplayData(ParameterDefinition parameterDefinition, RepositoryLocation parameterSourceLocation, GridViewData gridViewData, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetParameterDisplayData", new object[3] { parameterDefinition, parameterSourceLocation, gridViewData }, callback, asyncState);
	}

	public DataTable EndGetParameterDisplayData(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (DataTable)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/QueryTimeIntelligence", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public MemberCollection QueryTimeIntelligence(RepositoryLocation dataSourceLocation, DateTime currentTime, string formula)
	{
		object[] array = Invoke("QueryTimeIntelligence", new object[3] { dataSourceLocation, currentTime, formula });
		return (MemberCollection)array[0];
	}

	public IAsyncResult BeginQueryTimeIntelligence(RepositoryLocation dataSourceLocation, DateTime currentTime, string formula, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("QueryTimeIntelligence", new object[3] { dataSourceLocation, currentTime, formula }, callback, asyncState);
	}

	public MemberCollection EndQueryTimeIntelligence(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (MemberCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/QueryTimeIntelligenceDirect", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public MemberCollection QueryTimeIntelligenceDirect(DataSource dataSource, DateTime currentTime, string formula)
	{
		object[] array = Invoke("QueryTimeIntelligenceDirect", new object[3] { dataSource, currentTime, formula });
		return (MemberCollection)array[0];
	}

	public IAsyncResult BeginQueryTimeIntelligenceDirect(DataSource dataSource, DateTime currentTime, string formula, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("QueryTimeIntelligenceDirect", new object[3] { dataSource, currentTime, formula }, callback, asyncState);
	}

	public MemberCollection EndQueryTimeIntelligenceDirect(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (MemberCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetRegisteredCustomFCOs", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public CustomFCODefinitionCollection GetRegisteredCustomFCOs(CustomFCOType type)
	{
		object[] array = Invoke("GetRegisteredCustomFCOs", new object[1] { type });
		return (CustomFCODefinitionCollection)array[0];
	}

	public IAsyncResult BeginGetRegisteredCustomFCOs(CustomFCOType type, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetRegisteredCustomFCOs", new object[1] { type }, callback, asyncState);
	}

	public CustomFCODefinitionCollection EndGetRegisteredCustomFCOs(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (CustomFCODefinitionCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetListItems", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public FirstClassElementCollection GetListItems(string listUrl)
	{
		object[] array = Invoke("GetListItems", new object[1] { listUrl });
		return (FirstClassElementCollection)array[0];
	}

	public IAsyncResult BeginGetListItems(string listUrl, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetListItems", new object[1] { listUrl }, callback, asyncState);
	}

	public FirstClassElementCollection EndGetListItems(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (FirstClassElementCollection)array[0];
	}

	[SoapDocumentMethod("https://www.microsoft.com/performancepoint/scorecards/GetDependentElements", RequestNamespace = "https://www.microsoft.com/performancepoint/scorecards", ResponseNamespace = "https://www.microsoft.com/performancepoint/scorecards", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DependentElementInfo GetDependentElements(List<RepositoryLocation> missingItems)
	{
		object[] array = Invoke("GetDependentElements", new object[1] { missingItems });
		return (DependentElementInfo)array[0];
	}

	public IAsyncResult BeginGetDependentElements(List<RepositoryLocation> missingItems, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetDependentElements", new object[1] { missingItems }, callback, asyncState);
	}

	public DependentElementInfo EndGetDependentElements(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (DependentElementInfo)array[0];
	}
}
