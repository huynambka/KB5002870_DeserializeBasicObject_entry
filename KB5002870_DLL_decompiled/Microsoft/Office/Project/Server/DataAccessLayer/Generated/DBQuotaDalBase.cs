using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class DBQuotaDalBase : DAL.SubDal
{
	protected class DatabaseQuotaUsageUdtRecord
	{
		internal Guid SiteId;

		internal int SIZE_IN_MB;

		internal DateTime CACHED_DATETIME;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<DatabaseQuotaUsageUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("SiteId", SqlDbType.UniqueIdentifier), new SqlMetaData("SIZE_IN_MB", SqlDbType.Int), new SqlMetaData("CACHED_DATETIME", SqlDbType.DateTime));
			foreach (DatabaseQuotaUsageUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.SiteId, udtRecord.SIZE_IN_MB, udtRecord.CACHED_DATETIME);
				yield return sqlRecord;
			}
		}
	}

	internal DBQuotaDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DBQuotaSettingsDataSet GetQuotaSettings()
	{
		DBQuotaSettingsDataSet dBQuotaSettingsDataSet = new DBQuotaSettingsDataSet();
		dBQuotaSettingsDataSet.EnforceConstraints = false;
		FillTypedDataSet(dBQuotaSettingsDataSet, new string[1] { "QuotaSettings" }, "MSP_DBQUOTA_GET_QUOTA_SETTINGS");
		return dBQuotaSettingsDataSet;
	}

	public DBQuotaUsageDataSet GetQuotaUsage()
	{
		DBQuotaUsageDataSet dBQuotaUsageDataSet = new DBQuotaUsageDataSet();
		dBQuotaUsageDataSet.EnforceConstraints = false;
		FillTypedDataSet(dBQuotaUsageDataSet, new string[1] { "QuotaUsage" }, "MSP_DBQUOTA_GET_QUOTA_USAGE");
		return dBQuotaUsageDataSet;
	}

	public void SetQuotaSettings(bool enabled, int readOnlyLimitMb, int readOnlyWarningThreshold, int maxDbSizeMb)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@Enabled", enabled, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ReadOnlyLimitMB", readOnlyLimitMb, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ReadOnlyWarningThreshold", readOnlyWarningThreshold, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@MaxDbSizeMB", maxDbSizeMb, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_DBQUOTA_SET_QUOTA_SETTINGS", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	protected void SetQuotaUsage(IEnumerable<DatabaseQuotaUsageUdtRecord> usageData)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@usageData", DatabaseQuotaUsageUdtRecord.ToSqlDataRecords(usageData), "DatabaseQuotaUsage");
		ExecuteStoredProcedureNoResult("MSP_DBQUOTA_SET_QUOTA_USAGE", sqlParameter);
	}

	public DataSet GetDatabaseUsageByTable()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_DATABASE_USAGE_BY_TABLE");
		return dataSet;
	}

	public DataSet GetRowCountsBySiteId()
	{
		SqlInMemoryDataCache.SqlCacheKey cacheKey = _sqlDataCache.CreateCacheKeyForSqlStoredProcedure("MSP_GET_ROW_COUNTS_BY_SITE_ID");
		if (_sqlDataCache.TryGetCachedData(cacheKey, out var cachedData))
		{
			return cachedData;
		}
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_ROW_COUNTS_BY_SITE_ID");
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["SiteId"] };
		return _sqlDataCache.CacheImmutableData(cacheKey, dataSet);
	}
}
