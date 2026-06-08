using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.AzureSearchService;
using Microsoft.Office.Server.Search.Feeding;
using Microsoft.Office.Server.Search.Monitoring;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CrawlLog
{
	internal enum DocumentStatus
	{
		Success,
		Warning,
		Error,
		Delete,
		TopLevelError
	}

	internal enum ErrorLevel
	{
		Success,
		Warning,
		Error
	}

	internal enum LogLevel
	{
		Low,
		Medium,
		High,
		Important
	}

	internal static class Strings
	{
		public static readonly string ContentSourceName = "ContentSourceName";

		public static readonly string ContentSourceID = "ContentSourceID";

		public static readonly string ContentSourceLink = "ContentSourceLink";

		public static readonly string Successes = "Successes";

		public static readonly string SuccessesAsString = "SuccessesAsString";

		public static readonly string SuccessesLink = "SuccessesLink";

		public static readonly string Warnings = "Warnings";

		public static readonly string WarningsAsString = "WarningsAsString";

		public static readonly string WarningsLink = "WarningsLink";

		public static readonly string Errors = "Errors";

		public static readonly string ErrorsAsString = "ErrorsAsString";

		public static readonly string ErrorsLink = "ErrorsLink";

		public static readonly string TopLevelErrors = "TopLevelErrors";

		public static readonly string TopLevelErrorsAsString = "TopLevelErrorsAsString";

		public static readonly string TopLevelErrorsLink = "TopLevelErrorsLink";

		public static readonly string ImportantRecurringErrors = "ImportantRecurringErrors";

		public static readonly string TopLevelRecurringErrors = "TopLevelRecurringErrors";

		public static readonly string TopLevelTotalCount = "TopLevelTotalCount";

		public static readonly string ImportantLevelTotalCount = "ImportantLevelTotalCount";

		public static readonly string Deletes = "Deletes";

		public static readonly string DeletesAsString = "DeletesAsString";

		public static readonly string DeletesLink = "DeletesLink";

		public static readonly string Total = "Total";

		public static readonly string TotalAsString = "TotalAsString";

		public static readonly string StartTime = "StartTime";

		public static readonly string EndTime = "EndTime";

		public static readonly string RetryCount = "RetryCount";

		public static readonly string TargetIncrementalCrawlDuration = "TargetIncrementalCrawlDuration";

		public static readonly string TargetIncrementalCrawlDurationAsString = "TargetIncrementalCrawlDurationAsString";

		public static readonly string TargetIncrementalCrawlDurationLink = "TargetIncrementalCrawlDurationLink";

		public static readonly string LastCrawlDuration = "LastCrawlDuration";

		public static readonly string LastCrawlDurationAsString = "LastCrawlDurationAsString";

		public static readonly string AverageCrawlLast24Hours = "AverageCrawlLast24Hours";

		public static readonly string AverageCrawlLast7Days = "AverageCrawlLast7Days";

		public static readonly string AverageCrawlLast30Days = "AverageCrawlLast30Days";

		public static readonly string AverageCrawlLast24HoursAsString = "AverageCrawlLast24HoursAsString";

		public static readonly string AverageCrawlLast7DaysAsString = "AverageCrawlLast7DaysAsString";

		public static readonly string AverageCrawlLast30DaysAsString = "AverageCrawlLast30DaysAsString";

		public static readonly string HostName = "HostName";

		public static readonly string HostNameLink = "HostNameLink";

		public static readonly string CrawlStartTime = "CrawlStartTime";

		public static readonly string CrawlStartTimeAsString = "CrawlStartTimeAsString";

		public static readonly string CrawlEndTime = "CrawlEndTime";

		public static readonly string CrawlEndTimeAsString = "CrawlEndTimeAsString";

		public static readonly string CrawlDuration = "CrawlDuration";

		public static readonly string CrawlDurationAsString = "CrawlDurationAsString";

		public static readonly string CrawlType = "CrawlType";

		public static readonly string CrawlTypeAsString = "CrawlTypeAsString";

		public static readonly string SecurityUpdates = "SecurityUpdates";

		public static readonly string SecurityUpdatesAsString = "SecurityUpdatesAsString";

		public static readonly string SecurityErrors = "SecurityErrors";

		public static readonly string SecurityErrorsAsString = "SecurityErrorsAsString";

		public static readonly string NotModified = "NotModified";

		public static readonly string NotModifiedAsString = "NotModifiedAsString";

		public static readonly string AverageRepositoryTime = "AverageRepositoryTime";

		public static readonly string AverageRepositoryTimeAsString = "AverageRepositoryTimeAsString";

		public static readonly string AverageRepositoryTimeLink = "AverageRepositoryTimeLink";

		public static readonly string AverageCrawlRate = "AverageCrawlRate";

		public static readonly string AverageCrawlRateAsString = "AverageCrawlRateAsString";

		public static readonly string AverageCrawlRateLink = "AverageCrawlRateLink";

		public static readonly string RefreshOnly = "RefreshOnly";

		public static readonly string RefreshModified = "RefreshModified";

		public static readonly string CrawlID = "CrawlID";

		public static readonly string ErrorCount = "ErrorCount";

		public static readonly string ErrorCountAsString = "ErrorCountAsString";

		public static readonly string ErrorCountLink = "ErrorCountLink";

		public static readonly string ErrorMessage = "ErrorMessage";

		public static readonly string CrawlDBName = "CrawlDBName";

		public static readonly string DocumentCount = "DocumentCount";

		public static readonly string GetCrawledUrlsReturnTableName = "CrawlLog";

		public static readonly string URLID = "URLID";

		public static readonly string FullUrl = "FullUrl";

		public static readonly string HostID = "HostID";

		public static readonly string TimeStamp = "TimeStamp";

		public static readonly string TimeStampUtc = "TimeStampUtc";

		public static readonly string ErrorID = "ErrorID";

		public static readonly string IsDeleted = "IsDeleted";

		public static readonly string ErrorLevel = "ErrorLevel";

		public static readonly string DeleteReason = "DeleteReason";

		public static readonly string ExclusionReason = "ExclusionReason";

		public static readonly string LogLevel = "LogLevel";

		public static readonly string ErrorDesc = "ErrorDesc";

		public static readonly string StatusMessage = "StatusMessage";

		public static readonly string dateTimeFormat = "yyyy-MM-dd HH:mm:ss.fff";

		public static readonly string timeSpanFormat = "dd HH:mm";

		public static readonly string Format_ColumnNumber = "{0:N0}";

		public static readonly string Format_ColumnNumberWithOneDecimal = "{0:0.#}";

		public static readonly string SortOrder_Ascending = "ASC";

		public static readonly string SortOrder_Descending = "DESC";
	}

	private class DocumentStatsGroup
	{
		public readonly int ID;

		public int SuccessCount;

		public int WarningCount;

		public int ErrorCount;

		public int DeleteCount;

		public int TopLevelErrorCount;

		public int TotalCount => SuccessCount + WarningCount + ErrorCount + DeleteCount;

		public DocumentStatsGroup(int id)
		{
			ID = id;
		}
	}

	private class ErrorIDGroup
	{
		public readonly int ErrorID;

		public int Count;

		public ErrorIDGroup(int errorID)
		{
			ErrorID = errorID;
		}
	}

	private class Partition
	{
		public int PartitionID;

		public Guid CrawlStoreID;
	}

	private class MasterPartition
	{
		public int ID;

		public string Name;

		public int Partitions;

		public int HostID;
	}

	private const byte ACCESSURL_ENDWITH_SLASH = 1;

	private static readonly string FlowRegistryKeyName = "FastConnector:collection";

	private static readonly string ContentDistributorRegistryKeyName = "FastConnector:ContentDistributor";

	private static readonly int DefaultNumberOfCSSFeeders = 1;

	private static readonly int DefaultNumberOfCSSFeedersPerCPU = 1;

	private static readonly int SearchResultRemovalCallbackPollSleepTimeInMillis = 100;

	private static readonly int DefaultSearchResultRemovalCallbackTimeoutInSeconds = 1200;

	private static readonly string SearchResultRemovalCallbackTimeoutInSecondsPropertyName = "SearchResultRemovalCallbackTimeoutInSeconds";

	private static readonly string PortalURLKeyName = "CertServerURL";

	private static readonly string HybridTenantIDKeyName = "HybridTenantID";

	private static readonly string AuthRealmKeyName = "AuthRealm";

	private static readonly string SPOServiceTenantKeyName = "SPOServiceTenantID";

	private static readonly string PushServiceLocationKeyName = "PushServiceLocation";

	private static readonly string ContentFarmIdKeyName = "SearchContentService_ContentFarmId";

	private static readonly string TestIdKeyName = "SearchContentService_TestId";

	internal static readonly int MaxNumberOfCrawlsToLoad = 1000;

	private static readonly int Last24Hours = 1;

	private static readonly int Last7Days = 7;

	private static readonly int Last30Days = 30;

	private static readonly int MinutesInDay = 1440;

	private static readonly int DaysInWeek = 7;

	private static readonly int MaxSubpartitions = 8;

	private SearchServiceApplication ssa;

	private Guid? tenantID;

	private int? searchResultRemovalCallbackTimeoutInSeconds;

	private IDictionary<int, Guid> cachedPartitionsMap;

	private static Version s_DefaultVersion = new Version("0.0.0.0");

	public int SearchResultRemovalTimeoutInSeconds
	{
		get
		{
			int result = DefaultSearchResultRemovalCallbackTimeoutInSeconds;
			if (searchResultRemovalCallbackTimeoutInSeconds.HasValue)
			{
				result = searchResultRemovalCallbackTimeoutInSeconds.Value;
			}
			return result;
		}
	}

	public SPTimeZone TimeZone { get; set; }

	public CrawlLog(SearchServiceApplication ssa)
		: this(ssa, null)
	{
	}

	public CrawlLog(SearchServiceApplication ssa, Guid? tenantID)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		this.ssa = ((SPPersistedObject)ssa).Clone() as SearchServiceApplication;
		if ((SPPersistedObject)(object)this.ssa == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.CrawlLog_NullClonedSsa_ExceptionMessage));
		}
		SearchObjectAccessChecker.CheckParentFarmRights(this.ssa, SearchObjectLevel.Ssa, SearchObjectRight.Read, throwException: true);
		this.tenantID = tenantID;
		if (SPContext.Current != null)
		{
			TimeZone = SPContext.Current.RegionalSettings.TimeZone;
		}
		searchResultRemovalCallbackTimeoutInSeconds = null;
	}

	public void Refresh()
	{
		ssa = ((SPPersistedObject)ssa).Clone() as SearchServiceApplication;
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.CrawlLog_NullClonedSsa_ExceptionMessage));
		}
	}

	public DataTable GetCrawlStatisticsByContentSource()
	{
		if (tenantID.HasValue)
		{
			ULS.SendTraceTag(4253140u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawlStatisticsByContentSource()  This method does not work with a tenantized crawl log.  This crawl log instance is tenantized for tenant ID {0}.");
			return new DataTable();
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn(Strings.ContentSourceName, typeof(string)));
		dataTable.Columns.Add(new DataColumn(Strings.ContentSourceID, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.TargetIncrementalCrawlDuration, typeof(TimeSpan)));
		dataTable.Columns.Add(new DataColumn(Strings.LastCrawlDuration, typeof(TimeSpan)));
		dataTable.Columns.Add(new DataColumn(Strings.AverageCrawlLast24Hours, typeof(TimeSpan)));
		dataTable.Columns.Add(new DataColumn(Strings.AverageCrawlLast7Days, typeof(TimeSpan)));
		dataTable.Columns.Add(new DataColumn(Strings.AverageCrawlLast30Days, typeof(TimeSpan)));
		dataTable.Columns.Add(new DataColumn(Strings.Successes, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.Warnings, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.Errors, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.Deletes, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.TopLevelErrors, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.ImportantRecurringErrors, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.TopLevelRecurringErrors, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.TopLevelTotalCount, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.ImportantLevelTotalCount, typeof(int)));
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			return dataTable;
		}
		Content content = new Content(ssa);
		ContentSourceCollection contentSources = content.ContentSources;
		if (contentSources.Count < 1)
		{
			return dataTable;
		}
		Dictionary<int, TimeSpan> averageCrawlDurations = GetAverageCrawlDurations(Last24Hours);
		Dictionary<int, TimeSpan> averageCrawlDurations2 = GetAverageCrawlDurations(Last7Days);
		Dictionary<int, TimeSpan> averageCrawlDurations3 = GetAverageCrawlDurations(Last30Days);
		Dictionary<int, TimeSpan> lastCrawlDurations = GetLastCrawlDurations();
		foreach (ContentSource item in contentSources)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow[Strings.ContentSourceName] = item.Name;
			dataRow[Strings.ContentSourceID] = item.Id;
			dataRow[Strings.TargetIncrementalCrawlDuration] = TimeSpan.MinValue;
			if (item.IncrementalCrawlSchedule != null)
			{
				dataRow[Strings.TargetIncrementalCrawlDuration] = GetTargetCrawlDuration(item.IncrementalCrawlSchedule);
			}
			dataRow[Strings.LastCrawlDuration] = TimeSpan.MinValue;
			if (lastCrawlDurations.ContainsKey(item.Id))
			{
				dataRow[Strings.LastCrawlDuration] = lastCrawlDurations[item.Id];
			}
			dataRow[Strings.AverageCrawlLast24Hours] = TimeSpan.MinValue;
			if (averageCrawlDurations.ContainsKey(item.Id))
			{
				dataRow[Strings.AverageCrawlLast24Hours] = averageCrawlDurations[item.Id];
			}
			dataRow[Strings.AverageCrawlLast7Days] = TimeSpan.MinValue;
			if (averageCrawlDurations2.ContainsKey(item.Id))
			{
				dataRow[Strings.AverageCrawlLast7Days] = averageCrawlDurations2[item.Id];
			}
			dataRow[Strings.AverageCrawlLast30Days] = TimeSpan.MinValue;
			if (averageCrawlDurations3.ContainsKey(item.Id))
			{
				dataRow[Strings.AverageCrawlLast30Days] = averageCrawlDurations3[item.Id];
			}
			dataRow[Strings.Successes] = item.SuccessCount;
			dataRow[Strings.Warnings] = item.WarningCount;
			dataRow[Strings.Errors] = item.ErrorCount;
			dataRow[Strings.Deletes] = item.DeleteCount;
			dataRow[Strings.TopLevelErrors] = item.LevelHighErrorCount;
			dataRow[Strings.ImportantRecurringErrors] = item.LevelImportantRecurringErrorCount;
			dataRow[Strings.TopLevelRecurringErrors] = item.LevelHighRecurringErrorCount;
			dataRow[Strings.TopLevelTotalCount] = item.LevelHighTotalCount;
			dataRow[Strings.ImportantLevelTotalCount] = item.LevelImportantTotalCount;
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	public DataTable GetCrawlStatisticsByHost(string hostNamePrefix)
	{
		if (tenantID.HasValue)
		{
			ULS.SendTraceTag(4253141u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawlStatisticsByHost(string)  This method does not work with a tenantized crawl log.  This crawl log instance is tenantized for tenant ID {0}.");
			return new DataTable();
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn(Strings.HostID, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.HostName, typeof(string)));
		dataTable.Columns.Add(new DataColumn(Strings.Successes, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.Warnings, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.Errors, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.TopLevelErrors, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.Deletes, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.Total, typeof(int)));
		Dictionary<int, string> hostsByPrefix = GetHostsByPrefix(hostNamePrefix);
		if (hostsByPrefix.Count == 0)
		{
			return dataTable;
		}
		string cmdText = "proc_MSS_GetHostStatistics";
		if (!string.IsNullOrEmpty(hostNamePrefix))
		{
			cmdText = "proc_MSS_GetHostStatisticsByID";
		}
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		if (!string.IsNullOrEmpty(hostNamePrefix))
		{
			string value = string.Join(",", hostsByPrefix.Keys.ToArray());
			sqlCommand.Parameters.Add(new SqlParameter("@HostIDList", value));
		}
		DataTable dataTable2 = ExecuteReaderOnAllCrawlStores(sqlCommand);
		Dictionary<int, DocumentStatsGroup> dictionary = new Dictionary<int, DocumentStatsGroup>();
		foreach (DataRow row in dataTable2.Rows)
		{
			int num = (int)row["HostID"];
			if (!dictionary.ContainsKey(num))
			{
				dictionary.Add(num, new DocumentStatsGroup(num));
			}
			dictionary[num].SuccessCount += (int)row["SuccessCount"];
			dictionary[num].WarningCount += (int)row["WarningCount"];
			dictionary[num].ErrorCount += (int)row["ErrorCount"];
			dictionary[num].TopLevelErrorCount += (int)row["LevelHighErrorCount"];
			dictionary[num].DeleteCount += (int)row["DeleteCount"];
		}
		foreach (DocumentStatsGroup value2 in dictionary.Values)
		{
			if (hostsByPrefix.ContainsKey(value2.ID))
			{
				DataRow dataRow2 = dataTable.NewRow();
				string text = hostsByPrefix[value2.ID];
				dataRow2[Strings.HostID] = value2.ID;
				dataRow2[Strings.HostName] = SPHttpUtility.HtmlEncode(text);
				dataRow2[Strings.Successes] = value2.SuccessCount;
				dataRow2[Strings.Errors] = value2.ErrorCount;
				dataRow2[Strings.Warnings] = value2.WarningCount;
				dataRow2[Strings.Deletes] = value2.DeleteCount;
				dataRow2[Strings.TopLevelErrors] = value2.TopLevelErrorCount;
				dataRow2[Strings.Total] = value2.TotalCount;
				dataTable.Rows.Add(dataRow2);
			}
		}
		return dataTable;
	}

	internal static DataTable CreateCrawlHistoryDataTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn(Strings.ContentSourceID, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.ContentSourceName, typeof(string)));
		DataColumn dataColumn = new DataColumn(Strings.CrawlStartTime, typeof(DateTime));
		dataColumn.DateTimeMode = DataSetDateTime.Utc;
		dataTable.Columns.Add(dataColumn);
		DataColumn dataColumn2 = new DataColumn(Strings.CrawlEndTime, typeof(DateTime));
		dataColumn2.DateTimeMode = DataSetDateTime.Utc;
		dataTable.Columns.Add(dataColumn2);
		dataTable.Columns.Add(new DataColumn(Strings.CrawlDuration, typeof(TimeSpan)));
		dataTable.Columns.Add(new DataColumn(Strings.CrawlType, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.Successes, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.Warnings, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.Errors, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.TopLevelErrors, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.Deletes, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.NotModified, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.SecurityUpdates, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.SecurityErrors, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.AverageRepositoryTime, typeof(double)));
		dataTable.Columns.Add(new DataColumn(Strings.AverageCrawlRate, typeof(double)));
		dataTable.Columns.Add(new DataColumn(Strings.RefreshOnly, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.RefreshModified, typeof(int)));
		return dataTable;
	}

	public DataTable GetCrawlHistory(int numberOfCrawls, int contentSourceID)
	{
		if (tenantID.HasValue)
		{
			ULS.SendTraceTag(4253143u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawlHistory(int, int)  This method does not work with a tenantized crawl log.  This crawl log instance is tenantized for tenant ID {0}.");
			return new DataTable();
		}
		TraceDiagnosticsProvider traceDiagnosticsProvider = new TraceDiagnosticsProvider();
		DataAccess.ProvisionGetCrawlRatePerContentSource((ILoggingProvider)(object)traceDiagnosticsProvider);
		DataTable dataTable = CreateCrawlHistoryDataTable();
		Content content = new Content(ssa);
		if (content.ContentSources.Count < 1)
		{
			return dataTable;
		}
		SortedList<int, string> sortedList = new SortedList<int, string>();
		foreach (ContentSource contentSource in content.ContentSources)
		{
			sortedList.Add(contentSource.Id, contentSource.Name);
		}
		string cmdText = "proc_MSS_GetCrawlStatistics";
		if (contentSourceID >= 0)
		{
			cmdText = "proc_MSS_GetCrawlStatisticsByContentSource";
		}
		DataTable dataTable2 = new DataTable();
		dataTable2.Locale = CultureInfo.InvariantCulture;
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@Count", numberOfCrawls));
			if (contentSourceID >= 0)
			{
				sqlCommand.Parameters.Add(new SqlParameter("@ContentSourceID", contentSourceID));
			}
			SqlSession sqlSession = ssa.SearchAdminDatabase.SqlSession;
			using (DataReaderAdapter dataReaderAdapter = new DataReaderAdapter())
			{
				using SqlDataReader dataReader = sqlSession.ExecuteReader(sqlCommand);
				dataReaderAdapter.FillFromReader(dataTable2, dataReader);
			}
			ULS.SendTraceTag(4253144u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "", sqlCommand.CommandText);
		}
		foreach (DataRow row in dataTable2.Rows)
		{
			int num = (int)row[Strings.ContentSourceID];
			if (num < 0 || !sortedList.ContainsKey(num) || DBNull.Value == row[Strings.CrawlStartTime])
			{
				continue;
			}
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2[Strings.ContentSourceID] = num;
			dataRow2[Strings.ContentSourceName] = SPHttpUtility.HtmlEncode(sortedList[num]);
			DateTime dateTime = (DateTime)row[Strings.CrawlStartTime];
			DateTime dateTime2 = DateTime.MaxValue;
			TimeSpan minValue = TimeSpan.MinValue;
			if (row[Strings.CrawlEndTime] != DBNull.Value)
			{
				dateTime2 = (DateTime)row[Strings.CrawlEndTime];
			}
			if (dateTime2 < DateTime.UtcNow)
			{
				minValue = dateTime2 - dateTime;
			}
			else
			{
				dateTime2 = DateTime.MaxValue;
				minValue = DateTime.UtcNow - dateTime;
			}
			dataRow2[Strings.CrawlStartTime] = dateTime;
			dataRow2[Strings.CrawlEndTime] = dateTime2;
			dataRow2[Strings.CrawlDuration] = minValue;
			dataRow2[Strings.CrawlType] = (int)row[Strings.CrawlType];
			dataRow2[Strings.Successes] = row[Strings.Successes];
			dataRow2[Strings.Warnings] = row[Strings.Warnings];
			dataRow2[Strings.Errors] = row[Strings.Errors];
			dataRow2[Strings.TopLevelErrors] = row[Strings.TopLevelErrors];
			dataRow2[Strings.Deletes] = row[Strings.Deletes];
			dataRow2[Strings.NotModified] = row[Strings.NotModified];
			dataRow2[Strings.SecurityUpdates] = row[Strings.SecurityUpdates];
			dataRow2[Strings.SecurityErrors] = row[Strings.SecurityErrors];
			dataRow2[Strings.RefreshOnly] = row[Strings.RefreshOnly];
			dataRow2[Strings.RefreshModified] = row[Strings.RefreshModified];
			double num2 = (double)((long)row[Strings.Successes] + (int)row[Strings.Warnings] + (int)row[Strings.RetryCount] + (int)row[Strings.SecurityUpdates] / 10) / minValue.TotalSeconds;
			dataRow2[Strings.AverageCrawlRate] = num2;
			if (minValue.TotalMinutes > 0.0)
			{
				List<SqlParameter> list = new List<SqlParameter>();
				SqlParameter sqlParameter = new SqlParameter("@CrawlID", SqlDbType.Int);
				sqlParameter.Value = row[Strings.CrawlID];
				list.Add(sqlParameter);
				SqlParameter sqlParameter2 = new SqlParameter("@CrawlDurationInMinutes", SqlDbType.Int);
				sqlParameter2.Value = minValue.TotalMinutes;
				list.Add(sqlParameter2);
				SqlParameter sqlParameter3 = new SqlParameter("@ContentSourceID", SqlDbType.Int);
				sqlParameter3.Value = row[Strings.ContentSourceID];
				list.Add(sqlParameter3);
				SqlParameter sqlParameter4 = new SqlParameter("@StartTime", SqlDbType.DateTime);
				sqlParameter4.Value = dateTime;
				list.Add(sqlParameter4);
				SqlParameter sqlParameter5 = new SqlParameter("@EndTime", SqlDbType.DateTime);
				if (dateTime2 != DateTime.MaxValue)
				{
					sqlParameter5.Value = dateTime2;
				}
				else
				{
					sqlParameter5.Value = DateTime.UtcNow;
				}
				list.Add(sqlParameter5);
				DataTable dataTable3 = new DataTable();
				dataTable3 = DataAccess.ExecuteReportSproc((ILoggingProvider)(object)traceDiagnosticsProvider, "Search_GetRepositoryTimePerCrawl", list);
				if (dataTable3.Rows.Count == 1)
				{
					DataRow dataRow3 = dataTable3.Rows[0];
					dataRow2[Strings.AverageRepositoryTime] = dataRow3[Strings.AverageRepositoryTime];
				}
			}
			else
			{
				dataRow2[Strings.AverageRepositoryTime] = 0.0;
				dataRow2[Strings.AverageCrawlRate] = 0.0;
			}
			dataTable.Rows.Add(dataRow2);
		}
		return dataTable;
	}

	public DataTable GetCrawlErrors(int contentSourceID, int hostID)
	{
		if (tenantID.HasValue)
		{
			ULS.SendTraceTag(4253145u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawlErrors(int, int)  This method does not work with a tenantized crawl log.  This crawl log instance is tenantized for tenant ID {0}.");
			return new DataTable();
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn(Strings.ErrorID, typeof(int)));
		dataTable.Columns.Add(new DataColumn(Strings.ErrorMessage, typeof(string)));
		dataTable.Columns.Add(new DataColumn(Strings.ErrorCount, typeof(int)));
		string cmdText = "proc_MSS_GetCrawlErrorCounts";
		DataTable dataTable2 = new DataTable();
		dataTable2.Locale = CultureInfo.InvariantCulture;
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandTimeout = 0;
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@HostID", hostID));
		sqlCommand.Parameters.Add(new SqlParameter("@ContentSourceID", contentSourceID));
		dataTable2 = ExecuteReaderOnAllCrawlStores(sqlCommand);
		Dictionary<int, ErrorIDGroup> dictionary = new Dictionary<int, ErrorIDGroup>();
		foreach (DataRow row in dataTable2.Rows)
		{
			int num = (int)row["ErrorId"];
			if (!dictionary.ContainsKey(num))
			{
				dictionary.Add(num, new ErrorIDGroup(num));
			}
			dictionary[num].Count += (int)row["ErrorCount"];
		}
		IDictionary<int, ErrorInfo> allKnownErrors = GetAllKnownErrors();
		foreach (ErrorIDGroup value2 in dictionary.Values)
		{
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2[Strings.ErrorID] = value2.ErrorID;
			dataRow2[Strings.ErrorCount] = value2.Count;
			string value = string.Empty;
			if (allKnownErrors.ContainsKey(value2.ErrorID))
			{
				value = allKnownErrors[value2.ErrorID].Message;
			}
			if (string.IsNullOrEmpty(value))
			{
				value = value2.ErrorID.ToString(CultureInfo.InvariantCulture);
			}
			dataRow2[Strings.ErrorMessage] = value;
			dataTable.Rows.Add(dataRow2);
		}
		return dataTable;
	}

	public Dictionary<Guid, CrawlDatabaseInfo> GetCrawlDatabaseInfo()
	{
		if (tenantID.HasValue)
		{
			ULS.SendTraceTag(4253146u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawlDatabaseInfo()  This method does not work with a tenantized crawl log.  This crawl log instance is tenantized for tenant ID {0}.");
			return new Dictionary<Guid, CrawlDatabaseInfo>();
		}
		Dictionary<Guid, CrawlDatabaseInfo> dictionary = new Dictionary<Guid, CrawlDatabaseInfo>();
		foreach (CrawlStore item in (IEnumerable<CrawlStore>)ssa.CrawlStores)
		{
			CrawlDatabaseInfo value = new CrawlDatabaseInfo(item.Id, item.Name);
			dictionary.Add(item.Id, value);
		}
		IDictionary<int, Guid> partitionIDToCrawlStoreMap = GetPartitionIDToCrawlStoreMap();
		IDictionary<int, MasterPartition> masterPartitions = GetMasterPartitions();
		IDictionary<int, string> hosts = GetHosts();
		string cmdText = "proc_MSS_GetPartitions";
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandTimeout = 0;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			DataTable dataTable = ExecuteReaderOnAllCrawlStores(sqlCommand);
			foreach (DataRow row in dataTable.Rows)
			{
				int num = (int)row["PartitionID"];
				int num2 = num >> MaxSubpartitions;
				if (!masterPartitions.ContainsKey(num2))
				{
					ULS.SendTraceTag(4253148u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlLog.GetCrawlDBStatistics : Did not find master partition for partition ID {0} calculated master ID {1}", num, num2);
					continue;
				}
				MasterPartition masterPartition = masterPartitions[num2];
				string name = masterPartition.Name;
				if (!hosts.ContainsKey(masterPartition.HostID))
				{
					ULS.SendTraceTag(4253150u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlLog.GetCrawlDBStatistics : Did not find host for host ID {0} from master partition ID:{1} Name:{2}", masterPartition.HostID, masterPartition.ID, masterPartition.Name);
					continue;
				}
				string hostName = hosts[masterPartition.HostID];
				if (!partitionIDToCrawlStoreMap.ContainsKey(num))
				{
					int num3 = num - num % 256;
					num = num3;
					ULS.SendTraceTag(4253151u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawlDBStatistics : Did not find crawl store for partition ID {0}.  This means a partition split failed.  Counting this partitoin as part of the original partition with ID {1}", num, num3);
				}
				Guid guid = partitionIDToCrawlStoreMap[num];
				if (!dictionary.ContainsKey(guid))
				{
					ULS.SendTraceTag(4253153u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlLog.GetCrawlDBStatistics : Did not find crawl database with ID {0}.", guid);
					continue;
				}
				CrawlDatabaseInfo crawlDatabaseInfo = dictionary[guid];
				CrawlDatabasePartitionInfo crawlDatabasePartitionInfo = null;
				foreach (CrawlDatabasePartitionInfo partition2 in crawlDatabaseInfo.Partitions)
				{
					if (partition2.ID == num)
					{
						crawlDatabasePartitionInfo = partition2;
					}
				}
				int num4 = (int)row["PartitionSizeInDocs"];
				if (crawlDatabasePartitionInfo != null)
				{
					num4 += crawlDatabasePartitionInfo.DocumentCount;
					crawlDatabaseInfo.Partitions.Remove(crawlDatabasePartitionInfo);
				}
				CrawlDatabasePartitionInfo partition = new CrawlDatabasePartitionInfo(num2, num, name, hostName, num4);
				crawlDatabaseInfo.AddPartition(partition);
			}
		}
		foreach (CrawlDatabaseInfo value2 in dictionary.Values)
		{
			value2.Partitions.Sort(CrawlDatabasePartitionInfo.CompareByRowCountDescending);
		}
		return dictionary;
	}

	[Obsolete("This method is obsolete and will be removed in future versions.")]
	public DataTable GetCrawledUrls(bool getCountOnly, long maxRows, string urlQueryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime)
	{
		int isDeleted = -1;
		if (errorLevel == 0)
		{
			isDeleted = 0;
		}
		return GetCrawledUrls(getCountOnly, maxRows, urlQueryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime, -1, isDeleted, orderByLastRepositoryModifiedTime: false);
	}

	public DataTable GetCrawledUrls(bool getCountOnly, long maxRows, string urlQueryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime, int logLevel, int isDeleted)
	{
		return GetCrawledUrls(getCountOnly, maxRows, urlQueryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime, logLevel, isDeleted, orderByLastRepositoryModifiedTime: false);
	}

	public DataTable GetCrawledUrls(bool getCountOnly, long maxRows, string urlQueryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime, int logLevel, int isDeleted, bool orderByLastRepositoryModifiedTime)
	{
		int num = -1;
		switch (errorLevel)
		{
		case 0:
			num = 0;
			break;
		case 1:
			num = 1;
			break;
		case 2:
			num = 2;
			break;
		case 3:
			num = 0;
			isDeleted = 1;
			break;
		case 4:
			num = 2;
			logLevel = 2;
			break;
		case 5:
			num = 2;
			logLevel = 3;
			break;
		}
		errorLevel = num;
		string cmdText = "proc_MSS_GetCrawledURLs";
		if (tenantID.HasValue)
		{
			return GetCrawledUrlsForTenant(tenantID.Value, getCountOnly, maxRows, urlQueryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime, logLevel, isDeleted, orderByLastRepositoryModifiedTime);
		}
		if (errorLevel < -1 || errorLevel > 2 || logLevel < -1 || logLevel > 3 || isDeleted < -1 || isDeleted > 1)
		{
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_InvalidErrorLevel_ExceptionMessage), errorLevel));
		}
		if (orderByLastRepositoryModifiedTime)
		{
			foreach (CrawlStore item in (IEnumerable<CrawlStore>)ssa.CrawlStores)
			{
				Version version = new Version("16.0.13.0");
				if (item.Database.GetDBVersion().CompareTo(version) < 0)
				{
					throw new ArgumentException($"The version of the DB {item.Database.GetDBVersion()} does not contain the sproc with the 'orderByLastRepositoryModifiedTime' parameter. The minimum required version is {version}");
				}
			}
		}
		IList<SqlParameter> list = new List<SqlParameter>();
		if (!string.IsNullOrEmpty(urlQueryString))
		{
			int num2 = -1;
			if (!urlQueryString.Contains("\\") && !urlQueryString.Contains("/") && !urlQueryString.Contains("*"))
			{
				num2 = GetHostID(urlQueryString.ToLowerInvariant());
			}
			if (num2 > -1)
			{
				list.Add(new SqlParameter("@HostID", num2));
			}
			else
			{
				try
				{
					Uri uri = new Uri(urlQueryString);
					if (uri.IsFile)
					{
						urlQueryString = uri.LocalPath;
					}
					else
					{
						urlQueryString = uri.GetComponents(UriComponents.AbsoluteUri, UriFormat.SafeUnescaped);
						if (uri.Segments.Length == 1 && uri.Segments[0].Equals("/") && urlQueryString.IndexOf('?') == -1)
						{
							urlQueryString = urlQueryString.Substring(0, urlQueryString.Length - 1);
						}
					}
				}
				catch (UriFormatException)
				{
					urlQueryString = Uri.UnescapeDataString(urlQueryString);
					if (!urlQueryString.StartsWith("*"))
					{
						urlQueryString = "*" + urlQueryString;
					}
				}
				if (isLike)
				{
					if (!urlQueryString.EndsWith("*"))
					{
						urlQueryString += "*";
					}
					urlQueryString = urlQueryString.Replace("%", "\\%");
					urlQueryString = urlQueryString.Replace("*", "%");
				}
				list.Add(new SqlParameter("@Url", urlQueryString));
				list.Add(new SqlParameter("@IsLike", isLike));
			}
		}
		list.Add(new SqlParameter("@ContentSourceID", contentSourceID));
		list.Add(new SqlParameter("@ErrorID", errorID));
		list.Add(new SqlParameter("@GetCountOnly", getCountOnly));
		list.Add(new SqlParameter("@MaximumRows", maxRows));
		list.Add(new SqlParameter("@ErrorLevel", errorLevel));
		if (startDateTime == DateTime.MinValue)
		{
			list.Add(new SqlParameter("@MinimumTimeStamp", DBNull.Value));
		}
		else
		{
			list.Add(new SqlParameter("@MinimumTimeStamp", startDateTime));
		}
		if (endDateTime == DateTime.MaxValue)
		{
			list.Add(new SqlParameter("@MaximumTimeStamp", DBNull.Value));
		}
		else
		{
			list.Add(new SqlParameter("@MaximumTimeStamp", endDateTime));
		}
		if (orderByLastRepositoryModifiedTime)
		{
			list.Add(new SqlParameter("@OrderByLastRepositoryModifiedTime", orderByLastRepositoryModifiedTime));
		}
		List<KeyValuePair<Version, SqlCommand>> list2 = new List<KeyValuePair<Version, SqlCommand>>();
		SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandTimeout = 0;
		foreach (SqlParameter item2 in list)
		{
			sqlCommand.Parameters.Add(item2);
		}
		list2.Add(new KeyValuePair<Version, SqlCommand>(new Version("0.0.0.0"), sqlCommand));
		SqlCommand sqlCommand2 = sqlCommand.Clone();
		sqlCommand2.Parameters.Add(new SqlParameter("@LogLevel", logLevel));
		sqlCommand2.Parameters.Add(new SqlParameter("@IsDeleted", isDeleted));
		list2.Add(new KeyValuePair<Version, SqlCommand>(new Version("16.0.2.0"), sqlCommand2));
		DataTable dataTable = null;
		dataTable = GetCrawledUrlsHelper(list2);
		if (!getCountOnly)
		{
			CalculateErrorMessages(dataTable);
		}
		return dataTable;
	}

	private DataTable GetCrawledUrlsHelper(List<KeyValuePair<Version, SqlCommand>> VersionToCommandList)
	{
		Dictionary<Version, IList<SqlSession>> dictionary = new Dictionary<Version, IList<SqlSession>>();
		foreach (CrawlStore item in (IEnumerable<CrawlStore>)ssa.CrawlStores)
		{
			Version dBVersion = item.Database.GetDBVersion();
			if (dictionary.ContainsKey(dBVersion))
			{
				dictionary[dBVersion].Add(item.Database.SqlSession);
				continue;
			}
			IList<SqlSession> list = new List<SqlSession>();
			list.Add(item.Database.SqlSession);
			dictionary.Add(dBVersion, list);
		}
		DataTable dataTable = new DataTable();
		dataTable.TableName = Strings.GetCrawledUrlsReturnTableName;
		foreach (KeyValuePair<Version, IList<SqlSession>> item2 in dictionary)
		{
			SqlCommand commandToUse = GetCommandToUse(item2.Key, VersionToCommandList);
			if (commandToUse == null)
			{
				ULS.SendTraceTag(4253187u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawledUrlsHelper - Unexpected error during Crawl DB version check.");
				continue;
			}
			DataTable dataTable2 = ExecuteReaderOnGroupOfCrawlStores(commandToUse, item2.Value);
			if (dataTable2 == null)
			{
				ULS.SendTraceTag(4253188u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawledUrlsHelper ExecuteReaderOnGroupOfCrawlStores unexpectedly returned a null DataTable.");
			}
			else
			{
				dataTable.Merge(dataTable2);
			}
		}
		return dataTable;
	}

	private SqlCommand GetCommandToUse(Version versionToCheck, List<KeyValuePair<Version, SqlCommand>> VersionToCommandList)
	{
		SqlCommand result = null;
		foreach (KeyValuePair<Version, SqlCommand> VersionToCommand in VersionToCommandList)
		{
			if (s_DefaultVersion.CompareTo(VersionToCommand.Key) == 0)
			{
				result = VersionToCommand.Value;
				continue;
			}
			int num = versionToCheck.CompareTo(VersionToCommand.Key);
			if (num >= 0)
			{
				result = VersionToCommand.Value;
				continue;
			}
			break;
		}
		return result;
	}

	public int GetCrawledUrlCount(string urlQueryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime)
	{
		DataTable crawledUrls = GetCrawledUrls(getCountOnly: true, 0L, urlQueryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime);
		int num = 0;
		foreach (DataRow row in crawledUrls.Rows)
		{
			num += (int)row["DocumentCount"];
		}
		return num;
	}

	public Dictionary<int, string> GetErrorMessages()
	{
		IDictionary<int, ErrorInfo> allKnownErrors = GetAllKnownErrors();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (KeyValuePair<int, ErrorInfo> item in allKnownErrors)
		{
			if (!allKnownErrors.ContainsKey(item.Key))
			{
				dictionary.Add(item.Key, item.Value.Message);
			}
		}
		return dictionary;
	}

	internal void RecrawlTenant(bool PeopleContentOnly = false)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(ssa, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		Version version = new Version("16.0.3.0");
		Version version2 = new Version("16.0.6.0");
		if (!tenantID.HasValue)
		{
			throw new ArgumentException("CrawlLog instance was not supplied with TenantID");
		}
		foreach (CrawlStore item in (IEnumerable<CrawlStore>)ssa.CrawlStores)
		{
			Version dBVersion = item.Database.GetDBVersion();
			if (dBVersion.CompareTo(version) < 0)
			{
				throw new InvalidOperationException("RecrawlTenant is unsupported in Crawl Databases older than " + version.ToString());
			}
			if (PeopleContentOnly && dBVersion.CompareTo(version2) < 0)
			{
				throw new InvalidOperationException("People Only recrawl is unsupported in Crawl Databases older than " + version2.ToString());
			}
		}
		int errorId = 0;
		int errorLevel = 0;
		GetErrorFromHResult(-2147217978, out errorId, out errorLevel);
		foreach (CrawlStore item2 in (IEnumerable<CrawlStore>)ssa.CrawlStores)
		{
			SearchGathererDatabase database = item2.Database;
			if ((SPPersistedObject)(object)database == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(4575944u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.RecrawlTenant: Unable to get CrawlDatabase from crawlStore {0}", item2.Id);
				throw new InvalidOperationException("Unable to get CrawlDatabase from CrawlStore");
			}
			SqlSession sqlSession = database.SqlSession;
			if (sqlSession == null)
			{
				ULS.SendTraceTag(4575945u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.RecrawlTenant : SQL Session is null for CrawlStore with ID {0}.", item2.Id);
				throw new InvalidOperationException("SQL Session is null for CrawlStore with ID " + item2.Id.ToString());
			}
			Version dBVersion2 = item2.Database.GetDBVersion();
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = "dbo.proc_MSS_RecrawlTenant";
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@TenantID", SqlDbType.UniqueIdentifier).Value = tenantID.Value;
			sqlCommand.Parameters.Add("@ErrorID", SqlDbType.Int).Value = errorId;
			sqlCommand.Parameters.Add("@ErrorLevel", SqlDbType.Int).Value = errorLevel;
			if (dBVersion2.CompareTo(version2) >= 0)
			{
				sqlCommand.Parameters.Add("@PeopleContentOnly", SqlDbType.Bit).Value = PeopleContentOnly;
			}
			sqlSession.ExecuteNonQuery(sqlCommand);
		}
	}

	public bool RecrawlDocument(int docID)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(ssa, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		int errorId = 0;
		int errorLevel = 0;
		GetErrorFromHResult(-2147217978, out errorId, out errorLevel);
		return ChangeCrawledItemStatus(docID, errorLevel, errorId);
	}

	public bool RecrawlDocument(string documentURL)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(ssa, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		int? docIDFromDisplayURL = GetDocIDFromDisplayURL(documentURL);
		if (!docIDFromDisplayURL.HasValue)
		{
			return false;
		}
		return RecrawlDocument(docIDFromDisplayURL.Value);
	}

	public bool RemoveDocumentFromSearchResults(int docID)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(ssa, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		bool timedOut = false;
		List<int> list = RemoveDocumentsFromSearchResults(new List<int> { docID }, out timedOut);
		if (list.Count > 0)
		{
			return false;
		}
		return true;
	}

	public bool GetDocumentStatusInSCS(int docID, out bool indexing, out bool searchable)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(ssa, SearchObjectLevel.Ssa, SearchObjectRight.Read, throwException: true);
		indexing = false;
		searchable = false;
		try
		{
			byte b = 1;
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			using (SqlCommand sqlCommand = new SqlCommand("SELECT AccessURL, SPOIndexTypeName, EndPathFlag, TenantID FROM TVF_MSSCrawlURL_DocID(@DocID)"))
			{
				sqlCommand.Parameters.Add(new SqlParameter("@DocID", docID));
				DataTable dataTable = ExecuteReaderOnAllCrawlStores(sqlCommand);
				if (dataTable != null)
				{
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						text = (string)dataTable.Rows[i]["SPOIndexTypeName"];
						text2 = (string)dataTable.Rows[i]["AccessURL"];
						if (((byte)dataTable.Rows[i]["EndPathFlag"] & b) > 0)
						{
							text2 += '/';
						}
						text3 = ((Guid)dataTable.Rows[i]["TenantID"]/*cast due to .constrained prefix*/).ToString();
					}
				}
			}
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(18911873u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlLog.GetDocumentStatusInSCS: failed to get SPOIndexTypeName and AccessURL for DocID : {0}", docID);
				return false;
			}
			object property = ssa.GetProperty(PortalURLKeyName);
			if (property == null)
			{
				ULS.SendTraceTag(18911874u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "CrawlLog.GetDocumentStatusInSCS: Property {0} found but received null value.", PortalURLKeyName);
				return false;
			}
			if (text3 == Guid.Empty.ToString())
			{
				object property2 = ssa.GetProperty(HybridTenantIDKeyName);
				if (property2 == null)
				{
					ULS.SendTraceTag(18911875u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "CrawlLog.GetDocumentStatusInSCS: Property {0} found but received null value.", HybridTenantIDKeyName);
					return false;
				}
				text3 = property2.ToString();
			}
			object property3 = ssa.GetProperty(AuthRealmKeyName);
			if (property3 == null)
			{
				ULS.SendTraceTag(18911876u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "CrawlLog.GetDocumentStatusInSCS: Property {0} found but received null value.", AuthRealmKeyName);
				return false;
			}
			AzureServiceProxy azureServiceProxy = new AzureServiceProxy();
			azureServiceProxy.GetStatus(property.ToString(), text3, property3.ToString(), text, text2, out searchable, out indexing);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18911877u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlLog.GetDocumentStatusInSCS: failed ex : {0}", ex);
			return false;
		}
		return true;
	}

	public bool RemoveDocumentFromSearchResults(string documentURL)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(ssa, SearchObjectLevel.Ssa, SearchObjectRight.Manage, throwException: true);
		int? docIDFromDisplayURL = GetDocIDFromDisplayURL(documentURL);
		if (!docIDFromDisplayURL.HasValue)
		{
			return false;
		}
		return RemoveDocumentFromSearchResults(docIDFromDisplayURL.Value);
	}

	internal List<int> RemoveDocumentsFromSearchResults(List<int> docIDsToRemove)
	{
		bool timedOut = false;
		return RemoveDocumentsFromSearchResults(docIDsToRemove, out timedOut);
	}

	internal List<int> RemoveDocumentsFromSearchResults(List<int> docIDsToRemove, out bool timedOut)
	{
		timedOut = false;
		ULS.SendTraceTag(19215442u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Tenant {0} requesting to remove following documents from search results: {1}", tenantID, string.Join(",", docIDsToRemove));
		if (tenantID.HasValue)
		{
			foreach (int item in docIDsToRemove)
			{
				Guid? tenantIDFromDocID = GetTenantIDFromDocID(item);
				if (!tenantIDFromDocID.HasValue)
				{
					ULS.SendTraceTag(4253190u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.RemoveDocumentFromSearchResults(int, int) Could not find document with docID {0}.", item);
					return docIDsToRemove;
				}
				if (tenantID.Value != tenantIDFromDocID.Value)
				{
					ULS.SendTraceTag(4253191u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.RemoveDocumentFromSearchResults(int, int) Tenant {0} requested removal of document with doc ID {1} which is owned by tenant {2}", tenantID.Value, item, tenantIDFromDocID.Value);
					return docIDsToRemove;
				}
			}
		}
		if (ssa.CloudIndex || SearchAdminUtils.IsAzurePluginConfigured(ssa))
		{
			return RemoveDocumentsFromSearchResultsSCS(docIDsToRemove, out timedOut);
		}
		return RemoveDocumentsFromSearchResultsCSS(docIDsToRemove, out timedOut);
	}

	internal int? GetDocIDFromDisplayURL(string displayURL)
	{
		DataTable crawledUrls = GetCrawledUrls(getCountOnly: false, 2147483647L, displayURL, isLike: false, -1, -1, -1, DateTime.MinValue, DateTime.MaxValue);
		if (crawledUrls.Rows.Count == 0)
		{
			ULS.SendTraceTag(4253199u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetDocIDFromDisplayURL(string):  GetCrawledUrls returned empty result set for document URL {0}.", displayURL);
			return null;
		}
		foreach (DataRow row in crawledUrls.Rows)
		{
			if (!ColumnHasDataOfSpecifiedType(crawledUrls, row, Strings.IsDeleted, typeof(bool)))
			{
				return null;
			}
			if ((bool)row[Strings.IsDeleted])
			{
				continue;
			}
			int errorId = 0;
			int errorLevel = 0;
			GetErrorFromHResult(-2147217977, out errorId, out errorLevel);
			if (!ColumnHasDataOfSpecifiedType(crawledUrls, row, Strings.ErrorID, typeof(int)))
			{
				return null;
			}
			if ((int)row[Strings.ErrorID] != errorId)
			{
				if (!ColumnHasDataOfSpecifiedType(crawledUrls, row, Strings.URLID, typeof(long)))
				{
					return null;
				}
				return (int)(long)row[Strings.URLID];
			}
		}
		return null;
	}

	internal void ExecuteNonQueryOnAllCrawlStores(string cmdText)
	{
		SqlCommand command = new SqlCommand(cmdText);
		ExecuteNonQueryOnAllCrawlStores(command);
	}

	internal DataTable ExecuteReaderOnAllCrawlStores(string cmdText)
	{
		SqlCommand command = new SqlCommand(cmdText);
		return ExecuteReaderOnAllCrawlStores(command);
	}

	internal DataTable ExecuteReaderOnAllCrawlStores(SqlCommand command)
	{
		IList<SqlSession> list = new List<SqlSession>();
		foreach (CrawlStore item in (IEnumerable<CrawlStore>)ssa.CrawlStores)
		{
			list.Add(item.Database.SqlSession);
		}
		ParallelQuery parallelQuery = new ParallelQuery();
		return parallelQuery.ExecuteReader(list, command);
	}

	internal DataTable ExecuteReaderOnGroupOfCrawlStores(SqlCommand command, IList<SqlSession> sessions)
	{
		ParallelQuery parallelQuery = new ParallelQuery();
		return parallelQuery.ExecuteReader(sessions, command);
	}

	internal void ExecuteNonQueryOnAllCrawlStores(SqlCommand command)
	{
		IList<SqlSession> list = new List<SqlSession>();
		foreach (CrawlStore item in (IEnumerable<CrawlStore>)ssa.CrawlStores)
		{
			list.Add(item.Database.SqlSession);
		}
		ParallelQuery parallelQuery = new ParallelQuery();
		parallelQuery.ExecuteNonQuery(list, command);
	}

	internal IDictionary<int, ErrorInfo> GetAllKnownErrors()
	{
		string cmdText = "proc_MSS_GetAllKnownErrors";
		IDictionary<int, ErrorInfo> dictionary = new Dictionary<int, ErrorInfo>();
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			return dictionary;
		}
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			SqlSession sqlSession = ssa.SearchAdminDatabase.SqlSession;
			try
			{
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					int @int = sqlDataReader.GetInt32(0);
					int int2 = sqlDataReader.GetInt32(1);
					int int3 = sqlDataReader.GetInt32(2);
					bool boolean = sqlDataReader.GetBoolean(3);
					string empty = string.Empty;
					if (int2 == 0)
					{
						empty = StringResourceManager.GetString(LocStringId.Search_DatabaseManage_Crawled);
					}
					if (int2 == 1)
					{
						empty = StringResourceManager.GetString(LocStringId.Search_DatabaseManage_DeletedByGather);
					}
					else
					{
						string strId = ((int2 > 0) ? (-(4294967296L - int2)) : int2).ToString(CultureInfo.InvariantCulture);
						empty = StringResourceManager.GetStringByStringId(strId);
					}
					if (string.IsNullOrEmpty(empty) && DBNull.Value != sqlDataReader.GetValue(4))
					{
						empty = sqlDataReader.GetString(4);
					}
					if (string.IsNullOrEmpty(empty))
					{
						Exception exceptionForHR = Marshal.GetExceptionForHR(int2);
						empty = ((exceptionForHR == null) ? string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LogViewer_UnknownHR_Text), new object[1] { int2 }) : exceptionForHR.Message);
					}
					dictionary.Add(@int, new ErrorInfo(@int, empty, int2, int3, boolean));
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(4253200u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLogData.GetErrorMessages failed with SQL exception on '{0}' Error message {1}", sqlCommand.CommandText, ex.Message);
			}
			finally
			{
				ULS.SendTraceTag(4253201u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "{0}", sqlCommand.CommandText);
			}
		}
		return dictionary;
	}

	internal IDictionary<int, ErrorInfo> GetSeenErrors()
	{
		string cmdText = "proc_MSS_GetUsedErrorIDs";
		IList<int> list = new List<int>();
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandTimeout = 0;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			DataTable dataTable = new DataTable();
			dataTable = ExecuteReaderOnAllCrawlStores(sqlCommand);
			foreach (DataRow row in dataTable.Rows)
			{
				int item = (int)row["ErrorId"];
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
			if (!list.Contains(0))
			{
				list.Add(0);
			}
		}
		IDictionary<int, ErrorInfo> dictionary = new Dictionary<int, ErrorInfo>();
		IDictionary<int, ErrorInfo> allKnownErrors = GetAllKnownErrors();
		foreach (int item2 in list)
		{
			if (!dictionary.ContainsKey(item2) && allKnownErrors.ContainsKey(item2))
			{
				dictionary.Add(item2, allKnownErrors[item2]);
			}
		}
		return dictionary;
	}

	internal IDictionary<int, string> GetDeleteReasons()
	{
		string cmdText = "proc_MSS_GetDeletedErrorMessages";
		IDictionary<int, string> dictionary = new Dictionary<int, string>();
		if ((SPPersistedObject)(object)ssa != (SPPersistedObject)null)
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlSession sqlSession = ssa.SearchAdminDatabase.SqlSession;
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
			{
				while (sqlDataReader.Read())
				{
					int @int = sqlDataReader.GetInt32(0);
					string value = string.Empty;
					if (sqlDataReader.GetValue(1) != DBNull.Value)
					{
						value = sqlDataReader.GetString(1);
					}
					if (!string.IsNullOrEmpty(value) && !dictionary.ContainsKey(@int))
					{
						dictionary.Add(@int, value);
					}
				}
			}
			ULS.SendTraceTag(4253202u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "", sqlCommand.CommandText);
		}
		return dictionary;
	}

	internal SortedList<string, int> GetHostsByName()
	{
		string cmdText = "SELECT HostName, HostID FROM MSSCrawlAdminHostList";
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		if ((SPPersistedObject)(object)ssa != (SPPersistedObject)null)
		{
			using SqlCommand command = new SqlCommand(cmdText);
			SqlSession sqlSession = ssa.SearchAdminDatabase.SqlSession;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				if (sqlDataReader.GetValue(0) != null && sqlDataReader.GetValue(1) != null)
				{
					string text = sqlDataReader.GetString(0);
					if (dictionary.ContainsKey(text))
					{
						ULS.SendTraceTag(4253204u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLogData.GetHostsByName Found duplicate host name: {0}", text);
					}
					else
					{
						dictionary.Add(text, sqlDataReader.GetInt32(1));
					}
				}
			}
		}
		return new SortedList<string, int>(dictionary);
	}

	internal SortedList<int, string> GetContentSourcesByID()
	{
		SortedList<int, string> sortedList = new SortedList<int, string>();
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			return sortedList;
		}
		Content content = new Content(ssa);
		if (content.ContentSources.Count < 1)
		{
			return sortedList;
		}
		foreach (ContentSource contentSource in content.ContentSources)
		{
			sortedList.Add(contentSource.Id, contentSource.Name);
		}
		return sortedList;
	}

	internal SortedList<string, int> GetContentSourcesByName()
	{
		SortedList<string, int> sortedList = new SortedList<string, int>();
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			return sortedList;
		}
		Content content = new Content(ssa);
		if (content.ContentSources.Count < 1)
		{
			return sortedList;
		}
		foreach (ContentSource contentSource in content.ContentSources)
		{
			sortedList.Add(contentSource.Name, contentSource.Id);
		}
		return sortedList;
	}

	internal ulong GetDocCountEstimate()
	{
		ulong result = 0uL;
		if ((SPPersistedObject)(object)ssa != (SPPersistedObject)null)
		{
			SystemClient systemClient = ssa.GetSystemClient();
			IIndexControllerManagementAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IIndexControllerManagementAgent>(((AbstractSystemClient)systemClient).NodeName, "IndexController");
			result = ((IIndexDiagnostics)managementAgentClient).GetDocumentCount();
		}
		return result;
	}

	internal DataTable GetRecentCrawlsForContentSource(List<int> selectedContentSources, int count)
	{
		if (selectedContentSources == null)
		{
			throw new ArgumentNullException("selectedContentSources");
		}
		if (selectedContentSources.Count < 1)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.CrawlLog_NoSelectedContentSourceIDs_ExceptionMessage));
		}
		if (count < 1)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.CrawlLog_CountNotGreaterThanZero_ExceptionMessage));
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = "dbo.proc_MSS_GetRecentCrawlsForContentSource";
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandTimeout = 0;
		sqlCommand.Parameters.Add("@JoindataIds", SqlDbType.VarBinary).Value = SearchAdminUtils.GetJoinDataAsBlob(selectedContentSources, 0);
		sqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = count;
		using DataReaderAdapter dataReaderAdapter = new DataReaderAdapter();
		using SqlDataReader dataReader = ssa.SearchAdminDatabase.SqlSession.ExecuteReader(sqlCommand);
		dataReaderAdapter.FillFromReader(dataTable, dataReader);
		return dataTable;
	}

	private bool ColumnHasDataOfSpecifiedType(DataTable table, DataRow row, string columnName, Type type)
	{
		if (!table.Columns.Contains(columnName))
		{
			ULS.SendTraceTag(4253209u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.ColumnContainsDataAndIsSpecifiedType: DataTable '{0}' schema doesn't contain column {1}", table.TableName ?? string.Empty, columnName);
			return false;
		}
		if (row[columnName] == null || row[columnName] == DBNull.Value)
		{
			ULS.SendTraceTag(4253211u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.ColumnContainsDataAndIsSpecifiedType:  DataTable '{0}' row does not contain data for column {1}.", table.TableName ?? string.Empty, columnName);
			return false;
		}
		if (row[columnName].GetType() != type)
		{
			ULS.SendTraceTag(4253213u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.ColumnContainsDataAndIsSpecifiedType:  DataTable '{0}' column {1} is of unexpected type {2}.", table.TableName ?? string.Empty, columnName, row[columnName].GetType().ToString());
			return false;
		}
		return true;
	}

	private void CalculateErrorMessages(DataTable dt)
	{
		if (!dt.Columns.Contains(Strings.TimeStampUtc))
		{
			DataColumn dataColumn = new DataColumn(Strings.TimeStampUtc, typeof(DateTime));
			dataColumn.DateTimeMode = DataSetDateTime.Utc;
			dt.Columns.Add(dataColumn);
		}
		if (!dt.Columns.Contains(Strings.StatusMessage))
		{
			dt.Columns.Add(new DataColumn(Strings.StatusMessage, typeof(string)));
		}
		IDictionary<int, ErrorInfo> allKnownErrors = GetAllKnownErrors();
		IDictionary<int, string> deleteReasons = GetDeleteReasons();
		foreach (DataRow row in dt.Rows)
		{
			row[Strings.TimeStampUtc] = (DateTime)row[Strings.TimeStamp];
			int key = (int)row[Strings.ErrorID];
			string text = key.ToString();
			if (allKnownErrors.ContainsKey(key))
			{
				ErrorInfo errorInfo = allKnownErrors[key];
				text = errorInfo.Message;
			}
			int num = 0;
			if (row[Strings.ErrorLevel] != DBNull.Value)
			{
				num = Convert.ToInt32(row[Strings.ErrorLevel]);
			}
			string text2 = string.Empty;
			if (row[Strings.DeleteReason] != DBNull.Value)
			{
				object obj = row[Strings.DeleteReason];
				int result = 0;
				int.TryParse(obj.ToString(), out result);
				if (result != 1 && deleteReasons.ContainsKey(result))
				{
					text2 += deleteReasons[result];
				}
			}
			if (string.IsNullOrEmpty(text2) && row[Strings.ErrorDesc] != DBNull.Value)
			{
				string text3 = (string)row[Strings.ErrorDesc];
				if (!string.IsNullOrEmpty(text3) && num != 0)
				{
					text2 += text3;
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.LogViewer_FormatMsg), new object[2] { text, text2 });
			}
			row[Strings.StatusMessage] = text;
		}
	}

	private DataTable GetCrawledUrlsForTenant(Guid tenantID, bool getCountOnly, long maxRows, string urlQueryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime, int logLevel, int isDeleted)
	{
		return GetCrawledUrlsForTenant(tenantID, getCountOnly, maxRows, urlQueryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime, logLevel, isDeleted, orderByLastRepositoryModifiedTime: false);
	}

	private DataTable GetCrawledUrlsForTenant(Guid tenantID, bool getCountOnly, long maxRows, string urlQueryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime, int logLevel, int isDeleted, bool orderByLastRepositoryModifiedTime)
	{
		try
		{
			Uri uri = new Uri(urlQueryString);
			if (uri.IsFile && tenantID == SearchObjectOwner.DefaultTenantId)
			{
				tenantID = Guid.Empty;
			}
		}
		catch (UriFormatException ex)
		{
			ULS.SendExceptionTag(4253214u, ULSCat.msoulscat_SEARCH_Admin, ex, "'{0}' is not a valid URI.", urlQueryString);
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_InvalidUriFormat_ExceptionMessage), urlQueryString));
		}
		DataTable crawledUrlsForTenantHelper = GetCrawledUrlsForTenantHelper(tenantID, getCountOnly: false, 1L, urlQueryString, isLike: true, -1, -1, -1, DateTime.MinValue, DateTime.MaxValue, -1, -1, orderByLastRepositoryModifiedTime);
		if (crawledUrlsForTenantHelper.Rows.Count == 0)
		{
			ULS.SendTraceTag(4253215u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "We could not confirm that the specified URL '{0}' belonged to the specified tenant '{1}'. Not returning any rows.", urlQueryString, tenantID.ToString());
			crawledUrlsForTenantHelper.TableName = Strings.GetCrawledUrlsReturnTableName;
			return crawledUrlsForTenantHelper;
		}
		DataTable crawledUrlsForTenantHelper2 = GetCrawledUrlsForTenantHelper(tenantID, getCountOnly, maxRows, urlQueryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime, logLevel, isDeleted, orderByLastRepositoryModifiedTime);
		int num = 0;
		if (errorLevel != 0 && tenantID != Guid.Empty)
		{
			long maxRows2 = 0L;
			if (maxRows - crawledUrlsForTenantHelper2.Rows.Count > 0)
			{
				maxRows2 = maxRows - crawledUrlsForTenantHelper2.Rows.Count;
			}
			DataTable crawledUrlsForTenantHelper3 = GetCrawledUrlsForTenantHelper(Guid.Empty, getCountOnly, maxRows2, urlQueryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime, logLevel, isDeleted, orderByLastRepositoryModifiedTime);
			if (getCountOnly)
			{
				for (int i = 0; i < crawledUrlsForTenantHelper3.Rows.Count; i++)
				{
					num += (int)crawledUrlsForTenantHelper3.Rows[i]["DocumentCount"];
				}
			}
			else
			{
				crawledUrlsForTenantHelper2.Merge(crawledUrlsForTenantHelper3);
				crawledUrlsForTenantHelper2.TableName = Strings.GetCrawledUrlsReturnTableName;
			}
		}
		if (getCountOnly)
		{
			for (int j = 0; j < crawledUrlsForTenantHelper2.Rows.Count; j++)
			{
				num += (int)crawledUrlsForTenantHelper2.Rows[j]["DocumentCount"];
			}
			crawledUrlsForTenantHelper2.Clear();
			DataRow dataRow = crawledUrlsForTenantHelper2.NewRow();
			dataRow["DocumentCount"] = num;
			crawledUrlsForTenantHelper2.Rows.Add(dataRow);
		}
		return crawledUrlsForTenantHelper2;
	}

	private DataTable GetCrawledUrlsForTenantHelper(Guid tenantID, bool getCountOnly, long maxRows, string urlQueryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime, int logLevel, int isDeleted, bool orderByLastRepositoryModifiedTime)
	{
		string cmdText = "proc_MSS_GetCrawledURLs";
		if (orderByLastRepositoryModifiedTime)
		{
			foreach (CrawlStore item in (IEnumerable<CrawlStore>)ssa.CrawlStores)
			{
				if (item.Database.GetDBVersion().CompareTo(new Version("16.0.13.0")) < 0)
				{
					throw new ArgumentException(string.Format("The version of the DB {0} does not contain the sproc with the 'orderByLastRepositoryModifiedTime' parameter. The minimum required version is {1}", item.Database.GetDBVersion(), "16.0.13.0"));
				}
			}
		}
		if (errorLevel < -1 || errorLevel > 2 || logLevel < -1 || logLevel > 3 || isDeleted < -1 || isDeleted > 1)
		{
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_InvalidErrorLevel_ExceptionMessage), errorLevel));
		}
		Uri uri = null;
		try
		{
			uri = new Uri(urlQueryString);
		}
		catch (UriFormatException ex)
		{
			ULS.SendExceptionTag(4253216u, ULSCat.msoulscat_SEARCH_Admin, ex, "'{0}' is not a valid URI.", urlQueryString);
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_InvalidUriFormat_ExceptionMessage), urlQueryString));
		}
		if (uri.AbsoluteUri.Contains("*"))
		{
			ULS.SendTraceTag(4253217u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawledUrlsForTenant: Wildcard queries are not allowed for tenant-scoped. The invalid URL query provided was: {0}.", urlQueryString);
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_UriContainsWildcards_ExceptionMessage), "*", urlQueryString));
		}
		int hostID = GetHostID(uri.Authority);
		if (hostID < 0)
		{
			ULS.SendTraceTag(4253218u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawledUrlsForTenant: URL queries must contain a valid host. The invalid URL query provided was: {0}.", urlQueryString);
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_InvalidHost_ExceptionMessage), urlQueryString));
		}
		if (uri.IsFile)
		{
			urlQueryString = uri.LocalPath;
		}
		else
		{
			urlQueryString = uri.GetComponents(UriComponents.AbsoluteUri, UriFormat.SafeUnescaped);
			if (uri.Segments.Length == 1 && uri.Segments[0].Equals("/") && urlQueryString.IndexOf('?') == -1)
			{
				urlQueryString = urlQueryString.Substring(0, urlQueryString.Length - 1);
			}
		}
		if (isLike)
		{
			urlQueryString = urlQueryString.Replace("%", "\\%");
			urlQueryString += "%";
		}
		IList<SqlParameter> list = new List<SqlParameter>();
		list.Add(new SqlParameter("@Url", urlQueryString));
		list.Add(new SqlParameter("@HostID", hostID));
		list.Add(new SqlParameter("@IsLike", isLike));
		list.Add(new SqlParameter("@TenantID", tenantID));
		list.Add(new SqlParameter("@ContentSourceID", contentSourceID));
		list.Add(new SqlParameter("@ErrorID", errorID));
		list.Add(new SqlParameter("@GetCountOnly", getCountOnly));
		list.Add(new SqlParameter("@MaximumRows", maxRows));
		list.Add(new SqlParameter("@ErrorLevel", errorLevel));
		if (startDateTime == DateTime.MinValue)
		{
			list.Add(new SqlParameter("@MinimumTimeStamp", DBNull.Value));
		}
		else
		{
			list.Add(new SqlParameter("@MinimumTimeStamp", startDateTime));
		}
		if (endDateTime == DateTime.MaxValue)
		{
			list.Add(new SqlParameter("@MaximumTimeStamp", DBNull.Value));
		}
		else
		{
			list.Add(new SqlParameter("@MaximumTimeStamp", endDateTime));
		}
		if (orderByLastRepositoryModifiedTime)
		{
			list.Add(new SqlParameter("@OrderByLastRepositoryModifiedTime", orderByLastRepositoryModifiedTime));
		}
		List<KeyValuePair<Version, SqlCommand>> list2 = new List<KeyValuePair<Version, SqlCommand>>();
		SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandTimeout = 0;
		foreach (SqlParameter item2 in list)
		{
			sqlCommand.Parameters.Add(item2);
		}
		list2.Add(new KeyValuePair<Version, SqlCommand>(new Version("0.0.0.0"), sqlCommand));
		SqlCommand sqlCommand2 = sqlCommand.Clone();
		sqlCommand2.Parameters.Add(new SqlParameter("@LogLevel", logLevel));
		sqlCommand2.Parameters.Add(new SqlParameter("@IsDeleted", isDeleted));
		list2.Add(new KeyValuePair<Version, SqlCommand>(new Version("16.0.2.0"), sqlCommand2));
		DataTable dataTable = null;
		dataTable = GetCrawledUrlsHelper(list2);
		if (!getCountOnly)
		{
			CalculateErrorMessages(dataTable);
		}
		return dataTable;
	}

	internal void GetRecrawlProgress(DateTime startTime, out long totalCount, out long successesSinceTimeStamp, out long errorsSinceTimeStamp)
	{
		totalCount = 0L;
		successesSinceTimeStamp = 0L;
		errorsSinceTimeStamp = 0L;
		string cmdText = "proc_MSS_GetRecrawlProgress";
		if (!tenantID.HasValue)
		{
			throw new ArgumentException("CrawlLog instance was not supplied with TenantID");
		}
		foreach (CrawlStore item in (IEnumerable<CrawlStore>)ssa.CrawlStores)
		{
			Version dBVersion = item.Database.GetDBVersion();
			Version version = new Version("16.0.3.0");
			if (dBVersion.CompareTo(version) < 0)
			{
				throw new InvalidOperationException("GetRecrawlProgress is unsupported in Crawl Databases older than " + version.ToString());
			}
		}
		try
		{
			new SqlDateTime(startTime);
		}
		catch (SqlTypeException ex)
		{
			throw new ArgumentException("Invalid Start Time! " + ex.ToString());
		}
		IList<SqlParameter> list = new List<SqlParameter>();
		list.Add(new SqlParameter("@TenantID", tenantID.Value));
		list.Add(new SqlParameter("@StartTime", startTime));
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandTimeout = 0;
		foreach (SqlParameter item2 in list)
		{
			sqlCommand.Parameters.Add(item2);
		}
		DataTable dataTable = ExecuteReaderOnAllCrawlStores(sqlCommand);
		if (dataTable != null)
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				totalCount += (int)dataTable.Rows[i]["TotalCount"];
				successesSinceTimeStamp += (int)dataTable.Rows[i]["SuccessesSinceTimeStamp"];
				errorsSinceTimeStamp += (int)dataTable.Rows[i]["ErrorsSinceTimeStamp"];
			}
		}
		else
		{
			ULS.SendTraceTag(4575946u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetRecrawlProgress GetRecrawlProgress unexpectedly returned a null DataTable.");
		}
	}

	internal bool ChangeCrawledItemStatus(int docID, int errorLevel, int errorID)
	{
		if (tenantID.HasValue)
		{
			Guid? tenantIDFromDocID = GetTenantIDFromDocID(docID);
			if (!tenantIDFromDocID.HasValue)
			{
				ULS.SendTraceTag(4253219u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.ChangeCrawledItemStatus Could not find document with docID {0}.", docID);
				return false;
			}
			if (tenantID.Value != tenantIDFromDocID.Value)
			{
				ULS.SendTraceTag(4253248u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.ChangeCrawledItemStatus Tenant {0} requested recrawl of document with doc ID {1} which is owned by tenant {2}", tenantID.Value, docID, tenantIDFromDocID.Value);
				return false;
			}
		}
		int? partitionIDFromDocID = GetPartitionIDFromDocID(docID);
		if (!partitionIDFromDocID.HasValue)
		{
			ULS.SendTraceTag(4253249u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.ChangeCrawledItemStatus:  Unable to find partition ID for doc ID {0}.", docID);
			return false;
		}
		SqlSession crawlDBSessionFromPartitionID = GetCrawlDBSessionFromPartitionID(partitionIDFromDocID.Value);
		if (crawlDBSessionFromPartitionID == null)
		{
			ULS.SendTraceTag(4253250u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.ChangeCrawledItemStatus failed to find crawl DB sesson for partition ID {0}.", partitionIDFromDocID);
			return false;
		}
		try
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = "dbo.proc_MSS_SetRecrawl";
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@DocID", SqlDbType.Int).Value = docID;
			sqlCommand.Parameters.Add("@ErrorID", SqlDbType.Int).Value = errorID;
			sqlCommand.Parameters.Add("@ErrorLevel", SqlDbType.Int).Value = errorLevel;
			crawlDBSessionFromPartitionID.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(4253251u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.ChangeCrawledItemStatus Caught SqlException when trying to execute proc_MSS_SetRecrawl. Exception information: {0}.", ex.ToString());
			return false;
		}
		return true;
	}

	public bool CheckIfItemRemoved(int docID)
	{
		if (tenantID.HasValue)
		{
			Guid? tenantIDFromDocID = GetTenantIDFromDocID(docID);
			if (!tenantIDFromDocID.HasValue)
			{
				ULS.SendTraceTag(4253252u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.CheckIfItemRemoved Could not find document with docID {0}.", docID);
				return false;
			}
			if (tenantID.Value != tenantIDFromDocID.Value)
			{
				ULS.SendTraceTag(4253253u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.CheckIfItemRemoved Tenant {0} requested remove status of document with doc ID {1} which is owned by tenant {2}", tenantID.Value, docID, tenantIDFromDocID.Value);
				return false;
			}
		}
		int? partitionIDFromDocID = GetPartitionIDFromDocID(docID);
		if (!partitionIDFromDocID.HasValue)
		{
			ULS.SendTraceTag(4253254u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.CheckIfItemRemoved:  Unable to find partition ID for doc ID {0}.", docID);
			return false;
		}
		SqlSession crawlDBSessionFromPartitionID = GetCrawlDBSessionFromPartitionID(partitionIDFromDocID.Value);
		if (crawlDBSessionFromPartitionID == null)
		{
			ULS.SendTraceTag(4253255u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.CheckIfItemRemoved failed to find crawl DB sesson for partition ID {0}.", partitionIDFromDocID);
			return false;
		}
		try
		{
			int errorId = 0;
			int errorLevel = 0;
			GetErrorFromHResult(-2147217977, out errorId, out errorLevel);
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = "dbo.proc_MSS_CheckIfItemRemoved";
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add("@DocID", SqlDbType.Int).Value = docID;
			sqlCommand.Parameters.Add("@DeletedErrorID", SqlDbType.Int).Value = errorId;
			crawlDBSessionFromPartitionID.ExecuteNonQuery(sqlCommand);
			if ((int)sqlCommand.Parameters["@ReturnValue"].Value == 1)
			{
				return true;
			}
			return false;
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(4253256u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.CheckIfItemRemoved Caught SqlException when trying to execute proc_MSS_CheckIfItemRemoved. Exception information: {0}.", ex.ToString());
			return false;
		}
	}

	private int? GetPartitionIDFromDocID(int docID)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetPartitionIDFromDocID");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@DocID", SqlDbType.Int).Value = docID;
		ParallelQuery parallelQuery = new ParallelQuery();
		DataTable dataTable = parallelQuery.ExecuteReader(ssa.CrawlStores, sqlCommand);
		if (dataTable.Rows == null || dataTable.Rows.Count == 0)
		{
			return null;
		}
		if (dataTable.Rows.Count > 1)
		{
			ULS.SendTraceTag(4253258u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetPartitionIDFromDocID:  ERROR - Doc ID {0} returned {1} documents.  Expected only one.", docID, dataTable.Rows.Count.ToString());
			return null;
		}
		DataRow dataRow = dataTable.Rows[0];
		if (dataRow == null)
		{
			ULS.SendTraceTag(4253260u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlLog.GetPartitionIDFromDocID:  Doc ID {0} returned a data table containing a row that was null.", docID);
			return null;
		}
		return int.Parse(dataRow["PartitionID"].ToString());
	}

	private Guid? GetTenantIDFromDocID(int docID)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetTenantIDFromDocID");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@DocID", SqlDbType.Int).Value = docID;
		ParallelQuery parallelQuery = new ParallelQuery();
		DataTable dataTable = parallelQuery.ExecuteReader(ssa.CrawlStores, sqlCommand);
		if (dataTable.Rows.Count > 1)
		{
			ULS.SendTraceTag(4253262u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.DoesTenantOwnDocID:  ERROR - Doc ID {0} returned {1} documents.  Expected only one.", docID, dataTable.Rows.Count.ToString());
			return null;
		}
		if (dataTable.Rows.Count == 0)
		{
			return null;
		}
		DataRow dataRow = dataTable.Rows[0];
		if (dataRow == null)
		{
			ULS.SendTraceTag(4253264u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlLog.DoesTenantOwnDocID:  Doc ID {0} returned a data table containing a row that was null.", docID);
			return null;
		}
		return Guid.Parse(dataRow["TenantID"].ToString());
	}

	private SqlSession GetCrawlDBSessionFromPartitionID(int partitionID)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			return null;
		}
		if (cachedPartitionsMap == null)
		{
			cachedPartitionsMap = GetPartitionIDToCrawlStoreMap();
		}
		if (!cachedPartitionsMap.ContainsKey(partitionID))
		{
			return null;
		}
		Guid guid = cachedPartitionsMap[partitionID];
		SqlSession sqlSession = null;
		try
		{
			CrawlStore crawlStore = ssa.CrawlStores[guid];
			SearchGathererDatabase database = crawlStore.Database;
			if ((SPPersistedObject)(object)database == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(4253265u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawlDBSessionByPartitionID : Found CrawlStore with ID {0} for partition ID {1} but database was null.", guid, partitionID);
				return null;
			}
			sqlSession = database.SqlSession;
			if (sqlSession == null)
			{
				ULS.SendTraceTag(4253266u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawlDBSessionByPartitionID : Found CrawlStore with ID {0} for partition ID {1} but SqlSession was null.", guid, partitionID);
				return null;
			}
			return sqlSession;
		}
		catch (KeyNotFoundException ex)
		{
			ULS.SendTraceTag(4253267u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetCrawlDBSessionByPartitionID : Caught KeyNotFoundException for partition ID {0} '{1}'", partitionID, ex.Message);
			return null;
		}
	}

	private void GetErrorFromHResult(int hr, out int errorId, out int errorLevel)
	{
		errorId = 0;
		errorLevel = 0;
		SqlSession sqlSession = ssa.SearchAdminDatabase.SqlSession;
		if (sqlSession == null)
		{
			ULS.SendTraceTag(4253268u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetErrorFromHResult failed to find Admin DB sesson.");
			return;
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = "dbo.proc_MSS_GetError";
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@hrResult", SqlDbType.Int).Value = hr;
		sqlCommand.Parameters.Add("@ErrorID", SqlDbType.Int).Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@ErrorLevel", SqlDbType.Int).Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@MarkDelete", SqlDbType.Bit).Direction = ParameterDirection.Output;
		sqlSession.ExecuteNonQuery(sqlCommand);
		errorId = (int)sqlCommand.Parameters["@ErrorID"].Value;
		errorLevel = (int)sqlCommand.Parameters["@ErrorLevel"].Value;
	}

	private TimeSpan GetTargetCrawlDuration(Schedule schedule)
	{
		if (schedule == null)
		{
			throw new ArgumentNullException("schedule");
		}
		if (schedule is DailySchedule)
		{
			DailySchedule dailySchedule = schedule as DailySchedule;
			if (dailySchedule.DaysInterval == 1)
			{
				if (dailySchedule.RepeatDuration < MinutesInDay)
				{
					return TimeSpan.MaxValue;
				}
				return new TimeSpan(0, dailySchedule.RepeatInterval, 0);
			}
			if (dailySchedule.RepeatInterval > 0)
			{
				return TimeSpan.MaxValue;
			}
			return new TimeSpan(dailySchedule.DaysInterval, 0, 0, 0);
		}
		if (schedule is WeeklySchedule)
		{
			WeeklySchedule weeklySchedule = schedule as WeeklySchedule;
			if (weeklySchedule.DaysOfWeek != DaysOfWeek.Sunday && weeklySchedule.DaysOfWeek != DaysOfWeek.Monday && weeklySchedule.DaysOfWeek != DaysOfWeek.Tuesday && weeklySchedule.DaysOfWeek != DaysOfWeek.Wednesday && weeklySchedule.DaysOfWeek != DaysOfWeek.Thursday && weeklySchedule.DaysOfWeek != DaysOfWeek.Friday && weeklySchedule.DaysOfWeek != DaysOfWeek.Saturday)
			{
				return TimeSpan.MaxValue;
			}
			if (weeklySchedule.RepeatInterval > 0)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(weeklySchedule.WeeksInterval * DaysInWeek, 0, 0, 0);
		}
		return TimeSpan.MaxValue;
	}

	private Dictionary<int, TimeSpan> GetLastCrawlDurations()
	{
		string cmdText = "proc_MSS_GetLastCrawlStartAndEndTimes";
		Dictionary<int, TimeSpan> dictionary = new Dictionary<int, TimeSpan>();
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlSession sqlSession = ssa.SearchAdminDatabase.SqlSession;
		using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
		{
			while (sqlDataReader.Read())
			{
				int @int = sqlDataReader.GetInt32(0);
				DateTime dateTime = sqlDataReader.GetDateTime(1);
				DateTime dateTime2 = sqlDataReader.GetDateTime(2);
				if (!dictionary.ContainsKey(@int))
				{
					dictionary.Add(@int, dateTime2 - dateTime);
				}
			}
		}
		ULS.SendTraceTag(4253270u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "", sqlCommand.CommandText);
		return dictionary;
	}

	private Dictionary<int, TimeSpan> GetAverageCrawlDurations(int numberOfDays)
	{
		string cmdText = "proc_MSS_GetRecentCrawlStartAndEndTimes";
		Dictionary<int, List<TimeSpan>> dictionary = new Dictionary<int, List<TimeSpan>>();
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@NumDays", numberOfDays));
			SqlSession sqlSession = ssa.SearchAdminDatabase.SqlSession;
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
			{
				while (sqlDataReader.Read())
				{
					int @int = sqlDataReader.GetInt32(0);
					sqlDataReader.GetInt32(1);
					DateTime dateTime = sqlDataReader.GetDateTime(2);
					DateTime dateTime2 = sqlDataReader.GetDateTime(3);
					if (!dictionary.ContainsKey(@int))
					{
						dictionary.Add(@int, new List<TimeSpan>());
					}
					dictionary[@int].Add(dateTime2 - dateTime);
				}
			}
			ULS.SendTraceTag(4253271u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "", sqlCommand.CommandText);
		}
		Dictionary<int, TimeSpan> dictionary2 = new Dictionary<int, TimeSpan>();
		foreach (KeyValuePair<int, List<TimeSpan>> item in dictionary)
		{
			TimeSpan timeSpan = default(TimeSpan);
			foreach (TimeSpan item2 in item.Value)
			{
				timeSpan += item2;
			}
			dictionary2.Add(value: new TimeSpan(timeSpan.Ticks / item.Value.Count), key: item.Key);
		}
		return dictionary2;
	}

	private Dictionary<int, string> GetHostsByPrefix(string hostNamePrefix)
	{
		string cmdText = "proc_MSS_GetHostsByPrefix";
		if (hostNamePrefix == null)
		{
			hostNamePrefix = string.Empty;
		}
		if (!hostNamePrefix.EndsWith("%"))
		{
			hostNamePrefix += "%";
		}
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		if ((SPPersistedObject)(object)ssa != (SPPersistedObject)null)
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@HostNamePrefix", hostNamePrefix));
			SqlSession sqlSession = ssa.SearchAdminDatabase.SqlSession;
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
			{
				while (sqlDataReader.Read())
				{
					dictionary.Add(sqlDataReader.GetInt32(0), sqlDataReader.GetString(1));
				}
			}
			ULS.SendTraceTag(4253272u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "", sqlCommand.CommandText);
		}
		return dictionary;
	}

	private int GetHostID(string hostName)
	{
		if (string.IsNullOrEmpty(hostName))
		{
			return -1;
		}
		string cmdText = "SELECT HostID FROM MSSCrawlAdminHostList where HostName = @HostName";
		int result = -1;
		if ((SPPersistedObject)(object)ssa != (SPPersistedObject)null)
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.Parameters.Add(new SqlParameter("@HostName", hostName));
			SqlSession sqlSession = ssa.SearchAdminDatabase.SqlSession;
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
			{
				while (sqlDataReader.Read())
				{
					result = sqlDataReader.GetInt32(0);
				}
			}
			ULS.SendTraceTag(4253273u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "", sqlCommand.CommandText);
		}
		return result;
	}

	private IDictionary<int, string> GetHosts()
	{
		string cmdText = "SELECT HostID, HostName FROM MSSCrawlAdminHostList";
		IDictionary<int, string> dictionary = new Dictionary<int, string>();
		if ((SPPersistedObject)(object)ssa != (SPPersistedObject)null)
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			SqlSession sqlSession = ssa.SearchAdminDatabase.SqlSession;
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
			{
				while (sqlDataReader.Read())
				{
					if (sqlDataReader.GetValue(0) != null && sqlDataReader.GetValue(1) != null)
					{
						dictionary.Add((int)sqlDataReader.GetValue(0), (string)sqlDataReader.GetValue(1));
					}
				}
			}
			ULS.SendTraceTag(4253274u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "", sqlCommand.CommandText);
		}
		return dictionary;
	}

	private IDictionary<int, MasterPartition> GetMasterPartitions()
	{
		string cmdText = "SELECT MasterPartitionID, PartitionName, Partitions, HostID FROM MSSCrawlMasterPartitions";
		IDictionary<int, MasterPartition> dictionary = new Dictionary<int, MasterPartition>();
		if ((SPPersistedObject)(object)ssa != (SPPersistedObject)null)
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			SqlSession sqlSession = ssa.SearchAdminDatabase.SqlSession;
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
			{
				while (sqlDataReader.Read())
				{
					MasterPartition masterPartition = new MasterPartition();
					masterPartition.ID = sqlDataReader.GetInt32(0);
					masterPartition.Name = sqlDataReader.GetString(1);
					masterPartition.Partitions = sqlDataReader.GetInt32(2);
					masterPartition.HostID = sqlDataReader.GetInt32(3);
					dictionary.Add(masterPartition.ID, masterPartition);
				}
			}
			ULS.SendTraceTag(4253275u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "", sqlCommand.CommandText);
		}
		return dictionary;
	}

	private IDictionary<int, Guid> GetPartitionIDToCrawlStoreMap()
	{
		List<Partition> partitions = GetPartitions();
		IDictionary<int, Guid> dictionary = new Dictionary<int, Guid>();
		foreach (Partition item in partitions)
		{
			if (!dictionary.ContainsKey(item.PartitionID))
			{
				dictionary.Add(item.PartitionID, item.CrawlStoreID);
			}
		}
		return dictionary;
	}

	private List<Partition> GetPartitions()
	{
		string cmdText = "SELECT PartitionID, CrawlStoreID FROM MSSCrawlPartitions WITH (NOLOCK)";
		List<Partition> list = new List<Partition>();
		if ((SPPersistedObject)(object)ssa != (SPPersistedObject)null)
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			SqlSession sqlSession = ssa.SearchAdminDatabase.SqlSession;
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
			{
				while (sqlDataReader.Read())
				{
					Partition partition = new Partition();
					partition.PartitionID = sqlDataReader.GetInt32(0);
					string text = sqlDataReader.GetString(1);
					Guid result = default(Guid);
					if (!Guid.TryParse(text, out result))
					{
						ULS.SendTraceTag(4253276u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.GetPartitions : Unable to parse crawl store ID string '{0}' to Guid.", text);
					}
					else
					{
						partition.CrawlStoreID = result;
						list.Add(partition);
					}
				}
			}
			ULS.SendTraceTag(4253277u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "", sqlCommand.CommandText);
		}
		return list;
	}

	private List<sSubmitDocument> GetAzureServiceDeletes(List<int> docIDs, Guid? tenantIDOverride)
	{
		List<sSubmitDocument> list = new List<sSubmitDocument>(docIDs.Count);
		foreach (int docID in docIDs)
		{
			using SqlCommand sqlCommand = new SqlCommand("SELECT * FROM TVF_MSSCrawlURL_DocID(@DocID)");
			sqlCommand.Parameters.Add(new SqlParameter("@DocId", docID));
			DataTable dataTable = ExecuteReaderOnAllCrawlStores(sqlCommand);
			if (dataTable != null)
			{
				if (dataTable.Rows.Count != 1)
				{
					ULS.SendTraceTag(19215443u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Found multiple entries for document {0} in the crawl log.", docID);
					return list;
				}
				sSubmitDocument item = new sSubmitDocument
				{
					DocID = (uint)docID
				};
				if (tenantIDOverride.HasValue)
				{
					item.TenantID = tenantIDOverride.Value.ToString("D").ToUpperInvariant();
				}
				else
				{
					item.TenantID = ((Guid)dataTable.Rows[0]["TenantID"]).ToString("D").ToUpperInvariant();
				}
				item.Operation = 1u;
				item.Priority = 0u;
				item.SPOIndexTypeName = (string)dataTable.Rows[0]["SPOIndexTypeName"];
				item.IsExternalContent = ssa.CloudIndex;
				string text = (string)dataTable.Rows[0]["AccessURL"];
				if (((byte)dataTable.Rows[0]["EndPathFlag"] & 1) > 0)
				{
					text += '/';
				}
				item.DocIDString = text;
				list.Add(item);
			}
		}
		return list;
	}

	private List<int> RemoveDocumentsFromSearchResultsCSS(List<int> docIDsToRemove, out bool timedOut)
	{
		timedOut = false;
		string empty = string.Empty;
		try
		{
			object property = ssa.GetProperty(FlowRegistryKeyName);
			if (property == null)
			{
				ULS.SendTraceTag(4253192u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "CrawlLog.RemoveDocumentsFromSearchResults: Property {0} found but received null value.", FlowRegistryKeyName);
				return docIDsToRemove;
			}
			empty = property.ToString();
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(4253193u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "CrawlLog.RemoveDocumentsFromSearchResults: Property {0} does not exist. Exception: {1}", FlowRegistryKeyName, ex.ToString());
			return docIDsToRemove;
		}
		string empty2 = string.Empty;
		try
		{
			object property2 = ssa.GetProperty(ContentDistributorRegistryKeyName);
			if (property2 == null)
			{
				ULS.SendTraceTag(4253194u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "CrawlLog.RemoveDocumentsFromSearchResults: Property {0} found but received null value.", ContentDistributorRegistryKeyName);
				return docIDsToRemove;
			}
			empty2 = property2.ToString();
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendTraceTag(4253195u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "CrawlLog.RemoveDocumentsFromSearchResults: Property {0} does not exist. Exception: {1}", ContentDistributorRegistryKeyName, ex2.ToString());
			return docIDsToRemove;
		}
		if (!searchResultRemovalCallbackTimeoutInSeconds.HasValue)
		{
			searchResultRemovalCallbackTimeoutInSeconds = DefaultSearchResultRemovalCallbackTimeoutInSeconds;
			try
			{
				searchResultRemovalCallbackTimeoutInSeconds = RebalancerUtil.GetPropertyWriteDefaultIfNotFound(ssa, SearchResultRemovalCallbackTimeoutInSecondsPropertyName, DefaultSearchResultRemovalCallbackTimeoutInSeconds);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(16868945u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "CrawlLog.RemoveDocumentsFromSearchResults: Unable to read SSA property {0}. Using default. {1}", SearchResultRemovalCallbackTimeoutInSecondsPropertyName, ex3.ToString());
			}
		}
		int errorId = 0;
		int errorLevel = 0;
		GetErrorFromHResult(-2147217977, out errorId, out errorLevel);
		CSSFeedersManager cSSFeedersManager = new CSSFeedersManager();
		SearchResultRemovalCallback searchResultRemovalCallback = new SearchResultRemovalCallback(docIDsToRemove, errorId, errorLevel, this);
		List<int> list = new List<int>();
		try
		{
			cSSFeedersManager.Init(empty2, searchResultRemovalCallback, DefaultNumberOfCSSFeeders, DefaultNumberOfCSSFeedersPerCPU, -1, 1.0, string.Empty);
			foreach (int item in docIDsToRemove)
			{
				string strDocID = $"ssic://{item.ToString()}";
				cSSFeedersManager.CreateDocument(item, strDocID);
				cSSFeedersManager.SetProperty(item, strDocID, "Empty", 8, "Empty");
				cSSFeedersManager.SubmitDocument(item, strDocID, 1, empty, 0);
			}
			TimeSpan timeSpan = new TimeSpan(0, 0, searchResultRemovalCallbackTimeoutInSeconds.Value);
			DateTime utcNow = DateTime.UtcNow;
			cSSFeedersManager.Ping(bGCCollect: false);
			while (!searchResultRemovalCallback.Complete)
			{
				Thread.Sleep(SearchResultRemovalCallbackPollSleepTimeInMillis);
				cSSFeedersManager.Ping(bGCCollect: false);
				TimeSpan timeSpan2 = DateTime.UtcNow - utcNow;
				if (timeSpan2 > timeSpan)
				{
					ULS.SendTraceTag(4253196u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.RemoveDocumentsFromSearchResults: Waiting for callbacks from CTS took longer than our timeout limit of {0}. Abandoning all outstanding documents.", timeSpan.ToString());
					timedOut = true;
					break;
				}
			}
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(4253197u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.RemoveDocumentsFromSearchResults: Exception caught while submitting document deletes to CTS. Exception: {0}", ex4.ToString());
		}
		finally
		{
			lock (searchResultRemovalCallback.CallbackLock)
			{
				StringBuilder stringBuilder = new StringBuilder();
				list = searchResultRemovalCallback.IncompleteDocuments();
				foreach (int item2 in list)
				{
					string text = $"ssic://{item2.ToString()}";
					cSSFeedersManager.AbandonDocument(item2, text);
					stringBuilder.AppendFormat(" {0}", text);
				}
				ULS.SendTraceTag(4253198u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlLog.RemoveDocumentsFromSearchResults: Abandoned documents: {0} Timed out: {1}", stringBuilder.ToString(), timedOut.ToString());
			}
			cSSFeedersManager.Shutdown();
		}
		List<int> failedRemovals = searchResultRemovalCallback.FailedRemovals;
		foreach (int item3 in docIDsToRemove)
		{
			if (list.Contains(item3))
			{
				failedRemovals.Add(item3);
			}
		}
		return failedRemovals;
	}

	private List<int> RemoveDocumentsFromSearchResultsSCS(List<int> docIDsToRemove, out bool timedOut)
	{
		timedOut = false;
		string text = ((!ssa.CloudIndex) ? (ssa.TryGetProperty(SPOServiceTenantKeyName) as string) : (ssa.TryGetProperty(HybridTenantIDKeyName) as string));
		List<sSubmitDocument> azureServiceDeletes = GetAzureServiceDeletes(docIDsToRemove, ssa.CloudIndex ? new Guid?(Guid.Parse(text)) : ((Guid?)null));
		if (azureServiceDeletes.Count != docIDsToRemove.Count)
		{
			ULS.SendTraceTag(19215444u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to resolve all documents requesting removal based on the crawl log. Requested: {0}, Resolved: {1}", string.Join(",", docIDsToRemove), string.Join(",", azureServiceDeletes.Select((sSubmitDocument d) => d.DocID)));
			return docIDsToRemove;
		}
		string text2 = ssa.TryGetProperty(PushServiceLocationKeyName) as string;
		string text3 = ssa.TryGetProperty(ContentFarmIdKeyName) as string;
		string text4 = ssa.TryGetProperty(AuthRealmKeyName) as string;
		string text5 = ssa.TryGetProperty(PortalURLKeyName) as string;
		string text6 = ssa.TryGetProperty(TestIdKeyName) as string;
		ULS.SendTraceTag(19215445u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Initializing AzureServiceProxy with AuthRealm: {0} ServiceTenant: {1} PortalURL: {2} AzureService: {3} ContentFarmId: {4} TestId: {5}", text4, text, text5, text2, text3, text6);
		AzureServiceProxy azureServiceProxy = new AzureServiceProxy();
		sDocumentResult[] results = new sDocumentResult[docIDsToRemove.Count];
		sAzureRequestInfo RequestInfo = default(sAzureRequestInfo);
		ulong num = azureServiceProxy.SubmitDocuments(text2, text4, text, text3, text5, text6, string.Empty, string.Empty, allowUnencryptedSubmit: true, azureServiceDeletes.ToArray(), out results, out RequestInfo);
		if (num != 0)
		{
			ULS.SendTraceTag(19215446u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Failed to submit request to remove documents from search results to SCS. Error code: {0}, Documents requested: {1}", num, string.Join(",", docIDsToRemove));
			return docIDsToRemove;
		}
		int errorId = 0;
		int errorLevel = 0;
		GetErrorFromHResult(-2147217977, out errorId, out errorLevel);
		List<int> list = new List<int>();
		for (int num2 = 0; num2 < docIDsToRemove.Count; num2++)
		{
			int num3 = docIDsToRemove[num2];
			if (results[num2].DocErrorID == 0)
			{
				if (!ChangeCrawledItemStatus(num3, errorLevel, errorId))
				{
					ULS.SendTraceTag(19215447u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to update status for document with ID {0} in the crawl log", num3);
					list.Add(num3);
				}
			}
			else
			{
				ULS.SendTraceTag(19215448u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Delete for document with ID {0} failed with error {1}", num3, results[num2].DocErrorID);
				list.Add(num3);
			}
		}
		return list;
	}
}
