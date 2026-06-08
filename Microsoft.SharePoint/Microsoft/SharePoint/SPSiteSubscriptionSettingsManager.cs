using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F0F RID: 7951
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteSubscriptionSettingsManager
	{
		// Token: 0x17005F3A RID: 24378
		// (get) Token: 0x06013B7E RID: 80766 RVA: 0x007A62CC File Offset: 0x007A44CC
		public static SPSiteSubscriptionSettingsManager Local
		{
			get
			{
				SPSiteSubscriptionSettingsManager spsiteSubscriptionSettingsManager = null;
				SPSubscriptionSettingsServiceApplicationProxy local = SPSubscriptionSettingsServiceApplicationProxy.Local;
				if (null != local || SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
				{
					spsiteSubscriptionSettingsManager = new SPSiteSubscriptionSettingsManager(local);
				}
				return spsiteSubscriptionSettingsManager;
			}
		}

		// Token: 0x17005F3B RID: 24379
		// (get) Token: 0x06013B7F RID: 80767 RVA: 0x007A6300 File Offset: 0x007A4500
		public static SPSiteSubscriptionSettingsManager LocalOrThrow
		{
			get
			{
				SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
				if (local == null)
				{
					throw new InvalidOperationException(SPResource.GetString("SiteSubscriptionSettingsUnavailable", new object[0]));
				}
				return local;
			}
		}

		// Token: 0x06013B80 RID: 80768 RVA: 0x007A6330 File Offset: 0x007A4530
		private SPSiteSubscriptionSettingsManager(SPSubscriptionSettingsServiceApplicationProxy applicationProxy)
		{
			if (!SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
			{
				if (null == applicationProxy)
				{
					throw new ArgumentNullException("applicationProxy");
				}
			}
			else
			{
				ULS.SendTraceTag(36501191U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionSettingsManager - ShouldSkipProxy() is TRUE: Ignoring subs-settings proxy");
			}
			this.m_applicationProxy = applicationProxy;
			this.m_farm = SPFarm.LocalOrThrow;
			this.m_UseTenantStoreInFarm = false;
			this.m_UseTenantStoreForFeaturePacksInFarm = false;
			this.m_ShouldReadFromTenantStoreInFarm = false;
			try
			{
				if (SPTenantStore.UseTenantStoreForTenantMetadata)
				{
					this.m_UseTenantStoreInFarm = true;
					this.m_UseTenantStoreForFeaturePacksInFarm = SPTenantStore.UseTenantStoreForFeaturePacks;
					this.m_BypassSubscriptionSettingsServiceOnWriteInFarm = SPTenantStore.BypassSubscriptionSettingsServiceOnWrite;
					this.m_ShouldReadFromTenantStoreInFarm = SPTenantStore.ShouldReadFromTenantStore;
					ULS.SendTraceTag(4813825U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettingsManager: Flight is on for TenantStore. UseTenantStoreForFeaturePacks is '{0}'. BypassSubscriptionSettingsServiceOnWrite is '{1}'. ShouldReadFromTenantStore is '{2}'.", new object[] { this.m_UseTenantStoreForFeaturePacksInFarm, this.m_BypassSubscriptionSettingsServiceOnWriteInFarm, this.m_ShouldReadFromTenantStoreInFarm });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4747292U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionSettingsManager: Error trying to determine value of UseTenantStoreForTenantMetadata, Exception: '{0}'. Reverting to SiteSubscriptionService...", new object[] { ex.ToString() });
				this.m_UseTenantStoreInFarm = false;
				this.m_UseTenantStoreForFeaturePacksInFarm = false;
				this.m_BypassSubscriptionSettingsServiceOnWriteInFarm = false;
				this.m_ShouldReadFromTenantStoreInFarm = false;
			}
		}

		// Token: 0x06013B81 RID: 80769 RVA: 0x007A647C File Offset: 0x007A467C
		internal SPSiteSubscriptionMetadata GetMetadata(SPSiteSubscriptionIdentifier subscriptionIdentifier)
		{
			if (null == subscriptionIdentifier)
			{
				throw new ArgumentNullException("subscriptionIdentifier");
			}
			this.EnsureCurrentUserIsFarmAdministrator();
			if (this.UseTenantStoreForTenant(subscriptionIdentifier.Id, ref this.m_IsReadOnlyModeDueToFallBack, ref this.m_IsFundamentalSiteMissing))
			{
				using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(subscriptionIdentifier.Id, false))
				{
					return SPSiteSubscriptionMetadata.CreateNewOrExistingWithTenantStore(subscriptionIdentifier.Id, sptenantStore.GetProperty("SubscriptionName"), this.m_applicationProxy);
				}
			}
			SPSubscriptionMetadata subscriptionMetadata = this.m_applicationProxy.GetSubscriptionMetadata(subscriptionIdentifier.Id, this.m_IsFundamentalSiteMissing);
			SPSiteSubscriptionMetadata spsiteSubscriptionMetadata;
			if (subscriptionMetadata != null)
			{
				spsiteSubscriptionMetadata = SPSiteSubscriptionMetadata.CreateExisting(subscriptionMetadata, this.m_applicationProxy);
			}
			else
			{
				spsiteSubscriptionMetadata = SPSiteSubscriptionMetadata.CreateNew(subscriptionIdentifier.Id, this.m_applicationProxy);
			}
			return spsiteSubscriptionMetadata;
		}

		// Token: 0x06013B82 RID: 80770 RVA: 0x007A6544 File Offset: 0x007A4744
		internal void DeleteMetadata(SPSiteSubscriptionIdentifier subscriptionIdentifier)
		{
			SPSiteSubscriptionMetadata metadata = this.GetMetadata(subscriptionIdentifier);
			metadata.Delete();
		}

		// Token: 0x06013B83 RID: 80771 RVA: 0x007A6560 File Offset: 0x007A4760
		public SPSiteSubscriptionPropertyCollection GetProperties(SPSiteSubscription siteSubscription)
		{
			if (siteSubscription == null)
			{
				throw new ArgumentNullException("siteSubscription");
			}
			SPSiteSubscriptionPropertyCollection spsiteSubscriptionPropertyCollection;
			if (this.UseTenantStoreForTenant(siteSubscription.Id, ref this.m_IsReadOnlyModeDueToFallBack, ref this.m_IsFundamentalSiteMissing))
			{
				spsiteSubscriptionPropertyCollection = SPSiteSubscriptionPropertyCollection.CreateNewOrExistingWithTenantStore(this.m_applicationProxy, siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.Properties, this.m_UseTenantStoreCache, this.m_FreshnessDelayInMinutes);
			}
			else
			{
				SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = this.m_applicationProxy.GetSubscriptionPropertySet(siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.Properties, this.m_IsFundamentalSiteMissing);
				if (subscriptionPropertySet.Exists)
				{
					spsiteSubscriptionPropertyCollection = SPSiteSubscriptionPropertyCollection.CreateExisting(this.m_applicationProxy, siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.Properties, subscriptionPropertySet.PropertySetId, subscriptionPropertySet.Version, subscriptionPropertySet.Xml);
				}
				else
				{
					spsiteSubscriptionPropertyCollection = SPSiteSubscriptionPropertyCollection.CreateNew(this.m_applicationProxy, siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.Properties);
				}
			}
			return spsiteSubscriptionPropertyCollection;
		}

		// Token: 0x06013B84 RID: 80772 RVA: 0x007A6640 File Offset: 0x007A4840
		public SPSiteSubscriptionPropertyCollection GetAdminProperties(SPSiteSubscription siteSubscription)
		{
			if (siteSubscription == null)
			{
				throw new ArgumentNullException("siteSubscription");
			}
			this.EnsureCurrentUserIsFarmAdministrator();
			SPSiteSubscriptionPropertyCollection spsiteSubscriptionPropertyCollection;
			if (this.UseTenantStoreForTenant(siteSubscription.Id, ref this.m_IsReadOnlyModeDueToFallBack, ref this.m_IsFundamentalSiteMissing))
			{
				spsiteSubscriptionPropertyCollection = SPSiteSubscriptionPropertyCollection.CreateNewOrExistingWithTenantStore(this.m_applicationProxy, siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.AdminProperties, this.m_UseTenantStoreCache, this.m_FreshnessDelayInMinutes);
			}
			else
			{
				SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = this.m_applicationProxy.GetSubscriptionPropertySet(siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.AdminProperties, this.m_IsFundamentalSiteMissing);
				if (subscriptionPropertySet.Exists)
				{
					spsiteSubscriptionPropertyCollection = SPSiteSubscriptionPropertyCollection.CreateExisting(this.m_applicationProxy, siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.AdminProperties, subscriptionPropertySet.PropertySetId, subscriptionPropertySet.Version, subscriptionPropertySet.Xml);
				}
				else
				{
					spsiteSubscriptionPropertyCollection = SPSiteSubscriptionPropertyCollection.CreateNew(this.m_applicationProxy, siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.AdminProperties);
				}
			}
			return spsiteSubscriptionPropertyCollection;
		}

		// Token: 0x06013B85 RID: 80773 RVA: 0x007A6723 File Offset: 0x007A4923
		public SPSiteSubscriptionFeaturePack CreateFeaturePack()
		{
			this.EnsureCurrentUserIsFarmAdministrator();
			return SPSiteSubscriptionFeaturePack.CreateNew(this.m_applicationProxy);
		}

		// Token: 0x06013B86 RID: 80774 RVA: 0x007A6736 File Offset: 0x007A4936
		public SPSiteSubscriptionFeaturePackCollection GetAllFeaturePacks()
		{
			this.EnsureCurrentUserIsFarmAdministrator();
			return new SPSiteSubscriptionFeaturePackCollection(this.m_applicationProxy);
		}

		// Token: 0x06013B87 RID: 80775 RVA: 0x007A674C File Offset: 0x007A494C
		public void CopyAllFeaturePacksToFarm()
		{
			this.EnsureCurrentUserIsFarmAdministrator();
			SPSiteSubscriptionFeaturePackCollection allFeaturePacks = this.GetAllFeaturePacks();
			allFeaturePacks.SaveToFarm();
		}

		// Token: 0x06013B88 RID: 80776 RVA: 0x007A676C File Offset: 0x007A496C
		public SPSiteSubscriptionFeaturePack GetFeaturePack(SPSiteSubscription siteSubscription)
		{
			if (siteSubscription == null)
			{
				throw new ArgumentNullException("siteSubscription");
			}
			this.EnsureCurrentUserIsFarmAdministrator();
			SPSiteSubscriptionFeaturePack spsiteSubscriptionFeaturePack = null;
			if (this.m_UseTenantStoreInFarm && this.m_UseTenantStoreForFeaturePacksInFarm && SPSiteSubscriptionSettingsManager.UseTenantStoreForTenantMetadata(siteSubscription.Id.Id, ref this.m_IsReadOnlyModeDueToFallBack, ref this.m_IsFundamentalSiteMissing))
			{
				spsiteSubscriptionFeaturePack = SPSiteSubscriptionFeaturePack.CreateExistingWithSiteSubscription(this.m_applicationProxy, siteSubscription.Id);
				if (spsiteSubscriptionFeaturePack != null)
				{
					ULS.SendTraceTag(4747299U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettingsManager: GetFeaturePack: Feature pack with Id '{0}' is avalable for SiteSubscription Id '{1}'.", new object[] { spsiteSubscriptionFeaturePack.Id, siteSubscription.Id });
				}
				else
				{
					ULS.SendTraceTag(4747328U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionSettings: GetFeaturePackFeatureDefinitions: NO Feature pack avalable for SiteSubscription '{0}'!", new object[] { siteSubscription.Id });
				}
			}
			else
			{
				SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = this.m_applicationProxy.GetSubscriptionPropertySet(siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack, false);
				if (subscriptionPropertySet.Exists)
				{
					spsiteSubscriptionFeaturePack = SPSiteSubscriptionFeaturePack.CreateExisting(this.m_applicationProxy, subscriptionPropertySet.PropertySetId, subscriptionPropertySet.Version, subscriptionPropertySet.Xml);
				}
			}
			return spsiteSubscriptionFeaturePack;
		}

		// Token: 0x06013B89 RID: 80777 RVA: 0x007A6884 File Offset: 0x007A4A84
		public void AssignFeaturePackToSiteSubscription(SPSiteSubscriptionFeaturePack featurePack, SPSiteSubscription siteSubscription)
		{
			if (siteSubscription == null)
			{
				throw new ArgumentNullException("siteSubscription");
			}
			this.EnsureCurrentUserIsFarmAdministrator();
			if (this.m_UseTenantStoreInFarm && this.m_UseTenantStoreForFeaturePacksInFarm && SPSiteSubscriptionSettingsManager.UseTenantStoreForTenantMetadata(siteSubscription.Id.Id, ref this.m_IsReadOnlyModeDueToFallBack, ref this.m_IsFundamentalSiteMissing))
			{
				if (featurePack != null)
				{
					featurePack.AssignFeaturePackToSiteSubscriptionInTenantStore(siteSubscription.Id.Id);
					if (!this.m_BypassSubscriptionSettingsServiceOnWriteInFarm)
					{
						this.m_applicationProxy.SetMapping(siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack, featurePack.Id);
						return;
					}
				}
				else
				{
					SPSiteSubscriptionFeaturePack.RemoveFeaturePackFromSiteSubscriptionInTenantStore(siteSubscription.Id.Id);
					if (!this.m_BypassSubscriptionSettingsServiceOnWriteInFarm)
					{
						this.m_applicationProxy.DeleteMapping(siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack);
						return;
					}
				}
			}
			else
			{
				if (featurePack != null)
				{
					this.m_applicationProxy.SetMapping(siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack, featurePack.Id);
					return;
				}
				this.m_applicationProxy.DeleteMapping(siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack);
			}
		}

		// Token: 0x06013B8A RID: 80778 RVA: 0x007A6990 File Offset: 0x007A4B90
		public bool HasDataInSettingsDatabase(Guid subscriptionId)
		{
			if (this.m_applicationProxy == null)
			{
				throw new InvalidOperationException("CopySubscriptionSettingsToTenantStore: m_applicationProxy is null for subscriptionId '" + subscriptionId.ToString() + "'");
			}
			Guid[] array = new Guid[]
			{
				SPSiteSubscriptionSettingsObjectType.AdminProperties,
				SPSiteSubscriptionSettingsObjectType.Properties,
				SPSiteSubscriptionSettingsObjectType.FeaturePack
			};
			foreach (Guid guid in array)
			{
				SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = this.m_applicationProxy.GetSubscriptionPropertySet(subscriptionId, guid, false);
				if (subscriptionPropertySet != null && subscriptionPropertySet.Exists)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06013B8B RID: 80779 RVA: 0x007A6A54 File Offset: 0x007A4C54
		public void MigrateSubscriptionSettings(Guid subscriptionId, bool force = false)
		{
			this.EnsureCurrentUserIsFarmAdministrator();
			if (!SPTenantStore.UseTenantStoreForTenantMetadata)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "MigrateSubscriptionSettings: Migration must be in dual write mode.", new object[0]));
			}
			if (force || !SPSiteSubscriptionSettingsManager.IsSubscriptionSettingsInTenantStore(subscriptionId))
			{
				this.CopySubscriptionSettingsToTenantStore(subscriptionId);
				using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(subscriptionId, false))
				{
					SPServiceDataMap.SetServiceDataDsn(subscriptionId, ServiceExtensionType.SiteSubscription, sptenantStore.Database);
				}
			}
		}

		// Token: 0x06013B8C RID: 80780 RVA: 0x007A6ACC File Offset: 0x007A4CCC
		private void CopySubscriptionSettingsToTenantStore(Guid subscriptionId)
		{
			this.EnsureCurrentUserIsFarmAdministrator();
			if (this.m_applicationProxy == null)
			{
				throw new InvalidOperationException("CopySubscriptionSettingsToTenantStore: m_applicationProxy is null for subscriptionId '" + subscriptionId.ToString() + "'");
			}
			Guid[] array = new Guid[]
			{
				SPSiteSubscriptionSettingsObjectType.AdminProperties,
				SPSiteSubscriptionSettingsObjectType.Properties,
				SPSiteSubscriptionSettingsObjectType.FeaturePack
			};
			using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(subscriptionId))
			{
				foreach (Guid guid in array)
				{
					string propertyNameFromPropertySetIdTypeIdVersion = SPTenantStore.GetPropertyNameFromPropertySetIdTypeIdVersion(SPTenantStore.DefaultPropertySetId, guid, SPTenantStore.DefaultVersion);
					SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = this.m_applicationProxy.GetSubscriptionPropertySet(subscriptionId, guid, true);
					string property = sptenantStore.GetProperty(propertyNameFromPropertySetIdTypeIdVersion);
					ULS.SendTraceTag(4747293U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionPropertyCollection: CopySubscriptionSettingsToTenantStore: changing value of property '{0}' for Tenant '{1}' from '{2}' to '{3}'...", new object[]
					{
						propertyNameFromPropertySetIdTypeIdVersion,
						subscriptionId,
						property ?? string.Empty,
						(subscriptionPropertySet == null || subscriptionPropertySet.Xml == null) ? string.Empty : subscriptionPropertySet.Xml
					});
					sptenantStore.AddOrUpdateProperty(propertyNameFromPropertySetIdTypeIdVersion, (subscriptionPropertySet == null || subscriptionPropertySet.Xml == null) ? string.Empty : subscriptionPropertySet.Xml);
				}
				SPSubscriptionMetadata subscriptionMetadata = this.m_applicationProxy.GetSubscriptionMetadata(subscriptionId, true);
				if (subscriptionMetadata != null)
				{
					ULS.SendTraceTag(6415065U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionPropertyCollection: CopySubscriptionSettingsToTenantStore: changing value of SubscriptionName for Tenant '{0}' to {1}.", new object[] { subscriptionId, subscriptionMetadata.Name });
					sptenantStore.AddOrUpdateProperty("SubscriptionName", subscriptionMetadata.Name);
				}
				else
				{
					ULS.SendTraceTag(6415066U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionPropertyCollection: CopySubscriptionSettingsToTenantStore: SubscriptionName does not exist for tenant {0}.", new object[] { subscriptionId });
				}
			}
		}

		// Token: 0x06013B8D RID: 80781 RVA: 0x007A6CDC File Offset: 0x007A4EDC
		private void EnsureCurrentUserIsFarmAdministrator()
		{
			if (!this.m_farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException();
			}
		}

		// Token: 0x06013B8E RID: 80782 RVA: 0x007A6CF4 File Offset: 0x007A4EF4
		private bool UseTenantStoreForTenant(Guid siteSubscriptionId, ref bool isReadOnlyModeDueToFallBack, ref bool isFundamentalSiteMissing)
		{
			bool flag = this.m_UseTenantStoreInFarm && this.m_ShouldReadFromTenantStoreInFarm && SPSiteSubscriptionSettingsManager.UseTenantStoreForTenantMetadata(siteSubscriptionId, ref isReadOnlyModeDueToFallBack, ref isFundamentalSiteMissing);
			if (!isReadOnlyModeDueToFallBack)
			{
				ULS.SendTraceTag(6377888U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "UseTenantStoreForTenant for {0}: {1}", new object[] { siteSubscriptionId, flag });
			}
			else
			{
				ULS.SendTraceTag(23992352U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UseTenantStoreForTenant with isReadOnlyModeDueToFallBack, for {0}: {1}", new object[] { siteSubscriptionId, flag });
			}
			return flag;
		}

		// Token: 0x06013B8F RID: 80783 RVA: 0x007A6D84 File Offset: 0x007A4F84
		public static bool IsSubscriptionSettingsInTenantStore(Guid siteSubscriptionId)
		{
			string[] array = null;
			if (siteSubscriptionId == SPSiteMaster.SiteMasterSubscriptionId)
			{
				return false;
			}
			List<SPContentDatabase> serviceDataDsn = SPServiceDataMap.GetServiceDataDsn(siteSubscriptionId, ServiceExtensionType.SiteSubscription, ServiceExtensionOption.QueryExisting);
			if (serviceDataDsn == null || serviceDataDsn.Count == 0)
			{
				ULS.SendTraceTag(23992353U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "IsSubscriptionSettingsInTenantStore - returning false since we did not find valid DSN for siteSubscriptionId {0}", new object[] { siteSubscriptionId });
				return false;
			}
			if (!SPTenantStore.Exists(siteSubscriptionId, array))
			{
				ULS.SendTraceTag(23992354U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "IsSubscriptionSettingsInTenantStore - returning false since we did not find valid funsite for siteSubscriptionId {0}", new object[] { siteSubscriptionId });
				return false;
			}
			return true;
		}

		// Token: 0x06013B90 RID: 80784 RVA: 0x007A6E14 File Offset: 0x007A5014
		internal static bool UseTenantStoreForTenantMetadata(Guid siteSubscriptionId, ref bool bypassSubscriptionSettingsServiceOnWrite, ref bool shouldReadFromTenantStore, ref bool isReadOnlyModeDueToFallBack, ref bool isFundamentalSiteMissing)
		{
			isReadOnlyModeDueToFallBack = false;
			isFundamentalSiteMissing = false;
			if (siteSubscriptionId == Guid.Empty || siteSubscriptionId == SPSiteMaster.SiteMasterSubscriptionId)
			{
				bypassSubscriptionSettingsServiceOnWrite = false;
				shouldReadFromTenantStore = false;
				return false;
			}
			bool flag = false;
			try
			{
				ULS.SendTraceTag(4813826U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionManager::UseTenantStoreForTenantMetadata: trying to initilize TenantStore for SubscriptionId '{0}'...", new object[] { siteSubscriptionId });
				flag = SPTenantStore.UseTenantStoreForTenantMetadata && SPSiteSubscriptionSettingsManager.IsSubscriptionSettingsInTenantStore(siteSubscriptionId);
				bypassSubscriptionSettingsServiceOnWrite = SPTenantStore.BypassSubscriptionSettingsServiceOnWrite;
				if (flag)
				{
					shouldReadFromTenantStore = SPTenantStore.ShouldReadFromTenantStore;
				}
				if (flag)
				{
					ULS.SendTraceTag(6377889U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionManager::UseTenantStoreForTenantMetadata for SiteSubscriptionId [{0}]: DualWrite [{1}] and ShouldReadFromTenantStore [{2}].", new object[] { siteSubscriptionId, flag, shouldReadFromTenantStore });
				}
				else
				{
					if (SPTenantStore.UseTenantStoreForTenantMetadata)
					{
						string[] array = null;
						if (!SPKillSwitch.IsActivated(SPSiteSubscriptionSettingsManager.CheckFunSiteBeforeSettingReadOnlyKillSwitch, SPSiteSubscriptionSettingsManager.CheckFunSiteBeforeSettingReadOnlyKillSwitchLastModifiedDate, SPSiteSubscriptionSettingsManager.CheckFunSiteBeforeSettingReadOnlyKillSwitchLabel) && SPTenantStore.Exists(siteSubscriptionId, array))
						{
							isReadOnlyModeDueToFallBack = true;
						}
						else
						{
							isFundamentalSiteMissing = true;
						}
					}
					ULS.SendTraceTag(23992355U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionManager::UseTenantStoreForTenantMetadata for SiteSubscriptionId [{0}]: DualWrite [{1}] and ShouldReadFromTenantStore [{2}].", new object[] { siteSubscriptionId, flag, shouldReadFromTenantStore });
				}
				ULS.SendTraceTag(4813827U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionManager::UseTenantStoreForTenantMetadata: TenantStore flighting enabled for SubscriptionId '{0}'. BypassSubscriptionSettingsServiceOnWrite is '{1}'.", new object[] { siteSubscriptionId, bypassSubscriptionSettingsServiceOnWrite });
			}
			catch (Exception ex)
			{
				if (flag)
				{
					if (SPTenantStore.UseTenantStoreForTenantMetadata)
					{
						isReadOnlyModeDueToFallBack = true;
					}
					ULS.SendTraceTag(4813828U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSubscriptionManager::UseTenantStoreForTenantMetadata: Error checking flight or creating TenantStore for SubscriptionId '{0}', Exception: '{1}'", new object[]
					{
						siteSubscriptionId,
						ex.ToString()
					});
				}
				ULS.SendTraceTag(4813829U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionManager::UseTenantStoreForTenantMetadata: Error checking flight for TenantStore for SubscriptionId '{0}', Exception: '{1}'. Reverting to SiteSubscriptionService...", new object[]
				{
					siteSubscriptionId,
					ex.ToString()
				});
				flag = false;
			}
			if (!flag)
			{
				shouldReadFromTenantStore = false;
				bypassSubscriptionSettingsServiceOnWrite = false;
			}
			return flag;
		}

		// Token: 0x06013B91 RID: 80785 RVA: 0x007A7020 File Offset: 0x007A5220
		internal static bool UseTenantStoreForTenantMetadata(Guid siteSubscriptionId, ref bool isReadOnlyModeDueToFallBack, ref bool isFundamentalSiteMissing)
		{
			bool flag = false;
			bool flag2 = false;
			return SPSiteSubscriptionSettingsManager.UseTenantStoreForTenantMetadata(siteSubscriptionId, ref flag, ref flag2, ref isReadOnlyModeDueToFallBack, ref isFundamentalSiteMissing);
		}

		// Token: 0x0400CEBD RID: 52925
		private SPSubscriptionSettingsServiceApplicationProxy m_applicationProxy;

		// Token: 0x0400CEBE RID: 52926
		private bool m_UseTenantStoreInFarm;

		// Token: 0x0400CEBF RID: 52927
		private bool m_UseTenantStoreForFeaturePacksInFarm;

		// Token: 0x0400CEC0 RID: 52928
		private bool m_BypassSubscriptionSettingsServiceOnWriteInFarm;

		// Token: 0x0400CEC1 RID: 52929
		private bool m_ShouldReadFromTenantStoreInFarm;

		// Token: 0x0400CEC2 RID: 52930
		private SPFarm m_farm;

		// Token: 0x0400CEC3 RID: 52931
		private bool m_UseTenantStoreCache;

		// Token: 0x0400CEC4 RID: 52932
		private bool m_IsReadOnlyModeDueToFallBack;

		// Token: 0x0400CEC5 RID: 52933
		private bool m_IsFundamentalSiteMissing;

		// Token: 0x0400CEC6 RID: 52934
		private int m_FreshnessDelayInMinutes = SPTenantStore.propertyCacheTTLInMin;

		// Token: 0x0400CEC7 RID: 52935
		private static readonly Guid CheckFunSiteBeforeSettingReadOnlyKillSwitch = new Guid("8534f220-53ed-4b78-8a91-5dfbf9a42516");

		// Token: 0x0400CEC8 RID: 52936
		private static readonly string CheckFunSiteBeforeSettingReadOnlyKillSwitchLastModifiedDate = "12/4/2017";

		// Token: 0x0400CEC9 RID: 52937
		private static readonly string CheckFunSiteBeforeSettingReadOnlyKillSwitchLabel = "SPSiteSubscriptionSettings_CheckFunSiteBeforeSettingReadOnlySiteKillSwitch";
	}
}
