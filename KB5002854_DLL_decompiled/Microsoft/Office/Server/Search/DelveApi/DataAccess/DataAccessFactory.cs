using System.Collections.Generic;
using System.Net;
using System.Web;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Exchange;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Log;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.MyAnalytics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.ProfileSettings;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Signals;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Weve;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Yammer;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.Utils;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess;

internal sealed class DataAccessFactory : IDataAccessFactory
{
	private readonly HttpContext httpContext;

	private readonly SPContext spContext;

	private bool? edogFwd;

	private IDelveApiContext delveApiContext;

	private ILogProcessor logProcessor;

	private IExchangeDataProvider exchangeDataProvider;

	private IPraiseDataSource praiseDataSource;

	private IAadGraphQueryExecutor aadGraphQueryExecutor;

	private IHttpClient sharePointHttpClient;

	private IMyAnalyticsDataProvider myAnalyticsDataProvider;

	private bool EdogFwd
	{
		get
		{
			if (!edogFwd.HasValue)
			{
				edogFwd = CreateDelveApiContext().EdogFwdOverride;
			}
			return edogFwd.Value;
		}
	}

	public DataAccessFactory(HttpContext httpContext, CookieCollection authOverrideCookies = null)
	{
		this.httpContext = httpContext;
		spContext = SPContext.Current;
	}

	public SharePointSearchQuery CreatePersonQuery(string queryText = null, int rowLimit = 100, int startRow = 0, string[] selectProperties = null, int lcid = 0)
	{
		if (EdogFwd)
		{
			return SharePointSearchQuery.CreatePersonQuery<SharePointSearchQuery>(CreateDelveApiContext(), queryText, rowLimit, startRow, selectProperties, lcid);
		}
		return SharePointSearchQuery.CreatePersonQuery<SharePointSearchQueryOm>(CreateDelveApiContext(), queryText, rowLimit, startRow, selectProperties, lcid);
	}

	public SharePointSearchQuery CreateContentQuery(string queryText = null, int rowLimit = 100, int startRow = 0, bool addFilters = true, int cultureId = 0, bool isFillinQuery = false, IList<ContentItemType> excludedItemTypes = null, bool useDefaultSourceId = true)
	{
		if (EdogFwd)
		{
			return SharePointSearchQuery.CreateContentQuery<SharePointSearchQuery>(CreateDelveApiContext(), queryText, rowLimit, startRow, addFilters, cultureId, isFillinQuery, excludedItemTypes, useDefaultSourceId);
		}
		return SharePointSearchQuery.CreateContentQuery<SharePointSearchQueryOm>(CreateDelveApiContext(), queryText, rowLimit, startRow, addFilters, cultureId, isFillinQuery, excludedItemTypes, useDefaultSourceId);
	}

	public ISharePointSearchQueryExecutor CreateQueryExecutor(IHttpClient httpClient)
	{
		IDelveApiContext apiContext = CreateDelveApiContext();
		if (!EdogFwd)
		{
			return new SharePointSearchOm(apiContext, new PreviewUrlBuilderDocViz(apiContext));
		}
		return new SharePointSearchRestApi(apiContext, httpClient, new PreviewUrlBuilderDocViz(apiContext));
	}

	public ISignalStore CreateSignalStore(IHttpClient httpClient)
	{
		if (!EdogFwd)
		{
			return new SignalStoreOm(CreateDelveApiContext());
		}
		return new SignalStoreRestApi(CreateDelveApiContext(), httpClient);
	}

	public IAadGraphQueryExecutor CreateAadGraphQueryExecutor()
	{
		return aadGraphQueryExecutor ?? (aadGraphQueryExecutor = new AadGraphQueryExecutor(new AadGraphHttpClient(CreateDelveApiContext())));
	}

	public IOfficeGraphTenantUserStatusInfo CreateOfficeGraphTenantUserStatusInfo()
	{
		return null;
	}

	public IUserProfileApplication CreateUserProfileApplication()
	{
		return null;
	}

	public IHttpClient CreateSharePointHttpClient()
	{
		return sharePointHttpClient ?? (sharePointHttpClient = new SharePointHttpClient(CreateDelveApiContext()));
	}

	public IHttpClient CreateYammerHttpClient()
	{
		return new YammerSharePointHttpClient(CreateDelveApiContext());
	}

	public IHttpClient CreateAzureAdHttpClient()
	{
		return new AadGraphHttpClient(CreateDelveApiContext(), TracingHttpMessageHandlerFactory.GetHttpMessageHandler(new LoggingHttpClientHandler(), "AAD"));
	}

	public IYammerExecutor CreateYammerExecutor(IHttpClient httpClient)
	{
		return new YammerRestApi(CreateDelveApiContext(), httpClient);
	}

	public ILogProcessor CreateLogProcessor()
	{
		return logProcessor ?? (logProcessor = new SharepointLogProcessor());
	}

	public IDelveApiContext CreateDelveApiContext()
	{
		return delveApiContext ?? (delveApiContext = new DelveApiContext(httpContext, spContext, this));
	}

