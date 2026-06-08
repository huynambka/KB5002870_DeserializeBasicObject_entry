using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Microsoft.Office.Server.Data.Sql;

internal static class SPStoredProceduresSSContentDB
{
	private static Dictionary<string, List<StoredProcedureParameterInfo>> s_procs;

	private static object s_Lock;

	internal static void Ensure()
	{
	}

	static SPStoredProceduresSSContentDB()
	{
		s_Lock = new object();
		Init("SSContentDB");
	}

	private static void GetStoredProceduresBatch0(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetCredentialsPage", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@StartIndex", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PageSize", SqlDbType.Int, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_CreateApplication", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FriendlyName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MaxAppCountPerPartition", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationType", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TicketTimeout", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ContactEmail", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CredentialManagementUrl", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FieldInfo", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AdminClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@GroupClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TicketRedeemClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CheckSum", SqlDbType.VarBinary, 96, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_CreateConnectionSettings", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ConnectionSettingsName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Description", SqlDbType.NVarChar, 1024, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Type", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Target", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AuthenticationMode", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SSOApplicationId", SqlDbType.NVarChar, 1024, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SSOProviderImplId", SqlDbType.NVarChar, 1024, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ProxyTarget", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ProxySSOApplicationId", SqlDbType.NVarChar, 1024, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ParentName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Properties", SqlDbType.NVarChar, 4000, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_DeleteAllDataForPartition", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_DeleteAllUserCredentials", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimType", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimIssuer", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimValue", SqlDbType.NVarChar, 2048, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimValueHash", SqlDbType.VarBinary, 32, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_DeleteApplication", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VerifyAdminClaims", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_DeleteAuditRecords", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PurgeAuditDays", SqlDbType.Int, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_DeleteConnectionSettings", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ConnectionSettingsName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_DeleteUserCredentials", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimType", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimIssuer", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimValue", SqlDbType.NVarChar, 2048, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimValueHash", SqlDbType.VarBinary, 32, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VerifyAdminClaims", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetAllConnectionSettings", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Type", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
	}

