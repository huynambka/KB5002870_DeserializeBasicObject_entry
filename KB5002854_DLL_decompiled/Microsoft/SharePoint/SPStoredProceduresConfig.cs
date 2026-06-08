using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint;

internal static class SPStoredProceduresConfig
{
	internal class tvpArrayOfGuids
	{
		private DataTable m_data;

		internal tvpArrayOfGuids(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("Config").TVPs["tvpArrayOfGuids"].BindToSqlCommand(cmd, fieldName);
		}

		internal void Add(Guid GuidValue)
		{
			m_data.Rows.Add(GuidValue);
		}
	}

	internal class tvpSiteUrls2
	{
		private DataTable m_data;

		internal tvpSiteUrls2(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("Config").TVPs["tvpSiteUrls2"].BindToSqlCommand(cmd, fieldName);
		}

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
			m_data.Rows.Add(HostHeader, Scheme, UrlZone, AppSiteDomainId);
		}
	}

	private static Dictionary<string, List<StoredProcedureParameterInfo>> s_procs;

	private static object s_Lock;

	internal static void Ensure()
	{
	}

	static SPStoredProceduresConfig()
	{
		s_Lock = new object();
		Init("Config");
	}

	private static void GetStoredProceduresBatch0(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AddTimerJobHistory", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationName", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobTitle", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerName", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Status", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@StartTime", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@EndTime", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseName", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorMessage", SqlDbType.NVarChar, 1000, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AddTimerLockForJob", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LockTimeout", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LockStatus", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LockExpiredServerId", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AddTimerTargetInstance", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TargetInstanceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_addUrlToDeletedSite", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostAndPath", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UrlZone", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_addUrlToSite", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostAndPath", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UrlZone", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@NewAppSiteDomainId", SqlDbType.VarChar, 6, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_CheckDatabaseConsistency", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_checkSubscriptionIdExistsInContentDB", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_checkSubscriptionIdExistsInFarm", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_checkSubscriptionIdExistsInWebApplication", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ClearProductVersions", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
	}

	private static void GetStoredProceduresBatch1(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_CompleteTimerRunningJob", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VirtualServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Status", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_createNewAppSiteDomainId", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Reserve", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_createNewAppSiteDomainIds", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Count", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppSiteDomainIds", SqlDbType.NVarChar, -1, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_DefragmentIndices", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_DeleteAllMarkedTimerLocks", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LockTimeout", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_DeleteAllTimerLocksAndRunningJobs", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@KeepPauseJobs", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_deleteCacheConfigEntries", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@type", SqlDbType.NVarChar, 64, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_deleteCacheConfigEntry", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@key", SqlDbType.NVarChar, 320, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@type", SqlDbType.NVarChar, 64, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@version", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_DeleteExtensionMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_DeleteNonPausedJobsAfterException", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
	}

	private static void GetStoredProceduresBatch2(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_DeleteOldTimerJobHistory", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DeleteBeforeDate", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_DeleteOldTimerJobHistoryByRows", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TargetRowCount", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_DeleteScheduledJob", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_DeleteTimerLockForJob", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MarkOnly", SqlDbType.Bit, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_DeleteTimerRunningJobs", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VirtualServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_DeleteTimerTargetInstance", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TargetInstanceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Exists", SqlDbType.Bit, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_DeleteTimerTargetInstances", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_dropClass", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ClassId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_dropEmailEnabledList", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ListId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_dropEmailEnabledListByAlias", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Alias", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
	}

	private static void GetStoredProceduresBatch3(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_dropEmailEnabledListsByWeb", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_dropObject", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_dropPendingDistributionList", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@GroupName", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_dropSiteMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_dropSiteMap2", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_dropSiteMapCore", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DeleteTransactionIdIn", SqlDbType.VarBinary, 16, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetAllExtensionMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MapValueMask", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getCacheClusterConfigSchemaVersion", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getCacheClusterConfigUtcTime", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerTime", SqlDbType.DateTime, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getCacheConfigEntries", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@type", SqlDbType.NVarChar, 64, output: false, hasDefault: false));
	}

	private static void GetStoredProceduresBatch4(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getCacheConfigEntry", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@key", SqlDbType.NVarChar, 320, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@type", SqlDbType.NVarChar, 64, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getContentDatabaseIds", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getContentDatabaseIdsWithSubscriptionName", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetDefaultExtensionDataHost", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getDeletedEmailAliases", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getDeletedSite", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getDeletedSitesByQuery", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PathLike", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DeletionTimeFrom", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DeletionTimeTo", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RowLimit", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getDeletedSitesBySiteId", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RowLimit", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getDeletedSitesByUrl", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Path", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RowLimit", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getDependentObjectsByBaseClass", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@BaseClassId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DependeeId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
	}

	private static void GetStoredProceduresBatch5(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getDependentObjectsByBaseClass_CTE", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@BaseClassId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DependeeId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getDiskUsedDatabases", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getEmailEnabledListByAlias", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Alias", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getEvalSites", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetExtensionMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getFile", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ObjectId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getManagedPathSite", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RootHostHeader", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getNewObjects", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@NewestCachedVersion", SqlDbType.BigInt, 8, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getNewObjectsWithCollections", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@NewestCachedVersion", SqlDbType.BigInt, 8, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getNewObjectsWithCollectionsCore", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@NewestCachedVersion", SqlDbType.BigInt, 8, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RefreshCacheFlags", SqlDbType.Int, 0, output: false, hasDefault: true));
	}

	private static void GetStoredProceduresBatch6(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getNewObjectsWithCollectionsEx", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@NewestCachedVersion", SqlDbType.BigInt, 8, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RefreshCacheFlags", SqlDbType.Int, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getObject", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getObjectsByBaseClass", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@BaseClassId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ParentId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getObjectsByBaseClass_CTE", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@BaseClassId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ParentId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getObjectsByClass", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ClassId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ParentId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Name", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getPendingDistributionListsSinceVersion", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.BigInt, 8, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetProductVersions", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteBestMatch", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@PathSearch", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@BestMatchOffsetScope", SqlDbType.Int, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@CollectionType", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@BestMatchSiteId", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@BestMatchDatabaseId", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@BestMatchApplicationId", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@BestMatchOffset", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteCount", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteCountBySubscriptionIdAndPathPrefix", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PathPrefix", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
	}

	private static void GetStoredProceduresBatch7(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteIdAndZoneOfHostHeaderSite", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostAndPath", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Scheme", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteIds", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteInfoDatabases", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostHeaderIsSiteName", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PathLike", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseIdStart", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteIdStart", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IncludeDeletedSites", SqlDbType.Bit, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@HostHeaderIsSiteNameExcludePath", SqlDbType.Bit, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@ExcludePathLike", SqlDbType.NVarChar, 256, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlSchemeExcludePath", SqlDbType.TinyInt, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetSiteInfoFromAppSiteDomainPrefix", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Scheme", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteInfoOfHostHeaderSite", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostHeader", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Path", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteMapById", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteNames", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ContainerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ContainerType", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CollectionType", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteSubscriptionsInContentDB", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ContentDatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@OnlySubsWithFunSites", SqlDbType.Bit, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteSubscriptionsInWebApplication", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
	}

	private static void GetStoredProceduresBatch8(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteSubscriptionSiteIdsInContentDatabase", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ContentDatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteSubscriptionSiteIdsInWebApplication", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteSubscriptionsWithFundamentalDbs", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteSubset", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@PageSize", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@StartRow", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SortDirection", SqlDbType.NVarChar, 4, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CollectionType", SqlDbType.Int, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSubscriptionIds", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_gettemplate", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ObjId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetTimerJobHistory", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobStatus", SqlDbType.Int, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@MaximumId", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MinimumId", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MaximumRows", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetTimerJobHistoryEx", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobStatus", SqlDbType.Int, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@MaximumId", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MinimumId", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MaximumRows", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseName", SqlDbType.NVarChar, 128, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetTimerJobLastRunTime", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LastRunTime", SqlDbType.DateTime, 0, output: true, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetTimerRunningJobs", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
	}

	private static void GetStoredProceduresBatch9(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetTimerScheduledJobs", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@StartRow", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MaximumRows", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetTimerTargetInstance", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TargetInstanceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Exists", SqlDbType.Bit, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetTimerTargetInstanceId", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetTimerTargetInstanceState", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TargetInstanceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getUrlsForSite", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetVersion", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VersionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.NVarChar, 64, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_hideSiteMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_insertCacheConfigEntry", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@key", SqlDbType.NVarChar, 320, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@type", SqlDbType.NVarChar, 64, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@version", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@data", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_isAppSiteDomainPrefixInUse1", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ReserveIfFree", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_isAppSiteDomainPrefixInUse2", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ReserveIfFree", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteUrls", Schema.GetSchema("Config").TVPs["tvpSiteUrls2"]));
	}

	private static void GetStoredProceduresBatch10(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_markForDeletionEmailEnabledList", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ListId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_markForDeletionEmailEnabledListsBySite", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_markForDeletionEmailEnabledListsByWeb", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_moveSitesToDatabase", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteIds", Schema.GetSchema("Config").TVPs["tvpArrayOfGuids"]));
		list.Add(new StoredProcedureParameterInfo("@SourceDatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DestinationDatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_putClass", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@BaseClassId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FullName", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_putDeletedSiteMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Path", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Pairing", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RedirectUrl", SqlDbType.NVarChar, 512, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostHeaderIsSiteName", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DeletionTime", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteUrls", Schema.GetSchema("Config").TVPs["tvpSiteUrls2"]));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_putDependency", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ObjectId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DependantId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_putDistributionListToDelete", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Alias", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_putEmailEnabledList", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Alias", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ListId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_putFileSegment", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ObjectId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Bytes", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Offset", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
	}

	private static void GetStoredProceduresBatch11(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_putObject", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ParentId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ClassId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Name", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Status", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.BigInt, 8, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Properties", SqlDbType.NVarChar, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AutoResolveMissingTypes", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ExistingObject", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@NewVersion", SqlDbType.BigInt, 8, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_putObjectTVP", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ParentId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ClassId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Name", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Status", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.BigInt, 8, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Properties", SqlDbType.NVarChar, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AutoResolveMissingTypes", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DependencyIdData", Schema.GetSchema("Config").TVPs["tvpArrayOfGuids"]));
		list.Add(new StoredProcedureParameterInfo("@DependantId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ExistingObject", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@NewVersion", SqlDbType.BigInt, 8, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PutObjectReturnValue", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PutDepReturnValue", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_putPendingDistributionList", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@GroupName", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ModifiedBy", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_putSiteMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Path", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Pairing", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RedirectUrl", SqlDbType.NVarChar, 512, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostHeaderIsSiteName", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ResyncMode", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteUrls", Schema.GetSchema("Config").TVPs["tvpSiteUrls2"]));
		list.Add(new StoredProcedureParameterInfo("@CurrentDatabaseSiteCount", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_RefreshAllTimerLocks", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_RegisterProductVersion", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Product", SqlDbType.NVarChar, 1023, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.NVarChar, 64, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PatchableUnit", SqlDbType.NVarChar, 1023, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@PatchableUnitName", SqlDbType.NVarChar, 1023, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@PatchName", SqlDbType.NVarChar, 1023, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@PatchUrl", SqlDbType.NVarChar, 260, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@Flags", SqlDbType.Int, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@CustomData", SqlDbType.NVarChar, -1, output: false, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_removeAppSiteDomainPrefix", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_removeUrlFromSite", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostAndPath", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_renameSiteMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Path", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ResetExtensionMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MapValue", SqlDbType.Int, 0, output: false, hasDefault: false));
	}

	private static void GetStoredProceduresBatch12(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ResetExtensionMapV2", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MapValue", SqlDbType.Int, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_RestoreExtensionMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InsertQuery", SqlDbType.NVarChar, -1, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ScheduleTimerJob", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@StartTime", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_SetAppSiteDomainPrefix", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CreateNewIfExists", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@NewAppSiteDomainId", SqlDbType.VarChar, 6, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_SetExtensionMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MapValue", SqlDbType.Int, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_SetExtensionMapV2", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MapValue", SqlDbType.Int, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_setSourceSiteId", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SourceSiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_setSubscription", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_setSubscriptionName", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_SetUrlZoneForDeletedSite", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostAndPath", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UrlZone", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
	}

	private static void GetStoredProceduresBatch13(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_SetVersion", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VersionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.NVarChar, 64, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_setZoneForUrl", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostAndPath", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UrlZone", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_SiteExists", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_StartTimerRunningJob", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VirtualServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobTitle", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TargetCount", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentTarget", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_unhideSiteMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_updateCacheConfigEntry", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@key", SqlDbType.NVarChar, 320, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@type", SqlDbType.NVarChar, 64, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@version", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@data", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_UpdateDatabaseDefaultOptions", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_UpdateStatistics", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_UpdateStatisticsForProjectServer", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_UpdateStatisticsInternal", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
	}

	private static void GetStoredProceduresBatch14(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_UpdateTimerRunningJobProgress", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VirtualServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentTargetPercentDone", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_UpdateTimerRunningJobStatus", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@NewStatus", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@OldStatus", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_UpdateTimerRunningJobTarget", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VirtualServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentTarget", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_UpdateTimerTargetInstanceState", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TargetInstanceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@State", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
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
				GetStoredProceduresBatch6(procs);
				GetStoredProceduresBatch7(procs);
				GetStoredProceduresBatch8(procs);
				GetStoredProceduresBatch9(procs);
				GetStoredProceduresBatch10(procs);
				GetStoredProceduresBatch11(procs);
				GetStoredProceduresBatch12(procs);
				GetStoredProceduresBatch13(procs);
				GetStoredProceduresBatch14(procs);
				s_procs = procs;
				SPStoredProcedures.Add(database, procs);
			}
		}
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AddTimerJobHistory");
			if (!ServiceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
			}
			if (!WebApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
			}
			if (WebApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@WebApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebApplicationName", SqlDbType.NVarChar).Value = WebApplicationName;
			}
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (JobTitle == null)
			{
				sPSqlCommand.Parameters.Add("@JobTitle", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobTitle", SqlDbType.NVarChar).Value = JobTitle;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (ServerName == null)
			{
				sPSqlCommand.Parameters.Add("@ServerName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerName", SqlDbType.NVarChar).Value = ServerName;
			}
			if (!Status.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = Status.Value;
			}
			if (!StartTime.HasValue)
			{
				sPSqlCommand.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = StartTime.Value;
			}
			if (!EndTime.HasValue)
			{
				sPSqlCommand.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = EndTime.Value;
			}
			if (DatabaseName == null)
			{
				sPSqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar).Value = DatabaseName;
			}
			if (ErrorMessage == null)
			{
				sPSqlCommand.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar).Value = ErrorMessage;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AddTimerLockForJob(Guid? JobId, Guid? ServerId, int? LockTimeout, out SqlParameter LockStatus, out SqlParameter LockExpiredServerId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AddTimerLockForJob");
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (!LockTimeout.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LockTimeout", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LockTimeout", SqlDbType.Int).Value = LockTimeout.Value;
			}
			LockStatus = sPSqlCommand.Parameters.Add("@LockStatus", SqlDbType.Int);
			LockStatus.Direction = ParameterDirection.Output;
			LockExpiredServerId = sPSqlCommand.Parameters.Add("@LockExpiredServerId", SqlDbType.UniqueIdentifier);
			LockExpiredServerId.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AddTimerTargetInstance(Guid? JobId, Guid? TargetInstanceId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AddTimerTargetInstance");
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (!TargetInstanceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = TargetInstanceId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_addUrlToDeletedSite");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (HostAndPath == null)
			{
				sPSqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = HostAndPath;
			}
			if (!((int?)HostHeaderSiteUrlScheme).HasValue)
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
			}
			if (!((int?)UrlZone).HasValue)
			{
				sPSqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = UrlZone.Value;
			}
			if (AppSiteDomainId == null)
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
			}
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_addUrlToSite");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (HostAndPath == null)
			{
				sPSqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = HostAndPath;
			}
			if (!((int?)HostHeaderSiteUrlScheme).HasValue)
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
			}
			if (!((int?)UrlZone).HasValue)
			{
				sPSqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = UrlZone.Value;
			}
			if (AppSiteDomainId == null)
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
			}
			NewAppSiteDomainId = sPSqlCommand.Parameters.Add("@NewAppSiteDomainId", SqlDbType.VarChar, 6);
			NewAppSiteDomainId.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_CheckDatabaseConsistency()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_CheckDatabaseConsistency");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_checkSubscriptionIdExistsInContentDB(Guid? SubscriptionId, Guid? DatabaseId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_checkSubscriptionIdExistsInContentDB");
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_checkSubscriptionIdExistsInFarm(Guid? SubscriptionId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_checkSubscriptionIdExistsInFarm");
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_checkSubscriptionIdExistsInWebApplication(Guid? SubscriptionId, Guid? WebApplicationId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_checkSubscriptionIdExistsInWebApplication");
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
			if (!WebApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_ClearProductVersions(Guid? ServerId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ClearProductVersions");
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_CompleteTimerRunningJob(Guid? ServiceId, Guid? VirtualServerId, Guid? JobId, Guid? ServerId, int? Status)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_CompleteTimerRunningJob");
			if (!ServiceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
			}
			if (!VirtualServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = VirtualServerId.Value;
			}
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (!Status.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = Status.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_createNewAppSiteDomainId(Guid? SiteId, bool? Reserve, string SubscriptionName, out SqlParameter AppSiteDomainId)
	{
		if (SubscriptionName != null && SubscriptionName.Length > 48)
		{
			throw new ArgumentException("Length of parameter SubscriptionName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_createNewAppSiteDomainId");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!Reserve.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Reserve", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Reserve", SqlDbType.Bit).Value = Reserve.Value;
			}
			if (SubscriptionName == null)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
			}
			AppSiteDomainId = sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar, 6);
			AppSiteDomainId.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_createNewAppSiteDomainIds(int? Count, string SubscriptionName, out SqlParameter AppSiteDomainIds)
	{
		if (SubscriptionName != null && SubscriptionName.Length > 48)
		{
			throw new ArgumentException("Length of parameter SubscriptionName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_createNewAppSiteDomainIds");
			if (!Count.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = Count.Value;
			}
			if (SubscriptionName == null)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
			}
			AppSiteDomainIds = sPSqlCommand.Parameters.Add("@AppSiteDomainIds", SqlDbType.NVarChar, -1);
			AppSiteDomainIds.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_DefragmentIndices()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_DefragmentIndices");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_DeleteAllMarkedTimerLocks(int? LockTimeout)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_DeleteAllMarkedTimerLocks");
			if (!LockTimeout.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LockTimeout", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LockTimeout", SqlDbType.Int).Value = LockTimeout.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_DeleteAllTimerLocksAndRunningJobs(Guid? ServerId, bool? KeepPauseJobs)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_DeleteAllTimerLocksAndRunningJobs");
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (!KeepPauseJobs.HasValue)
			{
				sPSqlCommand.Parameters.Add("@KeepPauseJobs", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@KeepPauseJobs", SqlDbType.Bit).Value = KeepPauseJobs.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_deleteCacheConfigEntries(string type)
	{
		if (type != null && type.Length > 64)
		{
			throw new ArgumentException("Length of parameter type exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_deleteCacheConfigEntries");
			if (type == null)
			{
				sPSqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = type;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_deleteCacheConfigEntry");
			if (key == null)
			{
				sPSqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = key;
			}
			if (type == null)
			{
				sPSqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = type;
			}
			if (!version.HasValue)
			{
				sPSqlCommand.Parameters.Add("@version", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@version", SqlDbType.BigInt).Value = version.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_DeleteExtensionMap(Guid? DatabaseId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_DeleteExtensionMap");
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_DeleteNonPausedJobsAfterException(Guid? ServerId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_DeleteNonPausedJobsAfterException");
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_DeleteOldTimerJobHistory(DateTime? DeleteBeforeDate)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_DeleteOldTimerJobHistory");
			if (!DeleteBeforeDate.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DeleteBeforeDate", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DeleteBeforeDate", SqlDbType.DateTime).Value = DeleteBeforeDate.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_DeleteOldTimerJobHistoryByRows(long? TargetRowCount)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_DeleteOldTimerJobHistoryByRows");
			if (!TargetRowCount.HasValue)
			{
				sPSqlCommand.Parameters.Add("@TargetRowCount", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TargetRowCount", SqlDbType.BigInt).Value = TargetRowCount.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_DeleteScheduledJob(Guid? ServerId, Guid? JobId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_DeleteScheduledJob");
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_DeleteTimerLockForJob(Guid? JobId, Guid? ServerId, bool? MarkOnly)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_DeleteTimerLockForJob");
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (MarkOnly.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MarkOnly", SqlDbType.Bit).Value = MarkOnly.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_DeleteTimerRunningJobs(Guid? ServiceId, Guid? VirtualServerId, Guid? JobId, Guid? ServerId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_DeleteTimerRunningJobs");
			if (!ServiceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
			}
			if (!VirtualServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = VirtualServerId.Value;
			}
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_DeleteTimerTargetInstance(Guid? JobId, Guid? TargetInstanceId, out SqlParameter Exists)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_DeleteTimerTargetInstance");
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (!TargetInstanceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = TargetInstanceId.Value;
			}
			Exists = sPSqlCommand.Parameters.Add("@Exists", SqlDbType.Bit);
			Exists.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_DeleteTimerTargetInstances(Guid? JobId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_DeleteTimerTargetInstances");
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_dropClass(Guid? ClassId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_dropClass");
			if (!ClassId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = ClassId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_dropEmailEnabledList(Guid? SiteId, Guid? WebId, Guid? ListId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_dropEmailEnabledList");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!WebId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = WebId.Value;
			}
			if (!ListId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = ListId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_dropEmailEnabledListByAlias(string Alias)
	{
		if (Alias != null && Alias.Length > 128)
		{
			throw new ArgumentException("Length of parameter Alias exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_dropEmailEnabledListByAlias");
			if (Alias == null)
			{
				sPSqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = Alias;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_dropEmailEnabledListsByWeb(Guid? SiteId, Guid? WebId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_dropEmailEnabledListsByWeb");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!WebId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = WebId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_dropObject(Guid? Id)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_dropObject");
			if (!Id.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_dropPendingDistributionList(Guid? SiteId, Guid? WebId, string GroupName)
	{
		if (GroupName != null && GroupName.Length > 255)
		{
			throw new ArgumentException("Length of parameter GroupName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_dropPendingDistributionList");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!WebId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = WebId.Value;
			}
			if (GroupName == null)
			{
				sPSqlCommand.Parameters.Add("@GroupName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@GroupName", SqlDbType.NVarChar).Value = GroupName;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_dropSiteMap(Guid? Id)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_dropSiteMap");
			if (!Id.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_dropSiteMap2(Guid? Id, Guid? DatabaseId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_dropSiteMap2");
			if (!Id.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
			}
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_dropSiteMapCore(Guid? Id, Guid? DatabaseId, byte[] DeleteTransactionIdIn)
	{
		if (DeleteTransactionIdIn != null && DeleteTransactionIdIn.Length > 16)
		{
			throw new ArgumentException("Length of parameter DeleteTransactionIdIn exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_dropSiteMapCore");
			if (!Id.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
			}
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
			if (DeleteTransactionIdIn == null)
			{
				sPSqlCommand.Parameters.Add("@DeleteTransactionIdIn", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DeleteTransactionIdIn", SqlDbType.VarBinary).Value = DeleteTransactionIdIn;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_GetAllExtensionMap(int? MapValueMask, Guid? FarmId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetAllExtensionMap");
			if (!MapValueMask.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MapValueMask", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MapValueMask", SqlDbType.Int).Value = MapValueMask.Value;
			}
			if (!FarmId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getCacheClusterConfigSchemaVersion()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getCacheClusterConfigSchemaVersion");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_getCacheClusterConfigUtcTime(out SqlParameter ServerTime)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getCacheClusterConfigUtcTime");
			ServerTime = sPSqlCommand.Parameters.Add("@ServerTime", SqlDbType.DateTime);
			ServerTime.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_getCacheConfigEntries(string type)
	{
		if (type != null && type.Length > 64)
		{
			throw new ArgumentException("Length of parameter type exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getCacheConfigEntries");
			if (type == null)
			{
				sPSqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = type;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getCacheConfigEntry");
			if (key == null)
			{
				sPSqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = key;
			}
			if (type == null)
			{
				sPSqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = type;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getContentDatabaseIds(Guid? SubscriptionId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getContentDatabaseIds");
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getContentDatabaseIdsWithSubscriptionName(Guid? SubscriptionId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getContentDatabaseIdsWithSubscriptionName");
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_GetDefaultExtensionDataHost(Guid? SubscriptionId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetDefaultExtensionDataHost");
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getDeletedEmailAliases()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getDeletedEmailAliases");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_getDeletedSite(Guid? ApplicationId, Guid? DatabaseId, Guid? SiteId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getDeletedSite");
			if (!ApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
			}
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getDeletedSitesByQuery(Guid? ApplicationId, Guid? SubscriptionId, string PathLike, DateTime? DeletionTimeFrom, DateTime? DeletionTimeTo, Guid? SiteId, int? RowLimit)
	{
		if (PathLike != null && PathLike.Length > 256)
		{
			throw new ArgumentException("Length of parameter PathLike exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getDeletedSitesByQuery");
			if (!ApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
			}
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
			if (PathLike == null)
			{
				sPSqlCommand.Parameters.Add("@PathLike", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PathLike", SqlDbType.NVarChar).Value = PathLike;
			}
			if (!DeletionTimeFrom.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DeletionTimeFrom", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DeletionTimeFrom", SqlDbType.DateTime).Value = DeletionTimeFrom.Value;
			}
			if (!DeletionTimeTo.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DeletionTimeTo", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DeletionTimeTo", SqlDbType.DateTime).Value = DeletionTimeTo.Value;
			}
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!RowLimit.HasValue)
			{
				sPSqlCommand.Parameters.Add("@RowLimit", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RowLimit", SqlDbType.Int).Value = RowLimit.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getDeletedSitesBySiteId(Guid? ApplicationId, Guid? SiteId, int? RowLimit)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getDeletedSitesBySiteId");
			if (!ApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
			}
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!RowLimit.HasValue)
			{
				sPSqlCommand.Parameters.Add("@RowLimit", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RowLimit", SqlDbType.Int).Value = RowLimit.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getDeletedSitesByUrl(Guid? ApplicationId, string Path, int? RowLimit)
	{
		if (Path != null && Path.Length > 128)
		{
			throw new ArgumentException("Length of parameter Path exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getDeletedSitesByUrl");
			if (!ApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
			}
			if (Path == null)
			{
				sPSqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = Path;
			}
			if (!RowLimit.HasValue)
			{
				sPSqlCommand.Parameters.Add("@RowLimit", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RowLimit", SqlDbType.Int).Value = RowLimit.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getDependentObjectsByBaseClass(Guid? BaseClassId, Guid? DependeeId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getDependentObjectsByBaseClass");
			if (!BaseClassId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = BaseClassId.Value;
			}
			if (!DependeeId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DependeeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DependeeId", SqlDbType.UniqueIdentifier).Value = DependeeId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getDependentObjectsByBaseClass_CTE(Guid? BaseClassId, Guid? DependeeId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getDependentObjectsByBaseClass_CTE");
			if (!BaseClassId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = BaseClassId.Value;
			}
			if (!DependeeId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DependeeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DependeeId", SqlDbType.UniqueIdentifier).Value = DependeeId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getDiskUsedDatabases(Guid? ApplicationId, Guid? DatabaseId, Guid? SubscriptionId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getDiskUsedDatabases");
			if (!ApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
			}
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getEmailEnabledListByAlias(string Alias)
	{
		if (Alias != null && Alias.Length > 128)
		{
			throw new ArgumentException("Length of parameter Alias exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getEmailEnabledListByAlias");
			if (Alias == null)
			{
				sPSqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = Alias;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getEvalSites(Guid? ApplicationId, Guid? SubscriptionId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getEvalSites");
			if (!ApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
			}
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_GetExtensionMap(Guid? SiteSubscriptionId, Guid? FarmId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetExtensionMap");
			if (!SiteSubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
			}
			if (!FarmId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getFile(Guid? ObjectId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getFile");
			if (!ObjectId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ObjectId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ObjectId", SqlDbType.UniqueIdentifier).Value = ObjectId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getManagedPathSite(string RootHostHeader, byte? HostHeaderSiteUrlScheme)
	{
		if (RootHostHeader != null && RootHostHeader.Length > 128)
		{
			throw new ArgumentException("Length of parameter RootHostHeader exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getManagedPathSite");
			if (RootHostHeader == null)
			{
				sPSqlCommand.Parameters.Add("@RootHostHeader", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RootHostHeader", SqlDbType.NVarChar).Value = RootHostHeader;
			}
			if (!((int?)HostHeaderSiteUrlScheme).HasValue)
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getNewObjects(long? NewestCachedVersion)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getNewObjects");
			if (!NewestCachedVersion.HasValue)
			{
				sPSqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = NewestCachedVersion.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getNewObjectsWithCollections(long? NewestCachedVersion)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getNewObjectsWithCollections");
			if (!NewestCachedVersion.HasValue)
			{
				sPSqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = NewestCachedVersion.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getNewObjectsWithCollectionsCore(long? NewestCachedVersion, int? RefreshCacheFlags)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getNewObjectsWithCollectionsCore");
			if (!NewestCachedVersion.HasValue)
			{
				sPSqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = NewestCachedVersion.Value;
			}
			if (RefreshCacheFlags.HasValue)
			{
				sPSqlCommand.Parameters.Add("@RefreshCacheFlags", SqlDbType.Int).Value = RefreshCacheFlags.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getNewObjectsWithCollectionsEx(long? NewestCachedVersion, int? RefreshCacheFlags)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getNewObjectsWithCollectionsEx");
			if (!NewestCachedVersion.HasValue)
			{
				sPSqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@NewestCachedVersion", SqlDbType.BigInt).Value = NewestCachedVersion.Value;
			}
			if (RefreshCacheFlags.HasValue)
			{
				sPSqlCommand.Parameters.Add("@RefreshCacheFlags", SqlDbType.Int).Value = RefreshCacheFlags.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getObject(Guid? Id)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getObject");
			if (!Id.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getObjectsByBaseClass(Guid? BaseClassId, Guid? ParentId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getObjectsByBaseClass");
			if (!BaseClassId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = BaseClassId.Value;
			}
			if (!ParentId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = ParentId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getObjectsByBaseClass_CTE(Guid? BaseClassId, Guid? ParentId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getObjectsByBaseClass_CTE");
			if (!BaseClassId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = BaseClassId.Value;
			}
			if (!ParentId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = ParentId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getObjectsByClass(Guid? ClassId, Guid? ParentId, string Name)
	{
		if (Name != null && Name.Length > 128)
		{
			throw new ArgumentException("Length of parameter Name exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getObjectsByClass");
			if (!ClassId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = ClassId.Value;
			}
			if (!ParentId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = ParentId.Value;
			}
			if (Name == null)
			{
				sPSqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = Name;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getPendingDistributionListsSinceVersion(long? Version)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getPendingDistributionListsSinceVersion");
			if (!Version.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.BigInt).Value = Version.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_GetProductVersions()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetProductVersions");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_getSiteBestMatch(Guid? DatabaseId, Guid? ApplicationId, string PathSearch, int? BestMatchOffsetScope, int? CollectionType, out SqlParameter BestMatchSiteId, out SqlParameter BestMatchDatabaseId, out SqlParameter BestMatchApplicationId, out SqlParameter BestMatchOffset)
	{
		if (PathSearch != null && PathSearch.Length > 128)
		{
			throw new ArgumentException("Length of parameter PathSearch exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteBestMatch");
			if (DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
			if (ApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
			}
			if (PathSearch == null)
			{
				sPSqlCommand.Parameters.Add("@PathSearch", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PathSearch", SqlDbType.NVarChar).Value = PathSearch;
			}
			if (BestMatchOffsetScope.HasValue)
			{
				sPSqlCommand.Parameters.Add("@BestMatchOffsetScope", SqlDbType.Int).Value = BestMatchOffsetScope.Value;
			}
			if (!CollectionType.HasValue)
			{
				sPSqlCommand.Parameters.Add("@CollectionType", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CollectionType", SqlDbType.Int).Value = CollectionType.Value;
			}
			BestMatchSiteId = sPSqlCommand.Parameters.Add("@BestMatchSiteId", SqlDbType.UniqueIdentifier);
			BestMatchSiteId.Direction = ParameterDirection.Output;
			BestMatchDatabaseId = sPSqlCommand.Parameters.Add("@BestMatchDatabaseId", SqlDbType.UniqueIdentifier);
			BestMatchDatabaseId.Direction = ParameterDirection.Output;
			BestMatchApplicationId = sPSqlCommand.Parameters.Add("@BestMatchApplicationId", SqlDbType.UniqueIdentifier);
			BestMatchApplicationId.Direction = ParameterDirection.Output;
			BestMatchOffset = sPSqlCommand.Parameters.Add("@BestMatchOffset", SqlDbType.Int);
			BestMatchOffset.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_getSiteCount(Guid? DatabaseId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteCount");
			if (DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getSiteCountBySubscriptionIdAndPathPrefix(Guid? SubscriptionId, string PathPrefix)
	{
		if (PathPrefix != null && PathPrefix.Length > 128)
		{
			throw new ArgumentException("Length of parameter PathPrefix exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteCountBySubscriptionIdAndPathPrefix");
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
			if (PathPrefix == null)
			{
				sPSqlCommand.Parameters.Add("@PathPrefix", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PathPrefix", SqlDbType.NVarChar).Value = PathPrefix;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getSiteIdAndZoneOfHostHeaderSite(string HostAndPath, byte? Scheme)
	{
		if (HostAndPath != null && HostAndPath.Length > 128)
		{
			throw new ArgumentException("Length of parameter HostAndPath exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteIdAndZoneOfHostHeaderSite");
			if (HostAndPath == null)
			{
				sPSqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = HostAndPath;
			}
			if (!((int?)Scheme).HasValue)
			{
				sPSqlCommand.Parameters.Add("@Scheme", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Scheme", SqlDbType.TinyInt).Value = Scheme.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getSiteIds(Guid? SubscriptionId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteIds");
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteInfoDatabases");
			if (!ApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
			}
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
			if (!HostHeaderIsSiteName.HasValue)
			{
				sPSqlCommand.Parameters.Add("@HostHeaderIsSiteName", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostHeaderIsSiteName", SqlDbType.Bit).Value = HostHeaderIsSiteName.Value;
			}
			if (PathLike == null)
			{
				sPSqlCommand.Parameters.Add("@PathLike", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PathLike", SqlDbType.NVarChar).Value = PathLike;
			}
			if (!DatabaseIdStart.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseIdStart", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseIdStart", SqlDbType.UniqueIdentifier).Value = DatabaseIdStart.Value;
			}
			if (!SiteIdStart.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteIdStart", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteIdStart", SqlDbType.UniqueIdentifier).Value = SiteIdStart.Value;
			}
			if (!((int?)HostHeaderSiteUrlScheme).HasValue)
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
			}
			if (IncludeDeletedSites.HasValue)
			{
				sPSqlCommand.Parameters.Add("@IncludeDeletedSites", SqlDbType.Bit).Value = IncludeDeletedSites.Value;
			}
			if (HostHeaderIsSiteNameExcludePath.HasValue)
			{
				sPSqlCommand.Parameters.Add("@HostHeaderIsSiteNameExcludePath", SqlDbType.Bit).Value = HostHeaderIsSiteNameExcludePath.Value;
			}
			if (ExcludePathLike != null)
			{
				sPSqlCommand.Parameters.Add("@ExcludePathLike", SqlDbType.NVarChar).Value = ExcludePathLike;
			}
			if (((int?)HostHeaderSiteUrlSchemeExcludePath).HasValue)
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlSchemeExcludePath", SqlDbType.TinyInt).Value = HostHeaderSiteUrlSchemeExcludePath.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetSiteInfoFromAppSiteDomainPrefix");
			if (SubscriptionName == null)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
			}
			if (AppSiteDomainId == null)
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
			}
			if (!((int?)Scheme).HasValue)
			{
				sPSqlCommand.Parameters.Add("@Scheme", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Scheme", SqlDbType.TinyInt).Value = Scheme.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getSiteInfoOfHostHeaderSite(string HostHeader)
	{
		if (HostHeader != null && HostHeader.Length > 128)
		{
			throw new ArgumentException("Length of parameter HostHeader exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteInfoOfHostHeaderSite");
			if (HostHeader == null)
			{
				sPSqlCommand.Parameters.Add("@HostHeader", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostHeader", SqlDbType.NVarChar).Value = HostHeader;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getSiteMap(Guid? ApplicationId, string Path)
	{
		if (Path != null && Path.Length > 128)
		{
			throw new ArgumentException("Length of parameter Path exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteMap");
			if (!ApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
			}
			if (Path == null)
			{
				sPSqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = Path;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getSiteMapById(Guid? SiteId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteMapById");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getSiteNames(Guid? ContainerId, int? ContainerType, int? CollectionType)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteNames");
			if (!ContainerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ContainerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ContainerId", SqlDbType.UniqueIdentifier).Value = ContainerId.Value;
			}
			if (!ContainerType.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ContainerType", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ContainerType", SqlDbType.Int).Value = ContainerType.Value;
			}
			if (!CollectionType.HasValue)
			{
				sPSqlCommand.Parameters.Add("@CollectionType", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CollectionType", SqlDbType.Int).Value = CollectionType.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getSiteSubscriptionsInContentDB(Guid? ContentDatabaseId, bool? OnlySubsWithFunSites)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteSubscriptionsInContentDB");
			if (!ContentDatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ContentDatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ContentDatabaseId", SqlDbType.UniqueIdentifier).Value = ContentDatabaseId.Value;
			}
			if (OnlySubsWithFunSites.HasValue)
			{
				sPSqlCommand.Parameters.Add("@OnlySubsWithFunSites", SqlDbType.Bit).Value = OnlySubsWithFunSites.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getSiteSubscriptionsInWebApplication(Guid? WebApplicationId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteSubscriptionsInWebApplication");
			if (!WebApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getSiteSubscriptionSiteIdsInContentDatabase(Guid? ContentDatabaseId, Guid? SubscriptionId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteSubscriptionSiteIdsInContentDatabase");
			if (!ContentDatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ContentDatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ContentDatabaseId", SqlDbType.UniqueIdentifier).Value = ContentDatabaseId.Value;
			}
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getSiteSubscriptionSiteIdsInWebApplication(Guid? WebApplicationId, Guid? SubscriptionId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteSubscriptionSiteIdsInWebApplication");
			if (!WebApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
			}
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getSiteSubscriptionsWithFundamentalDbs()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteSubscriptionsWithFundamentalDbs");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_getSiteSubset(Guid? DatabaseId, Guid? ApplicationId, int? PageSize, int? StartRow, string SortDirection, int? CollectionType)
	{
		if (SortDirection != null && SortDirection.Length > 4)
		{
			throw new ArgumentException("Length of parameter SortDirection exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSiteSubset");
			if (DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
			if (ApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
			}
			if (!PageSize.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize.Value;
			}
			if (!StartRow.HasValue)
			{
				sPSqlCommand.Parameters.Add("@StartRow", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@StartRow", SqlDbType.Int).Value = StartRow.Value;
			}
			if (SortDirection == null)
			{
				sPSqlCommand.Parameters.Add("@SortDirection", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SortDirection", SqlDbType.NVarChar).Value = SortDirection;
			}
			if (!CollectionType.HasValue)
			{
				sPSqlCommand.Parameters.Add("@CollectionType", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CollectionType", SqlDbType.Int).Value = CollectionType.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getSubscriptionIds()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getSubscriptionIds");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_gettemplate(Guid? ObjId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_gettemplate");
			if (ObjId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ObjId", SqlDbType.UniqueIdentifier).Value = ObjId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_GetTimerJobHistory(Guid? ServiceId, Guid? WebApplicationId, Guid? ServerId, Guid? JobId, int? JobStatus, long? MaximumId, long? MinimumId, int? MaximumRows)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetTimerJobHistory");
			if (!ServiceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
			}
			if (!WebApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (JobStatus.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobStatus", SqlDbType.Int).Value = JobStatus.Value;
			}
			if (!MaximumId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = MaximumId.Value;
			}
			if (!MinimumId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = MinimumId.Value;
			}
			if (!MaximumRows.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = MaximumRows.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_GetTimerJobHistoryEx(Guid? ServiceId, Guid? WebApplicationId, Guid? ServerId, Guid? JobId, int? JobStatus, long? MaximumId, long? MinimumId, int? MaximumRows, string DatabaseName)
	{
		if (DatabaseName != null && DatabaseName.Length > 128)
		{
			throw new ArgumentException("Length of parameter DatabaseName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetTimerJobHistoryEx");
			if (!ServiceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
			}
			if (!WebApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (JobStatus.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobStatus", SqlDbType.Int).Value = JobStatus.Value;
			}
			if (!MaximumId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = MaximumId.Value;
			}
			if (!MinimumId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = MinimumId.Value;
			}
			if (!MaximumRows.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = MaximumRows.Value;
			}
			if (DatabaseName != null)
			{
				sPSqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar).Value = DatabaseName;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_GetTimerJobLastRunTime(Guid? JobId, out SqlParameter LastRunTime)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetTimerJobLastRunTime");
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			LastRunTime = sPSqlCommand.Parameters.Add("@LastRunTime", SqlDbType.DateTime);
			LastRunTime.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_GetTimerRunningJobs(Guid? ServiceId, Guid? WebApplicationId, Guid? ServerId, Guid? JobId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetTimerRunningJobs");
			if (!ServiceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
			}
			if (!WebApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_GetTimerScheduledJobs(Guid? ServiceId, Guid? WebApplicationId, Guid? ServerId, Guid? JobId, int? StartRow, int? MaximumRows)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetTimerScheduledJobs");
			if (!ServiceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
			}
			if (!WebApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (!StartRow.HasValue)
			{
				sPSqlCommand.Parameters.Add("@StartRow", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@StartRow", SqlDbType.Int).Value = StartRow.Value;
			}
			if (!MaximumRows.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = MaximumRows.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_GetTimerTargetInstance(Guid? JobId, Guid? TargetInstanceId, out SqlParameter Exists)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetTimerTargetInstance");
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (!TargetInstanceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = TargetInstanceId.Value;
			}
			Exists = sPSqlCommand.Parameters.Add("@Exists", SqlDbType.Bit);
			Exists.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_GetTimerTargetInstanceId(Guid? JobId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetTimerTargetInstanceId");
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_GetTimerTargetInstanceState(Guid? JobId, Guid? TargetInstanceId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetTimerTargetInstanceState");
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (!TargetInstanceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = TargetInstanceId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_getUrlsForSite(Guid? SiteId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getUrlsForSite");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_GetVersion(Guid? VersionId, out SqlParameter Version)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetVersion");
			if (!VersionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = VersionId.Value;
			}
			Version = sPSqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 64);
			Version.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_hideSiteMap(Guid? Id, Guid? DatabaseId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_hideSiteMap");
			if (!Id.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
			}
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_insertCacheConfigEntry");
			if (key == null)
			{
				sPSqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = key;
			}
			if (type == null)
			{
				sPSqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = type;
			}
			if (!version.HasValue)
			{
				sPSqlCommand.Parameters.Add("@version", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@version", SqlDbType.BigInt).Value = version.Value;
			}
			if (data == null)
			{
				sPSqlCommand.Parameters.Add("@data", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@data", SqlDbType.VarBinary).Value = data;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_isAppSiteDomainPrefixInUse1");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!ReserveIfFree.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ReserveIfFree", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ReserveIfFree", SqlDbType.Bit).Value = ReserveIfFree.Value;
			}
			if (SubscriptionName == null)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
			}
			if (AppSiteDomainId == null)
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_isAppSiteDomainPrefixInUse2(Guid? SiteId, bool? ReserveIfFree, string SubscriptionName, string AppSiteDomainId, out tvpSiteUrls2 SiteUrls)
	{
		if (SubscriptionName != null && SubscriptionName.Length > 48)
		{
			throw new ArgumentException("Length of parameter SubscriptionName exceeds specified max for the column");
		}
		if (AppSiteDomainId != null && AppSiteDomainId.Length > 6)
		{
			throw new ArgumentException("Length of parameter AppSiteDomainId exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_isAppSiteDomainPrefixInUse2");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!ReserveIfFree.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ReserveIfFree", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ReserveIfFree", SqlDbType.Bit).Value = ReserveIfFree.Value;
			}
			if (SubscriptionName == null)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
			}
			if (AppSiteDomainId == null)
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
			}
			SiteUrls = new tvpSiteUrls2(sPSqlCommand, "@SiteUrls");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_markForDeletionEmailEnabledList(Guid? SiteId, Guid? WebId, Guid? ListId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_markForDeletionEmailEnabledList");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!WebId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = WebId.Value;
			}
			if (!ListId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = ListId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_markForDeletionEmailEnabledListsBySite(Guid? SiteId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_markForDeletionEmailEnabledListsBySite");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_markForDeletionEmailEnabledListsByWeb(Guid? SiteId, Guid? WebId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_markForDeletionEmailEnabledListsByWeb");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!WebId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = WebId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_moveSitesToDatabase(out tvpArrayOfGuids SiteIds, Guid? SourceDatabaseId, Guid? DestinationDatabaseId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_moveSitesToDatabase");
			SiteIds = new tvpArrayOfGuids(sPSqlCommand, "@SiteIds");
			if (!SourceDatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SourceDatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SourceDatabaseId", SqlDbType.UniqueIdentifier).Value = SourceDatabaseId.Value;
			}
			if (!DestinationDatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DestinationDatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DestinationDatabaseId", SqlDbType.UniqueIdentifier).Value = DestinationDatabaseId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_putClass(Guid? Id, Guid? BaseClassId, string FullName)
	{
		if (FullName != null && FullName.Length > 256)
		{
			throw new ArgumentException("Length of parameter FullName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_putClass");
			if (!Id.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
			}
			if (!BaseClassId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@BaseClassId", SqlDbType.UniqueIdentifier).Value = BaseClassId.Value;
			}
			if (FullName == null)
			{
				sPSqlCommand.Parameters.Add("@FullName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@FullName", SqlDbType.NVarChar).Value = FullName;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_putDeletedSiteMap(Guid? ApplicationId, Guid? DatabaseId, Guid? SiteId, Guid? SubscriptionId, string Path, byte? Pairing, string RedirectUrl, bool? HostHeaderIsSiteName, DateTime? DeletionTime, string SubscriptionName, string AppSiteDomainId, out tvpSiteUrls2 SiteUrls)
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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_putDeletedSiteMap");
			if (!ApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
			}
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
			if (Path == null)
			{
				sPSqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = Path;
			}
			if (!((int?)Pairing).HasValue)
			{
				sPSqlCommand.Parameters.Add("@Pairing", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Pairing", SqlDbType.TinyInt).Value = Pairing.Value;
			}
			if (RedirectUrl == null)
			{
				sPSqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = RedirectUrl;
			}
			if (!HostHeaderIsSiteName.HasValue)
			{
				sPSqlCommand.Parameters.Add("@HostHeaderIsSiteName", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostHeaderIsSiteName", SqlDbType.Bit).Value = HostHeaderIsSiteName.Value;
			}
			if (!DeletionTime.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DeletionTime", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DeletionTime", SqlDbType.DateTime).Value = DeletionTime.Value;
			}
			if (SubscriptionName == null)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
			}
			if (AppSiteDomainId == null)
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
			}
			SiteUrls = new tvpSiteUrls2(sPSqlCommand, "@SiteUrls");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_putDependency(Guid? ObjectId, Guid? DependantId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_putDependency");
			if (!ObjectId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ObjectId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ObjectId", SqlDbType.UniqueIdentifier).Value = ObjectId.Value;
			}
			if (!DependantId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DependantId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DependantId", SqlDbType.UniqueIdentifier).Value = DependantId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_putDistributionListToDelete(string Alias)
	{
		if (Alias != null && Alias.Length > 128)
		{
			throw new ArgumentException("Length of parameter Alias exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_putDistributionListToDelete");
			if (Alias == null)
			{
				sPSqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = Alias;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_putEmailEnabledList(string Alias, Guid? SiteId, Guid? WebId, Guid? ListId)
	{
		if (Alias != null && Alias.Length > 128)
		{
			throw new ArgumentException("Length of parameter Alias exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_putEmailEnabledList");
			if (Alias == null)
			{
				sPSqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = Alias;
			}
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!WebId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = WebId.Value;
			}
			if (!ListId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = ListId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_putFileSegment(Guid? ObjectId, byte[] Bytes, int? Offset)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_putFileSegment");
			if (!ObjectId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ObjectId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ObjectId", SqlDbType.UniqueIdentifier).Value = ObjectId.Value;
			}
			if (Bytes == null)
			{
				sPSqlCommand.Parameters.Add("@Bytes", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Bytes", SqlDbType.VarBinary).Value = Bytes;
			}
			if (!Offset.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Offset", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Offset", SqlDbType.Int).Value = Offset.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_putObject(Guid? Id, Guid? ParentId, Guid? ClassId, string Name, int? Status, long? Version, string Properties, bool? AutoResolveMissingTypes, out SqlParameter ExistingObject, out SqlParameter NewVersion)
	{
		if (Name != null && Name.Length > 128)
		{
			throw new ArgumentException("Length of parameter Name exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_putObject");
			if (!Id.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
			}
			if (!ParentId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = ParentId.Value;
			}
			if (!ClassId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = ClassId.Value;
			}
			if (Name == null)
			{
				sPSqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = Name;
			}
			if (!Status.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = Status.Value;
			}
			if (!Version.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.BigInt).Value = Version.Value;
			}
			if (Properties == null)
			{
				sPSqlCommand.Parameters.Add("@Properties", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Properties", SqlDbType.NVarChar).Value = Properties;
			}
			if (!AutoResolveMissingTypes.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AutoResolveMissingTypes", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AutoResolveMissingTypes", SqlDbType.Bit).Value = AutoResolveMissingTypes.Value;
			}
			ExistingObject = sPSqlCommand.Parameters.Add("@ExistingObject", SqlDbType.UniqueIdentifier);
			ExistingObject.Direction = ParameterDirection.Output;
			NewVersion = sPSqlCommand.Parameters.Add("@NewVersion", SqlDbType.BigInt);
			NewVersion.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_putObjectTVP(Guid? Id, Guid? ParentId, Guid? ClassId, string Name, int? Status, long? Version, string Properties, bool? AutoResolveMissingTypes, out tvpArrayOfGuids DependencyIdData, Guid? DependantId, out SqlParameter ExistingObject, out SqlParameter NewVersion, out SqlParameter PutObjectReturnValue, out SqlParameter PutDepReturnValue)
	{
		if (Name != null && Name.Length > 128)
		{
			throw new ArgumentException("Length of parameter Name exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_putObjectTVP");
			if (!Id.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
			}
			if (!ParentId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ParentId", SqlDbType.UniqueIdentifier).Value = ParentId.Value;
			}
			if (!ClassId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ClassId", SqlDbType.UniqueIdentifier).Value = ClassId.Value;
			}
			if (Name == null)
			{
				sPSqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = Name;
			}
			if (!Status.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = Status.Value;
			}
			if (!Version.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.BigInt).Value = Version.Value;
			}
			if (Properties == null)
			{
				sPSqlCommand.Parameters.Add("@Properties", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Properties", SqlDbType.NVarChar).Value = Properties;
			}
			if (!AutoResolveMissingTypes.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AutoResolveMissingTypes", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AutoResolveMissingTypes", SqlDbType.Bit).Value = AutoResolveMissingTypes.Value;
			}
			DependencyIdData = new tvpArrayOfGuids(sPSqlCommand, "@DependencyIdData");
			if (!DependantId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DependantId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DependantId", SqlDbType.UniqueIdentifier).Value = DependantId.Value;
			}
			ExistingObject = sPSqlCommand.Parameters.Add("@ExistingObject", SqlDbType.UniqueIdentifier);
			ExistingObject.Direction = ParameterDirection.Output;
			NewVersion = sPSqlCommand.Parameters.Add("@NewVersion", SqlDbType.BigInt);
			NewVersion.Direction = ParameterDirection.Output;
			PutObjectReturnValue = sPSqlCommand.Parameters.Add("@PutObjectReturnValue", SqlDbType.Int);
			PutObjectReturnValue.Direction = ParameterDirection.Output;
			PutDepReturnValue = sPSqlCommand.Parameters.Add("@PutDepReturnValue", SqlDbType.Int);
			PutDepReturnValue.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_putPendingDistributionList");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!WebId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = WebId.Value;
			}
			if (GroupName == null)
			{
				sPSqlCommand.Parameters.Add("@GroupName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@GroupName", SqlDbType.NVarChar).Value = GroupName;
			}
			if (ModifiedBy == null)
			{
				sPSqlCommand.Parameters.Add("@ModifiedBy", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ModifiedBy", SqlDbType.NVarChar).Value = ModifiedBy;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_putSiteMap(Guid? ApplicationId, Guid? DatabaseId, Guid? SiteId, Guid? SubscriptionId, string Path, byte? Pairing, string RedirectUrl, bool? HostHeaderIsSiteName, bool? ResyncMode, string SubscriptionName, string AppSiteDomainId, out tvpSiteUrls2 SiteUrls, out SqlParameter CurrentDatabaseSiteCount)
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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_putSiteMap");
			if (!ApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
			}
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
			if (Path == null)
			{
				sPSqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = Path;
			}
			if (!((int?)Pairing).HasValue)
			{
				sPSqlCommand.Parameters.Add("@Pairing", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Pairing", SqlDbType.TinyInt).Value = Pairing.Value;
			}
			if (RedirectUrl == null)
			{
				sPSqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = RedirectUrl;
			}
			if (!HostHeaderIsSiteName.HasValue)
			{
				sPSqlCommand.Parameters.Add("@HostHeaderIsSiteName", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostHeaderIsSiteName", SqlDbType.Bit).Value = HostHeaderIsSiteName.Value;
			}
			if (!ResyncMode.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ResyncMode", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ResyncMode", SqlDbType.Bit).Value = ResyncMode.Value;
			}
			if (SubscriptionName == null)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
			}
			if (AppSiteDomainId == null)
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
			}
			SiteUrls = new tvpSiteUrls2(sPSqlCommand, "@SiteUrls");
			CurrentDatabaseSiteCount = sPSqlCommand.Parameters.Add("@CurrentDatabaseSiteCount", SqlDbType.Int);
			CurrentDatabaseSiteCount.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_RefreshAllTimerLocks(Guid? ServerId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_RefreshAllTimerLocks");
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_RegisterProductVersion");
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (Product == null)
			{
				sPSqlCommand.Parameters.Add("@Product", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Product", SqlDbType.NVarChar).Value = Product;
			}
			if (Version == null)
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar).Value = Version;
			}
			if (PatchableUnit != null)
			{
				sPSqlCommand.Parameters.Add("@PatchableUnit", SqlDbType.NVarChar).Value = PatchableUnit;
			}
			if (PatchableUnitName != null)
			{
				sPSqlCommand.Parameters.Add("@PatchableUnitName", SqlDbType.NVarChar).Value = PatchableUnitName;
			}
			if (PatchName != null)
			{
				sPSqlCommand.Parameters.Add("@PatchName", SqlDbType.NVarChar).Value = PatchName;
			}
			if (PatchUrl != null)
			{
				sPSqlCommand.Parameters.Add("@PatchUrl", SqlDbType.NVarChar).Value = PatchUrl;
			}
			if (Flags.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Flags", SqlDbType.Int).Value = Flags.Value;
			}
			if (CustomData != null)
			{
				sPSqlCommand.Parameters.Add("@CustomData", SqlDbType.NVarChar).Value = CustomData;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_removeAppSiteDomainPrefix");
			if (SubscriptionName == null)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
			}
			if (AppSiteDomainId == null)
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_removeUrlFromSite(Guid? SiteId, string HostAndPath, byte? HostHeaderSiteUrlScheme)
	{
		if (HostAndPath != null && HostAndPath.Length > 128)
		{
			throw new ArgumentException("Length of parameter HostAndPath exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_removeUrlFromSite");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (HostAndPath == null)
			{
				sPSqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = HostAndPath;
			}
			if (!((int?)HostHeaderSiteUrlScheme).HasValue)
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_renameSiteMap(Guid? SiteId, string Path, byte? HostHeaderSiteUrlScheme)
	{
		if (Path != null && Path.Length > 128)
		{
			throw new ArgumentException("Length of parameter Path exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_renameSiteMap");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (Path == null)
			{
				sPSqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Path", SqlDbType.NVarChar).Value = Path;
			}
			if (!((int?)HostHeaderSiteUrlScheme).HasValue)
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_ResetExtensionMap(Guid? SiteSubscriptionId, Guid? DatabaseId, int? MapValue)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ResetExtensionMap");
			if (!SiteSubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
			}
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
			if (!MapValue.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = MapValue.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_ResetExtensionMapV2(Guid? SiteSubscriptionId, Guid? DatabaseId, int? MapValue)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ResetExtensionMapV2");
			if (!SiteSubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
			}
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
			if (!MapValue.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = MapValue.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_RestoreExtensionMap(Guid? DatabaseId, string InsertQuery)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_RestoreExtensionMap");
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
			if (InsertQuery == null)
			{
				sPSqlCommand.Parameters.Add("@InsertQuery", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InsertQuery", SqlDbType.NVarChar).Value = InsertQuery;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_ScheduleTimerJob(Guid? ServiceId, Guid? WebApplicationId, Guid? ServerId, Guid? JobId, DateTime? StartTime)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ScheduleTimerJob");
			if (!ServiceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
			}
			if (!WebApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (!StartTime.HasValue)
			{
				sPSqlCommand.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = StartTime.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_SetAppSiteDomainPrefix");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (SubscriptionName == null)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
			}
			if (!CreateNewIfExists.HasValue)
			{
				sPSqlCommand.Parameters.Add("@CreateNewIfExists", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CreateNewIfExists", SqlDbType.Bit).Value = CreateNewIfExists.Value;
			}
			if (AppSiteDomainId == null)
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppSiteDomainId", SqlDbType.VarChar).Value = AppSiteDomainId;
			}
			NewAppSiteDomainId = sPSqlCommand.Parameters.Add("@NewAppSiteDomainId", SqlDbType.VarChar, 6);
			NewAppSiteDomainId.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_SetExtensionMap(Guid? SiteSubscriptionId, Guid? DatabaseId, int? MapValue)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_SetExtensionMap");
			if (!SiteSubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
			}
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
			if (!MapValue.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = MapValue.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_SetExtensionMapV2(Guid? SiteSubscriptionId, Guid? DatabaseId, int? MapValue)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_SetExtensionMapV2");
			if (!SiteSubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
			}
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
			if (!MapValue.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MapValue", SqlDbType.Int).Value = MapValue.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_setSourceSiteId(Guid? SiteId, Guid? SourceSiteId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_setSourceSiteId");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!SourceSiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SourceSiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SourceSiteId", SqlDbType.UniqueIdentifier).Value = SourceSiteId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_setSubscription(Guid? SiteId, Guid? SubscriptionId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_setSubscription");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_setSubscriptionName(Guid? SubscriptionId, string SubscriptionName)
	{
		if (SubscriptionName != null && SubscriptionName.Length > 48)
		{
			throw new ArgumentException("Length of parameter SubscriptionName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_setSubscriptionName");
			if (!SubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier).Value = SubscriptionId.Value;
			}
			if (SubscriptionName == null)
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubscriptionName", SqlDbType.NVarChar).Value = SubscriptionName;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_SetUrlZoneForDeletedSite(Guid? SiteId, string HostAndPath, byte? HostHeaderSiteUrlScheme, byte? UrlZone, Guid? DatabaseId)
	{
		if (HostAndPath != null && HostAndPath.Length > 128)
		{
			throw new ArgumentException("Length of parameter HostAndPath exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_SetUrlZoneForDeletedSite");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (HostAndPath == null)
			{
				sPSqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = HostAndPath;
			}
			if (!((int?)HostHeaderSiteUrlScheme).HasValue)
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
			}
			if (!((int?)UrlZone).HasValue)
			{
				sPSqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = UrlZone.Value;
			}
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_SetVersion(Guid? VersionId, string Version)
	{
		if (Version != null && Version.Length > 64)
		{
			throw new ArgumentException("Length of parameter Version exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_SetVersion");
			if (!VersionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = VersionId.Value;
			}
			if (Version == null)
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar).Value = Version;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_setZoneForUrl(Guid? SiteId, string HostAndPath, byte? HostHeaderSiteUrlScheme, byte? UrlZone)
	{
		if (HostAndPath != null && HostAndPath.Length > 128)
		{
			throw new ArgumentException("Length of parameter HostAndPath exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_setZoneForUrl");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
			if (HostAndPath == null)
			{
				sPSqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostAndPath", SqlDbType.NVarChar).Value = HostAndPath;
			}
			if (!((int?)HostHeaderSiteUrlScheme).HasValue)
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt).Value = HostHeaderSiteUrlScheme.Value;
			}
			if (!((int?)UrlZone).HasValue)
			{
				sPSqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UrlZone", SqlDbType.TinyInt).Value = UrlZone.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_SiteExists(Guid? SiteId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_SiteExists");
			if (!SiteId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_StartTimerRunningJob(Guid? ServiceId, Guid? VirtualServerId, Guid? JobId, string JobTitle, Guid? ServerId, int? TargetCount, out SqlParameter CurrentTarget)
	{
		if (JobTitle != null && JobTitle.Length > 255)
		{
			throw new ArgumentException("Length of parameter JobTitle exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_StartTimerRunningJob");
			if (!ServiceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
			}
			if (!VirtualServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = VirtualServerId.Value;
			}
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (JobTitle == null)
			{
				sPSqlCommand.Parameters.Add("@JobTitle", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobTitle", SqlDbType.NVarChar).Value = JobTitle;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (!TargetCount.HasValue)
			{
				sPSqlCommand.Parameters.Add("@TargetCount", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TargetCount", SqlDbType.Int).Value = TargetCount.Value;
			}
			CurrentTarget = sPSqlCommand.Parameters.Add("@CurrentTarget", SqlDbType.Int);
			CurrentTarget.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_unhideSiteMap(Guid? Id, Guid? DatabaseId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_unhideSiteMap");
			if (!Id.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = Id.Value;
			}
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_updateCacheConfigEntry");
			if (key == null)
			{
				sPSqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@key", SqlDbType.NVarChar).Value = key;
			}
			if (type == null)
			{
				sPSqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@type", SqlDbType.NVarChar).Value = type;
			}
			if (!version.HasValue)
			{
				sPSqlCommand.Parameters.Add("@version", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@version", SqlDbType.BigInt).Value = version.Value;
			}
			if (data == null)
			{
				sPSqlCommand.Parameters.Add("@data", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@data", SqlDbType.VarBinary).Value = data;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_UpdateDatabaseDefaultOptions()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_UpdateDatabaseDefaultOptions");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_UpdateStatistics()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_UpdateStatistics");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_UpdateStatisticsForProjectServer()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_UpdateStatisticsForProjectServer");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_UpdateStatisticsInternal()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_UpdateStatisticsInternal");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_UpdateTimerRunningJobProgress(Guid? ServiceId, Guid? VirtualServerId, Guid? JobId, Guid? ServerId, int? CurrentTargetPercentDone)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_UpdateTimerRunningJobProgress");
			if (!ServiceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
			}
			if (!VirtualServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = VirtualServerId.Value;
			}
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (!CurrentTargetPercentDone.HasValue)
			{
				sPSqlCommand.Parameters.Add("@CurrentTargetPercentDone", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentTargetPercentDone", SqlDbType.Int).Value = CurrentTargetPercentDone.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_UpdateTimerRunningJobStatus(Guid? JobId, Guid? ServerId, int? NewStatus, int? OldStatus)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_UpdateTimerRunningJobStatus");
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (!NewStatus.HasValue)
			{
				sPSqlCommand.Parameters.Add("@NewStatus", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@NewStatus", SqlDbType.Int).Value = NewStatus.Value;
			}
			if (!OldStatus.HasValue)
			{
				sPSqlCommand.Parameters.Add("@OldStatus", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@OldStatus", SqlDbType.Int).Value = OldStatus.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_UpdateTimerRunningJobTarget(Guid? ServiceId, Guid? VirtualServerId, Guid? JobId, Guid? ServerId, int? CurrentTarget)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_UpdateTimerRunningJobTarget");
			if (!ServiceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
			}
			if (!VirtualServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VirtualServerId", SqlDbType.UniqueIdentifier).Value = VirtualServerId.Value;
			}
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (!CurrentTarget.HasValue)
			{
				sPSqlCommand.Parameters.Add("@CurrentTarget", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CurrentTarget", SqlDbType.Int).Value = CurrentTarget.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_UpdateTimerTargetInstanceState(Guid? JobId, Guid? TargetInstanceId, byte[] State)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_UpdateTimerTargetInstanceState");
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (!TargetInstanceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TargetInstanceId", SqlDbType.UniqueIdentifier).Value = TargetInstanceId.Value;
			}
			if (State == null)
			{
				sPSqlCommand.Parameters.Add("@State", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@State", SqlDbType.VarBinary).Value = State;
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
