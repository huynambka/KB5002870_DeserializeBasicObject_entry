using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint
{
	// Token: 0x02000175 RID: 373
	internal static class SPStoredProceduresAppMng
	{
		// Token: 0x060016B4 RID: 5812 RVA: 0x0018AD2F File Offset: 0x00188F2F
		internal static void Ensure()
		{
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x0018AD31 File Offset: 0x00188F31
		static SPStoredProceduresAppMng()
		{
			SPStoredProceduresAppMng.Init("AppMng");
		}

		// Token: 0x060016B6 RID: 5814 RVA: 0x0018AD48 File Offset: 0x00188F48
		private static void GetStoredProceduresBatch0(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_AcquireEntitlementsForRenewal", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@StartingLicenseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@BatchSize", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_AddApprovedApp", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ProductId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AssetId", SqlDbType.NVarChar, 14, false, false));
			list.Add(new StoredProcedureParameterInfo("@Title", SqlDbType.NVarChar, 520, false, false));
			list.Add(new StoredProcedureParameterInfo("@Justification", SqlDbType.NVarChar, 512, false, false));
			list.Add(new StoredProcedureParameterInfo("@PermissionXml", SqlDbType.NVarChar, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_AddLicenseDirectors", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Users", Schema.GetSchema("AppMng").TVPs["tvpUserList"]));
			list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_AddUserLicenseAssignments", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Users", Schema.GetSchema("AppMng").TVPs["tvpUserList"]));
			list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_BulkGetDisplayableAppInfo", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKeyList", Schema.GetSchema("AppMng").TVPs["tvpCompositePartitionKeyList"]));
			list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_BulkImportLicense", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RenewedEntitlements", Schema.GetSchema("AppMng").TVPs["tvpLicenseList"]));
			list.Add(new StoredProcedureParameterInfo("@EntitlementsToBeDeleted", Schema.GetSchema("AppMng").TVPs["tvpUniqueLicenseIdentifiersList"]));
			list.Add(new StoredProcedureParameterInfo("@EntitlementsToBePreserved", Schema.GetSchema("AppMng").TVPs["tvpUniqueLicenseIdentifiersList"]));
			list.Add(new StoredProcedureParameterInfo("@EntitlementsToBeRetried", Schema.GetSchema("AppMng").TVPs["tvpUniqueLicenseIdentifiersList"]));
			list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_ChangeSiteSubscriptionId", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@NewSiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_CheckLicense", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppId", SqlDbType.NVarChar, 256, false, false));
			list.Add(new StoredProcedureParameterInfo("@IsExternalCall", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_ClearAppInstanceDeploymentData", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppInstanceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_CountSiteSubscriptionDataRows", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RowCount", SqlDbType.Int, 0, true, false));
		}

		// Token: 0x060016B7 RID: 5815 RVA: 0x0018B384 File Offset: 0x00189584
		private static void GetStoredProceduresBatch1(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_CountTenantLicenses", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_DecrementSiteSubscriptionAppInstanceCounter", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.Binary, 17, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_DeleteLicense", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_DeleteSiteSubscriptionData", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_DisablePrincipals", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ClientIds", Schema.GetSchema("AppMng").TVPs["tvpArrayOfGuids"]));
			list.Add(new StoredProcedureParameterInfo("@DisableFlag", SqlDbType.Int, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_DoesSiteSubscriptionDataExist", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DataExists", SqlDbType.Bit, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetAppAttributionData", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ContentMarket", SqlDbType.NVarChar, 10, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetAppPrincipal", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetAppPrincipalHavingPerms", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@MaxItemCountToFetch", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetAppPrincipalHavingPermsWithUserIdentity", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@MaxItemCountToFetch", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x0018B7BC File Offset: 0x001899BC
		private static void GetStoredProceduresBatch2(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetAppPrincipalPerms", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ProviderTypeId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AllowDelegateAppPartitionKey", SqlDbType.Bit, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetAppPrincipalPermsWithUserIdentity", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ProviderTypeId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AllowDelegateAppPartitionKey", SqlDbType.Bit, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetApprovedApp", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ProductId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetApprovedApps", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetApps", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@MaxRows", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetAppSiteContexts", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetDeploymentId", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.Binary, 17, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetEntitledApps", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@MaxItemCountToFetch", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubTypeQueryBitMask", SqlDbType.BigInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetLicenseDirectorsForLicenseById", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@PageSize", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@StartingUserNumber", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetManageableAppLicenseById", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x0018BCE4 File Offset: 0x00189EE4
		private static void GetStoredProceduresBatch3(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetManageableAppLicenses", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, true));
			list.Add(new StoredProcedureParameterInfo("@MaxItemCountToFetch", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetManageableAppLicensesForApp", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, true));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@LimitCount", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetManageableAppLicensesForProductIds", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKeys", Schema.GetSchema("AppMng").TVPs["tvpCompositePartitionKeyList"]));
			list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetManageableApps", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@MaxItemCountToFetch", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetManageableSubsetForProductIds", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKeyList", Schema.GetSchema("AppMng").TVPs["tvpCompositePartitionKeyList"]));
			list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetSiteSubscriptionAppSeatData", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.Binary, 17, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetSiteSubscriptionData", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetSiteSubscriptionIds", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_GetUserAssignmentsForLicenseById", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@PageSize", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@StartingUserNumber", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SearchedUsers", Schema.GetSchema("AppMng").TVPs["tvpUserList"]));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_ImportLicense", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppName", SqlDbType.NVarChar, 1024, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@PurchaserIdentity", SqlDbType.NVarChar, 16, false, false));
			list.Add(new StoredProcedureParameterInfo("@LicenseType", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@OmexLicenseType", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MaxUserCount", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ExpirationDate", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AssetId", SqlDbType.NVarChar, 14, false, false));
			list.Add(new StoredProcedureParameterInfo("@DeploymentId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@LicenseAcquisitionDate", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@TokenExpiryDate", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ContentMarket", SqlDbType.NVarChar, 10, false, false));
			list.Add(new StoredProcedureParameterInfo("@BillingMarket", SqlDbType.NVarChar, 2, false, false));
			list.Add(new StoredProcedureParameterInfo("@IconUrl", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@ProviderName", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@RawXMLEntitlementToken", SqlDbType.NVarChar, 512, false, false));
			list.Add(new StoredProcedureParameterInfo("@IsTestLicense", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppSubType", SqlDbType.BigInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x060016BA RID: 5818 RVA: 0x0018C3C8 File Offset: 0x0018A5C8
		private static void GetStoredProceduresBatch4(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_IncrementSiteSubscriptionAppInstanceCounter", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.Binary, 17, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_InternalDeleteLicense", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_InternalInsertLicense", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@PurchaserIdentity", SqlDbType.NVarChar, 16, false, false));
			list.Add(new StoredProcedureParameterInfo("@LicenseType", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@OmexLicenseType", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MaxUserCount", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CurrentUserCount", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ExpirationDate", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AssetId", SqlDbType.NVarChar, 14, false, false));
			list.Add(new StoredProcedureParameterInfo("@DeploymentId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@LicenseAcquisitionDate", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@TokenExpiryDate", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ContentMarket", SqlDbType.NVarChar, 10, false, false));
			list.Add(new StoredProcedureParameterInfo("@BillingMarket", SqlDbType.NVarChar, 2, false, false));
			list.Add(new StoredProcedureParameterInfo("@RawXMLEntitlementToken", SqlDbType.NVarChar, 512, false, false));
			list.Add(new StoredProcedureParameterInfo("@RetryRenewalAfter", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@IsPending", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@IsTestLicense", SqlDbType.Bit, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_InternalUpdateLicense", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@MaxUserCount", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CurrentUserCount", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@LicenseType", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@OmexLicenseType", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@PurchaserIdentity", SqlDbType.NVarChar, 16, false, false));
			list.Add(new StoredProcedureParameterInfo("@OldLicenseType", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ExpirationDate", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AssetId", SqlDbType.NVarChar, 14, false, false));
			list.Add(new StoredProcedureParameterInfo("@DeploymentId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@LicenseAcquisitionDate", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@TokenExpiryDate", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ContentMarket", SqlDbType.NVarChar, 10, false, false));
			list.Add(new StoredProcedureParameterInfo("@BillingMarket", SqlDbType.NVarChar, 2, false, false));
			list.Add(new StoredProcedureParameterInfo("@RawXMLEntitlementToken", SqlDbType.NVarChar, 512, false, false));
			list.Add(new StoredProcedureParameterInfo("@RetryRenewalAfter", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@IsPending", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@IsTestLicense", SqlDbType.Bit, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_PutAppPrincipal", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@Title", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@RedirectUrl", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@Realm", SqlDbType.NVarChar, 4000, false, false));
			list.Add(new StoredProcedureParameterInfo("@AuthoritySource", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@IsInternalDirectoryOnlyApp", SqlDbType.Bit, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_PutAppPrincipalAppInstance", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppInstanceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ProductId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AssetId", SqlDbType.NVarChar, 16, false, false));
			list.Add(new StoredProcedureParameterInfo("@ContentMarket", SqlDbType.NVarChar, 10, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppSource", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_PutAppPrincipalPerm", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@Title", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@RedirectUrl", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@Realm", SqlDbType.NVarChar, 4000, false, false));
			list.Add(new StoredProcedureParameterInfo("@AuthoritySource", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ProviderTypeId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Perm", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@NewVersion", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_PutAppPrincipalPermWithUserIdentity", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@Title", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@RedirectUrl", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@Realm", SqlDbType.NVarChar, 4000, false, false));
			list.Add(new StoredProcedureParameterInfo("@AuthoritySource", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ProviderTypeId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Perm", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@NewVersion", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_PutAppPrincipalUserRevocation", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@Revoked", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_PutAppSiteContexts", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@SiteContexts", SqlDbType.NVarChar, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x060016BB RID: 5819 RVA: 0x0018CCEC File Offset: 0x0018AEEC
		private static void GetStoredProceduresBatch5(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_RegisterOAuthAppIdWithProduct", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppId", SqlDbType.NVarChar, 256, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppInstanceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_RemoveAppPrincipalAppInstancePerms", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppInstanceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AllPermsRemoved", SqlDbType.Bit, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_RemoveAppPrincipalPerms", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ProviderTypeId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_RemoveAppPrincipalPermsWithUserIdentity", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ProviderTypeId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_RemoveApprovedAppById", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_RemoveLicenseDirectors", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Users", Schema.GetSchema("AppMng").TVPs["tvpUserList"]));
			list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_RemoveRegisteredOAuthAppId", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppId", SqlDbType.NVarChar, 256, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppInstanceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_RemoveUserLicenseAssignments", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Users", Schema.GetSchema("AppMng").TVPs["tvpUserList"]));
			list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, false, false));
			list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_SetAppPrincipalDelegateAppPartitionKey", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@DelegateAppPartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_SetDeploymentId", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.Binary, 17, false, false));
			list.Add(new StoredProcedureParameterInfo("@NewDeploymentId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x0018D250 File Offset: 0x0018B450
		private static void GetStoredProceduresBatch6(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_SetSiteSubscriptionAppInstanceCounter", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.Binary, 17, false, false));
			list.Add(new StoredProcedureParameterInfo("@Count", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_SetSiteSubscriptionAppSeatData", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.Binary, 17, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppSeatQuota", SqlDbType.Float, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppInstanceCountQuota", SqlDbType.Float, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_UpdateAppInstanceDeploymentData", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@AppInstanceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DeploymentData", SqlDbType.NVarChar, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AM_UpdateAppPrincipalFlags", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@Flag", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SetOrClearFlags", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_CheckDatabaseConsistency", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_CheckInternalRangeContainment", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@TargetRangeStart", SqlDbType.VarBinary, -1, true, false));
			list.Add(new StoredProcedureParameterInfo("@TargetRangeEnd", SqlDbType.VarBinary, -1, true, false));
			list.Add(new StoredProcedureParameterInfo("@ForWrite", SqlDbType.Bit, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ClearDeletedSubRange", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialDeletedSubRangePoint", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@MajorActionType", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CorrelationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@LogDetails", SqlDbType.NVarChar, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ClearPartitions", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, true, false));
			list.Add(new StoredProcedureParameterInfo("@Limit", SqlDbType.Int, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ClearScaleOutLog", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@LogEntryTimeout", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_CreateDataMovePlan", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ChunkSize", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WeightToMove", SqlDbType.BigInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@TotalWeight", SqlDbType.BigInt, 0, false, false));
		}

		// Token: 0x060016BD RID: 5821 RVA: 0x0018D6F0 File Offset: 0x0018B8F0
		private static void GetStoredProceduresBatch7(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_CreateDataRange", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_DefragmentIndices", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ExtendRange", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@RangePoint", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@AsChanging", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialSubRangePoint", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialSubRangeMode", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialOppositeSubRangePoint", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialOppositeSubRangeMode", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MajorActionType", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CorrelationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@LogDetails", SqlDbType.NVarChar, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetDataRange", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetPartitionsCountAndWeight", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetVersion", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@VersionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.NVarChar, 64, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_LogScaleOutOperation", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@MinorActionType", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MajorActionType", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CorrelationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubRangePoint", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@RangeLimitPoint", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@TimeStarted", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Details", SqlDbType.NVarChar, -1, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_MarkDataSubRange", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@SubRangePoint", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@SubRangeMode", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialSubRangePoint", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialSubRangeMode", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialOppositeSubRangePoint", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialOppositeSubRangeMode", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MajorActionType", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CorrelationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@LogDetails", SqlDbType.NVarChar, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_QueryScaleOutLog", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Count", SqlDbType.Int, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_QueryScaleOutLogWithCorrelationId", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@MajorActionType", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CorrelationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Count", SqlDbType.Int, 0, false, false));
		}

		// Token: 0x060016BE RID: 5822 RVA: 0x0018DBE4 File Offset: 0x0018BDE4
		private static void GetStoredProceduresBatch8(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_QueryScaleOutLogWithMajorAction", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@MajorActionType", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Count", SqlDbType.Int, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_QueryScaleOutLogWithRangeLimitPoint", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@MajorActionType", SqlDbType.TinyInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@CorrelationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RangeLimitPoint", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@Count", SqlDbType.Int, 0, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ReadDataSubRange", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ReadSubRangePoint", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, -1, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_RenewScaleOutDatabaseId", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ScaleOutInsertAM_AppPrincipalAppInstances", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_AppPrincipalAppInstances"]));
			list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ScaleOutInsertAM_AppPrincipalPerms", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_AppPrincipalPerms"]));
			list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ScaleOutInsertAM_AppPrincipals", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_AppPrincipals"]));
			list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ScaleOutInsertAM_DeploymentIds", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_DeploymentIds"]));
			list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ScaleOutInsertAM_LicensedAppInfo", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_LicensedAppInfo"]));
			list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ScaleOutInsertAM_LicenseDirectors", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_LicenseDirectors"]));
			list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
		}

		// Token: 0x060016BF RID: 5823 RVA: 0x0018E1F8 File Offset: 0x0018C3F8
		private static void GetStoredProceduresBatch9(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ScaleOutInsertAM_Licenses", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_Licenses"]));
			list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ScaleOutInsertAM_ProductOAuthRegistration", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_ProductOAuthRegistration"]));
			list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ScaleOutInsertAM_SiteSubscriptionAppSeatData", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_SiteSubscriptionAppSeatData"]));
			list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_ScaleOutInsertAM_UserAssignments", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_UserAssignments"]));
			list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_SetVersion", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@VersionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.NVarChar, 64, false, false));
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

		// Token: 0x060016C0 RID: 5824 RVA: 0x0018E5F8 File Offset: 0x0018C7F8
		private static void Init(string database)
		{
			if (SPStoredProceduresAppMng.s_procs == null)
			{
				lock (SPStoredProceduresAppMng.s_Lock)
				{
					if (SPStoredProceduresAppMng.s_procs == null)
					{
						Dictionary<string, List<StoredProcedureParameterInfo>> dictionary = new Dictionary<string, List<StoredProcedureParameterInfo>>();
						SPStoredProceduresAppMng.GetStoredProceduresBatch0(dictionary);
						SPStoredProceduresAppMng.GetStoredProceduresBatch1(dictionary);
						SPStoredProceduresAppMng.GetStoredProceduresBatch2(dictionary);
						SPStoredProceduresAppMng.GetStoredProceduresBatch3(dictionary);
						SPStoredProceduresAppMng.GetStoredProceduresBatch4(dictionary);
						SPStoredProceduresAppMng.GetStoredProceduresBatch5(dictionary);
						SPStoredProceduresAppMng.GetStoredProceduresBatch6(dictionary);
						SPStoredProceduresAppMng.GetStoredProceduresBatch7(dictionary);
						SPStoredProceduresAppMng.GetStoredProceduresBatch8(dictionary);
						SPStoredProceduresAppMng.GetStoredProceduresBatch9(dictionary);
						SPStoredProceduresAppMng.s_procs = dictionary;
						SPStoredProcedures.Add(database, dictionary);
					}
				}
			}
		}

		// Token: 0x060016C1 RID: 5825 RVA: 0x0018E690 File Offset: 0x0018C890
		internal static SPSqlCommand proc_AM_AcquireEntitlementsForRenewal(out SqlParameter RangeStart, Guid? StartingLicenseId, int? BatchSize, out SqlParameter RangeEnd)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_AcquireEntitlementsForRenewal");
				RangeStart = spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
				RangeStart.Direction = ParameterDirection.Output;
				if (StartingLicenseId == null)
				{
					spsqlCommand.Parameters.Add("@StartingLicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@StartingLicenseId", SqlDbType.UniqueIdentifier).Value = StartingLicenseId.Value;
				}
				if (BatchSize == null)
				{
					spsqlCommand.Parameters.Add("@BatchSize", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@BatchSize", SqlDbType.Int).Value = BatchSize.Value;
				}
				RangeEnd = spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
				RangeEnd.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016C2 RID: 5826 RVA: 0x0018E7A0 File Offset: 0x0018C9A0
		internal static SPSqlCommand proc_AM_AddApprovedApp(byte[] CompositePartitionKey, Guid? ProductId, string AssetId, string Title, string Justification, string PermissionXml)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (AssetId != null && AssetId.Length > 14)
			{
				throw new ArgumentException("Length of parameter AssetId exceeds specified max for the column");
			}
			if (Title != null && Title.Length > 520)
			{
				throw new ArgumentException("Length of parameter Title exceeds specified max for the column");
			}
			if (Justification != null && Justification.Length > 512)
			{
				throw new ArgumentException("Length of parameter Justification exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_AddApprovedApp");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (ProductId == null)
				{
					spsqlCommand.Parameters.Add("@ProductId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ProductId", SqlDbType.UniqueIdentifier).Value = ProductId.Value;
				}
				if (AssetId == null)
				{
					spsqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = AssetId;
				}
				if (Title == null)
				{
					spsqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = Title;
				}
				if (Justification == null)
				{
					spsqlCommand.Parameters.Add("@Justification", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Justification", SqlDbType.NVarChar).Value = Justification;
				}
				if (PermissionXml == null)
				{
					spsqlCommand.Parameters.Add("@PermissionXml", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@PermissionXml", SqlDbType.NVarChar).Value = PermissionXml;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x0018E9BC File Offset: 0x0018CBBC
		internal static SPSqlCommand proc_AM_AddLicenseDirectors(out SPStoredProceduresAppMng.tvpUserList Users, Guid? LicenseId, byte[] CompositePartitionKey, string UserKey, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_AddLicenseDirectors");
				Users = new SPStoredProceduresAppMng.tvpUserList(spsqlCommand, "@Users");
				if (LicenseId == null)
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
				}
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (UserKey == null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016C4 RID: 5828 RVA: 0x0018EB0C File Offset: 0x0018CD0C
		internal static SPSqlCommand proc_AM_AddUserLicenseAssignments(out SPStoredProceduresAppMng.tvpUserList Users, Guid? LicenseId, byte[] CompositePartitionKey, string UserKey, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_AddUserLicenseAssignments");
				Users = new SPStoredProceduresAppMng.tvpUserList(spsqlCommand, "@Users");
				if (LicenseId == null)
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
				}
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (UserKey == null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016C5 RID: 5829 RVA: 0x0018EC5C File Offset: 0x0018CE5C
		internal static SPSqlCommand proc_AM_BulkGetDisplayableAppInfo(out SPStoredProceduresAppMng.tvpCompositePartitionKeyList CompositePartitionKeyList, out SqlParameter RangeStart, out SqlParameter RangeEnd)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_BulkGetDisplayableAppInfo");
				CompositePartitionKeyList = new SPStoredProceduresAppMng.tvpCompositePartitionKeyList(spsqlCommand, "@CompositePartitionKeyList");
				RangeStart = spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
				RangeStart.Direction = ParameterDirection.Output;
				RangeEnd = spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
				RangeEnd.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016C6 RID: 5830 RVA: 0x0018ECE8 File Offset: 0x0018CEE8
		internal static SPSqlCommand proc_AM_BulkImportLicense(out SPStoredProceduresAppMng.tvpLicenseList RenewedEntitlements, out SPStoredProceduresAppMng.tvpUniqueLicenseIdentifiersList EntitlementsToBeDeleted, out SPStoredProceduresAppMng.tvpUniqueLicenseIdentifiersList EntitlementsToBePreserved, out SPStoredProceduresAppMng.tvpUniqueLicenseIdentifiersList EntitlementsToBeRetried, out SqlParameter RangeStart, out SqlParameter RangeEnd)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_BulkImportLicense");
				RenewedEntitlements = new SPStoredProceduresAppMng.tvpLicenseList(spsqlCommand, "@RenewedEntitlements");
				EntitlementsToBeDeleted = new SPStoredProceduresAppMng.tvpUniqueLicenseIdentifiersList(spsqlCommand, "@EntitlementsToBeDeleted");
				EntitlementsToBePreserved = new SPStoredProceduresAppMng.tvpUniqueLicenseIdentifiersList(spsqlCommand, "@EntitlementsToBePreserved");
				EntitlementsToBeRetried = new SPStoredProceduresAppMng.tvpUniqueLicenseIdentifiersList(spsqlCommand, "@EntitlementsToBeRetried");
				RangeStart = spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
				RangeStart.Direction = ParameterDirection.Output;
				RangeEnd = spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
				RangeEnd.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016C7 RID: 5831 RVA: 0x0018ED9C File Offset: 0x0018CF9C
		internal static SPSqlCommand proc_AM_ChangeSiteSubscriptionId(Guid? SiteSubscriptionId, Guid? NewSiteSubscriptionId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_ChangeSiteSubscriptionId");
				if (SiteSubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
				}
				if (NewSiteSubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@NewSiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@NewSiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = NewSiteSubscriptionId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016C8 RID: 5832 RVA: 0x0018EE6C File Offset: 0x0018D06C
		internal static SPSqlCommand proc_AM_CheckLicense(string UserKey, byte[] CompositePartitionKey, string AppId, bool? IsExternalCall, out SqlParameter ErrorCode)
		{
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (AppId != null && AppId.Length > 256)
			{
				throw new ArgumentException("Length of parameter AppId exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_CheckLicense");
				if (UserKey == null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (AppId == null)
				{
					spsqlCommand.Parameters.Add("@AppId", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppId", SqlDbType.NVarChar).Value = AppId;
				}
				if (IsExternalCall == null)
				{
					spsqlCommand.Parameters.Add("@IsExternalCall", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@IsExternalCall", SqlDbType.Bit).Value = IsExternalCall.Value;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x0018F010 File Offset: 0x0018D210
		internal static SPSqlCommand proc_AM_ClearAppInstanceDeploymentData(byte[] CompositePartitionKey, Guid? AppInstanceId)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_ClearAppInstanceDeploymentData");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (AppInstanceId == null)
				{
					spsqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = AppInstanceId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016CA RID: 5834 RVA: 0x0018F0E8 File Offset: 0x0018D2E8
		internal static SPSqlCommand proc_AM_CountSiteSubscriptionDataRows(Guid? SiteSubscriptionId, out SqlParameter RowCount)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_CountSiteSubscriptionDataRows");
				if (SiteSubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
				}
				RowCount = spsqlCommand.Parameters.Add("@RowCount", SqlDbType.Int);
				RowCount.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016CB RID: 5835 RVA: 0x0018F188 File Offset: 0x0018D388
		internal static SPSqlCommand proc_AM_CountTenantLicenses(out SqlParameter RangeStart, out SqlParameter RangeEnd)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_CountTenantLicenses");
				RangeStart = spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
				RangeStart.Direction = ParameterDirection.Output;
				RangeEnd = spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
				RangeEnd.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016CC RID: 5836 RVA: 0x0018F204 File Offset: 0x0018D404
		internal static SPSqlCommand proc_AM_DecrementSiteSubscriptionAppInstanceCounter(byte[] CompositePartitionKey, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_DecrementSiteSubscriptionAppInstanceCounter");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = CompositePartitionKey;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x0018F2A8 File Offset: 0x0018D4A8
		internal static SPSqlCommand proc_AM_DeleteLicense(Guid? LicenseId, byte[] CompositePartitionKey, string UserKey, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_DeleteLicense");
				if (LicenseId == null)
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
				}
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (UserKey == null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016CE RID: 5838 RVA: 0x0018F3EC File Offset: 0x0018D5EC
		internal static SPSqlCommand proc_AM_DeleteSiteSubscriptionData(Guid? SiteSubscriptionId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_DeleteSiteSubscriptionData");
				if (SiteSubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x0018F470 File Offset: 0x0018D670
		internal static SPSqlCommand proc_AM_DisablePrincipals(out SPStoredProceduresAppMng.tvpArrayOfGuids ClientIds, int? DisableFlag)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_DisablePrincipals");
				ClientIds = new SPStoredProceduresAppMng.tvpArrayOfGuids(spsqlCommand, "@ClientIds");
				if (DisableFlag == null)
				{
					spsqlCommand.Parameters.Add("@DisableFlag", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DisableFlag", SqlDbType.Int).Value = DisableFlag.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x0018F500 File Offset: 0x0018D700
		internal static SPSqlCommand proc_AM_DoesSiteSubscriptionDataExist(Guid? SiteSubscriptionId, out SqlParameter DataExists)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_DoesSiteSubscriptionDataExist");
				if (SiteSubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
				}
				DataExists = spsqlCommand.Parameters.Add("@DataExists", SqlDbType.Bit);
				DataExists.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x0018F5A0 File Offset: 0x0018D7A0
		internal static SPSqlCommand proc_AM_GetAppAttributionData(byte[] CompositePartitionKey, string ContentMarket)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (ContentMarket != null && ContentMarket.Length > 10)
			{
				throw new ArgumentException("Length of parameter ContentMarket exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetAppAttributionData");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (ContentMarket == null)
				{
					spsqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = ContentMarket;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016D2 RID: 5842 RVA: 0x0018F67C File Offset: 0x0018D87C
		internal static SPSqlCommand proc_AM_GetAppPrincipal(byte[] CompositePartitionKey)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetAppPrincipal");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016D3 RID: 5843 RVA: 0x0018F708 File Offset: 0x0018D908
		internal static SPSqlCommand proc_AM_GetAppPrincipalHavingPerms(int? MaxItemCountToFetch, out SqlParameter RangeStart, out SqlParameter RangeEnd)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetAppPrincipalHavingPerms");
				if (MaxItemCountToFetch == null)
				{
					spsqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = MaxItemCountToFetch.Value;
				}
				RangeStart = spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
				RangeStart.Direction = ParameterDirection.Output;
				RangeEnd = spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
				RangeEnd.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016D4 RID: 5844 RVA: 0x0018F7CC File Offset: 0x0018D9CC
		internal static SPSqlCommand proc_AM_GetAppPrincipalHavingPermsWithUserIdentity(int? MaxItemCountToFetch, out SqlParameter RangeStart, out SqlParameter RangeEnd, string UserIdentity)
		{
			if (UserIdentity != null && UserIdentity.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserIdentity exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetAppPrincipalHavingPermsWithUserIdentity");
				if (MaxItemCountToFetch == null)
				{
					spsqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = MaxItemCountToFetch.Value;
				}
				RangeStart = spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
				RangeStart.Direction = ParameterDirection.Output;
				RangeEnd = spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
				RangeEnd.Direction = ParameterDirection.Output;
				if (UserIdentity == null)
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x0018F8E4 File Offset: 0x0018DAE4
		internal static SPSqlCommand proc_AM_GetAppPrincipalPerms(byte[] CompositePartitionKey, Guid? ProviderTypeId, bool? AllowDelegateAppPartitionKey)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetAppPrincipalPerms");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (ProviderTypeId == null)
				{
					spsqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = ProviderTypeId.Value;
				}
				if (AllowDelegateAppPartitionKey != null)
				{
					spsqlCommand.Parameters.Add("@AllowDelegateAppPartitionKey", SqlDbType.Bit).Value = AllowDelegateAppPartitionKey.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x0018F9E4 File Offset: 0x0018DBE4
		internal static SPSqlCommand proc_AM_GetAppPrincipalPermsWithUserIdentity(byte[] CompositePartitionKey, Guid? ProviderTypeId, bool? AllowDelegateAppPartitionKey, string UserIdentity)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (UserIdentity != null && UserIdentity.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserIdentity exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetAppPrincipalPermsWithUserIdentity");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (ProviderTypeId == null)
				{
					spsqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = ProviderTypeId.Value;
				}
				if (AllowDelegateAppPartitionKey != null)
				{
					spsqlCommand.Parameters.Add("@AllowDelegateAppPartitionKey", SqlDbType.Bit).Value = AllowDelegateAppPartitionKey.Value;
				}
				if (UserIdentity == null)
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x0018FB38 File Offset: 0x0018DD38
		internal static SPSqlCommand proc_AM_GetApprovedApp(byte[] CompositePartitionKey, Guid? ProductId)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetApprovedApp");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (ProductId == null)
				{
					spsqlCommand.Parameters.Add("@ProductId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ProductId", SqlDbType.UniqueIdentifier).Value = ProductId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x0018FC10 File Offset: 0x0018DE10
		internal static SPSqlCommand proc_AM_GetApprovedApps(byte[] CompositePartitionKey)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetApprovedApps");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x0018FC9C File Offset: 0x0018DE9C
		internal static SPSqlCommand proc_AM_GetApps(int? MaxRows, out SqlParameter RangeStart, out SqlParameter RangeEnd)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetApps");
				if (MaxRows == null)
				{
					spsqlCommand.Parameters.Add("@MaxRows", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaxRows", SqlDbType.Int).Value = MaxRows.Value;
				}
				RangeStart = spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
				RangeStart.Direction = ParameterDirection.Output;
				RangeEnd = spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
				RangeEnd.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x0018FD60 File Offset: 0x0018DF60
		internal static SPSqlCommand proc_AM_GetAppSiteContexts(byte[] CompositePartitionKey, string UserIdentity)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (UserIdentity != null && UserIdentity.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserIdentity exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetAppSiteContexts");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (UserIdentity == null)
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x0018FE3C File Offset: 0x0018E03C
		internal static SPSqlCommand proc_AM_GetDeploymentId(byte[] CompositePartitionKey, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetDeploymentId");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = CompositePartitionKey;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x0018FEE0 File Offset: 0x0018E0E0
		internal static SPSqlCommand proc_AM_GetEntitledApps(string UserKey, int? MaxItemCountToFetch, long? SubTypeQueryBitMask, out SqlParameter RangeStart, out SqlParameter RangeEnd)
		{
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetEntitledApps");
				if (UserKey == null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				if (MaxItemCountToFetch == null)
				{
					spsqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = MaxItemCountToFetch.Value;
				}
				if (SubTypeQueryBitMask == null)
				{
					spsqlCommand.Parameters.Add("@SubTypeQueryBitMask", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubTypeQueryBitMask", SqlDbType.BigInt).Value = SubTypeQueryBitMask.Value;
				}
				RangeStart = spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
				RangeStart.Direction = ParameterDirection.Output;
				RangeEnd = spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
				RangeEnd.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x00190050 File Offset: 0x0018E250
		internal static SPSqlCommand proc_AM_GetLicenseDirectorsForLicenseById(Guid? LicenseId, byte[] CompositePartitionKey, string UserKey, int? PageSize, int? StartingUserNumber, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetLicenseDirectorsForLicenseById");
				if (LicenseId == null)
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
				}
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (UserKey == null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				if (PageSize == null)
				{
					spsqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize.Value;
				}
				if (StartingUserNumber == null)
				{
					spsqlCommand.Parameters.Add("@StartingUserNumber", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@StartingUserNumber", SqlDbType.Int).Value = StartingUserNumber.Value;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x00190230 File Offset: 0x0018E430
		internal static SPSqlCommand proc_AM_GetManageableAppLicenseById(Guid? LicenseId, byte[] CompositePartitionKey, string UserKey, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetManageableAppLicenseById");
				if (LicenseId == null)
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
				}
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (UserKey == null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x00190374 File Offset: 0x0018E574
		internal static SPSqlCommand proc_AM_GetManageableAppLicenses(string UserKey, int? MaxItemCountToFetch, out SqlParameter RangeStart, out SqlParameter RangeEnd)
		{
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetManageableAppLicenses");
				if (UserKey != null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				if (MaxItemCountToFetch == null)
				{
					spsqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = MaxItemCountToFetch.Value;
				}
				RangeStart = spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
				RangeStart.Direction = ParameterDirection.Output;
				RangeEnd = spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
				RangeEnd.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x00190470 File Offset: 0x0018E670
		internal static SPSqlCommand proc_AM_GetManageableAppLicensesForApp(string UserKey, byte[] CompositePartitionKey, int? LimitCount, out SqlParameter ErrorCode)
		{
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetManageableAppLicensesForApp");
				if (UserKey != null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (LimitCount == null)
				{
					spsqlCommand.Parameters.Add("@LimitCount", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LimitCount", SqlDbType.Int).Value = LimitCount.Value;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x00190594 File Offset: 0x0018E794
		internal static SPSqlCommand proc_AM_GetManageableAppLicensesForProductIds(out SPStoredProceduresAppMng.tvpCompositePartitionKeyList CompositePartitionKeys, out SqlParameter RangeStart, out SqlParameter RangeEnd)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetManageableAppLicensesForProductIds");
				CompositePartitionKeys = new SPStoredProceduresAppMng.tvpCompositePartitionKeyList(spsqlCommand, "@CompositePartitionKeys");
				RangeStart = spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
				RangeStart.Direction = ParameterDirection.Output;
				RangeEnd = spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
				RangeEnd.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x00190620 File Offset: 0x0018E820
		internal static SPSqlCommand proc_AM_GetManageableApps(string UserKey, int? MaxItemCountToFetch, out SqlParameter RangeStart, out SqlParameter RangeEnd)
		{
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetManageableApps");
				if (UserKey == null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				if (MaxItemCountToFetch == null)
				{
					spsqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = MaxItemCountToFetch.Value;
				}
				RangeStart = spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
				RangeStart.Direction = ParameterDirection.Output;
				RangeEnd = spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
				RangeEnd.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x00190738 File Offset: 0x0018E938
		internal static SPSqlCommand proc_AM_GetManageableSubsetForProductIds(string UserKey, out SPStoredProceduresAppMng.tvpCompositePartitionKeyList CompositePartitionKeyList, out SqlParameter RangeStart, out SqlParameter RangeEnd)
		{
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetManageableSubsetForProductIds");
				if (UserKey == null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				CompositePartitionKeyList = new SPStoredProceduresAppMng.tvpCompositePartitionKeyList(spsqlCommand, "@CompositePartitionKeyList");
				RangeStart = spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
				RangeStart.Direction = ParameterDirection.Output;
				RangeEnd = spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
				RangeEnd.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x00190818 File Offset: 0x0018EA18
		internal static SPSqlCommand proc_AM_GetSiteSubscriptionAppSeatData(byte[] CompositePartitionKey, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetSiteSubscriptionAppSeatData");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = CompositePartitionKey;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x001908BC File Offset: 0x0018EABC
		internal static SPSqlCommand proc_AM_GetSiteSubscriptionData(Guid? SiteSubscriptionId)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetSiteSubscriptionData");
				if (SiteSubscriptionId == null)
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x00190940 File Offset: 0x0018EB40
		internal static SPSqlCommand proc_AM_GetSiteSubscriptionIds()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetSiteSubscriptionIds");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x0019097C File Offset: 0x0018EB7C
		internal static SPSqlCommand proc_AM_GetUserAssignmentsForLicenseById(Guid? LicenseId, byte[] CompositePartitionKey, string UserKey, int? PageSize, int? StartingUserNumber, out SPStoredProceduresAppMng.tvpUserList SearchedUsers, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_GetUserAssignmentsForLicenseById");
				if (LicenseId == null)
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
				}
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (UserKey == null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				if (PageSize == null)
				{
					spsqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize.Value;
				}
				if (StartingUserNumber == null)
				{
					spsqlCommand.Parameters.Add("@StartingUserNumber", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@StartingUserNumber", SqlDbType.Int).Value = StartingUserNumber.Value;
				}
				SearchedUsers = new SPStoredProceduresAppMng.tvpUserList(spsqlCommand, "@SearchedUsers");
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x00190B6C File Offset: 0x0018ED6C
		internal static SPSqlCommand proc_AM_ImportLicense(byte[] CompositePartitionKey, Guid? LicenseId, string AppName, string UserIdentity, string UserKey, string PurchaserIdentity, byte? LicenseType, byte? OmexLicenseType, int? MaxUserCount, DateTime? ExpirationDate, string AssetId, Guid? DeploymentId, DateTime? LicenseAcquisitionDate, DateTime? TokenExpiryDate, string ContentMarket, string BillingMarket, string IconUrl, string ProviderName, string RawXMLEntitlementToken, bool? IsTestLicense, long? AppSubType, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (AppName != null && AppName.Length > 1024)
			{
				throw new ArgumentException("Length of parameter AppName exceeds specified max for the column");
			}
			if (UserIdentity != null && UserIdentity.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserIdentity exceeds specified max for the column");
			}
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			if (PurchaserIdentity != null && PurchaserIdentity.Length > 16)
			{
				throw new ArgumentException("Length of parameter PurchaserIdentity exceeds specified max for the column");
			}
			if (AssetId != null && AssetId.Length > 14)
			{
				throw new ArgumentException("Length of parameter AssetId exceeds specified max for the column");
			}
			if (ContentMarket != null && ContentMarket.Length > 10)
			{
				throw new ArgumentException("Length of parameter ContentMarket exceeds specified max for the column");
			}
			if (BillingMarket != null && BillingMarket.Length > 2)
			{
				throw new ArgumentException("Length of parameter BillingMarket exceeds specified max for the column");
			}
			if (IconUrl != null && IconUrl.Length > 255)
			{
				throw new ArgumentException("Length of parameter IconUrl exceeds specified max for the column");
			}
			if (ProviderName != null && ProviderName.Length > 255)
			{
				throw new ArgumentException("Length of parameter ProviderName exceeds specified max for the column");
			}
			if (RawXMLEntitlementToken != null && RawXMLEntitlementToken.Length > 512)
			{
				throw new ArgumentException("Length of parameter RawXMLEntitlementToken exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_ImportLicense");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (LicenseId == null)
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
				}
				if (AppName == null)
				{
					spsqlCommand.Parameters.Add("@AppName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppName", SqlDbType.NVarChar).Value = AppName;
				}
				if (UserIdentity == null)
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
				}
				if (UserKey == null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				if (PurchaserIdentity == null)
				{
					spsqlCommand.Parameters.Add("@PurchaserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@PurchaserIdentity", SqlDbType.NVarChar).Value = PurchaserIdentity;
				}
				byte? b = LicenseType;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@LicenseType", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseType", SqlDbType.TinyInt).Value = LicenseType.Value;
				}
				byte? b2 = OmexLicenseType;
				int? num2 = ((b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null);
				if (num2 == null)
				{
					spsqlCommand.Parameters.Add("@OmexLicenseType", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@OmexLicenseType", SqlDbType.TinyInt).Value = OmexLicenseType.Value;
				}
				if (MaxUserCount == null)
				{
					spsqlCommand.Parameters.Add("@MaxUserCount", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaxUserCount", SqlDbType.Int).Value = MaxUserCount.Value;
				}
				if (ExpirationDate == null)
				{
					spsqlCommand.Parameters.Add("@ExpirationDate", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ExpirationDate", SqlDbType.DateTime).Value = ExpirationDate.Value;
				}
				if (AssetId == null)
				{
					spsqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = AssetId;
				}
				if (DeploymentId == null)
				{
					spsqlCommand.Parameters.Add("@DeploymentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DeploymentId", SqlDbType.UniqueIdentifier).Value = DeploymentId.Value;
				}
				if (LicenseAcquisitionDate == null)
				{
					spsqlCommand.Parameters.Add("@LicenseAcquisitionDate", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseAcquisitionDate", SqlDbType.DateTime).Value = LicenseAcquisitionDate.Value;
				}
				if (TokenExpiryDate == null)
				{
					spsqlCommand.Parameters.Add("@TokenExpiryDate", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@TokenExpiryDate", SqlDbType.DateTime).Value = TokenExpiryDate.Value;
				}
				if (ContentMarket == null)
				{
					spsqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = ContentMarket;
				}
				if (BillingMarket == null)
				{
					spsqlCommand.Parameters.Add("@BillingMarket", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@BillingMarket", SqlDbType.NVarChar).Value = BillingMarket;
				}
				if (IconUrl == null)
				{
					spsqlCommand.Parameters.Add("@IconUrl", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@IconUrl", SqlDbType.NVarChar).Value = IconUrl;
				}
				if (ProviderName == null)
				{
					spsqlCommand.Parameters.Add("@ProviderName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ProviderName", SqlDbType.NVarChar).Value = ProviderName;
				}
				if (RawXMLEntitlementToken == null)
				{
					spsqlCommand.Parameters.Add("@RawXMLEntitlementToken", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RawXMLEntitlementToken", SqlDbType.NVarChar).Value = RawXMLEntitlementToken;
				}
				if (IsTestLicense == null)
				{
					spsqlCommand.Parameters.Add("@IsTestLicense", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@IsTestLicense", SqlDbType.Bit).Value = IsTestLicense.Value;
				}
				if (AppSubType == null)
				{
					spsqlCommand.Parameters.Add("@AppSubType", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppSubType", SqlDbType.BigInt).Value = AppSubType.Value;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x0019129C File Offset: 0x0018F49C
		internal static SPSqlCommand proc_AM_IncrementSiteSubscriptionAppInstanceCounter(byte[] CompositePartitionKey, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_IncrementSiteSubscriptionAppInstanceCounter");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = CompositePartitionKey;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x00191340 File Offset: 0x0018F540
		internal static SPSqlCommand proc_AM_InternalDeleteLicense(Guid? LicenseId, byte[] CompositePartitionKey)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_InternalDeleteLicense");
				if (LicenseId == null)
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
				}
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x00191414 File Offset: 0x0018F614
		internal static SPSqlCommand proc_AM_InternalInsertLicense(byte[] CompositePartitionKey, Guid? LicenseId, string UserIdentity, string UserKey, string PurchaserIdentity, byte? LicenseType, byte? OmexLicenseType, int? MaxUserCount, out SqlParameter CurrentUserCount, DateTime? ExpirationDate, string AssetId, Guid? DeploymentId, DateTime? LicenseAcquisitionDate, DateTime? TokenExpiryDate, string ContentMarket, string BillingMarket, string RawXMLEntitlementToken, DateTime? RetryRenewalAfter, bool? IsPending, bool? IsTestLicense)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (UserIdentity != null && UserIdentity.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserIdentity exceeds specified max for the column");
			}
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			if (PurchaserIdentity != null && PurchaserIdentity.Length > 16)
			{
				throw new ArgumentException("Length of parameter PurchaserIdentity exceeds specified max for the column");
			}
			if (AssetId != null && AssetId.Length > 14)
			{
				throw new ArgumentException("Length of parameter AssetId exceeds specified max for the column");
			}
			if (ContentMarket != null && ContentMarket.Length > 10)
			{
				throw new ArgumentException("Length of parameter ContentMarket exceeds specified max for the column");
			}
			if (BillingMarket != null && BillingMarket.Length > 2)
			{
				throw new ArgumentException("Length of parameter BillingMarket exceeds specified max for the column");
			}
			if (RawXMLEntitlementToken != null && RawXMLEntitlementToken.Length > 512)
			{
				throw new ArgumentException("Length of parameter RawXMLEntitlementToken exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_InternalInsertLicense");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (LicenseId == null)
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
				}
				if (UserIdentity == null)
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
				}
				if (UserKey == null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				if (PurchaserIdentity == null)
				{
					spsqlCommand.Parameters.Add("@PurchaserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@PurchaserIdentity", SqlDbType.NVarChar).Value = PurchaserIdentity;
				}
				byte? b = LicenseType;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@LicenseType", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseType", SqlDbType.TinyInt).Value = LicenseType.Value;
				}
				byte? b2 = OmexLicenseType;
				int? num2 = ((b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null);
				if (num2 == null)
				{
					spsqlCommand.Parameters.Add("@OmexLicenseType", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@OmexLicenseType", SqlDbType.TinyInt).Value = OmexLicenseType.Value;
				}
				if (MaxUserCount == null)
				{
					spsqlCommand.Parameters.Add("@MaxUserCount", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaxUserCount", SqlDbType.Int).Value = MaxUserCount.Value;
				}
				CurrentUserCount = spsqlCommand.Parameters.Add("@CurrentUserCount", SqlDbType.Int);
				CurrentUserCount.Direction = ParameterDirection.Output;
				if (ExpirationDate == null)
				{
					spsqlCommand.Parameters.Add("@ExpirationDate", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ExpirationDate", SqlDbType.DateTime).Value = ExpirationDate.Value;
				}
				if (AssetId == null)
				{
					spsqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = AssetId;
				}
				if (DeploymentId == null)
				{
					spsqlCommand.Parameters.Add("@DeploymentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DeploymentId", SqlDbType.UniqueIdentifier).Value = DeploymentId.Value;
				}
				if (LicenseAcquisitionDate == null)
				{
					spsqlCommand.Parameters.Add("@LicenseAcquisitionDate", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseAcquisitionDate", SqlDbType.DateTime).Value = LicenseAcquisitionDate.Value;
				}
				if (TokenExpiryDate == null)
				{
					spsqlCommand.Parameters.Add("@TokenExpiryDate", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@TokenExpiryDate", SqlDbType.DateTime).Value = TokenExpiryDate.Value;
				}
				if (ContentMarket == null)
				{
					spsqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = ContentMarket;
				}
				if (BillingMarket == null)
				{
					spsqlCommand.Parameters.Add("@BillingMarket", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@BillingMarket", SqlDbType.NVarChar).Value = BillingMarket;
				}
				if (RawXMLEntitlementToken == null)
				{
					spsqlCommand.Parameters.Add("@RawXMLEntitlementToken", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RawXMLEntitlementToken", SqlDbType.NVarChar).Value = RawXMLEntitlementToken;
				}
				if (RetryRenewalAfter == null)
				{
					spsqlCommand.Parameters.Add("@RetryRenewalAfter", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RetryRenewalAfter", SqlDbType.DateTime).Value = RetryRenewalAfter.Value;
				}
				if (IsPending == null)
				{
					spsqlCommand.Parameters.Add("@IsPending", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@IsPending", SqlDbType.Bit).Value = IsPending.Value;
				}
				if (IsTestLicense == null)
				{
					spsqlCommand.Parameters.Add("@IsTestLicense", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@IsTestLicense", SqlDbType.Bit).Value = IsTestLicense.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016EC RID: 5868 RVA: 0x00191A84 File Offset: 0x0018FC84
		internal static SPSqlCommand proc_AM_InternalUpdateLicense(byte[] CompositePartitionKey, Guid? LicenseId, string UserIdentity, string UserKey, int? MaxUserCount, out SqlParameter CurrentUserCount, byte? LicenseType, byte? OmexLicenseType, string PurchaserIdentity, byte? OldLicenseType, DateTime? ExpirationDate, string AssetId, Guid? DeploymentId, DateTime? LicenseAcquisitionDate, DateTime? TokenExpiryDate, string ContentMarket, string BillingMarket, string RawXMLEntitlementToken, DateTime? RetryRenewalAfter, bool? IsPending, bool? IsTestLicense)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (UserIdentity != null && UserIdentity.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserIdentity exceeds specified max for the column");
			}
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			if (PurchaserIdentity != null && PurchaserIdentity.Length > 16)
			{
				throw new ArgumentException("Length of parameter PurchaserIdentity exceeds specified max for the column");
			}
			if (AssetId != null && AssetId.Length > 14)
			{
				throw new ArgumentException("Length of parameter AssetId exceeds specified max for the column");
			}
			if (ContentMarket != null && ContentMarket.Length > 10)
			{
				throw new ArgumentException("Length of parameter ContentMarket exceeds specified max for the column");
			}
			if (BillingMarket != null && BillingMarket.Length > 2)
			{
				throw new ArgumentException("Length of parameter BillingMarket exceeds specified max for the column");
			}
			if (RawXMLEntitlementToken != null && RawXMLEntitlementToken.Length > 512)
			{
				throw new ArgumentException("Length of parameter RawXMLEntitlementToken exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_InternalUpdateLicense");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (LicenseId == null)
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
				}
				if (UserIdentity == null)
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
				}
				if (UserKey == null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				if (MaxUserCount == null)
				{
					spsqlCommand.Parameters.Add("@MaxUserCount", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaxUserCount", SqlDbType.Int).Value = MaxUserCount.Value;
				}
				CurrentUserCount = spsqlCommand.Parameters.Add("@CurrentUserCount", SqlDbType.Int);
				CurrentUserCount.Direction = ParameterDirection.Output;
				byte? b = LicenseType;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@LicenseType", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseType", SqlDbType.TinyInt).Value = LicenseType.Value;
				}
				byte? b2 = OmexLicenseType;
				int? num2 = ((b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null);
				if (num2 == null)
				{
					spsqlCommand.Parameters.Add("@OmexLicenseType", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@OmexLicenseType", SqlDbType.TinyInt).Value = OmexLicenseType.Value;
				}
				if (PurchaserIdentity == null)
				{
					spsqlCommand.Parameters.Add("@PurchaserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@PurchaserIdentity", SqlDbType.NVarChar).Value = PurchaserIdentity;
				}
				byte? b3 = OldLicenseType;
				int? num3 = ((b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
				if (num3 == null)
				{
					spsqlCommand.Parameters.Add("@OldLicenseType", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@OldLicenseType", SqlDbType.TinyInt).Value = OldLicenseType.Value;
				}
				if (ExpirationDate == null)
				{
					spsqlCommand.Parameters.Add("@ExpirationDate", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ExpirationDate", SqlDbType.DateTime).Value = ExpirationDate.Value;
				}
				if (AssetId == null)
				{
					spsqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = AssetId;
				}
				if (DeploymentId == null)
				{
					spsqlCommand.Parameters.Add("@DeploymentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DeploymentId", SqlDbType.UniqueIdentifier).Value = DeploymentId.Value;
				}
				if (LicenseAcquisitionDate == null)
				{
					spsqlCommand.Parameters.Add("@LicenseAcquisitionDate", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseAcquisitionDate", SqlDbType.DateTime).Value = LicenseAcquisitionDate.Value;
				}
				if (TokenExpiryDate == null)
				{
					spsqlCommand.Parameters.Add("@TokenExpiryDate", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@TokenExpiryDate", SqlDbType.DateTime).Value = TokenExpiryDate.Value;
				}
				if (ContentMarket == null)
				{
					spsqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = ContentMarket;
				}
				if (BillingMarket == null)
				{
					spsqlCommand.Parameters.Add("@BillingMarket", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@BillingMarket", SqlDbType.NVarChar).Value = BillingMarket;
				}
				if (RawXMLEntitlementToken == null)
				{
					spsqlCommand.Parameters.Add("@RawXMLEntitlementToken", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RawXMLEntitlementToken", SqlDbType.NVarChar).Value = RawXMLEntitlementToken;
				}
				if (RetryRenewalAfter == null)
				{
					spsqlCommand.Parameters.Add("@RetryRenewalAfter", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RetryRenewalAfter", SqlDbType.DateTime).Value = RetryRenewalAfter.Value;
				}
				if (IsPending == null)
				{
					spsqlCommand.Parameters.Add("@IsPending", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@IsPending", SqlDbType.Bit).Value = IsPending.Value;
				}
				if (IsTestLicense == null)
				{
					spsqlCommand.Parameters.Add("@IsTestLicense", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@IsTestLicense", SqlDbType.Bit).Value = IsTestLicense.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x00192164 File Offset: 0x00190364
		internal static SPSqlCommand proc_AM_PutAppPrincipal(byte[] CompositePartitionKey, string Title, string RedirectUrl, string Realm, bool? AuthoritySource, bool? IsInternalDirectoryOnlyApp)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (Title != null && Title.Length > 255)
			{
				throw new ArgumentException("Length of parameter Title exceeds specified max for the column");
			}
			if (RedirectUrl != null && RedirectUrl.Length > 255)
			{
				throw new ArgumentException("Length of parameter RedirectUrl exceeds specified max for the column");
			}
			if (Realm != null && Realm.Length > 4000)
			{
				throw new ArgumentException("Length of parameter Realm exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_PutAppPrincipal");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (Title == null)
				{
					spsqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = Title;
				}
				if (RedirectUrl == null)
				{
					spsqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = RedirectUrl;
				}
				if (Realm == null)
				{
					spsqlCommand.Parameters.Add("@Realm", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Realm", SqlDbType.NVarChar).Value = Realm;
				}
				if (AuthoritySource == null)
				{
					spsqlCommand.Parameters.Add("@AuthoritySource", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AuthoritySource", SqlDbType.Bit).Value = AuthoritySource.Value;
				}
				if (IsInternalDirectoryOnlyApp != null)
				{
					spsqlCommand.Parameters.Add("@IsInternalDirectoryOnlyApp", SqlDbType.Bit).Value = IsInternalDirectoryOnlyApp.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x0019236C File Offset: 0x0019056C
		internal static SPSqlCommand proc_AM_PutAppPrincipalAppInstance(byte[] CompositePartitionKey, Guid? AppInstanceId, Guid? ProductId, string AssetId, string ContentMarket, byte? AppSource)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (AssetId != null && AssetId.Length > 16)
			{
				throw new ArgumentException("Length of parameter AssetId exceeds specified max for the column");
			}
			if (ContentMarket != null && ContentMarket.Length > 10)
			{
				throw new ArgumentException("Length of parameter ContentMarket exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_PutAppPrincipalAppInstance");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (AppInstanceId == null)
				{
					spsqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = AppInstanceId.Value;
				}
				if (ProductId == null)
				{
					spsqlCommand.Parameters.Add("@ProductId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ProductId", SqlDbType.UniqueIdentifier).Value = ProductId.Value;
				}
				if (AssetId == null)
				{
					spsqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = AssetId;
				}
				if (ContentMarket == null)
				{
					spsqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = ContentMarket;
				}
				byte? b = AppSource;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@AppSource", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppSource", SqlDbType.TinyInt).Value = AppSource.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x001925AC File Offset: 0x001907AC
		internal static SPSqlCommand proc_AM_PutAppPrincipalPerm(byte[] CompositePartitionKey, string Title, string RedirectUrl, string Realm, bool? AuthoritySource, Guid? ProviderTypeId, byte[] Perm, int? Version, out SqlParameter NewVersion)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (Title != null && Title.Length > 255)
			{
				throw new ArgumentException("Length of parameter Title exceeds specified max for the column");
			}
			if (RedirectUrl != null && RedirectUrl.Length > 255)
			{
				throw new ArgumentException("Length of parameter RedirectUrl exceeds specified max for the column");
			}
			if (Realm != null && Realm.Length > 4000)
			{
				throw new ArgumentException("Length of parameter Realm exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_PutAppPrincipalPerm");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (Title == null)
				{
					spsqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = Title;
				}
				if (RedirectUrl == null)
				{
					spsqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = RedirectUrl;
				}
				if (Realm == null)
				{
					spsqlCommand.Parameters.Add("@Realm", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Realm", SqlDbType.NVarChar).Value = Realm;
				}
				if (AuthoritySource == null)
				{
					spsqlCommand.Parameters.Add("@AuthoritySource", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AuthoritySource", SqlDbType.Bit).Value = AuthoritySource.Value;
				}
				if (ProviderTypeId == null)
				{
					spsqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = ProviderTypeId.Value;
				}
				if (Perm == null)
				{
					spsqlCommand.Parameters.Add("@Perm", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Perm", SqlDbType.VarBinary).Value = Perm;
				}
				if (Version == null)
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.Int).Value = Version.Value;
				}
				NewVersion = spsqlCommand.Parameters.Add("@NewVersion", SqlDbType.Int);
				NewVersion.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x00192874 File Offset: 0x00190A74
		internal static SPSqlCommand proc_AM_PutAppPrincipalPermWithUserIdentity(byte[] CompositePartitionKey, string Title, string RedirectUrl, string Realm, bool? AuthoritySource, Guid? ProviderTypeId, byte[] Perm, int? Version, out SqlParameter NewVersion, string UserIdentity)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (Title != null && Title.Length > 255)
			{
				throw new ArgumentException("Length of parameter Title exceeds specified max for the column");
			}
			if (RedirectUrl != null && RedirectUrl.Length > 255)
			{
				throw new ArgumentException("Length of parameter RedirectUrl exceeds specified max for the column");
			}
			if (Realm != null && Realm.Length > 4000)
			{
				throw new ArgumentException("Length of parameter Realm exceeds specified max for the column");
			}
			if (UserIdentity != null && UserIdentity.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserIdentity exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_PutAppPrincipalPermWithUserIdentity");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (Title == null)
				{
					spsqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = Title;
				}
				if (RedirectUrl == null)
				{
					spsqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = RedirectUrl;
				}
				if (Realm == null)
				{
					spsqlCommand.Parameters.Add("@Realm", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Realm", SqlDbType.NVarChar).Value = Realm;
				}
				if (AuthoritySource == null)
				{
					spsqlCommand.Parameters.Add("@AuthoritySource", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AuthoritySource", SqlDbType.Bit).Value = AuthoritySource.Value;
				}
				if (ProviderTypeId == null)
				{
					spsqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = ProviderTypeId.Value;
				}
				if (Perm == null)
				{
					spsqlCommand.Parameters.Add("@Perm", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Perm", SqlDbType.VarBinary).Value = Perm;
				}
				if (Version == null)
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.Int).Value = Version.Value;
				}
				NewVersion = spsqlCommand.Parameters.Add("@NewVersion", SqlDbType.Int);
				NewVersion.Direction = ParameterDirection.Output;
				if (UserIdentity == null)
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x00192B94 File Offset: 0x00190D94
		internal static SPSqlCommand proc_AM_PutAppPrincipalUserRevocation(byte[] CompositePartitionKey, string UserIdentity, DateTime? Revoked)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (UserIdentity != null && UserIdentity.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserIdentity exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_PutAppPrincipalUserRevocation");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (UserIdentity == null)
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
				}
				if (Revoked == null)
				{
					spsqlCommand.Parameters.Add("@Revoked", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Revoked", SqlDbType.DateTime).Value = Revoked.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x00192CBC File Offset: 0x00190EBC
		internal static SPSqlCommand proc_AM_PutAppSiteContexts(byte[] CompositePartitionKey, string UserIdentity, string SiteContexts)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (UserIdentity != null && UserIdentity.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserIdentity exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_PutAppSiteContexts");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (UserIdentity == null)
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
				}
				if (SiteContexts == null)
				{
					spsqlCommand.Parameters.Add("@SiteContexts", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SiteContexts", SqlDbType.NVarChar).Value = SiteContexts;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016F3 RID: 5875 RVA: 0x00192DD4 File Offset: 0x00190FD4
		internal static SPSqlCommand proc_AM_RegisterOAuthAppIdWithProduct(byte[] CompositePartitionKey, string AppId, Guid? AppInstanceId, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (AppId != null && AppId.Length > 256)
			{
				throw new ArgumentException("Length of parameter AppId exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_RegisterOAuthAppIdWithProduct");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (AppId == null)
				{
					spsqlCommand.Parameters.Add("@AppId", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppId", SqlDbType.NVarChar).Value = AppId;
				}
				if (AppInstanceId == null)
				{
					spsqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = AppInstanceId.Value;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x00192F18 File Offset: 0x00191118
		internal static SPSqlCommand proc_AM_RemoveAppPrincipalAppInstancePerms(byte[] CompositePartitionKey, Guid? AppInstanceId, out SqlParameter AllPermsRemoved)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_RemoveAppPrincipalAppInstancePerms");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (AppInstanceId == null)
				{
					spsqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = AppInstanceId.Value;
				}
				AllPermsRemoved = spsqlCommand.Parameters.Add("@AllPermsRemoved", SqlDbType.Bit);
				AllPermsRemoved.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x00193008 File Offset: 0x00191208
		internal static SPSqlCommand proc_AM_RemoveAppPrincipalPerms(byte[] CompositePartitionKey, Guid? ProviderTypeId)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_RemoveAppPrincipalPerms");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (ProviderTypeId == null)
				{
					spsqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = ProviderTypeId.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016F6 RID: 5878 RVA: 0x001930E0 File Offset: 0x001912E0
		internal static SPSqlCommand proc_AM_RemoveAppPrincipalPermsWithUserIdentity(byte[] CompositePartitionKey, Guid? ProviderTypeId, string UserIdentity)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (UserIdentity != null && UserIdentity.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserIdentity exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_RemoveAppPrincipalPermsWithUserIdentity");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (ProviderTypeId == null)
				{
					spsqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = ProviderTypeId.Value;
				}
				if (UserIdentity == null)
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x0019320C File Offset: 0x0019140C
		internal static SPSqlCommand proc_AM_RemoveApprovedAppById(byte[] CompositePartitionKey, Guid? Id)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_RemoveApprovedAppById");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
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

		// Token: 0x060016F8 RID: 5880 RVA: 0x001932E4 File Offset: 0x001914E4
		internal static SPSqlCommand proc_AM_RemoveLicenseDirectors(out SPStoredProceduresAppMng.tvpUserList Users, Guid? LicenseId, byte[] CompositePartitionKey, string UserKey, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_RemoveLicenseDirectors");
				Users = new SPStoredProceduresAppMng.tvpUserList(spsqlCommand, "@Users");
				if (LicenseId == null)
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
				}
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (UserKey == null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x00193434 File Offset: 0x00191634
		internal static SPSqlCommand proc_AM_RemoveRegisteredOAuthAppId(byte[] CompositePartitionKey, string AppId, Guid? AppInstanceId, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (AppId != null && AppId.Length > 256)
			{
				throw new ArgumentException("Length of parameter AppId exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_RemoveRegisteredOAuthAppId");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (AppId == null)
				{
					spsqlCommand.Parameters.Add("@AppId", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppId", SqlDbType.NVarChar).Value = AppId;
				}
				if (AppInstanceId == null)
				{
					spsqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = AppInstanceId.Value;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x00193578 File Offset: 0x00191778
		internal static SPSqlCommand proc_AM_RemoveUserLicenseAssignments(out SPStoredProceduresAppMng.tvpUserList Users, Guid? LicenseId, byte[] CompositePartitionKey, string UserKey, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (UserKey != null && UserKey.Length > 255)
			{
				throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_RemoveUserLicenseAssignments");
				Users = new SPStoredProceduresAppMng.tvpUserList(spsqlCommand, "@Users");
				if (LicenseId == null)
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
				}
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (UserKey == null)
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016FB RID: 5883 RVA: 0x001936C8 File Offset: 0x001918C8
		internal static SPSqlCommand proc_AM_SetAppPrincipalDelegateAppPartitionKey(byte[] CompositePartitionKey, byte[] DelegateAppPartitionKey)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			if (DelegateAppPartitionKey != null && DelegateAppPartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter DelegateAppPartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_SetAppPrincipalDelegateAppPartitionKey");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (DelegateAppPartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@DelegateAppPartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DelegateAppPartitionKey", SqlDbType.VarBinary).Value = DelegateAppPartitionKey;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x001937A4 File Offset: 0x001919A4
		internal static SPSqlCommand proc_AM_SetDeploymentId(byte[] CompositePartitionKey, Guid? NewDeploymentId, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_SetDeploymentId");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = CompositePartitionKey;
				}
				if (NewDeploymentId == null)
				{
					spsqlCommand.Parameters.Add("@NewDeploymentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@NewDeploymentId", SqlDbType.UniqueIdentifier).Value = NewDeploymentId.Value;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x00193890 File Offset: 0x00191A90
		internal static SPSqlCommand proc_AM_SetSiteSubscriptionAppInstanceCounter(byte[] CompositePartitionKey, int? Count, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_SetSiteSubscriptionAppInstanceCounter");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = CompositePartitionKey;
				}
				if (Count == null)
				{
					spsqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = Count.Value;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x0019397C File Offset: 0x00191B7C
		internal static SPSqlCommand proc_AM_SetSiteSubscriptionAppSeatData(byte[] CompositePartitionKey, double? AppSeatQuota, double? AppInstanceCountQuota, out SqlParameter ErrorCode)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_SetSiteSubscriptionAppSeatData");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = CompositePartitionKey;
				}
				if (AppSeatQuota == null)
				{
					spsqlCommand.Parameters.Add("@AppSeatQuota", SqlDbType.Float).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppSeatQuota", SqlDbType.Float).Value = AppSeatQuota.Value;
				}
				if (AppInstanceCountQuota == null)
				{
					spsqlCommand.Parameters.Add("@AppInstanceCountQuota", SqlDbType.Float).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppInstanceCountQuota", SqlDbType.Float).Value = AppInstanceCountQuota.Value;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x00193AB0 File Offset: 0x00191CB0
		internal static SPSqlCommand proc_AM_UpdateAppInstanceDeploymentData(byte[] CompositePartitionKey, Guid? AppInstanceId, string DeploymentData)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_UpdateAppInstanceDeploymentData");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (AppInstanceId == null)
				{
					spsqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = AppInstanceId.Value;
				}
				if (DeploymentData == null)
				{
					spsqlCommand.Parameters.Add("@DeploymentData", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DeploymentData", SqlDbType.NVarChar).Value = DeploymentData;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x00193BC0 File Offset: 0x00191DC0
		internal static SPSqlCommand proc_AM_UpdateAppPrincipalFlags(byte[] CompositePartitionKey, int? Flag, bool? SetOrClearFlags)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AM_UpdateAppPrincipalFlags");
				if (CompositePartitionKey == null)
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
				}
				if (Flag == null)
				{
					spsqlCommand.Parameters.Add("@Flag", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Flag", SqlDbType.Int).Value = Flag.Value;
				}
				if (SetOrClearFlags == null)
				{
					spsqlCommand.Parameters.Add("@SetOrClearFlags", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SetOrClearFlags", SqlDbType.Bit).Value = SetOrClearFlags.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x00193CDC File Offset: 0x00191EDC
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

		// Token: 0x06001702 RID: 5890 RVA: 0x00193D18 File Offset: 0x00191F18
		internal static SPSqlCommand proc_CheckInternalRangeContainment(out SqlParameter TargetRangeStart, out SqlParameter TargetRangeEnd, bool? ForWrite)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_CheckInternalRangeContainment");
				TargetRangeStart = spsqlCommand.Parameters.Add("@TargetRangeStart", SqlDbType.VarBinary, -1);
				TargetRangeStart.Direction = ParameterDirection.Output;
				TargetRangeEnd = spsqlCommand.Parameters.Add("@TargetRangeEnd", SqlDbType.VarBinary, -1);
				TargetRangeEnd.Direction = ParameterDirection.Output;
				if (ForWrite == null)
				{
					spsqlCommand.Parameters.Add("@ForWrite", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ForWrite", SqlDbType.Bit).Value = ForWrite.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x00193DD4 File Offset: 0x00191FD4
		internal static SPSqlCommand proc_ClearDeletedSubRange(bool? Upper, byte[] InitialDeletedSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, byte? MajorActionType, Guid? CorrelationId, string LogDetails, out SqlParameter ErrorCode)
		{
			if (InitialDeletedSubRangePoint != null && InitialDeletedSubRangePoint.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialDeletedSubRangePoint exceeds specified max for the column");
			}
			if (InitialRangeStart != null && InitialRangeStart.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeStart exceeds specified max for the column");
			}
			if (InitialRangeEnd != null && InitialRangeEnd.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeEnd exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ClearDeletedSubRange");
				if (Upper == null)
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
				}
				if (InitialDeletedSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@InitialDeletedSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialDeletedSubRangePoint", SqlDbType.VarBinary).Value = InitialDeletedSubRangePoint;
				}
				if (InitialRangeStart == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
				}
				if (InitialRangeEnd == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
				}
				byte? b = MajorActionType;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = MajorActionType.Value;
				}
				if (CorrelationId == null)
				{
					spsqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = CorrelationId.Value;
				}
				if (LogDetails == null)
				{
					spsqlCommand.Parameters.Add("@LogDetails", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LogDetails", SqlDbType.NVarChar).Value = LogDetails;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x00194068 File Offset: 0x00192268
		internal static SPSqlCommand proc_ClearPartitions(out SqlParameter RangeStart, out SqlParameter RangeEnd, int? Limit)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ClearPartitions");
				RangeStart = spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
				RangeStart.Direction = ParameterDirection.Output;
				RangeEnd = spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
				RangeEnd.Direction = ParameterDirection.Output;
				if (Limit == null)
				{
					spsqlCommand.Parameters.Add("@Limit", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Limit", SqlDbType.Int).Value = Limit.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001705 RID: 5893 RVA: 0x0019412C File Offset: 0x0019232C
		internal static SPSqlCommand proc_ClearScaleOutLog(int? LogEntryTimeout, out SqlParameter ErrorCode)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ClearScaleOutLog");
				if (LogEntryTimeout == null)
				{
					spsqlCommand.Parameters.Add("@LogEntryTimeout", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LogEntryTimeout", SqlDbType.Int).Value = LogEntryTimeout.Value;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x001941CC File Offset: 0x001923CC
		internal static SPSqlCommand proc_CreateDataMovePlan(bool? Upper, int? ChunkSize, long? WeightToMove, long? TotalWeight)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_CreateDataMovePlan");
				if (Upper == null)
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
				}
				if (ChunkSize == null)
				{
					spsqlCommand.Parameters.Add("@ChunkSize", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ChunkSize", SqlDbType.Int).Value = ChunkSize.Value;
				}
				if (WeightToMove == null)
				{
					spsqlCommand.Parameters.Add("@WeightToMove", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WeightToMove", SqlDbType.BigInt).Value = WeightToMove.Value;
				}
				if (TotalWeight == null)
				{
					spsqlCommand.Parameters.Add("@TotalWeight", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@TotalWeight", SqlDbType.BigInt).Value = TotalWeight.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x00194334 File Offset: 0x00192534
		internal static SPSqlCommand proc_CreateDataRange(byte[] RangeStart, byte[] RangeEnd, out SqlParameter ErrorCode)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_CreateDataRange");
				if (RangeStart == null)
				{
					spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary).Value = RangeStart;
				}
				if (RangeEnd == null)
				{
					spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary).Value = RangeEnd;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x001943FC File Offset: 0x001925FC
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

		// Token: 0x06001709 RID: 5897 RVA: 0x00194438 File Offset: 0x00192638
		internal static SPSqlCommand proc_ExtendRange(byte[] RangePoint, bool? Upper, bool? AsChanging, byte[] InitialRangeStart, byte[] InitialRangeEnd, byte[] InitialSubRangePoint, byte? InitialSubRangeMode, byte[] InitialOppositeSubRangePoint, byte? InitialOppositeSubRangeMode, byte? MajorActionType, Guid? CorrelationId, string LogDetails, out SqlParameter ErrorCode)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ExtendRange");
				if (RangePoint == null)
				{
					spsqlCommand.Parameters.Add("@RangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RangePoint", SqlDbType.VarBinary).Value = RangePoint;
				}
				if (Upper == null)
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
				}
				if (AsChanging == null)
				{
					spsqlCommand.Parameters.Add("@AsChanging", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@AsChanging", SqlDbType.Bit).Value = AsChanging.Value;
				}
				if (InitialRangeStart == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
				}
				if (InitialRangeEnd == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
				}
				if (InitialSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@InitialSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialSubRangePoint", SqlDbType.VarBinary).Value = InitialSubRangePoint;
				}
				byte? b = InitialSubRangeMode;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@InitialSubRangeMode", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialSubRangeMode", SqlDbType.TinyInt).Value = InitialSubRangeMode.Value;
				}
				if (InitialOppositeSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@InitialOppositeSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialOppositeSubRangePoint", SqlDbType.VarBinary).Value = InitialOppositeSubRangePoint;
				}
				byte? b2 = InitialOppositeSubRangeMode;
				int? num2 = ((b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null);
				if (num2 == null)
				{
					spsqlCommand.Parameters.Add("@InitialOppositeSubRangeMode", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialOppositeSubRangeMode", SqlDbType.TinyInt).Value = InitialOppositeSubRangeMode.Value;
				}
				byte? b3 = MajorActionType;
				int? num3 = ((b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
				if (num3 == null)
				{
					spsqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = MajorActionType.Value;
				}
				if (CorrelationId == null)
				{
					spsqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = CorrelationId.Value;
				}
				if (LogDetails == null)
				{
					spsqlCommand.Parameters.Add("@LogDetails", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LogDetails", SqlDbType.NVarChar).Value = LogDetails;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x00194824 File Offset: 0x00192A24
		internal static SPSqlCommand proc_GetDataRange()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetDataRange");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x00194860 File Offset: 0x00192A60
		internal static SPSqlCommand proc_GetPartitionsCountAndWeight()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetPartitionsCountAndWeight");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x0019489C File Offset: 0x00192A9C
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

		// Token: 0x0600170D RID: 5901 RVA: 0x00194940 File Offset: 0x00192B40
		internal static SPSqlCommand proc_LogScaleOutOperation(byte? MinorActionType, byte? MajorActionType, Guid? CorrelationId, byte[] SubRangePoint, byte[] RangeLimitPoint, DateTime? TimeStarted, string Details)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_LogScaleOutOperation");
				byte? b = MinorActionType;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@MinorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MinorActionType", SqlDbType.TinyInt).Value = MinorActionType.Value;
				}
				byte? b2 = MajorActionType;
				int? num2 = ((b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null);
				if (num2 == null)
				{
					spsqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = MajorActionType.Value;
				}
				if (CorrelationId == null)
				{
					spsqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = CorrelationId.Value;
				}
				if (SubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@SubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubRangePoint", SqlDbType.VarBinary).Value = SubRangePoint;
				}
				if (RangeLimitPoint == null)
				{
					spsqlCommand.Parameters.Add("@RangeLimitPoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RangeLimitPoint", SqlDbType.VarBinary).Value = RangeLimitPoint;
				}
				if (TimeStarted == null)
				{
					spsqlCommand.Parameters.Add("@TimeStarted", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@TimeStarted", SqlDbType.DateTime).Value = TimeStarted.Value;
				}
				if (Details == null)
				{
					spsqlCommand.Parameters.Add("@Details", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Details", SqlDbType.NVarChar).Value = Details;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x00194BA4 File Offset: 0x00192DA4
		internal static SPSqlCommand proc_MarkDataSubRange(byte[] SubRangePoint, byte? SubRangeMode, bool? Upper, byte[] InitialRangeStart, byte[] InitialRangeEnd, byte[] InitialSubRangePoint, byte? InitialSubRangeMode, byte[] InitialOppositeSubRangePoint, byte? InitialOppositeSubRangeMode, byte? MajorActionType, Guid? CorrelationId, string LogDetails, out SqlParameter ErrorCode)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_MarkDataSubRange");
				if (SubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@SubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubRangePoint", SqlDbType.VarBinary).Value = SubRangePoint;
				}
				byte? b = SubRangeMode;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@SubRangeMode", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@SubRangeMode", SqlDbType.TinyInt).Value = SubRangeMode.Value;
				}
				if (Upper == null)
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
				}
				if (InitialRangeStart == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
				}
				if (InitialRangeEnd == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
				}
				if (InitialSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@InitialSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialSubRangePoint", SqlDbType.VarBinary).Value = InitialSubRangePoint;
				}
				byte? b2 = InitialSubRangeMode;
				int? num2 = ((b2 != null) ? new int?((int)b2.GetValueOrDefault()) : null);
				if (num2 == null)
				{
					spsqlCommand.Parameters.Add("@InitialSubRangeMode", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialSubRangeMode", SqlDbType.TinyInt).Value = InitialSubRangeMode.Value;
				}
				if (InitialOppositeSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@InitialOppositeSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialOppositeSubRangePoint", SqlDbType.VarBinary).Value = InitialOppositeSubRangePoint;
				}
				byte? b3 = InitialOppositeSubRangeMode;
				int? num3 = ((b3 != null) ? new int?((int)b3.GetValueOrDefault()) : null);
				if (num3 == null)
				{
					spsqlCommand.Parameters.Add("@InitialOppositeSubRangeMode", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialOppositeSubRangeMode", SqlDbType.TinyInt).Value = InitialOppositeSubRangeMode.Value;
				}
				byte? b4 = MajorActionType;
				int? num4 = ((b4 != null) ? new int?((int)b4.GetValueOrDefault()) : null);
				if (num4 == null)
				{
					spsqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = MajorActionType.Value;
				}
				if (CorrelationId == null)
				{
					spsqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = CorrelationId.Value;
				}
				if (LogDetails == null)
				{
					spsqlCommand.Parameters.Add("@LogDetails", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@LogDetails", SqlDbType.NVarChar).Value = LogDetails;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x00194FB8 File Offset: 0x001931B8
		internal static SPSqlCommand proc_QueryScaleOutLog(int? Count)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_QueryScaleOutLog");
				if (Count == null)
				{
					spsqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = Count.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x0019503C File Offset: 0x0019323C
		internal static SPSqlCommand proc_QueryScaleOutLogWithCorrelationId(byte? MajorActionType, Guid? CorrelationId, int? Count)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_QueryScaleOutLogWithCorrelationId");
				byte? b = MajorActionType;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = MajorActionType.Value;
				}
				if (CorrelationId == null)
				{
					spsqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = CorrelationId.Value;
				}
				if (Count == null)
				{
					spsqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = Count.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x00195184 File Offset: 0x00193384
		internal static SPSqlCommand proc_QueryScaleOutLogWithMajorAction(byte? MajorActionType, int? Count)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_QueryScaleOutLogWithMajorAction");
				byte? b = MajorActionType;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = MajorActionType.Value;
				}
				if (Count == null)
				{
					spsqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = Count.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x00195274 File Offset: 0x00193474
		internal static SPSqlCommand proc_QueryScaleOutLogWithRangeLimitPoint(byte? MajorActionType, Guid? CorrelationId, byte[] RangeLimitPoint, int? Count)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_QueryScaleOutLogWithRangeLimitPoint");
				byte? b = MajorActionType;
				int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
				if (num == null)
				{
					spsqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = MajorActionType.Value;
				}
				if (CorrelationId == null)
				{
					spsqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = CorrelationId.Value;
				}
				if (RangeLimitPoint == null)
				{
					spsqlCommand.Parameters.Add("@RangeLimitPoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@RangeLimitPoint", SqlDbType.VarBinary).Value = RangeLimitPoint;
				}
				if (Count == null)
				{
					spsqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = Count.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x001953F4 File Offset: 0x001935F4
		internal static SPSqlCommand proc_ReadDataSubRange(bool? Upper, byte[] ReadSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ReadDataSubRange");
				if (Upper == null)
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
				}
				if (ReadSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@ReadSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ReadSubRangePoint", SqlDbType.VarBinary).Value = ReadSubRangePoint;
				}
				if (InitialRangeStart == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
				}
				if (InitialRangeEnd == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001714 RID: 5908 RVA: 0x0019554C File Offset: 0x0019374C
		internal static SPSqlCommand proc_RenewScaleOutDatabaseId()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_RenewScaleOutDatabaseId");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x00195588 File Offset: 0x00193788
		internal static SPSqlCommand proc_ScaleOutInsertAM_AppPrincipalAppInstances(out SPStoredProceduresAppMng.tvpScaleOutInsertAM_AppPrincipalAppInstances Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
		{
			if (ChangingSubRangePoint != null && ChangingSubRangePoint.Length > 529)
			{
				throw new ArgumentException("Length of parameter ChangingSubRangePoint exceeds specified max for the column");
			}
			if (InitialRangeStart != null && InitialRangeStart.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeStart exceeds specified max for the column");
			}
			if (InitialRangeEnd != null && InitialRangeEnd.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeEnd exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_AppPrincipalAppInstances");
				Data = new SPStoredProceduresAppMng.tvpScaleOutInsertAM_AppPrincipalAppInstances(spsqlCommand, "@Data");
				if (Upper == null)
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
				}
				if (ChangingSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
				}
				if (InitialRangeStart == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
				}
				if (InitialRangeEnd == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x00195738 File Offset: 0x00193938
		internal static SPSqlCommand proc_ScaleOutInsertAM_AppPrincipalPerms(out SPStoredProceduresAppMng.tvpScaleOutInsertAM_AppPrincipalPerms Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
		{
			if (ChangingSubRangePoint != null && ChangingSubRangePoint.Length > 529)
			{
				throw new ArgumentException("Length of parameter ChangingSubRangePoint exceeds specified max for the column");
			}
			if (InitialRangeStart != null && InitialRangeStart.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeStart exceeds specified max for the column");
			}
			if (InitialRangeEnd != null && InitialRangeEnd.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeEnd exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_AppPrincipalPerms");
				Data = new SPStoredProceduresAppMng.tvpScaleOutInsertAM_AppPrincipalPerms(spsqlCommand, "@Data");
				if (Upper == null)
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
				}
				if (ChangingSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
				}
				if (InitialRangeStart == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
				}
				if (InitialRangeEnd == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x001958E8 File Offset: 0x00193AE8
		internal static SPSqlCommand proc_ScaleOutInsertAM_AppPrincipals(out SPStoredProceduresAppMng.tvpScaleOutInsertAM_AppPrincipals Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
		{
			if (ChangingSubRangePoint != null && ChangingSubRangePoint.Length > 529)
			{
				throw new ArgumentException("Length of parameter ChangingSubRangePoint exceeds specified max for the column");
			}
			if (InitialRangeStart != null && InitialRangeStart.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeStart exceeds specified max for the column");
			}
			if (InitialRangeEnd != null && InitialRangeEnd.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeEnd exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_AppPrincipals");
				Data = new SPStoredProceduresAppMng.tvpScaleOutInsertAM_AppPrincipals(spsqlCommand, "@Data");
				if (Upper == null)
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
				}
				if (ChangingSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
				}
				if (InitialRangeStart == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
				}
				if (InitialRangeEnd == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x00195A98 File Offset: 0x00193C98
		internal static SPSqlCommand proc_ScaleOutInsertAM_DeploymentIds(out SPStoredProceduresAppMng.tvpScaleOutInsertAM_DeploymentIds Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
		{
			if (ChangingSubRangePoint != null && ChangingSubRangePoint.Length > 529)
			{
				throw new ArgumentException("Length of parameter ChangingSubRangePoint exceeds specified max for the column");
			}
			if (InitialRangeStart != null && InitialRangeStart.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeStart exceeds specified max for the column");
			}
			if (InitialRangeEnd != null && InitialRangeEnd.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeEnd exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_DeploymentIds");
				Data = new SPStoredProceduresAppMng.tvpScaleOutInsertAM_DeploymentIds(spsqlCommand, "@Data");
				if (Upper == null)
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
				}
				if (ChangingSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
				}
				if (InitialRangeStart == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
				}
				if (InitialRangeEnd == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x00195C48 File Offset: 0x00193E48
		internal static SPSqlCommand proc_ScaleOutInsertAM_LicensedAppInfo(out SPStoredProceduresAppMng.tvpScaleOutInsertAM_LicensedAppInfo Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
		{
			if (ChangingSubRangePoint != null && ChangingSubRangePoint.Length > 529)
			{
				throw new ArgumentException("Length of parameter ChangingSubRangePoint exceeds specified max for the column");
			}
			if (InitialRangeStart != null && InitialRangeStart.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeStart exceeds specified max for the column");
			}
			if (InitialRangeEnd != null && InitialRangeEnd.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeEnd exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_LicensedAppInfo");
				Data = new SPStoredProceduresAppMng.tvpScaleOutInsertAM_LicensedAppInfo(spsqlCommand, "@Data");
				if (Upper == null)
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
				}
				if (ChangingSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
				}
				if (InitialRangeStart == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
				}
				if (InitialRangeEnd == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600171A RID: 5914 RVA: 0x00195DF8 File Offset: 0x00193FF8
		internal static SPSqlCommand proc_ScaleOutInsertAM_LicenseDirectors(out SPStoredProceduresAppMng.tvpScaleOutInsertAM_LicenseDirectors Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
		{
			if (ChangingSubRangePoint != null && ChangingSubRangePoint.Length > 529)
			{
				throw new ArgumentException("Length of parameter ChangingSubRangePoint exceeds specified max for the column");
			}
			if (InitialRangeStart != null && InitialRangeStart.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeStart exceeds specified max for the column");
			}
			if (InitialRangeEnd != null && InitialRangeEnd.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeEnd exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_LicenseDirectors");
				Data = new SPStoredProceduresAppMng.tvpScaleOutInsertAM_LicenseDirectors(spsqlCommand, "@Data");
				if (Upper == null)
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
				}
				if (ChangingSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
				}
				if (InitialRangeStart == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
				}
				if (InitialRangeEnd == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x00195FA8 File Offset: 0x001941A8
		internal static SPSqlCommand proc_ScaleOutInsertAM_Licenses(out SPStoredProceduresAppMng.tvpScaleOutInsertAM_Licenses Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
		{
			if (ChangingSubRangePoint != null && ChangingSubRangePoint.Length > 529)
			{
				throw new ArgumentException("Length of parameter ChangingSubRangePoint exceeds specified max for the column");
			}
			if (InitialRangeStart != null && InitialRangeStart.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeStart exceeds specified max for the column");
			}
			if (InitialRangeEnd != null && InitialRangeEnd.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeEnd exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_Licenses");
				Data = new SPStoredProceduresAppMng.tvpScaleOutInsertAM_Licenses(spsqlCommand, "@Data");
				if (Upper == null)
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
				}
				if (ChangingSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
				}
				if (InitialRangeStart == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
				}
				if (InitialRangeEnd == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x00196158 File Offset: 0x00194358
		internal static SPSqlCommand proc_ScaleOutInsertAM_ProductOAuthRegistration(out SPStoredProceduresAppMng.tvpScaleOutInsertAM_ProductOAuthRegistration Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
		{
			if (ChangingSubRangePoint != null && ChangingSubRangePoint.Length > 529)
			{
				throw new ArgumentException("Length of parameter ChangingSubRangePoint exceeds specified max for the column");
			}
			if (InitialRangeStart != null && InitialRangeStart.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeStart exceeds specified max for the column");
			}
			if (InitialRangeEnd != null && InitialRangeEnd.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeEnd exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_ProductOAuthRegistration");
				Data = new SPStoredProceduresAppMng.tvpScaleOutInsertAM_ProductOAuthRegistration(spsqlCommand, "@Data");
				if (Upper == null)
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
				}
				if (ChangingSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
				}
				if (InitialRangeStart == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
				}
				if (InitialRangeEnd == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600171D RID: 5917 RVA: 0x00196308 File Offset: 0x00194508
		internal static SPSqlCommand proc_ScaleOutInsertAM_SiteSubscriptionAppSeatData(out SPStoredProceduresAppMng.tvpScaleOutInsertAM_SiteSubscriptionAppSeatData Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
		{
			if (ChangingSubRangePoint != null && ChangingSubRangePoint.Length > 529)
			{
				throw new ArgumentException("Length of parameter ChangingSubRangePoint exceeds specified max for the column");
			}
			if (InitialRangeStart != null && InitialRangeStart.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeStart exceeds specified max for the column");
			}
			if (InitialRangeEnd != null && InitialRangeEnd.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeEnd exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_SiteSubscriptionAppSeatData");
				Data = new SPStoredProceduresAppMng.tvpScaleOutInsertAM_SiteSubscriptionAppSeatData(spsqlCommand, "@Data");
				if (Upper == null)
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
				}
				if (ChangingSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
				}
				if (InitialRangeStart == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
				}
				if (InitialRangeEnd == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x001964B8 File Offset: 0x001946B8
		internal static SPSqlCommand proc_ScaleOutInsertAM_UserAssignments(out SPStoredProceduresAppMng.tvpScaleOutInsertAM_UserAssignments Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
		{
			if (ChangingSubRangePoint != null && ChangingSubRangePoint.Length > 529)
			{
				throw new ArgumentException("Length of parameter ChangingSubRangePoint exceeds specified max for the column");
			}
			if (InitialRangeStart != null && InitialRangeStart.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeStart exceeds specified max for the column");
			}
			if (InitialRangeEnd != null && InitialRangeEnd.Length > 529)
			{
				throw new ArgumentException("Length of parameter InitialRangeEnd exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_UserAssignments");
				Data = new SPStoredProceduresAppMng.tvpScaleOutInsertAM_UserAssignments(spsqlCommand, "@Data");
				if (Upper == null)
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
				}
				if (ChangingSubRangePoint == null)
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
				}
				if (InitialRangeStart == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
				}
				if (InitialRangeEnd == null)
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
				}
				ErrorCode = spsqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
				ErrorCode.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x0600171F RID: 5919 RVA: 0x00196668 File Offset: 0x00194868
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

		// Token: 0x06001720 RID: 5920 RVA: 0x00196740 File Offset: 0x00194940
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

		// Token: 0x06001721 RID: 5921 RVA: 0x0019677C File Offset: 0x0019497C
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

		// Token: 0x06001722 RID: 5922 RVA: 0x001967B8 File Offset: 0x001949B8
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

		// Token: 0x06001723 RID: 5923 RVA: 0x001967F4 File Offset: 0x001949F4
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

		// Token: 0x04000AB9 RID: 2745
		private static Dictionary<string, List<StoredProcedureParameterInfo>> s_procs;

		// Token: 0x04000ABA RID: 2746
		private static object s_Lock = new object();

		// Token: 0x02000176 RID: 374
		internal class tvpUserList
		{
			// Token: 0x06001724 RID: 5924 RVA: 0x00196830 File Offset: 0x00194A30
			internal tvpUserList(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("AppMng").TVPs["tvpUserList"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x06001725 RID: 5925 RVA: 0x00196864 File Offset: 0x00194A64
			internal void Add(string UserIdentity, string UserKey)
			{
				if (UserIdentity != null && UserIdentity.Length > 255)
				{
					throw new ArgumentException("Length of parameter UserIdentity exceeds specified max for the column");
				}
				if (UserKey != null && UserKey.Length > 255)
				{
					throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
				}
				this.m_data.Rows.Add(new object[] { UserIdentity, UserKey });
			}

			// Token: 0x04000ABB RID: 2747
			private DataTable m_data;
		}

		// Token: 0x02000177 RID: 375
		internal class tvpCompositePartitionKeyList
		{
			// Token: 0x06001726 RID: 5926 RVA: 0x001968C8 File Offset: 0x00194AC8
			internal tvpCompositePartitionKeyList(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("AppMng").TVPs["tvpCompositePartitionKeyList"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x06001727 RID: 5927 RVA: 0x001968FC File Offset: 0x00194AFC
			internal void Add(byte[] CompositePartitionKey)
			{
				if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
				{
					throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
				}
				this.m_data.Rows.Add(new object[] { CompositePartitionKey });
			}

			// Token: 0x04000ABC RID: 2748
			private DataTable m_data;
		}

		// Token: 0x02000178 RID: 376
		internal class tvpUniqueLicenseIdentifiersList
		{
			// Token: 0x06001728 RID: 5928 RVA: 0x0019693E File Offset: 0x00194B3E
			internal tvpUniqueLicenseIdentifiersList(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("AppMng").TVPs["tvpUniqueLicenseIdentifiersList"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x06001729 RID: 5929 RVA: 0x00196974 File Offset: 0x00194B74
			internal void Add(byte[] CompositePartitionKey, string PurchaserIdentity)
			{
				if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
				{
					throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
				}
				if (PurchaserIdentity != null && PurchaserIdentity.Length > 16)
				{
					throw new ArgumentException("Length of parameter PurchaserIdentity exceeds specified max for the column");
				}
				this.m_data.Rows.Add(new object[] { CompositePartitionKey, PurchaserIdentity });
			}

			// Token: 0x04000ABD RID: 2749
			private DataTable m_data;
		}

		// Token: 0x02000179 RID: 377
		internal class tvpLicenseList
		{
			// Token: 0x0600172A RID: 5930 RVA: 0x001969CF File Offset: 0x00194BCF
			internal tvpLicenseList(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("AppMng").TVPs["tvpLicenseList"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x0600172B RID: 5931 RVA: 0x00196A04 File Offset: 0x00194C04
			internal void Add(byte[] CompositePartitionKey, Guid LicenseId, byte LicenseType, byte OmexLicenseType, string PurchaserIdentity, int? MaxUserCount, DateTime? ExpirationDate, string AssetId, Guid DeploymentId, DateTime LicenseAcquisitionDate, DateTime TokenExpiryDate, string ContentMarket, string BillingMarket, bool IsTestLicense, string RawXMLEntitlementToken)
			{
				if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
				{
					throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
				}
				if (PurchaserIdentity != null && PurchaserIdentity.Length > 16)
				{
					throw new ArgumentException("Length of parameter PurchaserIdentity exceeds specified max for the column");
				}
				if (AssetId != null && AssetId.Length > 14)
				{
					throw new ArgumentException("Length of parameter AssetId exceeds specified max for the column");
				}
				if (ContentMarket != null && ContentMarket.Length > 10)
				{
					throw new ArgumentException("Length of parameter ContentMarket exceeds specified max for the column");
				}
				if (BillingMarket != null && BillingMarket.Length > 2)
				{
					throw new ArgumentException("Length of parameter BillingMarket exceeds specified max for the column");
				}
				if (RawXMLEntitlementToken != null && RawXMLEntitlementToken.Length > 512)
				{
					throw new ArgumentException("Length of parameter RawXMLEntitlementToken exceeds specified max for the column");
				}
				this.m_data.Rows.Add(new object[]
				{
					CompositePartitionKey, LicenseId, LicenseType, OmexLicenseType, PurchaserIdentity, MaxUserCount, ExpirationDate, AssetId, DeploymentId, LicenseAcquisitionDate,
					TokenExpiryDate, ContentMarket, BillingMarket, IsTestLicense, RawXMLEntitlementToken
				});
			}

			// Token: 0x04000ABE RID: 2750
			private DataTable m_data;
		}

		// Token: 0x0200017A RID: 378
		internal class tvpScaleOutInsertAM_ProductOAuthRegistration
		{
			// Token: 0x0600172C RID: 5932 RVA: 0x00196B3F File Offset: 0x00194D3F
			internal tvpScaleOutInsertAM_ProductOAuthRegistration(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_ProductOAuthRegistration"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x0600172D RID: 5933 RVA: 0x00196B74 File Offset: 0x00194D74
			internal void Add(byte[] CompositePartitionKey, string AppId, Guid AppInstanceId)
			{
				if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
				{
					throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
				}
				if (AppId != null && AppId.Length > 256)
				{
					throw new ArgumentException("Length of parameter AppId exceeds specified max for the column");
				}
				this.m_data.Rows.Add(new object[] { CompositePartitionKey, AppId, AppInstanceId });
			}

			// Token: 0x04000ABF RID: 2751
			private DataTable m_data;
		}

		// Token: 0x0200017B RID: 379
		internal class tvpScaleOutInsertAM_AppPrincipalPerms
		{
			// Token: 0x0600172E RID: 5934 RVA: 0x00196BDB File Offset: 0x00194DDB
			internal tvpScaleOutInsertAM_AppPrincipalPerms(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_AppPrincipalPerms"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x0600172F RID: 5935 RVA: 0x00196C10 File Offset: 0x00194E10
			internal void Add(byte[] CompositePartitionKey, Guid ProviderTypeId, byte[] Perm, int Version)
			{
				if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
				{
					throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
				}
				this.m_data.Rows.Add(new object[] { CompositePartitionKey, ProviderTypeId, Perm, Version });
			}

			// Token: 0x04000AC0 RID: 2752
			private DataTable m_data;
		}

		// Token: 0x0200017C RID: 380
		internal class tvpScaleOutInsertAM_AppPrincipals
		{
			// Token: 0x06001730 RID: 5936 RVA: 0x00196C69 File Offset: 0x00194E69
			internal tvpScaleOutInsertAM_AppPrincipals(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_AppPrincipals"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x06001731 RID: 5937 RVA: 0x00196C9C File Offset: 0x00194E9C
			internal void Add(byte[] CompositePartitionKey, string Title, string RedirectUrl, string Realm, int Flag, Guid? AppInstanceId, string DeploymentData, byte[] DelegateAppPartitionKey)
			{
				if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
				{
					throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
				}
				if (Title != null && Title.Length > 255)
				{
					throw new ArgumentException("Length of parameter Title exceeds specified max for the column");
				}
				if (RedirectUrl != null && RedirectUrl.Length > 255)
				{
					throw new ArgumentException("Length of parameter RedirectUrl exceeds specified max for the column");
				}
				if (Realm != null && Realm.Length > 4000)
				{
					throw new ArgumentException("Length of parameter Realm exceeds specified max for the column");
				}
				if (DelegateAppPartitionKey != null && DelegateAppPartitionKey.Length > 529)
				{
					throw new ArgumentException("Length of parameter DelegateAppPartitionKey exceeds specified max for the column");
				}
				this.m_data.Rows.Add(new object[] { CompositePartitionKey, Title, RedirectUrl, Realm, Flag, AppInstanceId, DeploymentData, DelegateAppPartitionKey });
			}

			// Token: 0x04000AC1 RID: 2753
			private DataTable m_data;
		}

		// Token: 0x0200017D RID: 381
		internal class tvpScaleOutInsertAM_AppPrincipalAppInstances
		{
			// Token: 0x06001732 RID: 5938 RVA: 0x00196D76 File Offset: 0x00194F76
			internal tvpScaleOutInsertAM_AppPrincipalAppInstances(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_AppPrincipalAppInstances"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x06001733 RID: 5939 RVA: 0x00196DAC File Offset: 0x00194FAC
			internal void Add(byte[] CompositePartitionKey, Guid AppInstanceId, Guid? ProductId, string AssetId, string ContentMarket, byte AppSource)
			{
				if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
				{
					throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
				}
				if (AssetId != null && AssetId.Length > 16)
				{
					throw new ArgumentException("Length of parameter AssetId exceeds specified max for the column");
				}
				if (ContentMarket != null && ContentMarket.Length > 10)
				{
					throw new ArgumentException("Length of parameter ContentMarket exceeds specified max for the column");
				}
				this.m_data.Rows.Add(new object[] { CompositePartitionKey, AppInstanceId, ProductId, AssetId, ContentMarket, AppSource });
			}

			// Token: 0x04000AC2 RID: 2754
			private DataTable m_data;
		}

		// Token: 0x0200017E RID: 382
		internal class tvpScaleOutInsertAM_DeploymentIds
		{
			// Token: 0x06001734 RID: 5940 RVA: 0x00196E48 File Offset: 0x00195048
			internal tvpScaleOutInsertAM_DeploymentIds(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_DeploymentIds"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x06001735 RID: 5941 RVA: 0x00196E7C File Offset: 0x0019507C
			internal void Add(byte[] CompositePartitionKey, Guid DeploymentId)
			{
				if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
				{
					throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
				}
				this.m_data.Rows.Add(new object[] { CompositePartitionKey, DeploymentId });
			}

			// Token: 0x04000AC3 RID: 2755
			private DataTable m_data;
		}

		// Token: 0x0200017F RID: 383
		internal class tvpScaleOutInsertAM_LicensedAppInfo
		{
			// Token: 0x06001736 RID: 5942 RVA: 0x00196EC4 File Offset: 0x001950C4
			internal tvpScaleOutInsertAM_LicensedAppInfo(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_LicensedAppInfo"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x06001737 RID: 5943 RVA: 0x00196EF8 File Offset: 0x001950F8
			internal void Add(byte[] CompositePartitionKey, string AppName, string IconUrl, string ProviderName, long AppSubType)
			{
				if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
				{
					throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
				}
				if (AppName != null && AppName.Length > 1024)
				{
					throw new ArgumentException("Length of parameter AppName exceeds specified max for the column");
				}
				if (IconUrl != null && IconUrl.Length > 255)
				{
					throw new ArgumentException("Length of parameter IconUrl exceeds specified max for the column");
				}
				if (ProviderName != null && ProviderName.Length > 255)
				{
					throw new ArgumentException("Length of parameter ProviderName exceeds specified max for the column");
				}
				this.m_data.Rows.Add(new object[] { CompositePartitionKey, AppName, IconUrl, ProviderName, AppSubType });
			}

			// Token: 0x04000AC4 RID: 2756
			private DataTable m_data;
		}

		// Token: 0x02000180 RID: 384
		internal class tvpScaleOutInsertAM_Licenses
		{
			// Token: 0x06001738 RID: 5944 RVA: 0x00196FA1 File Offset: 0x001951A1
			internal tvpScaleOutInsertAM_Licenses(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_Licenses"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x06001739 RID: 5945 RVA: 0x00196FD4 File Offset: 0x001951D4
			internal void Add(byte[] CompositePartitionKey, Guid LicenseId, byte LicenseType, byte OmexLicenseType, string PurchaserIdentity, int? MaxUserCount, int? CurrentUserCount, DateTime? ExpirationDate, string AssetId, Guid DeploymentId, string PurchaserSPIdentity, string PurchaserSPKey, DateTime LicenseAcquisitionDate, DateTime TokenExpiryDate, DateTime RetryRenewalAfter, bool IsPending, string ContentMarket, string BillingMarket, bool IsTestLicense, string RawXMLEntitlementToken)
			{
				if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
				{
					throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
				}
				if (PurchaserIdentity != null && PurchaserIdentity.Length > 16)
				{
					throw new ArgumentException("Length of parameter PurchaserIdentity exceeds specified max for the column");
				}
				if (AssetId != null && AssetId.Length > 14)
				{
					throw new ArgumentException("Length of parameter AssetId exceeds specified max for the column");
				}
				if (PurchaserSPIdentity != null && PurchaserSPIdentity.Length > 255)
				{
					throw new ArgumentException("Length of parameter PurchaserSPIdentity exceeds specified max for the column");
				}
				if (PurchaserSPKey != null && PurchaserSPKey.Length > 255)
				{
					throw new ArgumentException("Length of parameter PurchaserSPKey exceeds specified max for the column");
				}
				if (ContentMarket != null && ContentMarket.Length > 10)
				{
					throw new ArgumentException("Length of parameter ContentMarket exceeds specified max for the column");
				}
				if (BillingMarket != null && BillingMarket.Length > 2)
				{
					throw new ArgumentException("Length of parameter BillingMarket exceeds specified max for the column");
				}
				if (RawXMLEntitlementToken != null && RawXMLEntitlementToken.Length > 512)
				{
					throw new ArgumentException("Length of parameter RawXMLEntitlementToken exceeds specified max for the column");
				}
				this.m_data.Rows.Add(new object[]
				{
					CompositePartitionKey, LicenseId, LicenseType, OmexLicenseType, PurchaserIdentity, MaxUserCount, CurrentUserCount, ExpirationDate, AssetId, DeploymentId,
					PurchaserSPIdentity, PurchaserSPKey, LicenseAcquisitionDate, TokenExpiryDate, RetryRenewalAfter, IsPending, ContentMarket, BillingMarket, IsTestLicense, RawXMLEntitlementToken
				});
			}

			// Token: 0x04000AC5 RID: 2757
			private DataTable m_data;
		}

		// Token: 0x02000181 RID: 385
		internal class tvpScaleOutInsertAM_LicenseDirectors
		{
			// Token: 0x0600173A RID: 5946 RVA: 0x00197176 File Offset: 0x00195376
			internal tvpScaleOutInsertAM_LicenseDirectors(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_LicenseDirectors"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x0600173B RID: 5947 RVA: 0x001971AC File Offset: 0x001953AC
			internal void Add(byte[] CompositePartitionKey, Guid LicenseId, string LicenseDirectorIdentity, string LicenseDirectorKey, byte RightsLevel)
			{
				if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
				{
					throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
				}
				if (LicenseDirectorIdentity != null && LicenseDirectorIdentity.Length > 255)
				{
					throw new ArgumentException("Length of parameter LicenseDirectorIdentity exceeds specified max for the column");
				}
				if (LicenseDirectorKey != null && LicenseDirectorKey.Length > 255)
				{
					throw new ArgumentException("Length of parameter LicenseDirectorKey exceeds specified max for the column");
				}
				this.m_data.Rows.Add(new object[] { CompositePartitionKey, LicenseId, LicenseDirectorIdentity, LicenseDirectorKey, RightsLevel });
			}

			// Token: 0x04000AC6 RID: 2758
			private DataTable m_data;
		}

		// Token: 0x02000182 RID: 386
		internal class tvpScaleOutInsertAM_UserAssignments
		{
			// Token: 0x0600173C RID: 5948 RVA: 0x0019723F File Offset: 0x0019543F
			internal tvpScaleOutInsertAM_UserAssignments(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_UserAssignments"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x0600173D RID: 5949 RVA: 0x00197274 File Offset: 0x00195474
			internal void Add(byte[] CompositePartitionKey, Guid LicenseId, string UserIdentity, string UserKey, DateTime AssignmentDate)
			{
				if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
				{
					throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
				}
				if (UserIdentity != null && UserIdentity.Length > 255)
				{
					throw new ArgumentException("Length of parameter UserIdentity exceeds specified max for the column");
				}
				if (UserKey != null && UserKey.Length > 255)
				{
					throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
				}
				this.m_data.Rows.Add(new object[] { CompositePartitionKey, LicenseId, UserIdentity, UserKey, AssignmentDate });
			}

			// Token: 0x04000AC7 RID: 2759
			private DataTable m_data;
		}

		// Token: 0x02000183 RID: 387
		internal class tvpScaleOutInsertAM_SiteSubscriptionAppSeatData
		{
			// Token: 0x0600173E RID: 5950 RVA: 0x00197307 File Offset: 0x00195507
			internal tvpScaleOutInsertAM_SiteSubscriptionAppSeatData(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_SiteSubscriptionAppSeatData"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x0600173F RID: 5951 RVA: 0x0019733C File Offset: 0x0019553C
			internal void Add(byte[] CompositePartitionKey, double? AppSeatQuota, double? AppInstanceCountQuota, int? AppInstanceCounter)
			{
				if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
				{
					throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
				}
				this.m_data.Rows.Add(new object[] { CompositePartitionKey, AppSeatQuota, AppInstanceCountQuota, AppInstanceCounter });
			}

			// Token: 0x04000AC8 RID: 2760
			private DataTable m_data;
		}

		// Token: 0x02000184 RID: 388
		internal class tvpArrayOfGuids
		{
			// Token: 0x06001740 RID: 5952 RVA: 0x00197397 File Offset: 0x00195597
			internal tvpArrayOfGuids(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("AppMng").TVPs["tvpArrayOfGuids"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x06001741 RID: 5953 RVA: 0x001973CC File Offset: 0x001955CC
			internal void Add(Guid GuidValue)
			{
				this.m_data.Rows.Add(new object[] { GuidValue });
			}

			// Token: 0x04000AC9 RID: 2761
			private DataTable m_data;
		}
	}
}
