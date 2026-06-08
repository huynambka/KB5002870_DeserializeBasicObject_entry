using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.Ceres.Common.Utils.Net;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class AnalyticsReportingApi
{
	private class PendingDeletesBatchResult
	{
		internal List<AnalyticsDataPendingDelete> itemList;

		internal byte[] lastPartitionId;
	}

	internal const int MaxItemUriLength = 4000;

	internal const int MaxBatchSize = 1000;

	private const int EVENTDEFINITIONS_MAXLENGTH = 8000;

	private const int FILTERS_MAXLENGTH = 8000;

	internal const int AggregationLevel_Tenant = 1;

	internal const int AggregationLevel_Global = 2;

	internal const int MaxCompositePartitionKey = 32;

	private const int ErrorCodeMappingError = -1000;

	internal const int Scope_None = 0;

	internal const int Scope_Site = 1;

	private SearchServiceApplication m_searchApp;

	private SPPartitionOptions m_partitionOptions;

	internal static readonly Guid MaxGuid = new Guid("FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF");

	private static readonly string NullGuid = Guid.Empty.ToString("D");

	private static DateTime BaseDateTime = new DateTime(1900, 1, 1);

	internal SPPartitionOptions PartitionOptions => m_partitionOptions;

	public AnalyticsReportingApi(SearchServiceApplication searchApplication)
	{
		m_searchApp = searchApplication;
		m_partitionOptions = SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)m_searchApp);
	}

	private static SPScaleOutDatabaseQueryErrorCode GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(SqlDataReader reader)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (reader.Read() && reader.FieldCount == 1)
		{
			SPScaleOutDatabaseQueryErrorCode result = ((reader.GetInt32(0) == -1000) ? SPScaleOutDatabaseQueryErrorCode.MappingError : SPScaleOutDatabaseQueryErrorCode.None);
			reader.NextResult();
			return result;
		}
		ULS.SendTraceTag(909388u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "Query does not return a result with scale-db map error code.");
		throw new SPException("The query does not return a result with scale-db map error code");
	}

	private static SPScaleOutDatabaseQueryErrorCode GetScaleOutDatabaseQueryErrorCode(SqlParameter errorCodeParameter)
	{
		if (errorCodeParameter.Value != null)
		{
			return ((int)errorCodeParameter.Value == -1000) ? SPScaleOutDatabaseQueryErrorCode.MappingError : SPScaleOutDatabaseQueryErrorCode.None;
		}
		return SPScaleOutDatabaseQueryErrorCode.None;
	}

	private static void SPScaleOutAddDefaultRangeParameters(SPSqlCommand cmd)
	{
		SqlParameter sqlParameter = cmd.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 32);
		sqlParameter.Value = null;
		sqlParameter.Direction = ParameterDirection.InputOutput;
		SqlParameter sqlParameter2 = cmd.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 32);
		sqlParameter2.Value = null;
		sqlParameter2.Direction = ParameterDirection.InputOutput;
	}

	private static void AdjustIdsForTenantRollup(Guid tenantId, ref Guid siteId, ref string itemId)
	{
		if (siteId == tenantId && siteId == SPServiceApplicationUtilities.DefaultPartitionId)
		{
			siteId = Guid.Empty;
			if (Guid.TryParse(itemId, out var result) && result == SPServiceApplicationUtilities.DefaultPartitionId)
			{
				itemId = NullGuid;
			}
		}
	}

	private static int GetDaySlot(DateTime date)
	{
		return date.Date.Subtract(BaseDateTime).Days % 15;
	}

	private static int GetMonthSlot(DateTime date)
	{
		return ((date.Date.Year - BaseDateTime.Year) * 12 + date.Date.Month - BaseDateTime.Month) % 37;
	}

	private static void GetTenantAndSiteFromReader(SqlDataReader reader, out Guid rawTenantId, out Guid tenantId, out Guid siteId)
	{
		byte[] src = (byte[])reader["PartitionId"];
		byte[] array = new byte[16];
		byte[] array2 = new byte[16];
		Buffer.BlockCopy(src, 0, array, 0, 16);
		Buffer.BlockCopy(src, 16, array2, 0, 16);
		rawTenantId = new Guid(array);
		if (rawTenantId == SPServiceApplicationUtilities.DefaultPartitionId)
		{
			tenantId = Guid.Empty;
		}
		else
		{
			tenantId = rawTenantId;
		}
		siteId = new Guid(array2);
	}

	private static AnalyticsItemData GetAnalyticsItemDataFromReader(SqlDataReader reader)
	{
		AnalyticsItemData analyticsItemData = new AnalyticsItemData();
		GetTenantAndSiteFromReader(reader, out var rawTenantId, out var tenantId, out var siteId);
		analyticsItemData.RawTenantId = rawTenantId;
		analyticsItemData.TenantId = tenantId;
		analyticsItemData.SiteId = siteId;
		analyticsItemData.EventType = (int)reader["EventType"];
		analyticsItemData.ItemId = (string)reader["ItemUri"];
		analyticsItemData.LastProcessingTime = (DateTime)reader["LastProcessingTime"];
		analyticsItemData.ScopeId = (Guid?)reader["ScopeId"];
		analyticsItemData.TotalHits = (int)reader["TotalHitsCount"];
		analyticsItemData.TotalUniqueUsers = (int)reader["TotalUUsCount"];
		analyticsItemData.LastProcessingHits = (int)reader["LastProcessingHitsCount"];
		analyticsItemData.LastProcessingUniqueUsers = (int)reader["LastProcessingUUsCount"];
		DateTime currentDate = analyticsItemData.CurrentDate;
		for (int i = 0; i < 15; i++)
		{
			DateTime date = currentDate.AddDays(-i);
			if (analyticsItemData.LastProcessingTime.Date.Subtract(date.Date) < TimeSpan.Zero)
			{
				analyticsItemData.DailyHits[i] = 0;
				analyticsItemData.DailyUniqueUsers[i] = 0;
				continue;
			}
			int daySlot = GetDaySlot(date);
			string name = "Day" + daySlot.ToString("D2", CultureInfo.InvariantCulture) + "Hits";
			string name2 = "Day" + daySlot.ToString("D2", CultureInfo.InvariantCulture) + "UUs";
			analyticsItemData.DailyHits[i] = ((reader[name] != DBNull.Value) ? ((int)reader[name]) : 0);
			analyticsItemData.DailyUniqueUsers[i] = ((reader[name2] != DBNull.Value) ? ((int)reader[name2]) : 0);
		}
		for (int j = 0; j < 37; j++)
		{
			DateTime date2 = currentDate.AddMonths(-j);
			int num = (analyticsItemData.LastProcessingTime.Year - date2.Year) * 12 + analyticsItemData.LastProcessingTime.Month - date2.Month;
			if (num < 0)
			{
				analyticsItemData.MonthlyHits[j] = 0;
				analyticsItemData.MonthlyUniqueUsers[j] = 0;
				continue;
			}
			int monthSlot = GetMonthSlot(date2);
			string name3 = "Month" + monthSlot.ToString("D2", CultureInfo.InvariantCulture) + "Hits";
			string name4 = "Month" + monthSlot.ToString("D2", CultureInfo.InvariantCulture) + "UUs";
			analyticsItemData.MonthlyHits[j] = ((reader[name3] != DBNull.Value) ? ((int)reader[name3]) : 0);
			analyticsItemData.MonthlyUniqueUsers[j] = ((reader[name4] != DBNull.Value) ? ((int)reader[name4]) : 0);
		}
		return analyticsItemData;
	}

	private static RecsItemData GetRecsItemDataFromReader(SqlDataReader reader)
	{
		RecsItemData recsItemData = new RecsItemData();
		GetTenantAndSiteFromReader(reader, out var rawTenantId, out var tenantId, out var siteId);
		recsItemData.RawTenantId = rawTenantId;
		recsItemData.TenantId = tenantId;
		recsItemData.SiteId = siteId;
		recsItemData.ItemId = (string)reader["ItemUri"];
		recsItemData.LastProcessingTime = (DateTime)reader["LastProcessingTime"];
		recsItemData.RecsData = (byte[])reader["RecsData"];
		return recsItemData;
	}

	private static AnalyticsTenantSettingsData GetTenantSettingsFromReader(SqlDataReader reader)
	{
		AnalyticsTenantSettingsData analyticsTenantSettingsData = new AnalyticsTenantSettingsData();
		GetTenantAndSiteFromReader(reader, out var rawTenantId, out var tenantId, out var _);
		analyticsTenantSettingsData.RawTenantId = rawTenantId;
		analyticsTenantSettingsData.TenantId = tenantId;
		analyticsTenantSettingsData.Version = (int)reader["Version"];
		analyticsTenantSettingsData.EventTypeDefinitions = ((reader["EventTypeDefinitions"] != DBNull.Value) ? ((byte[])reader["EventTypeDefinitions"]) : null);
		analyticsTenantSettingsData.EventFilters = ((reader["Filters"] != DBNull.Value) ? ((byte[])reader["Filters"]) : null);
		analyticsTenantSettingsData.LastUpdateTime = (DateTime)reader["LastUpdateTime"];
		analyticsTenantSettingsData.Options = ((reader["Options"] != DBNull.Value) ? ((AnalyticsTenantSettingOptions)reader["Options"]) : AnalyticsTenantSettingOptions.None);
		return analyticsTenantSettingsData;
	}

	public AnalyticsItemData GetAnalyticsItemData(int eventType, Guid tenantId, Guid siteId, string itemId)
	{
		if (itemId.Length > 4000)
		{
			throw new ArgumentOutOfRangeException("itemId");
		}
		itemId = UrlNormalizationUtils.NormalizeUrl(itemId, false);
		AnalyticsItemData analyticsItemData = null;
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, siteId);
		sPSqlCommand.SetStoredProcedure("proc_AR_GetAnalyticsItemData");
		sPSqlCommand.Parameters.AddWithValue("@EventType", eventType);
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		sPSqlCommand.Parameters.AddWithValue("@ItemUri", itemId);
		return (AnalyticsItemData)SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			AnalyticsItemData result = null;
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command))
			{
				errorCode = GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(sqlDataReader);
				if (errorCode == SPScaleOutDatabaseQueryErrorCode.None)
				{
					if (sqlDataReader.Read())
					{
						result = GetAnalyticsItemDataFromReader(sqlDataReader);
					}
					else
					{
						ULS.SendTraceTag(843921u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "No analytics item data for event {0} for item {2} on site {1} create the local object.", eventType.ToString(CultureInfo.InvariantCulture), siteId.ToString(), itemId);
					}
				}
			}
			return result;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	public AnalyticsItemData UpsertAnalyticsItemData(int eventType, Guid siteId, Guid tenantId, Guid scopeId, string itemId, DateTime lastProcessingTime, int offsetUTC, int lastProcessingHitsCount, int lastProcessingUUsCount, int totalCachedHitsCount, int totalCachedUUsCount)
	{
		if (lastProcessingTime < BaseDateTime)
		{
			throw new ArgumentOutOfRangeException("lastProcessingTime");
		}
		if (itemId.Length > 4000)
		{
			throw new ArgumentOutOfRangeException("itemId");
		}
		if (lastProcessingHitsCount < 0)
		{
			throw new ArgumentOutOfRangeException("lastProcessingHitsCount");
		}
		if (lastProcessingUUsCount < 0)
		{
			throw new ArgumentOutOfRangeException("lastProcessingUUsCount");
		}
		int num = ((siteId == tenantId) ? 1 : 0);
		if (eventType >= 512 && eventType <= 518)
		{
			try
			{
				Guid guid = new Guid(itemId);
				if (guid == tenantId)
				{
					num = 2;
				}
				else if (guid == siteId)
				{
					num = 1;
					Guid guid2 = tenantId;
					tenantId = siteId;
					itemId = guid2.ToString();
				}
				else if (guid == scopeId)
				{
					Guid guid3 = tenantId;
					tenantId = siteId;
					siteId = scopeId;
					itemId = guid3.ToString();
				}
				else
				{
					tenantId = siteId;
					siteId = scopeId;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1345742u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "UpsertAnalyticsItemData: Invalid itemId ({0}) for an app management event. {1}", itemId, ex.Message);
			}
		}
		else
		{
			AdjustIdsForTenantRollup(tenantId, ref siteId, ref itemId);
		}
		AnalyticsItemData analyticsItemData = null;
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey((num == 2) ? SPPartitionOptions.UniquePartitionPerSubscription : m_partitionOptions, tenantId, siteId);
		sPSqlCommand.SetStoredProcedure("proc_AR_UpsertAnalyticsItemData");
		sPSqlCommand.Parameters.AddWithValue("@EventType", eventType);
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		sPSqlCommand.Parameters.AddWithValue("@AggregationLevel", num);
		sPSqlCommand.Parameters.AddWithValue("@ScopeId", scopeId);
		sPSqlCommand.Parameters.AddWithValue("@ItemUri", itemId);
		sPSqlCommand.Parameters.AddWithValue("@LastProcessingTime", lastProcessingTime);
		sPSqlCommand.Parameters.AddWithValue("@offsetUTC", offsetUTC);
		sPSqlCommand.Parameters.AddWithValue("@LastProcessingHitsCount", lastProcessingHitsCount);
		sPSqlCommand.Parameters.AddWithValue("@LastProcessingUUsCount", lastProcessingUUsCount);
		sPSqlCommand.Parameters.AddWithValue("@totalCachedHitsCount", totalCachedHitsCount);
		sPSqlCommand.Parameters.AddWithValue("@totalCachedUUsCount", totalCachedUUsCount);
		return (AnalyticsItemData)SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			AnalyticsItemData result = null;
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command))
			{
				errorCode = GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(sqlDataReader);
				if (errorCode == SPScaleOutDatabaseQueryErrorCode.None && sqlDataReader.Read())
				{
					DateTime dateTime = (DateTime)sqlDataReader["OldProcessingTime"];
					if (!(dateTime < lastProcessingTime))
					{
						throw new ArgumentOutOfRangeException("lastProcessingTime");
					}
					result = GetAnalyticsItemDataFromReader(sqlDataReader);
				}
			}
			return result;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	public AnalyticsItemDataCollection GetAnalyticsSiteData(int eventType, Guid tenantId, Guid siteId)
	{
		return new AnalyticsItemDataCollection(this, eventType, tenantId, siteId);
	}

	public AnalyticsItemDataCollection GetAnalyticsAllData(int eventType)
	{
		return new AnalyticsItemDataCollection(this, eventType);
	}

	public AnalyticsItemDataBatch GetAnalyticsBatchData(int eventType, int batchSize, ContinuationTokenItemData token)
	{
		if (batchSize > 1000)
		{
			throw new ArgumentOutOfRangeException("batchSize");
		}
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		AnalyticsItemDataBatch analyticsItemDataBatch = null;
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetStoredProcedure("proc_AR_GetAnalyticsBatchData");
		sPSqlCommand.Parameters.AddWithValue("@EventType", eventType);
		sPSqlCommand.Parameters.AddWithValue("@LastPartitionId", token.StartPartitionId);
		sPSqlCommand.Parameters.AddWithValue("@LastItemHash", token.ItemHash);
		sPSqlCommand.Parameters.AddWithValue("@ScopeType", token.ScopeType);
		sPSqlCommand.Parameters.AddWithValue("@BatchSize", batchSize);
		sPSqlCommand.CommandTimeout = 21600;
		SPScaleOutAddDefaultRangeParameters(sPSqlCommand);
		return (AnalyticsItemDataBatch)SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
		{
			AnalyticsItemDataBatch analyticsItemDataBatch2 = new AnalyticsItemDataBatch(token);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				AnalyticsItemData analyticsItemDataFromReader = GetAnalyticsItemDataFromReader(sqlDataReader);
				analyticsItemDataBatch2.Token.StartPartitionId = (byte[])sqlDataReader["PartitionId"];
				analyticsItemDataBatch2.Token.ItemHash = (int)sqlDataReader["ItemHash"];
				analyticsItemDataBatch2.Items.Add(analyticsItemDataFromReader);
			}
			return analyticsItemDataBatch2;
		}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
		{
			continueOnNextDatabase = false;
			AnalyticsItemDataBatch analyticsItemDataBatch2 = recordsObj as AnalyticsItemDataBatch;
			if (analyticsItemDataBatch2 == null || analyticsItemDataBatch2.Items.Count == 0)
			{
				continueOnNextDatabase = true;
			}
			return analyticsItemDataBatch2;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, token.StartPartitionId, token.EndPartitionId, parameterValuesDependOnCumulativeResults: false, 32);
	}

	public void DeleteEventTypeSiteItemData(Guid tenantId, Guid siteId, int eventType)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, siteId);
		sPSqlCommand.SetStoredProcedure("proc_AR_DeleteEventTypeSiteItemData");
		sPSqlCommand.Parameters.AddWithValue("@EventType", eventType);
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			sqlSession.ExecuteNonQuery(command);
			errorCode = GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	public void DeleteAnalyticsItemData(Guid tenantId, Guid siteId, int eventType, string itemId)
	{
		itemId = UrlNormalizationUtils.NormalizeUrl(itemId, false);
		if (itemId.Length > 4000)
		{
			throw new ArgumentOutOfRangeException("itemId");
		}
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, siteId);
		sPSqlCommand.SetStoredProcedure("proc_AR_DeleteAnalyticsItemData");
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		sPSqlCommand.Parameters.AddWithValue("@EventType", eventType);
		sPSqlCommand.Parameters.AddWithValue("@ItemId", itemId);
		sPSqlCommand.CommandTimeout = 7200;
		SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			try
			{
				sqlSession.ExecuteNonQuery(command);
			}
			catch (SqlException ex)
			{
				if (ex.Number == -2)
				{
					ULS.SendTraceTag(36790866u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "Delete exceeded max time {0}: {1}", TimeSpan.FromSeconds(7200.0), ex.Message);
				}
				throw;
			}
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	public void DeleteEventTypeTenantItemData(Guid tenantId, int eventType)
	{
		if (eventType == 0)
		{
			DeleteAllTenantData(tenantId);
			return;
		}
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		ContinuationTokenItemData.GetRangePartitionKeys(m_partitionOptions, ContinuationTokenItemData.Scope.Tenant, tenantId, Guid.Empty, out var startPartitionKey, out var endPartitionKey);
		sPSqlCommand.SetStoredProcedure("proc_AR_DeleteEventTypeTenantItemData");
		sPSqlCommand.Parameters.AddWithValue("@EventType", eventType);
		sPSqlCommand.CommandTimeout = 7200;
		SPScaleOutAddDefaultRangeParameters(sPSqlCommand);
		SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
		{
			sqlSession.ExecuteNonQuery(command);
			return (object)null;
		}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
		{
			continueOnNextDatabase = true;
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, startPartitionKey, endPartitionKey, parameterValuesDependOnCumulativeResults: false, 32);
	}

	public void UpsertRecsItemData(Guid siteId, Guid tenantId, string itemId, DateTime lastProcessingTime, byte[] recsData)
	{
		if (lastProcessingTime < BaseDateTime)
		{
			throw new ArgumentOutOfRangeException("lastProcessingTime");
		}
		if (itemId.Length > 4000)
		{
			throw new ArgumentOutOfRangeException("itemId");
		}
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, siteId);
		sPSqlCommand.SetStoredProcedure("proc_AR_UpsertRecsItemData");
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		sPSqlCommand.Parameters.AddWithValue("@ItemUri", itemId);
		sPSqlCommand.Parameters.AddWithValue("@LastProcessingTime", lastProcessingTime);
		sPSqlCommand.Parameters.AddWithValue("@RecsData", recsData);
		SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			sqlSession.ExecuteNonQuery(command);
			errorCode = GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	public RecsItemData GetRecsItemData(Guid tenantId, Guid siteId, string itemId)
	{
		if (itemId.Length > 4000)
		{
			throw new ArgumentOutOfRangeException("itemId");
		}
		itemId = UrlNormalizationUtils.NormalizeUrl(itemId, false);
		RecsItemData recsItemData = null;
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, siteId);
		sPSqlCommand.SetStoredProcedure("proc_AR_GetRecsItemData");
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		sPSqlCommand.Parameters.AddWithValue("@ItemUri", itemId);
		return (RecsItemData)SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			RecsItemData result = null;
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command))
			{
				errorCode = GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(sqlDataReader);
				if (errorCode == SPScaleOutDatabaseQueryErrorCode.None)
				{
					if (sqlDataReader.Read())
					{
						result = GetRecsItemDataFromReader(sqlDataReader);
					}
					else
					{
						ULS.SendTraceTag(843922u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "No recommendations item data for  item {1} on site {0}.", siteId.ToString(), itemId);
					}
				}
			}
			return result;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	public RecsItemDataCollection GetRecsAllData()
	{
		return new RecsItemDataCollection(this);
	}

	public RecsItemDataBatch GetRecsBatchData(int batchSize, ContinuationTokenItemData token)
	{
		if (batchSize > 1000)
		{
			throw new ArgumentOutOfRangeException("batchSize");
		}
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		RecsItemDataBatch recsItemDataBatch = null;
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetStoredProcedure("proc_AR_GetRecsBatchData");
		sPSqlCommand.Parameters.AddWithValue("@LastPartitionId", token.StartPartitionId);
		sPSqlCommand.Parameters.AddWithValue("@LastItemHash", token.ItemHash);
		sPSqlCommand.Parameters.AddWithValue("@ScopeType", token.ScopeType);
		sPSqlCommand.Parameters.AddWithValue("@BatchSize", batchSize);
		sPSqlCommand.CommandTimeout = 21600;
		SPScaleOutAddDefaultRangeParameters(sPSqlCommand);
		return (RecsItemDataBatch)SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
		{
			RecsItemDataBatch recsItemDataBatch2 = new RecsItemDataBatch(token);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				RecsItemData recsItemDataFromReader = GetRecsItemDataFromReader(sqlDataReader);
				recsItemDataBatch2.Token.StartPartitionId = (byte[])sqlDataReader["PartitionId"];
				recsItemDataBatch2.Token.ItemHash = (int)sqlDataReader["ItemHash"];
				recsItemDataBatch2.Items.Add(recsItemDataFromReader);
			}
			return recsItemDataBatch2;
		}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
		{
			continueOnNextDatabase = false;
			RecsItemDataBatch recsItemDataBatch2 = recordsObj as RecsItemDataBatch;
			if (recsItemDataBatch2 == null || recsItemDataBatch2.Items.Count == 0)
			{
				continueOnNextDatabase = true;
			}
			return recsItemDataBatch2;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, token.StartPartitionId, token.EndPartitionId, parameterValuesDependOnCumulativeResults: false, 32);
	}

	public void DeleteRecsSiteItemData(Guid tenantId, Guid siteId)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, siteId);
		sPSqlCommand.SetStoredProcedure("proc_AR_DeleteRecsSiteItemData");
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			sqlSession.ExecuteNonQuery(command);
			errorCode = GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	public void DeleteRecsItemData(Guid tenantId, Guid siteId, string itemId)
	{
		itemId = UrlNormalizationUtils.NormalizeUrl(itemId, false);
		if (itemId.Length > 4000)
		{
			throw new ArgumentOutOfRangeException("itemId");
		}
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, siteId);
		sPSqlCommand.SetStoredProcedure("proc_AR_DeleteRecsItemData");
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		sPSqlCommand.Parameters.AddWithValue("@ItemId", itemId);
		sPSqlCommand.CommandTimeout = 7200;
		SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			try
			{
				sqlSession.ExecuteNonQuery(command);
			}
			catch (SqlException ex)
			{
				if (ex.Number == -2)
				{
					ULS.SendTraceTag(36790867u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "Delete exceeded max time {0}: {1}", TimeSpan.FromSeconds(7200.0), ex.Message);
				}
				throw;
			}
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	public void DeleteRecsTenantItemData(Guid tenantId)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		ContinuationTokenItemData.GetRangePartitionKeys(m_partitionOptions, ContinuationTokenItemData.Scope.Tenant, tenantId, Guid.Empty, out var startPartitionKey, out var endPartitionKey);
		sPSqlCommand.SetStoredProcedure("proc_AR_DeleteRecsTenantItemData");
		sPSqlCommand.CommandTimeout = 3600;
		SqlParameter sqlParameter = sPSqlCommand.Parameters.AddWithValue("@RangeStart", startPartitionKey);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlParameter sqlParameter2 = sPSqlCommand.Parameters.AddWithValue("@RangeEnd", endPartitionKey);
		sqlParameter2.Direction = ParameterDirection.Output;
		SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
		{
			sqlSession.ExecuteNonQuery(command);
			return (object)null;
		}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
		{
			continueOnNextDatabase = true;
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, startPartitionKey, endPartitionKey, parameterValuesDependOnCumulativeResults: false, 32);
	}

	public void DeleteSearchTenantData(Guid tenantId)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		ContinuationTokenItemData.GetRangePartitionKeys(m_partitionOptions, ContinuationTokenItemData.Scope.Tenant, tenantId, Guid.Empty, out var startPartitionKey, out var endPartitionKey);
		sPSqlCommand.SetStoredProcedure("proc_AR_DeleteSearchTenantData");
		sPSqlCommand.CommandTimeout = 3600;
		SqlParameter sqlParameter = sPSqlCommand.Parameters.AddWithValue("@RangeStart", startPartitionKey);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlParameter sqlParameter2 = sPSqlCommand.Parameters.AddWithValue("@RangeEnd", endPartitionKey);
		sqlParameter2.Direction = ParameterDirection.Output;
		SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
		{
			sqlSession.ExecuteNonQuery(command);
			return (object)null;
		}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
		{
			continueOnNextDatabase = true;
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, startPartitionKey, endPartitionKey, parameterValuesDependOnCumulativeResults: false, 32);
	}

	public void DeleteAllTenantData(Guid tenantId)
	{
		for (int i = 1; i <= 4; i++)
		{
			DeleteEventTypeTenantItemData(tenantId, i);
		}
		for (int j = 256; j <= 267; j++)
		{
			DeleteEventTypeTenantItemData(tenantId, j);
		}
		for (int k = 512; k <= 544; k++)
		{
			DeleteEventTypeTenantItemData(tenantId, k);
		}
		DeleteRecsTenantItemData(tenantId);
		DeleteSearchTenantData(tenantId);
	}

	public void UpsertSearchReportData(int reportType, Guid siteId, Guid tenantId, Guid scopeId, string itemId, DateTime lastProcessingTime, int lastProcessingHitsCount)
	{
		if (lastProcessingTime < BaseDateTime)
		{
			throw new ArgumentOutOfRangeException("lastProcessingTime");
		}
		if (itemId.Length > 4000)
		{
			throw new ArgumentOutOfRangeException("itemId");
		}
		if (lastProcessingHitsCount < 0)
		{
			throw new ArgumentOutOfRangeException("lastProcessingHitsCount");
		}
		AdjustIdsForTenantRollup(tenantId, ref siteId, ref itemId);
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, siteId);
		sPSqlCommand.SetStoredProcedure("proc_AR_UpsertSearchReportData");
		sPSqlCommand.Parameters.AddWithValue("@ReportType", reportType);
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		sPSqlCommand.Parameters.AddWithValue("@ScopeId", scopeId);
		sPSqlCommand.Parameters.AddWithValue("@Query", itemId);
		sPSqlCommand.Parameters.AddWithValue("@LastProcessingTime", lastProcessingTime);
		sPSqlCommand.Parameters.AddWithValue("@LastProcessingHitsCount", lastProcessingHitsCount);
		SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			sqlSession.ExecuteNonQuery(command);
			errorCode = GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	public IList<QueryReportData> GetSearchReport(int reportType, Guid tenantId, Guid siteId, DateTime reportDate, bool bDaily, uint maxRows)
	{
		if (maxRows > 1000)
		{
			throw new ArgumentOutOfRangeException("maxRows");
		}
		int maxRows2 = (int)maxRows;
		List<QueryReportData> list = null;
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, siteId);
		sPSqlCommand.SetStoredProcedure("proc_AR_GetTopSearchReport");
		sPSqlCommand.Parameters.AddWithValue("@ReportType", reportType);
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		sPSqlCommand.Parameters.AddWithValue("@MaxRows", maxRows2);
		sPSqlCommand.Parameters.AddWithValue("@TimeFrame", (!bDaily) ? SearchReportTimeFrame.Month : SearchReportTimeFrame.Day);
		sPSqlCommand.Parameters.AddWithValue("@ReportDate", reportDate);
		return (List<QueryReportData>)SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			List<QueryReportData> list2 = new List<QueryReportData>(maxRows2);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command);
			errorCode = GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(sqlDataReader);
			if (errorCode == SPScaleOutDatabaseQueryErrorCode.None)
			{
				while (sqlDataReader.Read())
				{
					QueryReportData item = new QueryReportData((string)sqlDataReader["Query"], (int)sqlDataReader["Count"], (Guid)sqlDataReader["ScopeId"]);
					list2.Add(item);
				}
				return list2;
			}
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	public void ExpireAllAnalyticsItemData(DateTime expirationDate)
	{
		for (int i = 1; i <= 4; i++)
		{
			ExpireAnalyticsEventTypeItemData(expirationDate, i);
		}
		for (int j = 256; j <= 267; j++)
		{
			ExpireAnalyticsEventTypeItemData(expirationDate, j);
		}
		for (int k = 512; k <= 544; k++)
		{
			ExpireAnalyticsEventTypeItemData(expirationDate, k);
		}
		ExpireAnalyticsRecsItemData(expirationDate);
		ExpireAnalyticsSearchReports(expirationDate);
	}

	public void ExpireAnalyticsEventTypeItemData(DateTime expirationDate, int eventType)
	{
		ContinuationTokenItemData.GetRangePartitionKeys(m_partitionOptions, ContinuationTokenItemData.Scope.Global, Guid.Empty, Guid.Empty, out var startPartitionKey, out var endPartitionKey);
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetStoredProcedure("proc_AR_DeleteOldEventTypeItemData");
		sPSqlCommand.Parameters.AddWithValue("@EventType", eventType);
		sPSqlCommand.Parameters.AddWithValue("@ExpirationDate", expirationDate);
		SPScaleOutAddDefaultRangeParameters(sPSqlCommand);
		SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
		{
			sqlSession.ExecuteNonQuery(command);
			return (object)null;
		}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
		{
			continueOnNextDatabase = true;
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, startPartitionKey, endPartitionKey, parameterValuesDependOnCumulativeResults: false, 32);
	}

	public void ExpireAnalyticsRecsItemData(DateTime expirationDate)
	{
		ContinuationTokenItemData.GetRangePartitionKeys(m_partitionOptions, ContinuationTokenItemData.Scope.Global, Guid.Empty, Guid.Empty, out var startPartitionKey, out var endPartitionKey);
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetStoredProcedure("proc_AR_DeleteOldRecsItemData");
		sPSqlCommand.Parameters.AddWithValue("@ExpirationDate", expirationDate);
		SPScaleOutAddDefaultRangeParameters(sPSqlCommand);
		SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
		{
			sqlSession.ExecuteNonQuery(command);
			return (object)null;
		}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
		{
			continueOnNextDatabase = true;
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, startPartitionKey, endPartitionKey, parameterValuesDependOnCumulativeResults: false, 32);
	}

	public void ExpireAnalyticsSearchReports(DateTime expirationDate)
	{
		ContinuationTokenItemData.GetRangePartitionKeys(m_partitionOptions, ContinuationTokenItemData.Scope.Global, Guid.Empty, Guid.Empty, out var startPartitionKey, out var endPartitionKey);
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetStoredProcedure("proc_AR_DeleteOldSearchReportData");
		sPSqlCommand.Parameters.AddWithValue("@ExpirationDate", expirationDate);
		SPScaleOutAddDefaultRangeParameters(sPSqlCommand);
		SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
		{
			sqlSession.ExecuteNonQuery(command);
			return (object)null;
		}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
		{
			continueOnNextDatabase = true;
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, startPartitionKey, endPartitionKey, parameterValuesDependOnCumulativeResults: false, 32);
	}

	public AnalyticsItemDataBatch GetGlobalAnalyticsItemDataBatch(int eventType, DateTime since, int batchSize, ContinuationTokenItemData token)
	{
		if (batchSize > 1000)
		{
			throw new ArgumentOutOfRangeException("batchSize");
		}
		if (token == null)
		{
			token = new ContinuationTokenItemData(m_partitionOptions);
		}
		AnalyticsItemDataBatch analyticsItemDataBatch = null;
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetStoredProcedure("proc_AR_GetAnalyticsBatchGlobalData");
		sPSqlCommand.Parameters.AddWithValue("@EventType", eventType);
		sPSqlCommand.Parameters.AddWithValue("@LastPartitionId", token.StartPartitionId);
		sPSqlCommand.Parameters.AddWithValue("@LastItemHash", token.ItemHash);
		sPSqlCommand.Parameters.AddWithValue("@Since", since);
		sPSqlCommand.Parameters.AddWithValue("@BatchSize", batchSize);
		sPSqlCommand.CommandTimeout = 21600;
		SPScaleOutAddDefaultRangeParameters(sPSqlCommand);
		return (AnalyticsItemDataBatch)SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
		{
			AnalyticsItemDataBatch analyticsItemDataBatch2 = new AnalyticsItemDataBatch(batchSize, token);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				AnalyticsItemData analyticsItemDataFromReader = GetAnalyticsItemDataFromReader(sqlDataReader);
				analyticsItemDataBatch2.Token.StartPartitionId = (byte[])sqlDataReader["PartitionId"];
				analyticsItemDataBatch2.Token.ItemHash = (int)sqlDataReader["ItemHash"];
				analyticsItemDataBatch2.Items.Add(analyticsItemDataFromReader);
			}
			return analyticsItemDataBatch2;
		}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
		{
			continueOnNextDatabase = false;
			AnalyticsItemDataBatch analyticsItemDataBatch2 = recordsObj as AnalyticsItemDataBatch;
			if (analyticsItemDataBatch2 == null || analyticsItemDataBatch2.Items.Count == 0)
			{
				continueOnNextDatabase = true;
			}
			return analyticsItemDataBatch2;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, token.StartPartitionId, token.EndPartitionId, parameterValuesDependOnCumulativeResults: false, 32);
	}

	public List<AnalyticsItemData> GetAnalyticsItemsData(int eventType, Guid tenantId, Guid siteId, IList<string> itemIds)
	{
		List<AnalyticsItemData> list = null;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<root>");
		foreach (string itemId in itemIds)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<item ID=\"{0}\" />", new object[1] { EncodeForSqlXmlParam(UrlNormalizationUtils.NormalizeUrl(itemId, false)) });
		}
		stringBuilder.Append("</root>");
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, siteId);
		sPSqlCommand.SetStoredProcedure("proc_AR_GetAnalyticsItemCollectionData");
		sPSqlCommand.Parameters.AddWithValue("@EventType", eventType);
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		sPSqlCommand.Parameters.AddWithValue("@ItemsXml", stringBuilder.ToString());
		return (List<AnalyticsItemData>)SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			List<AnalyticsItemData> list2 = new List<AnalyticsItemData>(itemIds.Count);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command);
			errorCode = GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(sqlDataReader);
			if (errorCode == SPScaleOutDatabaseQueryErrorCode.None)
			{
				while (sqlDataReader.Read())
				{
					AnalyticsItemData analyticsItemDataFromReader = GetAnalyticsItemDataFromReader(sqlDataReader);
					list2.Add(analyticsItemDataFromReader);
				}
				return list2;
			}
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	private static string EncodeForSqlXmlParam(string str)
	{
		return HttpUtility.HtmlAttributeEncode(str);
	}

	public AnalyticsTenantSettingsData GetTenantSettings(Guid tenantId)
	{
		AnalyticsTenantSettingsData analyticsTenantSettingsData = new AnalyticsTenantSettingsData(tenantId);
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, Guid.Empty);
		sPSqlCommand.SetStoredProcedure("proc_AR_GetTenantSettings");
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		return (AnalyticsTenantSettingsData)SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			AnalyticsTenantSettingsData result = new AnalyticsTenantSettingsData(tenantId);
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command))
			{
				errorCode = GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(sqlDataReader);
				if (errorCode == SPScaleOutDatabaseQueryErrorCode.None && sqlDataReader.Read())
				{
					result = GetTenantSettingsFromReader(sqlDataReader);
				}
			}
			return result;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	public void InsertTenantSettings(Guid tenantId, AnalyticsTenantSettingsData settings)
	{
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		if (settings.Version != 0 || (settings.EventTypeDefinitions != null && settings.EventTypeDefinitions.Length > 8000) || (settings.EventFilters != null && settings.EventFilters.Length > 8000))
		{
			throw new ArgumentOutOfRangeException("settings");
		}
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, Guid.Empty);
		sPSqlCommand.SetStoredProcedure("proc_AR_InsertTenantSettings");
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		SqlParameter sqlParameter = sPSqlCommand.Parameters.Add("@EventTypeDefinitions", SqlDbType.VarBinary, 8000);
		sqlParameter.Value = settings.EventTypeDefinitions;
		SqlParameter sqlParameter2 = sPSqlCommand.Parameters.Add("@Filters", SqlDbType.VarBinary, 8000);
		sqlParameter2.Value = settings.EventFilters;
		sPSqlCommand.Parameters.AddWithValue("@Options", settings.Options);
		sPSqlCommand.Parameters.AddWithValue("@LastUpdateTime", DateTime.UtcNow);
		SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			sqlSession.ExecuteNonQuery(command);
			errorCode = GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	public void UpdateTenantSettings(Guid tenantId, AnalyticsTenantSettingsData settings)
	{
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		if (settings.Version == 0 || (settings.EventTypeDefinitions != null && settings.EventTypeDefinitions.Length > 8000) || (settings.EventFilters != null && settings.EventFilters.Length > 8000))
		{
			throw new ArgumentOutOfRangeException("settings");
		}
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, Guid.Empty);
		sPSqlCommand.SetStoredProcedure("proc_AR_UpdateTenantSettings");
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		SqlParameter sqlParameter = sPSqlCommand.Parameters.Add("@EventTypeDefinitions", SqlDbType.VarBinary, 8000);
		sqlParameter.Value = settings.EventTypeDefinitions;
		SqlParameter sqlParameter2 = sPSqlCommand.Parameters.Add("@Filters", SqlDbType.VarBinary, 8000);
		sqlParameter2.Value = settings.EventFilters;
		sPSqlCommand.Parameters.AddWithValue("@Options", settings.Options);
		sPSqlCommand.Parameters.AddWithValue("@LastUpdateTime", DateTime.UtcNow);
		sPSqlCommand.Parameters.AddWithValue("@Version", settings.Version);
		SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command))
			{
				errorCode = GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(sqlDataReader);
				if (errorCode == SPScaleOutDatabaseQueryErrorCode.None && sqlDataReader.Read())
				{
					int num = (int)sqlDataReader["OldVersion"];
					if (num != settings.Version)
					{
						throw new SPException("Save conflict.");
					}
				}
			}
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	public void DeleteTenantSettings(Guid tenantId)
	{
		if (tenantId == Guid.Empty || tenantId == SPServiceApplicationUtilities.DefaultPartitionId)
		{
			throw new ArgumentOutOfRangeException("tenantId");
		}
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, Guid.Empty);
		sPSqlCommand.SetStoredProcedure("proc_AR_DeleteTenantSettings");
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			sqlSession.ExecuteNonQuery(command);
			errorCode = GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	public AnalyticsTenantSettingsDataBatch GetTenantSettingsBatch(int batchSize, Guid lastTenantId)
	{
		AnalyticsTenantSettingsDataBatch analyticsTenantSettingsDataBatch = null;
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		ContinuationTokenItemData.GetRangePartitionKeys(m_partitionOptions, ContinuationTokenItemData.Scope.Global, lastTenantId, Guid.Empty, out var startPartitionKey, out var endPartitionKey);
		sPSqlCommand.SetStoredProcedure("proc_AR_GetAllTenantSettings");
		sPSqlCommand.Parameters.AddWithValue("@ReturnColumns", 0);
		sPSqlCommand.Parameters.AddWithValue("@LastPartitionId", startPartitionKey);
		sPSqlCommand.Parameters.AddWithValue("@BatchSize", batchSize);
		SPScaleOutAddDefaultRangeParameters(sPSqlCommand);
		return (AnalyticsTenantSettingsDataBatch)SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
		{
			AnalyticsTenantSettingsDataBatch analyticsTenantSettingsDataBatch2 = new AnalyticsTenantSettingsDataBatch(lastTenantId);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				AnalyticsTenantSettingsData tenantSettingsFromReader = GetTenantSettingsFromReader(sqlDataReader);
				analyticsTenantSettingsDataBatch2.LastTenantId = tenantSettingsFromReader.RawTenantId;
				analyticsTenantSettingsDataBatch2.Settings.Add(tenantSettingsFromReader);
			}
			return analyticsTenantSettingsDataBatch2;
		}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
		{
			continueOnNextDatabase = false;
			AnalyticsTenantSettingsDataBatch analyticsTenantSettingsDataBatch2 = recordsObj as AnalyticsTenantSettingsDataBatch;
			if (analyticsTenantSettingsDataBatch2 == null || analyticsTenantSettingsDataBatch2.Settings.Count == 0)
			{
				continueOnNextDatabase = true;
			}
			return analyticsTenantSettingsDataBatch2;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, startPartitionKey, endPartitionKey, parameterValuesDependOnCumulativeResults: false, 32);
	}

	public List<AnalyticsDataPendingDelete> GetAllPendingDeletes(int batchSize, ref byte[] lastPartitionId)
	{
		PendingDeletesBatchResult pendingDeletesBatchResult = null;
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = ((lastPartitionId != null) ? lastPartitionId : SearchAnalyticsReportingDatabase.GenerateRawCompositeKey(Guid.Empty, Guid.Empty));
		byte[] compositeKeyEnd = SearchAnalyticsReportingDatabase.GenerateRawCompositeKey(MaxGuid, MaxGuid);
		sPSqlCommand.SetStoredProcedure("proc_AR_GetAllPendingDeletes");
		sPSqlCommand.Parameters.AddWithValue("@LastPartitionId", array);
		sPSqlCommand.Parameters.AddWithValue("@BatchSize", batchSize);
		SPScaleOutAddDefaultRangeParameters(sPSqlCommand);
		pendingDeletesBatchResult = (PendingDeletesBatchResult)SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
		{
			PendingDeletesBatchResult pendingDeletesBatchResult2 = new PendingDeletesBatchResult
			{
				itemList = new List<AnalyticsDataPendingDelete>()
			};
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				GetTenantAndSiteFromReader(sqlDataReader, out var rawTenantId, out var tenantId, out var siteId);
				AnalyticsDataPendingDelete item = new AnalyticsDataPendingDelete
				{
					RawTenantId = rawTenantId,
					TenantId = tenantId,
					SiteId = siteId,
					EventType = (int)sqlDataReader["EventType"],
					DeleteScope = (AnalyticsDeleteScopes)(int)sqlDataReader["DeleteScope"]
				};
				pendingDeletesBatchResult2.itemList.Add(item);
				pendingDeletesBatchResult2.lastPartitionId = (byte[])sqlDataReader["PartitionId"];
			}
			return pendingDeletesBatchResult2;
		}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
		{
			continueOnNextDatabase = false;
			PendingDeletesBatchResult pendingDeletesBatchResult2 = recordsObj as PendingDeletesBatchResult;
			if (pendingDeletesBatchResult2 == null || pendingDeletesBatchResult2.itemList.Count == 0)
			{
				continueOnNextDatabase = true;
			}
			return pendingDeletesBatchResult2;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array, compositeKeyEnd, parameterValuesDependOnCumulativeResults: false, 32);
		if (pendingDeletesBatchResult.itemList.Count > 0)
		{
			lastPartitionId = pendingDeletesBatchResult.lastPartitionId;
			return pendingDeletesBatchResult.itemList;
		}
		return new List<AnalyticsDataPendingDelete>();
	}

	public void SetPendingDelete(Guid tenantId, Guid siteId, AnalyticsDeleteScopes deleteScope, int eventType)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, siteId);
		sPSqlCommand.SetStoredProcedure("proc_AR_SetPendingDelete");
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		sPSqlCommand.Parameters.AddWithValue("@DeleteScope", (int)deleteScope);
		sPSqlCommand.Parameters.AddWithValue("@EventType", eventType);
		sPSqlCommand.Parameters.AddWithValue("@LastUpdateTime", DateTime.UtcNow);
		SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			sqlSession.ExecuteNonQuery(command);
			errorCode = GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}

	public void ResetPendingDelete(Guid tenantId, Guid siteId, AnalyticsDeleteScopes deleteScope, int eventType)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		byte[] array = SearchAnalyticsReportingDatabase.GenerateCompositeKey(m_partitionOptions, tenantId, siteId);
		sPSqlCommand.SetStoredProcedure("proc_AR_ResetPendingDelete");
		sPSqlCommand.Parameters.AddWithValue("@PartitionId", array);
		sPSqlCommand.Parameters.AddWithValue("@DeleteScope", (int)deleteScope);
		sPSqlCommand.Parameters.AddWithValue("@EventType", eventType);
		SPScaleOutDatabaseCommandExecutor.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			sqlSession.ExecuteNonQuery(command);
			errorCode = GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
			return (object)null;
		}, ((SPScaleOutDatabaseServiceApplicationBase)(object)m_searchApp).GetMapProvider(), sPSqlCommand, array);
	}
}
