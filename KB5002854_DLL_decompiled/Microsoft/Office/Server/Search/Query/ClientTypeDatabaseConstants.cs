namespace Microsoft.Office.Server.Search.Query;

internal class ClientTypeDatabaseConstants
{
	internal const string StoredProcedure_GetClientTypeMappings = "proc_MSS_GetClientTypeMappings";

	internal const string StoredProcedure_GetClientTypeMappingsById = "proc_MSS_GetClientTypeMappingsById";

	internal const string StoredProcedure_GetClientTypeMappingsByName = "proc_MSS_GetClientTypeMappingsByName";

	internal const string StoredProcedure_GetClientTypeMappingsByTier = "proc_MSS_GetClientTypeMappingsByTier";

	internal const string StoredProcedure_DeleteClientTypeMapping = "proc_MSS_DeleteClientTypeMapping";

	internal const string StoredProcedure_AddClientTypeMapping = "proc_MSS_AddClientTypeMapping";

	internal const string StoredProcedure_RenameClientType = "proc_MSS_RenameClientType";

	internal const string StoredProcedure_UpdateClientTypeMapping = "proc_MSS_UpdateClientTypeMapping";

	internal const string ParameterName_TenantId = "@TenantId";

	internal const string ParameterName_ClientType = "@ClientType";

	internal const string ParameterName_ClientTypeName = "@ClientTypeName";

	internal const string ParameterName_Tier = "@Tier";

	internal const string ParameterName_SeenLastModifiedTime = "@SeenLastModifiedTime";

	internal const string ParameterName_LastModifiedTime = "@LastModifiedTime";

	internal const string ParameterName_ClientTypeNew = "@ClientTypeNew";

	internal const string ParameterName_IsSystem = "@IsSystem";

	internal const string ParameterName_ReturnValue = "@ReturnValue";
}
