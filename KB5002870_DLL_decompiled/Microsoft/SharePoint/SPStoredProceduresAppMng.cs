using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint;

internal static class SPStoredProceduresAppMng
{
	internal class tvpUserList
	{
		private DataTable m_data;

		internal tvpUserList(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("AppMng").TVPs["tvpUserList"].BindToSqlCommand(cmd, fieldName);
		}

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
			m_data.Rows.Add(UserIdentity, UserKey);
		}
	}

	internal class tvpCompositePartitionKeyList
	{
		private DataTable m_data;

		internal tvpCompositePartitionKeyList(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("AppMng").TVPs["tvpCompositePartitionKeyList"].BindToSqlCommand(cmd, fieldName);
		}

		internal void Add(byte[] CompositePartitionKey)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			m_data.Rows.Add(CompositePartitionKey);
		}
	}

	internal class tvpUniqueLicenseIdentifiersList
	{
		private DataTable m_data;

		internal tvpUniqueLicenseIdentifiersList(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("AppMng").TVPs["tvpUniqueLicenseIdentifiersList"].BindToSqlCommand(cmd, fieldName);
		}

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
			m_data.Rows.Add(CompositePartitionKey, PurchaserIdentity);
		}
	}

	internal class tvpLicenseList
	{
		private DataTable m_data;

		internal tvpLicenseList(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("AppMng").TVPs["tvpLicenseList"].BindToSqlCommand(cmd, fieldName);
		}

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
			m_data.Rows.Add(CompositePartitionKey, LicenseId, LicenseType, OmexLicenseType, PurchaserIdentity, MaxUserCount, ExpirationDate, AssetId, DeploymentId, LicenseAcquisitionDate, TokenExpiryDate, ContentMarket, BillingMarket, IsTestLicense, RawXMLEntitlementToken);
		}
	}

	internal class tvpScaleOutInsertAM_ProductOAuthRegistration
	{
		private DataTable m_data;

		internal tvpScaleOutInsertAM_ProductOAuthRegistration(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_ProductOAuthRegistration"].BindToSqlCommand(cmd, fieldName);
		}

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
			m_data.Rows.Add(CompositePartitionKey, AppId, AppInstanceId);
		}
	}

	internal class tvpScaleOutInsertAM_AppPrincipalPerms
	{
		private DataTable m_data;

		internal tvpScaleOutInsertAM_AppPrincipalPerms(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_AppPrincipalPerms"].BindToSqlCommand(cmd, fieldName);
		}

		internal void Add(byte[] CompositePartitionKey, Guid ProviderTypeId, byte[] Perm, int Version)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			m_data.Rows.Add(CompositePartitionKey, ProviderTypeId, Perm, Version);
		}
	}

	internal class tvpScaleOutInsertAM_AppPrincipals
	{
		private DataTable m_data;

		internal tvpScaleOutInsertAM_AppPrincipals(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_AppPrincipals"].BindToSqlCommand(cmd, fieldName);
		}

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
			m_data.Rows.Add(CompositePartitionKey, Title, RedirectUrl, Realm, Flag, AppInstanceId, DeploymentData, DelegateAppPartitionKey);
		}
	}

	internal class tvpScaleOutInsertAM_AppPrincipalAppInstances
	{
		private DataTable m_data;

		internal tvpScaleOutInsertAM_AppPrincipalAppInstances(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_AppPrincipalAppInstances"].BindToSqlCommand(cmd, fieldName);
		}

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
			m_data.Rows.Add(CompositePartitionKey, AppInstanceId, ProductId, AssetId, ContentMarket, AppSource);
		}
	}

	internal class tvpScaleOutInsertAM_DeploymentIds
	{
		private DataTable m_data;

		internal tvpScaleOutInsertAM_DeploymentIds(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_DeploymentIds"].BindToSqlCommand(cmd, fieldName);
		}

		internal void Add(byte[] CompositePartitionKey, Guid DeploymentId)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			m_data.Rows.Add(CompositePartitionKey, DeploymentId);
		}
	}

	internal class tvpScaleOutInsertAM_LicensedAppInfo
	{
		private DataTable m_data;

		internal tvpScaleOutInsertAM_LicensedAppInfo(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_LicensedAppInfo"].BindToSqlCommand(cmd, fieldName);
		}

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
			m_data.Rows.Add(CompositePartitionKey, AppName, IconUrl, ProviderName, AppSubType);
		}
	}

	internal class tvpScaleOutInsertAM_Licenses
	{
		private DataTable m_data;

		internal tvpScaleOutInsertAM_Licenses(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_Licenses"].BindToSqlCommand(cmd, fieldName);
		}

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
			m_data.Rows.Add(CompositePartitionKey, LicenseId, LicenseType, OmexLicenseType, PurchaserIdentity, MaxUserCount, CurrentUserCount, ExpirationDate, AssetId, DeploymentId, PurchaserSPIdentity, PurchaserSPKey, LicenseAcquisitionDate, TokenExpiryDate, RetryRenewalAfter, IsPending, ContentMarket, BillingMarket, IsTestLicense, RawXMLEntitlementToken);
		}
	}

	internal class tvpScaleOutInsertAM_LicenseDirectors
	{
		private DataTable m_data;

		internal tvpScaleOutInsertAM_LicenseDirectors(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_LicenseDirectors"].BindToSqlCommand(cmd, fieldName);
		}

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
			m_data.Rows.Add(CompositePartitionKey, LicenseId, LicenseDirectorIdentity, LicenseDirectorKey, RightsLevel);
		}
	}

	internal class tvpScaleOutInsertAM_UserAssignments
	{
		private DataTable m_data;

		internal tvpScaleOutInsertAM_UserAssignments(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_UserAssignments"].BindToSqlCommand(cmd, fieldName);
		}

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
			m_data.Rows.Add(CompositePartitionKey, LicenseId, UserIdentity, UserKey, AssignmentDate);
		}
	}

	internal class tvpScaleOutInsertAM_SiteSubscriptionAppSeatData
	{
		private DataTable m_data;

		internal tvpScaleOutInsertAM_SiteSubscriptionAppSeatData(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_SiteSubscriptionAppSeatData"].BindToSqlCommand(cmd, fieldName);
		}

		internal void Add(byte[] CompositePartitionKey, double? AppSeatQuota, double? AppInstanceCountQuota, int? AppInstanceCounter)
		{
			if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
			{
				throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
			}
			m_data.Rows.Add(CompositePartitionKey, AppSeatQuota, AppInstanceCountQuota, AppInstanceCounter);
		}
	}

	internal class tvpArrayOfGuids
	{
		private DataTable m_data;

		internal tvpArrayOfGuids(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("AppMng").TVPs["tvpArrayOfGuids"].BindToSqlCommand(cmd, fieldName);
		}

		internal void Add(Guid GuidValue)
		{
			m_data.Rows.Add(GuidValue);
		}
	}

	private static Dictionary<string, List<StoredProcedureParameterInfo>> s_procs;

	private static object s_Lock;

	internal static void Ensure()
	{
	}

	static SPStoredProceduresAppMng()
	{
		s_Lock = new object();
		Init("AppMng");
	}

	private static void GetStoredProceduresBatch0(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_AcquireEntitlementsForRenewal", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@StartingLicenseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@BatchSize", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_AddApprovedApp", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ProductId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AssetId", SqlDbType.NVarChar, 14, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Title", SqlDbType.NVarChar, 520, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Justification", SqlDbType.NVarChar, 512, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PermissionXml", SqlDbType.NVarChar, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_AddLicenseDirectors", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Users", Schema.GetSchema("AppMng").TVPs["tvpUserList"]));
		list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_AddUserLicenseAssignments", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Users", Schema.GetSchema("AppMng").TVPs["tvpUserList"]));
		list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_BulkGetDisplayableAppInfo", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKeyList", Schema.GetSchema("AppMng").TVPs["tvpCompositePartitionKeyList"]));
		list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_BulkImportLicense", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RenewedEntitlements", Schema.GetSchema("AppMng").TVPs["tvpLicenseList"]));
		list.Add(new StoredProcedureParameterInfo("@EntitlementsToBeDeleted", Schema.GetSchema("AppMng").TVPs["tvpUniqueLicenseIdentifiersList"]));
		list.Add(new StoredProcedureParameterInfo("@EntitlementsToBePreserved", Schema.GetSchema("AppMng").TVPs["tvpUniqueLicenseIdentifiersList"]));
		list.Add(new StoredProcedureParameterInfo("@EntitlementsToBeRetried", Schema.GetSchema("AppMng").TVPs["tvpUniqueLicenseIdentifiersList"]));
		list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_ChangeSiteSubscriptionId", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@NewSiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_CheckLicense", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppId", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IsExternalCall", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_ClearAppInstanceDeploymentData", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppInstanceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_CountSiteSubscriptionDataRows", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RowCount", SqlDbType.Int, 0, output: true, hasDefault: false));
	}

	private static void GetStoredProceduresBatch1(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_CountTenantLicenses", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_DecrementSiteSubscriptionAppInstanceCounter", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.Binary, 17, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_DeleteLicense", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_DeleteSiteSubscriptionData", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_DisablePrincipals", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ClientIds", Schema.GetSchema("AppMng").TVPs["tvpArrayOfGuids"]));
		list.Add(new StoredProcedureParameterInfo("@DisableFlag", SqlDbType.Int, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_DoesSiteSubscriptionDataExist", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DataExists", SqlDbType.Bit, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetAppAttributionData", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ContentMarket", SqlDbType.NVarChar, 10, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetAppPrincipal", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetAppPrincipalHavingPerms", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MaxItemCountToFetch", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetAppPrincipalHavingPermsWithUserIdentity", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MaxItemCountToFetch", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
	}

	private static void GetStoredProceduresBatch2(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetAppPrincipalPerms", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ProviderTypeId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AllowDelegateAppPartitionKey", SqlDbType.Bit, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetAppPrincipalPermsWithUserIdentity", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ProviderTypeId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AllowDelegateAppPartitionKey", SqlDbType.Bit, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetApprovedApp", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ProductId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetApprovedApps", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetApps", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MaxRows", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetAppSiteContexts", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetDeploymentId", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.Binary, 17, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetEntitledApps", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MaxItemCountToFetch", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubTypeQueryBitMask", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetLicenseDirectorsForLicenseById", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PageSize", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@StartingUserNumber", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetManageableAppLicenseById", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
	}

	private static void GetStoredProceduresBatch3(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetManageableAppLicenses", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@MaxItemCountToFetch", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetManageableAppLicensesForApp", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LimitCount", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetManageableAppLicensesForProductIds", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKeys", Schema.GetSchema("AppMng").TVPs["tvpCompositePartitionKeyList"]));
		list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetManageableApps", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MaxItemCountToFetch", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetManageableSubsetForProductIds", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKeyList", Schema.GetSchema("AppMng").TVPs["tvpCompositePartitionKeyList"]));
		list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetSiteSubscriptionAppSeatData", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.Binary, 17, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetSiteSubscriptionData", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteSubscriptionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetSiteSubscriptionIds", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_GetUserAssignmentsForLicenseById", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PageSize", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@StartingUserNumber", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SearchedUsers", Schema.GetSchema("AppMng").TVPs["tvpUserList"]));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_ImportLicense", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppName", SqlDbType.NVarChar, 1024, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PurchaserIdentity", SqlDbType.NVarChar, 16, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LicenseType", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@OmexLicenseType", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MaxUserCount", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ExpirationDate", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AssetId", SqlDbType.NVarChar, 14, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DeploymentId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LicenseAcquisitionDate", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TokenExpiryDate", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ContentMarket", SqlDbType.NVarChar, 10, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@BillingMarket", SqlDbType.NVarChar, 2, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IconUrl", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ProviderName", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RawXMLEntitlementToken", SqlDbType.NVarChar, 512, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IsTestLicense", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppSubType", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
	}

	private static void GetStoredProceduresBatch4(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_IncrementSiteSubscriptionAppInstanceCounter", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.Binary, 17, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_InternalDeleteLicense", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_InternalInsertLicense", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PurchaserIdentity", SqlDbType.NVarChar, 16, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LicenseType", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@OmexLicenseType", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MaxUserCount", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserCount", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ExpirationDate", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AssetId", SqlDbType.NVarChar, 14, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DeploymentId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LicenseAcquisitionDate", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TokenExpiryDate", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ContentMarket", SqlDbType.NVarChar, 10, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@BillingMarket", SqlDbType.NVarChar, 2, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RawXMLEntitlementToken", SqlDbType.NVarChar, 512, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RetryRenewalAfter", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IsPending", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IsTestLicense", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_InternalUpdateLicense", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MaxUserCount", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CurrentUserCount", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LicenseType", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@OmexLicenseType", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@PurchaserIdentity", SqlDbType.NVarChar, 16, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@OldLicenseType", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ExpirationDate", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AssetId", SqlDbType.NVarChar, 14, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DeploymentId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LicenseAcquisitionDate", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TokenExpiryDate", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ContentMarket", SqlDbType.NVarChar, 10, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@BillingMarket", SqlDbType.NVarChar, 2, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RawXMLEntitlementToken", SqlDbType.NVarChar, 512, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RetryRenewalAfter", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IsPending", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IsTestLicense", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_PutAppPrincipal", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Title", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RedirectUrl", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Realm", SqlDbType.NVarChar, 4000, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AuthoritySource", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@IsInternalDirectoryOnlyApp", SqlDbType.Bit, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_PutAppPrincipalAppInstance", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppInstanceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ProductId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AssetId", SqlDbType.NVarChar, 16, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ContentMarket", SqlDbType.NVarChar, 10, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppSource", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_PutAppPrincipalPerm", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Title", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RedirectUrl", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Realm", SqlDbType.NVarChar, 4000, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AuthoritySource", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ProviderTypeId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Perm", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@NewVersion", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_PutAppPrincipalPermWithUserIdentity", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Title", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RedirectUrl", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Realm", SqlDbType.NVarChar, 4000, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AuthoritySource", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ProviderTypeId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Perm", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@NewVersion", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_PutAppPrincipalUserRevocation", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Revoked", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_PutAppSiteContexts", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SiteContexts", SqlDbType.NVarChar, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
	}

	private static void GetStoredProceduresBatch5(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_RegisterOAuthAppIdWithProduct", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppId", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppInstanceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_RemoveAppPrincipalAppInstancePerms", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppInstanceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AllPermsRemoved", SqlDbType.Bit, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_RemoveAppPrincipalPerms", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ProviderTypeId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_RemoveAppPrincipalPermsWithUserIdentity", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ProviderTypeId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserIdentity", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_RemoveApprovedAppById", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Id", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_RemoveLicenseDirectors", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Users", Schema.GetSchema("AppMng").TVPs["tvpUserList"]));
		list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_RemoveRegisteredOAuthAppId", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppId", SqlDbType.NVarChar, 256, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppInstanceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_RemoveUserLicenseAssignments", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Users", Schema.GetSchema("AppMng").TVPs["tvpUserList"]));
		list.Add(new StoredProcedureParameterInfo("@LicenseId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 33, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@UserKey", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_SetAppPrincipalDelegateAppPartitionKey", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DelegateAppPartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_SetDeploymentId", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.Binary, 17, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@NewDeploymentId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
	}

	private static void GetStoredProceduresBatch6(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_SetSiteSubscriptionAppInstanceCounter", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.Binary, 17, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Count", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_SetSiteSubscriptionAppSeatData", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.Binary, 17, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppSeatQuota", SqlDbType.Float, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppInstanceCountQuota", SqlDbType.Float, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_UpdateAppInstanceDeploymentData", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AppInstanceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DeploymentData", SqlDbType.NVarChar, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AM_UpdateAppPrincipalFlags", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CompositePartitionKey", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Flag", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SetOrClearFlags", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_CheckDatabaseConsistency", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_CheckInternalRangeContainment", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TargetRangeStart", SqlDbType.VarBinary, -1, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TargetRangeEnd", SqlDbType.VarBinary, -1, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ForWrite", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ClearDeletedSubRange", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialDeletedSubRangePoint", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MajorActionType", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CorrelationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LogDetails", SqlDbType.NVarChar, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ClearPartitions", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, 529, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Limit", SqlDbType.Int, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ClearScaleOutLog", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LogEntryTimeout", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_CreateDataMovePlan", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ChunkSize", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WeightToMove", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TotalWeight", SqlDbType.BigInt, 0, output: false, hasDefault: false));
	}

	private static void GetStoredProceduresBatch7(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_CreateDataRange", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeStart", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeEnd", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_DefragmentIndices", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ExtendRange", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangePoint", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@AsChanging", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialSubRangePoint", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialSubRangeMode", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialOppositeSubRangePoint", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialOppositeSubRangeMode", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MajorActionType", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CorrelationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LogDetails", SqlDbType.NVarChar, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetDataRange", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetPartitionsCountAndWeight", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetVersion", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VersionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.NVarChar, 64, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_LogScaleOutOperation", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MinorActionType", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MajorActionType", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CorrelationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubRangePoint", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeLimitPoint", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TimeStarted", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Details", SqlDbType.NVarChar, -1, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_MarkDataSubRange", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubRangePoint", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@SubRangeMode", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialSubRangePoint", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialSubRangeMode", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialOppositeSubRangePoint", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialOppositeSubRangeMode", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MajorActionType", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CorrelationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LogDetails", SqlDbType.NVarChar, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_QueryScaleOutLog", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Count", SqlDbType.Int, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_QueryScaleOutLogWithCorrelationId", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MajorActionType", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CorrelationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Count", SqlDbType.Int, 0, output: false, hasDefault: false));
	}

	private static void GetStoredProceduresBatch8(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_QueryScaleOutLogWithMajorAction", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MajorActionType", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Count", SqlDbType.Int, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_QueryScaleOutLogWithRangeLimitPoint", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MajorActionType", SqlDbType.TinyInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@CorrelationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RangeLimitPoint", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Count", SqlDbType.Int, 0, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ReadDataSubRange", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ReadSubRangePoint", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, -1, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_RenewScaleOutDatabaseId", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ScaleOutInsertAM_AppPrincipalAppInstances", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_AppPrincipalAppInstances"]));
		list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ScaleOutInsertAM_AppPrincipalPerms", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_AppPrincipalPerms"]));
		list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ScaleOutInsertAM_AppPrincipals", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_AppPrincipals"]));
		list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ScaleOutInsertAM_DeploymentIds", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_DeploymentIds"]));
		list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ScaleOutInsertAM_LicensedAppInfo", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_LicensedAppInfo"]));
		list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ScaleOutInsertAM_LicenseDirectors", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_LicenseDirectors"]));
		list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
	}

	private static void GetStoredProceduresBatch9(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ScaleOutInsertAM_Licenses", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_Licenses"]));
		list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ScaleOutInsertAM_ProductOAuthRegistration", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_ProductOAuthRegistration"]));
		list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ScaleOutInsertAM_SiteSubscriptionAppSeatData", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_SiteSubscriptionAppSeatData"]));
		list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_ScaleOutInsertAM_UserAssignments", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Data", Schema.GetSchema("AppMng").TVPs["tvpScaleOutInsertAM_UserAssignments"]));
		list.Add(new StoredProcedureParameterInfo("@Upper", SqlDbType.Bit, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ChangingSubRangePoint", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeStart", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@InitialRangeEnd", SqlDbType.VarBinary, 529, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorCode", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_SetVersion", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VersionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.NVarChar, 64, output: false, hasDefault: false));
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
				GetStoredProceduresBatch8(procs);
				GetStoredProceduresBatch9(procs);
				s_procs = procs;
				SPStoredProcedures.Add(database, procs);
			}
		}
	}

	internal static SPSqlCommand proc_AM_AcquireEntitlementsForRenewal(out SqlParameter RangeStart, Guid? StartingLicenseId, int? BatchSize, out SqlParameter RangeEnd)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_AcquireEntitlementsForRenewal");
			RangeStart = sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
			RangeStart.Direction = ParameterDirection.Output;
			if (!StartingLicenseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@StartingLicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@StartingLicenseId", SqlDbType.UniqueIdentifier).Value = StartingLicenseId.Value;
			}
			if (!BatchSize.HasValue)
			{
				sPSqlCommand.Parameters.Add("@BatchSize", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@BatchSize", SqlDbType.Int).Value = BatchSize.Value;
			}
			RangeEnd = sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
			RangeEnd.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_AddApprovedApp");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (!ProductId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ProductId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ProductId", SqlDbType.UniqueIdentifier).Value = ProductId.Value;
			}
			if (AssetId == null)
			{
				sPSqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = AssetId;
			}
			if (Title == null)
			{
				sPSqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = Title;
			}
			if (Justification == null)
			{
				sPSqlCommand.Parameters.Add("@Justification", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Justification", SqlDbType.NVarChar).Value = Justification;
			}
			if (PermissionXml == null)
			{
				sPSqlCommand.Parameters.Add("@PermissionXml", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PermissionXml", SqlDbType.NVarChar).Value = PermissionXml;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AM_AddLicenseDirectors(out tvpUserList Users, Guid? LicenseId, byte[] CompositePartitionKey, string UserKey, out SqlParameter ErrorCode)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		if (UserKey != null && UserKey.Length > 255)
		{
			throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_AddLicenseDirectors");
			Users = new tvpUserList(sPSqlCommand, "@Users");
			if (!LicenseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
			}
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (UserKey == null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_AddUserLicenseAssignments(out tvpUserList Users, Guid? LicenseId, byte[] CompositePartitionKey, string UserKey, out SqlParameter ErrorCode)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		if (UserKey != null && UserKey.Length > 255)
		{
			throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_AddUserLicenseAssignments");
			Users = new tvpUserList(sPSqlCommand, "@Users");
			if (!LicenseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
			}
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (UserKey == null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_BulkGetDisplayableAppInfo(out tvpCompositePartitionKeyList CompositePartitionKeyList, out SqlParameter RangeStart, out SqlParameter RangeEnd)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_BulkGetDisplayableAppInfo");
			CompositePartitionKeyList = new tvpCompositePartitionKeyList(sPSqlCommand, "@CompositePartitionKeyList");
			RangeStart = sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
			RangeStart.Direction = ParameterDirection.Output;
			RangeEnd = sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
			RangeEnd.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_BulkImportLicense(out tvpLicenseList RenewedEntitlements, out tvpUniqueLicenseIdentifiersList EntitlementsToBeDeleted, out tvpUniqueLicenseIdentifiersList EntitlementsToBePreserved, out tvpUniqueLicenseIdentifiersList EntitlementsToBeRetried, out SqlParameter RangeStart, out SqlParameter RangeEnd)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_BulkImportLicense");
			RenewedEntitlements = new tvpLicenseList(sPSqlCommand, "@RenewedEntitlements");
			EntitlementsToBeDeleted = new tvpUniqueLicenseIdentifiersList(sPSqlCommand, "@EntitlementsToBeDeleted");
			EntitlementsToBePreserved = new tvpUniqueLicenseIdentifiersList(sPSqlCommand, "@EntitlementsToBePreserved");
			EntitlementsToBeRetried = new tvpUniqueLicenseIdentifiersList(sPSqlCommand, "@EntitlementsToBeRetried");
			RangeStart = sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
			RangeStart.Direction = ParameterDirection.Output;
			RangeEnd = sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
			RangeEnd.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_ChangeSiteSubscriptionId(Guid? SiteSubscriptionId, Guid? NewSiteSubscriptionId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_ChangeSiteSubscriptionId");
			if (!SiteSubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
			}
			if (!NewSiteSubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@NewSiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@NewSiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = NewSiteSubscriptionId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_CheckLicense");
			if (UserKey == null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (AppId == null)
			{
				sPSqlCommand.Parameters.Add("@AppId", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppId", SqlDbType.NVarChar).Value = AppId;
			}
			if (!IsExternalCall.HasValue)
			{
				sPSqlCommand.Parameters.Add("@IsExternalCall", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IsExternalCall", SqlDbType.Bit).Value = IsExternalCall.Value;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_ClearAppInstanceDeploymentData(byte[] CompositePartitionKey, Guid? AppInstanceId)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_ClearAppInstanceDeploymentData");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (!AppInstanceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = AppInstanceId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AM_CountSiteSubscriptionDataRows(Guid? SiteSubscriptionId, out SqlParameter RowCount)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_CountSiteSubscriptionDataRows");
			if (!SiteSubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
			}
			RowCount = sPSqlCommand.Parameters.Add("@RowCount", SqlDbType.Int);
			RowCount.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_CountTenantLicenses(out SqlParameter RangeStart, out SqlParameter RangeEnd)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_CountTenantLicenses");
			RangeStart = sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
			RangeStart.Direction = ParameterDirection.Output;
			RangeEnd = sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
			RangeEnd.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_DecrementSiteSubscriptionAppInstanceCounter(byte[] CompositePartitionKey, out SqlParameter ErrorCode)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_DecrementSiteSubscriptionAppInstanceCounter");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = CompositePartitionKey;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_DeleteLicense");
			if (!LicenseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
			}
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (UserKey == null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_DeleteSiteSubscriptionData(Guid? SiteSubscriptionId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_DeleteSiteSubscriptionData");
			if (!SiteSubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AM_DisablePrincipals(out tvpArrayOfGuids ClientIds, int? DisableFlag)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_DisablePrincipals");
			ClientIds = new tvpArrayOfGuids(sPSqlCommand, "@ClientIds");
			if (!DisableFlag.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DisableFlag", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DisableFlag", SqlDbType.Int).Value = DisableFlag.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AM_DoesSiteSubscriptionDataExist(Guid? SiteSubscriptionId, out SqlParameter DataExists)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_DoesSiteSubscriptionDataExist");
			if (!SiteSubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
			}
			DataExists = sPSqlCommand.Parameters.Add("@DataExists", SqlDbType.Bit);
			DataExists.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetAppAttributionData");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (ContentMarket == null)
			{
				sPSqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = ContentMarket;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AM_GetAppPrincipal(byte[] CompositePartitionKey)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetAppPrincipal");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AM_GetAppPrincipalHavingPerms(int? MaxItemCountToFetch, out SqlParameter RangeStart, out SqlParameter RangeEnd)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetAppPrincipalHavingPerms");
			if (!MaxItemCountToFetch.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = MaxItemCountToFetch.Value;
			}
			RangeStart = sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
			RangeStart.Direction = ParameterDirection.Output;
			RangeEnd = sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
			RangeEnd.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_GetAppPrincipalHavingPermsWithUserIdentity(int? MaxItemCountToFetch, out SqlParameter RangeStart, out SqlParameter RangeEnd, string UserIdentity)
	{
		if (UserIdentity != null && UserIdentity.Length > 255)
		{
			throw new ArgumentException("Length of parameter UserIdentity exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetAppPrincipalHavingPermsWithUserIdentity");
			if (!MaxItemCountToFetch.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = MaxItemCountToFetch.Value;
			}
			RangeStart = sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
			RangeStart.Direction = ParameterDirection.Output;
			RangeEnd = sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
			RangeEnd.Direction = ParameterDirection.Output;
			if (UserIdentity == null)
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AM_GetAppPrincipalPerms(byte[] CompositePartitionKey, Guid? ProviderTypeId, bool? AllowDelegateAppPartitionKey)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetAppPrincipalPerms");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (!ProviderTypeId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = ProviderTypeId.Value;
			}
			if (AllowDelegateAppPartitionKey.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AllowDelegateAppPartitionKey", SqlDbType.Bit).Value = AllowDelegateAppPartitionKey.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetAppPrincipalPermsWithUserIdentity");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (!ProviderTypeId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = ProviderTypeId.Value;
			}
			if (AllowDelegateAppPartitionKey.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AllowDelegateAppPartitionKey", SqlDbType.Bit).Value = AllowDelegateAppPartitionKey.Value;
			}
			if (UserIdentity == null)
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AM_GetApprovedApp(byte[] CompositePartitionKey, Guid? ProductId)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetApprovedApp");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (!ProductId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ProductId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ProductId", SqlDbType.UniqueIdentifier).Value = ProductId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AM_GetApprovedApps(byte[] CompositePartitionKey)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetApprovedApps");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AM_GetApps(int? MaxRows, out SqlParameter RangeStart, out SqlParameter RangeEnd)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetApps");
			if (!MaxRows.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaxRows", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaxRows", SqlDbType.Int).Value = MaxRows.Value;
			}
			RangeStart = sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
			RangeStart.Direction = ParameterDirection.Output;
			RangeEnd = sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
			RangeEnd.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetAppSiteContexts");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (UserIdentity == null)
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AM_GetDeploymentId(byte[] CompositePartitionKey, out SqlParameter ErrorCode)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetDeploymentId");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = CompositePartitionKey;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_GetEntitledApps(string UserKey, int? MaxItemCountToFetch, long? SubTypeQueryBitMask, out SqlParameter RangeStart, out SqlParameter RangeEnd)
	{
		if (UserKey != null && UserKey.Length > 255)
		{
			throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetEntitledApps");
			if (UserKey == null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			if (!MaxItemCountToFetch.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = MaxItemCountToFetch.Value;
			}
			if (!SubTypeQueryBitMask.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubTypeQueryBitMask", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubTypeQueryBitMask", SqlDbType.BigInt).Value = SubTypeQueryBitMask.Value;
			}
			RangeStart = sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
			RangeStart.Direction = ParameterDirection.Output;
			RangeEnd = sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
			RangeEnd.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetLicenseDirectorsForLicenseById");
			if (!LicenseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
			}
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (UserKey == null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			if (!PageSize.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize.Value;
			}
			if (!StartingUserNumber.HasValue)
			{
				sPSqlCommand.Parameters.Add("@StartingUserNumber", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@StartingUserNumber", SqlDbType.Int).Value = StartingUserNumber.Value;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetManageableAppLicenseById");
			if (!LicenseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
			}
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (UserKey == null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_GetManageableAppLicenses(string UserKey, int? MaxItemCountToFetch, out SqlParameter RangeStart, out SqlParameter RangeEnd)
	{
		if (UserKey != null && UserKey.Length > 255)
		{
			throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetManageableAppLicenses");
			if (UserKey != null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			if (!MaxItemCountToFetch.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = MaxItemCountToFetch.Value;
			}
			RangeStart = sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
			RangeStart.Direction = ParameterDirection.Output;
			RangeEnd = sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
			RangeEnd.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetManageableAppLicensesForApp");
			if (UserKey != null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (!LimitCount.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LimitCount", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LimitCount", SqlDbType.Int).Value = LimitCount.Value;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_GetManageableAppLicensesForProductIds(out tvpCompositePartitionKeyList CompositePartitionKeys, out SqlParameter RangeStart, out SqlParameter RangeEnd)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetManageableAppLicensesForProductIds");
			CompositePartitionKeys = new tvpCompositePartitionKeyList(sPSqlCommand, "@CompositePartitionKeys");
			RangeStart = sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
			RangeStart.Direction = ParameterDirection.Output;
			RangeEnd = sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
			RangeEnd.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_GetManageableApps(string UserKey, int? MaxItemCountToFetch, out SqlParameter RangeStart, out SqlParameter RangeEnd)
	{
		if (UserKey != null && UserKey.Length > 255)
		{
			throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetManageableApps");
			if (UserKey == null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			if (!MaxItemCountToFetch.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaxItemCountToFetch", SqlDbType.Int).Value = MaxItemCountToFetch.Value;
			}
			RangeStart = sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
			RangeStart.Direction = ParameterDirection.Output;
			RangeEnd = sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
			RangeEnd.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_GetManageableSubsetForProductIds(string UserKey, out tvpCompositePartitionKeyList CompositePartitionKeyList, out SqlParameter RangeStart, out SqlParameter RangeEnd)
	{
		if (UserKey != null && UserKey.Length > 255)
		{
			throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetManageableSubsetForProductIds");
			if (UserKey == null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			CompositePartitionKeyList = new tvpCompositePartitionKeyList(sPSqlCommand, "@CompositePartitionKeyList");
			RangeStart = sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
			RangeStart.Direction = ParameterDirection.Output;
			RangeEnd = sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
			RangeEnd.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_GetSiteSubscriptionAppSeatData(byte[] CompositePartitionKey, out SqlParameter ErrorCode)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetSiteSubscriptionAppSeatData");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = CompositePartitionKey;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_GetSiteSubscriptionData(Guid? SiteSubscriptionId)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetSiteSubscriptionData");
			if (!SiteSubscriptionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteSubscriptionId", SqlDbType.UniqueIdentifier).Value = SiteSubscriptionId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AM_GetSiteSubscriptionIds()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetSiteSubscriptionIds");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_GetUserAssignmentsForLicenseById(Guid? LicenseId, byte[] CompositePartitionKey, string UserKey, int? PageSize, int? StartingUserNumber, out tvpUserList SearchedUsers, out SqlParameter ErrorCode)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		if (UserKey != null && UserKey.Length > 255)
		{
			throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_GetUserAssignmentsForLicenseById");
			if (!LicenseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
			}
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (UserKey == null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			if (!PageSize.HasValue)
			{
				sPSqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize.Value;
			}
			if (!StartingUserNumber.HasValue)
			{
				sPSqlCommand.Parameters.Add("@StartingUserNumber", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@StartingUserNumber", SqlDbType.Int).Value = StartingUserNumber.Value;
			}
			SearchedUsers = new tvpUserList(sPSqlCommand, "@SearchedUsers");
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_ImportLicense");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (!LicenseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
			}
			if (AppName == null)
			{
				sPSqlCommand.Parameters.Add("@AppName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppName", SqlDbType.NVarChar).Value = AppName;
			}
			if (UserIdentity == null)
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
			}
			if (UserKey == null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			if (PurchaserIdentity == null)
			{
				sPSqlCommand.Parameters.Add("@PurchaserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PurchaserIdentity", SqlDbType.NVarChar).Value = PurchaserIdentity;
			}
			if (!((int?)LicenseType).HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseType", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseType", SqlDbType.TinyInt).Value = LicenseType.Value;
			}
			if (!((int?)OmexLicenseType).HasValue)
			{
				sPSqlCommand.Parameters.Add("@OmexLicenseType", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@OmexLicenseType", SqlDbType.TinyInt).Value = OmexLicenseType.Value;
			}
			if (!MaxUserCount.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaxUserCount", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaxUserCount", SqlDbType.Int).Value = MaxUserCount.Value;
			}
			if (!ExpirationDate.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ExpirationDate", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ExpirationDate", SqlDbType.DateTime).Value = ExpirationDate.Value;
			}
			if (AssetId == null)
			{
				sPSqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = AssetId;
			}
			if (!DeploymentId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DeploymentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DeploymentId", SqlDbType.UniqueIdentifier).Value = DeploymentId.Value;
			}
			if (!LicenseAcquisitionDate.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseAcquisitionDate", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseAcquisitionDate", SqlDbType.DateTime).Value = LicenseAcquisitionDate.Value;
			}
			if (!TokenExpiryDate.HasValue)
			{
				sPSqlCommand.Parameters.Add("@TokenExpiryDate", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TokenExpiryDate", SqlDbType.DateTime).Value = TokenExpiryDate.Value;
			}
			if (ContentMarket == null)
			{
				sPSqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = ContentMarket;
			}
			if (BillingMarket == null)
			{
				sPSqlCommand.Parameters.Add("@BillingMarket", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@BillingMarket", SqlDbType.NVarChar).Value = BillingMarket;
			}
			if (IconUrl == null)
			{
				sPSqlCommand.Parameters.Add("@IconUrl", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IconUrl", SqlDbType.NVarChar).Value = IconUrl;
			}
			if (ProviderName == null)
			{
				sPSqlCommand.Parameters.Add("@ProviderName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ProviderName", SqlDbType.NVarChar).Value = ProviderName;
			}
			if (RawXMLEntitlementToken == null)
			{
				sPSqlCommand.Parameters.Add("@RawXMLEntitlementToken", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RawXMLEntitlementToken", SqlDbType.NVarChar).Value = RawXMLEntitlementToken;
			}
			if (!IsTestLicense.HasValue)
			{
				sPSqlCommand.Parameters.Add("@IsTestLicense", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IsTestLicense", SqlDbType.Bit).Value = IsTestLicense.Value;
			}
			if (!AppSubType.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AppSubType", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppSubType", SqlDbType.BigInt).Value = AppSubType.Value;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_IncrementSiteSubscriptionAppInstanceCounter(byte[] CompositePartitionKey, out SqlParameter ErrorCode)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_IncrementSiteSubscriptionAppInstanceCounter");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = CompositePartitionKey;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_InternalDeleteLicense(Guid? LicenseId, byte[] CompositePartitionKey)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_InternalDeleteLicense");
			if (!LicenseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
			}
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_InternalInsertLicense");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (!LicenseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
			}
			if (UserIdentity == null)
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
			}
			if (UserKey == null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			if (PurchaserIdentity == null)
			{
				sPSqlCommand.Parameters.Add("@PurchaserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PurchaserIdentity", SqlDbType.NVarChar).Value = PurchaserIdentity;
			}
			if (!((int?)LicenseType).HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseType", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseType", SqlDbType.TinyInt).Value = LicenseType.Value;
			}
			if (!((int?)OmexLicenseType).HasValue)
			{
				sPSqlCommand.Parameters.Add("@OmexLicenseType", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@OmexLicenseType", SqlDbType.TinyInt).Value = OmexLicenseType.Value;
			}
			if (!MaxUserCount.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaxUserCount", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaxUserCount", SqlDbType.Int).Value = MaxUserCount.Value;
			}
			CurrentUserCount = sPSqlCommand.Parameters.Add("@CurrentUserCount", SqlDbType.Int);
			CurrentUserCount.Direction = ParameterDirection.Output;
			if (!ExpirationDate.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ExpirationDate", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ExpirationDate", SqlDbType.DateTime).Value = ExpirationDate.Value;
			}
			if (AssetId == null)
			{
				sPSqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = AssetId;
			}
			if (!DeploymentId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DeploymentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DeploymentId", SqlDbType.UniqueIdentifier).Value = DeploymentId.Value;
			}
			if (!LicenseAcquisitionDate.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseAcquisitionDate", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseAcquisitionDate", SqlDbType.DateTime).Value = LicenseAcquisitionDate.Value;
			}
			if (!TokenExpiryDate.HasValue)
			{
				sPSqlCommand.Parameters.Add("@TokenExpiryDate", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TokenExpiryDate", SqlDbType.DateTime).Value = TokenExpiryDate.Value;
			}
			if (ContentMarket == null)
			{
				sPSqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = ContentMarket;
			}
			if (BillingMarket == null)
			{
				sPSqlCommand.Parameters.Add("@BillingMarket", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@BillingMarket", SqlDbType.NVarChar).Value = BillingMarket;
			}
			if (RawXMLEntitlementToken == null)
			{
				sPSqlCommand.Parameters.Add("@RawXMLEntitlementToken", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RawXMLEntitlementToken", SqlDbType.NVarChar).Value = RawXMLEntitlementToken;
			}
			if (!RetryRenewalAfter.HasValue)
			{
				sPSqlCommand.Parameters.Add("@RetryRenewalAfter", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RetryRenewalAfter", SqlDbType.DateTime).Value = RetryRenewalAfter.Value;
			}
			if (!IsPending.HasValue)
			{
				sPSqlCommand.Parameters.Add("@IsPending", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IsPending", SqlDbType.Bit).Value = IsPending.Value;
			}
			if (!IsTestLicense.HasValue)
			{
				sPSqlCommand.Parameters.Add("@IsTestLicense", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IsTestLicense", SqlDbType.Bit).Value = IsTestLicense.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_InternalUpdateLicense");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (!LicenseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
			}
			if (UserIdentity == null)
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
			}
			if (UserKey == null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			if (!MaxUserCount.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaxUserCount", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaxUserCount", SqlDbType.Int).Value = MaxUserCount.Value;
			}
			CurrentUserCount = sPSqlCommand.Parameters.Add("@CurrentUserCount", SqlDbType.Int);
			CurrentUserCount.Direction = ParameterDirection.Output;
			if (!((int?)LicenseType).HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseType", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseType", SqlDbType.TinyInt).Value = LicenseType.Value;
			}
			if (!((int?)OmexLicenseType).HasValue)
			{
				sPSqlCommand.Parameters.Add("@OmexLicenseType", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@OmexLicenseType", SqlDbType.TinyInt).Value = OmexLicenseType.Value;
			}
			if (PurchaserIdentity == null)
			{
				sPSqlCommand.Parameters.Add("@PurchaserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@PurchaserIdentity", SqlDbType.NVarChar).Value = PurchaserIdentity;
			}
			if (!((int?)OldLicenseType).HasValue)
			{
				sPSqlCommand.Parameters.Add("@OldLicenseType", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@OldLicenseType", SqlDbType.TinyInt).Value = OldLicenseType.Value;
			}
			if (!ExpirationDate.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ExpirationDate", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ExpirationDate", SqlDbType.DateTime).Value = ExpirationDate.Value;
			}
			if (AssetId == null)
			{
				sPSqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = AssetId;
			}
			if (!DeploymentId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@DeploymentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DeploymentId", SqlDbType.UniqueIdentifier).Value = DeploymentId.Value;
			}
			if (!LicenseAcquisitionDate.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseAcquisitionDate", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseAcquisitionDate", SqlDbType.DateTime).Value = LicenseAcquisitionDate.Value;
			}
			if (!TokenExpiryDate.HasValue)
			{
				sPSqlCommand.Parameters.Add("@TokenExpiryDate", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TokenExpiryDate", SqlDbType.DateTime).Value = TokenExpiryDate.Value;
			}
			if (ContentMarket == null)
			{
				sPSqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = ContentMarket;
			}
			if (BillingMarket == null)
			{
				sPSqlCommand.Parameters.Add("@BillingMarket", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@BillingMarket", SqlDbType.NVarChar).Value = BillingMarket;
			}
			if (RawXMLEntitlementToken == null)
			{
				sPSqlCommand.Parameters.Add("@RawXMLEntitlementToken", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RawXMLEntitlementToken", SqlDbType.NVarChar).Value = RawXMLEntitlementToken;
			}
			if (!RetryRenewalAfter.HasValue)
			{
				sPSqlCommand.Parameters.Add("@RetryRenewalAfter", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RetryRenewalAfter", SqlDbType.DateTime).Value = RetryRenewalAfter.Value;
			}
			if (!IsPending.HasValue)
			{
				sPSqlCommand.Parameters.Add("@IsPending", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IsPending", SqlDbType.Bit).Value = IsPending.Value;
			}
			if (!IsTestLicense.HasValue)
			{
				sPSqlCommand.Parameters.Add("@IsTestLicense", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@IsTestLicense", SqlDbType.Bit).Value = IsTestLicense.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_PutAppPrincipal");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (Title == null)
			{
				sPSqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = Title;
			}
			if (RedirectUrl == null)
			{
				sPSqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = RedirectUrl;
			}
			if (Realm == null)
			{
				sPSqlCommand.Parameters.Add("@Realm", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Realm", SqlDbType.NVarChar).Value = Realm;
			}
			if (!AuthoritySource.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AuthoritySource", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AuthoritySource", SqlDbType.Bit).Value = AuthoritySource.Value;
			}
			if (IsInternalDirectoryOnlyApp.HasValue)
			{
				sPSqlCommand.Parameters.Add("@IsInternalDirectoryOnlyApp", SqlDbType.Bit).Value = IsInternalDirectoryOnlyApp.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_PutAppPrincipalAppInstance");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (!AppInstanceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = AppInstanceId.Value;
			}
			if (!ProductId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ProductId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ProductId", SqlDbType.UniqueIdentifier).Value = ProductId.Value;
			}
			if (AssetId == null)
			{
				sPSqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AssetId", SqlDbType.NVarChar).Value = AssetId;
			}
			if (ContentMarket == null)
			{
				sPSqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ContentMarket", SqlDbType.NVarChar).Value = ContentMarket;
			}
			if (!((int?)AppSource).HasValue)
			{
				sPSqlCommand.Parameters.Add("@AppSource", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppSource", SqlDbType.TinyInt).Value = AppSource.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_PutAppPrincipalPerm");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (Title == null)
			{
				sPSqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = Title;
			}
			if (RedirectUrl == null)
			{
				sPSqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = RedirectUrl;
			}
			if (Realm == null)
			{
				sPSqlCommand.Parameters.Add("@Realm", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Realm", SqlDbType.NVarChar).Value = Realm;
			}
			if (!AuthoritySource.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AuthoritySource", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AuthoritySource", SqlDbType.Bit).Value = AuthoritySource.Value;
			}
			if (!ProviderTypeId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = ProviderTypeId.Value;
			}
			if (Perm == null)
			{
				sPSqlCommand.Parameters.Add("@Perm", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Perm", SqlDbType.VarBinary).Value = Perm;
			}
			if (!Version.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.Int).Value = Version.Value;
			}
			NewVersion = sPSqlCommand.Parameters.Add("@NewVersion", SqlDbType.Int);
			NewVersion.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_PutAppPrincipalPermWithUserIdentity");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (Title == null)
			{
				sPSqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Title", SqlDbType.NVarChar).Value = Title;
			}
			if (RedirectUrl == null)
			{
				sPSqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RedirectUrl", SqlDbType.NVarChar).Value = RedirectUrl;
			}
			if (Realm == null)
			{
				sPSqlCommand.Parameters.Add("@Realm", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Realm", SqlDbType.NVarChar).Value = Realm;
			}
			if (!AuthoritySource.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AuthoritySource", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AuthoritySource", SqlDbType.Bit).Value = AuthoritySource.Value;
			}
			if (!ProviderTypeId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = ProviderTypeId.Value;
			}
			if (Perm == null)
			{
				sPSqlCommand.Parameters.Add("@Perm", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Perm", SqlDbType.VarBinary).Value = Perm;
			}
			if (!Version.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.Int).Value = Version.Value;
			}
			NewVersion = sPSqlCommand.Parameters.Add("@NewVersion", SqlDbType.Int);
			NewVersion.Direction = ParameterDirection.Output;
			if (UserIdentity == null)
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_PutAppPrincipalUserRevocation");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (UserIdentity == null)
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
			}
			if (!Revoked.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Revoked", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Revoked", SqlDbType.DateTime).Value = Revoked.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_PutAppSiteContexts");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (UserIdentity == null)
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
			}
			if (SiteContexts == null)
			{
				sPSqlCommand.Parameters.Add("@SiteContexts", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SiteContexts", SqlDbType.NVarChar).Value = SiteContexts;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_RegisterOAuthAppIdWithProduct");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (AppId == null)
			{
				sPSqlCommand.Parameters.Add("@AppId", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppId", SqlDbType.NVarChar).Value = AppId;
			}
			if (!AppInstanceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = AppInstanceId.Value;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_RemoveAppPrincipalAppInstancePerms(byte[] CompositePartitionKey, Guid? AppInstanceId, out SqlParameter AllPermsRemoved)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_RemoveAppPrincipalAppInstancePerms");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (!AppInstanceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = AppInstanceId.Value;
			}
			AllPermsRemoved = sPSqlCommand.Parameters.Add("@AllPermsRemoved", SqlDbType.Bit);
			AllPermsRemoved.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_RemoveAppPrincipalPerms(byte[] CompositePartitionKey, Guid? ProviderTypeId)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_RemoveAppPrincipalPerms");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (!ProviderTypeId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = ProviderTypeId.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_RemoveAppPrincipalPermsWithUserIdentity");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (!ProviderTypeId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ProviderTypeId", SqlDbType.UniqueIdentifier).Value = ProviderTypeId.Value;
			}
			if (UserIdentity == null)
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserIdentity", SqlDbType.NVarChar).Value = UserIdentity;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AM_RemoveApprovedAppById(byte[] CompositePartitionKey, Guid? Id)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_RemoveApprovedAppById");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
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

	internal static SPSqlCommand proc_AM_RemoveLicenseDirectors(out tvpUserList Users, Guid? LicenseId, byte[] CompositePartitionKey, string UserKey, out SqlParameter ErrorCode)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		if (UserKey != null && UserKey.Length > 255)
		{
			throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_RemoveLicenseDirectors");
			Users = new tvpUserList(sPSqlCommand, "@Users");
			if (!LicenseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
			}
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (UserKey == null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_RemoveRegisteredOAuthAppId");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (AppId == null)
			{
				sPSqlCommand.Parameters.Add("@AppId", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppId", SqlDbType.NVarChar).Value = AppId;
			}
			if (!AppInstanceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = AppInstanceId.Value;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_RemoveUserLicenseAssignments(out tvpUserList Users, Guid? LicenseId, byte[] CompositePartitionKey, string UserKey, out SqlParameter ErrorCode)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 33)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		if (UserKey != null && UserKey.Length > 255)
		{
			throw new ArgumentException("Length of parameter UserKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_RemoveUserLicenseAssignments");
			Users = new tvpUserList(sPSqlCommand, "@Users");
			if (!LicenseId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LicenseId", SqlDbType.UniqueIdentifier).Value = LicenseId.Value;
			}
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (UserKey == null)
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@UserKey", SqlDbType.NVarChar).Value = UserKey;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_SetAppPrincipalDelegateAppPartitionKey");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (DelegateAppPartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@DelegateAppPartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DelegateAppPartitionKey", SqlDbType.VarBinary).Value = DelegateAppPartitionKey;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AM_SetDeploymentId(byte[] CompositePartitionKey, Guid? NewDeploymentId, out SqlParameter ErrorCode)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_SetDeploymentId");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = CompositePartitionKey;
			}
			if (!NewDeploymentId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@NewDeploymentId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@NewDeploymentId", SqlDbType.UniqueIdentifier).Value = NewDeploymentId.Value;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_SetSiteSubscriptionAppInstanceCounter(byte[] CompositePartitionKey, int? Count, out SqlParameter ErrorCode)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_SetSiteSubscriptionAppInstanceCounter");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = CompositePartitionKey;
			}
			if (!Count.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = Count.Value;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_SetSiteSubscriptionAppSeatData(byte[] CompositePartitionKey, double? AppSeatQuota, double? AppInstanceCountQuota, out SqlParameter ErrorCode)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 17)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_SetSiteSubscriptionAppSeatData");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.Binary).Value = CompositePartitionKey;
			}
			if (!AppSeatQuota.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AppSeatQuota", SqlDbType.Float).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppSeatQuota", SqlDbType.Float).Value = AppSeatQuota.Value;
			}
			if (!AppInstanceCountQuota.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AppInstanceCountQuota", SqlDbType.Float).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppInstanceCountQuota", SqlDbType.Float).Value = AppInstanceCountQuota.Value;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_AM_UpdateAppInstanceDeploymentData(byte[] CompositePartitionKey, Guid? AppInstanceId, string DeploymentData)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_UpdateAppInstanceDeploymentData");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (!AppInstanceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AppInstanceId", SqlDbType.UniqueIdentifier).Value = AppInstanceId.Value;
			}
			if (DeploymentData == null)
			{
				sPSqlCommand.Parameters.Add("@DeploymentData", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DeploymentData", SqlDbType.NVarChar).Value = DeploymentData;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_AM_UpdateAppPrincipalFlags(byte[] CompositePartitionKey, int? Flag, bool? SetOrClearFlags)
	{
		if (CompositePartitionKey != null && CompositePartitionKey.Length > 529)
		{
			throw new ArgumentException("Length of parameter CompositePartitionKey exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AM_UpdateAppPrincipalFlags");
			if (CompositePartitionKey == null)
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CompositePartitionKey", SqlDbType.VarBinary).Value = CompositePartitionKey;
			}
			if (!Flag.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Flag", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Flag", SqlDbType.Int).Value = Flag.Value;
			}
			if (!SetOrClearFlags.HasValue)
			{
				sPSqlCommand.Parameters.Add("@SetOrClearFlags", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SetOrClearFlags", SqlDbType.Bit).Value = SetOrClearFlags.Value;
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

	internal static SPSqlCommand proc_CheckInternalRangeContainment(out SqlParameter TargetRangeStart, out SqlParameter TargetRangeEnd, bool? ForWrite)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_CheckInternalRangeContainment");
			TargetRangeStart = sPSqlCommand.Parameters.Add("@TargetRangeStart", SqlDbType.VarBinary, -1);
			TargetRangeStart.Direction = ParameterDirection.Output;
			TargetRangeEnd = sPSqlCommand.Parameters.Add("@TargetRangeEnd", SqlDbType.VarBinary, -1);
			TargetRangeEnd.Direction = ParameterDirection.Output;
			if (!ForWrite.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ForWrite", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ForWrite", SqlDbType.Bit).Value = ForWrite.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ClearDeletedSubRange");
			if (!Upper.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
			}
			if (InitialDeletedSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@InitialDeletedSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialDeletedSubRangePoint", SqlDbType.VarBinary).Value = InitialDeletedSubRangePoint;
			}
			if (InitialRangeStart == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
			}
			if (InitialRangeEnd == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
			}
			if (!((int?)MajorActionType).HasValue)
			{
				sPSqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = MajorActionType.Value;
			}
			if (!CorrelationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = CorrelationId.Value;
			}
			if (LogDetails == null)
			{
				sPSqlCommand.Parameters.Add("@LogDetails", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LogDetails", SqlDbType.NVarChar).Value = LogDetails;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_ClearPartitions(out SqlParameter RangeStart, out SqlParameter RangeEnd, int? Limit)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ClearPartitions");
			RangeStart = sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary, 529);
			RangeStart.Direction = ParameterDirection.Output;
			RangeEnd = sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary, 529);
			RangeEnd.Direction = ParameterDirection.Output;
			if (!Limit.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Limit", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Limit", SqlDbType.Int).Value = Limit.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_ClearScaleOutLog(int? LogEntryTimeout, out SqlParameter ErrorCode)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ClearScaleOutLog");
			if (!LogEntryTimeout.HasValue)
			{
				sPSqlCommand.Parameters.Add("@LogEntryTimeout", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LogEntryTimeout", SqlDbType.Int).Value = LogEntryTimeout.Value;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_CreateDataMovePlan(bool? Upper, int? ChunkSize, long? WeightToMove, long? TotalWeight)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_CreateDataMovePlan");
			if (!Upper.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
			}
			if (!ChunkSize.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ChunkSize", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ChunkSize", SqlDbType.Int).Value = ChunkSize.Value;
			}
			if (!WeightToMove.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WeightToMove", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WeightToMove", SqlDbType.BigInt).Value = WeightToMove.Value;
			}
			if (!TotalWeight.HasValue)
			{
				sPSqlCommand.Parameters.Add("@TotalWeight", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TotalWeight", SqlDbType.BigInt).Value = TotalWeight.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_CreateDataRange(byte[] RangeStart, byte[] RangeEnd, out SqlParameter ErrorCode)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_CreateDataRange");
			if (RangeStart == null)
			{
				sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RangeStart", SqlDbType.VarBinary).Value = RangeStart;
			}
			if (RangeEnd == null)
			{
				sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RangeEnd", SqlDbType.VarBinary).Value = RangeEnd;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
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

	internal static SPSqlCommand proc_ExtendRange(byte[] RangePoint, bool? Upper, bool? AsChanging, byte[] InitialRangeStart, byte[] InitialRangeEnd, byte[] InitialSubRangePoint, byte? InitialSubRangeMode, byte[] InitialOppositeSubRangePoint, byte? InitialOppositeSubRangeMode, byte? MajorActionType, Guid? CorrelationId, string LogDetails, out SqlParameter ErrorCode)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ExtendRange");
			if (RangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@RangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RangePoint", SqlDbType.VarBinary).Value = RangePoint;
			}
			if (!Upper.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
			}
			if (!AsChanging.HasValue)
			{
				sPSqlCommand.Parameters.Add("@AsChanging", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@AsChanging", SqlDbType.Bit).Value = AsChanging.Value;
			}
			if (InitialRangeStart == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
			}
			if (InitialRangeEnd == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
			}
			if (InitialSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@InitialSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialSubRangePoint", SqlDbType.VarBinary).Value = InitialSubRangePoint;
			}
			if (!((int?)InitialSubRangeMode).HasValue)
			{
				sPSqlCommand.Parameters.Add("@InitialSubRangeMode", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialSubRangeMode", SqlDbType.TinyInt).Value = InitialSubRangeMode.Value;
			}
			if (InitialOppositeSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@InitialOppositeSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialOppositeSubRangePoint", SqlDbType.VarBinary).Value = InitialOppositeSubRangePoint;
			}
			if (!((int?)InitialOppositeSubRangeMode).HasValue)
			{
				sPSqlCommand.Parameters.Add("@InitialOppositeSubRangeMode", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialOppositeSubRangeMode", SqlDbType.TinyInt).Value = InitialOppositeSubRangeMode.Value;
			}
			if (!((int?)MajorActionType).HasValue)
			{
				sPSqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = MajorActionType.Value;
			}
			if (!CorrelationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = CorrelationId.Value;
			}
			if (LogDetails == null)
			{
				sPSqlCommand.Parameters.Add("@LogDetails", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LogDetails", SqlDbType.NVarChar).Value = LogDetails;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_GetDataRange()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetDataRange");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_GetPartitionsCountAndWeight()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetPartitionsCountAndWeight");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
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

	internal static SPSqlCommand proc_LogScaleOutOperation(byte? MinorActionType, byte? MajorActionType, Guid? CorrelationId, byte[] SubRangePoint, byte[] RangeLimitPoint, DateTime? TimeStarted, string Details)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_LogScaleOutOperation");
			if (!((int?)MinorActionType).HasValue)
			{
				sPSqlCommand.Parameters.Add("@MinorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MinorActionType", SqlDbType.TinyInt).Value = MinorActionType.Value;
			}
			if (!((int?)MajorActionType).HasValue)
			{
				sPSqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = MajorActionType.Value;
			}
			if (!CorrelationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = CorrelationId.Value;
			}
			if (SubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@SubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubRangePoint", SqlDbType.VarBinary).Value = SubRangePoint;
			}
			if (RangeLimitPoint == null)
			{
				sPSqlCommand.Parameters.Add("@RangeLimitPoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RangeLimitPoint", SqlDbType.VarBinary).Value = RangeLimitPoint;
			}
			if (!TimeStarted.HasValue)
			{
				sPSqlCommand.Parameters.Add("@TimeStarted", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TimeStarted", SqlDbType.DateTime).Value = TimeStarted.Value;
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

	internal static SPSqlCommand proc_MarkDataSubRange(byte[] SubRangePoint, byte? SubRangeMode, bool? Upper, byte[] InitialRangeStart, byte[] InitialRangeEnd, byte[] InitialSubRangePoint, byte? InitialSubRangeMode, byte[] InitialOppositeSubRangePoint, byte? InitialOppositeSubRangeMode, byte? MajorActionType, Guid? CorrelationId, string LogDetails, out SqlParameter ErrorCode)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_MarkDataSubRange");
			if (SubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@SubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubRangePoint", SqlDbType.VarBinary).Value = SubRangePoint;
			}
			if (!((int?)SubRangeMode).HasValue)
			{
				sPSqlCommand.Parameters.Add("@SubRangeMode", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@SubRangeMode", SqlDbType.TinyInt).Value = SubRangeMode.Value;
			}
			if (!Upper.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
			}
			if (InitialRangeStart == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
			}
			if (InitialRangeEnd == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
			}
			if (InitialSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@InitialSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialSubRangePoint", SqlDbType.VarBinary).Value = InitialSubRangePoint;
			}
			if (!((int?)InitialSubRangeMode).HasValue)
			{
				sPSqlCommand.Parameters.Add("@InitialSubRangeMode", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialSubRangeMode", SqlDbType.TinyInt).Value = InitialSubRangeMode.Value;
			}
			if (InitialOppositeSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@InitialOppositeSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialOppositeSubRangePoint", SqlDbType.VarBinary).Value = InitialOppositeSubRangePoint;
			}
			if (!((int?)InitialOppositeSubRangeMode).HasValue)
			{
				sPSqlCommand.Parameters.Add("@InitialOppositeSubRangeMode", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialOppositeSubRangeMode", SqlDbType.TinyInt).Value = InitialOppositeSubRangeMode.Value;
			}
			if (!((int?)MajorActionType).HasValue)
			{
				sPSqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = MajorActionType.Value;
			}
			if (!CorrelationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = CorrelationId.Value;
			}
			if (LogDetails == null)
			{
				sPSqlCommand.Parameters.Add("@LogDetails", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@LogDetails", SqlDbType.NVarChar).Value = LogDetails;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_QueryScaleOutLog(int? Count)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_QueryScaleOutLog");
			if (!Count.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = Count.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_QueryScaleOutLogWithCorrelationId(byte? MajorActionType, Guid? CorrelationId, int? Count)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_QueryScaleOutLogWithCorrelationId");
			if (!((int?)MajorActionType).HasValue)
			{
				sPSqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = MajorActionType.Value;
			}
			if (!CorrelationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = CorrelationId.Value;
			}
			if (!Count.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = Count.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_QueryScaleOutLogWithMajorAction(byte? MajorActionType, int? Count)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_QueryScaleOutLogWithMajorAction");
			if (!((int?)MajorActionType).HasValue)
			{
				sPSqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = MajorActionType.Value;
			}
			if (!Count.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = Count.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_QueryScaleOutLogWithRangeLimitPoint(byte? MajorActionType, Guid? CorrelationId, byte[] RangeLimitPoint, int? Count)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_QueryScaleOutLogWithRangeLimitPoint");
			if (!((int?)MajorActionType).HasValue)
			{
				sPSqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MajorActionType", SqlDbType.TinyInt).Value = MajorActionType.Value;
			}
			if (!CorrelationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier).Value = CorrelationId.Value;
			}
			if (RangeLimitPoint == null)
			{
				sPSqlCommand.Parameters.Add("@RangeLimitPoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@RangeLimitPoint", SqlDbType.VarBinary).Value = RangeLimitPoint;
			}
			if (!Count.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Count", SqlDbType.Int).Value = Count.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_ReadDataSubRange(bool? Upper, byte[] ReadSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ReadDataSubRange");
			if (!Upper.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
			}
			if (ReadSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@ReadSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ReadSubRangePoint", SqlDbType.VarBinary).Value = ReadSubRangePoint;
			}
			if (InitialRangeStart == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
			}
			if (InitialRangeEnd == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_RenewScaleOutDatabaseId()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_RenewScaleOutDatabaseId");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_ScaleOutInsertAM_AppPrincipalAppInstances(out tvpScaleOutInsertAM_AppPrincipalAppInstances Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_AppPrincipalAppInstances");
			Data = new tvpScaleOutInsertAM_AppPrincipalAppInstances(sPSqlCommand, "@Data");
			if (!Upper.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
			}
			if (ChangingSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
			}
			if (InitialRangeStart == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
			}
			if (InitialRangeEnd == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_ScaleOutInsertAM_AppPrincipalPerms(out tvpScaleOutInsertAM_AppPrincipalPerms Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_AppPrincipalPerms");
			Data = new tvpScaleOutInsertAM_AppPrincipalPerms(sPSqlCommand, "@Data");
			if (!Upper.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
			}
			if (ChangingSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
			}
			if (InitialRangeStart == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
			}
			if (InitialRangeEnd == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_ScaleOutInsertAM_AppPrincipals(out tvpScaleOutInsertAM_AppPrincipals Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_AppPrincipals");
			Data = new tvpScaleOutInsertAM_AppPrincipals(sPSqlCommand, "@Data");
			if (!Upper.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
			}
			if (ChangingSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
			}
			if (InitialRangeStart == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
			}
			if (InitialRangeEnd == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_ScaleOutInsertAM_DeploymentIds(out tvpScaleOutInsertAM_DeploymentIds Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_DeploymentIds");
			Data = new tvpScaleOutInsertAM_DeploymentIds(sPSqlCommand, "@Data");
			if (!Upper.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
			}
			if (ChangingSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
			}
			if (InitialRangeStart == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
			}
			if (InitialRangeEnd == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_ScaleOutInsertAM_LicensedAppInfo(out tvpScaleOutInsertAM_LicensedAppInfo Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_LicensedAppInfo");
			Data = new tvpScaleOutInsertAM_LicensedAppInfo(sPSqlCommand, "@Data");
			if (!Upper.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
			}
			if (ChangingSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
			}
			if (InitialRangeStart == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
			}
			if (InitialRangeEnd == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_ScaleOutInsertAM_LicenseDirectors(out tvpScaleOutInsertAM_LicenseDirectors Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_LicenseDirectors");
			Data = new tvpScaleOutInsertAM_LicenseDirectors(sPSqlCommand, "@Data");
			if (!Upper.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
			}
			if (ChangingSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
			}
			if (InitialRangeStart == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
			}
			if (InitialRangeEnd == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_ScaleOutInsertAM_Licenses(out tvpScaleOutInsertAM_Licenses Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_Licenses");
			Data = new tvpScaleOutInsertAM_Licenses(sPSqlCommand, "@Data");
			if (!Upper.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
			}
			if (ChangingSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
			}
			if (InitialRangeStart == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
			}
			if (InitialRangeEnd == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_ScaleOutInsertAM_ProductOAuthRegistration(out tvpScaleOutInsertAM_ProductOAuthRegistration Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_ProductOAuthRegistration");
			Data = new tvpScaleOutInsertAM_ProductOAuthRegistration(sPSqlCommand, "@Data");
			if (!Upper.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
			}
			if (ChangingSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
			}
			if (InitialRangeStart == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
			}
			if (InitialRangeEnd == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_ScaleOutInsertAM_SiteSubscriptionAppSeatData(out tvpScaleOutInsertAM_SiteSubscriptionAppSeatData Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_SiteSubscriptionAppSeatData");
			Data = new tvpScaleOutInsertAM_SiteSubscriptionAppSeatData(sPSqlCommand, "@Data");
			if (!Upper.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
			}
			if (ChangingSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
			}
			if (InitialRangeStart == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
			}
			if (InitialRangeEnd == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_ScaleOutInsertAM_UserAssignments(out tvpScaleOutInsertAM_UserAssignments Data, bool? Upper, byte[] ChangingSubRangePoint, byte[] InitialRangeStart, byte[] InitialRangeEnd, out SqlParameter ErrorCode)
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
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_ScaleOutInsertAM_UserAssignments");
			Data = new tvpScaleOutInsertAM_UserAssignments(sPSqlCommand, "@Data");
			if (!Upper.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Upper", SqlDbType.Bit).Value = Upper.Value;
			}
			if (ChangingSubRangePoint == null)
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ChangingSubRangePoint", SqlDbType.VarBinary).Value = ChangingSubRangePoint;
			}
			if (InitialRangeStart == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeStart", SqlDbType.VarBinary).Value = InitialRangeStart;
			}
			if (InitialRangeEnd == null)
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@InitialRangeEnd", SqlDbType.VarBinary).Value = InitialRangeEnd;
			}
			ErrorCode = sPSqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
			ErrorCode.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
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
