using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint
{
	// Token: 0x0200013E RID: 318
	internal static class SPStoredProceduresConfig
	{
		// Token: 0x0600107D RID: 4221 RVA: 0x00096B08 File Offset: 0x00094D08
		internal static void Ensure()
		{
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x00096B0A File Offset: 0x00094D0A
		static SPStoredProceduresConfig()
		{
			SPStoredProceduresConfig.Init("Config");
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x00096B20 File Offset: 0x00094D20
		private static void GetStoredProceduresBatch0(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AddTimerJobHistory", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationName", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobTitle", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerName", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@Status", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@StartTime", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@EndTime", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseName", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorMessage", SqlDbType.NVarChar, 1000, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AddTimerLockForJob", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@LockTimeout", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@LockStatus", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@LockExpiredServerId", SqlDbType.UniqueIdentifier, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AddTimerTargetInstance", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@TargetInstanceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_addUrlToDeletedSite", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostAndPath", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@UrlZone", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_addUrlToSite", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostAndPath", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@UrlZone", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, false, false));
			list.Add(new StoredProcedureParameterInfo("@NewAppSiteDomainId", SqlDbType.VarChar, 6, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_CheckDatabaseConsistency", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_checkSubscriptionIdExistsInContentDB", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_checkSubscriptionIdExistsInFarm", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_checkSubscriptionIdExistsInWebApplication", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ClearProductVersions", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x00097048 File Offset: 0x00095248
		private static void GetStoredProceduresBatch1(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_CompleteTimerRunningJob", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@VirtualServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Status", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_createNewAppSiteDomainId", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Reserve", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_createNewAppSiteDomainIds", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Count", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppSiteDomainIds", SqlDbType.NVarChar, -1, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_DefragmentIndices", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_DeleteAllMarkedTimerLocks", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@LockTimeout", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_DeleteAllTimerLocksAndRunningJobs", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@KeepPauseJobs", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_deleteCacheConfigEntries", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@type", SqlDbType.NVarChar, 64, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_deleteCacheConfigEntry", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@key", SqlDbType.NVarChar, 320, false, false));
			list.Add(new StoredProcedureParameterInfo("@type", SqlDbType.NVarChar, 64, false, false));
			list.Add(new StoredProcedureParameterInfo("@version", SqlDbType.BigInt, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_DeleteExtensionMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_DeleteNonPausedJobsAfterException", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x000973E0 File Offset: 0x000955E0
		private static void GetStoredProceduresBatch2(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_DeleteOldTimerJobHistory", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@DeleteBeforeDate", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_DeleteOldTimerJobHistoryByRows", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@TargetRowCount", SqlDbType.BigInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_DeleteScheduledJob", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_DeleteTimerLockForJob", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MarkOnly", SqlDbType.Bit, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_DeleteTimerRunningJobs", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@VirtualServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_DeleteTimerTargetInstance", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@TargetInstanceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Exists", SqlDbType.Bit, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_DeleteTimerTargetInstances", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_dropClass", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ClassId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_dropEmailEnabledList", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ListId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_dropEmailEnabledListByAlias", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Alias", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x000977E0 File Offset: 0x000959E0
		private static void GetStoredProceduresBatch3(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_dropEmailEnabledListsByWeb", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_dropObject", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_dropPendingDistributionList", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@GroupName", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_dropSiteMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_dropSiteMap2", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_dropSiteMapCore", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DeleteTransactionIdIn", SqlDbType.VarBinary, 16, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetAllExtensionMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@MapValueMask", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getCacheClusterConfigSchemaVersion", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getCacheClusterConfigUtcTime", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServerTime", SqlDbType.DateTime, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getCacheConfigEntries", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@type", SqlDbType.NVarChar, 64, false, false));
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x00097B3C File Offset: 0x00095D3C
		private static void GetStoredProceduresBatch4(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getCacheConfigEntry", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@key", SqlDbType.NVarChar, 320, false, false));
			list.Add(new StoredProcedureParameterInfo("@type", SqlDbType.NVarChar, 64, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getContentDatabaseIds", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getContentDatabaseIdsWithSubscriptionName", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetDefaultExtensionDataHost", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getDeletedEmailAliases", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getDeletedSite", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getDeletedSitesByQuery", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@PathLike", SqlDbType.NVarChar, 256, false, false));
			list.Add(new StoredProcedureParameterInfo("@DeletionTimeFrom", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DeletionTimeTo", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RowLimit", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getDeletedSitesBySiteId", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RowLimit", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getDeletedSitesByUrl", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Path", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@RowLimit", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getDependentObjectsByBaseClass", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@BaseClassId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DependeeId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x00097F58 File Offset: 0x00096158
		private static void GetStoredProceduresBatch5(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getDependentObjectsByBaseClass_CTE", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@BaseClassId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DependeeId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getDiskUsedDatabases", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getEmailEnabledListByAlias", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Alias", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getEvalSites", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetExtensionMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getFile", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ObjectId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getManagedPathSite", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RootHostHeader", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getNewObjects", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@NewestCachedVersion", SqlDbType.BigInt, 8, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getNewObjectsWithCollections", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@NewestCachedVersion", SqlDbType.BigInt, 8, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getNewObjectsWithCollectionsCore", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@NewestCachedVersion", SqlDbType.BigInt, 8, false, false));
			list.Add(new StoredProcedureParameterInfo("@RefreshCacheFlags", SqlDbType.Int, 0, false, true));
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x000982F4 File Offset: 0x000964F4
		private static void GetStoredProceduresBatch6(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getNewObjectsWithCollectionsEx", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@NewestCachedVersion", SqlDbType.BigInt, 8, false, false));
			list.Add(new StoredProcedureParameterInfo("@RefreshCacheFlags", SqlDbType.Int, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getObject", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getObjectsByBaseClass", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@BaseClassId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ParentId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getObjectsByBaseClass_CTE", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@BaseClassId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ParentId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getObjectsByClass", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ClassId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ParentId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Name", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getPendingDistributionListsSinceVersion", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.BigInt, 8, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetProductVersions", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteBestMatch", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@PathSearch", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@BestMatchOffsetScope", SqlDbType.Int, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@CollectionType", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@BestMatchSiteId", SqlDbType.UniqueIdentifier, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@BestMatchDatabaseId", SqlDbType.UniqueIdentifier, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@BestMatchApplicationId", SqlDbType.UniqueIdentifier, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@BestMatchOffset", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteCount", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteCountBySubscriptionIdAndPathPrefix", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@PathPrefix", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x00098724 File Offset: 0x00096924
		private static void GetStoredProceduresBatch7(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteIdAndZoneOfHostHeaderSite", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@HostAndPath", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@Scheme", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteIds", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteInfoDatabases", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostHeaderIsSiteName", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@PathLike", SqlDbType.NVarChar, 256, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseIdStart", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SiteIdStart", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@IncludeDeletedSites", SqlDbType.Bit, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@HostHeaderIsSiteNameExcludePath", SqlDbType.Bit, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@ExcludePathLike", SqlDbType.NVarChar, 256, false, true));
			list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlSchemeExcludePath", SqlDbType.TinyInt, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetSiteInfoFromAppSiteDomainPrefix", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, false, false));
			list.Add(new StoredProcedureParameterInfo("@Scheme", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteInfoOfHostHeaderSite", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@HostHeader", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Path", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteMapById", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteNames", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ContainerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ContainerType", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CollectionType", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteSubscriptionsInContentDB", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ContentDatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@OnlySubsWithFunSites", SqlDbType.Bit, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteSubscriptionsInWebApplication", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x00098BC8 File Offset: 0x00096DC8
		private static void GetStoredProceduresBatch8(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteSubscriptionSiteIdsInContentDatabase", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ContentDatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteSubscriptionSiteIdsInWebApplication", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteSubscriptionsWithFundamentalDbs", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteSubset", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@PageSize", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@StartRow", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SortDirection", SqlDbType.NVarChar, 4, false, false));
			list.Add(new StoredProcedureParameterInfo("@CollectionType", SqlDbType.Int, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSubscriptionIds", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_gettemplate", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ObjId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetTimerJobHistory", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobStatus", SqlDbType.Int, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@MaximumId", SqlDbType.BigInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MinimumId", SqlDbType.BigInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MaximumRows", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetTimerJobHistoryEx", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobStatus", SqlDbType.Int, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@MaximumId", SqlDbType.BigInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MinimumId", SqlDbType.BigInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MaximumRows", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseName", SqlDbType.NVarChar, 128, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetTimerJobLastRunTime", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@LastRunTime", SqlDbType.DateTime, 0, true, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetTimerRunningJobs", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x000990D0 File Offset: 0x000972D0
		private static void GetStoredProceduresBatch9(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetTimerScheduledJobs", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@StartRow", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MaximumRows", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetTimerTargetInstance", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@TargetInstanceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Exists", SqlDbType.Bit, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetTimerTargetInstanceId", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetTimerTargetInstanceState", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@TargetInstanceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getUrlsForSite", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetVersion", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@VersionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.NVarChar, 64, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_hideSiteMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_insertCacheConfigEntry", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@key", SqlDbType.NVarChar, 320, false, false));
			list.Add(new StoredProcedureParameterInfo("@type", SqlDbType.NVarChar, 64, false, false));
			list.Add(new StoredProcedureParameterInfo("@version", SqlDbType.BigInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@data", SqlDbType.VarBinary, -1, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_isAppSiteDomainPrefixInUse1", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ReserveIfFree", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_isAppSiteDomainPrefixInUse2", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ReserveIfFree", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, false, false));
			list.Add(new StoredProcedureParameterInfo("@SiteUrls", Schema.GetSchema("Config").TVPs["tvpSiteUrls2"]));
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x00099564 File Offset: 0x00097764
		private static void GetStoredProceduresBatch10(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_markForDeletionEmailEnabledList", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ListId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_markForDeletionEmailEnabledListsBySite", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_markForDeletionEmailEnabledListsByWeb", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_moveSitesToDatabase", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteIds", Schema.GetSchema("Config").TVPs["tvpArrayOfGuids"]));
			list.Add(new StoredProcedureParameterInfo("@SourceDatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DestinationDatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_putClass", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@BaseClassId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FullName", SqlDbType.NVarChar, 256, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_putDeletedSiteMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Path", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@Pairing", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RedirectUrl", SqlDbType.NVarChar, 512, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostHeaderIsSiteName", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DeletionTime", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, false, false));
			list.Add(new StoredProcedureParameterInfo("@SiteUrls", Schema.GetSchema("Config").TVPs["tvpSiteUrls2"]));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_putDependency", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ObjectId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DependantId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_putDistributionListToDelete", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Alias", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_putEmailEnabledList", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Alias", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ListId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_putFileSegment", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ObjectId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Bytes", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@Offset", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x00099AB0 File Offset: 0x00097CB0
		private static void GetStoredProceduresBatch11(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_putObject", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ParentId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ClassId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Name", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@Status", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.BigInt, 8, false, false));
			list.Add(new StoredProcedureParameterInfo("@Properties", SqlDbType.NVarChar, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@AutoResolveMissingTypes", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ExistingObject", SqlDbType.UniqueIdentifier, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@NewVersion", SqlDbType.BigInt, 8, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_putObjectTVP", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ParentId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ClassId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Name", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@Status", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.BigInt, 8, false, false));
			list.Add(new StoredProcedureParameterInfo("@Properties", SqlDbType.NVarChar, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@AutoResolveMissingTypes", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DependencyIdData", Schema.GetSchema("Config").TVPs["tvpArrayOfGuids"]));
			list.Add(new StoredProcedureParameterInfo("@DependantId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ExistingObject", SqlDbType.UniqueIdentifier, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@NewVersion", SqlDbType.BigInt, 8, true, false));
			list.Add(new StoredProcedureParameterInfo("@PutObjectReturnValue", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@PutDepReturnValue", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_putPendingDistributionList", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@GroupName", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@ModifiedBy", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_putSiteMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Path", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@Pairing", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RedirectUrl", SqlDbType.NVarChar, 512, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostHeaderIsSiteName", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ResyncMode", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, false, false));
			list.Add(new StoredProcedureParameterInfo("@SiteUrls", Schema.GetSchema("Config").TVPs["tvpSiteUrls2"]));
			list.Add(new StoredProcedureParameterInfo("@CurrentDatabaseSiteCount", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_RefreshAllTimerLocks", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_RegisterProductVersion", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Product", SqlDbType.NVarChar, 1023, false, false));
			list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.NVarChar, 64, false, false));
			list.Add(new StoredProcedureParameterInfo("@PatchableUnit", SqlDbType.NVarChar, 1023, false, true));
			list.Add(new StoredProcedureParameterInfo("@PatchableUnitName", SqlDbType.NVarChar, 1023, false, true));
			list.Add(new StoredProcedureParameterInfo("@PatchName", SqlDbType.NVarChar, 1023, false, true));
			list.Add(new StoredProcedureParameterInfo("@PatchUrl", SqlDbType.NVarChar, 260, false, true));
			list.Add(new StoredProcedureParameterInfo("@Flags", SqlDbType.Int, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@CustomData", SqlDbType.NVarChar, -1, false, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_removeAppSiteDomainPrefix", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_removeUrlFromSite", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostAndPath", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_renameSiteMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Path", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ResetExtensionMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MapValue", SqlDbType.Int, 0, false, false));
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x0009A208 File Offset: 0x00098408
		private static void GetStoredProceduresBatch12(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ResetExtensionMapV2", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MapValue", SqlDbType.Int, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_RestoreExtensionMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@InsertQuery", SqlDbType.NVarChar, -1, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ScheduleTimerJob", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@StartTime", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_SetAppSiteDomainPrefix", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, false, false));
			list.Add(new StoredProcedureParameterInfo("@CreateNewIfExists", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, false, false));
			list.Add(new StoredProcedureParameterInfo("@NewAppSiteDomainId", SqlDbType.VarChar, 6, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_SetExtensionMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MapValue", SqlDbType.Int, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_SetExtensionMapV2", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MapValue", SqlDbType.Int, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_setSourceSiteId", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SourceSiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_setSubscription", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_setSubscriptionName", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_SetUrlZoneForDeletedSite", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostAndPath", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@UrlZone", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x0009A69C File Offset: 0x0009889C
		private static void GetStoredProceduresBatch13(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_SetVersion", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@VersionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.NVarChar, 64, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_setZoneForUrl", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostAndPath", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@UrlZone", SqlDbType.TinyInt, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_SiteExists", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_StartTimerRunningJob", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@VirtualServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobTitle", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@TargetCount", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CurrentTarget", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_unhideSiteMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_updateCacheConfigEntry", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@key", SqlDbType.NVarChar, 320, false, false));
			list.Add(new StoredProcedureParameterInfo("@type", SqlDbType.NVarChar, 64, false, false));
			list.Add(new StoredProcedureParameterInfo("@version", SqlDbType.BigInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@data", SqlDbType.VarBinary, -1, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_UpdateDatabaseDefaultOptions", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_UpdateStatistics", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_UpdateStatisticsForProjectServer", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_UpdateStatisticsInternal", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x0009AA00 File Offset: 0x00098C00
		private static void GetStoredProceduresBatch14(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_UpdateTimerRunningJobProgress", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@VirtualServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CurrentTargetPercentDone", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_UpdateTimerRunningJobStatus", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@NewStatus", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@OldStatus", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_UpdateTimerRunningJobTarget", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@VirtualServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CurrentTarget", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_UpdateTimerTargetInstanceState", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@TargetInstanceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@State", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x0009AC5C File Offset: 0x00098E5C
		private static void Init(string database)
		{
			if (SPStoredProceduresConfig.s_procs == null)
			{
				lock (SPStoredProceduresConfig.s_Lock)
				{
					if (SPStoredProceduresConfig.s_procs == null)
					{
						Dictionary<string, List<StoredProcedureParameterInfo>> dictionary = new Dictionary<string, List<StoredProcedureParameterInfo>>();
						SPStoredProceduresConfig.GetStoredProceduresBatch0(dictionary);
						SPStoredProceduresConfig.GetStoredProceduresBatch1(dictionary);
						SPStoredProceduresConfig.GetStoredProceduresBatch2(dictionary);
						SPStoredProceduresConfig.GetStoredProceduresBatch3(dictionary);
						SPStoredProceduresConfig.GetStoredProceduresBatch4(dictionary);
						SPStoredProceduresConfig.GetStoredProceduresBatch5(dictionary);
						SPStoredProceduresConfig.GetStoredProceduresBatch6(dictionary);
						SPStoredProceduresConfig.GetStoredProceduresBatch7(dictionary);
						SPStoredProceduresConfig.GetStoredProceduresBatch8(dictionary);
						SPStoredProceduresConfig.GetStoredProceduresBatch9(dictionary);
						SPStoredProceduresConfig.GetStoredProceduresBatch10(dictionary);
						SPStoredProceduresConfig.GetStoredProceduresBatch11(dictionary);
						SPStoredProceduresConfig.GetStoredProceduresBatch12(dictionary);
						SPStoredProceduresConfig.GetStoredProceduresBatch13(dictionary);
						SPStoredProceduresConfig.GetStoredProceduresBatch14(dictionary);
						SPStoredProceduresConfig.s_procs = dictionary;
						SPStoredProcedures.Add(database, dictionary);
					}
				}
			}
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x0009AD14 File Offset: 0x00098F14
		internal static SPSqlCommand proc_AddTimerJobHistory(Guid? ServiceId, Guid? WebApplicationId, string WebApplicationName, Guid? JobId, string JobTitle, Guid? ServerId, string ServerName, int? Status, DateTime? StartTime, DateTime? EndTime, string DatabaseName, string ErrorMessage)
		{
			if (WebApplicationName != null && WebApplicationName.Length > 255)
			{
				throw new ArgumentException("Length of parameter WebApplicationName exceeds specified max for the column");
			}
			if (JobTitle != null && JobTitle.Length > 255)
			{
				throw new ArgumentException("Length of parameter JobTitle exceeds specified max for the column");
			}
			if (ServerName != null && ServerName.Length > 128)
			{
				throw new ArgumentException("Length of parameter ServerName exceeds specified max for the column");
			}
			if (DatabaseName != null && DatabaseName.Length > 128)
			{
				throw new ArgumentException("Length of parameter DatabaseName exceeds specified max for the column");
			}
			if (ErrorMessage != null && ErrorMessage.Length > 1000)
			{
				throw new ArgumentException("Length of parameter ErrorMessage exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AddTimerJobHistory");
				if (ServiceId == null)
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
				}
				if (WebApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
				}
				if (WebApplicationName == null)
				{
					spsqlCommand.Parameters.Add("@WebApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebApplicationName", SqlDbType.NVarChar).Value = WebApplicationName;
				}
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (JobTitle == null)
				{
					spsqlCommand.Parameters.Add("@JobTitle", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobTitle", SqlDbType.NVarChar).Value = JobTitle;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (ServerName == null)
				{
					spsqlCommand.Parameters.Add("@ServerName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerName", SqlDbType.NVarChar).Value = ServerName;
				}
				if (Status == null)
				{
					spsqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = Status.Value;
				}
				if (StartTime == null)
				{
					spsqlCommand.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = StartTime.Value;
				}
				if (EndTime == null)
				{
					spsqlCommand.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = EndTime.Value;
				}
				if (DatabaseName == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar).Value = DatabaseName;
				}
				if (ErrorMessage == null)
				{
					spsqlCommand.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar).Value = ErrorMessage;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x0009B110 File Offset: 0x00099310
		internal static SPSqlCommand proc_AddTimerLockForJob(Guid? JobId, Guid? ServerId, int? LockTimeout, out SqlParameter LockStatus, out SqlParameter LockExpiredServerId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AddTimerLockForJob");
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (LockTimeout == null)
				{
					spsqlCommand.Parameters.Add("@LockTimeout", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LockTimeout", SqlDbType.Int).Value = LockTimeout.Value;
				}
				LockStatus = spsqlCommand.Parameters.Add("@LockStatus", SqlDbType.Int);
				LockStatus.Direction = ParameterDirection.Output;
				LockExpiredServerId = spsqlCommand.Parameters.Add("@LockExpiredServerId", SqlDbType.UniqueIdentifier);
				LockExpiredServerId.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x0009B26C File Offset: 0x0009946C
		internal static SPSqlCommand proc_AddTimerTargetInstance(Guid? JobId, Guid? TargetInstanceId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AddTimerTargetInstance");
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (TargetInstanceId == null)
				{
					spsqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = TargetInstanceId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x0009B33C File Offset: 0x0009953C
		internal static SPSqlCommand proc_addUrlToDeletedSite(Guid? SiteId, string HostAndPath, byte? HostHeaderSiteUrlScheme, byte? UrlZone, string AppSiteDomainId, Guid? DatabaseId)
		{
			if (HostAndPath != null && HostAndPath.Length > 128)
			{
				throw new ArgumentException("Length of parameter HostAndPath exceeds specified max for the column");
			}
			if (AppSiteDomainId != null && AppSiteDomainId.Length > 6)
			{
				throw new ArgumentException("Length of parameter AppSiteDomainId exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_addUrlToDeletedSite");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (HostAndPath == null)
				{
					spsqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = HostAndPath;
				}
				byte? b = HostHeaderSiteUrlScheme;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
				}
				byte? b2 = UrlZone;
				int? num2 = ((b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null);
				if (num2 == null)
				{
					spsqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = UrlZone.Value;
				}
				if (AppSiteDomainId == null)
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
				}
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x0009B59C File Offset: 0x0009979C
		internal static SPSqlCommand proc_addUrlToSite(Guid? SiteId, string HostAndPath, byte? HostHeaderSiteUrlScheme, byte? UrlZone, string AppSiteDomainId, out SqlParameter NewAppSiteDomainId)
		{
			if (HostAndPath != null && HostAndPath.Length > 128)
			{
				throw new ArgumentException("Length of parameter HostAndPath exceeds specified max for the column");
			}
			if (AppSiteDomainId != null && AppSiteDomainId.Length > 6)
			{
				throw new ArgumentException("Length of parameter AppSiteDomainId exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_addUrlToSite");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (HostAndPath == null)
				{
					spsqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = HostAndPath;
				}
				byte? b = HostHeaderSiteUrlScheme;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
				}
				byte? b2 = UrlZone;
				int? num2 = ((b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null);
				if (num2 == null)
				{
					spsqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = UrlZone.Value;
				}
				if (AppSiteDomainId == null)
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
				}
				NewAppSiteDomainId = spsqlCommand.Parameters.Add("@NewAppSiteDomainId", SqlDbType.VarChar, 6);
				NewAppSiteDomainId.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001094 RID: 4244 RVA: 0x0009B7D0 File Offset: 0x000999D0
		internal static SPSqlCommand proc_CheckDatabaseConsistency()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_CheckDatabaseConsistency");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x0009B80C File Offset: 0x00099A0C
		internal static SPSqlCommand proc_checkSubscriptionIdExistsInContentDB(Guid? SubscriptionId, Guid? DatabaseId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_checkSubscriptionIdExistsInContentDB");
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x0009B8DC File Offset: 0x00099ADC
		internal static SPSqlCommand proc_checkSubscriptionIdExistsInFarm(Guid? SubscriptionId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_checkSubscriptionIdExistsInFarm");
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x0009B960 File Offset: 0x00099B60
		internal static SPSqlCommand proc_checkSubscriptionIdExistsInWebApplication(Guid? SubscriptionId, Guid? WebApplicationId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_checkSubscriptionIdExistsInWebApplication");
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
				if (WebApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x0009BA30 File Offset: 0x00099C30
		internal static SPSqlCommand proc_ClearProductVersions(Guid? ServerId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ClearProductVersions");
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001099 RID: 4249 RVA: 0x0009BAB4 File Offset: 0x00099CB4
		internal static SPSqlCommand proc_CompleteTimerRunningJob(Guid? ServiceId, Guid? VirtualServerId, Guid? JobId, Guid? ServerId, int? Status)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_CompleteTimerRunningJob");
				if (ServiceId == null)
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
				}
				if (VirtualServerId == null)
				{
					spsqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = VirtualServerId.Value;
				}
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (Status == null)
				{
					spsqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = Status.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x0009BC6C File Offset: 0x00099E6C
		internal static SPSqlCommand proc_createNewAppSiteDomainId(Guid? SiteId, bool? Reserve, string SubscriptionName, out SqlParameter AppSiteDomainId)
		{
			if (SubscriptionName != null && SubscriptionName.Length > 48)
			{
				throw new ArgumentException("Length of parameter SubscriptionName exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_createNewAppSiteDomainId");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (Reserve == null)
				{
					spsqlCommand.Parameters.Add("@Reserve", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Reserve", SqlDbType.Bit).Value = Reserve.Value;
				}
				if (SubscriptionName == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
				}
				AppSiteDomainId = spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar, 6);
				AppSiteDomainId.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x0009BDA8 File Offset: 0x00099FA8
		internal static SPSqlCommand proc_createNewAppSiteDomainIds(int? Count, string SubscriptionName, out SqlParameter AppSiteDomainIds)
		{
			if (SubscriptionName != null && SubscriptionName.Length > 48)
			{
				throw new ArgumentException("Length of parameter SubscriptionName exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_createNewAppSiteDomainIds");
				if (Count == null)
				{
					spsqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = Count.Value;
				}
				if (SubscriptionName == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
				}
				AppSiteDomainIds = spsqlCommand.Parameters.Add("@AppSiteDomainIds", SqlDbType.NVarChar, -1);
				AppSiteDomainIds.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x0009BE98 File Offset: 0x0009A098
		internal static SPSqlCommand proc_DefragmentIndices()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_DefragmentIndices");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x0009BED4 File Offset: 0x0009A0D4
		internal static SPSqlCommand proc_DeleteAllMarkedTimerLocks(int? LockTimeout)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_DeleteAllMarkedTimerLocks");
				if (LockTimeout == null)
				{
					spsqlCommand.Parameters.Add("@LockTimeout", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LockTimeout", SqlDbType.Int).Value = LockTimeout.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x0009BF58 File Offset: 0x0009A158
		internal static SPSqlCommand proc_DeleteAllTimerLocksAndRunningJobs(Guid? ServerId, bool? KeepPauseJobs)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_DeleteAllTimerLocksAndRunningJobs");
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (KeepPauseJobs == null)
				{
					spsqlCommand.Parameters.Add("@KeepPauseJobs", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@KeepPauseJobs", SqlDbType.Bit).Value = KeepPauseJobs.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x0009C024 File Offset: 0x0009A224
		internal static SPSqlCommand proc_deleteCacheConfigEntries(string type)
		{
			if (type != null && type.Length > 64)
			{
				throw new ArgumentException("Length of parameter type exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_deleteCacheConfigEntries");
				if (type == null)
				{
					spsqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = type;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x0009C0B0 File Offset: 0x0009A2B0
		internal static SPSqlCommand proc_deleteCacheConfigEntry(string key, string type, long? version)
		{
			if (key != null && key.Length > 320)
			{
				throw new ArgumentException("Length of parameter key exceeds specified max for the column");
			}
			if (type != null && type.Length > 64)
			{
				throw new ArgumentException("Length of parameter type exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_deleteCacheConfigEntry");
				if (key == null)
				{
					spsqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = key;
				}
				if (type == null)
				{
					spsqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = type;
				}
				if (version == null)
				{
					spsqlCommand.Parameters.Add("@version", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@version", SqlDbType.BigInt).Value = version.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x0009C1D8 File Offset: 0x0009A3D8
		internal static SPSqlCommand proc_DeleteExtensionMap(Guid? DatabaseId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_DeleteExtensionMap");
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x0009C25C File Offset: 0x0009A45C
		internal static SPSqlCommand proc_DeleteNonPausedJobsAfterException(Guid? ServerId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_DeleteNonPausedJobsAfterException");
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x0009C2E0 File Offset: 0x0009A4E0
		internal static SPSqlCommand proc_DeleteOldTimerJobHistory(DateTime? DeleteBeforeDate)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_DeleteOldTimerJobHistory");
				if (DeleteBeforeDate == null)
				{
					spsqlCommand.Parameters.Add("@DeleteBeforeDate", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DeleteBeforeDate", SqlDbType.DateTime).Value = DeleteBeforeDate.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x0009C364 File Offset: 0x0009A564
		internal static SPSqlCommand proc_DeleteOldTimerJobHistoryByRows(long? TargetRowCount)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_DeleteOldTimerJobHistoryByRows");
				if (TargetRowCount == null)
				{
					spsqlCommand.Parameters.Add("@TargetRowCount", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@TargetRowCount", SqlDbType.BigInt).Value = TargetRowCount.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x0009C3E8 File Offset: 0x0009A5E8
		internal static SPSqlCommand proc_DeleteScheduledJob(Guid? ServerId, Guid? JobId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_DeleteScheduledJob");
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x0009C4B8 File Offset: 0x0009A6B8
		internal static SPSqlCommand proc_DeleteTimerLockForJob(Guid? JobId, Guid? ServerId, bool? MarkOnly)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_DeleteTimerLockForJob");
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (MarkOnly != null)
				{
					spsqlCommand.Parameters.Add("@MarkOnly", SqlDbType.Bit).Value = MarkOnly.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x0009C5B4 File Offset: 0x0009A7B4
		internal static SPSqlCommand proc_DeleteTimerRunningJobs(Guid? ServiceId, Guid? VirtualServerId, Guid? JobId, Guid? ServerId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_DeleteTimerRunningJobs");
				if (ServiceId == null)
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
				}
				if (VirtualServerId == null)
				{
					spsqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = VirtualServerId.Value;
				}
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (ServerId != null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x0009C704 File Offset: 0x0009A904
		internal static SPSqlCommand proc_DeleteTimerTargetInstance(Guid? JobId, Guid? TargetInstanceId, out SqlParameter Exists)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_DeleteTimerTargetInstance");
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (TargetInstanceId == null)
				{
					spsqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = TargetInstanceId.Value;
				}
				Exists = spsqlCommand.Parameters.Add("@Exists", SqlDbType.Bit);
				Exists.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x0009C7F0 File Offset: 0x0009A9F0
		internal static SPSqlCommand proc_DeleteTimerTargetInstances(Guid? JobId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_DeleteTimerTargetInstances");
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x0009C874 File Offset: 0x0009AA74
		internal static SPSqlCommand proc_dropClass(Guid? ClassId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_dropClass");
				if (ClassId == null)
				{
					spsqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = ClassId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x0009C8F8 File Offset: 0x0009AAF8
		internal static SPSqlCommand proc_dropEmailEnabledList(Guid? SiteId, Guid? WebId, Guid? ListId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_dropEmailEnabledList");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (WebId == null)
				{
					spsqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = WebId.Value;
				}
				if (ListId == null)
				{
					spsqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = ListId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x0009CA10 File Offset: 0x0009AC10
		internal static SPSqlCommand proc_dropEmailEnabledListByAlias(string Alias)
		{
			if (Alias != null && Alias.Length > 128)
			{
				throw new ArgumentException("Length of parameter Alias exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_dropEmailEnabledListByAlias");
				if (Alias == null)
				{
					spsqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = Alias;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x0009CAA0 File Offset: 0x0009ACA0
		internal static SPSqlCommand proc_dropEmailEnabledListsByWeb(Guid? SiteId, Guid? WebId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_dropEmailEnabledListsByWeb");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (WebId == null)
				{
					spsqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = WebId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x0009CB70 File Offset: 0x0009AD70
		internal static SPSqlCommand proc_dropObject(Guid? Id)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_dropObject");
				if (Id == null)
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x0009CBF4 File Offset: 0x0009ADF4
		internal static SPSqlCommand proc_dropPendingDistributionList(Guid? SiteId, Guid? WebId, string GroupName)
		{
			if (GroupName != null && GroupName.Length > 255)
			{
				throw new ArgumentException("Length of parameter GroupName exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_dropPendingDistributionList");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (WebId == null)
				{
					spsqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = WebId.Value;
				}
				if (GroupName == null)
				{
					spsqlCommand.Parameters.Add("@GroupName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@GroupName", SqlDbType.NVarChar).Value = GroupName;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x0009CD18 File Offset: 0x0009AF18
		internal static SPSqlCommand proc_dropSiteMap(Guid? Id)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_dropSiteMap");
				if (Id == null)
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x0009CD9C File Offset: 0x0009AF9C
		internal static SPSqlCommand proc_dropSiteMap2(Guid? Id, Guid? DatabaseId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_dropSiteMap2");
				if (Id == null)
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
				}
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x0009CE6C File Offset: 0x0009B06C
		internal static SPSqlCommand proc_dropSiteMapCore(Guid? Id, Guid? DatabaseId, byte[] DeleteTransactionIdIn)
		{
			if (DeleteTransactionIdIn != null && DeleteTransactionIdIn.Length > 16)
			{
				throw new ArgumentException("Length of parameter DeleteTransactionIdIn exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_dropSiteMapCore");
				if (Id == null)
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
				}
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
				if (DeleteTransactionIdIn == null)
				{
					spsqlCommand.Parameters.Add("@DeleteTransactionIdIn", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DeleteTransactionIdIn", SqlDbType.VarBinary).Value = DeleteTransactionIdIn;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x0009CF88 File Offset: 0x0009B188
		internal static SPSqlCommand proc_GetAllExtensionMap(int? MapValueMask, Guid? FarmId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetAllExtensionMap");
				if (MapValueMask == null)
				{
					spsqlCommand.Parameters.Add("@MapValueMask", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MapValueMask", SqlDbType.Int).Value = MapValueMask.Value;
				}
				if (FarmId == null)
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0009D054 File Offset: 0x0009B254
		internal static SPSqlCommand proc_getCacheClusterConfigSchemaVersion()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getCacheClusterConfigSchemaVersion");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x0009D090 File Offset: 0x0009B290
		internal static SPSqlCommand proc_getCacheClusterConfigUtcTime(out SqlParameter ServerTime)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getCacheClusterConfigUtcTime");
				ServerTime = spsqlCommand.Parameters.Add("@ServerTime", SqlDbType.DateTime);
				ServerTime.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x0009D0E8 File Offset: 0x0009B2E8
		internal static SPSqlCommand proc_getCacheConfigEntries(string type)
		{
			if (type != null && type.Length > 64)
			{
				throw new ArgumentException("Length of parameter type exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getCacheConfigEntries");
				if (type == null)
				{
					spsqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = type;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x0009D174 File Offset: 0x0009B374
		internal static SPSqlCommand proc_getCacheConfigEntry(string key, string type)
		{
			if (key != null && key.Length > 320)
			{
				throw new ArgumentException("Length of parameter key exceeds specified max for the column");
			}
			if (type != null && type.Length > 64)
			{
				throw new ArgumentException("Length of parameter type exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getCacheConfigEntry");
				if (key == null)
				{
					spsqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = key;
				}
				if (type == null)
				{
					spsqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = type;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x0009D254 File Offset: 0x0009B454
		internal static SPSqlCommand proc_getContentDatabaseIds(Guid? SubscriptionId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getContentDatabaseIds");
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x0009D2D8 File Offset: 0x0009B4D8
		internal static SPSqlCommand proc_getContentDatabaseIdsWithSubscriptionName(Guid? SubscriptionId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getContentDatabaseIdsWithSubscriptionName");
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0009D35C File Offset: 0x0009B55C
		internal static SPSqlCommand proc_GetDefaultExtensionDataHost(Guid? SubscriptionId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetDefaultExtensionDataHost");
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0009D3E0 File Offset: 0x0009B5E0
		internal static SPSqlCommand proc_getDeletedEmailAliases()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getDeletedEmailAliases");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x0009D41C File Offset: 0x0009B61C
		internal static SPSqlCommand proc_getDeletedSite(Guid? ApplicationId, Guid? DatabaseId, Guid? SiteId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getDeletedSite");
				if (ApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
				}
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x0009D534 File Offset: 0x0009B734
		internal static SPSqlCommand proc_getDeletedSitesByQuery(Guid? ApplicationId, Guid? SubscriptionId, string PathLike, DateTime? DeletionTimeFrom, DateTime? DeletionTimeTo, Guid? SiteId, int? RowLimit)
		{
			if (PathLike != null && PathLike.Length > 256)
			{
				throw new ArgumentException("Length of parameter PathLike exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getDeletedSitesByQuery");
				if (ApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
				}
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
				if (PathLike == null)
				{
					spsqlCommand.Parameters.Add("@PathLike", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@PathLike", SqlDbType.NVarChar).Value = PathLike;
				}
				if (DeletionTimeFrom == null)
				{
					spsqlCommand.Parameters.Add("@DeletionTimeFrom", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DeletionTimeFrom", SqlDbType.DateTime).Value = DeletionTimeFrom.Value;
				}
				if (DeletionTimeTo == null)
				{
					spsqlCommand.Parameters.Add("@DeletionTimeTo", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DeletionTimeTo", SqlDbType.DateTime).Value = DeletionTimeTo.Value;
				}
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (RowLimit == null)
				{
					spsqlCommand.Parameters.Add("@RowLimit", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RowLimit", SqlDbType.Int).Value = RowLimit.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x0009D784 File Offset: 0x0009B984
		internal static SPSqlCommand proc_getDeletedSitesBySiteId(Guid? ApplicationId, Guid? SiteId, int? RowLimit)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getDeletedSitesBySiteId");
				if (ApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
				}
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (RowLimit == null)
				{
					spsqlCommand.Parameters.Add("@RowLimit", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RowLimit", SqlDbType.Int).Value = RowLimit.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x0009D89C File Offset: 0x0009BA9C
		internal static SPSqlCommand proc_getDeletedSitesByUrl(Guid? ApplicationId, string Path, int? RowLimit)
		{
			if (Path != null && Path.Length > 128)
			{
				throw new ArgumentException("Length of parameter Path exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getDeletedSitesByUrl");
				if (ApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
				}
				if (Path == null)
				{
					spsqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = Path;
				}
				if (RowLimit == null)
				{
					spsqlCommand.Parameters.Add("@RowLimit", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RowLimit", SqlDbType.Int).Value = RowLimit.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x0009D9BC File Offset: 0x0009BBBC
		internal static SPSqlCommand proc_getDependentObjectsByBaseClass(Guid? BaseClassId, Guid? DependeeId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getDependentObjectsByBaseClass");
				if (BaseClassId == null)
				{
					spsqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = BaseClassId.Value;
				}
				if (DependeeId == null)
				{
					spsqlCommand.Parameters.Add("@DependeeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DependeeId", SqlDbType.UniqueIdentifier).Value = DependeeId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x0009DA8C File Offset: 0x0009BC8C
		internal static SPSqlCommand proc_getDependentObjectsByBaseClass_CTE(Guid? BaseClassId, Guid? DependeeId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getDependentObjectsByBaseClass_CTE");
				if (BaseClassId == null)
				{
					spsqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = BaseClassId.Value;
				}
				if (DependeeId == null)
				{
					spsqlCommand.Parameters.Add("@DependeeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DependeeId", SqlDbType.UniqueIdentifier).Value = DependeeId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x0009DB5C File Offset: 0x0009BD5C
		internal static SPSqlCommand proc_getDiskUsedDatabases(Guid? ApplicationId, Guid? DatabaseId, Guid? SubscriptionId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getDiskUsedDatabases");
				if (ApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
				}
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x0009DC74 File Offset: 0x0009BE74
		internal static SPSqlCommand proc_getEmailEnabledListByAlias(string Alias)
		{
			if (Alias != null && Alias.Length > 128)
			{
				throw new ArgumentException("Length of parameter Alias exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getEmailEnabledListByAlias");
				if (Alias == null)
				{
					spsqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = Alias;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x0009DD04 File Offset: 0x0009BF04
		internal static SPSqlCommand proc_getEvalSites(Guid? ApplicationId, Guid? SubscriptionId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getEvalSites");
				if (ApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
				}
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x0009DDD4 File Offset: 0x0009BFD4
		internal static SPSqlCommand proc_GetExtensionMap(Guid? SiteSubscriptionId, Guid? FarmId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetExtensionMap");
				if (SiteSubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
				}
				if (FarmId == null)
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x0009DEA4 File Offset: 0x0009C0A4
		internal static SPSqlCommand proc_getFile(Guid? ObjectId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getFile");
				if (ObjectId == null)
				{
					spsqlCommand.Parameters.Add("@ObjectId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ObjectId", SqlDbType.UniqueIdentifier).Value = ObjectId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x0009DF28 File Offset: 0x0009C128
		internal static SPSqlCommand proc_getManagedPathSite(string RootHostHeader, byte? HostHeaderSiteUrlScheme)
		{
			if (RootHostHeader != null && RootHostHeader.Length > 128)
			{
				throw new ArgumentException("Length of parameter RootHostHeader exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getManagedPathSite");
				if (RootHostHeader == null)
				{
					spsqlCommand.Parameters.Add("@RootHostHeader", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RootHostHeader", SqlDbType.NVarChar).Value = RootHostHeader;
				}
				byte? b = HostHeaderSiteUrlScheme;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x0009E024 File Offset: 0x0009C224
		internal static SPSqlCommand proc_getNewObjects(long? NewestCachedVersion)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getNewObjects");
				if (NewestCachedVersion == null)
				{
					spsqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = NewestCachedVersion.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x0009E0A8 File Offset: 0x0009C2A8
		internal static SPSqlCommand proc_getNewObjectsWithCollections(long? NewestCachedVersion)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getNewObjectsWithCollections");
				if (NewestCachedVersion == null)
				{
					spsqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = NewestCachedVersion.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x0009E12C File Offset: 0x0009C32C
		internal static SPSqlCommand proc_getNewObjectsWithCollectionsCore(long? NewestCachedVersion, int? RefreshCacheFlags)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getNewObjectsWithCollectionsCore");
				if (NewestCachedVersion == null)
				{
					spsqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = NewestCachedVersion.Value;
				}
				if (RefreshCacheFlags != null)
				{
					spsqlCommand.Parameters.Add("@RefreshCacheFlags", SqlDbType.Int).Value = RefreshCacheFlags.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x0009E1DC File Offset: 0x0009C3DC
		internal static SPSqlCommand proc_getNewObjectsWithCollectionsEx(long? NewestCachedVersion, int? RefreshCacheFlags)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getNewObjectsWithCollectionsEx");
				if (NewestCachedVersion == null)
				{
					spsqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = NewestCachedVersion.Value;
				}
				if (RefreshCacheFlags != null)
				{
					spsqlCommand.Parameters.Add("@RefreshCacheFlags", SqlDbType.Int).Value = RefreshCacheFlags.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x0009E28C File Offset: 0x0009C48C
		internal static SPSqlCommand proc_getObject(Guid? Id)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getObject");
				if (Id == null)
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x0009E310 File Offset: 0x0009C510
		internal static SPSqlCommand proc_getObjectsByBaseClass(Guid? BaseClassId, Guid? ParentId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getObjectsByBaseClass");
				if (BaseClassId == null)
				{
					spsqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = BaseClassId.Value;
				}
				if (ParentId == null)
				{
					spsqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = ParentId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x0009E3E0 File Offset: 0x0009C5E0
		internal static SPSqlCommand proc_getObjectsByBaseClass_CTE(Guid? BaseClassId, Guid? ParentId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getObjectsByBaseClass_CTE");
				if (BaseClassId == null)
				{
					spsqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = BaseClassId.Value;
				}
				if (ParentId == null)
				{
					spsqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = ParentId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x0009E4B0 File Offset: 0x0009C6B0
		internal static SPSqlCommand proc_getObjectsByClass(Guid? ClassId, Guid? ParentId, string Name)
		{
			if (Name != null && Name.Length > 128)
			{
				throw new ArgumentException("Length of parameter Name exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getObjectsByClass");
				if (ClassId == null)
				{
					spsqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = ClassId.Value;
				}
				if (ParentId == null)
				{
					spsqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = ParentId.Value;
				}
				if (Name == null)
				{
					spsqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = Name;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x0009E5D4 File Offset: 0x0009C7D4
		internal static SPSqlCommand proc_getPendingDistributionListsSinceVersion(long? Version)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getPendingDistributionListsSinceVersion");
				if (Version == null)
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.BigInt).Value = Version.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x0009E658 File Offset: 0x0009C858
		internal static SPSqlCommand proc_GetProductVersions()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetProductVersions");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x0009E694 File Offset: 0x0009C894
		internal static SPSqlCommand proc_getSiteBestMatch(Guid? DatabaseId, Guid? ApplicationId, string PathSearch, int? BestMatchOffsetScope, int? CollectionType, out SqlParameter BestMatchSiteId, out SqlParameter BestMatchDatabaseId, out SqlParameter BestMatchApplicationId, out SqlParameter BestMatchOffset)
		{
			if (PathSearch != null && PathSearch.Length > 128)
			{
				throw new ArgumentException("Length of parameter PathSearch exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteBestMatch");
				if (DatabaseId != null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
				if (ApplicationId != null)
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
				}
				if (PathSearch == null)
				{
					spsqlCommand.Parameters.Add("@PathSearch", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@PathSearch", SqlDbType.NVarChar).Value = PathSearch;
				}
				if (BestMatchOffsetScope != null)
				{
					spsqlCommand.Parameters.Add("@BestMatchOffsetScope", SqlDbType.Int).Value = BestMatchOffsetScope.Value;
				}
				if (CollectionType == null)
				{
					spsqlCommand.Parameters.Add("@CollectionType", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CollectionType", SqlDbType.Int).Value = CollectionType.Value;
				}
				BestMatchSiteId = spsqlCommand.Parameters.Add("@BestMatchSiteId", SqlDbType.UniqueIdentifier);
				BestMatchSiteId.Direction = ParameterDirection.Output;
				BestMatchDatabaseId = spsqlCommand.Parameters.Add("@BestMatchDatabaseId", SqlDbType.UniqueIdentifier);
				BestMatchDatabaseId.Direction = ParameterDirection.Output;
				BestMatchApplicationId = spsqlCommand.Parameters.Add("@BestMatchApplicationId", SqlDbType.UniqueIdentifier);
				BestMatchApplicationId.Direction = ParameterDirection.Output;
				BestMatchOffset = spsqlCommand.Parameters.Add("@BestMatchOffset", SqlDbType.Int);
				BestMatchOffset.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x0009E870 File Offset: 0x0009CA70
		internal static SPSqlCommand proc_getSiteCount(Guid? DatabaseId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteCount");
				if (DatabaseId != null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x0009E8D8 File Offset: 0x0009CAD8
		internal static SPSqlCommand proc_getSiteCountBySubscriptionIdAndPathPrefix(Guid? SubscriptionId, string PathPrefix)
		{
			if (PathPrefix != null && PathPrefix.Length > 128)
			{
				throw new ArgumentException("Length of parameter PathPrefix exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteCountBySubscriptionIdAndPathPrefix");
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
				if (PathPrefix == null)
				{
					spsqlCommand.Parameters.Add("@PathPrefix", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@PathPrefix", SqlDbType.NVarChar).Value = PathPrefix;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x0009E9B0 File Offset: 0x0009CBB0
		internal static SPSqlCommand proc_getSiteIdAndZoneOfHostHeaderSite(string HostAndPath, byte? Scheme)
		{
			if (HostAndPath != null && HostAndPath.Length > 128)
			{
				throw new ArgumentException("Length of parameter HostAndPath exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteIdAndZoneOfHostHeaderSite");
				if (HostAndPath == null)
				{
					spsqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = HostAndPath;
				}
				byte? b = Scheme;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@Scheme", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Scheme", SqlDbType.TinyInt).Value = Scheme.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x0009EAAC File Offset: 0x0009CCAC
		internal static SPSqlCommand proc_getSiteIds(Guid? SubscriptionId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteIds");
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0009EB30 File Offset: 0x0009CD30
		internal static SPSqlCommand proc_getSiteInfoDatabases(Guid? ApplicationId, Guid? SubscriptionId, bool? HostHeaderIsSiteName, string PathLike, Guid? DatabaseIdStart, Guid? SiteIdStart, byte? HostHeaderSiteUrlScheme, bool? IncludeDeletedSites, bool? HostHeaderIsSiteNameExcludePath, string ExcludePathLike, byte? HostHeaderSiteUrlSchemeExcludePath)
		{
			if (PathLike != null && PathLike.Length > 256)
			{
				throw new ArgumentException("Length of parameter PathLike exceeds specified max for the column");
			}
			if (ExcludePathLike != null && ExcludePathLike.Length > 256)
			{
				throw new ArgumentException("Length of parameter ExcludePathLike exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteInfoDatabases");
				if (ApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
				}
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
				if (HostHeaderIsSiteName == null)
				{
					spsqlCommand.Parameters.Add("@HostHeaderIsSiteName", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostHeaderIsSiteName", SqlDbType.Bit).Value = HostHeaderIsSiteName.Value;
				}
				if (PathLike == null)
				{
					spsqlCommand.Parameters.Add("@PathLike", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@PathLike", SqlDbType.NVarChar).Value = PathLike;
				}
				if (DatabaseIdStart == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseIdStart", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseIdStart", SqlDbType.UniqueIdentifier).Value = DatabaseIdStart.Value;
				}
				if (SiteIdStart == null)
				{
					spsqlCommand.Parameters.Add("@SiteIdStart", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteIdStart", SqlDbType.UniqueIdentifier).Value = SiteIdStart.Value;
				}
				byte? b = HostHeaderSiteUrlScheme;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
				}
				if (IncludeDeletedSites != null)
				{
					spsqlCommand.Parameters.Add("@IncludeDeletedSites", SqlDbType.Bit).Value = IncludeDeletedSites.Value;
				}
				if (HostHeaderIsSiteNameExcludePath != null)
				{
					spsqlCommand.Parameters.Add("@HostHeaderIsSiteNameExcludePath", SqlDbType.Bit).Value = HostHeaderIsSiteNameExcludePath.Value;
				}
				if (ExcludePathLike != null)
				{
					spsqlCommand.Parameters.Add("@ExcludePathLike", SqlDbType.NVarChar).Value = ExcludePathLike;
				}
				byte? b2 = HostHeaderSiteUrlSchemeExcludePath;
				int? num2 = ((b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null);
				if (num2 != null)
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlSchemeExcludePath", SqlDbType.TinyInt).Value = HostHeaderSiteUrlSchemeExcludePath.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0009EE8C File Offset: 0x0009D08C
		internal static SPSqlCommand proc_GetSiteInfoFromAppSiteDomainPrefix(string SubscriptionName, string AppSiteDomainId, byte? Scheme)
		{
			if (SubscriptionName != null && SubscriptionName.Length > 48)
			{
				throw new ArgumentException("Length of parameter SubscriptionName exceeds specified max for the column");
			}
			if (AppSiteDomainId != null && AppSiteDomainId.Length > 6)
			{
				throw new ArgumentException("Length of parameter AppSiteDomainId exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetSiteInfoFromAppSiteDomainPrefix");
				if (SubscriptionName == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
				}
				if (AppSiteDomainId == null)
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
				}
				byte? b = Scheme;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@Scheme", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Scheme", SqlDbType.TinyInt).Value = Scheme.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x0009EFD4 File Offset: 0x0009D1D4
		internal static SPSqlCommand proc_getSiteInfoOfHostHeaderSite(string HostHeader)
		{
			if (HostHeader != null && HostHeader.Length > 128)
			{
				throw new ArgumentException("Length of parameter HostHeader exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteInfoOfHostHeaderSite");
				if (HostHeader == null)
				{
					spsqlCommand.Parameters.Add("@HostHeader", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostHeader", SqlDbType.NVarChar).Value = HostHeader;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x0009F064 File Offset: 0x0009D264
		internal static SPSqlCommand proc_getSiteMap(Guid? ApplicationId, string Path)
		{
			if (Path != null && Path.Length > 128)
			{
				throw new ArgumentException("Length of parameter Path exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteMap");
				if (ApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
				}
				if (Path == null)
				{
					spsqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = Path;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x0009F13C File Offset: 0x0009D33C
		internal static SPSqlCommand proc_getSiteMapById(Guid? SiteId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteMapById");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x0009F1C0 File Offset: 0x0009D3C0
		internal static SPSqlCommand proc_getSiteNames(Guid? ContainerId, int? ContainerType, int? CollectionType)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteNames");
				if (ContainerId == null)
				{
					spsqlCommand.Parameters.Add("@ContainerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ContainerId", SqlDbType.UniqueIdentifier).Value = ContainerId.Value;
				}
				if (ContainerType == null)
				{
					spsqlCommand.Parameters.Add("@ContainerType", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ContainerType", SqlDbType.Int).Value = ContainerType.Value;
				}
				if (CollectionType == null)
				{
					spsqlCommand.Parameters.Add("@CollectionType", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CollectionType", SqlDbType.Int).Value = CollectionType.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x0009F2D4 File Offset: 0x0009D4D4
		internal static SPSqlCommand proc_getSiteSubscriptionsInContentDB(Guid? ContentDatabaseId, bool? OnlySubsWithFunSites)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteSubscriptionsInContentDB");
				if (ContentDatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@ContentDatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ContentDatabaseId", SqlDbType.UniqueIdentifier).Value = ContentDatabaseId.Value;
				}
				if (OnlySubsWithFunSites != null)
				{
					spsqlCommand.Parameters.Add("@OnlySubsWithFunSites", SqlDbType.Bit).Value = OnlySubsWithFunSites.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x0009F384 File Offset: 0x0009D584
		internal static SPSqlCommand proc_getSiteSubscriptionsInWebApplication(Guid? WebApplicationId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteSubscriptionsInWebApplication");
				if (WebApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0009F408 File Offset: 0x0009D608
		internal static SPSqlCommand proc_getSiteSubscriptionSiteIdsInContentDatabase(Guid? ContentDatabaseId, Guid? SubscriptionId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteSubscriptionSiteIdsInContentDatabase");
				if (ContentDatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@ContentDatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ContentDatabaseId", SqlDbType.UniqueIdentifier).Value = ContentDatabaseId.Value;
				}
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0009F4D8 File Offset: 0x0009D6D8
		internal static SPSqlCommand proc_getSiteSubscriptionSiteIdsInWebApplication(Guid? WebApplicationId, Guid? SubscriptionId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteSubscriptionSiteIdsInWebApplication");
				if (WebApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
				}
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0009F5A8 File Offset: 0x0009D7A8
		internal static SPSqlCommand proc_getSiteSubscriptionsWithFundamentalDbs()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteSubscriptionsWithFundamentalDbs");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0009F5E4 File Offset: 0x0009D7E4
		internal static SPSqlCommand proc_getSiteSubset(Guid? DatabaseId, Guid? ApplicationId, int? PageSize, int? StartRow, string SortDirection, int? CollectionType)
		{
			if (SortDirection != null && SortDirection.Length > 4)
			{
				throw new ArgumentException("Length of parameter SortDirection exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSiteSubset");
				if (DatabaseId != null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
				if (ApplicationId != null)
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
				}
				if (PageSize == null)
				{
					spsqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize.Value;
				}
				if (StartRow == null)
				{
					spsqlCommand.Parameters.Add("@StartRow", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@StartRow", SqlDbType.Int).Value = StartRow.Value;
				}
				if (SortDirection == null)
				{
					spsqlCommand.Parameters.Add("@SortDirection", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SortDirection", SqlDbType.NVarChar).Value = SortDirection;
				}
				if (CollectionType == null)
				{
					spsqlCommand.Parameters.Add("@CollectionType", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CollectionType", SqlDbType.Int).Value = CollectionType.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0009F7B0 File Offset: 0x0009D9B0
		internal static SPSqlCommand proc_getSubscriptionIds()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getSubscriptionIds");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0009F7EC File Offset: 0x0009D9EC
		internal static SPSqlCommand proc_gettemplate(Guid? ObjId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_gettemplate");
				if (ObjId != null)
				{
					spsqlCommand.Parameters.Add("@ObjId", SqlDbType.UniqueIdentifier).Value = ObjId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0009F854 File Offset: 0x0009DA54
		internal static SPSqlCommand proc_GetTimerJobHistory(Guid? ServiceId, Guid? WebApplicationId, Guid? ServerId, Guid? JobId, int? JobStatus, long? MaximumId, long? MinimumId, int? MaximumRows)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetTimerJobHistory");
				if (ServiceId == null)
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
				}
				if (WebApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (JobStatus != null)
				{
					spsqlCommand.Parameters.Add("@JobStatus", SqlDbType.Int).Value = JobStatus.Value;
				}
				if (MaximumId == null)
				{
					spsqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = MaximumId.Value;
				}
				if (MinimumId == null)
				{
					spsqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = MinimumId.Value;
				}
				if (MaximumRows == null)
				{
					spsqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = MaximumRows.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0009FAC8 File Offset: 0x0009DCC8
		internal static SPSqlCommand proc_GetTimerJobHistoryEx(Guid? ServiceId, Guid? WebApplicationId, Guid? ServerId, Guid? JobId, int? JobStatus, long? MaximumId, long? MinimumId, int? MaximumRows, string DatabaseName)
		{
			if (DatabaseName != null && DatabaseName.Length > 128)
			{
				throw new ArgumentException("Length of parameter DatabaseName exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetTimerJobHistoryEx");
				if (ServiceId == null)
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
				}
				if (WebApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (JobStatus != null)
				{
					spsqlCommand.Parameters.Add("@JobStatus", SqlDbType.Int).Value = JobStatus.Value;
				}
				if (MaximumId == null)
				{
					spsqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = MaximumId.Value;
				}
				if (MinimumId == null)
				{
					spsqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = MinimumId.Value;
				}
				if (MaximumRows == null)
				{
					spsqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = MaximumRows.Value;
				}
				if (DatabaseName != null)
				{
					spsqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar).Value = DatabaseName;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x0009FD74 File Offset: 0x0009DF74
		internal static SPSqlCommand proc_GetTimerJobLastRunTime(Guid? JobId, out SqlParameter LastRunTime)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetTimerJobLastRunTime");
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				LastRunTime = spsqlCommand.Parameters.Add("@LastRunTime", SqlDbType.DateTime);
				LastRunTime.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x0009FE14 File Offset: 0x0009E014
		internal static SPSqlCommand proc_GetTimerRunningJobs(Guid? ServiceId, Guid? WebApplicationId, Guid? ServerId, Guid? JobId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetTimerRunningJobs");
				if (ServiceId == null)
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
				}
				if (WebApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x0009FF84 File Offset: 0x0009E184
		internal static SPSqlCommand proc_GetTimerScheduledJobs(Guid? ServiceId, Guid? WebApplicationId, Guid? ServerId, Guid? JobId, int? StartRow, int? MaximumRows)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetTimerScheduledJobs");
				if (ServiceId == null)
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
				}
				if (WebApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (StartRow == null)
				{
					spsqlCommand.Parameters.Add("@StartRow", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@StartRow", SqlDbType.Int).Value = StartRow.Value;
				}
				if (MaximumRows == null)
				{
					spsqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = MaximumRows.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x000A0184 File Offset: 0x0009E384
		internal static SPSqlCommand proc_GetTimerTargetInstance(Guid? JobId, Guid? TargetInstanceId, out SqlParameter Exists)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetTimerTargetInstance");
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (TargetInstanceId == null)
				{
					spsqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = TargetInstanceId.Value;
				}
				Exists = spsqlCommand.Parameters.Add("@Exists", SqlDbType.Bit);
				Exists.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x000A0270 File Offset: 0x0009E470
		internal static SPSqlCommand proc_GetTimerTargetInstanceId(Guid? JobId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetTimerTargetInstanceId");
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x000A02F4 File Offset: 0x0009E4F4
		internal static SPSqlCommand proc_GetTimerTargetInstanceState(Guid? JobId, Guid? TargetInstanceId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetTimerTargetInstanceState");
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (TargetInstanceId == null)
				{
					spsqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = TargetInstanceId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x000A03C4 File Offset: 0x0009E5C4
		internal static SPSqlCommand proc_getUrlsForSite(Guid? SiteId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getUrlsForSite");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x000A0448 File Offset: 0x0009E648
		internal static SPSqlCommand proc_GetVersion(Guid? VersionId, out SqlParameter Version)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetVersion");
				if (VersionId == null)
				{
					spsqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = VersionId.Value;
				}
				Version = spsqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 64);
				Version.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x000A04EC File Offset: 0x0009E6EC
		internal static SPSqlCommand proc_hideSiteMap(Guid? Id, Guid? DatabaseId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_hideSiteMap");
				if (Id == null)
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
				}
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x000A05BC File Offset: 0x0009E7BC
		internal static SPSqlCommand proc_insertCacheConfigEntry(string key, string type, long? version, byte[] data)
		{
			if (key != null && key.Length > 320)
			{
				throw new ArgumentException("Length of parameter key exceeds specified max for the column");
			}
			if (type != null && type.Length > 64)
			{
				throw new ArgumentException("Length of parameter type exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_insertCacheConfigEntry");
				if (key == null)
				{
					spsqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = key;
				}
				if (type == null)
				{
					spsqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = type;
				}
				if (version == null)
				{
					spsqlCommand.Parameters.Add("@version", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@version", SqlDbType.BigInt).Value = version.Value;
				}
				if (data == null)
				{
					spsqlCommand.Parameters.Add("@data", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@data", SqlDbType.VarBinary).Value = data;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x000A0728 File Offset: 0x0009E928
		internal static SPSqlCommand proc_isAppSiteDomainPrefixInUse1(Guid? SiteId, bool? ReserveIfFree, string SubscriptionName, string AppSiteDomainId)
		{
			if (SubscriptionName != null && SubscriptionName.Length > 48)
			{
				throw new ArgumentException("Length of parameter SubscriptionName exceeds specified max for the column");
			}
			if (AppSiteDomainId != null && AppSiteDomainId.Length > 6)
			{
				throw new ArgumentException("Length of parameter AppSiteDomainId exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_isAppSiteDomainPrefixInUse1");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (ReserveIfFree == null)
				{
					spsqlCommand.Parameters.Add("@ReserveIfFree", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ReserveIfFree", SqlDbType.Bit).Value = ReserveIfFree.Value;
				}
				if (SubscriptionName == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
				}
				if (AppSiteDomainId == null)
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x000A08A4 File Offset: 0x0009EAA4
		internal static SPSqlCommand proc_isAppSiteDomainPrefixInUse2(Guid? SiteId, bool? ReserveIfFree, string SubscriptionName, string AppSiteDomainId, out SPStoredProceduresConfig.tvpSiteUrls2 SiteUrls)
		{
			if (SubscriptionName != null && SubscriptionName.Length > 48)
			{
				throw new ArgumentException("Length of parameter SubscriptionName exceeds specified max for the column");
			}
			if (AppSiteDomainId != null && AppSiteDomainId.Length > 6)
			{
				throw new ArgumentException("Length of parameter AppSiteDomainId exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_isAppSiteDomainPrefixInUse2");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (ReserveIfFree == null)
				{
					spsqlCommand.Parameters.Add("@ReserveIfFree", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ReserveIfFree", SqlDbType.Bit).Value = ReserveIfFree.Value;
				}
				if (SubscriptionName == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
				}
				if (AppSiteDomainId == null)
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
				}
				SiteUrls = new SPStoredProceduresConfig.tvpSiteUrls2(spsqlCommand, "@SiteUrls");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x000A0A2C File Offset: 0x0009EC2C
		internal static SPSqlCommand proc_markForDeletionEmailEnabledList(Guid? SiteId, Guid? WebId, Guid? ListId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_markForDeletionEmailEnabledList");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (WebId == null)
				{
					spsqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = WebId.Value;
				}
				if (ListId == null)
				{
					spsqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = ListId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x000A0B44 File Offset: 0x0009ED44
		internal static SPSqlCommand proc_markForDeletionEmailEnabledListsBySite(Guid? SiteId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_markForDeletionEmailEnabledListsBySite");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x000A0BC8 File Offset: 0x0009EDC8
		internal static SPSqlCommand proc_markForDeletionEmailEnabledListsByWeb(Guid? SiteId, Guid? WebId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_markForDeletionEmailEnabledListsByWeb");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (WebId == null)
				{
					spsqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = WebId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x000A0C98 File Offset: 0x0009EE98
		internal static SPSqlCommand proc_moveSitesToDatabase(out SPStoredProceduresConfig.tvpArrayOfGuids SiteIds, Guid? SourceDatabaseId, Guid? DestinationDatabaseId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_moveSitesToDatabase");
				SiteIds = new SPStoredProceduresConfig.tvpArrayOfGuids(spsqlCommand, "@SiteIds");
				if (SourceDatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@SourceDatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SourceDatabaseId", SqlDbType.UniqueIdentifier).Value = SourceDatabaseId.Value;
				}
				if (DestinationDatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DestinationDatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DestinationDatabaseId", SqlDbType.UniqueIdentifier).Value = DestinationDatabaseId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x000A0D74 File Offset: 0x0009EF74
		internal static SPSqlCommand proc_putClass(Guid? Id, Guid? BaseClassId, string FullName)
		{
			if (FullName != null && FullName.Length > 256)
			{
				throw new ArgumentException("Length of parameter FullName exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_putClass");
				if (Id == null)
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
				}
				if (BaseClassId == null)
				{
					spsqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = BaseClassId.Value;
				}
				if (FullName == null)
				{
					spsqlCommand.Parameters.Add("@FullName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@FullName", SqlDbType.NVarChar).Value = FullName;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x000A0E98 File Offset: 0x0009F098
		internal static SPSqlCommand proc_putDeletedSiteMap(Guid? ApplicationId, Guid? DatabaseId, Guid? SiteId, Guid? SubscriptionId, string Path, byte? Pairing, string RedirectUrl, bool? HostHeaderIsSiteName, DateTime? DeletionTime, string SubscriptionName, string AppSiteDomainId, out SPStoredProceduresConfig.tvpSiteUrls2 SiteUrls)
		{
			if (Path != null && Path.Length > 128)
			{
				throw new ArgumentException("Length of parameter Path exceeds specified max for the column");
			}
			if (RedirectUrl != null && RedirectUrl.Length > 512)
			{
				throw new ArgumentException("Length of parameter RedirectUrl exceeds specified max for the column");
			}
			if (SubscriptionName != null && SubscriptionName.Length > 48)
			{
				throw new ArgumentException("Length of parameter SubscriptionName exceeds specified max for the column");
			}
			if (AppSiteDomainId != null && AppSiteDomainId.Length > 6)
			{
				throw new ArgumentException("Length of parameter AppSiteDomainId exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_putDeletedSiteMap");
				if (ApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
				}
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
				if (Path == null)
				{
					spsqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = Path;
				}
				byte? b = Pairing;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@Pairing", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Pairing", SqlDbType.TinyInt).Value = Pairing.Value;
				}
				if (RedirectUrl == null)
				{
					spsqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = RedirectUrl;
				}
				if (HostHeaderIsSiteName == null)
				{
					spsqlCommand.Parameters.Add("@HostHeaderIsSiteName", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostHeaderIsSiteName", SqlDbType.Bit).Value = HostHeaderIsSiteName.Value;
				}
				if (DeletionTime == null)
				{
					spsqlCommand.Parameters.Add("@DeletionTime", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DeletionTime", SqlDbType.DateTime).Value = DeletionTime.Value;
				}
				if (SubscriptionName == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
				}
				if (AppSiteDomainId == null)
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
				}
				SiteUrls = new SPStoredProceduresConfig.tvpSiteUrls2(spsqlCommand, "@SiteUrls");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x000A126C File Offset: 0x0009F46C
		internal static SPSqlCommand proc_putDependency(Guid? ObjectId, Guid? DependantId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_putDependency");
				if (ObjectId == null)
				{
					spsqlCommand.Parameters.Add("@ObjectId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ObjectId", SqlDbType.UniqueIdentifier).Value = ObjectId.Value;
				}
				if (DependantId == null)
				{
					spsqlCommand.Parameters.Add("@DependantId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DependantId", SqlDbType.UniqueIdentifier).Value = DependantId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x000A133C File Offset: 0x0009F53C
		internal static SPSqlCommand proc_putDistributionListToDelete(string Alias)
		{
			if (Alias != null && Alias.Length > 128)
			{
				throw new ArgumentException("Length of parameter Alias exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_putDistributionListToDelete");
				if (Alias == null)
				{
					spsqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = Alias;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010FB RID: 4347 RVA: 0x000A13CC File Offset: 0x0009F5CC
		internal static SPSqlCommand proc_putEmailEnabledList(string Alias, Guid? SiteId, Guid? WebId, Guid? ListId)
		{
			if (Alias != null && Alias.Length > 128)
			{
				throw new ArgumentException("Length of parameter Alias exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_putEmailEnabledList");
				if (Alias == null)
				{
					spsqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = Alias;
				}
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (WebId == null)
				{
					spsqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = WebId.Value;
				}
				if (ListId == null)
				{
					spsqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = ListId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x000A1544 File Offset: 0x0009F744
		internal static SPSqlCommand proc_putFileSegment(Guid? ObjectId, byte[] Bytes, int? Offset)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_putFileSegment");
				if (ObjectId == null)
				{
					spsqlCommand.Parameters.Add("@ObjectId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ObjectId", SqlDbType.UniqueIdentifier).Value = ObjectId.Value;
				}
				if (Bytes == null)
				{
					spsqlCommand.Parameters.Add("@Bytes", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Bytes", SqlDbType.VarBinary).Value = Bytes;
				}
				if (Offset == null)
				{
					spsqlCommand.Parameters.Add("@Offset", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Offset", SqlDbType.Int).Value = Offset.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x000A164C File Offset: 0x0009F84C
		internal static SPSqlCommand proc_putObject(Guid? Id, Guid? ParentId, Guid? ClassId, string Name, int? Status, long? Version, string Properties, bool? AutoResolveMissingTypes, out SqlParameter ExistingObject, out SqlParameter NewVersion)
		{
			if (Name != null && Name.Length > 128)
			{
				throw new ArgumentException("Length of parameter Name exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_putObject");
				if (Id == null)
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
				}
				if (ParentId == null)
				{
					spsqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = ParentId.Value;
				}
				if (ClassId == null)
				{
					spsqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = ClassId.Value;
				}
				if (Name == null)
				{
					spsqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = Name;
				}
				if (Status == null)
				{
					spsqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = Status.Value;
				}
				if (Version == null)
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.BigInt).Value = Version.Value;
				}
				if (Properties == null)
				{
					spsqlCommand.Parameters.Add("@Properties", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Properties", SqlDbType.NVarChar).Value = Properties;
				}
				if (AutoResolveMissingTypes == null)
				{
					spsqlCommand.Parameters.Add("@AutoResolveMissingTypes", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AutoResolveMissingTypes", SqlDbType.Bit).Value = AutoResolveMissingTypes.Value;
				}
				ExistingObject = spsqlCommand.Parameters.Add("@ExistingObject", SqlDbType.UniqueIdentifier);
				ExistingObject.Direction = ParameterDirection.Output;
				NewVersion = spsqlCommand.Parameters.Add("@NewVersion", SqlDbType.BigInt);
				NewVersion.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x000A1914 File Offset: 0x0009FB14
		internal static SPSqlCommand proc_putObjectTVP(Guid? Id, Guid? ParentId, Guid? ClassId, string Name, int? Status, long? Version, string Properties, bool? AutoResolveMissingTypes, out SPStoredProceduresConfig.tvpArrayOfGuids DependencyIdData, Guid? DependantId, out SqlParameter ExistingObject, out SqlParameter NewVersion, out SqlParameter PutObjectReturnValue, out SqlParameter PutDepReturnValue)
		{
			if (Name != null && Name.Length > 128)
			{
				throw new ArgumentException("Length of parameter Name exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_putObjectTVP");
				if (Id == null)
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
				}
				if (ParentId == null)
				{
					spsqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = ParentId.Value;
				}
				if (ClassId == null)
				{
					spsqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = ClassId.Value;
				}
				if (Name == null)
				{
					spsqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = Name;
				}
				if (Status == null)
				{
					spsqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = Status.Value;
				}
				if (Version == null)
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.BigInt).Value = Version.Value;
				}
				if (Properties == null)
				{
					spsqlCommand.Parameters.Add("@Properties", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Properties", SqlDbType.NVarChar).Value = Properties;
				}
				if (AutoResolveMissingTypes == null)
				{
					spsqlCommand.Parameters.Add("@AutoResolveMissingTypes", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AutoResolveMissingTypes", SqlDbType.Bit).Value = AutoResolveMissingTypes.Value;
				}
				DependencyIdData = new SPStoredProceduresConfig.tvpArrayOfGuids(spsqlCommand, "@DependencyIdData");
				if (DependantId == null)
				{
					spsqlCommand.Parameters.Add("@DependantId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DependantId", SqlDbType.UniqueIdentifier).Value = DependantId.Value;
				}
				ExistingObject = spsqlCommand.Parameters.Add("@ExistingObject", SqlDbType.UniqueIdentifier);
				ExistingObject.Direction = ParameterDirection.Output;
				NewVersion = spsqlCommand.Parameters.Add("@NewVersion", SqlDbType.BigInt);
				NewVersion.Direction = ParameterDirection.Output;
				PutObjectReturnValue = spsqlCommand.Parameters.Add("@PutObjectReturnValue", SqlDbType.Int);
				PutObjectReturnValue.Direction = ParameterDirection.Output;
				PutDepReturnValue = spsqlCommand.Parameters.Add("@PutDepReturnValue", SqlDbType.Int);
				PutDepReturnValue.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x000A1C6C File Offset: 0x0009FE6C
		internal static SPSqlCommand proc_putPendingDistributionList(Guid? SiteId, Guid? WebId, string GroupName, string ModifiedBy)
		{
			if (GroupName != null && GroupName.Length > 255)
			{
				throw new ArgumentException("Length of parameter GroupName exceeds specified max for the column");
			}
			if (ModifiedBy != null && ModifiedBy.Length > 255)
			{
				throw new ArgumentException("Length of parameter ModifiedBy exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_putPendingDistributionList");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (WebId == null)
				{
					spsqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = WebId.Value;
				}
				if (GroupName == null)
				{
					spsqlCommand.Parameters.Add("@GroupName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@GroupName", SqlDbType.NVarChar).Value = GroupName;
				}
				if (ModifiedBy == null)
				{
					spsqlCommand.Parameters.Add("@ModifiedBy", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ModifiedBy", SqlDbType.NVarChar).Value = ModifiedBy;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x000A1DF0 File Offset: 0x0009FFF0
		internal static SPSqlCommand proc_putSiteMap(Guid? ApplicationId, Guid? DatabaseId, Guid? SiteId, Guid? SubscriptionId, string Path, byte? Pairing, string RedirectUrl, bool? HostHeaderIsSiteName, bool? ResyncMode, string SubscriptionName, string AppSiteDomainId, out SPStoredProceduresConfig.tvpSiteUrls2 SiteUrls, out SqlParameter CurrentDatabaseSiteCount)
		{
			if (Path != null && Path.Length > 128)
			{
				throw new ArgumentException("Length of parameter Path exceeds specified max for the column");
			}
			if (RedirectUrl != null && RedirectUrl.Length > 512)
			{
				throw new ArgumentException("Length of parameter RedirectUrl exceeds specified max for the column");
			}
			if (SubscriptionName != null && SubscriptionName.Length > 48)
			{
				throw new ArgumentException("Length of parameter SubscriptionName exceeds specified max for the column");
			}
			if (AppSiteDomainId != null && AppSiteDomainId.Length > 6)
			{
				throw new ArgumentException("Length of parameter AppSiteDomainId exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_putSiteMap");
				if (ApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
				}
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
				if (Path == null)
				{
					spsqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = Path;
				}
				byte? b = Pairing;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@Pairing", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Pairing", SqlDbType.TinyInt).Value = Pairing.Value;
				}
				if (RedirectUrl == null)
				{
					spsqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = RedirectUrl;
				}
				if (HostHeaderIsSiteName == null)
				{
					spsqlCommand.Parameters.Add("@HostHeaderIsSiteName", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostHeaderIsSiteName", SqlDbType.Bit).Value = HostHeaderIsSiteName.Value;
				}
				if (ResyncMode == null)
				{
					spsqlCommand.Parameters.Add("@ResyncMode", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ResyncMode", SqlDbType.Bit).Value = ResyncMode.Value;
				}
				if (SubscriptionName == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
				}
				if (AppSiteDomainId == null)
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
				}
				SiteUrls = new SPStoredProceduresConfig.tvpSiteUrls2(spsqlCommand, "@SiteUrls");
				CurrentDatabaseSiteCount = spsqlCommand.Parameters.Add("@CurrentDatabaseSiteCount", SqlDbType.Int);
				CurrentDatabaseSiteCount.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x000A21E0 File Offset: 0x000A03E0
		internal static SPSqlCommand proc_RefreshAllTimerLocks(Guid? ServerId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_RefreshAllTimerLocks");
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x000A2264 File Offset: 0x000A0464
		internal static SPSqlCommand proc_RegisterProductVersion(Guid? ServerId, string Product, string Version, string PatchableUnit, string PatchableUnitName, string PatchName, string PatchUrl, int? Flags, string CustomData)
		{
			if (Product != null && Product.Length > 1023)
			{
				throw new ArgumentException("Length of parameter Product exceeds specified max for the column");
			}
			if (Version != null && Version.Length > 64)
			{
				throw new ArgumentException("Length of parameter Version exceeds specified max for the column");
			}
			if (PatchableUnit != null && PatchableUnit.Length > 1023)
			{
				throw new ArgumentException("Length of parameter PatchableUnit exceeds specified max for the column");
			}
			if (PatchableUnitName != null && PatchableUnitName.Length > 1023)
			{
				throw new ArgumentException("Length of parameter PatchableUnitName exceeds specified max for the column");
			}
			if (PatchName != null && PatchName.Length > 1023)
			{
				throw new ArgumentException("Length of parameter PatchName exceeds specified max for the column");
			}
			if (PatchUrl != null && PatchUrl.Length > 260)
			{
				throw new ArgumentException("Length of parameter PatchUrl exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_RegisterProductVersion");
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (Product == null)
				{
					spsqlCommand.Parameters.Add("@Product", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Product", SqlDbType.NVarChar).Value = Product;
				}
				if (Version == null)
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar).Value = Version;
				}
				if (PatchableUnit != null)
				{
					spsqlCommand.Parameters.Add("@PatchableUnit", SqlDbType.NVarChar).Value = PatchableUnit;
				}
				if (PatchableUnitName != null)
				{
					spsqlCommand.Parameters.Add("@PatchableUnitName", SqlDbType.NVarChar).Value = PatchableUnitName;
				}
				if (PatchName != null)
				{
					spsqlCommand.Parameters.Add("@PatchName", SqlDbType.NVarChar).Value = PatchName;
				}
				if (PatchUrl != null)
				{
					spsqlCommand.Parameters.Add("@PatchUrl", SqlDbType.NVarChar).Value = PatchUrl;
				}
				if (Flags != null)
				{
					spsqlCommand.Parameters.Add("@Flags", SqlDbType.Int).Value = Flags.Value;
				}
				if (CustomData != null)
				{
					spsqlCommand.Parameters.Add("@CustomData", SqlDbType.NVarChar).Value = CustomData;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001103 RID: 4355 RVA: 0x000A24C8 File Offset: 0x000A06C8
		internal static SPSqlCommand proc_removeAppSiteDomainPrefix(string SubscriptionName, string AppSiteDomainId)
		{
			if (SubscriptionName != null && SubscriptionName.Length > 48)
			{
				throw new ArgumentException("Length of parameter SubscriptionName exceeds specified max for the column");
			}
			if (AppSiteDomainId != null && AppSiteDomainId.Length > 6)
			{
				throw new ArgumentException("Length of parameter AppSiteDomainId exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_removeAppSiteDomainPrefix");
				if (SubscriptionName == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
				}
				if (AppSiteDomainId == null)
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001104 RID: 4356 RVA: 0x000A25A4 File Offset: 0x000A07A4
		internal static SPSqlCommand proc_removeUrlFromSite(Guid? SiteId, string HostAndPath, byte? HostHeaderSiteUrlScheme)
		{
			if (HostAndPath != null && HostAndPath.Length > 128)
			{
				throw new ArgumentException("Length of parameter HostAndPath exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_removeUrlFromSite");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (HostAndPath == null)
				{
					spsqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = HostAndPath;
				}
				byte? b = HostHeaderSiteUrlScheme;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x000A26EC File Offset: 0x000A08EC
		internal static SPSqlCommand proc_renameSiteMap(Guid? SiteId, string Path, byte? HostHeaderSiteUrlScheme)
		{
			if (Path != null && Path.Length > 128)
			{
				throw new ArgumentException("Length of parameter Path exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_renameSiteMap");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (Path == null)
				{
					spsqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = Path;
				}
				byte? b = HostHeaderSiteUrlScheme;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x000A2834 File Offset: 0x000A0A34
		internal static SPSqlCommand proc_ResetExtensionMap(Guid? SiteSubscriptionId, Guid? DatabaseId, int? MapValue)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ResetExtensionMap");
				if (SiteSubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
				}
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
				if (MapValue == null)
				{
					spsqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = MapValue.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x000A294C File Offset: 0x000A0B4C
		internal static SPSqlCommand proc_ResetExtensionMapV2(Guid? SiteSubscriptionId, Guid? DatabaseId, int? MapValue)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ResetExtensionMapV2");
				if (SiteSubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
				}
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
				if (MapValue == null)
				{
					spsqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = MapValue.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x000A2A64 File Offset: 0x000A0C64
		internal static SPSqlCommand proc_RestoreExtensionMap(Guid? DatabaseId, string InsertQuery)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_RestoreExtensionMap");
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
				if (InsertQuery == null)
				{
					spsqlCommand.Parameters.Add("@InsertQuery", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InsertQuery", SqlDbType.NVarChar).Value = InsertQuery;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x000A2B24 File Offset: 0x000A0D24
		internal static SPSqlCommand proc_ScheduleTimerJob(Guid? ServiceId, Guid? WebApplicationId, Guid? ServerId, Guid? JobId, DateTime? StartTime)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ScheduleTimerJob");
				if (ServiceId == null)
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
				}
				if (WebApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (StartTime == null)
				{
					spsqlCommand.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = StartTime.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x000A2CDC File Offset: 0x000A0EDC
		internal static SPSqlCommand proc_SetAppSiteDomainPrefix(Guid? SiteId, string SubscriptionName, bool? CreateNewIfExists, string AppSiteDomainId, out SqlParameter NewAppSiteDomainId)
		{
			if (SubscriptionName != null && SubscriptionName.Length > 48)
			{
				throw new ArgumentException("Length of parameter SubscriptionName exceeds specified max for the column");
			}
			if (AppSiteDomainId != null && AppSiteDomainId.Length > 6)
			{
				throw new ArgumentException("Length of parameter AppSiteDomainId exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_SetAppSiteDomainPrefix");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (SubscriptionName == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
				}
				if (CreateNewIfExists == null)
				{
					spsqlCommand.Parameters.Add("@CreateNewIfExists", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CreateNewIfExists", SqlDbType.Bit).Value = CreateNewIfExists.Value;
				}
				if (AppSiteDomainId == null)
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
				}
				NewAppSiteDomainId = spsqlCommand.Parameters.Add("@NewAppSiteDomainId", SqlDbType.VarChar, 6);
				NewAppSiteDomainId.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x000A2E74 File Offset: 0x000A1074
		internal static SPSqlCommand proc_SetExtensionMap(Guid? SiteSubscriptionId, Guid? DatabaseId, int? MapValue)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_SetExtensionMap");
				if (SiteSubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
				}
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
				if (MapValue == null)
				{
					spsqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = MapValue.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x000A2F8C File Offset: 0x000A118C
		internal static SPSqlCommand proc_SetExtensionMapV2(Guid? SiteSubscriptionId, Guid? DatabaseId, int? MapValue)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_SetExtensionMapV2");
				if (SiteSubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
				}
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
				if (MapValue == null)
				{
					spsqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = MapValue.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x000A30A4 File Offset: 0x000A12A4
		internal static SPSqlCommand proc_setSourceSiteId(Guid? SiteId, Guid? SourceSiteId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_setSourceSiteId");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (SourceSiteId == null)
				{
					spsqlCommand.Parameters.Add("@SourceSiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SourceSiteId", SqlDbType.UniqueIdentifier).Value = SourceSiteId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x000A3174 File Offset: 0x000A1374
		internal static SPSqlCommand proc_setSubscription(Guid? SiteId, Guid? SubscriptionId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_setSubscription");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x000A3244 File Offset: 0x000A1444
		internal static SPSqlCommand proc_setSubscriptionName(Guid? SubscriptionId, string SubscriptionName)
		{
			if (SubscriptionName != null && SubscriptionName.Length > 48)
			{
				throw new ArgumentException("Length of parameter SubscriptionName exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_setSubscriptionName");
				if (SubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
				}
				if (SubscriptionName == null)
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x000A331C File Offset: 0x000A151C
		internal static SPSqlCommand proc_SetUrlZoneForDeletedSite(Guid? SiteId, string HostAndPath, byte? HostHeaderSiteUrlScheme, byte? UrlZone, Guid? DatabaseId)
		{
			if (HostAndPath != null && HostAndPath.Length > 128)
			{
				throw new ArgumentException("Length of parameter HostAndPath exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_SetUrlZoneForDeletedSite");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (HostAndPath == null)
				{
					spsqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = HostAndPath;
				}
				byte? b = HostHeaderSiteUrlScheme;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
				}
				byte? b2 = UrlZone;
				int? num2 = ((b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null);
				if (num2 == null)
				{
					spsqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = UrlZone.Value;
				}
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x000A3528 File Offset: 0x000A1728
		internal static SPSqlCommand proc_SetVersion(Guid? VersionId, string Version)
		{
			if (Version != null && Version.Length > 64)
			{
				throw new ArgumentException("Length of parameter Version exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_SetVersion");
				if (VersionId == null)
				{
					spsqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = VersionId.Value;
				}
				if (Version == null)
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar).Value = Version;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x000A3600 File Offset: 0x000A1800
		internal static SPSqlCommand proc_setZoneForUrl(Guid? SiteId, string HostAndPath, byte? HostHeaderSiteUrlScheme, byte? UrlZone)
		{
			if (HostAndPath != null && HostAndPath.Length > 128)
			{
				throw new ArgumentException("Length of parameter HostAndPath exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_setZoneForUrl");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
				if (HostAndPath == null)
				{
					spsqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = HostAndPath;
				}
				byte? b = HostHeaderSiteUrlScheme;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
				}
				byte? b2 = UrlZone;
				int? num2 = ((b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null);
				if (num2 == null)
				{
					spsqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = UrlZone.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x000A37C4 File Offset: 0x000A19C4
		internal static SPSqlCommand proc_SiteExists(Guid? SiteId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_SiteExists");
				if (SiteId == null)
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x000A3848 File Offset: 0x000A1A48
		internal static SPSqlCommand proc_StartTimerRunningJob(Guid? ServiceId, Guid? VirtualServerId, Guid? JobId, string JobTitle, Guid? ServerId, int? TargetCount, out SqlParameter CurrentTarget)
		{
			if (JobTitle != null && JobTitle.Length > 255)
			{
				throw new ArgumentException("Length of parameter JobTitle exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_StartTimerRunningJob");
				if (ServiceId == null)
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
				}
				if (VirtualServerId == null)
				{
					spsqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = VirtualServerId.Value;
				}
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (JobTitle == null)
				{
					spsqlCommand.Parameters.Add("@JobTitle", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobTitle", SqlDbType.NVarChar).Value = JobTitle;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (TargetCount == null)
				{
					spsqlCommand.Parameters.Add("@TargetCount", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@TargetCount", SqlDbType.Int).Value = TargetCount.Value;
				}
				CurrentTarget = spsqlCommand.Parameters.Add("@CurrentTarget", SqlDbType.Int);
				CurrentTarget.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x000A3A70 File Offset: 0x000A1C70
		internal static SPSqlCommand proc_unhideSiteMap(Guid? Id, Guid? DatabaseId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_unhideSiteMap");
				if (Id == null)
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
				}
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x000A3B40 File Offset: 0x000A1D40
		internal static SPSqlCommand proc_updateCacheConfigEntry(string key, string type, long? version, byte[] data)
		{
			if (key != null && key.Length > 320)
			{
				throw new ArgumentException("Length of parameter key exceeds specified max for the column");
			}
			if (type != null && type.Length > 64)
			{
				throw new ArgumentException("Length of parameter type exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_updateCacheConfigEntry");
				if (key == null)
				{
					spsqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = key;
				}
				if (type == null)
				{
					spsqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = type;
				}
				if (version == null)
				{
					spsqlCommand.Parameters.Add("@version", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@version", SqlDbType.BigInt).Value = version.Value;
				}
				if (data == null)
				{
					spsqlCommand.Parameters.Add("@data", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@data", SqlDbType.VarBinary).Value = data;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x000A3CAC File Offset: 0x000A1EAC
		internal static SPSqlCommand proc_UpdateDatabaseDefaultOptions()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_UpdateDatabaseDefaultOptions");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x000A3CE8 File Offset: 0x000A1EE8
		internal static SPSqlCommand proc_UpdateStatistics()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_UpdateStatistics");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x000A3D24 File Offset: 0x000A1F24
		internal static SPSqlCommand proc_UpdateStatisticsForProjectServer()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_UpdateStatisticsForProjectServer");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x000A3D60 File Offset: 0x000A1F60
		internal static SPSqlCommand proc_UpdateStatisticsInternal()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_UpdateStatisticsInternal");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x000A3D9C File Offset: 0x000A1F9C
		internal static SPSqlCommand proc_UpdateTimerRunningJobProgress(Guid? ServiceId, Guid? VirtualServerId, Guid? JobId, Guid? ServerId, int? CurrentTargetPercentDone)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_UpdateTimerRunningJobProgress");
				if (ServiceId == null)
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
				}
				if (VirtualServerId == null)
				{
					spsqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = VirtualServerId.Value;
				}
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (CurrentTargetPercentDone == null)
				{
					spsqlCommand.Parameters.Add("@CurrentTargetPercentDone", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CurrentTargetPercentDone", SqlDbType.Int).Value = CurrentTargetPercentDone.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x000A3F54 File Offset: 0x000A2154
		internal static SPSqlCommand proc_UpdateTimerRunningJobStatus(Guid? JobId, Guid? ServerId, int? NewStatus, int? OldStatus)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_UpdateTimerRunningJobStatus");
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (NewStatus == null)
				{
					spsqlCommand.Parameters.Add("@NewStatus", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@NewStatus", SqlDbType.Int).Value = NewStatus.Value;
				}
				if (OldStatus == null)
				{
					spsqlCommand.Parameters.Add("@OldStatus", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@OldStatus", SqlDbType.Int).Value = OldStatus.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x000A40C0 File Offset: 0x000A22C0
		internal static SPSqlCommand proc_UpdateTimerRunningJobTarget(Guid? ServiceId, Guid? VirtualServerId, Guid? JobId, Guid? ServerId, int? CurrentTarget)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_UpdateTimerRunningJobTarget");
				if (ServiceId == null)
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
				}
				if (VirtualServerId == null)
				{
					spsqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = VirtualServerId.Value;
				}
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (CurrentTarget == null)
				{
					spsqlCommand.Parameters.Add("@CurrentTarget", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CurrentTarget", SqlDbType.Int).Value = CurrentTarget.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x000A4278 File Offset: 0x000A2478
		internal static SPSqlCommand proc_UpdateTimerTargetInstanceState(Guid? JobId, Guid? TargetInstanceId, byte[] State)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_UpdateTimerTargetInstanceState");
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (TargetInstanceId == null)
				{
					spsqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = TargetInstanceId.Value;
				}
				if (State == null)
				{
					spsqlCommand.Parameters.Add("@State", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@State", SqlDbType.VarBinary).Value = State;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x04000A7E RID: 2686
		private static Dictionary<string, List<StoredProcedureParameterInfo>> s_procs;

		// Token: 0x04000A7F RID: 2687
		private static object s_Lock = new object();

		// Token: 0x0200013F RID: 319
		internal class tvpArrayOfGuids
		{
			// Token: 0x0600111F RID: 4383 RVA: 0x000A4380 File Offset: 0x000A2580
			internal tvpArrayOfGuids(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("Config").TVPs["tvpArrayOfGuids"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x06001120 RID: 4384 RVA: 0x000A43B4 File Offset: 0x000A25B4
			internal void Add(Guid GuidValue)
			{
				this.m_data.Rows.Add(new object[] { GuidValue });
			}

			// Token: 0x04000A80 RID: 2688
			private DataTable m_data;
		}

		// Token: 0x02000140 RID: 320
		internal class tvpSiteUrls2
		{
			// Token: 0x06001121 RID: 4385 RVA: 0x000A43E3 File Offset: 0x000A25E3
			internal tvpSiteUrls2(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("Config").TVPs["tvpSiteUrls2"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x06001122 RID: 4386 RVA: 0x000A4418 File Offset: 0x000A2618
			internal void Add(string HostHeader, string Scheme, byte UrlZone, string AppSiteDomainId)
			{
				if (HostHeader != null && HostHeader.Length > 128)
				{
					throw new ArgumentException("Length of parameter HostHeader exceeds specified max for the column");
				}
				if (Scheme != null && Scheme.Length > 5)
				{
					throw new ArgumentException("Length of parameter Scheme exceeds specified max for the column");
				}
				if (AppSiteDomainId != null && AppSiteDomainId.Length > 6)
				{
					throw new ArgumentException("Length of parameter AppSiteDomainId exceeds specified max for the column");
				}
				this.m_data.Rows.Add(new object[] { HostHeader, Scheme, UrlZone, AppSiteDomainId });
			}

			// Token: 0x04000A81 RID: 2689
			private DataTable m_data;
		}
	}
}
