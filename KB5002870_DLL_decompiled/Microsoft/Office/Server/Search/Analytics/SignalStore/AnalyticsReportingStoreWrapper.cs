using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class AnalyticsReportingStoreWrapper : ISignalStorePartition
{
	private static readonly Cache<Guid, bool> Cache = new Cache<Guid, bool>();

	private static object CacheLock = new object();

	private readonly TimeSpan cacheValidTimeSpan = new TimeSpan(1, 0, 0);

	private AnalyticsReportingStore AnalyticsReportingStore { get; set; }

	public string DatabaseConnectionString => AnalyticsReportingStore.DatabaseConnectionString;

	public bool IsValid
	{
		get
		{
			bool flag = false;
			lock (CacheLock)
			{
				return Cache.Lookup(AnalyticsReportingStore.Id, isValid, invalidate: false, cacheValidTimeSpan);
			}
		}
	}

	public AnalyticsReportingStoreWrapper(AnalyticsReportingStore analyticsReportingStore)
	{
		AnalyticsReportingStore = analyticsReportingStore;
	}

	public void ExecuteNonQuery(SqlCommand command)
	{
		AnalyticsReportingStore.Database.SqlSession.ExecuteNonQuery(command);
	}

	public IDataReader ExecuteReader(SqlCommand command)
	{
		return AnalyticsReportingStore.Database.SqlSession.ExecuteReader(command);
	}

	public string GetDatabaseName()
	{
		return ((SPPersistedObject)AnalyticsReportingStore.Database).Name;
	}

	public int ExecuteNonQueryWithTimeout(SqlCommand command, int timeoutInSeconds)
	{
		SqlSession session = SqlSession.GetSession(((SPDatabase)AnalyticsReportingStore.Database).DatabaseConnectionString);
		session.MinimumCommandTimeout = timeoutInSeconds;
		command.CommandTimeout = timeoutInSeconds;
		return session.ExecuteNonQuery(command);
	}

	private bool isValid(Guid dbId)
	{
		SPScaleOutDatabaseDataRange dataRange = AnalyticsReportingStore.Database.GetDataRange();
		if (dataRange != null)
		{
			ULS.SendTraceTag(5260827u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The following range is retrieved for partition [name:{0} id:{1}] while constructing the database map: {2}.", new object[3]
			{
				AnalyticsReportingStore.Name,
				AnalyticsReportingStore.Id,
				dataRange.ToLogString()
			}));
			dataRange.TrimStaleSubRanges();
			int num = SPScaleOutDatabaseMap.CompareCompositeKey(dataRange.RangeStart, dataRange.RangeEnd);
			if (num < 0)
			{
				return true;
			}
		}
		ULS.SendTraceTag(5260828u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not find a valid range for partition [name:{0} id:{1}]", new object[2] { AnalyticsReportingStore.Name, AnalyticsReportingStore.Id }));
		return false;
	}
}
