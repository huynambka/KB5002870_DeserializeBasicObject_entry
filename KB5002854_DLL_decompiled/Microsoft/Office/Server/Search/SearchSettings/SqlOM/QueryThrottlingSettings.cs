using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.Query.Throttling;
using Microsoft.Office.Server.Search.SearchSettings.DatabaseSession;
using Microsoft.Office.Server.Search.SearchSettings.SqlOM.Query;

namespace Microsoft.Office.Server.Search.SearchSettings.SqlOM;

internal class QueryThrottlingSettings : QuerySearchSettings, IQueryThrottlingOperations, IDisposable, IQueryThrottlingCache
{
	private const string _LogContext = "SS QueryThrottlingSettings";

	private const int _MaxQueryExclusionRuleLength = 440;

	public QueryThrottlingSettings(ISearchServiceApplicationAccessor searchAccessor, Microsoft.Office.Server.Search.SearchSettings.DatabaseSession.IDbSession dbSession)
	{
		if (dbSession == null)
		{
			throw new ArgumentNullException("dbSession");
		}
		base.Initialize(dbSession, "SS QueryThrottlingSettings");
	}

	public int GetQueryThrottlingLatencyGoal(Guid? tenant)
	{
		Guid tenantId = GetTenantId(tenant);
		ULS.SendTraceTag(19792392u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogFormat("GetQueryThrottlingLatencyGoal() is called, TenantId={0}", tenantId));
		return GetThrottlingSettingValue(tenantId, "LatencyGoal", "GetQueryThrottlingLatencyGoal");
	}

	public int GetQueryThrottlingLatencyMultiplier(QueryThrottlingTier tier, Guid? tenant)
	{
		Guid tenantId = GetTenantId(tenant);
		ULS.SendTraceTag(19792393u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogFormat("GetQueryThrottlingLatencyMultiplier() is called, TenantId={0}", tenantId));
		return GetThrottlingSettingValue(tenantId, ThrottlingDatabaseConstants.GetLatencyMultiplierSettingName(tier), "GetQueryThrottlingLatencyMultiplier");
	}

	public int GetCPUQueryThrottlingThreshold()
	{
		Guid tenantId = ValidateAndGetTenantId(null);
		ULS.SendTraceTag(19792394u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogFormat("GetCPUQueryThrottlingThreshold()"));
		return GetThrottlingSettingValue(tenantId, "CpuThreshold", "GetCPUQueryThrottlingThreshold");
	}

	public int GetLoadBasedQueryThrottlingThreshold()
	{
		Guid tenantId = ValidateAndGetTenantId(null);
		ULS.SendTraceTag(19792395u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogFormat("GetLoadBasedQueryThrottlingThreshold()"));
		return GetThrottlingSettingValue(tenantId, "LoadThreshold", "GetLoadBasedQueryThrottlingThreshold");
	}

	public List<Guid> GetQueryThrottlingLatencyOverridenTenants()
	{
		List<Guid> list = new List<Guid>();
		ULS.SendTraceTag(19792396u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogFormat("GetQueryThrottlingLatencyOverridenTenants()"));
		try
		{
			using SqlCommand command = new SqlCommand("proc_MSS_GetQueryThrottlingSettingsOverridenTenants");
			using IDataReader dataReader = base.DbSession.ExecuteReader(command);
			ThrowOnSqlReturnError(command, "GetQueryThrottlingLatencyOverridenTenants");
			while (dataReader.Read())
			{
				Guid item = (dataReader.IsDBNull(0) ? Guid.Empty : dataReader.GetGuid(0));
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
		ULS.SendTraceTag(19792397u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogFormat("SetQueryThrottlingLatencyGoal() is called, TenantId={0}", guid));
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
				ULS.SendTraceTag(19792398u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogFormat("Cannot set multiplier for tenant '{0}' tier '{1}' to '{2}' because it is less than multiplier '{3}' for higher tier '{4}'", guid.ToString(), tier.ToString(), multiplier, queryThrottlingLatencyMultiplier.ToString(), ((QueryThrottlingTier)i).ToString()));
				throw new ArgumentException("QueryThrottling_IncorrectQueryThrottlingLatencyMultiplierOrder");
			}
			if (queryThrottlingLatencyMultiplier > 0 && i > (int)tier && multiplier > queryThrottlingLatencyMultiplier)
			{
				ULS.SendTraceTag(19792399u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogFormat("Cannot set multiplier for tenant '{0}' tier '{1}' to '{2}' because it is greater than multiplier '{3}' for lower tier '{4}'", guid.ToString(), tier.ToString(), multiplier, queryThrottlingLatencyMultiplier.ToString(), ((QueryThrottlingTier)i).ToString()));
				throw new ArgumentException("QueryThrottling_IncorrectQueryThrottlingLatencyMultiplierOrder");
			}
		}
		ULS.SendTraceTag(19792400u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogFormat("SetQueryThrottlingLatencyMultiplier() is called, TenantId={0}", guid));
		UpdateThrottlingSettingValue(guid, ThrottlingDatabaseConstants.GetLatencyMultiplierSettingName(tier), multiplier, "SetQueryThrottlingLatencyMultiplier");
	}