	public IExchangeDataProvider CreateExchangeDataProvider()
	{
		if (exchangeDataProvider == null)
		{
			IDelveApiContext delveApiContext = CreateDelveApiContext();
			if (string.IsNullOrEmpty(delveApiContext.EwsAccessToken))
			{
				IExchangeServiceProvider serviceProvider = new S2sBasedExchangeServiceProvider(delveApiContext.ExchangeServerUrl);
				exchangeDataProvider = new ExchangeDataProvider(delveApiContext, serviceProvider);
			}
			else
			{
				exchangeDataProvider = new ExchangeDataProvider(delveApiContext);
			}
		}
		return exchangeDataProvider;
	}

	public IMyAnalyticsDataProvider CreateMyAnalyticsDataProvider()
	{
		if (myAnalyticsDataProvider == null)
		{
			IDelveApiContext delveApiContext = CreateDelveApiContext();
			string text = delveApiContext.EwsAccessToken;
			if (string.IsNullOrEmpty(text))
			{
				AppAssertedAuthenticationHandler appAssertedAuthenticationHandler = new AppAssertedAuthenticationHandler(delveApiContext, "https://outlook.office365.com/", "RoamingSettings.ReadWrite Mail.Read User.ReadWrite Files.ReadWrite Files.ReadWrite.All Privilege.SkipClientAccessRules", "Bearer", wiredTenant: false, useAadTenantId: true);
				text = appAssertedAuthenticationHandler.GetMintedAuthToken();
			}
			BaseHttpClient baseHttpClient = new BaseHttpClient(delveApiContext, new LoggingHttpClientHandler());
			baseHttpClient.SetAuthorizationToken(text);
			myAnalyticsDataProvider = new MyAnalyticsDataProvider(delveApiContext, baseHttpClient);
		}
		return myAnalyticsDataProvider;
	}

	public IPraiseDataSource CreatePraiseDataSource()
	{
		return praiseDataSource ?? (praiseDataSource = new PraiseDataSourceOm(spContext));
	}

	public IActivityTagSuggestionsDataSource CreateActivityTagSuggestionsDataSource()
	{
		if (!EdogFwd)
		{
			return new ActivityTagSuggestionsDataSourceOm(CreateDelveApiContext());
		}
		return new ActivityTagSuggestionsDataSourceRest(CreateDelveApiContext(), CreateSharePointHttpClient());
	}

	public OfficeGraphDataProvider CreateOfficeGraphDataProvider()
	{
		IDelveApiContext delveApiContext = CreateDelveApiContext();
		string text = delveApiContext.EwsAccessToken;
		if (string.IsNullOrEmpty(text))
		{
			AppAssertedAuthenticationHandler appAssertedAuthenticationHandler = new AppAssertedAuthenticationHandler(delveApiContext, "https://outlook.office365.com/", "RoamingSettings.ReadWrite Mail.Read User.ReadWrite Files.ReadWrite Files.ReadWrite.All Privilege.SkipClientAccessRules", "Bearer", wiredTenant: false, useAadTenantId: true);
			text = appAssertedAuthenticationHandler.GetMintedAuthToken();
		}
		TokenBasedExchangeServiceProvider serviceProvider = new TokenBasedExchangeServiceProvider(text, delveApiContext.ExchangeServerUrl);
		return new OfficeGraphDataProvider(delveApiContext, serviceProvider, new PreviewUrlBuilder(delveApiContext));
	}

	public IDocumentPreviewDataSource CreateDocumentPreviewDataSource()
	{
		return new DocumentPreviewDataSourceRestApi(CreateDelveApiContext(), CreateSharePointHttpClient());
	}

	public AzureAdGraphProvider CreateAzureAdGraphProvider()
	{
		return new AzureAdGraphProvider(CreateDelveApiContext());
	}

	public IAvailabilityCheckDataSource CreateAvailabilityCheckDataSource()
	{
		return new DelveAvailabilityDataSource(CreateDelveApiContext());
	}

	public IList<IAvailabilityCheckDataSource> CreateAvailabilityCheckDataSources()
	{
		List<IAvailabilityCheckDataSource> list = new List<IAvailabilityCheckDataSource>();
		list.Add(new DelveAvailabilityDataSource(CreateDelveApiContext()));
		list.Add(new WeveAvailabilityCheckDataSource(CreateDelveApiContext()));
		list.Add(new SkypeAvailabilityCheckDataSource(CreateDelveApiContext()));
		return list;
	}

	public IProfileSettingsProvider CreateProfileSettingsProvider()
	{
		return new ProfileSettingsProvider(CreateDelveApiContext());
	}

	public IWeveDataProvider CreateWeveDataProvider()
	{
		IDelveApiContext apiContext = CreateDelveApiContext();
		AppAssertedAuthenticationHandler messageHandler = new AppAssertedAuthenticationHandler(apiContext, "https://weveapp.onmicrosoft.com/localhost", "Read Spo", "AppToken", wiredTenant: true, useAadTenantId: true);
		BaseHttpClient weveHttpClient = new BaseHttpClient(apiContext, messageHandler);
		return new WeveDataProvider(apiContext, weveHttpClient);
	}

	public IVersionedDataStorageManager CreateVersionedDataStorageManager()
	{
		return new StubVersionedDataStorageManager();
	}

	public TaxonomySuggestionsSource CreateTaxonomySuggestionsSource()
	{
		return new TaxonomySuggestionsSource(CreateDelveApiContext(), CreateSharePointHttpClient());
	}
}
