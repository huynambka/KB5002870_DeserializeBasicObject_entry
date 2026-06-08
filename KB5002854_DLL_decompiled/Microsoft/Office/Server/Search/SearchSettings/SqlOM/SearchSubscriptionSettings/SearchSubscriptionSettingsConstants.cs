namespace Microsoft.Office.Server.Search.SearchSettings.SqlOM.SearchSubscriptionSettings;

public class SearchSubscriptionSettingsConstants
{
	public const string ParameterName_TenantId = "TenantId";

	public const string ParameterName_Settings = "Settings";

	public const string ParameterName_RealmId = "RealmId";

	public const string ParameterName_IsActive = "IsActive";

	public const string ParameterName_IncludeInactive = "IncludeInactive";

	public const string ParameterName_IsReadonly = "IsReadonly";

	public const string ParameterName_SettingsVersion = "SettingsVersion";

	public const string ParameterName_LastUpdateTimeUtc = "LastUpdateTimeUtc";

	public const string ParameterName_QueryState = "QueryState";

	public const string ParameterName_DrainingState = "DrainingState";

	public const string ParameterName_RollbackState = "RollbackState";

	public const string ParameterName_SKU = "SKU";

	public const string ParameterName_Bucket = "Bucket";

	public const string ParameterName_TenantRoutingSettingsLastUpdateTimeUtc = "TenantRoutingSettingsLastUpdateTimeUtc";

	public const string StoredProcedure_GetSearchSubscriptionSettings = "proc_MSS_GetSearchSubscriptionSettings";

	public const string StoredProcedure_GetSearchSubscriptionSettingsByRealmId = "proc_MSS_GetSearchSubscriptionSettingsByRealmId";

	public const string StoredProcedure_GetSearchTenantSettingsByTenantId = "proc_MSS_GetSearchTenantSettingsByTenantId";

	public const string StoredProcedure_GetSearchTenantSettingsByRealmId = "proc_MSS_GetSearchTenantSettingsByRealmId";

	public const string StoredProcedure_GetSearchTenantSettings = "proc_MSS_GetSearchTenantSettings";

	public const string StoredProcedure_GetSearchTenantSettingsTenantRoutingSettingsByTenantId = "proc_MSS_GetSearchTenantSettingsTenantRoutingSettingsByTenantId";

	public const string StoredProcedure_GetSearchTenantSettingsTenantRoutingSettingsByRealmId = "proc_MSS_GetSearchTenantSettingsTenantRoutingSettingsByRealmId";

	public const string StoredProcedure_GetSearchTenantSettingsTenantRoutingSettings = "proc_MSS_GetSearchTenantSettingsTenantRoutingSettings";

	public const string StoredProcedure_AddSearchSubscriptionSettings = "proc_MSS_AddSearchSubscriptionSettings";

	public const string StoredProcedure_RemoveSearchSubscriptionSettings = "proc_MSS_RemoveSearchSubscriptionSettings";

	public const string StoredProcedure_InitializeTenant = "proc_MSS_InitializeTenant";

	public const string StoredProcedure_UpsertSearchTenantSettings = "proc_MSS_UpsertSearchTenantSettings";

	public const string StoredProcedure_ImportSearchTenantSettings = "proc_MSS_ImportSearchTenantSettings";

	public const string StoredProcedure_ImportSearchTenantSettingsTenantRoutingSettings = "proc_MSS_ImportSearchTenantSettingsTenantRoutingSettings";

	public const string StoredProcedure_UpdateSearchTenantSettingsIsActiveFlag = "proc_MSS_UpdateSearchTenantSettingsIsActiveFlag";

	public const string StoredProcedure_UpdateSearchTenantSettingsIsReadonlyFlag = "proc_MSS_UpdateSearchTenantSettingsIsReadonlyFlag";

	public const string StoredProcedure_RemoveSearchTenantSettingsProperties = "proc_MSS_RemoveSearchTenantSettingsProperties";

	public const string StoredProcedure_GetTenantRoutingSettingsByTenantId = "proc_MSS_GetTenantRoutingSettingsByTenantId";

	public const string StoredProcedure_SetTenantRoutingSettingsByTenantId = "proc_MSS_SetTenantRoutingSettingsByTenantId";
}
