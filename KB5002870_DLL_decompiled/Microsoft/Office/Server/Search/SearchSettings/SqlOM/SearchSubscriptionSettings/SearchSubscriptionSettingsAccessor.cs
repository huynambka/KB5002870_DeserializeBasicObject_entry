using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Flighting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.REST;
using Microsoft.Office.Server.Search.SearchSettings.DatabaseSession;
using Microsoft.Office.Server.Search.SearchSubscriptionSettings;
using Microsoft.Office.Server.Search.lib.OM.SearchSubscriptionSettings;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.SearchSettings.SqlOM.SearchSubscriptionSettings;

internal class SearchSubscriptionSettingsAccessor : ISearchSubscriptionSettings, ISearchSettingsConfiguration, IDisposable
{
	private const int InitialSleepDurationInSeconds = 5;

	private const int SleepIncremenetMultiplicationFactor = 2;

	private const int MaxRetryNumberForSettingsVersionCheck = 10;

	private const int MaxRetryNumberForDBOperation = 8;

	private const string ReadonlyFailureMessage = "Current SearchFarmTenant row is readonly";

	private const string VersionCheckFailureMessage = "SettingsVersion number of the row does not match with database";

	private const string TenantNotFoundFailureMessage = "Cannot find SearchFarmTenant with provided tenant ID";

	private const string RealmIdNotMatchFailureMessage = "SearchFarmTenant realm Id does not match";

	private static readonly string TenantIdNullOrEmpty = "TenantId can not be NULL or empty";

	public IDbSession DbSession { get; set; }

	IDbSession ISearchSettingsConfiguration.DbSession
	{
		get
		{
			return DbSession;
		}
		set
		{
			DbSession = value;
		}
	}

	void ISearchSettingsConfiguration.Initialize(IDbSession dbSession)
	{
		Initialize(dbSession);
	}

	public void Dispose()
	{
		DbSession = null;
	}

	public IDictionary<string, object> GetSettings(Guid tenantId)
	{
		if (ISTWSSearchSubscriptionSettingsFlightDisabled())
		{
			return null;
		}
		return GetSettingsWithRetries(tenantId, 8);
	}

	public SearchTenantSettings GetSearchTenantSettings(Guid tenantId)
	{
		return GetSearchTenantSettingsWithRetries(tenantId, 8);
	}

	public SearchTenantSettings GetSearchTenantSettingsByRealmId(Guid realmId)
	{
		return GetSearchTenantSettingsByRealmIdWithRetries(realmId, 8);
	}

	public IList<SearchTenantSettings> GetAllSearchTenantSettings(bool includeInactive = false)
	{
		return GetAllSearchTenantSettingsWithRetries(includeInactive, 8);
	}

	public void Initialize(IDbSession dbSession)
	{
		DbSession = dbSession;
	}

