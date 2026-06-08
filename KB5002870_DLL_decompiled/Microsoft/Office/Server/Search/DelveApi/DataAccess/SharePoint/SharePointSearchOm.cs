using System;
using System.Data;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.REST;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal class SharePointSearchOm : ISharePointSearchQueryExecutor
{
	private readonly object locker = new object();

	private readonly IDelveApiContext apiContext;

	private readonly SPContext spContext;

	private readonly IPreviewUrlBuilder previewUrlBuilder;

	private SearchServiceApplicationProxy ssaProxy;

	private SPSite spSite;

	public SharePointSearchOm(IDelveApiContext apiContext, IPreviewUrlBuilder previewUrlBuilder)
	{
		this.apiContext = apiContext;
		this.previewUrlBuilder = previewUrlBuilder;
		spContext = ((DelveApiContext)apiContext).SPContext;
	}

	private void EnsureInitialized()
	{
		if (!((SPPersistedObject)(object)ssaProxy == (SPPersistedObject)null))
		{
			return;
		}
		lock (locker)
		{
			if ((SPPersistedObject)(object)ssaProxy == (SPPersistedObject)null)
			{
				ssaProxy = GetSearchServiceApplicationProxy();
				spSite = spContext.Site;
			}
		}
	}

	public async Task<SharePointSearchResult> ExecuteQueryAsync(SharePointSearchQuery query)
	{
		EnsureInitialized();
		SPMonitoredScope val = new SPMonitoredScope("DelveApi_SearchQuery", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		ResultTableCollection searchResults;
		try
		{
			if (query is SharePointSearchQueryOm queryOm)
			{
				queryOm.SpSite = spSite;
			}
			SearchExecutor executor = new SearchExecutor();
			if (!(query.InternalGetQuery() is KeywordQuery keywordQuery))
			{
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InvalidRequest, "Invalid query type.");
			}
			keywordQuery.QueryProxy = ssaProxy;
			try
			{
				if (query.RunInSeparateThread || !apiContext.IsOriginalRequestThread)
				{
					ULS.SendTraceTag(7123457u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Executing query (separate thread)");
					Guid originalCorrelationId = ULS.CorrelationGet();
					try
					{
						searchResults = await executor.ExecuteQueryAsync(keywordQuery).ConfigureAwait(continueOnCapturedContext: false);
					}
					finally
					{
						ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
					}
				}
				else
				{
					ULS.SendTraceTag(7123458u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Executing query");
					searchResults = executor.ExecuteQuery(keywordQuery);
				}
			}
			catch (ApplicationSpecificException ex)
			{
				ApplicationSpecificException.ExceptionErrorCode errorCode = ex.ErrorCode;
				if (errorCode == ApplicationSpecificException.ExceptionErrorCode.InvalidMeQuery)
				{
					throw new MiddleTierMeNotInIndexException();
				}
				string message = string.Format(CultureInfo.InvariantCulture, "Search returned an error: {0}", new object[1] { ex.Message });
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.SearchFailed, message);
			}
			catch (QueryMalformedException ex2)
			{
				string message2 = string.Format(CultureInfo.InvariantCulture, "Search returned an error: {0}", new object[1] { ex2.Message });
				throw new MiddleTierBadRequestException(DelveApiErrorCode.MalformedQueryText, message2);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (searchResults == null)
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.SearchFailedWithNoResults, "No search result returned");
		}
		SearchResult sr = ResultMapper.Map(searchResults);
		if (sr == null)
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.SearchFailedWithMappingError, "Search results could not be mapped");
		}
		if (sr.PrimaryQueryResult == null || sr.PrimaryQueryResult.RelevantResults == null)
		{
			if (sr.PrimaryQueryResult == null)
			{
				ULS.SendTraceTag(7123459u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "No PrimaryQueryResult returned from search");
			}
			else
			{
				ULS.SendTraceTag(7123460u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "No RelevantResults returned from search");
			}
			return new DataTableSearchResult(null);
		}
		RelevantResults relevantResults = sr.PrimaryQueryResult.RelevantResults;
		DataTable table = relevantResults.Table;
		if (table == null || table.Rows == null)
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.SearchFailedWithNoResultTable, "No search result table returned");
		}
		ULS.SendTraceTag(7201047u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "Query returned {0} results.", table.Rows.Count);
		SharePointSearchResult result = new DataTableSearchResult(table);
		result.SetApiContext(apiContext);
		result.AdditionalSelectProperties = query.AdditionalSelectProperties;
		result.GetVideoTemplates = GetVideoTemplates;
		result.ResultCount = relevantResults.RowCount;
		result.TotalResultCount = relevantResults.TotalRows;
		result.PreviewProvider = new DocumentPreviewProvider(previewUrlBuilder);
		return result;
	}

	private SearchServiceApplicationProxy GetSearchServiceApplicationProxy()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-Dependency-SpSearchOm-SearchServiceProxy", TaggingUtilities.ReserveTag(17904838u), TaggingUtilities.ReserveTag(17904839u), TaggingUtilities.ReserveTag(17904840u), (SPLogType)0);
		SPServiceContext current = SPServiceContext.Current;
		if (current == (SPServiceContext)null)
		{
			string message = "SPServiceContext is null";
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17904841u), message);
			throw new InvalidOperationException(message);
		}
		SearchServiceApplicationProxy result = SearchServiceApplicationProxy.GetProxy(current) as SearchServiceApplicationProxy;
		sPReliabilityMonitor.Success();
		return result;
	}

	private VideoTemplates GetVideoTemplates()
	{
		return null;
	}
}
