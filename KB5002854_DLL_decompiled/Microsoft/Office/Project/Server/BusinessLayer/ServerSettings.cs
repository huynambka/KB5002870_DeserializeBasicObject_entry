using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Caching;
using System.Threading;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class ServerSettings
{
	private static ReaderWriterLockSlim s_webAdminChangeNotificationLock = new ReaderWriterLockSlim();

	private static Action<Guid, WebAdminDataSet.WebAdminRow> s_onWebAdminDataSetLoaded = null;

	private static Func<IPlatformContext, Guid?, WebAdminDataSet> s_synchronousDataProvider = SynchronousDataProvider;

	private static Func<IPlatformContext, ISqlBatchRequest, Guid?, BatchResultForQuery<WebAdminDataSet>> s_asynchronousDataProvider = AsynchronousDataProvider;

	public static WebAdminDataSet GetSettings(IPlatformContext context)
	{
		return GetSettingsInternal(context, null);
	}

	public static ReadOnlyServerSettings GetReadOnlySettings(IPlatformContext context)
	{
		return new ReadOnlyServerSettings(GetSettingsInternal(context, null, forReadOnlySettings: true));
	}

	public static void AttachCacheRefreshToBatch(IPlatformContext context, ISqlBatchRequest batchRequest)
	{
		GetSettingsInternal(context, batchRequest);
	}

	private static WebAdminDataSet GetSettingsInternal(IPlatformContext context, ISqlBatchRequest batchRequest, bool forReadOnlySettings = false)
	{
		try
		{
			string settingsCacheKey = GetSettingsCacheKey(context.SiteId);
			WebAdminDataSet webAdminDataSet = PSMemoryCache.Default.Get(settingsCacheKey) as WebAdminDataSet;
			string correlationCacheKey = GetCorrelationCacheKey(context.SiteId, context.ContextInfo.UlsCorrelationUid);
			if (webAdminDataSet != null && !string.IsNullOrEmpty(correlationCacheKey) && PSMemoryCache.Default.Get(correlationCacheKey) != null)
			{
				ULS.SendTraceTag(5648664u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "ServerSettings: returning cached settings; no freshness check");
				return CopyWebAdminDataSet(webAdminDataSet, forReadOnlySettings);
			}
			Guid? guid = webAdminDataSet?.WebAdmin[0].Field<Guid>("WADMIN_SETTINGS_VERSION");
			if (batchRequest == null)
			{
				WebAdminDataSet databaseDS = s_synchronousDataProvider(context, guid);
				ProcessQueryResults(context.SiteId, context.ContextInfo.UlsCorrelationUid, context.Dal, () => databaseDS);
				return CopyWebAdminDataSet((databaseDS.WebAdmin.Count != 0) ? databaseDS : webAdminDataSet, forReadOnlySettings);
			}
			BatchResultForQuery<WebAdminDataSet> asyncDS = s_asynchronousDataProvider(context, batchRequest, guid);
			batchRequest.AddSecondaryCallback(delegate
			{
				ProcessQueryResults(context.SiteId, context.ContextInfo.UlsCorrelationUid, context.Dal, () => asyncDS.DataSet);
			});
			return null;
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(6381665u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, "Got exception while getting admin settings. Exception was : {0}", ex);
			ThrowProjectInstanceNotFoundExceptionIfInstanceNotFound(ex);
			throw;
		}
	}

	private static WebAdminDataSet CopyWebAdminDataSet(WebAdminDataSet ds, bool forReadOnlySettings)
	{
		if (forReadOnlySettings)
		{
			return ds;
		}
		WebAdminDataSet webAdminDataSet = new WebAdminDataSet();
		DataColumnCollection columns = webAdminDataSet.WebAdmin.Columns;
		foreach (DataColumn column in ds.WebAdmin.Columns)
		{
			if (!columns.Contains(column.ColumnName))
			{
				columns.Add(column.ColumnName, column.DataType);
			}
		}
		WebAdminDataSet.WebAdminRow webAdminRow = webAdminDataSet.WebAdmin.NewWebAdminRow();
		foreach (DataColumn column2 in ds.WebAdmin.Columns)
		{
			webAdminRow[column2.ColumnName] = ds.WebAdmin[0][column2];
		}
		webAdminDataSet.WebAdmin.AddWebAdminRow(webAdminRow);
		webAdminDataSet.AcceptChanges();
		return webAdminDataSet;
	}

	private static void ProcessQueryResults(Guid siteId, Guid ulsCorrelationUid, IProjectServerSqlSessionProvider sessionProvider, Func<WebAdminDataSet> datasetFactory)
	{
		WebAdminDataSet webAdminDataSet = datasetFactory();
		string correlationCacheKey = GetCorrelationCacheKey(siteId, ulsCorrelationUid);
		if (!string.IsNullOrEmpty(correlationCacheKey))
		{
			ULS.SendTraceTag(5648666u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "ServerSettings: remembering freshness check for correlation {0}, siteId {1}", ULS.CorrelationGetVisibleID(), siteId);
			PSMemoryCache.Default.Set(correlationCacheKey, true, new CacheItemPolicy
			{
				AbsoluteExpiration = DateTimeOffset.UtcNow.AddSeconds(30.0)
			});
		}
		if (webAdminDataSet.WebAdmin.Count != 0)
		{
			ULS.SendTraceTag(5648667u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "ServerSettings: caching server settings for siteId {0}", siteId);
			string settingsCacheKey = GetSettingsCacheKey(siteId);
			PSMemoryCache.Default.Set(settingsCacheKey, webAdminDataSet, new CacheItemPolicy
			{
				SlidingExpiration = TimeSpan.FromHours(24.0)
			});
			FireUpdateEvent(siteId, webAdminDataSet.WebAdmin[0]);
		}
		else
		{
			ULS.SendTraceTag(5648668u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "ServerSettings: freshness check confirms we have the latest for siteId {0}", siteId);
		}
	}

	public static void ClearCacheForSite(Guid siteId)
	{
		ULS.SendTraceTag(5648669u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "ServerSettings: clearing cache for siteId {0}", siteId);
		PSMemoryCache.Default.Remove(GetSettingsCacheKey(siteId));
	}

	private static string GetSettingsCacheKey(Guid siteId)
	{
		return "MSP_WEB_ADMIN " + siteId;
	}

	private static string GetCorrelationCacheKey(Guid siteId, Guid ulsCorrelationUid)
	{
		if (!(ulsCorrelationUid != Guid.Empty))
		{
			return null;
		}
		return string.Concat("MSP_WEB_ADMIN ", siteId, " correlation ", ulsCorrelationUid);
	}

	public static void RegisterUpdateEventHandler(Action<Guid, WebAdminDataSet.WebAdminRow> handler)
	{
		using (new WriteLockWith(s_webAdminChangeNotificationLock))
		{
			if (s_onWebAdminDataSetLoaded == null)
			{
				s_onWebAdminDataSetLoaded = handler;
			}
			else
			{
				s_onWebAdminDataSetLoaded = (Action<Guid, WebAdminDataSet.WebAdminRow>)Delegate.Combine(s_onWebAdminDataSetLoaded, handler);
			}
		}
	}

	private static void FireUpdateEvent(Guid siteId, WebAdminDataSet.WebAdminRow dr)
	{
		using (new ReadLockWith(s_webAdminChangeNotificationLock))
		{
			if (s_onWebAdminDataSetLoaded != null)
			{
				dr = CopyWebAdminDataSet((WebAdminDataSet)dr.Table.DataSet, forReadOnlySettings: false).WebAdmin[0];
				s_onWebAdminDataSetLoaded(siteId, dr);
			}
		}
	}

	internal static void SetUnitTestDataSources(Func<IPlatformContext, Guid?, WebAdminDataSet> synchronousDataProvider, Func<IPlatformContext, ISqlBatchRequest, Guid?, BatchResultForQuery<WebAdminDataSet>> asynchronousDataProvider)
	{
		s_synchronousDataProvider = synchronousDataProvider;
		s_asynchronousDataProvider = asynchronousDataProvider;
	}

	private static WebAdminDataSet SynchronousDataProvider(IPlatformContext context, Guid? version)
	{
		return context.Dal.Operational.Admin.GetAllWebAdminSettingsIfChanged(version);
	}

	private static BatchResultForQuery<WebAdminDataSet> AsynchronousDataProvider(IPlatformContext context, ISqlBatchRequest batchRequest, Guid? version)
	{
		return context.Dal.Operational.Admin.GetAllWebAdminSettingsIfChanged(batchRequest, version);
	}

	public static void ThrowProjectInstanceNotFoundExceptionIfInstanceNotFound(SqlException ex)
	{
		if (PSSqlError.GetErrorCode(ex) == PSSqlErrorCode.NoRowInAdminTable)
		{
			string text = $"No rows in MSP_WEB_ADMIN table for the site collection. Possibly PWA was not provisioned or it is deleted.";
			ULS.SendTraceTag(6381666u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.High, text);
			throw new ProjectInstanceNotFoundException(text);
		}
	}
}