	private static void GetStoredProceduresBatch1(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetApplicationAdminClaims", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VerifyAdminClaims", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetApplicationClaims", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VerifyAdminClaims", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetApplicationFields", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserApplication", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VerifyAdminClaims", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetApplicationGroupClaims", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VerifyAdminClaims", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetApplicationInfo", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserApplication", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VerifyAdminClaims", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetApplicationsInfoForPartition", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VerifyAdminClaims", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetApplicationTicketClaims", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VerifyAdminClaims", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetChildConnectionSettings", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ParentName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetConfig", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetConnectionSettings", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ConnectionSettingsName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IncludeCredentials", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimType", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimIssuer", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimValue", SqlDbType.NVarChar, 2048, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimValueHash", SqlDbType.VarBinary, 32, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Machine", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CredentialManagementUrl", SqlDbType.NVarChar, 2084, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TargetCredentialsFound", SqlDbType.Bit, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ProxyCredentialsFound", SqlDbType.Bit, 0, output: true, hasDefault: false));
	}

	private static void GetStoredProceduresBatch2(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetCredentials", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimType", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimIssuer", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimValue", SqlDbType.NVarChar, 2048, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimValueHash", SqlDbType.VarBinary, 32, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Machine", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CredentialManagementUrl", SqlDbType.NVarChar, 2084, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetGroupClaimsPage", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@StartIndex", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PageSize", SqlDbType.Int, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetMasterSecretKey", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@EncryptedKey", SqlDbType.VarBinary, 48, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IV", SqlDbType.VarBinary, 48, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CheckSum", SqlDbType.VarBinary, 96, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetRestrictedCredentials", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimType", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimIssuer", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimValue", SqlDbType.NVarChar, 2048, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimValueHash", SqlDbType.VarBinary, 32, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Machine", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CredentialManagementUrl", SqlDbType.NVarChar, 2084, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetServersKeyState", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetState", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetTemporaryConfig", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetTemporaryMasterSecretKey", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@EncryptedKey", SqlDbType.VarBinary, 48, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IV", SqlDbType.VarBinary, 48, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CheckSum", SqlDbType.VarBinary, 96, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetTemporaryServersKeyState", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetTicketRedeemerClaimsPage", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@StartIndex", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PageSize", SqlDbType.Int, 0, output: false, hasDefault: false));
	}

	private static void GetStoredProceduresBatch3(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_GetUserApplications", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_InsertAudit", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserIdentityClaimType", SqlDbType.NVarChar, 1028, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserIdentityClaimValue", SqlDbType.NVarChar, 1028, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserIdentityClaimIssuer", SqlDbType.NVarChar, 1028, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ActionType", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ActionResultCode", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Info1", SqlDbType.NVarChar, 1028, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Info2", SqlDbType.NVarChar, 1028, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Info3", SqlDbType.NVarChar, 1028, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Info4", SqlDbType.NVarChar, 1028, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Info5", SqlDbType.NVarChar, 1028, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Machine", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_IsApplicationAdmin", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IsAdmin", SqlDbType.Bit, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_IsApplicationMember", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IsMember", SqlDbType.Bit, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_PrepareSecondaryTables", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_PublishPublicKey", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PublicKey", SqlDbType.VarBinary, 2048, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_PublishSecondaryTables", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_PublishTemporaryPublicKey", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PublicKey", SqlDbType.VarBinary, 2048, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_PurgeClaims", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_PurgeKeyChangeToken", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Token", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
	}

	private static void GetStoredProceduresBatch4(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_PurgeTickets", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_RedeemTicket", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimType", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimIssuer", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimValue", SqlDbType.NVarChar, 2048, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimValueHash", SqlDbType.VarBinary, 32, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserTicket", SqlDbType.VarBinary, 300, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Machine", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_ReserveKeyChangeToken", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Token", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_SetChangeKeyStatus", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@KeyId", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@State", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Message", SqlDbType.NVarChar, 512, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Details", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_SetConfig", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PurgeAuditDays", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@EnableAudit", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_SetCredentials", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimType", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimIssuer", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimValue", SqlDbType.NVarChar, 2048, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimValueHash", SqlDbType.VarBinary, 32, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Credentials", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@GroupCredentials", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VerifyAdminClaims", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CheckSum", SqlDbType.VarBinary, 96, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_SetMasterSecretKey", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@EncryptedKey", SqlDbType.VarBinary, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IV", SqlDbType.VarBinary, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CheckSum", SqlDbType.VarBinary, 96, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.Int, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_SetStatus", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Status", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Owner", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_SetTemporaryConfig", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PurgeAuditDays", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@EnableAudit", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_SetTemporaryMasterSecretKey", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@EncryptedKey", SqlDbType.VarBinary, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IV", SqlDbType.VarBinary, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CheckSum", SqlDbType.VarBinary, 96, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.Int, 0, output: false, hasDefault: false));
	}

	private static void GetStoredProceduresBatch5(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_SetTicket", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserTicket", SqlDbType.VarBinary, 300, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimType", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimIssuer", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IdentityClaimValue", SqlDbType.NVarChar, 2048, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Machine", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CheckSum", SqlDbType.VarBinary, 96, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_UpdateApplication", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FriendlyName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationType", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TicketTimeout", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ContactEmail", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CredentialManagementUrl", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FieldInfo", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AdminClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@GroupClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TicketRedeemClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Credentials", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserClaims", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VerifyAdminClaims", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CheckSum", SqlDbType.VarBinary, 96, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_UpdateConnectionSettings", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PartitionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ConnectionSettingsName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Description", SqlDbType.NVarChar, 1024, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Type", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Target", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AuthenticationMode", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SSOApplicationId", SqlDbType.NVarChar, 1024, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SSOProviderImplId", SqlDbType.NVarChar, 1024, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ProxyTarget", SqlDbType.NVarChar, 2084, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ProxySSOApplicationId", SqlDbType.NVarChar, 1024, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ParentName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Properties", SqlDbType.NVarChar, 4000, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_UpdateServersKeyState", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UpdateKeyExchangeStatusXml", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_UpdateTemporaryServersKeyState", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UpdateKeyExchangeStatusXml", SqlDbType.Xml, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_sss_ValidateKeyChangeToken", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Token", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
	}

	private static void Init(string database)
	{
		if (s_procs != null)
		{
			return;
		}
		lock (s_Lock)
		{
			if (s_procs == null)
			{
				Dictionary<string, List<StoredProcedureParameterInfo>> procs = new Dictionary<string, List<StoredProcedureParameterInfo>>();
				GetStoredProceduresBatch0(procs);
				GetStoredProceduresBatch1(procs);
				GetStoredProceduresBatch2(procs);
				GetStoredProceduresBatch3(procs);
				GetStoredProceduresBatch4(procs);
				GetStoredProceduresBatch5(procs);
				s_procs = procs;
				SPStoredProcedures.Add(database, procs);
			}
		}
	}

	internal static SPSqlCommand proc_GetCredentialsPage(int? StartIndex, int? PageSize)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_GetCredentialsPage");
			if (!StartIndex.HasValue)
			{
				sPSqlCommand.Parameters.Add("@StartIndex", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@StartIndex", SqlDbType.Int).Value = StartIndex.Value;
			}
			if (!PageSize.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_CreateApplication(string ApplicationName, string FriendlyName, Guid? PartitionId, int? MaxAppCountPerPartition, int? ApplicationType, int? TicketTimeout, string ContactEmail, string CredentialManagementUrl, string FieldInfo, string AdminClaims, string GroupClaims, string TicketRedeemClaims, byte[] CheckSum)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		if (FriendlyName != null && FriendlyName.Length > 256)
		{
			throw new ArgumentException("Length of parameter FriendlyName exceeds specified max for the column");
		}
		if (ContactEmail != null && ContactEmail.Length > 128)
		{
			throw new ArgumentException("Length of parameter ContactEmail exceeds specified max for the column");
		}
		if (CredentialManagementUrl != null && CredentialManagementUrl.Length > 2084)
		{
			throw new ArgumentException("Length of parameter CredentialManagementUrl exceeds specified max for the column");
		}
		if (CheckSum != null && CheckSum.Length > 96)
		{
			throw new ArgumentException("Length of parameter CheckSum exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_CreateApplication");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (FriendlyName == null)
			{
				sPSqlCommand.Parameters.Add("@FriendlyName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@FriendlyName", SqlDbType.NVarChar).Value = FriendlyName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (!MaxAppCountPerPartition.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaxAppCountPerPartition", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaxAppCountPerPartition", SqlDbType.Int).Value = MaxAppCountPerPartition.Value;
			}
			if (!ApplicationType.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationType", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationType", SqlDbType.Int).Value = ApplicationType.Value;
			}
			if (!TicketTimeout.HasValue)
			{
				sPSqlCommand.Parameters.Add("@TicketTimeout", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TicketTimeout", SqlDbType.Int).Value = TicketTimeout.Value;
			}
			if (ContactEmail == null)
			{
				sPSqlCommand.Parameters.Add("@ContactEmail", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ContactEmail", SqlDbType.NVarChar).Value = ContactEmail;
			}
			if (CredentialManagementUrl == null)
			{
				sPSqlCommand.Parameters.Add("@CredentialManagementUrl", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CredentialManagementUrl", SqlDbType.NVarChar).Value = CredentialManagementUrl;
			}
			if (FieldInfo == null)
			{
				sPSqlCommand.Parameters.Add("@FieldInfo", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@FieldInfo", SqlDbType.Xml).Value = FieldInfo;
			}
			if (AdminClaims == null)
			{
				sPSqlCommand.Parameters.Add("@AdminClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AdminClaims", SqlDbType.Xml).Value = AdminClaims;
			}
			if (GroupClaims == null)
			{
				sPSqlCommand.Parameters.Add("@GroupClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@GroupClaims", SqlDbType.Xml).Value = GroupClaims;
			}
			if (TicketRedeemClaims == null)
			{
				sPSqlCommand.Parameters.Add("@TicketRedeemClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TicketRedeemClaims", SqlDbType.Xml).Value = TicketRedeemClaims;
			}
			if (CheckSum == null)
			{
				sPSqlCommand.Parameters.Add("@CheckSum", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CheckSum", SqlDbType.VarBinary).Value = CheckSum;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_CreateConnectionSettings(Guid? PartitionId, string ConnectionSettingsName, string Description, string Type, string Target, string AuthenticationMode, string SSOApplicationId, string SSOProviderImplId, string ProxyTarget, string ProxySSOApplicationId, string ParentName, string Properties)
	{
		if (ConnectionSettingsName != null && ConnectionSettingsName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ConnectionSettingsName exceeds specified max for the column");
		}
		if (Description != null && Description.Length > 1024)
		{
			throw new ArgumentException("Length of parameter Description exceeds specified max for the column");
		}
		if (Type != null && Type.Length > 256)
		{
			throw new ArgumentException("Length of parameter Type exceeds specified max for the column");
		}
		if (Target != null && Target.Length > 2084)
		{
			throw new ArgumentException("Length of parameter Target exceeds specified max for the column");
		}
		if (AuthenticationMode != null && AuthenticationMode.Length > 256)
		{
			throw new ArgumentException("Length of parameter AuthenticationMode exceeds specified max for the column");
		}
		if (SSOApplicationId != null && SSOApplicationId.Length > 1024)
		{
			throw new ArgumentException("Length of parameter SSOApplicationId exceeds specified max for the column");
		}
		if (SSOProviderImplId != null && SSOProviderImplId.Length > 1024)
		{
			throw new ArgumentException("Length of parameter SSOProviderImplId exceeds specified max for the column");
		}
		if (ProxyTarget != null && ProxyTarget.Length > 2084)
		{
			throw new ArgumentException("Length of parameter ProxyTarget exceeds specified max for the column");
		}
		if (ProxySSOApplicationId != null && ProxySSOApplicationId.Length > 1024)
		{
			throw new ArgumentException("Length of parameter ProxySSOApplicationId exceeds specified max for the column");
		}
		if (ParentName != null && ParentName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ParentName exceeds specified max for the column");
		}
		if (Properties != null && Properties.Length > 4000)
		{
			throw new ArgumentException("Length of parameter Properties exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_CreateConnectionSettings");
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (ConnectionSettingsName == null)
			{
				sPSqlCommand.Parameters.Add("@ConnectionSettingsName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ConnectionSettingsName", SqlDbType.NVarChar).Value = ConnectionSettingsName;
			}
			if (Description == null)
			{
				sPSqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = Description;
			}
			if (Type == null)
			{
				sPSqlCommand.Parameters.Add("@Type", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Type", SqlDbType.NVarChar).Value = Type;
			}
			if (Target == null)
			{
				sPSqlCommand.Parameters.Add("@Target", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Target", SqlDbType.NVarChar).Value = Target;
			}
			if (AuthenticationMode == null)
			{
				sPSqlCommand.Parameters.Add("@AuthenticationMode", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AuthenticationMode", SqlDbType.NVarChar).Value = AuthenticationMode;
			}
			if (SSOApplicationId == null)
			{
				sPSqlCommand.Parameters.Add("@SSOApplicationId", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SSOApplicationId", SqlDbType.NVarChar).Value = SSOApplicationId;
			}
			if (SSOProviderImplId == null)
			{
				sPSqlCommand.Parameters.Add("@SSOProviderImplId", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SSOProviderImplId", SqlDbType.NVarChar).Value = SSOProviderImplId;
			}
			if (ProxyTarget == null)
			{
				sPSqlCommand.Parameters.Add("@ProxyTarget", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ProxyTarget", SqlDbType.NVarChar).Value = ProxyTarget;
			}
			if (ProxySSOApplicationId == null)
			{
				sPSqlCommand.Parameters.Add("@ProxySSOApplicationId", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ProxySSOApplicationId", SqlDbType.NVarChar).Value = ProxySSOApplicationId;
			}
			if (ParentName == null)
			{
				sPSqlCommand.Parameters.Add("@ParentName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ParentName", SqlDbType.NVarChar).Value = ParentName;
			}
			if (Properties == null)
			{
				sPSqlCommand.Parameters.Add("@Properties", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Properties", SqlDbType.NVarChar).Value = Properties;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_DeleteAllDataForPartition(Guid? PartitionId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_DeleteAllDataForPartition");
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_DeleteAllUserCredentials(Guid? PartitionId, string IdentityClaimType, string IdentityClaimIssuer, string IdentityClaimValue, byte[] IdentityClaimValueHash)
	{
		if (IdentityClaimType != null && IdentityClaimType.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimType exceeds specified max for the column");
		}
		if (IdentityClaimIssuer != null && IdentityClaimIssuer.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimIssuer exceeds specified max for the column");
		}
		if (IdentityClaimValue != null && IdentityClaimValue.Length > 2048)
		{
			throw new ArgumentException("Length of parameter IdentityClaimValue exceeds specified max for the column");
		}
		if (IdentityClaimValueHash != null && IdentityClaimValueHash.Length > 32)
		{
			throw new ArgumentException("Length of parameter IdentityClaimValueHash exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_DeleteAllUserCredentials");
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (IdentityClaimType == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = IdentityClaimType;
			}
			if (IdentityClaimIssuer == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = IdentityClaimIssuer;
			}
			if (IdentityClaimValue == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = IdentityClaimValue;
			}
			if (IdentityClaimValueHash == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValueHash", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValueHash", SqlDbType.VarBinary).Value = IdentityClaimValueHash;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_DeleteApplication(string ApplicationName, Guid? PartitionId, string CurrentUserClaims, bool? VerifyAdminClaims)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_DeleteApplication");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (CurrentUserClaims == null)
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = CurrentUserClaims;
			}
			if (!VerifyAdminClaims.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = VerifyAdminClaims.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_DeleteAuditRecords(int? PurgeAuditDays)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_DeleteAuditRecords");
			if (!PurgeAuditDays.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PurgeAuditDays", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PurgeAuditDays", SqlDbType.Int).Value = PurgeAuditDays.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_DeleteConnectionSettings(Guid? PartitionId, string ConnectionSettingsName)
	{
		if (ConnectionSettingsName != null && ConnectionSettingsName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ConnectionSettingsName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_DeleteConnectionSettings");
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (ConnectionSettingsName == null)
			{
				sPSqlCommand.Parameters.Add("@ConnectionSettingsName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ConnectionSettingsName", SqlDbType.NVarChar).Value = ConnectionSettingsName;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_DeleteUserCredentials(string ApplicationName, Guid? PartitionId, string IdentityClaimType, string IdentityClaimIssuer, string IdentityClaimValue, byte[] IdentityClaimValueHash, string CurrentUserClaims, bool? VerifyAdminClaims)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		if (IdentityClaimType != null && IdentityClaimType.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimType exceeds specified max for the column");
		}
		if (IdentityClaimIssuer != null && IdentityClaimIssuer.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimIssuer exceeds specified max for the column");
		}
		if (IdentityClaimValue != null && IdentityClaimValue.Length > 2048)
		{
			throw new ArgumentException("Length of parameter IdentityClaimValue exceeds specified max for the column");
		}
		if (IdentityClaimValueHash != null && IdentityClaimValueHash.Length > 32)
		{
			throw new ArgumentException("Length of parameter IdentityClaimValueHash exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_DeleteUserCredentials");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (IdentityClaimType == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = IdentityClaimType;
			}
			if (IdentityClaimIssuer == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = IdentityClaimIssuer;
			}
			if (IdentityClaimValue == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = IdentityClaimValue;
			}
			if (IdentityClaimValueHash == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValueHash", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValueHash", SqlDbType.VarBinary).Value = IdentityClaimValueHash;
			}
			if (CurrentUserClaims == null)
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = CurrentUserClaims;
			}
			if (!VerifyAdminClaims.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = VerifyAdminClaims.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_GetAllConnectionSettings(Guid? PartitionId, string Type)
	{
		if (Type != null && Type.Length > 256)
		{
			throw new ArgumentException("Length of parameter Type exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetAllConnectionSettings");
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (Type == null)
			{
				sPSqlCommand.Parameters.Add("@Type", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Type", SqlDbType.NVarChar).Value = Type;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_GetApplicationAdminClaims(string ApplicationName, Guid? PartitionId, string CurrentUserClaims, bool? VerifyAdminClaims)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetApplicationAdminClaims");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (CurrentUserClaims == null)
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = CurrentUserClaims;
			}
			if (!VerifyAdminClaims.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = VerifyAdminClaims.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_GetApplicationClaims(string ApplicationName, Guid? PartitionId, string CurrentUserClaims, bool? VerifyAdminClaims)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetApplicationClaims");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (CurrentUserClaims == null)
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = CurrentUserClaims;
			}
			if (!VerifyAdminClaims.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = VerifyAdminClaims.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_GetApplicationFields(string ApplicationName, Guid? PartitionId, string CurrentUserClaims, bool? UserApplication, bool? VerifyAdminClaims)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetApplicationFields");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (CurrentUserClaims == null)
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = CurrentUserClaims;
			}
			if (!UserApplication.HasValue)
			{
				sPSqlCommand.Parameters.Add("@UserApplication", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserApplication", SqlDbType.Bit).Value = UserApplication.Value;
			}
			if (!VerifyAdminClaims.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = VerifyAdminClaims.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_GetApplicationGroupClaims(string ApplicationName, Guid? PartitionId, string CurrentUserClaims, bool? VerifyAdminClaims)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetApplicationGroupClaims");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (CurrentUserClaims == null)
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = CurrentUserClaims;
			}
			if (!VerifyAdminClaims.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = VerifyAdminClaims.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_GetApplicationInfo(string ApplicationName, Guid? PartitionId, string CurrentUserClaims, bool? UserApplication, bool? VerifyAdminClaims)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetApplicationInfo");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (CurrentUserClaims == null)
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = CurrentUserClaims;
			}
			if (!UserApplication.HasValue)
			{
				sPSqlCommand.Parameters.Add("@UserApplication", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserApplication", SqlDbType.Bit).Value = UserApplication.Value;
			}
			if (!VerifyAdminClaims.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = VerifyAdminClaims.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_GetApplicationsInfoForPartition(Guid? PartitionId, string CurrentUserClaims, bool? VerifyAdminClaims)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetApplicationsInfoForPartition");
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (CurrentUserClaims == null)
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = CurrentUserClaims;
			}
			if (!VerifyAdminClaims.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = VerifyAdminClaims.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_GetApplicationTicketClaims(string ApplicationName, Guid? PartitionId, string CurrentUserClaims, bool? VerifyAdminClaims)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetApplicationTicketClaims");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (CurrentUserClaims == null)
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = CurrentUserClaims;
			}
			if (!VerifyAdminClaims.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = VerifyAdminClaims.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_GetChildConnectionSettings(Guid? PartitionId, string ParentName)
	{
		if (ParentName != null && ParentName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ParentName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetChildConnectionSettings");
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (ParentName == null)
			{
				sPSqlCommand.Parameters.Add("@ParentName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ParentName", SqlDbType.NVarChar).Value = ParentName;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_GetConfig()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetConfig");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_GetConnectionSettings(Guid? PartitionId, string ConnectionSettingsName, bool? IncludeCredentials, string IdentityClaimType, string IdentityClaimIssuer, string IdentityClaimValue, byte[] IdentityClaimValueHash, string Machine, out SqlParameter CredentialManagementUrl, out SqlParameter TargetCredentialsFound, out SqlParameter ProxyCredentialsFound)
	{
		if (ConnectionSettingsName != null && ConnectionSettingsName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ConnectionSettingsName exceeds specified max for the column");
		}
		if (IdentityClaimType != null && IdentityClaimType.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimType exceeds specified max for the column");
		}
		if (IdentityClaimIssuer != null && IdentityClaimIssuer.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimIssuer exceeds specified max for the column");
		}
		if (IdentityClaimValue != null && IdentityClaimValue.Length > 2048)
		{
			throw new ArgumentException("Length of parameter IdentityClaimValue exceeds specified max for the column");
		}
		if (IdentityClaimValueHash != null && IdentityClaimValueHash.Length > 32)
		{
			throw new ArgumentException("Length of parameter IdentityClaimValueHash exceeds specified max for the column");
		}
		if (Machine != null && Machine.Length > 256)
		{
			throw new ArgumentException("Length of parameter Machine exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetConnectionSettings");
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (ConnectionSettingsName == null)
			{
				sPSqlCommand.Parameters.Add("@ConnectionSettingsName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ConnectionSettingsName", SqlDbType.NVarChar).Value = ConnectionSettingsName;
			}
			if (!IncludeCredentials.HasValue)
			{
				sPSqlCommand.Parameters.Add("@IncludeCredentials", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IncludeCredentials", SqlDbType.Bit).Value = IncludeCredentials.Value;
			}
			if (IdentityClaimType == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = IdentityClaimType;
			}
			if (IdentityClaimIssuer == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = IdentityClaimIssuer;
			}
			if (IdentityClaimValue == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = IdentityClaimValue;
			}
			if (IdentityClaimValueHash == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValueHash", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValueHash", SqlDbType.VarBinary).Value = IdentityClaimValueHash;
			}
			if (Machine == null)
			{
				sPSqlCommand.Parameters.Add("@Machine", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Machine", SqlDbType.NVarChar).Value = Machine;
			}
			CredentialManagementUrl = sPSqlCommand.Parameters.Add("@CredentialManagementUrl", SqlDbType.NVarChar, 2084);
			CredentialManagementUrl.Direction = ParameterDirection.Output;
			TargetCredentialsFound = sPSqlCommand.Parameters.Add("@TargetCredentialsFound", SqlDbType.Bit);
			TargetCredentialsFound.Direction = ParameterDirection.Output;
			ProxyCredentialsFound = sPSqlCommand.Parameters.Add("@ProxyCredentialsFound", SqlDbType.Bit);
			ProxyCredentialsFound.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_GetCredentials(string ApplicationName, Guid? PartitionId, string IdentityClaimType, string IdentityClaimIssuer, string IdentityClaimValue, byte[] IdentityClaimValueHash, string Machine, out SqlParameter CredentialManagementUrl)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		if (IdentityClaimType != null && IdentityClaimType.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimType exceeds specified max for the column");
		}
		if (IdentityClaimIssuer != null && IdentityClaimIssuer.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimIssuer exceeds specified max for the column");
		}
		if (IdentityClaimValue != null && IdentityClaimValue.Length > 2048)
		{
			throw new ArgumentException("Length of parameter IdentityClaimValue exceeds specified max for the column");
		}
		if (IdentityClaimValueHash != null && IdentityClaimValueHash.Length > 32)
		{
			throw new ArgumentException("Length of parameter IdentityClaimValueHash exceeds specified max for the column");
		}
		if (Machine != null && Machine.Length > 256)
		{
			throw new ArgumentException("Length of parameter Machine exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetCredentials");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (IdentityClaimType == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = IdentityClaimType;
			}
			if (IdentityClaimIssuer == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = IdentityClaimIssuer;
			}
			if (IdentityClaimValue == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = IdentityClaimValue;
			}
			if (IdentityClaimValueHash == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValueHash", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValueHash", SqlDbType.VarBinary).Value = IdentityClaimValueHash;
			}
			if (Machine == null)
			{
				sPSqlCommand.Parameters.Add("@Machine", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Machine", SqlDbType.NVarChar).Value = Machine;
			}
			CredentialManagementUrl = sPSqlCommand.Parameters.Add("@CredentialManagementUrl", SqlDbType.NVarChar, 2084);
			CredentialManagementUrl.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_GetGroupClaimsPage(int? StartIndex, int? PageSize)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetGroupClaimsPage");
			if (!StartIndex.HasValue)
			{
				sPSqlCommand.Parameters.Add("@StartIndex", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@StartIndex", SqlDbType.Int).Value = StartIndex.Value;
			}
			if (!PageSize.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_GetMasterSecretKey(out SqlParameter EncryptedKey, out SqlParameter IV, out SqlParameter CheckSum, out SqlParameter Version)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetMasterSecretKey");
			EncryptedKey = sPSqlCommand.Parameters.Add("@EncryptedKey", SqlDbType.VarBinary, 48);
			EncryptedKey.Direction = ParameterDirection.Output;
			IV = sPSqlCommand.Parameters.Add("@IV", SqlDbType.VarBinary, 48);
			IV.Direction = ParameterDirection.Output;
			CheckSum = sPSqlCommand.Parameters.Add("@CheckSum", SqlDbType.VarBinary, 96);
			CheckSum.Direction = ParameterDirection.Output;
			Version = sPSqlCommand.Parameters.Add("@Version", SqlDbType.Int);
			Version.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_GetRestrictedCredentials(string ApplicationName, Guid? PartitionId, string IdentityClaimType, string IdentityClaimIssuer, string IdentityClaimValue, byte[] IdentityClaimValueHash, string Machine, out SqlParameter CredentialManagementUrl)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		if (IdentityClaimType != null && IdentityClaimType.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimType exceeds specified max for the column");
		}
		if (IdentityClaimIssuer != null && IdentityClaimIssuer.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimIssuer exceeds specified max for the column");
		}
		if (IdentityClaimValue != null && IdentityClaimValue.Length > 2048)
		{
			throw new ArgumentException("Length of parameter IdentityClaimValue exceeds specified max for the column");
		}
		if (IdentityClaimValueHash != null && IdentityClaimValueHash.Length > 32)
		{
			throw new ArgumentException("Length of parameter IdentityClaimValueHash exceeds specified max for the column");
		}
		if (Machine != null && Machine.Length > 256)
		{
			throw new ArgumentException("Length of parameter Machine exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetRestrictedCredentials");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (IdentityClaimType == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = IdentityClaimType;
			}
			if (IdentityClaimIssuer == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = IdentityClaimIssuer;
			}
			if (IdentityClaimValue == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = IdentityClaimValue;
			}
			if (IdentityClaimValueHash == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValueHash", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValueHash", SqlDbType.VarBinary).Value = IdentityClaimValueHash;
			}
			if (Machine == null)
			{
				sPSqlCommand.Parameters.Add("@Machine", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Machine", SqlDbType.NVarChar).Value = Machine;
			}
			CredentialManagementUrl = sPSqlCommand.Parameters.Add("@CredentialManagementUrl", SqlDbType.NVarChar, 2084);
			CredentialManagementUrl.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_GetServersKeyState()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetServersKeyState");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_GetState()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetState");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_GetTemporaryConfig()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetTemporaryConfig");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_GetTemporaryMasterSecretKey(out SqlParameter EncryptedKey, out SqlParameter IV, out SqlParameter CheckSum, out SqlParameter Version)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetTemporaryMasterSecretKey");
			EncryptedKey = sPSqlCommand.Parameters.Add("@EncryptedKey", SqlDbType.VarBinary, 48);
			EncryptedKey.Direction = ParameterDirection.Output;
			IV = sPSqlCommand.Parameters.Add("@IV", SqlDbType.VarBinary, 48);
			IV.Direction = ParameterDirection.Output;
			CheckSum = sPSqlCommand.Parameters.Add("@CheckSum", SqlDbType.VarBinary, 96);
			CheckSum.Direction = ParameterDirection.Output;
			Version = sPSqlCommand.Parameters.Add("@Version", SqlDbType.Int);
			Version.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_GetTemporaryServersKeyState()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetTemporaryServersKeyState");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_GetTicketRedeemerClaimsPage(int? StartIndex, int? PageSize)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetTicketRedeemerClaimsPage");
			if (!StartIndex.HasValue)
			{
				sPSqlCommand.Parameters.Add("@StartIndex", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@StartIndex", SqlDbType.Int).Value = StartIndex.Value;
			}
			if (!PageSize.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_GetUserApplications(Guid? PartitionId, string CurrentUserClaims)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_GetUserApplications");
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (CurrentUserClaims == null)
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = CurrentUserClaims;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_InsertAudit(string UserIdentityClaimType, string UserIdentityClaimValue, string UserIdentityClaimIssuer, int? ActionType, int? ActionResultCode, string ApplicationName, Guid? PartitionId, Guid? SubscriptionId, string Info1, string Info2, string Info3, string Info4, string Info5, string Machine)
	{
		if (UserIdentityClaimType != null && UserIdentityClaimType.Length > 1028)
		{
			throw new ArgumentException("Length of parameter UserIdentityClaimType exceeds specified max for the column");
		}
		if (UserIdentityClaimValue != null && UserIdentityClaimValue.Length > 1028)
		{
			throw new ArgumentException("Length of parameter UserIdentityClaimValue exceeds specified max for the column");
		}
		if (UserIdentityClaimIssuer != null && UserIdentityClaimIssuer.Length > 1028)
		{
			throw new ArgumentException("Length of parameter UserIdentityClaimIssuer exceeds specified max for the column");
		}
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		if (Info1 != null && Info1.Length > 1028)
		{
			throw new ArgumentException("Length of parameter Info1 exceeds specified max for the column");
		}
		if (Info2 != null && Info2.Length > 1028)
		{
			throw new ArgumentException("Length of parameter Info2 exceeds specified max for the column");
		}
		if (Info3 != null && Info3.Length > 1028)
		{
			throw new ArgumentException("Length of parameter Info3 exceeds specified max for the column");
		}
		if (Info4 != null && Info4.Length > 1028)
		{
			throw new ArgumentException("Length of parameter Info4 exceeds specified max for the column");
		}
		if (Info5 != null && Info5.Length > 1028)
		{
			throw new ArgumentException("Length of parameter Info5 exceeds specified max for the column");
		}
		if (Machine != null && Machine.Length > 256)
		{
			throw new ArgumentException("Length of parameter Machine exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_InsertAudit");
			if (UserIdentityClaimType == null)
			{
				sPSqlCommand.Parameters.Add("@UserIdentityClaimType", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserIdentityClaimType", SqlDbType.NVarChar).Value = UserIdentityClaimType;
			}
			if (UserIdentityClaimValue == null)
			{
				sPSqlCommand.Parameters.Add("@UserIdentityClaimValue", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserIdentityClaimValue", SqlDbType.NVarChar).Value = UserIdentityClaimValue;
			}
			if (UserIdentityClaimIssuer == null)
			{
				sPSqlCommand.Parameters.Add("@UserIdentityClaimIssuer", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserIdentityClaimIssuer", SqlDbType.NVarChar).Value = UserIdentityClaimIssuer;
			}
			if (!ActionType.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ActionType", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ActionType", SqlDbType.Int).Value = ActionType.Value;
			}
			if (!ActionResultCode.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ActionResultCode", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ActionResultCode", SqlDbType.Int).Value = ActionResultCode.Value;
			}
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
			if (Info1 == null)
			{
				sPSqlCommand.Parameters.Add("@Info1", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Info1", SqlDbType.NVarChar).Value = Info1;
			}
			if (Info2 == null)
			{
				sPSqlCommand.Parameters.Add("@Info2", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Info2", SqlDbType.NVarChar).Value = Info2;
			}
			if (Info3 == null)
			{
				sPSqlCommand.Parameters.Add("@Info3", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Info3", SqlDbType.NVarChar).Value = Info3;
			}
			if (Info4 == null)
			{
				sPSqlCommand.Parameters.Add("@Info4", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Info4", SqlDbType.NVarChar).Value = Info4;
			}
			if (Info5 == null)
			{
				sPSqlCommand.Parameters.Add("@Info5", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Info5", SqlDbType.NVarChar).Value = Info5;
			}
			if (Machine == null)
			{
				sPSqlCommand.Parameters.Add("@Machine", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Machine", SqlDbType.NVarChar).Value = Machine;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_IsApplicationAdmin(string ApplicationName, Guid? PartitionId, string CurrentUserClaims, out SqlParameter IsAdmin)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_IsApplicationAdmin");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (CurrentUserClaims == null)
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = CurrentUserClaims;
			}
			IsAdmin = sPSqlCommand.Parameters.Add("@IsAdmin", SqlDbType.Bit);
			IsAdmin.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_IsApplicationMember(string ApplicationName, Guid? PartitionId, string CurrentUserClaims, out SqlParameter IsMember)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_IsApplicationMember");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (CurrentUserClaims == null)
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = CurrentUserClaims;
			}
			IsMember = sPSqlCommand.Parameters.Add("@IsMember", SqlDbType.Bit);
			IsMember.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_PrepareSecondaryTables()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_PrepareSecondaryTables");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_PublishPublicKey(Guid? ServerId, byte[] PublicKey)
	{
		if (PublicKey != null && PublicKey.Length > 2048)
		{
			throw new ArgumentException("Length of parameter PublicKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_PublishPublicKey");
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (PublicKey == null)
			{
				sPSqlCommand.Parameters.Add("@PublicKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PublicKey", SqlDbType.VarBinary).Value = PublicKey;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_PublishSecondaryTables()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_PublishSecondaryTables");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_PublishTemporaryPublicKey(Guid? ServerId, byte[] PublicKey)
	{
		if (PublicKey != null && PublicKey.Length > 2048)
		{
			throw new ArgumentException("Length of parameter PublicKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_PublishTemporaryPublicKey");
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (PublicKey == null)
			{
				sPSqlCommand.Parameters.Add("@PublicKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PublicKey", SqlDbType.VarBinary).Value = PublicKey;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_PurgeClaims()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_PurgeClaims");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_PurgeKeyChangeToken(string Token)
	{
		if (Token != null && Token.Length > 48)
		{
			throw new ArgumentException("Length of parameter Token exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_PurgeKeyChangeToken");
			if (Token == null)
			{
				sPSqlCommand.Parameters.Add("@Token", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Token", SqlDbType.NVarChar).Value = Token;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_PurgeTickets()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_PurgeTickets");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_sss_RedeemTicket(string ApplicationName, Guid? PartitionId, string IdentityClaimType, string IdentityClaimIssuer, string IdentityClaimValue, byte[] IdentityClaimValueHash, byte[] UserTicket, string Machine)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		if (IdentityClaimType != null && IdentityClaimType.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimType exceeds specified max for the column");
		}
		if (IdentityClaimIssuer != null && IdentityClaimIssuer.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimIssuer exceeds specified max for the column");
		}
		if (IdentityClaimValue != null && IdentityClaimValue.Length > 2048)
		{
			throw new ArgumentException("Length of parameter IdentityClaimValue exceeds specified max for the column");
		}
		if (IdentityClaimValueHash != null && IdentityClaimValueHash.Length > 32)
		{
			throw new ArgumentException("Length of parameter IdentityClaimValueHash exceeds specified max for the column");
		}
		if (UserTicket != null && UserTicket.Length > 300)
		{
			throw new ArgumentException("Length of parameter UserTicket exceeds specified max for the column");
		}
		if (Machine != null && Machine.Length > 256)
		{
			throw new ArgumentException("Length of parameter Machine exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_RedeemTicket");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (IdentityClaimType == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = IdentityClaimType;
			}
			if (IdentityClaimIssuer == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = IdentityClaimIssuer;
			}
			if (IdentityClaimValue == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = IdentityClaimValue;
			}
			if (IdentityClaimValueHash == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValueHash", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValueHash", SqlDbType.VarBinary).Value = IdentityClaimValueHash;
			}
			if (UserTicket == null)
			{
				sPSqlCommand.Parameters.Add("@UserTicket", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserTicket", SqlDbType.VarBinary).Value = UserTicket;
			}
			if (Machine == null)
			{
				sPSqlCommand.Parameters.Add("@Machine", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Machine", SqlDbType.NVarChar).Value = Machine;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_ReserveKeyChangeToken(string Token)
	{
		if (Token != null && Token.Length > 48)
		{
			throw new ArgumentException("Length of parameter Token exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_ReserveKeyChangeToken");
			if (Token == null)
			{
				sPSqlCommand.Parameters.Add("@Token", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Token", SqlDbType.NVarChar).Value = Token;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_SetChangeKeyStatus(string KeyId, string State, string Message, string Details)
	{
		if (KeyId != null && KeyId.Length > 48)
		{
			throw new ArgumentException("Length of parameter KeyId exceeds specified max for the column");
		}
		if (State != null && State.Length > 48)
		{
			throw new ArgumentException("Length of parameter State exceeds specified max for the column");
		}
		if (Message != null && Message.Length > 512)
		{
			throw new ArgumentException("Length of parameter Message exceeds specified max for the column");
		}
		if (Details != null && Details.Length > 2084)
		{
			throw new ArgumentException("Length of parameter Details exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_SetChangeKeyStatus");
			if (KeyId == null)
			{
				sPSqlCommand.Parameters.Add("@KeyId", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@KeyId", SqlDbType.NVarChar).Value = KeyId;
			}
			if (State == null)
			{
				sPSqlCommand.Parameters.Add("@State", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@State", SqlDbType.NVarChar).Value = State;
			}
			if (Message == null)
			{
				sPSqlCommand.Parameters.Add("@Message", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Message", SqlDbType.NVarChar).Value = Message;
			}
			if (Details == null)
			{
				sPSqlCommand.Parameters.Add("@Details", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Details", SqlDbType.NVarChar).Value = Details;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_SetConfig(int? PurgeAuditDays, bool? EnableAudit)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_SetConfig");
			if (!PurgeAuditDays.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PurgeAuditDays", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PurgeAuditDays", SqlDbType.Int).Value = PurgeAuditDays.Value;
			}
			if (!EnableAudit.HasValue)
			{
				sPSqlCommand.Parameters.Add("@EnableAudit", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@EnableAudit", SqlDbType.Bit).Value = EnableAudit.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_SetCredentials(string ApplicationName, Guid? PartitionId, string IdentityClaimType, string IdentityClaimIssuer, string IdentityClaimValue, byte[] IdentityClaimValueHash, byte[] Credentials, bool? GroupCredentials, string CurrentUserClaims, bool? VerifyAdminClaims, byte[] CheckSum)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		if (IdentityClaimType != null && IdentityClaimType.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimType exceeds specified max for the column");
		}
		if (IdentityClaimIssuer != null && IdentityClaimIssuer.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimIssuer exceeds specified max for the column");
		}
		if (IdentityClaimValue != null && IdentityClaimValue.Length > 2048)
		{
			throw new ArgumentException("Length of parameter IdentityClaimValue exceeds specified max for the column");
		}
		if (IdentityClaimValueHash != null && IdentityClaimValueHash.Length > 32)
		{
			throw new ArgumentException("Length of parameter IdentityClaimValueHash exceeds specified max for the column");
		}
		if (CheckSum != null && CheckSum.Length > 96)
		{
			throw new ArgumentException("Length of parameter CheckSum exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_SetCredentials");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (IdentityClaimType == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = IdentityClaimType;
			}
			if (IdentityClaimIssuer == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = IdentityClaimIssuer;
			}
			if (IdentityClaimValue == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = IdentityClaimValue;
			}
			if (IdentityClaimValueHash == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValueHash", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValueHash", SqlDbType.VarBinary).Value = IdentityClaimValueHash;
			}
			if (Credentials == null)
			{
				sPSqlCommand.Parameters.Add("@Credentials", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Credentials", SqlDbType.VarBinary).Value = Credentials;
			}
			if (!GroupCredentials.HasValue)
			{
				sPSqlCommand.Parameters.Add("@GroupCredentials", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@GroupCredentials", SqlDbType.Bit).Value = GroupCredentials.Value;
			}
			if (CurrentUserClaims == null)
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = CurrentUserClaims;
			}
			if (!VerifyAdminClaims.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = VerifyAdminClaims.Value;
			}
			if (CheckSum == null)
			{
				sPSqlCommand.Parameters.Add("@CheckSum", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CheckSum", SqlDbType.VarBinary).Value = CheckSum;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_SetMasterSecretKey(byte[] EncryptedKey, byte[] IV, byte[] CheckSum, int? Version)
	{
		if (EncryptedKey != null && EncryptedKey.Length > 48)
		{
			throw new ArgumentException("Length of parameter EncryptedKey exceeds specified max for the column");
		}
		if (IV != null && IV.Length > 48)
		{
			throw new ArgumentException("Length of parameter IV exceeds specified max for the column");
		}
		if (CheckSum != null && CheckSum.Length > 96)
		{
			throw new ArgumentException("Length of parameter CheckSum exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_SetMasterSecretKey");
			if (EncryptedKey == null)
			{
				sPSqlCommand.Parameters.Add("@EncryptedKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@EncryptedKey", SqlDbType.VarBinary).Value = EncryptedKey;
			}
			if (IV == null)
			{
				sPSqlCommand.Parameters.Add("@IV", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IV", SqlDbType.VarBinary).Value = IV;
			}
			if (CheckSum == null)
			{
				sPSqlCommand.Parameters.Add("@CheckSum", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CheckSum", SqlDbType.VarBinary).Value = CheckSum;
			}
			if (!Version.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.Int).Value = Version.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_SetStatus(int? Status, Guid? Owner)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_SetStatus");
			if (!Status.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = Status.Value;
			}
			if (!Owner.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Owner", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Owner", SqlDbType.UniqueIdentifier).Value = Owner.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_SetTemporaryConfig(int? PurgeAuditDays, bool? EnableAudit)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_SetTemporaryConfig");
			if (!PurgeAuditDays.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PurgeAuditDays", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PurgeAuditDays", SqlDbType.Int).Value = PurgeAuditDays.Value;
			}
			if (!EnableAudit.HasValue)
			{
				sPSqlCommand.Parameters.Add("@EnableAudit", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@EnableAudit", SqlDbType.Bit).Value = EnableAudit.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_SetTemporaryMasterSecretKey(byte[] EncryptedKey, byte[] IV, byte[] CheckSum, int? Version)
	{
		if (EncryptedKey != null && EncryptedKey.Length > 48)
		{
			throw new ArgumentException("Length of parameter EncryptedKey exceeds specified max for the column");
		}
		if (IV != null && IV.Length > 48)
		{
			throw new ArgumentException("Length of parameter IV exceeds specified max for the column");
		}
		if (CheckSum != null && CheckSum.Length > 96)
		{
			throw new ArgumentException("Length of parameter CheckSum exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_SetTemporaryMasterSecretKey");
			if (EncryptedKey == null)
			{
				sPSqlCommand.Parameters.Add("@EncryptedKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@EncryptedKey", SqlDbType.VarBinary).Value = EncryptedKey;
			}
			if (IV == null)
			{
				sPSqlCommand.Parameters.Add("@IV", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IV", SqlDbType.VarBinary).Value = IV;
			}
			if (CheckSum == null)
			{
				sPSqlCommand.Parameters.Add("@CheckSum", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CheckSum", SqlDbType.VarBinary).Value = CheckSum;
			}
			if (!Version.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.Int).Value = Version.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_SetTicket(byte[] UserTicket, Guid? PartitionId, string IdentityClaimType, string IdentityClaimIssuer, string IdentityClaimValue, string Machine, byte[] CheckSum)
	{
		if (UserTicket != null && UserTicket.Length > 300)
		{
			throw new ArgumentException("Length of parameter UserTicket exceeds specified max for the column");
		}
		if (IdentityClaimType != null && IdentityClaimType.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimType exceeds specified max for the column");
		}
		if (IdentityClaimIssuer != null && IdentityClaimIssuer.Length > 2084)
		{
			throw new ArgumentException("Length of parameter IdentityClaimIssuer exceeds specified max for the column");
		}
		if (IdentityClaimValue != null && IdentityClaimValue.Length > 2048)
		{
			throw new ArgumentException("Length of parameter IdentityClaimValue exceeds specified max for the column");
		}
		if (Machine != null && Machine.Length > 256)
		{
			throw new ArgumentException("Length of parameter Machine exceeds specified max for the column");
		}
		if (CheckSum != null && CheckSum.Length > 96)
		{
			throw new ArgumentException("Length of parameter CheckSum exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_SetTicket");
			if (UserTicket == null)
			{
				sPSqlCommand.Parameters.Add("@UserTicket", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserTicket", SqlDbType.VarBinary).Value = UserTicket;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (IdentityClaimType == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimType", SqlDbType.NVarChar).Value = IdentityClaimType;
			}
			if (IdentityClaimIssuer == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimIssuer", SqlDbType.NVarChar).Value = IdentityClaimIssuer;
			}
			if (IdentityClaimValue == null)
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IdentityClaimValue", SqlDbType.NVarChar).Value = IdentityClaimValue;
			}
			if (Machine == null)
			{
				sPSqlCommand.Parameters.Add("@Machine", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Machine", SqlDbType.NVarChar).Value = Machine;
			}
			if (CheckSum == null)
			{
				sPSqlCommand.Parameters.Add("@CheckSum", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CheckSum", SqlDbType.VarBinary).Value = CheckSum;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_UpdateApplication(string ApplicationName, string FriendlyName, Guid? PartitionId, int? ApplicationType, int? TicketTimeout, string ContactEmail, string CredentialManagementUrl, string FieldInfo, string AdminClaims, string GroupClaims, string TicketRedeemClaims, byte[] Credentials, string CurrentUserClaims, bool? VerifyAdminClaims, byte[] CheckSum)
	{
		if (ApplicationName != null && ApplicationName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ApplicationName exceeds specified max for the column");
		}
		if (FriendlyName != null && FriendlyName.Length > 256)
		{
			throw new ArgumentException("Length of parameter FriendlyName exceeds specified max for the column");
		}
		if (ContactEmail != null && ContactEmail.Length > 128)
		{
			throw new ArgumentException("Length of parameter ContactEmail exceeds specified max for the column");
		}
		if (CredentialManagementUrl != null && CredentialManagementUrl.Length > 2084)
		{
			throw new ArgumentException("Length of parameter CredentialManagementUrl exceeds specified max for the column");
		}
		if (CheckSum != null && CheckSum.Length > 96)
		{
			throw new ArgumentException("Length of parameter CheckSum exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_UpdateApplication");
			if (ApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationName", SqlDbType.NVarChar).Value = ApplicationName;
			}
			if (FriendlyName == null)
			{
				sPSqlCommand.Parameters.Add("@FriendlyName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@FriendlyName", SqlDbType.NVarChar).Value = FriendlyName;
			}
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (!ApplicationType.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationType", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationType", SqlDbType.Int).Value = ApplicationType.Value;
			}
			if (!TicketTimeout.HasValue)
			{
				sPSqlCommand.Parameters.Add("@TicketTimeout", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TicketTimeout", SqlDbType.Int).Value = TicketTimeout.Value;
			}
			if (ContactEmail == null)
			{
				sPSqlCommand.Parameters.Add("@ContactEmail", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ContactEmail", SqlDbType.NVarChar).Value = ContactEmail;
			}
			if (CredentialManagementUrl == null)
			{
				sPSqlCommand.Parameters.Add("@CredentialManagementUrl", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CredentialManagementUrl", SqlDbType.NVarChar).Value = CredentialManagementUrl;
			}
			if (FieldInfo == null)
			{
				sPSqlCommand.Parameters.Add("@FieldInfo", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@FieldInfo", SqlDbType.Xml).Value = FieldInfo;
			}
			if (AdminClaims == null)
			{
				sPSqlCommand.Parameters.Add("@AdminClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AdminClaims", SqlDbType.Xml).Value = AdminClaims;
			}
			if (GroupClaims == null)
			{
				sPSqlCommand.Parameters.Add("@GroupClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@GroupClaims", SqlDbType.Xml).Value = GroupClaims;
			}
			if (TicketRedeemClaims == null)
			{
				sPSqlCommand.Parameters.Add("@TicketRedeemClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TicketRedeemClaims", SqlDbType.Xml).Value = TicketRedeemClaims;
			}
			if (Credentials == null)
			{
				sPSqlCommand.Parameters.Add("@Credentials", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Credentials", SqlDbType.VarBinary).Value = Credentials;
			}
			if (CurrentUserClaims == null)
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentUserClaims", SqlDbType.Xml).Value = CurrentUserClaims;
			}
			if (!VerifyAdminClaims.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VerifyAdminClaims", SqlDbType.Bit).Value = VerifyAdminClaims.Value;
			}
			if (CheckSum == null)
			{
				sPSqlCommand.Parameters.Add("@CheckSum", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CheckSum", SqlDbType.VarBinary).Value = CheckSum;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_UpdateConnectionSettings(Guid? PartitionId, string ConnectionSettingsName, string Description, string Type, string Target, string AuthenticationMode, string SSOApplicationId, string SSOProviderImplId, string ProxyTarget, string ProxySSOApplicationId, string ParentName, string Properties)
	{
		if (ConnectionSettingsName != null && ConnectionSettingsName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ConnectionSettingsName exceeds specified max for the column");
		}
		if (Description != null && Description.Length > 1024)
		{
			throw new ArgumentException("Length of parameter Description exceeds specified max for the column");
		}
		if (Type != null && Type.Length > 256)
		{
			throw new ArgumentException("Length of parameter Type exceeds specified max for the column");
		}
		if (Target != null && Target.Length > 2084)
		{
			throw new ArgumentException("Length of parameter Target exceeds specified max for the column");
		}
		if (AuthenticationMode != null && AuthenticationMode.Length > 256)
		{
			throw new ArgumentException("Length of parameter AuthenticationMode exceeds specified max for the column");
		}
		if (SSOApplicationId != null && SSOApplicationId.Length > 1024)
		{
			throw new ArgumentException("Length of parameter SSOApplicationId exceeds specified max for the column");
		}
		if (SSOProviderImplId != null && SSOProviderImplId.Length > 1024)
		{
			throw new ArgumentException("Length of parameter SSOProviderImplId exceeds specified max for the column");
		}
		if (ProxyTarget != null && ProxyTarget.Length > 2084)
		{
			throw new ArgumentException("Length of parameter ProxyTarget exceeds specified max for the column");
		}
		if (ProxySSOApplicationId != null && ProxySSOApplicationId.Length > 1024)
		{
			throw new ArgumentException("Length of parameter ProxySSOApplicationId exceeds specified max for the column");
		}
		if (ParentName != null && ParentName.Length > 256)
		{
			throw new ArgumentException("Length of parameter ParentName exceeds specified max for the column");
		}
		if (Properties != null && Properties.Length > 4000)
		{
			throw new ArgumentException("Length of parameter Properties exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_UpdateConnectionSettings");
			if (!PartitionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier).Value = PartitionId.Value;
			}
			if (ConnectionSettingsName == null)
			{
				sPSqlCommand.Parameters.Add("@ConnectionSettingsName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ConnectionSettingsName", SqlDbType.NVarChar).Value = ConnectionSettingsName;
			}
			if (Description == null)
			{
				sPSqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Description", SqlDbType.NVarChar).Value = Description;
			}
			if (Type == null)
			{
				sPSqlCommand.Parameters.Add("@Type", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Type", SqlDbType.NVarChar).Value = Type;
			}
			if (Target == null)
			{
				sPSqlCommand.Parameters.Add("@Target", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Target", SqlDbType.NVarChar).Value = Target;
			}
			if (AuthenticationMode == null)
			{
				sPSqlCommand.Parameters.Add("@AuthenticationMode", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AuthenticationMode", SqlDbType.NVarChar).Value = AuthenticationMode;
			}
			if (SSOApplicationId == null)
			{
				sPSqlCommand.Parameters.Add("@SSOApplicationId", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SSOApplicationId", SqlDbType.NVarChar).Value = SSOApplicationId;
			}
			if (SSOProviderImplId == null)
			{
				sPSqlCommand.Parameters.Add("@SSOProviderImplId", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SSOProviderImplId", SqlDbType.NVarChar).Value = SSOProviderImplId;
			}
			if (ProxyTarget == null)
			{
				sPSqlCommand.Parameters.Add("@ProxyTarget", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ProxyTarget", SqlDbType.NVarChar).Value = ProxyTarget;
			}
			if (ProxySSOApplicationId == null)
			{
				sPSqlCommand.Parameters.Add("@ProxySSOApplicationId", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ProxySSOApplicationId", SqlDbType.NVarChar).Value = ProxySSOApplicationId;
			}
			if (ParentName == null)
			{
				sPSqlCommand.Parameters.Add("@ParentName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ParentName", SqlDbType.NVarChar).Value = ParentName;
			}
			if (Properties == null)
			{
				sPSqlCommand.Parameters.Add("@Properties", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Properties", SqlDbType.NVarChar).Value = Properties;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_UpdateServersKeyState(string UpdateKeyExchangeStatusXml)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_UpdateServersKeyState");
			if (UpdateKeyExchangeStatusXml == null)
			{
				sPSqlCommand.Parameters.Add("@UpdateKeyExchangeStatusXml", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UpdateKeyExchangeStatusXml", SqlDbType.Xml).Value = UpdateKeyExchangeStatusXml;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_UpdateTemporaryServersKeyState(string UpdateKeyExchangeStatusXml)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_UpdateTemporaryServersKeyState");
			if (UpdateKeyExchangeStatusXml == null)
			{
				sPSqlCommand.Parameters.Add("@UpdateKeyExchangeStatusXml", SqlDbType.Xml).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UpdateKeyExchangeStatusXml", SqlDbType.Xml).Value = UpdateKeyExchangeStatusXml;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_sss_ValidateKeyChangeToken(string Token)
	{
		if (Token != null && Token.Length > 48)
		{
			throw new ArgumentException("Length of parameter Token exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("sss.proc_sss_ValidateKeyChangeToken");
			if (Token == null)
			{
				sPSqlCommand.Parameters.Add("@Token", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Token", SqlDbType.NVarChar).Value = Token;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}
}
