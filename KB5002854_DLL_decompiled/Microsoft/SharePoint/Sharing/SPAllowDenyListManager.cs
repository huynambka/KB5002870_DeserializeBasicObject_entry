using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

internal class SPAllowDenyListManager
{
	private const string DomainRestrictionModeProp = "DomainRestrictionModeProp";

	private const string CacheName = "AllowDenyListManagerCache";

	private const int CacheMinimumCapacity = 10;

	private const int CacheMaximumCapacity = 1000;

	private const int ExpirationTimeForCache = 30;

	private static readonly Guid AllowDenyListNoDomainAddedKillSwitch = new Guid("9d1bc01a-044f-4150-a738-7f3321493b7c");

	private SPAllowDenyList internalAllowList;

	private SPAllowDenyList internalDenyList;

	private string originalTenantAllowListString;

	private string originalTenantDenyListString;

	private bool m_isInitialized;

	private Guid m_siteSubscriptionId = Guid.Empty;

	private static readonly SPWeakReferenceMruCache<Guid, SPAllowDenyListManager> AdlManagerCache = new SPWeakReferenceMruCache<Guid, SPAllowDenyListManager>("AllowDenyListManagerCache", 10, 1000);

	internal static readonly string[] ItemTypeStrings = Enum.GetNames(typeof(SPAllowDenyItemType));