	public void AddSearchSubscriptionSettings(Guid tenantId, IDictionary<string, object> settings, Guid realmId)
	{
		if (ISTWSSearchSubscriptionSettingsFlightDisabled())
		{
			return;
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSSearchTenantSettings))
		{
			UpsertSearchTenantSettings(tenantId, settings, realmId);
			return;
		}
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_AddSearchSubscriptionSettings");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			sqlCommand.Parameters.Add("Settings", SqlDbType.VarBinary).Value = SearchSubscriptionSettingsUtils.SerializeSettings(settings);
			sqlCommand.Parameters.Add("RealmId", SqlDbType.UniqueIdentifier).Value = realmId;
			DbSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public void RemoveSearchSubscriptionSettings(Guid tenantId, bool forceRemove = false)
	{
		if (ISTWSSearchSubscriptionSettingsFlightDisabled())
		{
			return;
		}
		try
		{
			if (!forceRemove && !SPKillSwitch.IsActivated(new Guid("4c65ff99-646d-4a07-a625-8c5409fd3c27"), "11/28/2017", "RemoveSearchSubscriptionSettingsKillSwitch"))
			{
				SearchTenantSettings searchTenantSettings = GetSearchTenantSettings(tenantId);
				if (searchTenantSettings != null && searchTenantSettings.Settings != null)
				{
					bool result = false;
					if (searchTenantSettings.Settings.ContainsKey("Migrating") && searchTenantSettings.Settings["Migrating"] != null)
					{
						bool.TryParse(searchTenantSettings.Settings["Migrating"].ToString(), out result);
					}
					if (result)
					{
						ULS.SendTraceTag(33662871u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "RemoveSearchSubscriptionSettings: Found tenant [{0}] has migrating state, setting MigratedDate property.", tenantId.ToString());
						UpdateSearchTenantActiveState(tenantId, isActive: false);
						UpdateSearchTenantReadonlyState(tenantId, isReadonly: false);
						List<string> settingsToKeep = new List<string> { "MS.SP.AuthRealm", "InstanceId", "TargetSearchFarmLabel" };
						IEnumerable<string> properties = searchTenantSettings.Settings.Keys.Where((string key) => !settingsToKeep.Any((string s) => s.Equals(key)));
						RemoveSettingsProperties(tenantId, properties);
						IDictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary["MigratedDate"] = DateTime.UtcNow;
						UpsertSearchTenantSettings(tenantId, dictionary, searchTenantSettings.RealmId);
						UpdateSearchTenantReadonlyState(tenantId, isReadonly: true);
						return;
					}
					if (searchTenantSettings.Settings.ContainsKey("MigratedDate") && searchTenantSettings.Settings["MigratedDate"] != null)
					{
						string text = string.Format("RemoveSearchSubscriptionSettings: Cannot remove search tenant settings for tenant [{0}] which was migrated on [{1:u}].", tenantId.ToString(), searchTenantSettings.Settings["MigratedDate"]);
						ULS.SendTraceTag(33662872u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text);
						throw new InvalidOperationException(text);
					}
					ULS.SendTraceTag(33662873u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "RemoveSearchSubscriptionSettings: No migration state found for tenant [{0}], remove search subscription settings.", tenantId.ToString());
				}
			}
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_RemoveSearchSubscriptionSettings");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			ExecuteNonQueryWithRetries(sqlCommand, tenantId, 8);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public Guid GetSiteSubscriptionIdByRealmId(Guid realmId)
	{
		if (ISTWSSearchSubscriptionSettingsFlightDisabled())
		{
			return Guid.Empty;
		}
		return GetSitesubcriptionIdByRealmIdWithRetries(realmId, 8);
	}

	public IDictionary<string, object> GetSettingsByRealmId(Guid realmId)
	{
		if (ISTWSSearchSubscriptionSettingsFlightDisabled())
		{
			return null;
		}
		return GetSettingsByRealmIdWithRetries(realmId, 8);
	}

	public void Import(SearchTenantSettings searchTenantSettings)
	{
		ImportWithRetries(searchTenantSettings, 8);
	}

	public void InitializeTenant(Guid tenantId, Guid realmId)
	{
		InitializeTenantWithRetries(tenantId, realmId, 8);
	}

	public void UpsertSearchTenantSettings(Guid tenantId, IDictionary<string, object> settings, Guid realmId)
	{
		UpsertSearchTenantSettingsWithRetries(tenantId, settings, realmId, 8);
	}

	public void UpdateSearchTenantActiveState(Guid tenantId, bool isActive)
	{
		UpdateSearchTenantActiveStateWithRetries(tenantId, isActive, 8);
	}

	public void UpdateSearchTenantReadonlyState(Guid tenantId, bool isReadonly)
	{
		UpdateSearchTenantReadonlyStateWithRetries(tenantId, isReadonly, 8);
	}

	public void RemoveSettingsProperties(Guid tenantId, IEnumerable<string> properties)
	{
		RemoveSettingsPropertiesWithRetries(tenantId, properties, 8);
	}

	private bool IsTWSSearchTenantSettingsFlightDisabled()
	{
		if (!VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1286082469))
		{
			return !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSSearchTenantSettings);
		}
		return false;
	}

