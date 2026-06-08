using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Text;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.SearchSettings.SqlOM;
using Microsoft.Office.Server.Search.SearchSettings.SqlOM.Query;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingDatabaseManager : IQueryThrottlingOperations, IDisposable, IQueryThrottlingCache
{
	private const int _MaxQueryExclusionRuleLength = 440;

	private SearchServiceApplication _SearchServiceApplication;

	private SqlSession _SqlSession;

	public QueryThrottlingDatabaseManager(SearchServiceApplication searchApplication)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		_SearchServiceApplication = searchApplication;
		_SqlSession = new SqlSession(_SearchServiceApplication.SearchSettingsDatabaseConnectionString);
	}

	public int GetQueryThrottlingLatencyGoal(Guid? tenant)
	{
		Guid tenantId = GetTenantId(tenant);
		ULS.SendTraceTag(1978463u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetQueryThrottlingLatencyGoal() is called, TenantId={0}", tenantId);
		return GetThrottlingSettingValue(tenantId, "LatencyGoal", "GetQueryThrottlingLatencyGoal");
	}

	public int GetQueryThrottlingLatencyMultiplier(QueryThrottlingTier tier, Guid? tenant)
	{
		Guid tenantId = GetTenantId(tenant);
		ULS.SendTraceTag(1978464u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetQueryThrottlingLatencyMultiplier() is called, TenantId={0}", tenantId);
		return GetThrottlingSettingValue(tenantId, ThrottlingDatabaseConstants.GetLatencyMultiplierSettingName(tier), "GetQueryThrottlingLatencyMultiplier");
	}

	public int GetCPUQueryThrottlingThreshold()
	{
		Guid tenantId = ValidateAndGetTenantId(null);
		ULS.SendTraceTag(1978465u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetCPUQueryThrottlingThreshold()");
		return GetThrottlingSettingValue(tenantId, "CpuThreshold", "GetCPUQueryThrottlingThreshold");
	}

	public int GetLoadBasedQueryThrottlingThreshold()
	{
		Guid tenantId = ValidateAndGetTenantId(null);
		ULS.SendTraceTag(1978466u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetLoadBasedQueryThrottlingThreshold()");
		return GetThrottlingSettingValue(tenantId, "LoadThreshold", "GetLoadBasedQueryThrottlingThreshold");
	}

	public List<Guid> GetQueryThrottlingLatencyOverridenTenants()
	{
		List<Guid> list = new List<Guid>();
		ULS.SendTraceTag(1978467u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetQueryThrottlingLatencyOverridenTenants()");
		try
		{
			using SqlCommand command = new SqlCommand("proc_MSS_GetQueryThrottlingSettingsOverridenTenants");
			using SqlDataReader sqlDataReader = _SqlSession.ExecuteReader(command);
			ThrowOnSqlReturnError(command, "GetQueryThrottlingLatencyOverridenTenants");
			while (sqlDataReader.Read())
			{
				Guid item = (sqlDataReader.IsDBNull(0) ? Guid.Empty : sqlDataReader.GetGuid(0));
				list.Add(item);
			}
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
		return list;
	}

	public void SetQueryThrottlingLatencyGoal(int goal, Guid? tenant)
	{
		Guid guid = ValidateAndGetTenantId(tenant);
		if (goal <= 0)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.QueryThrottling_InvalidThrottlingSetting));
		}
		ULS.SendTraceTag(1978496u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SetQueryThrottlingLatencyGoal() is called, TenantId={0}", guid);
		UpdateThrottlingSettingValue(guid, "LatencyGoal", goal, "SetQueryThrottlingLatencyGoal");
	}

	public void SetQueryThrottlingLatencyMultiplier(QueryThrottlingTier tier, int multiplier, Guid? tenant)
	{
		Guid guid = ValidateAndGetTenantId(tenant);
		if (multiplier <= 0)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.QueryThrottling_InvalidThrottlingSetting));
		}
		for (int i = 0; i < Enum.GetValues(typeof(QueryThrottlingTier)).Length; i++)
		{
			int queryThrottlingLatencyMultiplier = GetQueryThrottlingLatencyMultiplier((QueryThrottlingTier)i, guid);
			if (queryThrottlingLatencyMultiplier > 0 && i < (int)tier && multiplier < queryThrottlingLatencyMultiplier)
			{
				ULS.SendTraceTag(1978497u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Cannot set multiplier for tenant '{0}' tier '{1}' to '{2}' because it is less than multiplier '{3}' for higher tier '{4}'", guid.ToString(), tier.ToString(), multiplier, queryThrottlingLatencyMultiplier.ToString(), ((QueryThrottlingTier)i).ToString());
				throw new ArgumentException("QueryThrottling_IncorrectQueryThrottlingLatencyMultiplierOrder");
			}
			if (queryThrottlingLatencyMultiplier > 0 && i > (int)tier && multiplier > queryThrottlingLatencyMultiplier)
			{
				ULS.SendTraceTag(1978498u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Cannot set multiplier for tenant '{0}' tier '{1}' to '{2}' because it is greater than multiplier '{3}' for lower tier '{4}'", guid.ToString(), tier.ToString(), multiplier, queryThrottlingLatencyMultiplier.ToString(), ((QueryThrottlingTier)i).ToString());
				throw new ArgumentException("QueryThrottling_IncorrectQueryThrottlingLatencyMultiplierOrder");
			}
		}
		ULS.SendTraceTag(1978499u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SetQueryThrottlingLatencyMultiplier() is called, TenantId={0}", guid);
		UpdateThrottlingSettingValue(guid, ThrottlingDatabaseConstants.GetLatencyMultiplierSettingName(tier), multiplier, "SetQueryThrottlingLatencyMultiplier");
	}

	public void SetCPUQueryThrottlingThreshold(int threshold)
	{
		Guid tenantId = ValidateAndGetTenantId(null);
		ULS.SendTraceTag(1978500u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SetCPUQueryThrottlingThreshold()");
		if (threshold <= 0 || threshold > 100)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.QueryThrottling_InvalidThrottlingSetting));
		}
		UpdateThrottlingSettingValue(tenantId, "CpuThreshold", threshold, "SetCPUQueryThrottlingThreshold");
	}

	public void SetLoadBasedQueryThrottlingThreshold(int threshold)
	{
		Guid tenantId = ValidateAndGetTenantId(null);
		ULS.SendTraceTag(1978501u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SetLoadBasedQueryThrottlingThreshold()");
		if (threshold <= 0)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.QueryThrottling_InvalidThrottlingSetting));
		}
		UpdateThrottlingSettingValue(tenantId, "LoadThreshold", threshold, "SetLoadBasedQueryThrottlingThreshold");
	}

	public void ResetQueryThrottlingLatencyGoal(Guid tenant)
	{
		Guid guid = ValidateAndGetTenantId(tenant);
		ThrowIfReadOnly(guid);
		ULS.SendTraceTag(1978502u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ResetQueryThrottlingLatencyGoal() is called, TenantId={0}", guid);
		ResetThrottlingSettingValue(guid, "LatencyGoal", "ResetQueryThrottlingLatencyGoal");
	}

	public void ResetQueryThrottlingLatencyMultipliers(Guid tenant)
	{
		Guid guid = ValidateAndGetTenantId(tenant);
		ThrowIfReadOnly(guid);
		ULS.SendTraceTag(1978503u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ResetQueryThrottlingLatencyMultipliers() is called, TenantId={0}", guid);
		ResetThrottlingSettingValue(guid, ThrottlingDatabaseConstants.GetWildcardLatencyMultiplierSettingName(), "ResetQueryThrottlingLatencyMultipliers");
	}

	public void AddExclusionRule(string property, string value)
	{
		string exclusionRuleSettingName = ThrottlingDatabaseConstants.GetExclusionRuleSettingName(ThrottlingDatabaseConstants.GetCanonicalPropertyName(property), ThrottlingDatabaseConstants.GetCanonicalOperatorName("="), value);
		if (exclusionRuleSettingName.Length > 440)
		{
			throw new ArgumentException("Property and value combination is too long.");
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(9218056u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Add query exclusion rule: <name>{0}</name>", exclusionRuleSettingName);
		}
		UpdateThrottlingSettingValue(Guid.Empty, exclusionRuleSettingName, 1, "AddExclusionRule");
	}

	public void AddExclusionRule(string property, string exclusionOperator, string value)
	{
		string exclusionRuleSettingName = ThrottlingDatabaseConstants.GetExclusionRuleSettingName(ThrottlingDatabaseConstants.GetCanonicalPropertyName(property), ThrottlingDatabaseConstants.GetCanonicalOperatorName(exclusionOperator), value);
		if (exclusionRuleSettingName.Length > 440)
		{
			throw new ArgumentException("Property and value combination is too long.");
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(8782420u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Add query exclusion rule: <name>{0}</name>", exclusionRuleSettingName);
		}
		UpdateThrottlingSettingValue(Guid.Empty, exclusionRuleSettingName, 1, "AddExclusionRule");
	}

	public void AddExclusionRule(string[] properties, string[] exclusionOperators, string[] values)
	{
		if (properties.Length == exclusionOperators.Length && exclusionOperators.Length == values.Length)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < properties.Length; i++)
			{
				stringBuilder.Append(ThrottlingDatabaseConstants.GetExclusionGroupSettingName(ThrottlingDatabaseConstants.GetCanonicalPropertyName(properties[i]), ThrottlingDatabaseConstants.GetCanonicalOperatorName(exclusionOperators[i]), values[i]));
			}
			if (stringBuilder.Length > 440)
			{
				throw new ArgumentException("Property and value combination is too long.");
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium))
			{
				ULS.SendTraceTag(8782421u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Add query exclusion rule: <name>{0}</name>", stringBuilder.ToString());
			}
			UpdateThrottlingSettingValue(Guid.Empty, stringBuilder.ToString(), 1, "AddExclusionRule");
			return;
		}
		throw new ArgumentException($"Same number of properties, operators and values must be provided. Counts - Property:{properties.Length},Operators:{exclusionOperators.Length},Values:{values.Length}");
	}

	public void RemoveExclusionRule(string property, string value, bool partialMatch = false)
	{
		string exclusionRuleSettingName = ThrottlingDatabaseConstants.GetExclusionRuleSettingName(ThrottlingDatabaseConstants.GetCanonicalPropertyName(property), ThrottlingDatabaseConstants.GetCanonicalOperatorName("="), value);
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(8782422u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Remove query exclusion rule: <name>{0}</name>", exclusionRuleSettingName);
		}
		ResetThrottlingSettingValue(Guid.Empty, exclusionRuleSettingName, "RemoveExclusionRule", partialMatch);
	}

	public void RemoveExclusionRule(string property, string exclusionOperator, string value, bool partialMatch = false)
	{
		string exclusionRuleSettingName = ThrottlingDatabaseConstants.GetExclusionRuleSettingName(ThrottlingDatabaseConstants.GetCanonicalPropertyName(property), ThrottlingDatabaseConstants.GetCanonicalOperatorName(exclusionOperator), value);
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(8782423u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Remove query exclusion rule: <name>{0}</name>", exclusionRuleSettingName);
		}
		ResetThrottlingSettingValue(Guid.Empty, exclusionRuleSettingName, "RemoveExclusionRule", partialMatch);
	}

	public void RemoveExclusionRule(string[] properties, string[] exclusionOperators, string[] values, bool partialMatch = false)
	{
		if (properties.Length == exclusionOperators.Length && exclusionOperators.Length == values.Length)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < properties.Length; i++)
			{
				stringBuilder.Append(ThrottlingDatabaseConstants.GetExclusionGroupSettingName(ThrottlingDatabaseConstants.GetCanonicalPropertyName(properties[i]), ThrottlingDatabaseConstants.GetCanonicalOperatorName(exclusionOperators[i]), values[i]));
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium))
			{
				ULS.SendTraceTag(8782424u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Remove query exclusion rule: <name>{0}</name>", stringBuilder);
			}
			ResetThrottlingSettingValue(Guid.Empty, stringBuilder.ToString(), "RemoveExclusionRule", partialMatch);
			return;
		}
		throw new ArgumentException($"Same number of properties, operators and values must be provided. Counts - Property:{properties.Length},Operators:{exclusionOperators.Length},Values:{values.Length}");
	}

	public IEnumerable<string> GetQueryExclusionRules()
	{
		List<string> list = new List<string>();
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetQueryThrottlingSettings");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			AddParametersForGetAllSettings(sqlCommand);
			using SqlDataReader sqlDataReader = _SqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
			}
			sqlDataReader.NextResult();
			while (sqlDataReader.Read())
			{
				sqlDataReader.GetGuid(sqlDataReader.GetOrdinal("TenantId"));
				string text = sqlDataReader.GetString(sqlDataReader.GetOrdinal("SettingName"));
				int @int = sqlDataReader.GetInt32(sqlDataReader.GetOrdinal("Value"));
				bool boolean = sqlDataReader.GetBoolean(sqlDataReader.GetOrdinal("IsDeleted"));
				if (text != null && (text.StartsWith("Exclude:", StringComparison.OrdinalIgnoreCase) || text.StartsWith("[ExclusionRuleBegin]", StringComparison.OrdinalIgnoreCase)) && @int != 0 && !boolean)
				{
					list.Add(text);
				}
			}
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
		return list;
	}

	public void QueryThrottlingCacheMappingUpdate(DateTime m_lastRefreshTime, ref ConcurrentDictionary<Guid, ConcurrentDictionary<int, QueryThrottlingTier>> m_tierMapping, ref ConcurrentDictionary<Guid, ConcurrentDictionary<string, int>> m_settingMapping, ref object cacheLock, ref IList<QueryExclusionRule[]> m_blockRuleMapping)
	{
		if (m_lastRefreshTime < SqlDateTime.MinValue.Value)
		{
			m_lastRefreshTime = SqlDateTime.MinValue.Value;
		}
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetQueryThrottlingSettings");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@LastUpdateTime", SqlDbType.DateTime).Value = m_lastRefreshTime;
		using IDataReader dataReader = _SqlSession.ExecuteReader(sqlCommand);
		QueryThrottlingSettings.ReadThrottlingTiers(dataReader, ref m_tierMapping);
		dataReader.NextResult();
		QueryThrottlingSettings.ReadThrottlingSettings(dataReader, ref m_settingMapping, ref cacheLock, ref m_blockRuleMapping);
	}

	public void Dispose()
	{
	}

	private int GetThrottlingSettingValue(Guid tenantId, string settingName, string functionName)
	{
		int result = -1;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetQueryThrottlingSetting");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			AddParametersForGetSetting(sqlCommand, tenantId, settingName);
			_SqlSession.ExecuteNonQuery(sqlCommand);
			ThrowOnSqlReturnError(sqlCommand, functionName);
			result = Convert.ToInt32(sqlCommand.Parameters["Value"].Value);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
		return result;
	}

	private void UpdateThrottlingSettingValue(Guid tenantId, string settingName, int value, string functionName)
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_UpdateQueryThrottlingSetting");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			AddParametersForUpdateSetting(sqlCommand, tenantId, settingName, value);
			_SqlSession.ExecuteNonQuery(sqlCommand);
			ThrowOnSqlReturnError(sqlCommand, functionName);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	private void ResetThrottlingSettingValue(Guid tenantId, string settingName, string functionName, bool partialMatch = true)
	{
		DataVerification.ThrowIfReadOnly(tenantId == SearchObjectOwner.DefaultTenantId, tenantId.GetType().Name);
		try
		{
			using SqlCommand sqlCommand = (partialMatch ? new SqlCommand("proc_MSS_DeleteQueryThrottlingSetting") : new SqlCommand("proc_MSS_DeleteExactQueryThrottlingSetting"));
			sqlCommand.CommandType = CommandType.StoredProcedure;
			AddParametersForDeleteSetting(sqlCommand, tenantId, settingName);
			_SqlSession.ExecuteNonQuery(sqlCommand);
			ThrowOnSqlReturnError(sqlCommand, functionName);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	private Guid GetTenantId(Guid? tenant)
	{
		Guid result = SearchObjectOwner.DefaultTenantId;
		if (tenant.HasValue && tenant.Value != Guid.Empty)
		{
			result = tenant.Value;
		}
		return result;
	}

	private Guid ValidateAndGetTenantId(Guid? tenant)
	{
		Guid result = SearchObjectOwner.DefaultTenantId;
		if (tenant.HasValue && tenant.Value != Guid.Empty)
		{
			if (tenant.Value == SearchObjectOwner.DefaultTenantId)
			{
				throw new ArgumentException(StringResourceManager.GetString(LocStringId.QueryThrottling_InvalidTenant));
			}
			result = tenant.Value;
		}
		return result;
	}

	private void AddParametersForGetSetting(SqlCommand command, Guid tenantId, string settingName)
	{
		command.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
		command.Parameters.Add("SettingName", SqlDbType.NVarChar).Value = settingName;
		command.Parameters.Add("Value", SqlDbType.Int);
		command.Parameters["Value"].Direction = ParameterDirection.Output;
		command.Parameters.Add("ReturnValue", SqlDbType.Int);
		command.Parameters["ReturnValue"].Direction = ParameterDirection.ReturnValue;
	}

	private void AddParametersForUpdateSetting(SqlCommand command, Guid tenantId, string settingName, int value)
	{
		command.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
		command.Parameters.Add("SettingName", SqlDbType.NVarChar).Value = settingName;
		command.Parameters.Add("Value", SqlDbType.Int).Value = value;
		command.Parameters.Add("ReturnValue", SqlDbType.Int);
		command.Parameters["ReturnValue"].Direction = ParameterDirection.ReturnValue;
	}

	private void AddParametersForDeleteSetting(SqlCommand command, Guid tenantId, string settingName)
	{
		command.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
		command.Parameters.Add("SettingName", SqlDbType.NVarChar).Value = settingName;
		command.Parameters.Add("ReturnValue", SqlDbType.Int);
		command.Parameters["ReturnValue"].Direction = ParameterDirection.ReturnValue;
	}

	private void AddParametersForGetAllSettings(SqlCommand command)
	{
		command.Parameters.Add("LastUpdateTime", SqlDbType.DateTime).Value = DateTime.UtcNow;
	}

	private void ThrowOnSqlReturnError(SqlCommand command, string operation)
	{
		int num = Convert.ToInt32(command.Parameters["ReturnValue"].Value);
		if (num != 0)
		{
			ULS.SendTraceTag(1978504u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error in {0}. Error Code: {1}", operation, command.Parameters["ReturnValue"].Value as string);
			QueryPipelineErrorHandler.TranslateSqlErrorCodeToException(num, operation);
		}
	}

	private void ThrowIfReadOnly(Guid tenantId)
	{
		DataVerification.ThrowIfReadOnly(tenantId == SearchObjectOwner.DefaultTenantId, tenantId.GetType().Name);
	}
}