	public SharingDomainRestrictionMode DomainRestrictionMode
	{
		get
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(new SPSiteSubscriptionIdentifier(m_siteSubscriptionId), useCachedValues: false);
			if (settings.TryGetProperty("DomainRestrictionModeProp", out string value))
			{
				SharingDomainRestrictionMode result = SharingDomainRestrictionMode.None;
				if (!Enum.TryParse<SharingDomainRestrictionMode>(value, out result))
				{
					ULS.SendTraceTag(16798788u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "Cannot get current tenant's domain restriction mode.");
					throw new InvalidOperationException("Cannot get current tenant's domain restriction mode.");
				}
				return result;
			}
			ULS.SendTraceTag(16798789u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Cannot get current tenant's domain restriction mode. Default to None");
			return SharingDomainRestrictionMode.None;
		}
		set
		{
			SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
			SPSiteSubscriptionPropertyCollection siteSubscriptionProperties = local.GetProperties(SPContext.Current.SiteSubscription);
			if (siteSubscriptionProperties != null)
			{
				string newValue = value.ToString();
				Action setAction = delegate
				{
					siteSubscriptionProperties.SetValue("DomainRestrictionModeProp", newValue);
					siteSubscriptionProperties.Update();
				};
				SPSiteSubscriptionAuditHelper.HandleSetSiteSubscriptionSettingAudit("DomainRestrictionModeProp", setAction, siteSubscriptionProperties, newValue);
				ULS.SendTraceTag(16798790u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Set tenant's domain restriction mode to {0}", newValue);
			}
			else
			{
				ULS.SendTraceTag(16798791u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "Unable to get siteSubscriptionProperties");
			}
		}
	}

	internal SharingDomainRestrictionMode DomainRestrictionModeCached
	{
		get
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(new SPSiteSubscriptionIdentifier(m_siteSubscriptionId), useCachedValues: true);
			if (settings.TryGetProperty("DomainRestrictionModeProp", out string value))
			{
				SharingDomainRestrictionMode result = SharingDomainRestrictionMode.None;
				if (!Enum.TryParse<SharingDomainRestrictionMode>(value, out result))
				{
					ULS.SendTraceTag(18486470u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "Cannot get cached current tenant's domain restriction mode.");
					throw new InvalidOperationException("Cannot get current tenant's domain restriction mode.");
				}
				return result;
			}
			ULS.SendTraceTag(18486471u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Cannot get cached current tenant's domain restriction mode. Default to None");
			return SharingDomainRestrictionMode.None;
		}
	}

	public SPAllowDenyList AllowList
	{
		get
		{
			if (internalAllowList == null)
			{
				return null;
			}
			return internalAllowList.Clone();
		}
		set
		{
			internalAllowList = value;
		}
	}

	public SPAllowDenyList DenyList
	{
		get
		{
			if (internalDenyList == null)
			{
				return null;
			}
			return internalDenyList.Clone();
		}
		set
		{
			internalDenyList = value;
		}
	}

	internal SPAllowDenyListManager(Guid subscriptionId)
	{
		SPArgumentHelper.LogAndThrowOnDefault(TaggingUtilities.ReserveTag(20500950u), ULSCat.msoulscat_WSS_Auth, "subscriptionId", subscriptionId);
		m_siteSubscriptionId = subscriptionId;
		EnsureCache();
	}

	public static SPAllowDenyListManager GetManager(SPSiteSubscription subscription)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20500951u), ULSCat.msoulscat_WSS_Auth, "subscription", subscription);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20500952u), ULSCat.msoulscat_WSS_Auth, "subscription.Id", subscription.Id);
		SPAllowDenyListManager value = null;
		if (!AdlManagerCache.TryGetValue(subscription.Id.Id, out value))
		{
			value = new SPAllowDenyListManager(subscription.Id.Id);
			AdlManagerCache.Add(subscription.Id, value, DateTime.Now.AddMinutes(30.0));
		}
		return value;
	}

	public static SPAllowDenyListManager GetManager(Guid subscriptionId)
	{
		SPArgumentHelper.LogAndThrowOnDefault(TaggingUtilities.ReserveTag(20500953u), ULSCat.msoulscat_WSS_Auth, "subscriptionId", subscriptionId);
		SPAllowDenyListManager value = null;
		if (!AdlManagerCache.TryGetValue(subscriptionId, out value))
		{
			value = new SPAllowDenyListManager(subscriptionId);
			AdlManagerCache.Add(subscriptionId, value, DateTime.Now.AddMinutes(30.0));
		}
		return value;
	}

	public void UpdateAllowList(SPAllowDenyList list)
	{
		if (!SPKillSwitch.IsActivated(AllowDenyListNoDomainAddedKillSwitch, "08/21/2017", "SPPOP_AllowDenyListNoDomainAddedKillSwitch"))
		{
			if (list == null)
			{
				ULS.SendTraceTag(24437471u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "List to be updated is null.");
				return;
			}
			int num = list.Count();
			if (num == 0 || num > 1000)
			{
				DomainRestrictionMode = SharingDomainRestrictionMode.None;
				ULS.SendTraceTag(24437472u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "Input '{0}' domains which is not within a valid range. Set DomainRestrictionMode to None to disable the list.", num);
			}
			else
			{
				ULS.SendTraceTag(23738211u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Save the cached allow list back to tenant store");
				internalAllowList = list;
				FlushCache();
				AuditTenantListItemsUpdate(SharingDomainRestrictionMode.AllowList);
				UpdateOriginalTenantItemLists();
			}
		}
		else if (list == null || list.Count() == 0)
		{
			ULS.SendTraceTag(24437473u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "List to be updated is null or its count is zero.");
		}
		else
		{
			ULS.SendTraceTag(16798792u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Save the cached allow list back to tenant store");
			internalAllowList = list;
			FlushCache();
			AuditTenantListItemsUpdate(SharingDomainRestrictionMode.AllowList);
			UpdateOriginalTenantItemLists();
		}
	}

	public void UpdateDenyList(SPAllowDenyList list)
	{
		if (!SPKillSwitch.IsActivated(AllowDenyListNoDomainAddedKillSwitch, "08/21/2017", "SPPOP_AllowDenyListNoDomainAddedKillSwitch"))
		{
			if (list == null)
			{
				ULS.SendTraceTag(24437474u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "List to be updated is null.");
				return;
			}
			int num = list.Count();
			if (num == 0 || num > 1000)
			{
				DomainRestrictionMode = SharingDomainRestrictionMode.None;
				ULS.SendTraceTag(24437475u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "Input '{0}' domains which is not within a valid range. Set DomainRestrictionMode to None to disable the list.", num);
			}
			else
			{
				ULS.SendTraceTag(23738241u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Save the cached deny list back to tenant store");
				internalDenyList = list;
				FlushCache();
				AuditTenantListItemsUpdate(SharingDomainRestrictionMode.BlockList);
				UpdateOriginalTenantItemLists();
			}
		}
		else if (list == null || list.Count() == 0)
		{
			ULS.SendTraceTag(24437504u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "List to be updated is null or its count is zero.");
		}
		else
		{
			ULS.SendTraceTag(16798793u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Save the cached deny list back to tenant store");
			internalDenyList = list;
			FlushCache();
			AuditTenantListItemsUpdate(SharingDomainRestrictionMode.BlockList);
			UpdateOriginalTenantItemLists();
		}
	}

	public bool IsUpnAccessible(string upn)
	{
		string[] array = upn.Split('@');
		if (array.Length > 1 && !string.IsNullOrEmpty(array[1]))
		{
			return IsDomainAccessible(array[1]);
		}
		return false;
	}

	public bool IsDomainAccessible(string domainName)
	{
		if (string.IsNullOrWhiteSpace(domainName))
		{
			ULS.SendTraceTag(20500954u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IsDomainAccessible is called with a null domain name.");
			return true;
		}
		bool flag = false;
		Guid empty = Guid.Empty;
		SPAllowDenyItem sPAllowDenyItem = new SPAllowDenyItem();
		sPAllowDenyItem.SiteIdGuid = empty;
		sPAllowDenyItem.DomainName = domainName;
		SPAllowDenyItem item = sPAllowDenyItem;
		switch (DomainRestrictionModeCached)
		{
		case SharingDomainRestrictionMode.AllowList:
			flag = (SPKillSwitch.IsActivated(AllowDenyListNoDomainAddedKillSwitch, "06/28/2017", "SPPOP_AllowDenyListNoDomainAddedKillSwitch") ? (internalAllowList == null || IsMatchToDomainNameList(internalAllowList[empty], item, domainName)) : (internalAllowList == null || internalAllowList.Count() == 0 || IsMatchToDomainNameList(internalAllowList[empty], item, domainName)));
			break;
		case SharingDomainRestrictionMode.BlockList:
			flag = (SPKillSwitch.IsActivated(AllowDenyListNoDomainAddedKillSwitch, "06/28/2017", "SPPOP_AllowDenyListNoDomainAddedKillSwitch") ? (internalDenyList == null || !IsMatchToDomainNameList(internalDenyList[empty], item, domainName)) : (internalDenyList == null || internalDenyList.Count() == 0 || !IsMatchToDomainNameList(internalDenyList[empty], item, domainName)));
			break;
		case SharingDomainRestrictionMode.None:
			flag = true;
			break;
		}
		ULS.SendTraceTag(16798794u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "{0} is {1}", domainName, flag ? "Allowed" : "Denied");
		return flag;
	}

	public bool IsDomainAccessible(string[] domainNames)
	{
		SPArgumentHelper.LogAndThrowOnNullOrEmpty(TaggingUtilities.ReserveTag(21243229u), ULSCat.msoulscat_WSS_Auth, "domainNames", domainNames);
		bool flag = false;
		if (DomainRestrictionModeCached == SharingDomainRestrictionMode.None)
		{
			flag = true;
			ULS.SendTraceTag(21243230u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsDomainAccessible: SharingDomainRestrictionMode is set to None. No need to check domains againt the allow/deny list.");
		}
		else if (DomainRestrictionModeCached == SharingDomainRestrictionMode.AllowList)
		{
			flag = domainNames.Any((string s) => IsDomainAccessible(s));
			ULS.SendTraceTag(21243231u, ULSCat.msoulscat_WSS_Auth, flag ? ULSTraceLevel.Verbose : ULSTraceLevel.High, "IsDomainAccessible: {0} by the allow list", flag ? "Allowed" : "Denied");
		}
		else
		{
			flag = !domainNames.Any((string s) => !IsDomainAccessible(s));
			ULS.SendTraceTag(21243232u, ULSCat.msoulscat_WSS_Auth, flag ? ULSTraceLevel.Verbose : ULSTraceLevel.High, "IsDomainAccessible: {0} by the deny list.", flag ? "Allowed" : "Denied");
		}
		return flag;
	}

	private void EnsureCache()
	{
		if (m_isInitialized)
		{
			return;
		}
		if (internalAllowList == null)
		{
			internalAllowList = new SPAllowList();
		}
		if (internalDenyList == null)
		{
			internalDenyList = new SPDenyList();
		}
		ULS.SendTraceTag(16798785u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "If not initialized, need to establish a cache of the list");
		SPAllowDenyStorage.EnsureList(m_siteSubscriptionId, delegate(ICollection items)
		{
			SPAllowDenyStorage.EnumerateItems(items, delegate(SPAllowDenyItemType listType, SPAllowDenyItem adItem)
			{
				if (listType == SPAllowDenyItemType.Allow)
				{
					internalAllowList.Add(adItem);
				}
				else
				{
					internalDenyList.Add(adItem);
				}
			});
		});
		UpdateOriginalTenantItemLists();
		ULS.SendTraceTag(16798786u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Add items into internal allow and deny lists");
		m_isInitialized = true;
	}

	private void FlushCache()
	{
		SPTenantStore tenantStore = SPTenantStore.LoadFromSiteSubscriptionId(m_siteSubscriptionId, useTenantStoreCache: false);
		try
		{
			SPSecurity.RunWithElevatedSiteAndWeb(tenantStore.FundamentalWeb, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				SPSecurity.RunWithAllowUnsafeUpdates(elevatedWeb, delegate
				{
					SPAllowDenyStorage.FlushCache(tenantStore, internalAllowList.ToList(), internalDenyList.ToList());
				});
			});
		}
		finally
		{
			if (tenantStore != null)
			{
				((IDisposable)tenantStore).Dispose();
			}
		}
	}

	private void UpdateOriginalTenantItemLists()
	{
		originalTenantAllowListString = GetTenantItemsString(SharingDomainRestrictionMode.AllowList);
		originalTenantDenyListString = GetTenantItemsString(SharingDomainRestrictionMode.BlockList);
	}

	private string GetTenantItemsString(SharingDomainRestrictionMode mode)
	{
		string result = string.Empty;
		try
		{
			result = mode switch
			{
				SharingDomainRestrictionMode.AllowList => (internalAllowList != null) ? internalAllowList.TenantItemsToString() : string.Empty, 
				SharingDomainRestrictionMode.BlockList => (internalDenyList != null) ? internalDenyList.TenantItemsToString() : string.Empty, 
				_ => string.Empty, 
			};
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17647779u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "GetTenantItemsString: Exception encountered for mode: '{0}'. Ex: '{1}'.", mode, ex.ToString());
		}
		return result;
	}

	private void AuditTenantListItemsUpdate(SharingDomainRestrictionMode currentMode)
	{
		if (currentMode == SharingDomainRestrictionMode.None || !SPAuditLog.Enabled)
		{
			return;
		}
		try
		{
			string tenantItemsString = GetTenantItemsString(currentMode);
			SPAuditContext sPAuditContext = new SPAuditContext();
			if (currentMode == SharingDomainRestrictionMode.AllowList)
			{
				sPAuditContext.ModifiedProperties.Add(SPAuditPolicy.AllowDomainList, originalTenantAllowListString, tenantItemsString);
			}
			if (currentMode == SharingDomainRestrictionMode.BlockList)
			{
				sPAuditContext.ModifiedProperties.Add(SPAuditPolicy.DenyDomainList, originalTenantDenyListString, tenantItemsString);
			}
			SharePointAuditRecord.WriteTenantItem(SharePointAuditOperation.SharingPolicyChanged, sPAuditContext);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17647808u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditTenantListItemsUpdate: Exception encountered: '{0}'.", ex.ToString());
		}
	}

	private bool IsMatchToDomainNameList(List<SPAllowDenyItem> items, SPAllowDenyItem item, string inputDomainName)
	{
		if (items != null)
		{
			if (!items.Contains(item))
			{
				return items.Exists((SPAllowDenyItem adItem) => Regex.IsMatch(inputDomainName, "^" + Regex.Escape(adItem.DomainName).Replace("\\*", ".*") + "$", RegexOptions.IgnoreCase));
			}
			return true;
		}
		return false;
	}
}
