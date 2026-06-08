using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint
{
	// Token: 0x02000170 RID: 368
	internal static class SPStoredProceduresSiteMap
	{
		// Token: 0x06001646 RID: 5702 RVA: 0x00182158 File Offset: 0x00180358
		internal static void Ensure()
		{
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x0018215A File Offset: 0x0018035A
		static SPStoredProceduresSiteMap()
		{
			SPStoredProceduresSiteMap.Init("SiteMap");
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x00182170 File Offset: 0x00180370
		private static void GetStoredProceduresBatch0(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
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
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_CheckDatabaseConsistency", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_checkSubscriptionIdExistsInContentDB", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_checkSubscriptionIdExistsInFarm", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_checkSubscriptionIdExistsInWebApplication", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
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
			procs.Add("proc_DeleteExtensionMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x001825A4 File Offset: 0x001807A4
		private static void GetStoredProceduresBatch1(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_dropDatabaseRegistration", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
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
			procs.Add("proc_getDatabaseRegistration", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetDefaultExtensionDataHost", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getDeletedSite", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x00182990 File Offset: 0x00180B90
		private static void GetStoredProceduresBatch2(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getDeletedSitesByQuery", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@PathLike", SqlDbType.NVarChar, 256, false, false));
			list.Add(new StoredProcedureParameterInfo("@DeletionTimeFrom", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DeletionTimeTo", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RowLimit", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getDeletedSitesBySiteId", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RowLimit", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getDeletedSitesByUrl", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Path", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@RowLimit", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getDiskUsedDatabases", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getEvalSites", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetExtensionMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getManagedPathSite", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RootHostHeader", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@HostHeaderSiteUrlScheme", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteBestMatch", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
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

		// Token: 0x0600164B RID: 5707 RVA: 0x00182F40 File Offset: 0x00181140
		private static void GetStoredProceduresBatch3(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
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
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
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
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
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
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteInfoOfHostHeaderSite", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@HostHeader", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Path", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteMapById", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteNames", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ContainerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ContainerType", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CollectionType", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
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
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x0018348C File Offset: 0x0018168C
		private static void GetStoredProceduresBatch4(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteSubscriptionSiteIdsInContentDatabase", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ContentDatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSiteSubscriptionSiteIdsInWebApplication", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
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
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_getSubscriptionIds", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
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
			list.Add(new StoredProcedureParameterInfo("@SiteUrls", Schema.GetSchema("SiteMap").TVPs["tvpSiteUrls2"]));
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x001838DC File Offset: 0x00181ADC
		private static void GetStoredProceduresBatch5(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_moveSitesToDatabase", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteIds", Schema.GetSchema("SiteMap").TVPs["tvpArrayOfGuids"]));
			list.Add(new StoredProcedureParameterInfo("@SourceDatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DestinationDatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_putDeletedSiteMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, false));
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
			list.Add(new StoredProcedureParameterInfo("@SiteUrls", Schema.GetSchema("SiteMap").TVPs["tvpSiteUrls2"]));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_putSiteMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, false));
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
			list.Add(new StoredProcedureParameterInfo("@SiteUrls", Schema.GetSchema("SiteMap").TVPs["tvpSiteUrls2"]));
			list.Add(new StoredProcedureParameterInfo("@CurrentDatabaseSiteCount", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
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
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ResetExtensionMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MapValue", SqlDbType.Int, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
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
			procs.Add("proc_SetAppSiteDomainPrefix", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubscriptionName", SqlDbType.NVarChar, 48, false, false));
			list.Add(new StoredProcedureParameterInfo("@CreateNewIfExists", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppSiteDomainId", SqlDbType.VarChar, 6, false, false));
			list.Add(new StoredProcedureParameterInfo("@NewAppSiteDomainId", SqlDbType.VarChar, 6, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x00183F38 File Offset: 0x00182138
		private static void GetStoredProceduresBatch6(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_setDatabaseRegistration", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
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
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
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
			list = new List<StoredProcedureParameterInfo>();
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
			list.Add(new StoredProcedureParameterInfo("@FarmId", SqlDbType.UniqueIdentifier, 0, false, true));
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x00184380 File Offset: 0x00182580
		private static void GetStoredProceduresBatch7(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_unhideSiteMap", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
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

		// Token: 0x06001650 RID: 5712 RVA: 0x0018448C File Offset: 0x0018268C
		private static void Init(string database)
		{
			if (SPStoredProceduresSiteMap.s_procs == null)
			{
				lock (SPStoredProceduresSiteMap.s_Lock)
				{
					if (SPStoredProceduresSiteMap.s_procs == null)
					{
						Dictionary<string, List<StoredProcedureParameterInfo>> dictionary = new Dictionary<string, List<StoredProcedureParameterInfo>>();
						SPStoredProceduresSiteMap.GetStoredProceduresBatch0(dictionary);
						SPStoredProceduresSiteMap.GetStoredProceduresBatch1(dictionary);
						SPStoredProceduresSiteMap.GetStoredProceduresBatch2(dictionary);
						SPStoredProceduresSiteMap.GetStoredProceduresBatch3(dictionary);
						SPStoredProceduresSiteMap.GetStoredProceduresBatch4(dictionary);
						SPStoredProceduresSiteMap.GetStoredProceduresBatch5(dictionary);
						SPStoredProceduresSiteMap.GetStoredProceduresBatch6(dictionary);
						SPStoredProceduresSiteMap.GetStoredProceduresBatch7(dictionary);
						SPStoredProceduresSiteMap.s_procs = dictionary;
						SPStoredProcedures.Add(database, dictionary);
					}
				}
			}
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00184518 File Offset: 0x00182718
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

		// Token: 0x06001652 RID: 5714 RVA: 0x00184778 File Offset: 0x00182978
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
				if (FarmId != null)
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

		// Token: 0x06001653 RID: 5715 RVA: 0x001849D8 File Offset: 0x00182BD8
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

		// Token: 0x06001654 RID: 5716 RVA: 0x00184A14 File Offset: 0x00182C14
		internal static SPSqlCommand proc_checkSubscriptionIdExistsInContentDB(Guid? SubscriptionId, Guid? FarmId, Guid? DatabaseId)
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
				if (FarmId == null)
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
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

		// Token: 0x06001655 RID: 5717 RVA: 0x00184B2C File Offset: 0x00182D2C
		internal static SPSqlCommand proc_checkSubscriptionIdExistsInFarm(Guid? SubscriptionId, Guid? FarmId)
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

		// Token: 0x06001656 RID: 5718 RVA: 0x00184BFC File Offset: 0x00182DFC
		internal static SPSqlCommand proc_checkSubscriptionIdExistsInWebApplication(Guid? SubscriptionId, Guid? FarmId, Guid? WebApplicationId)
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
				if (FarmId == null)
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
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

		// Token: 0x06001657 RID: 5719 RVA: 0x00184D14 File Offset: 0x00182F14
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

		// Token: 0x06001658 RID: 5720 RVA: 0x00184E50 File Offset: 0x00183050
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

		// Token: 0x06001659 RID: 5721 RVA: 0x00184F40 File Offset: 0x00183140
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

		// Token: 0x0600165A RID: 5722 RVA: 0x00184F7C File Offset: 0x0018317C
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

		// Token: 0x0600165B RID: 5723 RVA: 0x00185000 File Offset: 0x00183200
		internal static SPSqlCommand proc_dropDatabaseRegistration(Guid? DatabaseId, Guid? FarmId, Guid? ApplicationId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_dropDatabaseRegistration");
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
				if (FarmId == null)
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
				}
				if (ApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x00185118 File Offset: 0x00183318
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

		// Token: 0x0600165D RID: 5725 RVA: 0x0018519C File Offset: 0x0018339C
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

		// Token: 0x0600165E RID: 5726 RVA: 0x0018526C File Offset: 0x0018346C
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

		// Token: 0x0600165F RID: 5727 RVA: 0x00185388 File Offset: 0x00183588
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

		// Token: 0x06001660 RID: 5728 RVA: 0x00185454 File Offset: 0x00183654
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

		// Token: 0x06001661 RID: 5729 RVA: 0x001854D8 File Offset: 0x001836D8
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

		// Token: 0x06001662 RID: 5730 RVA: 0x0018555C File Offset: 0x0018375C
		internal static SPSqlCommand proc_getDatabaseRegistration(Guid? DatabaseId, Guid? FarmId, Guid? ApplicationId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_getDatabaseRegistration");
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
				if (FarmId == null)
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
				}
				if (ApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x00185674 File Offset: 0x00183874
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

		// Token: 0x06001664 RID: 5732 RVA: 0x001856F8 File Offset: 0x001838F8
		internal static SPSqlCommand proc_getDeletedSite(Guid? ApplicationId, Guid? DatabaseId, Guid? SiteId, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x06001665 RID: 5733 RVA: 0x00185848 File Offset: 0x00183A48
		internal static SPSqlCommand proc_getDeletedSitesByQuery(Guid? ApplicationId, Guid? SubscriptionId, string PathLike, DateTime? DeletionTimeFrom, DateTime? DeletionTimeTo, Guid? SiteId, int? RowLimit, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x06001666 RID: 5734 RVA: 0x00185AC4 File Offset: 0x00183CC4
		internal static SPSqlCommand proc_getDeletedSitesBySiteId(Guid? ApplicationId, Guid? SiteId, int? RowLimit, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x06001667 RID: 5735 RVA: 0x00185C14 File Offset: 0x00183E14
		internal static SPSqlCommand proc_getDeletedSitesByUrl(Guid? ApplicationId, string Path, int? RowLimit, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x06001668 RID: 5736 RVA: 0x00185D6C File Offset: 0x00183F6C
		internal static SPSqlCommand proc_getDiskUsedDatabases(Guid? ApplicationId, Guid? DatabaseId, Guid? SubscriptionId, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x06001669 RID: 5737 RVA: 0x00185EBC File Offset: 0x001840BC
		internal static SPSqlCommand proc_getEvalSites(Guid? ApplicationId, Guid? SubscriptionId, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x0600166A RID: 5738 RVA: 0x00185FB8 File Offset: 0x001841B8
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

		// Token: 0x0600166B RID: 5739 RVA: 0x00186088 File Offset: 0x00184288
		internal static SPSqlCommand proc_getManagedPathSite(string RootHostHeader, byte? HostHeaderSiteUrlScheme, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x0600166C RID: 5740 RVA: 0x001861B0 File Offset: 0x001843B0
		internal static SPSqlCommand proc_getSiteBestMatch(Guid? DatabaseId, Guid? ApplicationId, Guid? FarmId, string PathSearch, int? BestMatchOffsetScope, int? CollectionType, out SqlParameter BestMatchSiteId, out SqlParameter BestMatchDatabaseId, out SqlParameter BestMatchApplicationId, out SqlParameter BestMatchOffset)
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
				if (FarmId != null)
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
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

		// Token: 0x0600166D RID: 5741 RVA: 0x001863B8 File Offset: 0x001845B8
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

		// Token: 0x0600166E RID: 5742 RVA: 0x00186420 File Offset: 0x00184620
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

		// Token: 0x0600166F RID: 5743 RVA: 0x001864F8 File Offset: 0x001846F8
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

		// Token: 0x06001670 RID: 5744 RVA: 0x001865F4 File Offset: 0x001847F4
		internal static SPSqlCommand proc_getSiteIds(Guid? SubscriptionId, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x06001671 RID: 5745 RVA: 0x001866A4 File Offset: 0x001848A4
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
				if (FarmId != null)
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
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

		// Token: 0x06001672 RID: 5746 RVA: 0x00186A2C File Offset: 0x00184C2C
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
				if (FarmId != null)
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

		// Token: 0x06001673 RID: 5747 RVA: 0x00186BAC File Offset: 0x00184DAC
		internal static SPSqlCommand proc_getSiteInfoOfHostHeaderSite(string HostHeader, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x06001674 RID: 5748 RVA: 0x00186C68 File Offset: 0x00184E68
		internal static SPSqlCommand proc_getSiteMap(Guid? ApplicationId, string Path, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x06001675 RID: 5749 RVA: 0x00186D6C File Offset: 0x00184F6C
		internal static SPSqlCommand proc_getSiteMapById(Guid? SiteId, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x06001676 RID: 5750 RVA: 0x00186E1C File Offset: 0x0018501C
		internal static SPSqlCommand proc_getSiteNames(Guid? ContainerId, int? ContainerType, int? CollectionType, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x06001677 RID: 5751 RVA: 0x00186F68 File Offset: 0x00185168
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

		// Token: 0x06001678 RID: 5752 RVA: 0x00187018 File Offset: 0x00185218
		internal static SPSqlCommand proc_getSiteSubscriptionsInWebApplication(Guid? WebApplicationId, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x06001679 RID: 5753 RVA: 0x001870C8 File Offset: 0x001852C8
		internal static SPSqlCommand proc_getSiteSubscriptionSiteIdsInContentDatabase(Guid? ContentDatabaseId, Guid? SubscriptionId, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x0600167A RID: 5754 RVA: 0x001871C4 File Offset: 0x001853C4
		internal static SPSqlCommand proc_getSiteSubscriptionSiteIdsInWebApplication(Guid? WebApplicationId, Guid? SubscriptionId, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x0600167B RID: 5755 RVA: 0x001872C0 File Offset: 0x001854C0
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

		// Token: 0x0600167C RID: 5756 RVA: 0x001872FC File Offset: 0x001854FC
		internal static SPSqlCommand proc_getSiteSubset(Guid? DatabaseId, Guid? ApplicationId, int? PageSize, int? StartRow, string SortDirection, int? CollectionType, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x0600167D RID: 5757 RVA: 0x001874F4 File Offset: 0x001856F4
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

		// Token: 0x0600167E RID: 5758 RVA: 0x00187530 File Offset: 0x00185730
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

		// Token: 0x0600167F RID: 5759 RVA: 0x001875B4 File Offset: 0x001857B4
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

		// Token: 0x06001680 RID: 5760 RVA: 0x00187658 File Offset: 0x00185858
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

		// Token: 0x06001681 RID: 5761 RVA: 0x00187728 File Offset: 0x00185928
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

		// Token: 0x06001682 RID: 5762 RVA: 0x001878A4 File Offset: 0x00185AA4
		internal static SPSqlCommand proc_isAppSiteDomainPrefixInUse2(Guid? SiteId, bool? ReserveIfFree, string SubscriptionName, string AppSiteDomainId, out SPStoredProceduresSiteMap.tvpSiteUrls2 SiteUrls)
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
				SiteUrls = new SPStoredProceduresSiteMap.tvpSiteUrls2(spsqlCommand, "@SiteUrls");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x00187A2C File Offset: 0x00185C2C
		internal static SPSqlCommand proc_moveSitesToDatabase(out SPStoredProceduresSiteMap.tvpArrayOfGuids SiteIds, Guid? SourceDatabaseId, Guid? DestinationDatabaseId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_moveSitesToDatabase");
				SiteIds = new SPStoredProceduresSiteMap.tvpArrayOfGuids(spsqlCommand, "@SiteIds");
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

		// Token: 0x06001684 RID: 5764 RVA: 0x00187B08 File Offset: 0x00185D08
		internal static SPSqlCommand proc_putDeletedSiteMap(Guid? FarmId, Guid? ApplicationId, Guid? DatabaseId, Guid? SiteId, Guid? SubscriptionId, string Path, byte? Pairing, string RedirectUrl, bool? HostHeaderIsSiteName, DateTime? DeletionTime, string SubscriptionName, string AppSiteDomainId, out SPStoredProceduresSiteMap.tvpSiteUrls2 SiteUrls)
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
				if (FarmId == null)
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
				}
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
				SiteUrls = new SPStoredProceduresSiteMap.tvpSiteUrls2(spsqlCommand, "@SiteUrls");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x00187F28 File Offset: 0x00186128
		internal static SPSqlCommand proc_putSiteMap(Guid? FarmId, Guid? ApplicationId, Guid? DatabaseId, Guid? SiteId, Guid? SubscriptionId, string Path, byte? Pairing, string RedirectUrl, bool? HostHeaderIsSiteName, bool? ResyncMode, string SubscriptionName, string AppSiteDomainId, out SPStoredProceduresSiteMap.tvpSiteUrls2 SiteUrls, out SqlParameter CurrentDatabaseSiteCount)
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
				if (FarmId == null)
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
				}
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
				SiteUrls = new SPStoredProceduresSiteMap.tvpSiteUrls2(spsqlCommand, "@SiteUrls");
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

		// Token: 0x06001686 RID: 5766 RVA: 0x00188364 File Offset: 0x00186564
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

		// Token: 0x06001687 RID: 5767 RVA: 0x00188440 File Offset: 0x00186640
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

		// Token: 0x06001688 RID: 5768 RVA: 0x00188588 File Offset: 0x00186788
		internal static SPSqlCommand proc_renameSiteMap(Guid? SiteId, string Path, byte? HostHeaderSiteUrlScheme, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x06001689 RID: 5769 RVA: 0x00188708 File Offset: 0x00186908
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

		// Token: 0x0600168A RID: 5770 RVA: 0x00188820 File Offset: 0x00186A20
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

		// Token: 0x0600168B RID: 5771 RVA: 0x00188938 File Offset: 0x00186B38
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

		// Token: 0x0600168C RID: 5772 RVA: 0x001889F8 File Offset: 0x00186BF8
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

		// Token: 0x0600168D RID: 5773 RVA: 0x00188B90 File Offset: 0x00186D90
		internal static SPSqlCommand proc_setDatabaseRegistration(Guid? DatabaseId, Guid? FarmId, Guid? ApplicationId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_setDatabaseRegistration");
				if (DatabaseId == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier).Value = DatabaseId.Value;
				}
				if (FarmId == null)
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = FarmId.Value;
				}
				if (ApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ApplicationId", SqlDbType.UniqueIdentifier).Value = ApplicationId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600168E RID: 5774 RVA: 0x00188CA8 File Offset: 0x00186EA8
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

		// Token: 0x0600168F RID: 5775 RVA: 0x00188DC0 File Offset: 0x00186FC0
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

		// Token: 0x06001690 RID: 5776 RVA: 0x00188ED8 File Offset: 0x001870D8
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

		// Token: 0x06001691 RID: 5777 RVA: 0x00188FA8 File Offset: 0x001871A8
		internal static SPSqlCommand proc_setSubscription(Guid? SiteId, Guid? SubscriptionId, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x06001692 RID: 5778 RVA: 0x001890A4 File Offset: 0x001872A4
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

		// Token: 0x06001693 RID: 5779 RVA: 0x0018917C File Offset: 0x0018737C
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

		// Token: 0x06001694 RID: 5780 RVA: 0x00189388 File Offset: 0x00187588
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

		// Token: 0x06001695 RID: 5781 RVA: 0x00189460 File Offset: 0x00187660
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

		// Token: 0x06001696 RID: 5782 RVA: 0x00189624 File Offset: 0x00187824
		internal static SPSqlCommand proc_SiteExists(Guid? SiteId, Guid? FarmId)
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
				if (FarmId != null)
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

		// Token: 0x06001697 RID: 5783 RVA: 0x001896D4 File Offset: 0x001878D4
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

		// Token: 0x06001698 RID: 5784 RVA: 0x001897A4 File Offset: 0x001879A4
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

		// Token: 0x06001699 RID: 5785 RVA: 0x001897E0 File Offset: 0x001879E0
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

		// Token: 0x0600169A RID: 5786 RVA: 0x0018981C File Offset: 0x00187A1C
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

		// Token: 0x0600169B RID: 5787 RVA: 0x00189858 File Offset: 0x00187A58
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

		// Token: 0x04000AB2 RID: 2738
		private static Dictionary<string, List<StoredProcedureParameterInfo>> s_procs;

		// Token: 0x04000AB3 RID: 2739
		private static object s_Lock = new object();

		// Token: 0x02000171 RID: 369
		internal class tvpArrayOfGuids
		{
			// Token: 0x0600169C RID: 5788 RVA: 0x00189894 File Offset: 0x00187A94
			internal tvpArrayOfGuids(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("SiteMap").TVPs["tvpArrayOfGuids"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x0600169D RID: 5789 RVA: 0x001898C8 File Offset: 0x00187AC8
			internal void Add(Guid GuidValue)
			{
				this.m_data.Rows.Add(new object[] { GuidValue });
			}

			// Token: 0x04000AB4 RID: 2740
			private DataTable m_data;
		}

		// Token: 0x02000172 RID: 370
		internal class tvpSiteUrls2
		{
			// Token: 0x0600169E RID: 5790 RVA: 0x001898F7 File Offset: 0x00187AF7
			internal tvpSiteUrls2(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("SiteMap").TVPs["tvpSiteUrls2"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x0600169F RID: 5791 RVA: 0x0018992C File Offset: 0x00187B2C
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

			// Token: 0x04000AB5 RID: 2741
			private DataTable m_data;
		}
	}
}