	public void SetCPUQueryThrottlingThreshold(int threshold)
	{
		Guid tenantId = ValidateAndGetTenantId(null);
		ULS.SendTraceTag(19792401u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogFormat("SetCPUQueryThrottlingThreshold()"));
		if (threshold <= 0 || threshold > 100)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.QueryThrottling_InvalidThrottlingSetting));
		}
		UpdateThrottlingSettingValue(tenantId, "CpuThreshold", threshold, "SetCPUQueryThrottlingThreshold");
	}

	public void SetLoadBasedQueryThrottlingThreshold(int threshold)
	{
		Guid tenantId = ValidateAndGetTenantId(null);
		ULS.SendTraceTag(19792402u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogFormat("SetLoadBasedQueryThrottlingThreshold()"));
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
		ULS.SendTraceTag(19792403u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogFormat("ResetQueryThrottlingLatencyGoal() is called, TenantId={0}", guid));
		ResetThrottlingSettingValue(guid, "LatencyGoal", "ResetQueryThrottlingLatencyGoal");
	}

	public void ResetQueryThrottlingLatencyMultipliers(Guid tenant)
	{
		Guid guid = ValidateAndGetTenantId(tenant);
		ThrowIfReadOnly(guid);
		ULS.SendTraceTag(19792404u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogFormat("ResetQueryThrottlingLatencyMultipliers() is called, TenantId={0}", guid));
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
			ULS.SendTraceTag(19792405u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogFormat("Add query exclusion rule: <name>{0}</name>", exclusionRuleSettingName));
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
			ULS.SendTraceTag(19792406u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogFormat("Add query exclusion rule: <name>{0}</name>"), exclusionRuleSettingName);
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
				ULS.SendTraceTag(19792407u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogFormat("Add query exclusion rule: <name>{0}</name>", stringBuilder.ToString()));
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
			ULS.SendTraceTag(19792408u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogFormat("Remove query exclusion rule: <name>{0}</name>", exclusionRuleSettingName));
		}
		ResetThrottlingSettingValue(Guid.Empty, exclusionRuleSettingName, "RemoveExclusionRule", partialMatch);
	}

	public void RemoveExclusionRule(string property, string exclusionOperator, string value, bool partialMatch = false)
	{
		string exclusionRuleSettingName = ThrottlingDatabaseConstants.GetExclusionRuleSettingName(ThrottlingDatabaseConstants.GetCanonicalPropertyName(property), ThrottlingDatabaseConstants.GetCanonicalOperatorName(exclusionOperator), value);
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(19792409u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogFormat("Remove query exclusion rule: <name>{0}</name>", exclusionRuleSettingName));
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
				ULS.SendTraceTag(19792410u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogFormat("Remove query exclusion rule: <name>{0}</name>", stringBuilder));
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
			using IDataReader dataReader = base.DbSession.ExecuteReader(sqlCommand);
			while (dataReader.Read())
			{
			}
			dataReader.NextResult();
			while (dataReader.Read())
			{
				dataReader.GetGuid(dataReader.GetOrdinal("TenantId"));
				string text = dataReader.GetString(dataReader.GetOrdinal("SettingName"));
				int @int = dataReader.GetInt32(dataReader.GetOrdinal("Value"));
				bool boolean = dataReader.GetBoolean(dataReader.GetOrdinal("IsDeleted"));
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

	private int GetThrottlingSettingValue(Guid tenantId, string settingName, string functionName)
	{
		int result = -1;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetQueryThrottlingSetting");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			AddParametersForGetSetting(sqlCommand, tenantId, settingName);
			base.DbSession.ExecuteNonQuery(sqlCommand);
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
			base.DbSession.ExecuteNonQuery(sqlCommand);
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
			base.DbSession.ExecuteNonQuery(sqlCommand);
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
		if (Convert.ToInt32(command.Parameters["ReturnValue"].Value) != 0)
		{
			ULS.SendTraceTag(19792411u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogFormat("Error in {0}. Error Code: {1}", operation, command.Parameters["ReturnValue"].Value as string));
		}
	}

	private void ThrowIfReadOnly(Guid tenantId)
	{
		DataVerification.ThrowIfReadOnly(tenantId == SearchObjectOwner.DefaultTenantId, tenantId.GetType().Name);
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
		using IDataReader dataReader = base.DbSession.ExecuteReader(sqlCommand);
		ReadThrottlingTiers(dataReader, ref m_tierMapping);
		dataReader.NextResult();
		ReadThrottlingSettings(dataReader, ref m_settingMapping, ref cacheLock, ref m_blockRuleMapping);
	}

	internal static void ReadThrottlingTiers(IDataReader reader, ref ConcurrentDictionary<Guid, ConcurrentDictionary<int, QueryThrottlingTier>> m_tierMapping)
	{
		while (reader.Read())
		{
			Guid guid = reader.GetGuid(reader.GetOrdinal("TenantId"));
			int @int = reader.GetInt32(reader.GetOrdinal("ClientType"));
			int tier = reader.GetInt32(reader.GetOrdinal("Tier"));
			bool boolean = reader.GetBoolean(reader.GetOrdinal("IsDeleted"));
			if (!m_tierMapping.TryGetValue(guid, out var value))
			{
				value = new ConcurrentDictionary<int, QueryThrottlingTier>();
				if (!m_tierMapping.TryAdd(guid, value))
				{
					value = m_tierMapping.GetOrAdd(guid, new ConcurrentDictionary<int, QueryThrottlingTier>());
				}
			}
			if (!boolean)
			{
				value.AddOrUpdate(@int, (QueryThrottlingTier)tier, (int key, QueryThrottlingTier oldValue) => (QueryThrottlingTier)tier);
				continue;
			}
			value.TryRemove(@int, out var _);
			if (value.IsEmpty)
			{
				m_tierMapping.TryRemove(guid, out var _);
			}
		}
	}

	internal static void ReadThrottlingSettings(IDataReader reader, ref ConcurrentDictionary<Guid, ConcurrentDictionary<string, int>> m_settingMapping, ref object m_blockRuleLock, ref IList<QueryExclusionRule[]> m_blockRuleMapping)
	{
		IList<QueryExclusionRule[]> list = new List<QueryExclusionRule[]>();
		while (reader.Read())
		{
			Guid guid = reader.GetGuid(reader.GetOrdinal("TenantId"));
			string text = reader.GetString(reader.GetOrdinal("SettingName"));
			int value = reader.GetInt32(reader.GetOrdinal("Value"));
			bool boolean = reader.GetBoolean(reader.GetOrdinal("IsDeleted"));
			bool skipped = false;
			QueryExclusionRule[] item = ExtractQueryExclusionRules(text, value, boolean, out skipped).ToArray();
			if (!skipped)
			{
				list.Add(item);
				continue;
			}
			if (!m_settingMapping.TryGetValue(guid, out var value2))
			{
				value2 = new ConcurrentDictionary<string, int>();
				if (!m_settingMapping.TryAdd(guid, value2))
				{
					value2 = m_settingMapping.GetOrAdd(guid, new ConcurrentDictionary<string, int>());
				}
			}
			if (!boolean)
			{
				value2.AddOrUpdate(text, value, (string key, int oldValue) => value);
				continue;
			}
			value2.TryRemove(text, out var _);
			if (value2.IsEmpty)
			{
				m_settingMapping.TryRemove(guid, out var _);
			}
		}
		lock (m_blockRuleLock)
		{
			m_blockRuleMapping = list;
		}
	}

	internal static bool ExtractQueryExclusionRule(string input, out QueryExclusionRule queryExclusionRule)
	{
		if (!input.StartsWith("Exclude:"))
		{
			queryExclusionRule = null;
			return false;
		}
		int length = "Exclude:".Length;
		string text = input.Substring(length);
		int num = text.IndexOf("=", 0, StringComparison.OrdinalIgnoreCase);
		string pattern = string.Format("(.*){0}(.*)", "(={eop:(?:equals|contains|startswith|endswith|regex)})");
		Match match = Regex.Match(text, pattern);
		bool success = match.Success;
		if (num > 0)
		{
			string text2;
			string text3;
			string text4;
			if (success)
			{
				text2 = match.Groups[1].Value;
				text3 = match.Groups[2].Value;
				text4 = match.Groups[3].Value;
			}
			else
			{
				text2 = text.Substring(0, num);
				text3 = "=";
				text4 = text.Substring(num + 1);
			}
			if (string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3) || string.IsNullOrEmpty(text4))
			{
				queryExclusionRule = null;
				return false;
			}
			queryExclusionRule = new QueryExclusionRule(text2, text3, text4);
			return true;
		}
		ULS.SendTraceTag(19792412u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Invalid query exclusion setting in query throttling settings database (ignored): {0}", input);
		queryExclusionRule = null;
		return false;
	}

	internal static IEnumerable<QueryExclusionRule> ExtractQueryExclusionRules(string input, int value, bool isDeleted, out bool skipped)
	{
		skipped = false;
		bool flag = false;
		bool flag2 = false;
		List<QueryExclusionRule> list = new List<QueryExclusionRule>();
		MatchCollection matchCollection = Regex.Matches(input, "\\[ExclusionRuleBegin\\](.*?)\\[ExclusionRuleEnd\\]");
		if (input != null)
		{
			flag = input.StartsWith("Exclude:", StringComparison.OrdinalIgnoreCase);
			flag2 = matchCollection.Count > 0;
		}
		if (!flag && !flag2)
		{
			skipped = true;
			return list;
		}
		if (value != 0 && !isDeleted)
		{
			if (flag)
			{
				if (ExtractQueryExclusionRule(input, out var queryExclusionRule))
				{
					list.Add(queryExclusionRule);
				}
			}
			else if (flag2)
			{
				foreach (Match item in matchCollection)
				{
					if (ExtractQueryExclusionRule(item.Groups[1].Value, out var queryExclusionRule2))
					{
						list.Add(queryExclusionRule2);
					}
				}
			}
		}
		if (list.Count == 0)
		{
			skipped = true;
		}
		return list;
	}
}
