using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteSubscriptionSettingsManager
{
	private SPSubscriptionSettingsServiceApplicationProxy m_applicationProxy;

	private bool m_UseTenantStoreInFarm;

	private bool m_UseTenantStoreForFeaturePacksInFarm;

	private bool m_BypassSubscriptionSettingsServiceOnWriteInFarm;

	private bool m_ShouldReadFromTenantStoreInFarm;

	private SPFarm m_farm;

	private bool m_UseTenantStoreCache;

	private bool m_IsReadOnlyModeDueToFallBack;

	private bool m_IsFundamentalSiteMissing;

	private int m_FreshnessDelayInMinutes = SPTenantStore.propertyCacheTTLInMin;

	private static readonly Guid CheckFunSiteBeforeSettingReadOnlyKillSwitch = new Guid("8534f220-53ed-4b78-8a91-5dfbf9a42516");

	private static readonly string CheckFunSiteBeforeSettingReadOnlyKillSwitchLastModifiedDate = "12/4/2017";

	private static readonly string CheckFunSiteBeforeSettingReadOnlyKillSwitchLabel = "SPSiteSubscriptionSettings_CheckFunSiteBeforeSettingReadOnlySiteKillSwitch";

	public static SPSiteSubscriptionSettingsManager Local
	{
		get
		{
			SPSiteSubscriptionSettingsManager result = null;
			SPSubscriptionSettingsServiceApplicationProxy local = SPSubscriptionSettingsServiceApplicationProxy.Local;
			if (null != local || SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
			{
				result = new SPSiteSubscriptionSettingsManager(local);
			}
			return result;
		}
	}

	public static SPSiteSubscriptionSettingsManager LocalOrThrow
	{
		get
		{
			SPSiteSubscriptionSettingsManager local = Local;
			if (local == null)
			{
				throw new InvalidOperationException(SPResource.GetString("SiteSubscriptionSettingsUnavailable"));
			}
			return local;
		}
	}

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
			ULS.SendTraceTag(36501191u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionSettingsManager - ShouldSkipProxy() is TRUE: Ignoring subs-settings proxy");
		}
		m_applicationProxy = applicationProxy;
		m_farm = SPFarm.LocalOrThrow;
		m_UseTenantStoreInFarm = false;
		m_UseTenantStoreForFeaturePacksInFarm = false;
		m_ShouldReadFromTenantStoreInFarm = false;
		try
		{
			if (SPTenantStore.UseTenantStoreForTenantMetadata)
			{
				m_UseTenantStoreInFarm = true;
				m_UseTenantStoreForFeaturePacksInFarm = SPTenantStore.UseTenantStoreForFeaturePacks;
				m_BypassSubscriptionSettingsServiceOnWriteInFarm = SPTenantStore.BypassSubscriptionSettingsServiceOnWrite;
				m_ShouldReadFromTenantStoreInFarm = SPTenantStore.ShouldReadFromTenantStore;
				ULS.SendTraceTag(4813825u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettingsManager: Flight is on for TenantStore. UseTenantStoreForFeaturePacks is '{0}'. BypassSubscriptionSettingsServiceOnWrite is '{1}'. ShouldReadFromTenantStore is '{2}'.", m_UseTenantStoreForFeaturePacksInFarm, m_BypassSubscriptionSettingsServiceOnWriteInFarm, m_ShouldReadFromTenantStoreInFarm);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4747292u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionSettingsManager: Error trying to determine value of UseTenantStoreForTenantMetadata, Exception: '{0}'. Reverting to SiteSubscriptionService...", ex.ToString());
			m_UseTenantStoreInFarm = false;
			m_UseTenantStoreForFeaturePacksInFarm = false;
			m_BypassSubscriptionSettingsServiceOnWriteInFarm = false;
			m_ShouldReadFromTenantStoreInFarm = false;
		}
	}

	internal SPSiteSubscriptionMetadata GetMetadata(SPSiteSubscriptionIdentifier subscriptionIdentifier)
	{
		if (null == subscriptionIdentifier)
		{
			throw new ArgumentNullException("subscriptionIdentifier");
		}
		EnsureCurrentUserIsFarmAdministrator();
		if (UseTenantStoreForTenant(subscriptionIdentifier.Id, ref m_IsReadOnlyModeDueToFallBack, ref m_IsFundamentalSiteMissing))
		{
			using (SPTenantStore sPTenantStore = SPTenantStore.LoadFromSiteSubscriptionId(subscriptionIdentifier.Id, useTenantStoreCache: false))
			{
				return SPSiteSubscriptionMetadata.CreateNewOrExistingWithTenantStore(subscriptionIdentifier.Id, sPTenantStore.GetProperty("SubscriptionName"), m_applicationProxy);
			}
		}
		SPSiteSubscriptionMetadata sPSiteSubscriptionMetadata = null;
		SPSubscriptionMetadata subscriptionMetadata = m_applicationProxy.GetSubscriptionMetadata(subscriptionIdentifier.Id, m_IsFundamentalSiteMissing);
		if (subscriptionMetadata != null)
		{
			return SPSiteSubscriptionMetadata.CreateExisting(subscriptionMetadata, m_applicationProxy);
		}
		return SPSiteSubscriptionMetadata.CreateNew(subscriptionIdentifier.Id, m_applicationProxy);
	}

	internal void DeleteMetadata(SPSiteSubscriptionIdentifier subscriptionIdentifier)
	{
		SPSiteSubscriptionMetadata metadata = GetMetadata(subscriptionIdentifier);
		metadata.Delete();
	}

	public SPSiteSubscriptionPropertyCollection GetProperties(SPSiteSubscription siteSubscription)
	{
		if (siteSubscription == null)
		{
			throw new ArgumentNullException("siteSubscription");
		}
		SPSiteSubscriptionPropertyCollection sPSiteSubscriptionPropertyCollection = null;
		if (UseTenantStoreForTenant(siteSubscription.Id, ref m_IsReadOnlyModeDueToFallBack, ref m_IsFundamentalSiteMissing))
		{
			return SPSiteSubscriptionPropertyCollection.CreateNewOrExistingWithTenantStore(m_applicationProxy, siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.Properties, m_UseTenantStoreCache, m_FreshnessDelayInMinutes);
		}
		SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = m_applicationProxy.GetSubscriptionPropertySet(siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.Properties, m_IsFundamentalSiteMissing);
		if (subscriptionPropertySet.Exists)
		{
			return SPSiteSubscriptionPropertyCollection.CreateExisting(m_applicationProxy, siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.Properties, subscriptionPropertySet.PropertySetId, subscriptionPropertySet.Version, subscriptionPropertySet.Xml);
		}
		return SPSiteSubscriptionPropertyCollection.CreateNew(m_applicationProxy, siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.Properties);
	}

	public SPSiteSubscriptionPropertyCollection GetAdminProperties(SPSiteSubscription siteSubscription)
	{
		if (siteSubscription == null)
		{
			throw new ArgumentNullException("siteSubscription");
		}
		EnsureCurrentUserIsFarmAdministrator();
		SPSiteSubscriptionPropertyCollection sPSiteSubscriptionPropertyCollection = null;
		if (UseTenantStoreForTenant(siteSubscription.Id, ref m_IsReadOnlyModeDueToFallBack, ref m_IsFundamentalSiteMissing))
		{
			return SPSiteSubscriptionPropertyCollection.CreateNewOrExistingWithTenantStore(m_applicationProxy, siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.AdminProperties, m_UseTenantStoreCache, m_FreshnessDelayInMinutes);
		}
		SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = m_applicationProxy.GetSubscriptionPropertySet(siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.AdminProperties, m_IsFundamentalSiteMissing);
		if (subscriptionPropertySet.Exists)
		{
			return SPSiteSubscriptionPropertyCollection.CreateExisting(m_applicationProxy, siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.AdminProperties, subscriptionPropertySet.PropertySetId, subscriptionPropertySet.Version, subscriptionPropertySet.Xml);
		}
		return SPSiteSubscriptionPropertyCollection.CreateNew(m_applicationProxy, siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.AdminProperties);
	}

	public SPSiteSubscriptionFeaturePack CreateFeaturePack()
	{
		EnsureCurrentUserIsFarmAdministrator();
		return SPSiteSubscriptionFeaturePack.CreateNew(m_applicationProxy);
	}

	public SPSiteSubscriptionFeaturePackCollection GetAllFeaturePacks()
	{
		EnsureCurrentUserIsFarmAdministrator();
		return new SPSiteSubscriptionFeaturePackCollection(m_applicationProxy);
	}

	public void CopyAllFeaturePacksToFarm()
	{
		EnsureCurrentUserIsFarmAdministrator();
		SPSiteSubscriptionFeaturePackCollection allFeaturePacks = GetAllFeaturePacks();
		allFeaturePacks.SaveToFarm();
	}

	public SPSiteSubscriptionFeaturePack GetFeaturePack(SPSiteSubscription siteSubscription)
	{
		if (siteSubscription == null)
		{
			throw new ArgumentNullException("siteSubscription");
		}
		EnsureCurrentUserIsFarmAdministrator();
		SPSiteSubscriptionFeaturePack sPSiteSubscriptionFeaturePack = null;
		if (m_UseTenantStoreInFarm && m_UseTenantStoreForFeaturePacksInFarm && UseTenantStoreForTenantMetadata(siteSubscription.Id.Id, ref m_IsReadOnlyModeDueToFallBack, ref m_IsFundamentalSiteMissing))
		{
			sPSiteSubscriptionFeaturePack = SPSiteSubscriptionFeaturePack.CreateExistingWithSiteSubscription(m_applicationProxy, siteSubscription.Id);
			if (sPSiteSubscriptionFeaturePack != null)
			{
				ULS.SendTraceTag(4747299u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettingsManager: GetFeaturePack: Feature pack with Id '{0}' is avalable for SiteSubscription Id '{1}'.", sPSiteSubscriptionFeaturePack.Id, siteSubscription.Id);
			}
			else
			{
				ULS.SendTraceTag(4747328u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionSettings: GetFeaturePackFeatureDefinitions: NO Feature pack avalable for SiteSubscription '{0}'!", siteSubscription.Id);
			}
		}
		else
		{
			SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = m_applicationProxy.GetSubscriptionPropertySet(siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack);
			if (subscriptionPropertySet.Exists)
			{
				sPSiteSubscriptionFeaturePack = SPSiteSubscriptionFeaturePack.CreateExisting(m_applicationProxy, subscriptionPropertySet.PropertySetId, subscriptionPropertySet.Version, subscriptionPropertySet.Xml);
			}
		}
		return sPSiteSubscriptionFeaturePack;
	}

	public void AssignFeaturePackToSiteSubscription(SPSiteSubscriptionFeaturePack featurePack, SPSiteSubscription siteSubscription)
	{
		if (siteSubscription == null)
		{
			throw new ArgumentNullException("siteSubscription");
		}
		EnsureCurrentUserIsFarmAdministrator();
		if (m_UseTenantStoreInFarm && m_UseTenantStoreForFeaturePacksInFarm && UseTenantStoreForTenantMetadata(siteSubscription.Id.Id, ref m_IsReadOnlyModeDueToFallBack, ref m_IsFundamentalSiteMissing))
		{
			if (featurePack != null)
			{
				featurePack.AssignFeaturePackToSiteSubscriptionInTenantStore(siteSubscription.Id.Id);
				if (!m_BypassSubscriptionSettingsServiceOnWriteInFarm)
				{
					m_applicationProxy.SetMapping(siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack, featurePack.Id);
				}
			}
			else
			{
				SPSiteSubscriptionFeaturePack.RemoveFeaturePackFromSiteSubscriptionInTenantStore(siteSubscription.Id.Id);
				if (!m_BypassSubscriptionSettingsServiceOnWriteInFarm)
				{
					m_applicationProxy.DeleteMapping(siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack);
				}
			}
		}
		else if (featurePack != null)
		{
			m_applicationProxy.SetMapping(siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack, featurePack.Id);
		}
		else
		{
			m_applicationProxy.DeleteMapping(siteSubscription.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack);
		}
	}

	public bool HasDataInSettingsDatabase(Guid subscriptionId)
	{
		if (m_applicationProxy == null)
		{
			throw new InvalidOperationException("CopySubscriptionSettingsToTenantStore: m_applicationProxy is null for subscriptionId '" + subscriptionId.ToString() + "'");
		}
		Guid[] array = new Guid[3]
		{
			SPSiteSubscriptionSettingsObjectType.AdminProperties,
			SPSiteSubscriptionSettingsObjectType.Properties,
			SPSiteSubscriptionSettingsObjectType.FeaturePack
		};
		Guid[] array2 = array;
		foreach (Guid typeId in array2)
		{
			SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = m_applicationProxy.GetSubscriptionPropertySet(subscriptionId, typeId);
			if (subscriptionPropertySet != null && subscriptionPropertySet.Exists)
			{
				return true;
			}
		}
		return false;
	}

	public void MigrateSubscriptionSettings(Guid subscriptionId, bool force = false)
	{
		EnsureCurrentUserIsFarmAdministrator();
		if (!SPTenantStore.UseTenantStoreForTenantMetadata)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "MigrateSubscriptionSettings: Migration must be in dual write mode."));
		}
		if (force || !IsSubscriptionSettingsInTenantStore(subscriptionId))
		{
			CopySubscriptionSettingsToTenantStore(subscriptionId);
			using SPTenantStore sPTenantStore = SPTenantStore.LoadFromSiteSubscriptionId(subscriptionId, useTenantStoreCache: false);
			SPServiceDataMap.SetServiceDataDsn(subscriptionId, ServiceExtensionType.SiteSubscription, sPTenantStore.Database);
		}
	}

	private void CopySubscriptionSettingsToTenantStore(Guid subscriptionId)
	{
		EnsureCurrentUserIsFarmAdministrator();
		if (m_applicationProxy == null)
		{
			throw new InvalidOperationException("CopySubscriptionSettingsToTenantStore: m_applicationProxy is null for subscriptionId '" + subscriptionId.ToString() + "'");
		}
		Guid[] array = new Guid[3]
		{
			SPSiteSubscriptionSettingsObjectType.AdminProperties,
			SPSiteSubscriptionSettingsObjectType.Properties,
			SPSiteSubscriptionSettingsObjectType.FeaturePack
		};
		using SPTenantStore sPTenantStore = SPTenantStore.LoadFromSiteSubscriptionId(subscriptionId);
		Guid[] array2 = array;
		foreach (Guid typeId in array2)
		{
			string propertyNameFromPropertySetIdTypeIdVersion = SPTenantStore.GetPropertyNameFromPropertySetIdTypeIdVersion(SPTenantStore.DefaultPropertySetId, typeId, SPTenantStore.DefaultVersion);
			SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = m_applicationProxy.GetSubscriptionPropertySet(subscriptionId, typeId, isDualWrite: true);
			string property = sPTenantStore.GetProperty(propertyNameFromPropertySetIdTypeIdVersion);
			ULS.SendTraceTag(4747293u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionPropertyCollection: CopySubscriptionSettingsToTenantStore: changing value of property '{0}' for Tenant '{1}' from '{2}' to '{3}'...", propertyNameFromPropertySetIdTypeIdVersion, subscriptionId, property ?? string.Empty, (subscriptionPropertySet == null || subscriptionPropertySet.Xml == null) ? string.Empty : subscriptionPropertySet.Xml);
			sPTenantStore.AddOrUpdateProperty(propertyNameFromPropertySetIdTypeIdVersion, (subscriptionPropertySet == null || subscriptionPropertySet.Xml == null) ? string.Empty : subscriptionPropertySet.Xml);
		}
		SPSubscriptionMetadata subscriptionMetadata = m_applicationProxy.GetSubscriptionMetadata(subscriptionId, isDualWrite: true);
		if (subscriptionMetadata != null)
		{
			ULS.SendTraceTag(6415065u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionPropertyCollection: CopySubscriptionSettingsToTenantStore: changing value of SubscriptionName for Tenant '{0}' to {1}.", subscriptionId, subscriptionMetadata.Name);
			sPTenantStore.AddOrUpdateProperty("SubscriptionName", subscriptionMetadata.Name);
		}
		else
		{
			ULS.SendTraceTag(6415066u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionPropertyCollection: CopySubscriptionSettingsToTenantStore: SubscriptionName does not exist for tenant {0}.", subscriptionId);
		}
	}

	private void EnsureCurrentUserIsFarmAdministrator()
	{
		if (!m_farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException();
		}
	}

	private bool UseTenantStoreForTenant(Guid siteSubscriptionId, ref bool isReadOnlyModeDueToFallBack, ref bool isFundamentalSiteMissing)
	{
		bool flag = m_UseTenantStoreInFarm && m_ShouldReadFromTenantStoreInFarm && UseTenantStoreForTenantMetadata(siteSubscriptionId, ref isReadOnlyModeDueToFallBack, ref isFundamentalSiteMissing);
		if (!isReadOnlyModeDueToFallBack)
		{
			ULS.SendTraceTag(6377888u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "UseTenantStoreForTenant for {0}: {1}", siteSubscriptionId, flag);
		}
		else
		{
			ULS.SendTraceTag(23992352u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UseTenantStoreForTenant with isReadOnlyModeDueToFallBack, for {0}: {1}", siteSubscriptionId, flag);
		}
		return flag;
	}

	public static bool IsSubscriptionSettingsInTenantStore(Guid siteSubscriptionId)
	{
		string[] propertiesToCheck = null;
		if (siteSubscriptionId == SPSiteMaster.SiteMasterSubscriptionId)
		{
			return false;
		}
		List<SPContentDatabase> serviceDataDsn = SPServiceDataMap.GetServiceDataDsn(siteSubscriptionId, ServiceExtensionType.SiteSubscription);
		if (serviceDataDsn == null || serviceDataDsn.Count == 0)
		{
			ULS.SendTraceTag(23992353u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "IsSubscriptionSettingsInTenantStore - returning false since we did not find valid DSN for siteSubscriptionId {0}", siteSubscriptionId);
			return false;
		}
		if (!SPTenantStore.Exists(siteSubscriptionId, propertiesToCheck))
		{
			ULS.SendTraceTag(23992354u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "IsSubscriptionSettingsInTenantStore - returning false since we did not find valid funsite for siteSubscriptionId {0}", siteSubscriptionId);
			return false;
		}
		return true;
	}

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
			ULS.SendTraceTag(4813826u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionManager::UseTenantStoreForTenantMetadata: trying to initilize TenantStore for SubscriptionId '{0}'...", siteSubscriptionId);
			flag = SPTenantStore.UseTenantStoreForTenantMetadata && IsSubscriptionSettingsInTenantStore(siteSubscriptionId);
			bypassSubscriptionSettingsServiceOnWrite = SPTenantStore.BypassSubscriptionSettingsServiceOnWrite;
			if (flag)
			{
				shouldReadFromTenantStore = SPTenantStore.ShouldReadFromTenantStore;
			}
			if (flag)
			{
				ULS.SendTraceTag(6377889u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionManager::UseTenantStoreForTenantMetadata for SiteSubscriptionId [{0}]: DualWrite [{1}] and ShouldReadFromTenantStore [{2}].", siteSubscriptionId, flag, shouldReadFromTenantStore);
			}
			else
			{
				if (SPTenantStore.UseTenantStoreForTenantMetadata)
				{
					string[] propertiesToCheck = null;
					if (!SPKillSwitch.IsActivated(CheckFunSiteBeforeSettingReadOnlyKillSwitch, CheckFunSiteBeforeSettingReadOnlyKillSwitchLastModifiedDate, CheckFunSiteBeforeSettingReadOnlyKillSwitchLabel) && SPTenantStore.Exists(siteSubscriptionId, propertiesToCheck))
					{
						isReadOnlyModeDueToFallBack = true;
					}
					else
					{
						isFundamentalSiteMissing = true;
					}
				}
				ULS.SendTraceTag(23992355u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionManager::UseTenantStoreForTenantMetadata for SiteSubscriptionId [{0}]: DualWrite [{1}] and ShouldReadFromTenantStore [{2}].", siteSubscriptionId, flag, shouldReadFromTenantStore);
			}
			ULS.SendTraceTag(4813827u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionManager::UseTenantStoreForTenantMetadata: TenantStore flighting enabled for SubscriptionId '{0}'. BypassSubscriptionSettingsServiceOnWrite is '{1}'.", siteSubscriptionId, bypassSubscriptionSettingsServiceOnWrite);
		}
		catch (Exception ex)
		{
			if (flag)
			{
				if (SPTenantStore.UseTenantStoreForTenantMetadata)
				{
					isReadOnlyModeDueToFallBack = true;
				}
				ULS.SendTraceTag(4813828u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSubscriptionManager::UseTenantStoreForTenantMetadata: Error checking flight or creating TenantStore for SubscriptionId '{0}', Exception: '{1}'", siteSubscriptionId, ex.ToString());
			}
			ULS.SendTraceTag(4813829u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionManager::UseTenantStoreForTenantMetadata: Error checking flight for TenantStore for SubscriptionId '{0}', Exception: '{1}'. Reverting to SiteSubscriptionService...", siteSubscriptionId, ex.ToString());
			flag = false;
		}
		if (!flag)
		{
			shouldReadFromTenantStore = false;
			bypassSubscriptionSettingsServiceOnWrite = false;
		}
		return flag;
	}

	internal static bool UseTenantStoreForTenantMetadata(Guid siteSubscriptionId, ref bool isReadOnlyModeDueToFallBack, ref bool isFundamentalSiteMissing)
	{
		bool bypassSubscriptionSettingsServiceOnWrite = false;
		bool shouldReadFromTenantStore = false;
		return UseTenantStoreForTenantMetadata(siteSubscriptionId, ref bypassSubscriptionSettingsServiceOnWrite, ref shouldReadFromTenantStore, ref isReadOnlyModeDueToFallBack, ref isFundamentalSiteMissing);
	}
}
