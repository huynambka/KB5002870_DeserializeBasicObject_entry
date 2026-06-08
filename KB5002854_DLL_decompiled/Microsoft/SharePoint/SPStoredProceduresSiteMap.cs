using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint;

internal static class SPStoredProceduresSiteMap
{
	internal class tvpArrayOfGuids
	{
		private DataTable m_data;

		internal tvpArrayOfGuids(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("SiteMap").TVPs["tvpArrayOfGuids"].BindToSqlCommand(cmd, fieldName);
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
			m_data = Schema.GetSchema("SiteMap").TVPs["tvpSiteUrls2"].BindToSqlCommand(cmd, fieldName);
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

	static SPStoredProceduresSiteMap()
	{
		s_Lock = new object();
		Init("SiteMap");
	}

	private static void GetStoredProceduresBatch0(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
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
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_CheckDatabaseConsistency", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_checkSubscriptionIdExistsInContentDB", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_checkSubscriptionIdExistsInFarm", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_checkSubscriptionIdExistsInWebApplication", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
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
		procs.Add("proc_DeleteExtensionMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
	}

	private static void GetStoredProceduresBatch1(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_dropDatabaseRegistration", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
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
		procs.Add("proc_getDatabaseRegistration", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetDefaultExtensionDataHost", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getDeletedSite", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
	}

	private static void GetStoredProceduresBatch2(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getDeletedSitesByQuery", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PathLike", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DeletionTimeFrom", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DeletionTimeTo", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RowLimit", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getDeletedSitesBySiteId", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RowLimit", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getDeletedSitesByUrl", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Path", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RowLimit", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getDiskUsedDatabases", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getEvalSites", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetExtensionMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getManagedPathSite", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RootHostHeader", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteBestMatch", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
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

	private static void GetStoredProceduresBatch3(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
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
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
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
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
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
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteInfoOfHostHeaderSite", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@HostHeader", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Path", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteMapById", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteNames", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ContainerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ContainerType", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CollectionType", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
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
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
	}

	private static void GetStoredProceduresBatch4(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteSubscriptionSiteIdsInContentDatabase", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ContentDatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSiteSubscriptionSiteIdsInWebApplication", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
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
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_getSubscriptionIds", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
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
		list.Add(new StoredProcedureParameterInfo("@SiteUrls", Schema.GetSchema("SiteMap").TVPs["tvpSiteUrls2"]));
	}

	private static void GetStoredProceduresBatch5(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_moveSitesToDatabase", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteIds", Schema.GetSchema("SiteMap").TVPs["tvpArrayOfGuids"]));
		list.Add(new StoredProcedureParameterInfo("@SourceDatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DestinationDatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_putDeletedSiteMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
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
		list.Add(new StoredProcedureParameterInfo("@SiteUrls", Schema.GetSchema("SiteMap").TVPs["tvpSiteUrls2"]));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_putSiteMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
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
		list.Add(new StoredProcedureParameterInfo("@SiteUrls", Schema.GetSchema("SiteMap").TVPs["tvpSiteUrls2"]));
		list.Add(new StoredProcedureParameterInfo("@CurrentDatabaseSiteCount", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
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
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ResetExtensionMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MapValue", SqlDbType.Int, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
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
		procs.Add("proc_SetAppSiteDomainPrefix", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CreateNewIfExists", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@NewAppSiteDomainId", SqlDbType.VarChar, 6, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
	}

	private static void GetStoredProceduresBatch6(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_setDatabaseRegistration", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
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
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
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
		list = new List<StoredProcedureParameterInfo>();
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
		list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: true));
	}

	private static void GetStoredProceduresBatch7(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_unhideSiteMap", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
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
				s_procs = procs;
				SPStoredProcedures.Add(database, procs);
			}
		}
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

	internal static SPSqlCommand proc_addUrlToSite(Guid? SiteId, string HostAndPath, byte? HostHeaderSiteUrlScheme, byte? UrlZone, string AppSiteDomainId, out SqlParameter NewAppSiteDomainId, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_checkSubscriptionIdExistsInContentDB(Guid? SubscriptionId, Guid? FarmId, Guid? DatabaseId)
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
			if (!FarmId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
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

	internal static SPSqlCommand proc_checkSubscriptionIdExistsInFarm(Guid? SubscriptionId, Guid? FarmId)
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

	internal static SPSqlCommand proc_checkSubscriptionIdExistsInWebApplication(Guid? SubscriptionId, Guid? FarmId, Guid? WebApplicationId)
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
			if (!FarmId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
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

	internal static SPSqlCommand proc_dropDatabaseRegistration(Guid? DatabaseId, Guid? FarmId, Guid? ApplicationId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_dropDatabaseRegistration");
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
			if (!FarmId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
			}
			if (!ApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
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

	internal static SPSqlCommand proc_getDatabaseRegistration(Guid? DatabaseId, Guid? FarmId, Guid? ApplicationId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_getDatabaseRegistration");
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
			if (!FarmId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
			}
			if (!ApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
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

	internal static SPSqlCommand proc_getDeletedSite(Guid? ApplicationId, Guid? DatabaseId, Guid? SiteId, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getDeletedSitesByQuery(Guid? ApplicationId, Guid? SubscriptionId, string PathLike, DateTime? DeletionTimeFrom, DateTime? DeletionTimeTo, Guid? SiteId, int? RowLimit, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getDeletedSitesBySiteId(Guid? ApplicationId, Guid? SiteId, int? RowLimit, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getDeletedSitesByUrl(Guid? ApplicationId, string Path, int? RowLimit, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getDiskUsedDatabases(Guid? ApplicationId, Guid? DatabaseId, Guid? SubscriptionId, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getEvalSites(Guid? ApplicationId, Guid? SubscriptionId, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getManagedPathSite(string RootHostHeader, byte? HostHeaderSiteUrlScheme, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getSiteBestMatch(Guid? DatabaseId, Guid? ApplicationId, Guid? FarmId, string PathSearch, int? BestMatchOffsetScope, int? CollectionType, out SqlParameter BestMatchSiteId, out SqlParameter BestMatchDatabaseId, out SqlParameter BestMatchApplicationId, out SqlParameter BestMatchOffset)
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
			if (FarmId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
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

	internal static SPSqlCommand proc_getSiteIds(Guid? SubscriptionId, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getSiteInfoDatabases(Guid? ApplicationId, Guid? SubscriptionId, bool? HostHeaderIsSiteName, string PathLike, Guid? DatabaseIdStart, Guid? SiteIdStart, byte? HostHeaderSiteUrlScheme, Guid? FarmId, bool? IncludeDeletedSites, bool? HostHeaderIsSiteNameExcludePath, string ExcludePathLike, byte? HostHeaderSiteUrlSchemeExcludePath)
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
			if (FarmId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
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

	internal static SPSqlCommand proc_GetSiteInfoFromAppSiteDomainPrefix(string SubscriptionName, string AppSiteDomainId, byte? Scheme, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getSiteInfoOfHostHeaderSite(string HostHeader, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getSiteMap(Guid? ApplicationId, string Path, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getSiteMapById(Guid? SiteId, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getSiteNames(Guid? ContainerId, int? ContainerType, int? CollectionType, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getSiteSubscriptionsInWebApplication(Guid? WebApplicationId, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getSiteSubscriptionSiteIdsInContentDatabase(Guid? ContentDatabaseId, Guid? SubscriptionId, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getSiteSubscriptionSiteIdsInWebApplication(Guid? WebApplicationId, Guid? SubscriptionId, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_getSiteSubset(Guid? DatabaseId, Guid? ApplicationId, int? PageSize, int? StartRow, string SortDirection, int? CollectionType, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_putDeletedSiteMap(Guid? FarmId, Guid? ApplicationId, Guid? DatabaseId, Guid? SiteId, Guid? SubscriptionId, string Path, byte? Pairing, string RedirectUrl, bool? HostHeaderIsSiteName, DateTime? DeletionTime, string SubscriptionName, string AppSiteDomainId, out tvpSiteUrls2 SiteUrls)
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
			if (!FarmId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
			}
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

	internal static SPSqlCommand proc_putSiteMap(Guid? FarmId, Guid? ApplicationId, Guid? DatabaseId, Guid? SiteId, Guid? SubscriptionId, string Path, byte? Pairing, string RedirectUrl, bool? HostHeaderIsSiteName, bool? ResyncMode, string SubscriptionName, string AppSiteDomainId, out tvpSiteUrls2 SiteUrls, out SqlParameter CurrentDatabaseSiteCount)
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
			if (!FarmId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
			}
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

	internal static SPSqlCommand proc_renameSiteMap(Guid? SiteId, string Path, byte? HostHeaderSiteUrlScheme, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_setDatabaseRegistration(Guid? DatabaseId, Guid? FarmId, Guid? ApplicationId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_setDatabaseRegistration");
			if (!DatabaseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
			}
			if (!FarmId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
			}
			if (!ApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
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

	internal static SPSqlCommand proc_setSubscription(Guid? SiteId, Guid? SubscriptionId, Guid? FarmId)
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
			if (FarmId.HasValue)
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

	internal static SPSqlCommand proc_SiteExists(Guid? SiteId, Guid? FarmId)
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
			if (FarmId.HasValue)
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
}
