using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Net.Security;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.ServiceModel;
using System.Text;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Exchange.WebServices.Autodiscover;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ExchangeAdapter : IExchangeAdapter, IDiscoveryFederationAdapter, IAutodiscoveryAdapter, IExchangeTeamMailBoxAdapter, IExchangeSearchAdapter, IExchangeMailAdapter
{
	internal static class ExchangeFields
	{
		public const string BccRecipients = "BccRecipients";

		public const string CcRecipients = "CcRecipients";

		public const string CreatedTime = "CreatedTime";

		public const string HasAttachment = "HasAttachment";

		public const string Id = "Id";

		public const string Importance = "Importance";

		public const string OwaLink = "OwaLink";

		public const string OwaId = "OwaId";

		public const string Preview = "Preview";

		public const string Read = "Read";

		public const string ReceivedTime = "ReceivedTime";

		public const string Sender = "Sender";

		public const string SentTime = "SentTime";

		public const string Size = "Size";

		public const string Subject = "Subject";

		public const string ToRecipients = "ToRecipients";

		public const string ExchangeExpandDl = "ExpandDl";

		public const string RefinerName = "RefinerName";

		public const string RefinementName = "RefinementName";

		public const string RefinementValue = "RefinementValue";

		public const string RefinementToken = "RefinementToken";

		public const string RefinementCount = "RefinementCount";
	}

	private class AutodiscoverTraceListener : ITraceListener
	{
		public void Trace(string traceType, string traceMessage)
		{
			ULS.SendTraceTag(1713093u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.High, "{0}: {1}", traceType, traceMessage);
		}
	}

	internal const string BearerHeader = "Bearer";

	internal const string UserAgentString = "SharePoint/{0}";

	internal const string ManagementRole_MailboxSearch = "MailboxSearch";

	internal const string ManagementRole_LegalHold = "LegalHold";

	internal const string ManagementRole_LegalHoldApplication = "LegalHoldApplication";

	private const string DISCOVERY_ITEMPREFIX = "DISCOVERY_ITEM_";

	private const string DISCOVERY_SIZEPREFIX = "DISCOVERY_SIZE_";

	private const string DISCOVERY_NAMEPREFIX = "DISCOVERY_NAME_";

	private const string DISCOVERY_FAILPREFIX = "DISCOVERY_FAIL_";

	private const string ActionProperty_Locale = "Locale";

	private const string SearchScopeTypeAttribKey = "SearchScopeType";

	private const string SearchAllMaiboxesAttribValue = "AllMailboxes";

	internal const string ManagedScopeLogString = "ExchangeAdapter: Call Exchange API {0} at EWS URL {1}";

	private const int MaxItemsRequested = 200;

	private const string UPN = "UPN";

	private const int tcpKeepAliveTime = 30000;

	private const int tcpKeepAliveInternal = 5000;

	private const string EWSLanguageSupportMinVersion = "15.00.0545.000";

	private const string EwsMbxSrchExAttributeSupportMinVersion = "15.00.0795.000";

	private const string TeamMailboxManagementRole = "TeamMailboxLifecycleApplication";

	private const string EmailAddressRoutingType = "SMTP";

	private const string TeamMailBoxActionLoggingString = "Action {0} on team mail box {1} linked with web {2}";

	private bool deduplication;

	private string language;

	private string sortBy;

	private int rowLimit;

	private int startRow;

	private int timeout;

	private static object lockObj = new object();

	private static bool? isEWSLanguageCompatible;

	private static string isEWSLanguageCompatibleTraceString;

	private static object mbxSrchExAttributeLockObj = new object();

	private static bool? isEwsMbxSrchExAttributeCompatible;

	private static string isEwsMbxSrchExAttributeCompatibleTraceString;

	public SearchPageDirection PageDirection { get; set; }

	public string PageItemReference { get; set; }

	public int PageSize { get; set; }

	public bool Deduplication
	{
		get
		{
			return deduplication;
		}
		set
		{
			deduplication = value;
		}
	}

	public string Language
	{
		get
		{
			return language;
		}
		set
		{
			language = value;
		}
	}

	public string SortBy
	{
		get
		{
			return sortBy;
		}
		set
		{
			sortBy = value;
		}
	}

	public int RowLimit
	{
		get
		{
			return rowLimit;
		}
		set
		{
			rowLimit = value;
		}
	}

	public int StartRow
	{
		get
		{
			return startRow;
		}
		set
		{
			startRow = value;
		}
	}

	public int Timeout
	{
		get
		{
			return timeout;
		}
		set
		{
			timeout = value;
		}
	}

	public ResultTableCollection ExecuteInboxQuery(string queryText, Dictionary<string, string> federationSettings, string[] selectProperties)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		if (federationSettings == null)
		{
			throw new ArgumentNullException("federationSettings");
		}
		if (queryText == null)
		{
			throw new ArgumentNullException("queryText");
		}
		if (selectProperties == null)
		{
			throw new ArgumentNullException("selectProperties");
		}
		ExchangeSettings exchangeSettings = new ExchangeSettings(federationSettings);
		ExchangeService exchangeService = GetExchangeService(exchangeSettings, setCredentials: true);
		ULS.SendTraceTag(4023512u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "ExchangeAdapter:ExecuteInboxQuery: Setting timeout: {0}", Timeout);
		exchangeService.Timeout = Timeout;
		ItemView view = ExchangeQueryMapper.GetView(RowLimit, selectProperties);
		view.Traversal = ItemTraversal.SoftDeleted;
		view.Offset = StartRow;
		FindItemsResults<Item> findItemsResults = null;
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("ExecuteInboxQuery-FindItems");
			try
			{
				findItemsResults = exchangeService.FindItems(WellKnownFolderName.MsgFolderRoot, queryText, view);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (ServiceRequestException ex)
		{
			ULS.SendTraceTag(4023513u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.High, "ExchangeAdapter:ExecuteInboxQuery ServiceRequestException when calling FindItems. Exception: {0}", Logs.ExceptionInfo((Exception)ex));
			LogInnerException(ex);
			LogExchangeResponseInfo(exchangeService);
			throw new ExchangeConnectionException();
		}
		catch (ServiceValidationException ex2)
		{
			ULS.SendTraceTag(4023514u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "ExchangeAdapter:ExecuteInboxQuery ServiceValidationException when calling FindItems. Exception: {0}", Logs.ExceptionInfo((Exception)ex2));
			throw new QueryMalformedException((Exception)ex2);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(4023515u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "ExchangeAdapter:ExecuteInboxQuery Exception when calling FindItems. Exception: {0", Logs.ExceptionInfo(ex3));
			throw new CommunicationException();
		}
		ResultTableCollection val2 = new ResultTableCollection();
		if (findItemsResults != null && findItemsResults.TotalCount > 0)
		{
			ULS.SendTraceTag(4023516u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Received # {0} results from exchange for query", findItemsResults.TotalCount);
			Dictionary<string, AlternateId> convertedIdMap = null;
			if (ExchangeQueryMapper.OwaIdRequested(selectProperties))
			{
				if (federationSettings.ContainsKey("UPN"))
				{
					string text = federationSettings["UPN"];
					if (!string.IsNullOrWhiteSpace(text))
					{
						try
						{
							convertedIdMap = ConvertIds(findItemsResults, text, exchangeService.ConvertIds);
						}
						catch (Exception ex4)
						{
							ULS.SendTraceTag(4023517u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.High, "ExchangeAdapter: convertion of ids failed: {0} {1}", ex4.Message, ex4.StackTrace);
						}
					}
					else
					{
						ULS.SendTraceTag(4023518u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.High, "Empty UPN, cant convert EWS ids");
					}
				}
				else
				{
					ULS.SendTraceTag(4023519u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.High, "DId not find UPN in federation keys, cant convert EWS ids");
				}
			}
			ExchangeResultMapper exchangeResultMapper = new ExchangeResultMapper(exchangeService.Url);
			ResultTable relevantResultsTable = exchangeResultMapper.GetRelevantResultsTable(findItemsResults, convertedIdMap);
			val2.Add(relevantResultsTable);
		}
		return val2;
	}

	public ResultTableCollection ExecuteDiscoveryQuery(string queryText, List<string> properties, List<string> refinements, string sourcesXml, Dictionary<string, string> federationSettings, string queryLanguage)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c0: Expected O, but got Unknown
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected O, but got Unknown
		ResultTableCollection val = null;
		ExchangeSettings exchangeSettings = new ExchangeSettings(federationSettings);
		ExchangeService exchangeService = GetExchangeService(exchangeSettings, setCredentials: true, "MailboxSearch", "MailboxSearch");
		exchangeService.Timeout = Timeout;
		SetTcpKeepAlive(exchangeService.Url, exchangeService.WebProxy);
		ResultTable val2 = null;
		ResultTable val3 = null;
		long num = 0L;
		ulong num2 = 0uL;
		bool flag = false;
		if (string.IsNullOrEmpty(queryText) && (properties == null || properties.Count == 0) && (refinements == null || refinements.Count == 0))
		{
			flag = true;
		}
		DiscoverySearchKQLQueryBuilder val4 = new DiscoverySearchKQLQueryBuilder(queryText, properties, refinements, sourcesXml);
		Dictionary<string, List<DiscoverySearchExchangeQuery>> discoverySearchExchangeKQLQuery = val4.GetDiscoverySearchExchangeKQLQuery(flag);
		if (discoverySearchExchangeKQLQuery.Count > 1)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)3362));
		}
		int num3 = startRow + rowLimit;
		foreach (string key in discoverySearchExchangeKQLQuery.Keys)
		{
			List<DiscoverySearchExchangeQuery> list = discoverySearchExchangeKQLQuery[key];
			MailboxQuery[] array = new MailboxQuery[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				array[i] = BuildExchangeMailboxQuery(list[i], exchangeService);
			}
			ServiceResponseCollection<SearchMailboxesResponse> serviceResponseCollection = null;
			Exception ex = null;
			SearchMailboxesParameters searchMailboxesParameters = new SearchMailboxesParameters();
			searchMailboxesParameters.SearchQueries = array;
			searchMailboxesParameters.ResultType = SearchResultType.PreviewOnly;
			searchMailboxesParameters.SortBy = sortBy;
			searchMailboxesParameters.SortOrder = SortDirection.Ascending;
			searchMailboxesParameters.PageSize = ((num3 < 200) ? num3 : 200);
			searchMailboxesParameters.PageDirection = PageDirection;
			searchMailboxesParameters.PageItemReference = PageItemReference;
			searchMailboxesParameters.PerformDeduplication = Deduplication;
			if (IsEWSLanguageCompatible(exchangeService))
			{
				SetLanguageParameter(searchMailboxesParameters, queryLanguage);
			}
			ULS.SendTraceTag(2472017u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "ExchangeAdapter: Executing above query with PerformDeduplication: {0}, PageSize: {1}, StartRow: {2}, RowLimit: {3}, Language: {4}", searchMailboxesParameters.PerformDeduplication, searchMailboxesParameters.PageSize, startRow, rowLimit, queryLanguage);
			try
			{
				SPMonitoredScope val5 = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "ExchangeAdapter: Call Exchange API {0} at EWS URL {1}", new object[2] { "SearchMailboxes:<name>{0}</name>", exchangeService.Url }));
				try
				{
					serviceResponseCollection = exchangeService.SearchMailboxes(searchMailboxesParameters);
					LogCorrelationInfo(exchangeService);
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
			}
			catch (ServiceRequestException ex2)
			{
				ULS.SendTraceTag(1713090u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, DiscoveryFederationConstants.ErrorServiceRequestExceptionFromExchange, "ExecuteDiscoveryQuery:{0}", Logs.ExceptionInfo((Exception)ex2));
				LogInnerException(ex2);
				LogExchangeResponseInfo(exchangeService);
				throw new ExchangeConnectionException();
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1892771u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "Exception in exchange SearchMailboxes call: Message - {0}, StackTrace - {1}", ex3.Message, ex3.StackTrace);
				ex = ex3;
			}
			val = new ResultTableCollection();
			DataTable dataTable = CreateDataTable();
			DataTable dataTable2 = CreateRefinementDataTable();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (serviceResponseCollection == null || serviceResponseCollection.Count != 1)
			{
				string text = "query response from Exchange contains " + ((serviceResponseCollection == null) ? "NULL" : (serviceResponseCollection.Count + "results"));
				ULS.SendTraceTag(2229136u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "Exception in exchange SearchMailboxes call: {0}", text);
				throw new SPException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)3361), new object[1] { text }));
			}
			SearchMailboxesResponse searchMailboxesResponse = serviceResponseCollection[0];
			if (searchMailboxesResponse.Result != ServiceResult.Error)
			{
				SearchMailboxesResult searchResult = searchMailboxesResponse.SearchResult;
				if (searchResult.ResultType == SearchResultType.PreviewOnly)
				{
					if (searchResult.PreviewItems != null && searchResult.PreviewItems.Length > 0)
					{
						int num4 = 0;
						SearchPreviewItem[] previewItems = searchResult.PreviewItems;
						foreach (SearchPreviewItem searchPreviewItem in previewItems)
						{
							if (num4 >= startRow && num4 < num3)
							{
								DataRow dataRow = dataTable.NewRow();
								dataRow["BccRecipients"] = searchPreviewItem.BccRecipients;
								dataRow["CcRecipients"] = searchPreviewItem.CcRecipients;
								dataRow["CreatedTime"] = searchPreviewItem.CreatedTime;
								dataRow["HasAttachment"] = searchPreviewItem.HasAttachment;
								dataRow["Id"] = searchPreviewItem.Id;
								dataRow["Importance"] = searchPreviewItem.Importance;
								dataRow["OwaLink"] = searchPreviewItem.OwaLink;
								dataRow["Preview"] = searchPreviewItem.Preview;
								dataRow["Read"] = searchPreviewItem.Read;
								dataRow["ReceivedTime"] = searchPreviewItem.ReceivedTime;
								dataRow["Sender"] = searchPreviewItem.Sender;
								dataRow["SentTime"] = searchPreviewItem.SentTime;
								dataRow["Size"] = searchPreviewItem.Size;
								dataRow["Subject"] = searchPreviewItem.Subject;
								dataRow["ToRecipients"] = searchPreviewItem.ToRecipients;
								dataTable.Rows.Add(dataRow);
							}
							else if (num4 >= startRow + rowLimit)
							{
								break;
							}
							num4++;
						}
						num += searchResult.ItemCount;
						num2 += searchResult.Size;
					}
					if (searchResult.Refiners != null && searchResult.Refiners.Length > 0)
					{
						SearchRefinerItem[] refiners = searchResult.Refiners;
						foreach (SearchRefinerItem searchRefinerItem in refiners)
						{
							DataRow dataRow2 = dataTable2.NewRow();
							dataRow2["RefinerName"] = searchRefinerItem.Name;
							dataRow2["RefinementName"] = searchRefinerItem.Value;
							dataRow2["RefinementValue"] = searchRefinerItem.Value;
							dataRow2["RefinementToken"] = searchRefinerItem.Value;
							dataRow2["RefinementCount"] = searchRefinerItem.Count;
							dataTable2.Rows.Add(dataRow2);
						}
					}
					if (searchResult.MailboxStats != null && searchResult.MailboxStats.Length > 0)
					{
						MailboxStatisticsItem[] mailboxStats = searchResult.MailboxStats;
						foreach (MailboxStatisticsItem mailboxStatisticsItem in mailboxStats)
						{
							dictionary["DISCOVERY_ITEM_" + mailboxStatisticsItem.MailboxId] = mailboxStatisticsItem.ItemCount;
							dictionary["DISCOVERY_SIZE_" + mailboxStatisticsItem.MailboxId] = mailboxStatisticsItem.Size;
							dictionary["DISCOVERY_NAME_" + mailboxStatisticsItem.MailboxId] = mailboxStatisticsItem.DisplayName;
						}
					}
					if (searchResult.FailedMailboxes != null && searchResult.FailedMailboxes.Length > 0)
					{
						FailedSearchMailbox[] failedMailboxes = searchResult.FailedMailboxes;
						foreach (FailedSearchMailbox failedSearchMailbox in failedMailboxes)
						{
							dictionary["DISCOVERY_FAIL_" + failedSearchMailbox.Mailbox] = failedSearchMailbox.ErrorMessage;
							ULS.SendTraceTag(2450051u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "ExecuteDiscoveryQuery: Query to Mailbox with Id [{0}], IsArchive [{1}] failed with error code [{2}] and error message [{3}]", failedSearchMailbox.Mailbox, failedSearchMailbox.IsArchive, failedSearchMailbox.ErrorCode, failedSearchMailbox.ErrorMessage);
						}
					}
				}
				val2 = new ResultTable(dataTable, (ResultType)1, dataTable.Rows.Count, (int)num, false, -1);
				val2.Properties["Discovery_TotalItemCount"] = num;
				val2.Properties["Discovery_TotalItemSize"] = num2;
				foreach (KeyValuePair<string, object> item in dictionary)
				{
					val2.Properties[item.Key] = item.Value;
				}
				if (ex != null)
				{
					val2.Error = ex;
				}
				val3 = new ResultTable(dataTable2, (ResultType)32, dataTable2.Rows.Count, dataTable2.Rows.Count, false, -1);
				val.Add(val2);
				val.Add(val3);
				val.Properties["Discovery_TotalItemCount"] = num;
				val.Properties["Discovery_TotalItemSize"] = num2;
				continue;
			}
			ULS.SendTraceTag(2450052u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "Exchange query response returned error -- {0}", searchMailboxesResponse.ErrorMessage);
			throw new SPException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)3361), new object[1] { searchMailboxesResponse.ErrorMessage }));
		}
		return val;
	}

	public DiscoverySource[] ValidateSources(Guid partitionId, string filter, Dictionary<string, string> federationSettings)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		List<DiscoverySource> list = new List<DiscoverySource>();
		ExchangeSettings exchangeSettings = new ExchangeSettings(federationSettings);
		ExchangeService exchangeService = GetExchangeService(exchangeSettings, setCredentials: true, "MailboxSearch", "MailboxSearch");
		bool result = false;
		if (federationSettings != null && federationSettings.ContainsKey("ExpandDl") && !bool.TryParse(federationSettings["ExpandDl"], out result))
		{
			result = false;
		}
		try
		{
			GetSearchableMailboxesResponse getSearchableMailboxesResponse = null;
			SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "ExchangeAdapter: Call Exchange API {0} at EWS URL {1}", new object[2] { "GetSearchableMailboxes", exchangeService.Url }));
			try
			{
				getSearchableMailboxesResponse = exchangeService.GetSearchableMailboxes(filter, result);
				LogCorrelationInfo(exchangeService);
				LogExchangeResponseInfo(exchangeService);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (getSearchableMailboxesResponse.ErrorCode == ServiceError.NoError)
			{
				SearchableMailbox[] searchableMailboxes = getSearchableMailboxesResponse.SearchableMailboxes;
				foreach (SearchableMailbox exchangeObject in searchableMailboxes)
				{
					DiscoverySource discoverySources = GetDiscoverySources(exchangeObject, exchangeService.Url);
					list.Add(discoverySources);
				}
			}
			else
			{
				if (getSearchableMailboxesResponse.ErrorCode != ServiceError.ErrorAccessDenied)
				{
					ULS.SendTraceTag(2412935u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, DiscoveryFederationConstants.ExchangeErrorInfo, "GetSearchableMailboxes", getSearchableMailboxesResponse.ErrorCode.ToString(), getSearchableMailboxesResponse.ErrorMessage);
					throw new SPException(getSearchableMailboxesResponse.ErrorMessage);
				}
				ULS.SendTraceTag(1336285u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, DiscoveryFederationConstants.ExchangeErrorInfo, "GetSearchableMailboxes", getSearchableMailboxesResponse.ErrorCode.ToString(), getSearchableMailboxesResponse.ErrorMessage);
			}
		}
		catch (ServiceRequestException ex)
		{
			ULS.SendTraceTag(1888787u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::ExchangeAdapter--Exception when calling Exchange API GetSearchableMailboxes: {0}", Logs.ExceptionInfo((Exception)ex));
			LogInnerException(ex);
			LogExchangeResponseInfo(exchangeService);
			throw new ExchangeConnectionException();
		}
		catch (ServiceResponseException ex2)
		{
			ULS.SendTraceTag(2430598u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "SearchServiceApplication::ExchangeAdapter--Exception when calling Exchange API GetSearchableMailboxes: {0}", Logs.ExceptionInfo((Exception)ex2));
			LogInnerException(ex2);
			LogExchangeResponseInfo(exchangeService);
			if (ex2.ErrorCode != ServiceError.ErrorAccessDenied)
			{
				throw ex2;
			}
		}
		catch (Exception ex3)
		{
			LogInnerException(ex3);
			LogExchangeResponseInfo(exchangeService);
			throw ex3;
		}
		return list.ToArray();
	}

	public DiscoverySource[] GetHoldStatus(Guid partitionId, Guid holdId, Dictionary<string, string> federationSettings)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		List<DiscoverySource> list = new List<DiscoverySource>();
		ExchangeSettings exchangeSettings = new ExchangeSettings(federationSettings);
		ExchangeService exchangeService = GetExchangeService(exchangeSettings, setCredentials: false, null, "LegalHoldApplication");
		SPServiceContext serviceContext = GetServiceContext(partitionId, SPServiceApplicationUtilities.DefaultPartitionId);
		SetCredentials(exchangeService, serviceContext, exchangeSettings);
		bool result = false;
		if (federationSettings != null && federationSettings.ContainsKey("ExpandDl") && !bool.TryParse(federationSettings["ExpandDl"], out result))
		{
			result = false;
		}
		try
		{
			GetHoldOnMailboxesResponse getHoldOnMailboxesResponse = null;
			SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "ExchangeAdapter: Call Exchange API {0} at EWS URL {1}", new object[2] { "GetHoldOnMailboxes", exchangeService.Url }));
			try
			{
				getHoldOnMailboxesResponse = exchangeService.GetHoldOnMailboxes(holdId.ToString());
				LogCorrelationInfo(exchangeService);
				LogExchangeResponseInfo(exchangeService);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (getHoldOnMailboxesResponse.ErrorCode != ServiceError.NoError)
			{
				ULS.SendTraceTag(19206358u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, DiscoveryFederationConstants.ExchangeErrorInfo, "GetHoldOnMailboxes", getHoldOnMailboxesResponse.ErrorCode.ToString(), getHoldOnMailboxesResponse.ErrorMessage);
				throw new SPException(getHoldOnMailboxesResponse.ErrorMessage);
			}
			MailboxHoldStatus[] statuses = getHoldOnMailboxesResponse.HoldResult.Statuses;
			foreach (MailboxHoldStatus mailboxHoldStatus in statuses)
			{
				string mailbox = mailboxHoldStatus.Mailbox;
				string additionalInfo = mailboxHoldStatus.AdditionalInfo;
				DiscoveryStatus val2 = Convert(mailboxHoldStatus.Status);
				DiscoverySource val3 = new DiscoverySource();
				val3.ContainerId = mailbox;
				val3.PropertyBag = new Dictionary<string, object>();
				val3.PropertyBag["status"] = ((object)val2).ToString();
				val3.PropertyBag["error"] = additionalInfo;
				list.Add(val3);
			}
		}
		catch (ServiceResponseException ex)
		{
			ULS.SendTraceTag(19206359u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, "SearchServiceApplication::ExchangeAdapter--Exception when calling Exchange API GetSearchableMailboxes: {0}", Logs.ExceptionInfo((Exception)ex));
			LogInnerException(ex);
			LogExchangeResponseInfo(exchangeService);
			if (ex.ErrorCode != ServiceError.ErrorAccessDenied)
			{
				throw ex;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(19206360u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::ExchangeAdapter--Exception when calling Exchange API GetHoldOnMailboxes: {0}", ex2.ToString());
			LogInnerException(ex2);
			LogExchangeResponseInfo(exchangeService);
			throw;
		}
		return list.ToArray();
	}

	public DiscoveryActionStatus[] InvokeDiscoveryActions(Guid partitionId, IList<DiscoveryAction> actions, bool userInitiated)
	{
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		if (actions == null || actions.Count == 0)
		{
			return null;
		}
		ExchangeSettings exchangeSettings = new ExchangeSettings(actions[0].PropertyBag);
		ExchangeService exchangeService;
		if (userInitiated)
		{
			exchangeService = GetExchangeService(exchangeSettings, setCredentials: false, "LegalHold", "LegalHold");
			SetCredentials(exchangeService, exchangeSettings);
		}
		else
		{
			exchangeService = GetExchangeService(exchangeSettings, setCredentials: false, null, "LegalHoldApplication");
			SPServiceContext serviceContext = GetServiceContext(partitionId, SPServiceApplicationUtilities.DefaultPartitionId);
			SetCredentials(exchangeService, serviceContext, exchangeSettings);
		}
		GetReturnStatus(actions, out var actionStatus, out var mailboxIdMap);
		string[] array = new string[actions.Count];
		IDictionary<DiscoveryActionType, IList<DiscoveryAction>> bucketedDiscoveryActionsByActionType = GetBucketedDiscoveryActionsByActionType(actions);
		foreach (DiscoveryActionType key in bucketedDiscoveryActionsByActionType.Keys)
		{
			IList<DiscoveryAction> list = bucketedDiscoveryActionsByActionType[key];
			DiscoveryAction val = list[0];
			for (int i = 0; i < list.Count; i++)
			{
				array[i] = list[i].ContainerId;
				if (list[i].HoldId != val.HoldId)
				{
					throw new SPException(StringResourceManager.GetString((LocStringId)3353));
				}
			}
			try
			{
				SetHoldOnMailboxesResponse setHoldOnMailboxesResponse = null;
				SPMonitoredScope val2 = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "ExchangeAdapter: Call Exchange API {0} at EWS URL {1}", new object[2] { "SetHoldOnMailboxes", exchangeService.Url }));
				try
				{
					ULS.SendTraceTag(7200778u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "Invoke Discovery Action: {0} for Mailbox Count: {1}", key, array.Count());
					setHoldOnMailboxesResponse = ((!IsEWSLanguageCompatible(exchangeService)) ? exchangeService.SetHoldOnMailboxes(val.HoldId.ToString(), Convert(val.ActionType), val.Query, array) : SetHoldOnMailboxesWithLanguage(exchangeService, array, val));
					LogCorrelationInfo(exchangeService);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				if (setHoldOnMailboxesResponse.ErrorCode == ServiceError.NoError)
				{
					ULS.SendTraceTag(7200779u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "Service Invoked with no errors");
					if (setHoldOnMailboxesResponse.HoldResult != null && setHoldOnMailboxesResponse.HoldResult.Statuses != null && setHoldOnMailboxesResponse.HoldResult.Statuses.Length > 0)
					{
						LogExchangeResponseInfo(exchangeService);
						MailboxHoldStatus[] statuses = setHoldOnMailboxesResponse.HoldResult.Statuses;
						foreach (MailboxHoldStatus mailboxHoldStatus in statuses)
						{
							if (mailboxIdMap.ContainsKey(mailboxHoldStatus.Mailbox))
							{
								int num = mailboxIdMap[mailboxHoldStatus.Mailbox];
								actionStatus[num].Status = (DiscoveryStatus)((mailboxHoldStatus.Status == HoldStatus.Failed) ? 7 : 3);
								actionStatus[num].ErrorMessage = mailboxHoldStatus.AdditionalInfo;
								ULS.SendTraceTag(7200780u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "Response from SetHoldOnMailboxes. ActionId:{0} CaseId:{1} HoldId: {2} Mailbox:{3}, Status:{4}, Error:{5}", actionStatus[num].ActionId, actionStatus[num].CaseId, actionStatus[num].HoldId, mailboxHoldStatus.Mailbox, mailboxHoldStatus.Status, mailboxHoldStatus.AdditionalInfo);
							}
						}
					}
					else
					{
						ULS.SendTraceTag(1336286u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, DiscoveryFederationConstants.ErrorNullResultFromExchange, "InvokeDiscoveryActions");
						LogExchangeResponseInfo(exchangeService);
					}
				}
				else
				{
					SetStatus(actionStatus, (DiscoveryStatus)7, StringResourceManager.GetString((LocStringId)3355));
					ULS.SendTraceTag(1336287u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, DiscoveryFederationConstants.ExchangeErrorInfo, "InvokeDiscoveryActions", setHoldOnMailboxesResponse.ErrorCode.ToString(), setHoldOnMailboxesResponse.ErrorMessage);
					LogExchangeResponseInfo(exchangeService);
				}
			}
			catch (ServiceRequestException ex)
			{
				ULS.SendTraceTag(1713091u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, DiscoveryFederationConstants.ErrorServiceRequestExceptionFromExchange, "InvokeDiscoveryActions:{0}", Logs.ExceptionInfo((Exception)ex));
				LogInnerException(ex);
				LogExchangeResponseInfo(exchangeService);
				throw new ExchangeConnectionException();
			}
			catch (Exception ex2)
			{
				SetStatus(actionStatus, (DiscoveryStatus)7, StringResourceManager.GetString((LocStringId)3354));
				ULS.SendTraceTag(1336288u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::ExchangeAdapter--Exception when calling Exchange API SetHoldOnMailboxes: {0}", ex2.ToString());
				LogInnerException(ex2);
				LogExchangeResponseInfo(exchangeService);
			}
		}
		return actionStatus;
	}

	public DiscoveryActionStatus[] GetAllStatus(Guid partitionId, IList<DiscoveryAction> actions)
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Invalid comparison between Unknown and I4
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Invalid comparison between Unknown and I4
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Invalid comparison between Unknown and I4
		if (actions == null || actions.Count == 0)
		{
			return null;
		}
		ExchangeService exchangeService = null;
		ULS.SendTraceTag(7200781u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "GetAllStatus for Action Count: {0}", actions.Count);
		GetReturnStatusForGetAllStatus(actions, out var actionStatus, out var partitionIdBuckets, out var actionBuckets);
		try
		{
			foreach (Guid key in partitionIdBuckets.Keys)
			{
				DiscoveryAction val = actionBuckets[key];
				ExchangeSettings exchangeSettings = new ExchangeSettings(val.PropertyBag);
				exchangeService = GetExchangeService(exchangeSettings, setCredentials: false, null, "LegalHoldApplication");
				SPServiceContext serviceContext = GetServiceContext(key, SPServiceApplicationUtilities.DefaultPartitionId);
				SetCredentials(exchangeService, serviceContext, exchangeSettings);
				foreach (Guid item in partitionIdBuckets[key])
				{
					GetHoldOnMailboxesResponse getHoldOnMailboxesResponse = null;
					try
					{
						SPMonitoredScope val2 = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "ExchangeAdapter: Call Exchange API {0} at EWS URL {1}", new object[2] { "GetHoldOnMailboxes", exchangeService.Url }));
						try
						{
							getHoldOnMailboxesResponse = exchangeService.GetHoldOnMailboxes(item.ToString());
							LogCorrelationInfo(exchangeService);
							LogExchangeResponseInfo(exchangeService);
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					catch (ServiceRequestException ex)
					{
						ULS.SendTraceTag(1713092u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.High, DiscoveryFederationConstants.ErrorServiceRequestExceptionFromExchange, "GetAllStatus:{0}", Logs.ExceptionInfo((Exception)ex));
						LogInnerException(ex);
						LogExchangeResponseInfo(exchangeService);
						throw new ExchangeConnectionException();
					}
					if (getHoldOnMailboxesResponse != null)
					{
						if (getHoldOnMailboxesResponse.ErrorCode == ServiceError.NoError)
						{
							if (getHoldOnMailboxesResponse.HoldResult != null)
							{
								for (int i = 0; i < actionStatus.Length; i++)
								{
									if (actions[i].HoldId == item)
									{
										if ((int)actions[i].ActionType == 0)
										{
											actionStatus[i].Status = (DiscoveryStatus)7;
											continue;
										}
										actionStatus[i].Status = (DiscoveryStatus)1;
										actionStatus[i].ErrorMessage = string.Empty;
									}
								}
								if (getHoldOnMailboxesResponse.HoldResult.Statuses == null || getHoldOnMailboxesResponse.HoldResult.Statuses.Length <= 0)
								{
									continue;
								}
								ULS.SendTraceTag(17410182u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "Response from GetAllStatus. HoldId: {0}, Number of mailboxes on hold: {1}.", item, getHoldOnMailboxesResponse.HoldResult.Statuses.Count((MailboxHoldStatus s) => s.Status == HoldStatus.OnHold));
								string holdStatuses = ConvertHoldStatusesToString(getHoldOnMailboxesResponse.HoldResult.Statuses);
								MailboxHoldStatus[] statuses = getHoldOnMailboxesResponse.HoldResult.Statuses;
								foreach (MailboxHoldStatus mailboxHoldStatus in statuses)
								{
									for (int num2 = 0; num2 < actions.Count; num2++)
									{
										if (actions[num2].HoldId == item && actions[num2].ContainerId == mailboxHoldStatus.Mailbox)
										{
											actionStatus[num2].Status = Convert(mailboxHoldStatus.Status);
											actionStatus[num2].ErrorMessage = mailboxHoldStatus.AdditionalInfo;
											actionStatus[num2].HoldStatuses = holdStatuses;
											if ((int)actions[num2].ActionType == 0 && (int)actionStatus[num2].Status == 1)
											{
												actionStatus[num2].Status = (DiscoveryStatus)7;
											}
											else if ((int)actions[num2].ActionType == 2 && (int)actionStatus[num2].Status != 1)
											{
												actionStatus[num2].Status = (DiscoveryStatus)7;
											}
											ULS.SendTraceTag(7200782u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "Response from GetAllStatus. ActionId: {0} HoldId: {1} CaseId: {2} ActionType: {3} Mailbox:{4}, Status:{5}, Error:{6}", actions[num2].ActionId, actions[num2].HoldId, actions[num2].CaseId, actions[num2].ActionType, mailboxHoldStatus.Mailbox, mailboxHoldStatus.Status, mailboxHoldStatus.AdditionalInfo);
											break;
										}
									}
								}
							}
							else
							{
								ULS.SendTraceTag(1336289u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, DiscoveryFederationConstants.ErrorNullResultFromExchange, "GetAllStatus");
							}
						}
						else if (getHoldOnMailboxesResponse.ErrorCode == ServiceError.ErrorMailboxHoldNotFound)
						{
							ULS.SendTraceTag(7200783u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "GetAllStatus got ErrorMailboxHoldNotFound response");
							for (int num3 = 0; num3 < actionStatus.Length; num3++)
							{
								if (actions[num3].HoldId == item)
								{
									if ((int)actions[num3].ActionType == 0)
									{
										actionStatus[num3].Status = (DiscoveryStatus)7;
									}
									else
									{
										actionStatus[num3].Status = (DiscoveryStatus)1;
										actionStatus[num3].ErrorMessage = string.Empty;
									}
									ULS.SendTraceTag(7200784u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "GetAllStatus got ErrorMailboxHoldNotFound response. HoldId: {0} ActionType: {1} Mailbox:{2}", actions[num3].HoldId, actions[num3].ActionType, actions[num3].ContainerId);
								}
							}
						}
						else
						{
							ULS.SendTraceTag(1336290u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, DiscoveryFederationConstants.ExchangeErrorInfo, "GetAllStatus", getHoldOnMailboxesResponse.ErrorCode.ToString(), getHoldOnMailboxesResponse.ErrorMessage);
						}
					}
					else
					{
						ULS.SendTraceTag(1336291u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, DiscoveryFederationConstants.ErrorNoResultFromExchange, "GetAllStatus");
					}
				}
			}
		}
		catch (Exception ex2)
		{
			SetStatus(actionStatus, (DiscoveryStatus)7, StringResourceManager.GetString((LocStringId)3354));
			ULS.SendTraceTag(1336320u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::ExchangeAdapter--Exception when calling Exchange API GetHoldOnMailboxes: {0}", ex2.ToString());
			LogInnerException(ex2);
			LogExchangeResponseInfo(exchangeService);
		}
		return actionStatus;
	}

	private string ConvertHoldStatusesToString(MailboxHoldStatus[] statuses)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		if (statuses != null && statuses.Length > 0)
		{
			foreach (MailboxHoldStatus mailboxHoldStatus in statuses)
			{
				if (mailboxHoldStatus.Status == HoldStatus.OnHold)
				{
					if (!flag)
					{
						stringBuilder.Append(";");
					}
					else
					{
						flag = false;
					}
					stringBuilder.Append($"{mailboxHoldStatus.Mailbox}=={((object)Convert(mailboxHoldStatus.Status)).ToString()}");
				}
			}
		}
		return stringBuilder.ToString();
	}

	public void ClearDiscoveryActions(Guid partitionId, IList<Guid> actionIds)
	{
	}

	public void ClearOldDiscoveryActions()
	{
	}

	public string GetEWSEndPoint(string domain)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		AutodiscoverService autodiscoverService = new AutodiscoverService();
		autodiscoverService.TraceEnabled = true;
		autodiscoverService.TraceFlags = TraceFlags.All;
		autodiscoverService.TraceListener = new AutodiscoverTraceListener();
		GetDomainSettingsResponse getDomainSettingsResponse = null;
		string result = null;
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "ExchangeAdapter: Call Exchange API {0} at EWS URL {1}", new object[2]
		{
			"GetDomainSettings",
			string.Empty
		}));
		try
		{
			ExchangeVersion? requestedVersion = ExchangeVersion.Exchange2010_SP1;
			DomainSettingName[] domainSettingNames = new DomainSettingName[1];
			getDomainSettingsResponse = autodiscoverService.GetDomainSettings(domain, requestedVersion, domainSettingNames);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (getDomainSettingsResponse == null)
		{
			ULS.SendTraceTag(1898052u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Unexpected, "SearchServiceApplication::ExchangeAdapter-- GetDomainSettings in AutoDiscover services returned null.");
			throw new NullReferenceException("GetDomainSettings in AutoDiscover services returned null");
		}
		if (getDomainSettingsResponse.Settings.ContainsKey(DomainSettingName.ExternalEwsUrl))
		{
			result = getDomainSettingsResponse.Settings[DomainSettingName.ExternalEwsUrl].ToString();
		}
		else
		{
			ULS.SendTraceTag(2148043u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ExchangeAdapter:GetEWSEndPoint -- No EWS endpoint was found for domain <name>{0}</name>. Returning NULL.", domain);
		}
		return result;
	}

	public Dictionary<string, long> GetNonIndexableItemStatistics(string[] mailboxes, Dictionary<string, string> federationSettings)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, long> dictionary = new Dictionary<string, long>();
		GetNonIndexableItemStatisticsResponse getNonIndexableItemStatisticsResponse = null;
		ExchangeSettings exchangeSettings = new ExchangeSettings(federationSettings);
		ExchangeService exchangeService = GetExchangeService(exchangeSettings, setCredentials: true, "MailboxSearch", "MailboxSearch");
		try
		{
			SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "ExchangeAdapter: Call Exchange API {0} at EWS URL {1}", new object[2] { "GetNonIndexableItemStatistics", exchangeService.Url }));
			try
			{
				getNonIndexableItemStatisticsResponse = exchangeService.GetNonIndexableItemStatistics(mailboxes);
				LogCorrelationInfo(exchangeService);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (getNonIndexableItemStatisticsResponse != null && getNonIndexableItemStatisticsResponse.Result != ServiceResult.Error)
			{
				List<NonIndexableItemStatistic> nonIndexableStatistics = getNonIndexableItemStatisticsResponse.NonIndexableStatistics;
				{
					foreach (NonIndexableItemStatistic item in nonIndexableStatistics)
					{
						dictionary.Add(item.Mailbox, item.ItemCount);
					}
					return dictionary;
				}
			}
			if (getNonIndexableItemStatisticsResponse == null)
			{
				ULS.SendTraceTag(2148044u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetNonIndexableItemStatistics: Response object is null.");
				throw new SPException("Response is null");
			}
			ULS.SendTraceTag(2148045u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, DiscoveryFederationConstants.ExchangeErrorInfo, "GetNonIndexableItemStatistics", getNonIndexableItemStatisticsResponse.ErrorCode.ToString(), getNonIndexableItemStatisticsResponse.ErrorMessage);
			throw new SPException(getNonIndexableItemStatisticsResponse.ErrorMessage);
		}
		catch (ServiceRequestException ex)
		{
			ULS.SendTraceTag(2487250u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "SearchServiceApplication::ExchangeAdapter--Exception when calling Exchange API GetNonIndexableItemStatistics: {0}", Logs.ExceptionInfo((Exception)ex));
			LogInnerException(ex);
			LogExchangeResponseInfo(exchangeService);
			throw new ExchangeConnectionException();
		}
		catch (Exception ex2)
		{
			LogInnerException(ex2);
			LogExchangeResponseInfo(exchangeService);
			throw;
		}
	}

	public AutodiscoverResponse Autodiscover(IEnumerable<AutodiscoverSetting> request, string emailAddress, ExchangeSettings exchangeSettings)
	{
		AutodiscoverHelper autodiscoverHelper = new AutodiscoverHelper();
		return autodiscoverHelper.Autodiscover(request, emailAddress, exchangeSettings);
	}

	public SendMailMessageResponse SendMailMessage(Guid partitionId, ExchangeSettings exchangeSettings, MailMessage message, bool userInitiated, SPIdentityContext identityContext, bool doNotSaveCopy, bool useMailboxAsFrom)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		SendMailMessageResponse val = new SendMailMessageResponse();
		val.ResponseCode = (SendMailMessageResponseCode)1;
		SendMailMessageResponse val2 = val;
		SPMonitoredScope val3 = new SPMonitoredScope("SendMailMessage");
		try
		{
			if (message == null)
			{
				string output = "Mail message expected";
				ULS.SendTraceTag(6137540u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Unexpected, output);
				val2.ResponseCode = (SendMailMessageResponseCode)3;
			}
			else if (message.To.Count == 0 && message.CC.Count == 0 && message.Bcc.Count == 0)
			{
				string output2 = "No recipients";
				ULS.SendTraceTag(6137541u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Unexpected, output2);
				val2.ResponseCode = (SendMailMessageResponseCode)5;
			}
			else if (exchangeSettings == null || string.IsNullOrEmpty(exchangeSettings.UserEmail))
			{
				string output3 = "Sender email address expected";
				ULS.SendTraceTag(7635417u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Unexpected, output3);
				val2.ResponseCode = (SendMailMessageResponseCode)6;
			}
			else
			{
				ExchangeService exchangeService;
				if (userInitiated)
				{
					exchangeService = GetExchangeService(exchangeSettings, setCredentials: true, null, null, identityContext);
				}
				else
				{
					exchangeService = GetExchangeService(exchangeSettings, setCredentials: false);
					SPServiceContext serviceContext = GetServiceContext(partitionId, SPServiceApplicationUtilities.DefaultPartitionId);
					SetCredentials(exchangeService, serviceContext, exchangeSettings);
				}
				exchangeService.Timeout = Timeout;
				EmailMessage emailMessage = CreateEmailMessageFromMailMessage(exchangeService, message, exchangeSettings, useMailboxAsFrom);
				try
				{
					string text = "emailMessage.SendAndSaveCopy()";
					if (doNotSaveCopy)
					{
						text = "emailMessage.Send()";
					}
					ULS.SendTraceTag(6137542u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "Calling {0}", text);
					if (doNotSaveCopy)
					{
						emailMessage.Send();
					}
					else
					{
						emailMessage.SendAndSaveCopy();
					}
					ULS.SendTraceTag(6137543u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "Succeeded calling {0}", text);
					LogCorrelationInfo(exchangeService);
					val2.ResponseCode = (SendMailMessageResponseCode)0;
				}
				catch (ServiceRequestException ex)
				{
					ServiceRequestException ex2 = (ServiceRequestException)(val2.InnerException = ex);
					ULS.SendExceptionTag(6625154u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ex2, "Failed sending mail; caught ServiceRequestException.");
					LogInnerException(ex2);
					LogExchangeResponseInfo(exchangeService);
					if (ex2.InnerException is WebException ex4)
					{
						if (ex4.Status == WebExceptionStatus.NameResolutionFailure)
						{
							val2.ResponseCode = (SendMailMessageResponseCode)2;
						}
						else if (ex4.Response is HttpWebResponse { StatusCode: HttpStatusCode.NotFound })
						{
							val2.ResponseCode = (SendMailMessageResponseCode)2;
						}
					}
				}
				catch (ServiceResponseException ex5)
				{
					ServiceResponseException ex6 = (ServiceResponseException)(val2.InnerException = ex5);
					ULS.SendExceptionTag(6137544u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ex6, "Failed sending mail; caught ServiceResponseException.  Error code: {0}", ex6.ErrorCode.ToString());
					LogInnerException(ex6);
					LogExchangeResponseInfo(exchangeService);
					if (ex6.ErrorCode == ServiceError.ErrorNonExistentMailbox)
					{
						val2.ResponseCode = (SendMailMessageResponseCode)4;
					}
				}
				catch (Exception ex8)
				{
					Exception ex9 = (val2.InnerException = ex8);
					ULS.SendExceptionTag(6137545u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ex9, "Failed sending mail; caught Exception.");
					LogInnerException(ex9);
					LogExchangeResponseInfo(exchangeService);
				}
			}
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		ULS.SendTraceTag(6625155u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "ResponseCode to be returned: {0}", val2.ResponseCode);
		return val2;
	}

	internal static SPServiceContext GetServiceContext(Guid subGuid, Guid defaultGuid)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPSiteSubscriptionIdentifier val = SPSiteSubscriptionIdentifier.Default;
		if (subGuid != defaultGuid)
		{
			val = new SPSiteSubscriptionIdentifier(subGuid);
		}
		return SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, val);
	}

	internal Uri GetEwsUrl(string email, ExchangeSettings exchangeSettings)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Uri uri = null;
		AutodiscoverResponse val = Autodiscover((IEnumerable<AutodiscoverSetting>)(object)new AutodiscoverSetting[1] { (AutodiscoverSetting)5 }, email, exchangeSettings);
		if ((int)val.Error == 0)
		{
			uri = val.Urls[(AutodiscoverSetting)5];
		}
		if (uri != null)
		{
			ULS.SendTraceTag(2487251u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "EWS Url: {0}.", uri.ToString());
		}
		else
		{
			ULS.SendTraceTag(2487252u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Unexpected, "Failed to get EWS Url.");
		}
		return uri;
	}

	internal static Dictionary<string, AlternateId> ConvertIds(FindItemsResults<Item> results, string mailbox, Func<IEnumerable<AlternateId>, IdFormat, ServiceResponseCollection<ConvertIdResponse>> convertionService)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		Dictionary<string, AlternateId> dictionary = new Dictionary<string, AlternateId>();
		List<AlternateId> list = (from result in results
			where result is EmailMessage
			select new AlternateId
			{
				Format = IdFormat.EwsId,
				Mailbox = mailbox,
				UniqueId = result.Id.ToString()
			}).ToList();
		SPMonitoredScope val = new SPMonitoredScope("ExecuteInboxQuery-ConvertIds");
		ServiceResponseCollection<ConvertIdResponse> serviceResponseCollection;
		try
		{
			serviceResponseCollection = convertionService(list, IdFormat.OwaId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4023520u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Unexpected, "ExchangeAdapter: convertion of EWS ids failed with: {0} {1}", ex.Message, ex.StackTrace);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		List<AlternateId>.Enumerator enumerator = list.GetEnumerator();
		IEnumerator<ConvertIdResponse> enumerator2 = serviceResponseCollection.GetEnumerator();
		ULS.SendTraceTag(4023522u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "ExchangeAdapter: Tried to convert: {0} ids, received: {1} ids", list.Count, serviceResponseCollection.Count);
		if (list.Count != serviceResponseCollection.Count)
		{
			ULS.SendTraceTag(4023523u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Unexpected, "ExchangeAdapter: The number of ids returned was unexpected. Not able to convert EWS IDs.");
			return null;
		}
		while (enumerator.MoveNext() && enumerator2.MoveNext())
		{
			if (enumerator2.Current.ConvertedId is AlternateId value)
			{
				dictionary[enumerator.Current.UniqueId] = value;
				continue;
			}
			ULS.SendTraceTag(4023552u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "ExchangeAdapter: Cannot create OWA link. Unexpected response type from EWS.ConvertIds. Expected AlternateId - got {0}", enumerator2.Current.GetType());
		}
		return dictionary;
	}

	internal static string GetUserAgentString(ExchangeSettings exchangeSettings)
	{
		string text = $"SharePoint/{SPFarm.Local.BuildVersion.ToString()}";
		if (!string.IsNullOrEmpty(exchangeSettings.UserAgent))
		{
			text = text + "/" + exchangeSettings.UserAgent;
		}
		return text;
	}

	private static void SetTcpKeepAlive(Uri url, IWebProxy proxy)
	{
		Exception ex = null;
		try
		{
			ServicePoint servicePoint = ServicePointManager.FindServicePoint(url, proxy);
			servicePoint.SetTcpKeepAlive(enabled: true, 30000, 5000);
			ULS.SendTraceTag(9000782u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "ExchangeAdapter:SetTcpKeepAlive - ServicePointUrl: {0}, KeepAliveTime: {1}, KeepAliveInterval: {2}", servicePoint.Address, 30000, 5000);
		}
		catch (UriFormatException ex2)
		{
			ex = ex2;
		}
		catch (InvalidOperationException ex3)
		{
			ex = ex3;
		}
		finally
		{
			if (ex != null)
			{
				ULS.SendTraceTag(9000783u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Unexpected, "ExchangeAdapter:SetTcpKeepAlive - Exception occurred, {0}", ex);
			}
		}
	}

	private ExchangeService GetExchangeService(ExchangeSettings exchangeSettings, bool setCredentials, string userRole = null, string applicationRole = null, SPIdentityContext identityContext = null)
	{
		ExchangeService exchangeService = new ExchangeService(ExchangeVersion.Exchange2013);
		exchangeService.UserAgent = GetUserAgentString(exchangeSettings);
		if (!string.IsNullOrEmpty(exchangeSettings.EwsUrl))
		{
			exchangeService.Url = new Uri(exchangeSettings.EwsUrl);
		}
		exchangeService.HttpHeaders.Add(HttpRequestHeader.Authorization.ToString(), "Bearer");
		ULS.SendTraceTag(1888786u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Exchange Service Created with EWS URL <name>{0}</name>", exchangeService.Url);
		if (setCredentials)
		{
			if (identityContext != null)
			{
				SetCredentials(exchangeService, exchangeSettings, identityContext);
			}
			else
			{
				SetCredentials(exchangeService, exchangeSettings);
			}
		}
		if (!string.IsNullOrEmpty(applicationRole) || !string.IsNullOrEmpty(userRole))
		{
			exchangeService.ManagementRoles = new ManagementRoles(userRole, applicationRole);
		}
		exchangeService.ClientRequestId = ULS.CorrelationGet().ToString();
		exchangeService.ReturnClientRequestId = true;
		return exchangeService;
	}

	private static string GetRealm(SPServiceContext context, DiscoveryAction action)
	{
		if (action.PropertyBag != null && action.PropertyBag.ContainsKey(DiscoveryFederationConstants.TargetRealm))
		{
			string text = action.PropertyBag[DiscoveryFederationConstants.TargetRealm];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		return null;
	}

	private void SetCredentials(ExchangeService exchangeService, ExchangeSettings exchangeSettings)
	{
		SetCredentials(exchangeService, exchangeSettings, SPIdentityContext.Current);
	}

	private void SetCredentials(ExchangeService exchangeService, ExchangeSettings exchangeSettings, SPIdentityContext identityContext)
	{
		ULS.SendTraceTag(1679710u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "SearchServiceApplication::ExchangeAdapter::SetCredentials; Realm = {0}", exchangeSettings.Realm);
		SPOAuth2BearerCredentials credentials = SPOAuth2BearerCredentials.Create(identityContext, (string)null, exchangeSettings.Realm);
		exchangeService.Credentials = new OAuthCredentials((ICredentials)credentials);
	}

	internal void SetCredentials(ExchangeService exchangeService, SPServiceContext serviceContext, ExchangeSettings exchangeSettings)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		CodeToRunElevated val = null;
		SPServiceContextScope val2 = new SPServiceContextScope(serviceContext);
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					SetCredentials(exchangeService, exchangeSettings);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private bool RemoteCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		return true;
	}

	private DiscoverySource GetDiscoverySources(SearchableMailbox exchangeObject, Uri ewsEndPoint)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DiscoverySource val = new DiscoverySource();
		val.ContainerId = exchangeObject.ReferenceId;
		val.DisplayName = exchangeObject.DisplayName;
		val.PropertyBag[DiscoveryFederationConstants.IsMembershipGroup] = exchangeObject.IsMembershipGroup;
		val.PropertyBag[DiscoveryFederationConstants.PrimarySmtpAddress] = exchangeObject.SmtpAddress;
		val.PropertyBag[DiscoveryFederationConstants.ExternalEndPointUrl] = ewsEndPoint.AbsoluteUri;
		return val;
	}

	private static IDictionary<DiscoveryActionType, IList<DiscoveryAction>> GetBucketedDiscoveryActionsByActionType(IList<DiscoveryAction> actions)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<DiscoveryActionType, IList<DiscoveryAction>> dictionary = new Dictionary<DiscoveryActionType, IList<DiscoveryAction>>();
		foreach (DiscoveryAction action in actions)
		{
			if (!dictionary.ContainsKey(action.ActionType))
			{
				dictionary.Add(action.ActionType, new List<DiscoveryAction>());
			}
			dictionary[action.ActionType].Add(action);
		}
		return dictionary;
	}

	private static HoldAction Convert(DiscoveryActionType actionType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		return (int)actionType switch
		{
			0 => HoldAction.Create, 
			2 => HoldAction.Remove, 
			_ => HoldAction.Update, 
		};
	}

	private static DiscoveryStatus Convert(HoldStatus status)
	{
		return (DiscoveryStatus)(status switch
		{
			HoldStatus.Failed => 7, 
			HoldStatus.NotOnHold => 1, 
			HoldStatus.OnHold => 5, 
			HoldStatus.PartialHold => 6, 
			HoldStatus.Pending => 3, 
			_ => 7, 
		});
	}

	private static void GetReturnStatus(IList<DiscoveryAction> actions, out DiscoveryActionStatus[] actionStatus, out Dictionary<string, int> mailboxIdMap)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		string text = StringResourceManager.GetString((LocStringId)3356);
		actionStatus = (DiscoveryActionStatus[])(object)new DiscoveryActionStatus[actions.Count];
		mailboxIdMap = new Dictionary<string, int>();
		for (int i = 0; i < actions.Count; i++)
		{
			actionStatus[i] = DiscoveryActionStatus.FromDiscoveryAction((IDiscoveryAction)(object)actions[i], (DiscoveryStatus)7, text);
			if (!mailboxIdMap.ContainsKey(actions[i].ContainerId))
			{
				mailboxIdMap.Add(actions[i].ContainerId, i);
				continue;
			}
			throw new SPException(StringResourceManager.GetString((LocStringId)3357));
		}
	}

	private static void GetReturnStatusForGetAllStatus(IList<DiscoveryAction> actions, out DiscoveryActionStatus[] actionStatus, out Dictionary<Guid, List<Guid>> partitionIdBuckets, out Dictionary<Guid, DiscoveryAction> actionBuckets)
	{
		string text = StringResourceManager.GetString((LocStringId)3356);
		partitionIdBuckets = new Dictionary<Guid, List<Guid>>();
		actionBuckets = new Dictionary<Guid, DiscoveryAction>();
		actionStatus = (DiscoveryActionStatus[])(object)new DiscoveryActionStatus[actions.Count];
		for (int i = 0; i < actions.Count; i++)
		{
			actionStatus[i] = DiscoveryActionStatus.FromDiscoveryAction((IDiscoveryAction)(object)actions[i], (DiscoveryStatus)7, text);
			Guid partitionId = actions[i].PartitionId;
			Guid holdId = actions[i].HoldId;
			if (!partitionIdBuckets.ContainsKey(partitionId))
			{
				partitionIdBuckets[partitionId] = new List<Guid>();
				actionBuckets[partitionId] = actions[i];
			}
			if (!partitionIdBuckets[partitionId].Contains(holdId))
			{
				partitionIdBuckets[partitionId].Add(holdId);
			}
		}
	}

	private static void SetStatus(DiscoveryActionStatus[] actionStatuses, DiscoveryStatus status, string errorMessage)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		foreach (DiscoveryActionStatus val in actionStatuses)
		{
			val.Status = status;
			if (!string.IsNullOrEmpty(errorMessage))
			{
				val.ErrorMessage = errorMessage;
			}
		}
	}

	private static DataTable CreateDataTable()
	{
		DataTable dataTable = new DataTable("ExchangeResults");
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("BccRecipients", typeof(string[]));
		dataTable.Columns.Add("CcRecipients", typeof(string[]));
		dataTable.Columns.Add("CreatedTime", typeof(DateTime));
		dataTable.Columns.Add("HasAttachment", typeof(bool));
		dataTable.Columns.Add("Id", typeof(string));
		dataTable.Columns.Add("Importance", typeof(string));
		dataTable.Columns.Add("OwaLink", typeof(string));
		dataTable.Columns.Add("Preview", typeof(string));
		dataTable.Columns.Add("Read", typeof(bool));
		dataTable.Columns.Add("ReceivedTime", typeof(DateTime));
		dataTable.Columns.Add("Sender", typeof(string));
		dataTable.Columns.Add("SentTime", typeof(DateTime));
		dataTable.Columns.Add("Size", typeof(long));
		dataTable.Columns.Add("Subject", typeof(string));
		dataTable.Columns.Add("ToRecipients", typeof(string[]));
		return dataTable;
	}

	private static DataTable CreateRefinementDataTable()
	{
		DataTable dataTable = new DataTable("ExchangeRefinementResults");
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("RefinerName", typeof(string));
		dataTable.Columns.Add("RefinementName", typeof(string));
		dataTable.Columns.Add("RefinementValue", typeof(string));
		dataTable.Columns.Add("RefinementToken", typeof(string));
		dataTable.Columns.Add("RefinementCount", typeof(long));
		return dataTable;
	}

	private static MailboxQuery BuildExchangeMailboxQuery(DiscoverySearchExchangeQuery exchQuery, ExchangeService exchangeService)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		MailboxQuery mailboxQuery = null;
		if (exchQuery.SearchAllMailboxes)
		{
			if (!IsEwsMbxSrchExAttributeCompatible(exchangeService))
			{
				throw new SPException(StringResourceManager.GetString((LocStringId)3368));
			}
			mailboxQuery = BuildSearchAllMailboxesQuery(exchQuery);
		}
		else
		{
			string text = string.Empty;
			MailboxSearchScope[] array = new MailboxSearchScope[exchQuery.MailboxIds.Count];
			for (int i = 0; i < exchQuery.MailboxIds.Count; i++)
			{
				array[i] = new MailboxSearchScope(exchQuery.MailboxIds[i], MailboxSearchLocation.All);
				text = text + exchQuery.MailboxIds[i] + "; ";
			}
			mailboxQuery = new MailboxQuery(exchQuery.Query, array);
			ULS.SendTraceTag(2472018u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "ExchangeAdapter: Executing query on Exchange mailboxes {0}", text);
		}
		return mailboxQuery;
	}

	private static MailboxQuery BuildSearchAllMailboxesQuery(DiscoverySearchExchangeQuery exchQuery)
	{
		MailboxSearchScope[] array = new MailboxSearchScope[1]
		{
			new MailboxSearchScope(string.Empty, MailboxSearchLocation.All)
		};
		array[0].ExtendedAttributes.Add(new ExtendedAttribute("SearchScopeType", "AllMailboxes"));
		MailboxQuery result = new MailboxQuery(exchQuery.Query, array);
		ULS.SendTraceTag(4330754u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, "ExchangeAdapter: Executing query on All Exchange mailboxes");
		return result;
	}

	private static void LogExchangeResponseInfo(ExchangeService service)
	{
		if (service == null || service.HttpResponseHeaders == null)
		{
			return;
		}
		foreach (string key in service.HttpResponseHeaders.Keys)
		{
			ULS.SendTraceTag(1679712u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.High, $"SearchServiceApplication::ExchangeAdapter::HTTP Response Header {key} = {service.HttpResponseHeaders[key]}");
		}
	}

	internal static void LogCorrelationInfo(ExchangeServiceBase service)
	{
		if (service != null && service.HttpResponseHeaders != null)
		{
			string value = string.Empty;
			string value2 = string.Empty;
			string value3 = string.Empty;
			service.HttpResponseHeaders.TryGetValue("request-id", out value);
			service.HttpResponseHeaders.TryGetValue("client-request-id", out value3);
			service.HttpResponseHeaders.TryGetValue("x-ms-diagnostics", out value2);
			ULS.SendTraceTag(2188744u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, $"SearchServiceApplication::ExchangeAdapter::SharePoint CorrelationId:{value3}; Exchange Request Id:{value}; Diagnostic Info:{value2}");
		}
	}

	private static void LogInnerException(Exception ex)
	{
		if (ex != null && ex.InnerException != null && ex.InnerException is WebException)
		{
			LogWebException(ex.InnerException as WebException);
		}
	}

	private static void LogWebException(WebException webException)
	{
		if (webException == null)
		{
			return;
		}
		ULS.SendTraceTag(1679713u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, $"SearchServiceApplication::ExchangeAdapter::Exchange Web Exception Status {webException.Status.ToString()}");
		ULS.SendTraceTag(1679714u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, $"SearchServiceApplication::ExchangeAdapter::Exchange Web Exception Message {webException.Message}");
		WebResponse response = webException.Response;
		if (response != null)
		{
			Stream responseStream = response.GetResponseStream();
			if (responseStream != null)
			{
				StreamReader streamReader = new StreamReader(responseStream);
				string arg = streamReader.ReadToEnd();
				ULS.SendTraceTag(1679715u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, $"SearchServiceApplication::ExchangeAdapter::Exchange HTTP Response {arg}");
			}
		}
		if (response is HttpWebResponse httpWebResponse)
		{
			ULS.SendTraceTag(6625156u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, $"SearchServiceApplication::ExchangeAdapter::Exchange HTTP Response Code {httpWebResponse.StatusCode}");
		}
	}

	private static bool IsEWSLanguageCompatible(ExchangeService exchangeService)
	{
		if (exchangeService == null)
		{
			throw new ArgumentNullException("exchangeService");
		}
		if (!isEWSLanguageCompatible.HasValue)
		{
			lock (lockObj)
			{
				if (!isEWSLanguageCompatible.HasValue)
				{
					Assembly assembly = exchangeService.GetType().Assembly;
					FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(assembly.Location);
					isEWSLanguageCompatible = CompareFileVersion("15.00.0545.000", versionInfo.FileVersion) <= 0;
					isEWSLanguageCompatibleTraceString = string.Format(CultureInfo.InvariantCulture, "IsEWSLanguageCompatible: {0} (EWS client version {1})", new object[2] { isEWSLanguageCompatible, versionInfo.FileVersion });
				}
			}
		}
		ULS.SendTraceTag(2884421u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, isEWSLanguageCompatibleTraceString);
		return isEWSLanguageCompatible.Value;
	}

	private static bool IsEwsMbxSrchExAttributeCompatible(ExchangeService exchangeService)
	{
		if (exchangeService == null)
		{
			throw new ArgumentNullException("exchangeService");
		}
		if (!isEwsMbxSrchExAttributeCompatible.HasValue)
		{
			lock (mbxSrchExAttributeLockObj)
			{
				if (!isEwsMbxSrchExAttributeCompatible.HasValue)
				{
					Assembly assembly = exchangeService.GetType().Assembly;
					FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(assembly.Location);
					isEwsMbxSrchExAttributeCompatible = CompareFileVersion("15.00.0795.000", versionInfo.FileVersion) <= 0;
					isEwsMbxSrchExAttributeCompatibleTraceString = string.Format(CultureInfo.InvariantCulture, "isEWSMbxSrchExAttributeCompatibleTraceString: {0} (EWS client version {1})", new object[2] { isEwsMbxSrchExAttributeCompatible, versionInfo.FileVersion });
				}
			}
		}
		ULS.SendTraceTag(4542984u, ULSCat.msoulscat_SEARCH_Discovery, ULSTraceLevel.Medium, isEwsMbxSrchExAttributeCompatibleTraceString);
		return isEwsMbxSrchExAttributeCompatible.Value;
	}

	private static int CompareFileVersion(string versionA, string versionB)
	{
		return string.CompareOrdinal(versionA, versionB);
	}

	private static SetHoldOnMailboxesResponse SetHoldOnMailboxesWithLanguage(ExchangeService exchangeService, string[] mailboxes, DiscoveryAction firstAction)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		SetHoldOnMailboxesParameters setHoldOnMailboxesParameters = new SetHoldOnMailboxesParameters();
		setHoldOnMailboxesParameters.ActionType = Convert(firstAction.ActionType);
		setHoldOnMailboxesParameters.HoldId = firstAction.HoldId.ToString();
		setHoldOnMailboxesParameters.Query = firstAction.Query;
		setHoldOnMailboxesParameters.Mailboxes = mailboxes;
		if (firstAction.PropertyBag.ContainsKey("Locale") && int.TryParse(firstAction.PropertyBag["Locale"], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			CultureInfo cultureInfo = new CultureInfo(result);
			setHoldOnMailboxesParameters.Language = cultureInfo.Name;
		}
		return exchangeService.SetHoldOnMailboxes(setHoldOnMailboxesParameters);
	}

	private static void SetLanguageParameter(SearchMailboxesParameters parameters, string queryLanguage)
	{
		parameters.Language = queryLanguage;
	}

	public bool OpenTeamMailBox(string teamMailBoxId, string webUrl, ExchangeSettings exchangeSettings)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Action {0} on team mail box {1} linked with web {2}", new object[3] { "OpenTeamMailBox", teamMailBoxId, webUrl }));
		try
		{
			return SetTeamMailBox(teamMailBoxId, webUrl, TeamMailboxLifecycleState.Active, exchangeSettings, null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public bool CloseTeamMailBox(string teamMailBoxId, string webUrl, ExchangeSettings exchangeSettings)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Action {0} on team mail box {1} linked with web {2}", new object[3] { "CloseTeamMailBox", teamMailBoxId, webUrl }));
		try
		{
			return SetTeamMailBox(teamMailBoxId, webUrl, TeamMailboxLifecycleState.Closed, exchangeSettings, null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public bool DeleteTeamMailBox(string teamMailBoxId, string webUrl, ExchangeSettings exchangeSettings)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Action {0} on team mail box {1} linked with web {2}", new object[3] { "DeleteTeamMailBox", teamMailBoxId, webUrl }));
		try
		{
			using SPReliabilityMonitor monitor = new SPReliabilityMonitor("DeleteTeamMailBox", TaggingUtilities.ReserveTag(6308052u), TaggingUtilities.ReserveTag(6308053u), TaggingUtilities.ReserveTag(6308054u), (SPLogType)1);
			return SetTeamMailBox(teamMailBoxId, webUrl, TeamMailboxLifecycleState.PendingDelete, exchangeSettings, monitor);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static EmailAddress GetEmailAddress(string emailId)
	{
		EmailAddress emailAddress = new EmailAddress();
		emailAddress.Address = emailId;
		emailAddress.RoutingType = "SMTP";
		return emailAddress;
	}

	private bool SetTeamMailBox(string teamMailBoxId, string webUrl, TeamMailboxLifecycleState state, ExchangeSettings exchangeSettings, SPReliabilityMonitor monitor)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		bool result = true;
		ExchangeService exchangeService = null;
		try
		{
			if (string.IsNullOrEmpty(exchangeSettings.Realm))
			{
				exchangeSettings.Realm = ExchangeUtility.GetRealmFromEmail(teamMailBoxId);
			}
			exchangeService = GetExchangeService(exchangeSettings, setCredentials: false, null, "TeamMailboxLifecycleApplication");
			SPServiceContext serviceContext = GetServiceContext(Guid.Parse(exchangeSettings.SiteSubscriptionId), SPServiceApplicationUtilities.DefaultPartitionId);
			SetCredentials(exchangeService, serviceContext, exchangeSettings);
			SPServiceContextScope val = new SPServiceContextScope(serviceContext);
			try
			{
				EmailAddress emailAddress = GetEmailAddress(teamMailBoxId);
				exchangeService.Url = GetEwsUrl(teamMailBoxId, exchangeSettings);
				Uri sharePointSiteUrl = new Uri(webUrl);
				exchangeService.SetTeamMailbox(emailAddress, sharePointSiteUrl, state);
				LogCorrelationInfo(exchangeService);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			ULS.SendTraceTag(1668764u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Successfully set the state of the team mail box {0} linked with the web <name>{1}</name> to be {2}.", teamMailBoxId, webUrl, state.ToString());
			monitor?.Success();
		}
		catch (ServiceResponseException ex)
		{
			ULS.SendTraceTag(2487253u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "ExchangeAdapter::SetTeamMailBox catches a ServiceResponseException: {0}.", ex.ToString());
			if (ex.ErrorCode == ServiceError.ErrorTeamMailboxNotFound)
			{
				ULS.SendTraceTag(1668765u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Failed to set the state of the team mail box {0} linked with the web <name>{1}</name> to be {2}, because the team mail box cannot be found.", teamMailBoxId, webUrl, state.ToString());
				monitor?.ExpectedFailure(TaggingUtilities.ReserveTag(6308055u), ex);
			}
			else if (ex.ErrorCode == ServiceError.ErrorTeamMailboxUrlValidationFailed)
			{
				ULS.SendTraceTag(1668766u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Failed to set the state of the team mail box {0} linked with the web <name>{1}</name> to be {2}, because the url validation failed.", teamMailBoxId, webUrl, state.ToString());
				monitor?.ExpectedFailure(TaggingUtilities.ReserveTag(6308056u), ex);
			}
			else if (ex.ErrorCode == ServiceError.ErrorTeamMailboxNotAuthorizedOwner)
			{
				ULS.SendTraceTag(1668767u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Failed to set the state of the team mail box {0} linked with the web <name>{1}</name> to be {2}, because it is not authorized owner.", teamMailBoxId, webUrl, state.ToString());
				monitor?.ExpectedFailure(TaggingUtilities.ReserveTag(6308057u), ex);
			}
			else if (ex.ErrorCode == ServiceError.ErrorTeamMailboxFailedSendingNotifications)
			{
				ULS.SendTraceTag(1668768u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Successfully set the state of the team mail box {0} linked with the web <name>{1}</name> to be {2}, but failed to send notifications.", teamMailBoxId, webUrl, state.ToString());
				monitor?.ExpectedFailure(TaggingUtilities.ReserveTag(6308058u), ex);
			}
			else if (ex.ErrorCode == ServiceError.ErrorTeamMailboxNotLinkedToSharePoint)
			{
				ULS.SendTraceTag(1668770u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Failed to set the state of the team mail box {0} linked with the web <name>{1}</name> to be {2}, because the team mail box is not linked with any webs.", teamMailBoxId, webUrl, state.ToString());
				monitor?.ExpectedFailure(TaggingUtilities.ReserveTag(6308059u), ex);
			}
			else
			{
				ULS.SendExceptionTag(1668771u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ex, "Failed to set the state of the team mail box {0} linked with the web <name>{1}</name> to be {2}, because an unknown exception is thrown.", teamMailBoxId, webUrl, state.ToString());
				result = false;
				monitor?.UnexpectedFailure(ex);
			}
			LogInnerException(ex);
			LogExchangeResponseInfo(exchangeService);
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(1668800u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ex2, "Failed to set the state of the team mail box {0} linked with the web {1} to be {2}, because an unknown exception is thrown.", teamMailBoxId, webUrl, state.ToString());
			result = false;
			LogInnerException(ex2);
			LogExchangeResponseInfo(exchangeService);
			monitor?.UnexpectedFailure(ex2);
		}
		return result;
	}

	private static EmailMessage CreateEmailMessageFromMailMessage(ExchangeService exchangeService, MailMessage message, ExchangeSettings exchangeSettings, bool useMailboxAsFrom)
	{
		EmailMessage emailMessage = new EmailMessage(exchangeService);
		if (useMailboxAsFrom)
		{
			string userEmail = exchangeSettings.UserEmail;
			ULS.SendTraceTag(7635418u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "useMailboxAsFrom is true; MailMessage.From is being set to <name>{0}</name>.", userEmail);
			emailMessage.From = new EmailAddress(message.From.DisplayName, userEmail);
		}
		else if (message.From != null)
		{
			emailMessage.From = new EmailAddress(message.From.DisplayName, message.From.Address);
		}
		foreach (MailAddress replyTo in message.ReplyToList)
		{
			emailMessage.ReplyTo.Add(new EmailAddress(replyTo.DisplayName, replyTo.Address));
		}
		foreach (MailAddress item in message.To)
		{
			emailMessage.ToRecipients.Add(new EmailAddress(item.DisplayName, item.Address));
		}
		foreach (MailAddress item2 in message.CC)
		{
			emailMessage.CcRecipients.Add(new EmailAddress(item2.DisplayName, item2.Address));
		}
		foreach (MailAddress item3 in message.Bcc)
		{
			emailMessage.BccRecipients.Add(new EmailAddress(item3.DisplayName, item3.Address));
		}
		switch (message.Priority)
		{
		case MailPriority.High:
			emailMessage.Importance = Importance.High;
			break;
		case MailPriority.Low:
			emailMessage.Importance = Importance.Low;
			break;
		default:
			emailMessage.Importance = Importance.Normal;
			break;
		}
		if (!string.IsNullOrEmpty(message.Subject))
		{
			emailMessage.Subject = message.Subject;
		}
		else
		{
			ULS.SendTraceTag(6137546u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "Email message has no subject.");
		}
		foreach (string key in message.Headers.Keys)
		{
			string text2 = message.Headers.Get(key);
			if (text2 != null)
			{
				AddEmailMessageHeader(emailMessage, key, text2);
			}
		}
		ProcessMessageBody(emailMessage, message);
		foreach (System.Net.Mail.Attachment attachment in message.Attachments)
		{
			AddFileAttachment(emailMessage, attachment);
		}
		if (useMailboxAsFrom)
		{
			AddEmailMessageHeader(emailMessage, "X-Auto-Response-Suppress", "All");
			AddEmailMessageHeader(emailMessage, "Auto-Submitted", "auto-generated");
		}
		return emailMessage;
	}

	private static void AddEmailMessageHeader(EmailMessage emailMessage, string headerName, string headerValue)
	{
		ExtendedPropertyDefinition extendedPropertyDefinition = new ExtendedPropertyDefinition(DefaultExtendedPropertySet.InternetHeaders, headerName, MapiPropertyType.String);
		emailMessage.SetExtendedProperty(extendedPropertyDefinition, headerValue);
	}

	private static FileAttachment AddFileAttachment(EmailMessage emailMessage, AttachmentBase attachmentDefinition)
	{
		FileAttachment fileAttachment = null;
		Stream contentStream = attachmentDefinition.ContentStream;
		string text = ((contentStream != null) ? contentStream.GetType().ToString() : string.Empty);
		bool flag = contentStream?.CanRead ?? false;
		string text2 = ((attachmentDefinition.ContentType != null) ? attachmentDefinition.ContentType.ToString() : string.Empty);
		string text3 = ((attachmentDefinition.ContentId != null) ? attachmentDefinition.ContentId.ToString() : string.Empty);
		ULS.SendTraceTag(7723081u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "File attachment definition: content stream = [{0}]; stream can read = [{1}]; content type = [{2}]; contentId = [{3}].", text, flag, text2, text3);
		if (contentStream == null || attachmentDefinition.ContentType == null || !flag)
		{
			ULS.SendTraceTag(6137547u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "File attachment definition is invalid - content stream [streamType = {0}] or content type [{1}] is null or the stream cannot be read [streamCanRead = {2}].", text, text2, flag);
		}
		else
		{
			string text4 = null;
			if (attachmentDefinition is System.Net.Mail.Attachment attachment)
			{
				text4 = attachment.Name;
			}
			if (text4 == null)
			{
				text4 = text3;
			}
			if (text4 == null)
			{
				text4 = attachmentDefinition.ContentType.Name;
			}
			Stream stream = contentStream;
			int num = (int)contentStream.Length;
			byte[] buffer = new byte[num];
			contentStream.Read(buffer, 0, num);
			stream = new MemoryStream(buffer);
			fileAttachment = emailMessage.Attachments.AddFileAttachment(text4, stream);
			fileAttachment.ContentType = attachmentDefinition.ContentType.MediaType;
			if (attachmentDefinition.ContentId != null)
			{
				fileAttachment.ContentId = attachmentDefinition.ContentId;
			}
		}
		return fileAttachment;
	}

	private static void ProcessMessageBody(EmailMessage emailMessage, MailMessage message)
	{
		bool flag = false;
		foreach (AlternateView alternateView in message.AlternateViews)
		{
			string text = null;
			ContentType contentType = alternateView.ContentType;
			if (contentType != null && string.Equals(contentType.MediaType, "text/html", StringComparison.InvariantCultureIgnoreCase))
			{
				Stream contentStream = alternateView.ContentStream;
				if (contentStream != null && contentStream.CanSeek)
				{
					byte[] array = new byte[contentStream.Length];
					contentStream.Seek(0L, SeekOrigin.Begin);
					contentStream.Read(array, 0, array.Length);
					contentStream.Seek(0L, SeekOrigin.Begin);
					try
					{
						Encoding encoding = Encoding.GetEncoding(contentType.CharSet);
						if (encoding != null)
						{
							text = encoding.GetString(array);
						}
					}
					catch (ArgumentException ex)
					{
						ULS.SendExceptionTag(6137548u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ex, "Caught an ArgumentException while attempting to read the message body from an alternate view.");
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			flag = true;
			emailMessage.Body = new MessageBody(BodyType.HTML, text);
			foreach (LinkedResource linkedResource in alternateView.LinkedResources)
			{
				FileAttachment fileAttachment = AddFileAttachment(emailMessage, linkedResource);
				if (fileAttachment != null)
				{
					fileAttachment.ContentId = linkedResource.ContentId;
					fileAttachment.IsInline = true;
				}
			}
			break;
		}
		if (!flag && !string.IsNullOrEmpty(message.Body))
		{
			if (message.IsBodyHtml)
			{
				emailMessage.Body = new MessageBody(BodyType.HTML, message.Body);
			}
			else
			{
				emailMessage.Body = new MessageBody(BodyType.Text, message.Body);
			}
		}
	}
}