	private bool ISTWSSearchSubscriptionSettingsFlightDisabled()
	{
		if (!VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1286082469))
		{
			return !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSSearchSubscriptionSettings);
		}
		return false;
	}

	private bool IsTWSTenantRoutingSettingsFlightDisabled()
	{
		if (!VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1286082469))
		{
			return !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSTenantRoutingSettings);
		}
		return false;
	}

	private byte[] ExecutePropertyBagReaderWithRetries(SqlCommand command, int maxTries)
	{
		int num = 5;
		for (int num2 = maxTries; num2 > 0; num2--)
		{
			try
			{
				using IDataReader dataReader = DbSession.ExecuteReader(command);
				if (dataReader.Read())
				{
					long bytes = dataReader.GetBytes(dataReader.GetOrdinal("Settings"), 0L, null, 0, 0);
					byte[] array = new byte[bytes];
					long bytes2 = dataReader.GetBytes(dataReader.GetOrdinal("Settings"), 0L, array, 0, (int)bytes);
					if (bytes2 != bytes)
					{
						ULS.SendTraceTag(24421264u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Read from database expected to be {0} bytes, but was {1} bytes when actually read.", bytes, bytes2);
						return null;
					}
					return array;
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(24421265u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Reading from SearchSettings DB caught following exception: {0}.", ex);
				if (num2 <= 1)
				{
					throw;
				}
				Thread.Sleep(TimeSpan.FromSeconds(num));
				num *= 2;
			}
		}
		return null;
	}

	private Guid ExecuteTenantIdReaderWithRetries(SqlCommand command, int maxTries)
	{
		int num = 5;
		for (int num2 = maxTries; num2 > 0; num2--)
		{
			try
			{
				using IDataReader dataReader = DbSession.ExecuteReader(command);
				if (dataReader.Read())
				{
					return (Guid)dataReader["TenantId"];
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(25809352u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Reading from SearchSettings DB caught following exception: {0}.", ex);
				if (num2 <= 1)
				{
					throw;
				}
				Thread.Sleep(TimeSpan.FromSeconds(num));
				num *= 2;
			}
		}
		return Guid.Empty;
	}

	private SearchTenantSettings ExecuteSearchTenantSettingsReaderWithRetries(SqlCommand command, int maxTries)
	{
		IList<SearchTenantSettings> list = ExecuteSearchTenantSettingsListReaderWithRetries(command, maxTries);
		if (list != null && list.Count == 1)
		{
			return list[0];
		}
		return null;
	}

	private IList<SearchTenantSettings> ExecuteSearchTenantSettingsListReaderWithRetries(SqlCommand command, int maxTries)
	{
		int num = 5;
		for (int num2 = maxTries; num2 > 0; num2--)
		{
			try
			{
				using IDataReader dataReader = DbSession.ExecuteReader(command);
				List<SearchTenantSettings> list = new List<SearchTenantSettings>();
				while (dataReader.Read())
				{
					long bytes = dataReader.GetBytes(dataReader.GetOrdinal("Settings"), 0L, null, 0, 0);
					byte[] buffer = new byte[bytes];
					long bytes2 = dataReader.GetBytes(dataReader.GetOrdinal("Settings"), 0L, buffer, 0, (int)bytes);
					if (bytes2 != bytes)
					{
						ULS.SendTraceTag(25203483u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Read from database expected to be {0} bytes, but was {1} bytes when actually read.", bytes, bytes2);
						throw new InvalidOperationException($"ExecuteSearchTenantSettingsListReaderWithRetries: Read from database expected to be {bytes} bytes, but was {bytes2} bytes when actually read.");
					}
					Guid tenantId = (Guid)dataReader["TenantId"];
					Guid realmId = (Guid)dataReader["RealmId"];
					bool isActive = (bool)dataReader["IsActive"];
					bool isReadonly = (bool)dataReader["IsReadonly"];
					long settingsVersion = (long)dataReader["SettingsVersion"];
					DateTime lastUpdateTimeUtc = (DateTime)dataReader["LastUpdateTimeUtc"];
					IDictionary<string, object> settings = SearchSubscriptionSettingsUtils.DeserializeSettings(buffer);
					TenantRoutingSettings tenantRoutingSettings = null;
					if (!IsTWSTenantRoutingSettingsFlightDisabled())
					{
						while (dataReader.Read())
						{
							QueryState queryState = (QueryState)(long)dataReader["QueryState"];
							DrainingState drainingState = (DrainingState)(long)dataReader["DrainingState"];
							int rollbackState = (int)dataReader["RollbackState"];
							int sKU = (int)dataReader["SKU"];
							int bucket = (int)dataReader["Bucket"];
							DateTime lastUpdateTimeUtc2 = (DateTime)dataReader["TenantRoutingSettingsLastUpdateTimeUtc"];
							TenantClassification tenantClassification = new TenantClassification(sKU, bucket);
							tenantRoutingSettings = new TenantRoutingSettings(tenantId, realmId, queryState, drainingState, rollbackState, tenantClassification, lastUpdateTimeUtc2);
						}
					}
					SearchTenantSettings item = new SearchTenantSettings(tenantId, realmId, isActive, isReadonly, settingsVersion, lastUpdateTimeUtc, settings, tenantRoutingSettings);
					list.Add(item);
				}
				return list;
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(25203484u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Reading from SearchSettings DB caught following exception: {0}.", ex);
				if (num2 <= 1)
				{
					throw;
				}
				Thread.Sleep(TimeSpan.FromSeconds(num));
				num *= 2;
			}
		}
		return null;
	}

	private IDictionary<string, object> GetSettingsWithRetries(Guid tenantId, int maxRetries)
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetSearchSubscriptionSettings");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			byte[] buffer = ExecutePropertyBagReaderWithRetries(sqlCommand, maxRetries);
			return SearchSubscriptionSettingsUtils.DeserializeSettings(buffer);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(24421266u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetSettings from SearchSettings DB caught following exception: {0}.", ex);
			throw;
		}
	}

	private SearchTenantSettings GetSearchTenantSettingsWithRetries(Guid tenantId, int maxRetries)
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.StoredProcedure;
			if (IsTWSTenantRoutingSettingsFlightDisabled())
			{
				sqlCommand.CommandText = "proc_MSS_GetSearchTenantSettingsByTenantId";
			}
			else
			{
				sqlCommand.CommandText = "proc_MSS_GetSearchTenantSettingsTenantRoutingSettingsByTenantId";
			}
			sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			return ExecuteSearchTenantSettingsReaderWithRetries(sqlCommand, maxRetries);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(25203485u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetSearchSettings from SearchSettings DB caught following exception: {0}.", ex);
			throw;
		}
	}

	private SearchTenantSettings GetSearchTenantSettingsByRealmIdWithRetries(Guid realmId, int maxRetries)
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand();
			if (IsTWSTenantRoutingSettingsFlightDisabled())
			{
				sqlCommand.CommandText = "proc_MSS_GetSearchTenantSettingsByRealmId";
			}
			else
			{
				sqlCommand.CommandText = "proc_MSS_GetSearchTenantSettingsTenantRoutingSettingsByRealmId";
			}
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("RealmId", SqlDbType.UniqueIdentifier).Value = realmId;
			return ExecuteSearchTenantSettingsReaderWithRetries(sqlCommand, maxRetries);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(33662874u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetSearchSettings from SearchSettings DB caught following exception: {0}.", ex);
			throw;
		}
	}

	private IList<SearchTenantSettings> GetAllSearchTenantSettingsWithRetries(bool includeInactive, int maxRetries)
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.StoredProcedure;
			if (IsTWSTenantRoutingSettingsFlightDisabled())
			{
				sqlCommand.CommandText = "proc_MSS_GetSearchTenantSettings";
			}
			else
			{
				sqlCommand.CommandText = "proc_MSS_GetSearchTenantSettingsTenantRoutingSettings";
			}
			sqlCommand.Parameters.Add("IncludeInactive", SqlDbType.Bit).Value = includeInactive;
			return ExecuteSearchTenantSettingsListReaderWithRetries(sqlCommand, maxRetries);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(25203486u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetSearchSettings from SearchSettings DB caught following exception: {0}.", ex);
			throw;
		}
	}

	private int ExecuteNonQueryWithRetries(SqlCommand command, Guid tenantId, int maxTries)
	{
		if (IsTWSSearchTenantSettingsFlightDisabled())
		{
			return -1;
		}
		int num = 5;
		for (int num2 = maxTries; num2 > 0; num2--)
		{
			try
			{
				if (DbSession.ExecuteNonQuery(command) == 1)
				{
					return 1;
				}
				return -1;
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(25203487u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchSubscriptionSettingsAccessor::ExecuteNonQueryWithRetries for tenantId {0} caught following exception: {1}.", tenantId, ex);
				if (ex.Message.Contains("Current SearchFarmTenant row is readonly") || ex.Message.Contains("SettingsVersion number of the row does not match with database") || ex.Message.Contains("Cannot find SearchFarmTenant with provided tenant ID") || ex.Message.Contains("SearchFarmTenant realm Id does not match") || ex.Message.Contains(TenantIdNullOrEmpty) || num2 <= 1)
				{
					throw;
				}
				Thread.Sleep(TimeSpan.FromSeconds(num));
				num *= 2;
			}
		}
		return -1;
	}

	private void InitializeTenantWithRetries(Guid tenantId, Guid realmId, int maxTries)
	{
		IDictionary<string, object> settings = new Dictionary<string, object>();
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_InitializeTenant");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			sqlCommand.Parameters.Add("Settings", SqlDbType.VarBinary).Value = SearchSubscriptionSettingsUtils.SerializeSettings(settings);
			sqlCommand.Parameters.Add("RealmId", SqlDbType.UniqueIdentifier).Value = realmId;
			ExecuteNonQueryWithRetries(sqlCommand, tenantId, maxTries);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	private void UpsertSearchTenantSettingsWithRetries(Guid tenantId, IDictionary<string, object> settings, Guid realmId, int maxTries)
	{
		int num = 10;
		while (num > 0)
		{
			try
			{
				SearchTenantSettings searchTenantSettings = GetSearchTenantSettings(tenantId);
				long num2 = 0L;
				if (searchTenantSettings != null)
				{
					num2 = searchTenantSettings.SettingsVersion;
					IDictionary<string, object> settings2 = searchTenantSettings.Settings;
					if (settings2 != null)
					{
						foreach (KeyValuePair<string, object> setting in settings)
						{
							settings2[setting.Key] = setting.Value;
						}
						settings = settings2;
					}
				}
				using SqlCommand sqlCommand = new SqlCommand("proc_MSS_UpsertSearchTenantSettings");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
				sqlCommand.Parameters.Add("Settings", SqlDbType.VarBinary).Value = SearchSubscriptionSettingsUtils.SerializeSettings(settings);
				sqlCommand.Parameters.Add("RealmId", SqlDbType.UniqueIdentifier).Value = realmId;
				sqlCommand.Parameters.Add("SettingsVersion", SqlDbType.BigInt).Value = num2;
				if (ExecuteNonQueryWithRetries(sqlCommand, tenantId, maxTries) == 1)
				{
					break;
				}
				throw new InvalidOperationException("UpsertSearchTenantSettingsWithRetries failed, 0 row has changed.");
			}
			catch (SqlException ex)
			{
				if (!ex.Message.Contains("SettingsVersion number of the row does not match with database"))
				{
					goto IL_0143;
				}
				num--;
				if (num <= 1)
				{
					QueryPipelineErrorHandler.TranslateSqlException(ex);
					goto IL_0143;
				}
				goto end_IL_011a;
				IL_0143:
				QueryPipelineErrorHandler.TranslateSqlException(ex);
				end_IL_011a:;
			}
		}
	}

	private void UpdateSearchTenantActiveStateWithRetries(Guid tenantId, bool isActive, int maxTries)
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_UpdateSearchTenantSettingsIsActiveFlag");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			sqlCommand.Parameters.Add("IsActive", SqlDbType.Bit).Value = isActive;
			ExecuteNonQueryWithRetries(sqlCommand, tenantId, maxTries);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	private void UpdateSearchTenantReadonlyStateWithRetries(Guid tenantId, bool isReadonly, int maxTries)
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_UpdateSearchTenantSettingsIsReadonlyFlag");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			sqlCommand.Parameters.Add("IsReadonly", SqlDbType.Bit).Value = isReadonly;
			ExecuteNonQueryWithRetries(sqlCommand, tenantId, maxTries);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	private void RemoveSettingsPropertiesWithRetries(Guid tenantId, IEnumerable<string> properties, int maxTries)
	{
		int num = 10;
		while (num > 0)
		{
			try
			{
				SearchTenantSettings searchTenantSettings = GetSearchTenantSettings(tenantId);
				if (searchTenantSettings == null)
				{
					throw new InvalidOperationException($"SearchSubscriptionSettingsAccessor::RemoveSettings: Cannot find Search tenant settings with provided tenant ID [{tenantId}]");
				}
				IDictionary<string, object> settings = searchTenantSettings.Settings;
				if (settings != null)
				{
					foreach (string property in properties)
					{
						if (settings.Keys.Contains(property))
						{
							if (property.Equals("MS.SP.AuthRealm"))
							{
								throw new InvalidOperationException(string.Format("RemoveSettingsPropertiesWithRetries failed, it is not allowed to remove key {0}.", "MS.SP.AuthRealm"));
							}
							settings.Remove(property);
						}
					}
				}
				using SqlCommand sqlCommand = new SqlCommand("proc_MSS_RemoveSearchTenantSettingsProperties");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
				sqlCommand.Parameters.Add("Settings", SqlDbType.VarBinary).Value = SearchSubscriptionSettingsUtils.SerializeSettings(settings);
				sqlCommand.Parameters.Add("SettingsVersion", SqlDbType.BigInt).Value = searchTenantSettings.SettingsVersion;
				if (ExecuteNonQueryWithRetries(sqlCommand, tenantId, maxTries) == 1)
				{
					break;
				}
				throw new InvalidOperationException("RemoveSettingsPropertiesWithRetries failed, 0 row has changed.");
			}
			catch (SqlException ex)
			{
				if (!ex.Message.Contains("SettingsVersion number of the row does not match with database"))
				{
					goto IL_0155;
				}
				num--;
				if (num <= 1)
				{
					QueryPipelineErrorHandler.TranslateSqlException(ex);
					goto IL_0155;
				}
				goto end_IL_012c;
				IL_0155:
				QueryPipelineErrorHandler.TranslateSqlException(ex);
				end_IL_012c:;
			}
		}
	}

	private IDictionary<string, object> GetSettingsByRealmIdWithRetries(Guid realmId, int maxRetries)
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetSearchSubscriptionSettingsByRealmId");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("RealmId", SqlDbType.UniqueIdentifier).Value = realmId;
			byte[] buffer = ExecutePropertyBagReaderWithRetries(sqlCommand, maxRetries);
			return SearchSubscriptionSettingsUtils.DeserializeSettings(buffer);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(24421267u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetSettingsByRealmId from SearchSettings DB caught following exception: {0}.", ex);
		}
		return null;
	}

	private Guid GetSitesubcriptionIdByRealmIdWithRetries(Guid realmId, int maxRetries)
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetSearchSubscriptionSettingsByRealmId");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("RealmId", SqlDbType.UniqueIdentifier).Value = realmId;
			return ExecuteTenantIdReaderWithRetries(sqlCommand, maxRetries);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(25809353u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetSettingsByRealmId from SearchSettings DB caught following exception: {0}.", ex);
		}
		return Guid.Empty;
	}

	private void ImportWithRetries(SearchTenantSettings searchTenantSettings, int maxTries)
	{
		if (searchTenantSettings == null)
		{
			throw new ArgumentNullException("SearchSubscriptionSettingsAccessor::ImportSettings: SearchTenantSettings is null");
		}
		try
		{
			if (IsTWSTenantRoutingSettingsFlightDisabled())
			{
				using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_ImportSearchTenantSettings"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = searchTenantSettings.TenantId;
					sqlCommand.Parameters.Add("Settings", SqlDbType.VarBinary).Value = SearchSubscriptionSettingsUtils.SerializeSettings(searchTenantSettings.Settings);
					sqlCommand.Parameters.Add("RealmId", SqlDbType.UniqueIdentifier).Value = searchTenantSettings.RealmId;
					sqlCommand.Parameters.Add("SettingsVersion", SqlDbType.BigInt).Value = searchTenantSettings.SettingsVersion;
					ExecuteNonQueryWithRetries(sqlCommand, searchTenantSettings.TenantId, maxTries);
					return;
				}
			}
			using SqlCommand sqlCommand2 = new SqlCommand("proc_MSS_ImportSearchTenantSettingsTenantRoutingSettings");
			sqlCommand2.CommandType = CommandType.StoredProcedure;
			sqlCommand2.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = searchTenantSettings.TenantId;
			sqlCommand2.Parameters.Add("Settings", SqlDbType.VarBinary).Value = SearchSubscriptionSettingsUtils.SerializeSettings(searchTenantSettings.Settings);
			sqlCommand2.Parameters.Add("RealmId", SqlDbType.UniqueIdentifier).Value = searchTenantSettings.RealmId;
			sqlCommand2.Parameters.Add("SettingsVersion", SqlDbType.BigInt).Value = searchTenantSettings.SettingsVersion;
			TenantRoutingSettings tenantRoutingSettings = searchTenantSettings.TenantRoutingSettings;
			if (tenantRoutingSettings == null)
			{
				throw new ArgumentNullException("SearchSubscriptionSettingsAccessor::ImportSettings: SearchTenantSettings.TenantRoutingSettings is null");
			}
			sqlCommand2.Parameters.Add("QueryState", SqlDbType.BigInt).Value = (long)tenantRoutingSettings.QueryState;
			sqlCommand2.Parameters.Add("DrainingState", SqlDbType.BigInt).Value = (long)tenantRoutingSettings.DrainingState;
			sqlCommand2.Parameters.Add("RollbackState", SqlDbType.Int).Value = tenantRoutingSettings.RollbackState;
			TenantClassification tenantClassification = tenantRoutingSettings.TenantClassification;
			if (tenantClassification == null)
			{
				throw new ArgumentNullException("SearchSubscriptionSettingsAccessor::ImportSettings: tenantRoutingSettings.TenantClassification is null");
			}
			sqlCommand2.Parameters.Add("SKU", SqlDbType.Int).Value = tenantClassification.SKU;
			sqlCommand2.Parameters.Add("Bucket", SqlDbType.Int).Value = tenantClassification.Bucket;
			ExecuteNonQueryWithRetries(sqlCommand2, searchTenantSettings.TenantId, maxTries);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public void SetTenantRoutingSettings(Guid tenantId, TenantRoutingSettings tenantRoutingSettings, bool realmIdInsteadOfTenantId)
	{
		SetTenantRoutingSettingsWithRetries(tenantId, tenantRoutingSettings, realmIdInsteadOfTenantId, 8);
	}

	private void SetTenantRoutingSettingsWithRetries(Guid tenantId, TenantRoutingSettings tenantRoutingSettings, bool realmIdInsteadOfTenantId, int maxTries)
	{
		if (IsTWSTenantRoutingSettingsFlightDisabled())
		{
			return;
		}
		if (tenantRoutingSettings == null)
		{
			throw new ArgumentNullException(string.Format("TenantRoutingSettings passed to SetTenantRoutingSettingsWithRetries is null", tenantId, tenantRoutingSettings.RealmId));
		}
		TenantClassification tenantClassification = tenantRoutingSettings.TenantClassification;
		if (tenantClassification == null)
		{
			throw new ArgumentNullException($"TenantClassification is null in SetTenantRoutingSettingsWithRetries for TenantId {tenantId}, RealmId {tenantRoutingSettings.RealmId}");
		}
		int num = 10;
		if (num <= 0)
		{
			return;
		}
		try
		{
			TenantRoutingSettings tenantRoutingSettings2 = GetTenantRoutingSettings(tenantId, realmIdInsteadOfTenantId);
			if (tenantRoutingSettings2 == null)
			{
				throw new ArgumentNullException($"TenantRoutingSettings retrived from db is null in SetTenantRoutingSettingsWithRetries for TenantId {tenantId}");
			}
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_SetTenantRoutingSettingsByTenantId");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			if (realmIdInsteadOfTenantId)
			{
				Guid siteSubscriptionIdByRealmId = GetSiteSubscriptionIdByRealmId(tenantId);
				if (siteSubscriptionIdByRealmId == Guid.Empty)
				{
					throw new ArgumentNullException($"Either TenantId not found when RealmId {tenantId} used to retrieve it, or TWSSearchSubscriptionSettingsFlight is disabled");
				}
				sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = siteSubscriptionIdByRealmId;
			}
			else
			{
				sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			}
			sqlCommand.Parameters.Add("QueryState", SqlDbType.BigInt).Value = (long)tenantRoutingSettings.QueryState;
			sqlCommand.Parameters.Add("DrainingState", SqlDbType.BigInt).Value = (long)tenantRoutingSettings.DrainingState;
			sqlCommand.Parameters.Add("RollbackState", SqlDbType.Int).Value = tenantRoutingSettings.RollbackState;
			sqlCommand.Parameters.Add("SKU", SqlDbType.Int).Value = tenantClassification.SKU;
			sqlCommand.Parameters.Add("Bucket", SqlDbType.Int).Value = tenantClassification.Bucket;
			if (ExecuteNonQueryWithRetries(sqlCommand, tenantId, maxTries) == 1)
			{
				return;
			}
			throw new InvalidOperationException("SetTenantRoutingSettingsSettingsWithRetries failed, 0 row has changed.");
		}
		catch (SqlException ex)
		{
			throw new InvalidOperationException(ex.Message);
		}
	}

	public TenantRoutingSettings GetTenantRoutingSettings(Guid tenantId, bool realmIdInsteadOfTenantId)
	{
		return GetTenantRoutingSettingsByTenantIdWithRetries(tenantId, 8, realmIdInsteadOfTenantId);
	}

	public TenantRoutingSettings GetTenantRoutingSettingsByTenantIdWithRetries(Guid tenantId, int MaxRetryNumberForDBOperation, bool realmIdInsteadOfTenantId)
	{
		if (IsTWSTenantRoutingSettingsFlightDisabled())
		{
			return null;
		}
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetTenantRoutingSettingsByTenantId");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			if (realmIdInsteadOfTenantId)
			{
				Guid siteSubscriptionIdByRealmId = GetSiteSubscriptionIdByRealmId(tenantId);
				if (siteSubscriptionIdByRealmId == Guid.Empty)
				{
					return null;
				}
				sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = siteSubscriptionIdByRealmId;
			}
			else
			{
				sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
			}
			return ExecuteTenantRoutingSettingsReaderWithRetries(sqlCommand, MaxRetryNumberForDBOperation);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(36549583u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "GetTenantRoutingSettings from SearchSettings DB caught following exception: {0}.", ex);
			throw;
		}
	}

	private TenantRoutingSettings ExecuteTenantRoutingSettingsReaderWithRetries(SqlCommand command, int maxTries)
	{
		int num = 5;
		for (int num2 = maxTries; num2 > 0; num2--)
		{
			try
			{
				using IDataReader dataReader = DbSession.ExecuteReader(command);
				TenantRoutingSettings result = null;
				while (dataReader.Read())
				{
					Guid tenantId = (Guid)dataReader["TenantId"];
					Guid realmId = (Guid)dataReader["RealmId"];
					QueryState queryState = (QueryState)(long)dataReader["QueryState"];
					DrainingState drainingState = (DrainingState)(long)dataReader["DrainingState"];
					int rollbackState = (int)dataReader["RollbackState"];
					int sKU = (int)dataReader["SKU"];
					int bucket = (int)dataReader["Bucket"];
					DateTime lastUpdateTimeUtc = (DateTime)dataReader["TenantRoutingSettingsLastUpdateTimeUtc"];
					TenantClassification tenantClassification = new TenantClassification(sKU, bucket);
					result = new TenantRoutingSettings(tenantId, realmId, queryState, drainingState, rollbackState, tenantClassification, lastUpdateTimeUtc);
				}
				return result;
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(36549584u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Reading from SearchSettings DB caught following exception: {0}.", ex);
				if (num2 <= 1)
				{
					throw;
				}
				Thread.Sleep(TimeSpan.FromSeconds(num));
				num *= 2;
			}
		}
		return null;
	}
}
