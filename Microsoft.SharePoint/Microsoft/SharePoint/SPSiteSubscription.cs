using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200167C RID: 5756
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteSubscription
	{
		// Token: 0x0600E9AD RID: 59821 RVA: 0x005B6AAA File Offset: 0x005B4CAA
		internal SPSiteSubscription(SPSiteSubscriptionCollection subscriptions, Guid id, SPFarm farm)
			: this(subscriptions, id, farm, SPUrlZone.Default)
		{
		}

		// Token: 0x0600E9AE RID: 59822 RVA: 0x005B6AB8 File Offset: 0x005B4CB8
		internal SPSiteSubscription(SPSiteSubscriptionCollection subscriptions, Guid id, SPFarm farm, SPUrlZone zone)
		{
			if (id == Guid.Empty)
			{
				throw new ArgumentException(SPResource.GetString("InvalidSubscriptionId", new object[] { id }), "id");
			}
			if (farm == null)
			{
				throw new ArgumentNullException("farm");
			}
			this.m_subscriptions = subscriptions;
			this.m_Id = id;
			this.m_Farm = farm;
			this.m_Zone = zone;
		}

		// Token: 0x0600E9AF RID: 59823 RVA: 0x005B6B36 File Offset: 0x005B4D36
		public static SPSiteSubscription Create()
		{
			return SPSiteSubscription.Create(Guid.NewGuid());
		}

		// Token: 0x0600E9B0 RID: 59824 RVA: 0x005B6B42 File Offset: 0x005B4D42
		internal static bool AreSubscriptionsCompatible(SPSite site1, SPSite site2, bool bThrowIfNotCompatible)
		{
			if (site1 == null)
			{
				throw new ArgumentNullException("site1");
			}
			if (site2 == null)
			{
				throw new ArgumentNullException("site2");
			}
			return SPSiteSubscription.AreSubscriptionsCompatible(site1.SiteSubscription, site2.SiteSubscription, bThrowIfNotCompatible);
		}

		// Token: 0x0600E9B1 RID: 59825 RVA: 0x005B6B72 File Offset: 0x005B4D72
		internal static bool AreSubscriptionsCompatible(SPSiteSubscription sub1, SPSiteSubscription sub2, bool bThrowIfNotCompatible)
		{
			if (sub1 == null || sub2 == null)
			{
				return true;
			}
			if (sub1.Id == sub2.Id)
			{
				return true;
			}
			if (bThrowIfNotCompatible)
			{
				ULS.SendTraceTag(8131399U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "SPSiteSubscription.AreSubscriptionsCompatible: Throwing UnauthorizedAccessException due to mismatched site subscription IDs");
				throw new UnauthorizedAccessException();
			}
			return false;
		}

		// Token: 0x0600E9B2 RID: 59826 RVA: 0x005B6BB4 File Offset: 0x005B4DB4
		public static SPSiteSubscription Create(Guid siteSubscriptionId)
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			SPSiteSubscription spsiteSubscription = new SPSiteSubscription(null, siteSubscriptionId, local);
			ULS.SendTraceTag(896169570U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Successfully created '{0}'.", new object[] { spsiteSubscription.ToString() });
			return spsiteSubscription;
		}

		// Token: 0x17004763 RID: 18275
		// (get) Token: 0x0600E9B3 RID: 59827 RVA: 0x005B6C17 File Offset: 0x005B4E17
		public SPSiteSubscriptionIdentifier Id
		{
			get
			{
				return new SPSiteSubscriptionIdentifier(this.m_Id);
			}
		}

		// Token: 0x17004764 RID: 18276
		// (get) Token: 0x0600E9B4 RID: 59828 RVA: 0x005B6C24 File Offset: 0x005B4E24
		public SPSiteSubscriptionSiteCollection Sites
		{
			get
			{
				return new SPSiteSubscriptionSiteCollection(this, this.m_Farm, this.m_Zone);
			}
		}

		// Token: 0x17004765 RID: 18277
		// (get) Token: 0x0600E9B5 RID: 59829 RVA: 0x005B6C38 File Offset: 0x005B4E38
		internal SPSiteSubscriptionSharingSettings SharingSettings
		{
			get
			{
				if (this.m_sharingSettings == null)
				{
					this.m_sharingSettings = new SPSiteSubscriptionSharingSettings(this);
					ULS.SendTraceTag(19961363U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSiteSubscription.SharingSettings: SharingSettings created for site subscription: {0}", new object[] { this.m_Id.ToString() });
				}
				return this.m_sharingSettings;
			}
		}

		// Token: 0x17004766 RID: 18278
		// (get) Token: 0x0600E9B6 RID: 59830 RVA: 0x005B6C94 File Offset: 0x005B4E94
		public long DiskUsedMB
		{
			get
			{
				SPSiteSubscriptionQuotaUsage quotaExcludingSDPFreeQuota = this.GetQuotaExcludingSDPFreeQuota();
				if (!SPCommonKillSwitches.IsStorageTracesKillSwitchActivated())
				{
					ULS.SendTraceTag(23626132U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Subscription: {0}, DiskUsedMB: {1}", new object[]
					{
						this.Id.Id,
						quotaExcludingSDPFreeQuota.DiskUsed
					});
				}
				return quotaExcludingSDPFreeQuota.DiskUsed;
			}
		}

		// Token: 0x17004767 RID: 18279
		// (get) Token: 0x0600E9B7 RID: 59831 RVA: 0x005B6CF8 File Offset: 0x005B4EF8
		internal long TenantStorageMB
		{
			get
			{
				return 2147483647L;
			}
		}

		// Token: 0x17004768 RID: 18280
		// (get) Token: 0x0600E9B8 RID: 59832 RVA: 0x005B6D10 File Offset: 0x005B4F10
		internal long StoragePurchasedMB
		{
			get
			{
				return this.TenantStorageMB;
			}
		}

		// Token: 0x17004769 RID: 18281
		// (get) Token: 0x0600E9B9 RID: 59833 RVA: 0x005B6D18 File Offset: 0x005B4F18
		// (set) Token: 0x0600E9BA RID: 59834 RVA: 0x005B6DBC File Offset: 0x005B4FBC
		[Obsolete("Lock sites feature(ExpFeatureId.QuotaToUsageLock) is dead.")]
		internal bool LockedDueToUsageOverage
		{
			get
			{
				bool flag = false;
				string property;
				using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(this.Id.Id, this.m_UseTenantStoreCache))
				{
					property = sptenantStore.GetProperty("SubscriptionLockedDueToOverUsage");
				}
				bool flag2 = !string.IsNullOrEmpty(property);
				if (!flag2)
				{
					flag = false;
				}
				if (flag2 && !bool.TryParse(property, out flag))
				{
					ULS.SendTraceTag(6666136U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Verbose, "Failed to retreive lock property for subscription {0}. {1} was stored in the property bag instead of a bool", new object[]
					{
						this.Id.ToString(),
						property
					});
					flag = false;
				}
				return flag;
			}
			set
			{
				using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(this.Id.Id, this.m_UseTenantStoreCache))
				{
					sptenantStore.AddOrUpdateProperty("SubscriptionLockedDueToOverUsage", value.ToString());
				}
			}
		}

		// Token: 0x0600E9BB RID: 59835 RVA: 0x005B6E10 File Offset: 0x005B5010
		private long GetLongProperty(SPTenantStore store, string propertyName)
		{
			long num;
			if (!long.TryParse(store.GetProperty(propertyName), out num))
			{
				num = 0L;
			}
			return num;
		}

		// Token: 0x1700476A RID: 18282
		// (get) Token: 0x0600E9BC RID: 59836 RVA: 0x005B6E31 File Offset: 0x005B5031
		internal long FreeOneDriveQuotaMB
		{
			get
			{
				return 5242880L;
			}
		}

		// Token: 0x1700476B RID: 18283
		// (get) Token: 0x0600E9BD RID: 59837 RVA: 0x005B6E3C File Offset: 0x005B503C
		// (set) Token: 0x0600E9BE RID: 59838 RVA: 0x005B6E98 File Offset: 0x005B5098
		internal bool IsAutoStorageLimitEnabled
		{
			get
			{
				bool flag;
				using (SPTenantStore sptenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(this.Id.Id, this.m_UseTenantStoreCache))
				{
					if (sptenantStore == null)
					{
						this.LogMissingFunSite("get_IsAutoStorageLimitEnabled");
						flag = false;
					}
					else
					{
						flag = SPTenantAdmin.IsAutoStorageLimitEnabled(sptenantStore);
					}
				}
				return flag;
			}
			set
			{
				try
				{
					using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(this.Id.Id, this.m_UseTenantStoreCache))
					{
						if (!sptenantStore.IsNewTenant)
						{
							SPUserEngagement.WriteLog("QuotaChangeAutomaticStorageMode", new Dictionary<string, object> { { "enabled", value } });
						}
						sptenantStore.AddOrUpdateProperty("AutoQuotaEnabled", value.ToString());
					}
				}
				catch (FileNotFoundException)
				{
					this.LogMissingFunSite("set_IsAutoStorageLimitEnabled");
				}
			}
		}

		// Token: 0x0600E9BF RID: 59839 RVA: 0x005B6F30 File Offset: 0x005B5130
		private void LogMissingFunSite(string property)
		{
			if (!this.Id.Id.Equals(Guid.Empty))
			{
				ULS.SendTraceTag(6390542U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "Unable to locate fun site for subscription {0} when accessing property {1}.", new object[]
				{
					this.Id.ToString(),
					property
				});
			}
		}

		// Token: 0x1700476C RID: 18284
		// (get) Token: 0x0600E9C0 RID: 59840 RVA: 0x005B6F87 File Offset: 0x005B5187
		internal bool WasDeleted
		{
			get
			{
				return this.m_WasDeleted;
			}
		}

		// Token: 0x0600E9C1 RID: 59841 RVA: 0x005B6F90 File Offset: 0x005B5190
		public void Add(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			if (this.m_WasDeleted)
			{
				throw new InvalidOperationException(SPResource.GetString("UpdatingDeletedObject", new object[0]));
			}
			if (site.WebApplication.IsAdministrationWebApplication)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminWebApplicationSitesCannotBeAddedToSiteSubscriptions", new object[] { site.Url }));
			}
			string siteSubscriptionName = site.SiteSubscriptionName;
			bool flag = !string.IsNullOrEmpty(siteSubscriptionName);
			string text = null;
			SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
			if (flag && local != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(this.Id);
				text = settings.Name;
			}
			bool flag2 = !string.IsNullOrEmpty(text);
			if (flag && !flag2)
			{
				throw new SPException(SPResource.GetString("CannotAddSiteToSubscriptionNoSubscriptionName", new object[] { site.Url, "Set-SPAppSiteSubscriptionName" }));
			}
			site.SetSiteSubscription(this.m_Id);
			this.m_Farm.ConfigurationDatabase.SetSiteSubscription(site.ID, this.m_Id);
			if (flag && flag2 && string.Compare(siteSubscriptionName, text, StringComparison.OrdinalIgnoreCase) != 0)
			{
				site.EnsureAppSiteDomainPrefix(true);
			}
			SPSite.InvalidateCacheEntry(new Uri(site.Url), site.ID);
			ULS.SendTraceTag(896169571U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Added site '{0}' to '{1}'.", new object[]
			{
				site.ToString(),
				this.ToString()
			});
		}

		// Token: 0x0600E9C2 RID: 59842 RVA: 0x005B70F8 File Offset: 0x005B52F8
		public void Delete()
		{
			if (this.m_WasDeleted)
			{
				throw new InvalidOperationException(SPResource.GetString("UpdatingDeletedObject", new object[0]));
			}
			ULS.SendTraceTag(964125797U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Starting deletion of '{0}'.", new object[] { this.ToString() });
			foreach (Guid guid in SPSiteSubscriptionSiteCollection.GetSiteIDsInScope(this.m_Farm, this.m_Id))
			{
				using (SPSiteAdministration spsiteAdministration = new SPSiteAdministration(guid))
				{
					string url = spsiteAdministration.Url;
					spsiteAdministration.Delete();
					ULS.SendTraceTag(964125798U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Deleted site '{0}' during deletion of '{1}'.", new object[]
					{
						url,
						this.ToString()
					});
				}
			}
			ULS.SendTraceTag(896169572U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Successfully deleted all sites belonging to '{0}'.", new object[] { this.ToString() });
			ULS.SendTraceTag(7868816U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Calling SPServiceDataMap.ResetServiceData on '{0}'.", new object[] { this.ToString() });
			SPServiceDataMap.ResetDsnAndDeleteServiceData(this.m_Id);
			ULS.SendTraceTag(7868817U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Successfully called SPServiceDataMap.ResetServiceData on '{0}'.", new object[] { this.ToString() });
			try
			{
				SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
				if (local != null)
				{
					SPSiteSubscriptionPropertyCollection properties = local.GetProperties(this);
					properties.Delete();
					ULS.SendTraceTag(1634297140U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Successfully deleted property collection for '{0}'.", new object[] { this.ToString() });
					SPSiteSubscriptionPropertyCollection adminProperties = local.GetAdminProperties(this);
					adminProperties.Delete();
					ULS.SendTraceTag(1651341874U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Successfully deleted administrative property collection for '{0}'.", new object[] { this.ToString() });
					local.AssignFeaturePackToSiteSubscription(null, this);
					ULS.SendTraceTag(1634297141U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Successfully unmapped feature pack for '{0}'.", new object[] { this.ToString() });
					local.DeleteMetadata(this.Id);
					ULS.SendTraceTag(1413963U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Successfully deleted site subscription metadata for '{0}'.", new object[] { this.ToString() });
				}
				else
				{
					ULS.SendTraceTag(1634297142U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "No site subscription settings to delete for '{0}'.", new object[] { this.ToString() });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1634297143U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Failed to delete site subscription settings for '{0}'. Exception details: {1}", new object[]
				{
					this.ToString(),
					ex.ToString()
				});
			}
			this.m_WasDeleted = true;
			ULS.SendTraceTag(964125800U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Completed deletion of '{0}'.", new object[] { this.ToString() });
		}

		// Token: 0x0600E9C3 RID: 59843 RVA: 0x005B742C File Offset: 0x005B562C
		public SPSiteSubscriptionSiteCollection GetSites(SPWebApplication webApplication)
		{
			if (null == webApplication)
			{
				throw new ArgumentNullException("webApplication");
			}
			return new SPSiteSubscriptionSiteCollection(this, webApplication, this.m_Zone);
		}

		// Token: 0x0600E9C4 RID: 59844 RVA: 0x005B744F File Offset: 0x005B564F
		public SPSiteSubscriptionSiteCollection GetSites(SPContentDatabase contentDatabase)
		{
			if (null == contentDatabase)
			{
				throw new ArgumentNullException("contentDatabase");
			}
			return new SPSiteSubscriptionSiteCollection(this, contentDatabase, this.m_Zone);
		}

		// Token: 0x0600E9C5 RID: 59845 RVA: 0x005B7474 File Offset: 0x005B5674
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} Id={1}", new object[]
			{
				base.GetType().Name,
				this.Id
			});
		}

		// Token: 0x0600E9C6 RID: 59846 RVA: 0x005B74B0 File Offset: 0x005B56B0
		internal SPSiteSubscriptionQuotaUsage GetQuotaExcludingSDPFreeQuota()
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.QuotaToUsage))
			{
				this.m_quotaUsage = SPQuotaJobHelper.GetCachedDiskValues(this.Id.Id);
				if (!SPCommonKillSwitches.IsStorageTracesKillSwitchActivated())
				{
					ULS.SendTraceTag(23626133U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Subscription: {0}, QuotaToUsage enabled, DiskUsed: {1}, QuotaAllocated: {2}", new object[]
					{
						this.Id.Id,
						this.m_quotaUsage.DiskUsed,
						this.m_quotaUsage.QuotaAllocated
					});
				}
			}
			else
			{
				this.m_quotaUsage = SPQuotaJobHelper.GetSubscriptionQuota(this);
				if (!SPCommonKillSwitches.IsStorageTracesKillSwitchActivated())
				{
					ULS.SendTraceTag(23626134U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Subscription: {0}, QuotaToUsage not enabled, DiskUsed: {1}, QuotaAllocated: {2}", new object[]
					{
						this.Id.Id,
						this.m_quotaUsage.DiskUsed,
						this.m_quotaUsage.QuotaAllocated
					});
				}
			}
			return this.m_quotaUsage;
		}

		// Token: 0x0600E9C7 RID: 59847 RVA: 0x005B75C4 File Offset: 0x005B57C4
		internal void ValidateAsMigrationTarget(ServiceExtensionType serviceType)
		{
			ULS.SendTraceTag(5309531U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Validating site subscription with ID {0} as migration target for service type '{1}'", new object[] { this.Id, serviceType });
			if (this.WasDeleted)
			{
				throw new InvalidOperationException(SPResource.GetString("SiteSubscriptionCannotBeUsedForMigration", new object[] { this.Id, "WasDeleted" }));
			}
		}

		// Token: 0x0600E9C8 RID: 59848 RVA: 0x005B7648 File Offset: 0x005B5848
		internal List<SPContentDatabase> GetDiskUsedDatabases()
		{
			if (this.m_Farm == null)
			{
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			return (from dbId in this.m_Farm.ConfigurationDatabase.GetDiskUsedDatabases(null, null, new Guid?(this.m_Id))
				select this.m_Farm.GetObject(dbId) as SPContentDatabase).ToList<SPContentDatabase>();
		}

		// Token: 0x0600E9C9 RID: 59849 RVA: 0x005B76BC File Offset: 0x005B58BC
		internal void MarkComplianceTagForRemove(string ComplianceTag, out Dictionary<SPContentDatabase, string> failedDbs)
		{
			List<SPContentDatabase> diskUsedDatabases = this.GetDiskUsedDatabases();
			StringBuilder stringBuilder = new StringBuilder();
			failedDbs = new Dictionary<SPContentDatabase, string>();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteSubScription_MarkComplianceTagForRemove", TaggingUtilities.ReserveTag(18425750U), TaggingUtilities.ReserveTag(18425751U), TaggingUtilities.ReserveTag(18425752U), ComplianceTag, this.m_Id, null, null, SPLogType.Diagnostic, null))
			{
				foreach (SPContentDatabase spcontentDatabase in diskUsedDatabases)
				{
					try
					{
						this.MarkComplianceTagForRemoveOnDB(spcontentDatabase, ComplianceTag);
					}
					catch (SPException ex)
					{
						string message = ex.Message;
						stringBuilder.Append(message);
						failedDbs.Add(spcontentDatabase, message);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18425756U), message, null);
					}
				}
				if (stringBuilder.Length == 0)
				{
					spreliabilityMonitor.Success(null);
				}
			}
		}

		// Token: 0x0600E9CA RID: 59850 RVA: 0x005B77C0 File Offset: 0x005B59C0
		internal void MarkComplianceTagForRemoveOnDB(SPContentDatabase db, string ComplianceTag)
		{
			ULS.SendTraceTag(18425753U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "trying to mark ComplianceTag {0} For SubScription {1} to remove for db {2}", new object[] { ComplianceTag, this.m_Id, db.Name });
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_MarkComplianceTagForRemove(this.m_Id.ToByteArray(), ComplianceTag))
			{
				try
				{
					db.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue != 0)
					{
						string text = string.Concat(new string[]
						{
							"Failed mark tag ",
							ComplianceTag,
							" db ",
							db.Name,
							" Return Code ",
							spsqlCommand.ReturnValue.ToString(CultureInfo.InvariantCulture)
						});
						ULS.SendTraceTag(18425754U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
						throw new SPException(text);
					}
				}
				catch (SqlException ex)
				{
					string text = string.Concat(new string[]
					{
						"Failed mark tag ",
						ComplianceTag,
						" db ",
						db.Name,
						" Error ",
						ex.ToString()
					});
					ULS.SendTraceTag(18425755U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
					throw new SPException(text);
				}
			}
		}

		// Token: 0x0600E9CB RID: 59851 RVA: 0x005B7928 File Offset: 0x005B5B28
		internal void MarkComplianceTagForUpdate(string ComplianceTag, int ComplianceTagUpdateBits, out Dictionary<SPContentDatabase, string> failedDbs)
		{
			List<SPContentDatabase> diskUsedDatabases = this.GetDiskUsedDatabases();
			StringBuilder stringBuilder = new StringBuilder();
			failedDbs = new Dictionary<SPContentDatabase, string>();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteSubScription_MarkComplianceTagForRemove", TaggingUtilities.ReserveTag(25298244U), TaggingUtilities.ReserveTag(25298245U), TaggingUtilities.ReserveTag(25298246U), ComplianceTag, this.m_Id, null, null, SPLogType.Diagnostic, null))
			{
				foreach (SPContentDatabase spcontentDatabase in diskUsedDatabases)
				{
					try
					{
						this.MarkComplianceTagForUpdateOnDB(spcontentDatabase, ComplianceTag, ComplianceTagUpdateBits);
					}
					catch (SPException ex)
					{
						string message = ex.Message;
						stringBuilder.Append(message);
						failedDbs.Add(spcontentDatabase, message);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25298247U), message, null);
					}
				}
				if (stringBuilder.Length == 0)
				{
					spreliabilityMonitor.Success(null);
				}
			}
		}

		// Token: 0x0600E9CC RID: 59852 RVA: 0x005B7A2C File Offset: 0x005B5C2C
		internal void MarkComplianceTagForUpdateOnDB(SPContentDatabase db, string ComplianceTag, int ComplianceTagUpdateBits)
		{
			ULS.SendTraceTag(25298248U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "trying to mark ComplianceTag {0} For SubScription {1} to update for db {2}", new object[] { ComplianceTag, this.m_Id, db.Name });
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_MarkComplianceTagForUpdate(this.m_Id.ToByteArray(), ComplianceTag, new int?(ComplianceTagUpdateBits)))
			{
				try
				{
					db.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue != 0)
					{
						string text = string.Concat(new string[]
						{
							"Failed to mark tag ",
							ComplianceTag,
							" db ",
							db.Name,
							" Return Code ",
							spsqlCommand.ReturnValue.ToString(CultureInfo.InvariantCulture)
						});
						ULS.SendTraceTag(25298249U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
						throw new SPException(text);
					}
				}
				catch (SqlException ex)
				{
					string text = string.Concat(new string[]
					{
						"Failed to mark tag ",
						ComplianceTag,
						" db ",
						db.Name,
						" Error ",
						ex.ToString()
					});
					ULS.SendTraceTag(25298250U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
					throw new SPException(text);
				}
			}
		}

		// Token: 0x0600E9CD RID: 59853 RVA: 0x005B7B9C File Offset: 0x005B5D9C
		internal void RegisterEventReceiver(string erName, SPEventReceiverSynchronization erSynchronization, SPEventReceiverType erType, int erSequencenumber, string erAssembly, string erClass, IEnumerable<int> excludeRootWebTemplates, out Dictionary<SPContentDatabase, string> failedDbs)
		{
			if (this.m_Farm == null || !this.m_Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			List<SPContentDatabase> diskUsedDatabases = this.GetDiskUsedDatabases();
			failedDbs = new Dictionary<SPContentDatabase, string>();
			StringBuilder stringBuilder = new StringBuilder();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSiteSubScription_InsertEventReceiver", TaggingUtilities.ReserveTag(18482386U), TaggingUtilities.ReserveTag(18482387U), TaggingUtilities.ReserveTag(18482388U), erName, this.m_Id, null, null, SPLogType.Diagnostic, null))
			{
				foreach (SPContentDatabase spcontentDatabase in diskUsedDatabases)
				{
					try
					{
						this.RegisterEventReceiverOnDB(spcontentDatabase, erName, erSynchronization, erType, erSequencenumber, erAssembly, erClass, excludeRootWebTemplates);
					}
					catch (SPException ex)
					{
						string message = ex.Message;
						stringBuilder.Append(message);
						failedDbs.Add(spcontentDatabase, message);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18482389U), message, null);
					}
				}
				if (stringBuilder.Length > 0)
				{
					throw new SPException(stringBuilder.ToString());
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x0600E9CE RID: 59854 RVA: 0x005B7CEC File Offset: 0x005B5EEC
		internal void RegisterEventReceiverOnDB(SPContentDatabase db, string erName, SPEventReceiverSynchronization erSynchronization, SPEventReceiverType erType, int erSequencenumber, string erAssembly, string erClass, IEnumerable<int> excludeRootWebTemplates)
		{
			ULS.SendTraceTag(18482390U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "trying to register event receiver {0} For SubScription {1} to remove for db {2}", new object[] { erName, this.m_Id, db.Name });
			SPStoredProceduresContent.tvpArrayOfInts tvpArrayOfInts;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_InsertEventReceiverForSiteSubScriptions(this.m_Id.ToByteArray(), erName, new int?((int)erSynchronization), new int?((int)erType), new int?(erSequencenumber), erAssembly, erClass, out tvpArrayOfInts))
			{
				try
				{
					if (excludeRootWebTemplates != null)
					{
						foreach (int num in excludeRootWebTemplates)
						{
							tvpArrayOfInts.Add(new int?(num));
						}
					}
					db.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue != 0)
					{
						string text = string.Concat(new string[]
						{
							"Failed to register event receivers ",
							erName,
							" db ",
							db.Name,
							" Return Code ",
							spsqlCommand.ReturnValue.ToString(CultureInfo.InvariantCulture)
						});
						ULS.SendTraceTag(18482391U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
						throw new SPException(text);
					}
				}
				catch (SqlException ex)
				{
					string text = string.Concat(new string[]
					{
						"Failed to register event receivers  ",
						erName,
						" db ",
						db.Name,
						" Error ",
						ex.ToString()
					});
					ULS.SendTraceTag(18482392U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
					throw new SPException(text);
				}
			}
		}

		// Token: 0x040092CB RID: 37579
		private Guid m_Id;

		// Token: 0x040092CC RID: 37580
		private SPFarm m_Farm;

		// Token: 0x040092CD RID: 37581
		private SPUrlZone m_Zone;

		// Token: 0x040092CE RID: 37582
		private bool m_WasDeleted;

		// Token: 0x040092CF RID: 37583
		private bool m_UseTenantStoreCache = true;

		// Token: 0x040092D0 RID: 37584
		private SPSiteSubscriptionCollection m_subscriptions;

		// Token: 0x040092D1 RID: 37585
		private SPSiteSubscriptionQuotaUsage m_quotaUsage;

		// Token: 0x040092D2 RID: 37586
		private SPSiteSubscriptionSharingSettings m_sharingSettings;
	}
}
