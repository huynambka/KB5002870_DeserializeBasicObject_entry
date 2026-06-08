using System.Collections.Generic;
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

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess;

internal interface IDataAccessFactory
{
	SharePointSearchQuery CreatePersonQuery(string queryText = null, int rowLimit = 100, int startRow = 0, string[] selectProperties = null, int lcid = 0);

	SharePointSearchQuery CreateContentQuery(string queryText = null, int rowLimit = 100, int startRow = 0, bool addFilters = true, int cultureId = 0, bool isFillinQuery = false, IList<ContentItemType> excludedItemTypes = null, bool useDefaultSourceId = true);

	ISharePointSearchQueryExecutor CreateQueryExecutor(IHttpClient httpClient);

	ISignalStore CreateSignalStore(IHttpClient httpClient);

	IAadGraphQueryExecutor CreateAadGraphQueryExecutor();

	IOfficeGraphTenantUserStatusInfo CreateOfficeGraphTenantUserStatusInfo();

	IUserProfileApplication CreateUserProfileApplication();

	IHttpClient CreateSharePointHttpClient();

	IHttpClient CreateYammerHttpClient();

	IHttpClient CreateAzureAdHttpClient();

	IYammerExecutor CreateYammerExecutor(IHttpClient httpClient);

	ILogProcessor CreateLogProcessor();

	IExchangeDataProvider CreateExchangeDataProvider();

	IDelveApiContext CreateDelveApiContext();

	OfficeGraphDataProvider CreateOfficeGraphDataProvider();

	IPraiseDataSource CreatePraiseDataSource();

	IActivityTagSuggestionsDataSource CreateActivityTagSuggestionsDataSource();

	IDocumentPreviewDataSource CreateDocumentPreviewDataSource();

	AzureAdGraphProvider CreateAzureAdGraphProvider();

	IAvailabilityCheckDataSource CreateAvailabilityCheckDataSource();

	IList<IAvailabilityCheckDataSource> CreateAvailabilityCheckDataSources();

	IProfileSettingsProvider CreateProfileSettingsProvider();

	IWeveDataProvider CreateWeveDataProvider();

	IVersionedDataStorageManager CreateVersionedDataStorageManager();

	TaxonomySuggestionsSource CreateTaxonomySuggestionsSource();

	IMyAnalyticsDataProvider CreateMyAnalyticsDataProvider();
}
