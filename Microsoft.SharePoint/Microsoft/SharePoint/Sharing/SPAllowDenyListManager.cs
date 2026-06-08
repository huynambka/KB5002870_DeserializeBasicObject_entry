using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E77 RID: 7799
	internal class SPAllowDenyListManager
	{
		// Token: 0x060133E5 RID: 78821 RVA: 0x00763F07 File Offset: 0x00762107
		internal SPAllowDenyListManager(Guid subscriptionId)
		{
			SPArgumentHelper.LogAndThrowOnDefault<Guid>(TaggingUtilities.ReserveTag(20500950U), ULSCat.msoulscat_WSS_Auth, "subscriptionId", subscriptionId);
			this.m_siteSubscriptionId = subscriptionId;
			this.EnsureCache();
		}

		// Token: 0x060133E6 RID: 78822 RVA: 0x00763F44 File Offset: 0x00762144
		public static SPAllowDenyListManager GetManager(SPSiteSubscription subscription)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20500951U), ULSCat.msoulscat_WSS_Auth, "subscription", subscription);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20500952U), ULSCat.msoulscat_WSS_Auth, "subscription.Id", subscription.Id);
			SPAllowDenyListManager spallowDenyListManager = null;
			if (!SPAllowDenyListManager.AdlManagerCache.TryGetValue(subscription.Id.Id, out spallowDenyListManager))
			{
				spallowDenyListManager = new SPAllowDenyListManager(subscription.Id.Id);
				SPAllowDenyListManager.AdlManagerCache.Add(subscription.Id, spallowDenyListManager, DateTime.Now.AddMinutes(30.0));
			}
			return spallowDenyListManager;
		}

		// Token: 0x060133E7 RID: 78823 RVA: 0x00763FE4 File Offset: 0x007621E4
		public static SPAllowDenyListManager GetManager(Guid subscriptionId)
		{
			SPArgumentHelper.LogAndThrowOnDefault<Guid>(TaggingUtilities.ReserveTag(20500953U), ULSCat.msoulscat_WSS_Auth, "subscriptionId", subscriptionId);
			SPAllowDenyListManager spallowDenyListManager = null;
			if (!SPAllowDenyListManager.AdlManagerCache.TryGetValue(subscriptionId, out spallowDenyListManager))
			{
				spallowDenyListManager = new SPAllowDenyListManager(subscriptionId);
				SPAllowDenyListManager.AdlManagerCache.Add(subscriptionId, spallowDenyListManager, DateTime.Now.AddMinutes(30.0));
			}
			return spallowDenyListManager;
		}

		// Token: 0x17005D34 RID: 23860
		// (get) Token: 0x060133E8 RID: 78824 RVA: 0x00764048 File Offset: 0x00762248
		// (set) Token: 0x060133E9 RID: 78825 RVA: 0x007640FC File Offset: 0x007622FC
		public SharingDomainRestrictionMode DomainRestrictionMode
		{
			get
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(new SPSiteSubscriptionIdentifier(this.m_siteSubscriptionId), false);
				string text;
				if (!settings.TryGetProperty("DomainRestrictionModeProp", out text))
				{
					ULS.SendTraceTag(16798789U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Cannot get current tenant's domain restriction mode. Default to None");
					return SharingDomainRestrictionMode.None;
				}
				SharingDomainRestrictionMode sharingDomainRestrictionMode = SharingDomainRestrictionMode.None;
				if (!Enum.TryParse<SharingDomainRestrictionMode>(text, out sharingDomainRestrictionMode))
				{
					ULS.SendTraceTag(16798788U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "Cannot get current tenant's domain restriction mode.");
					throw new InvalidOperationException("Cannot get current tenant's domain restriction mode.");
				}
				return sharingDomainRestrictionMode;
			}
			set
			{
				SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
				SPSiteSubscriptionPropertyCollection siteSubscriptionProperties = local.GetProperties(SPContext.Current.SiteSubscription);
				if (siteSubscriptionProperties != null)
				{
					string newValue = value.ToString();
					Action action = delegate
					{
						siteSubscriptionProperties.SetValue("DomainRestrictionModeProp", newValue);
						siteSubscriptionProperties.Update();
					};
					SPSiteSubscriptionAuditHelper.HandleSetSiteSubscriptionSettingAudit("DomainRestrictionModeProp", action, siteSubscriptionProperties, newValue);
					ULS.SendTraceTag(16798790U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Set tenant's domain restriction mode to {0}", new object[] { newValue });
					return;
				}
				ULS.SendTraceTag(16798791U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "Unable to get siteSubscriptionProperties");
			}
		}

		// Token: 0x17005D35 RID: 23861
		// (get) Token: 0x060133EA RID: 78826 RVA: 0x007641B8 File Offset: 0x007623B8
		internal SharingDomainRestrictionMode DomainRestrictionModeCached
		{
			get
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(new SPSiteSubscriptionIdentifier(this.m_siteSubscriptionId), true);
				string text;
				if (!settings.TryGetProperty("DomainRestrictionModeProp", out text))
				{
					ULS.SendTraceTag(18486471U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Cannot get cached current tenant's domain restriction mode. Default to None");
					return SharingDomainRestrictionMode.None;
				}
				SharingDomainRestrictionMode sharingDomainRestrictionMode = SharingDomainRestrictionMode.None;
				if (!Enum.TryParse<SharingDomainRestrictionMode>(text, out sharingDomainRestrictionMode))
				{
					ULS.SendTraceTag(18486470U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "Cannot get cached current tenant's domain restriction mode.");
					throw new InvalidOperationException("Cannot get current tenant's domain restriction mode.");
				}
				return sharingDomainRestrictionMode;
			}
		}

		// Token: 0x17005D36 RID: 23862
		// (get) Token: 0x060133EB RID: 78827 RVA: 0x0076422C File Offset: 0x0076242C
		// (set) Token: 0x060133EC RID: 78828 RVA: 0x00764243 File Offset: 0x00762443
		public SPAllowDenyList AllowList
		{
			get
			{
				if (this.internalAllowList == null)
				{
					return null;
				}
				return this.internalAllowList.Clone();
			}
			set
			{
				this.internalAllowList = value;
			}
		}

		// Token: 0x17005D37 RID: 23863
		// (get) Token: 0x060133ED RID: 78829 RVA: 0x0076424C File Offset: 0x0076244C
		// (set) Token: 0x060133EE RID: 78830 RVA: 0x00764263 File Offset: 0x00762463
		public SPAllowDenyList DenyList
		{
			get
			{
				if (this.internalDenyList == null)
				{
					return null;
				}
				return this.internalDenyList.Clone();
			}
			set
			{
				this.internalDenyList = value;
			}
		}

		// Token: 0x060133EF RID: 78831 RVA: 0x0076426C File Offset: 0x0076246C
		public void UpdateAllowList(SPAllowDenyList list)
		{
			if (!SPKillSwitch.IsActivated(SPAllowDenyListManager.AllowDenyListNoDomainAddedKillSwitch, "08/21/2017", "SPPOP_AllowDenyListNoDomainAddedKillSwitch"))
			{
				if (list == null)
				{
					ULS.SendTraceTag(24437471U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "List to be updated is null.");
					return;
				}
				int num = list.Count();
				if (num == 0 || num > 1000)
				{
					this.DomainRestrictionMode = SharingDomainRestrictionMode.None;
					ULS.SendTraceTag(24437472U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "Input '{0}' domains which is not within a valid range. Set DomainRestrictionMode to None to disable the list.", new object[] { num });
					return;
				}
				ULS.SendTraceTag(23738211U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Save the cached allow list back to tenant store");
				this.internalAllowList = list;
				this.FlushCache();
				this.AuditTenantListItemsUpdate(SharingDomainRestrictionMode.AllowList);
				this.UpdateOriginalTenantItemLists();
				return;
			}
			else
			{
				if (list == null || list.Count() == 0)
				{
					ULS.SendTraceTag(24437473U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "List to be updated is null or its count is zero.");
					return;
				}
				ULS.SendTraceTag(16798792U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Save the cached allow list back to tenant store");
				this.internalAllowList = list;
				this.FlushCache();
				this.AuditTenantListItemsUpdate(SharingDomainRestrictionMode.AllowList);
				this.UpdateOriginalTenantItemLists();
				return;
			}
		}

		// Token: 0x060133F0 RID: 78832 RVA: 0x00764370 File Offset: 0x00762570
		public void UpdateDenyList(SPAllowDenyList list)
		{
			if (!SPKillSwitch.IsActivated(SPAllowDenyListManager.AllowDenyListNoDomainAddedKillSwitch, "08/21/2017", "SPPOP_AllowDenyListNoDomainAddedKillSwitch"))
			{
				if (list == null)
				{
					ULS.SendTraceTag(24437474U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "List to be updated is null.");
					return;
				}
				int num = list.Count();
				if (num == 0 || num > 1000)
				{
					this.DomainRestrictionMode = SharingDomainRestrictionMode.None;
					ULS.SendTraceTag(24437475U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "Input '{0}' domains which is not within a valid range. Set DomainRestrictionMode to None to disable the list.", new object[] { num });
					return;
				}
				ULS.SendTraceTag(23738241U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Save the cached deny list back to tenant store");
				this.internalDenyList = list;
				this.FlushCache();
				this.AuditTenantListItemsUpdate(SharingDomainRestrictionMode.BlockList);
				this.UpdateOriginalTenantItemLists();
				return;
			}
			else
			{
				if (list == null || list.Count() == 0)
				{
					ULS.SendTraceTag(24437504U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "List to be updated is null or its count is zero.");
					return;
				}
				ULS.SendTraceTag(16798793U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Save the cached deny list back to tenant store");
				this.internalDenyList = list;
				this.FlushCache();
				this.AuditTenantListItemsUpdate(SharingDomainRestrictionMode.BlockList);
				this.UpdateOriginalTenantItemLists();
				return;
			}
		}

		// Token: 0x060133F1 RID: 78833 RVA: 0x00764474 File Offset: 0x00762674
		public bool IsUpnAccessible(string upn)
		{
			string[] array = upn.Split(new char[] { '@' });
			return array.Length > 1 && !string.IsNullOrEmpty(array[1]) && this.IsDomainAccessible(array[1]);
		}

		// Token: 0x060133F2 RID: 78834 RVA: 0x007644B0 File Offset: 0x007626B0
		public bool IsDomainAccessible(string domainName)
		{
			if (string.IsNullOrWhiteSpace(domainName))
			{
				ULS.SendTraceTag(20500954U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "IsDomainAccessible is called with a null domain name.");
				return true;
			}
			bool flag = false;
			Guid empty = Guid.Empty;
			SPAllowDenyItem spallowDenyItem = new SPAllowDenyItem
			{
				SiteIdGuid = empty,
				DomainName = domainName
			};
			switch (this.DomainRestrictionModeCached)
			{
			case SharingDomainRestrictionMode.None:
				flag = true;
				break;
			case SharingDomainRestrictionMode.AllowList:
				if (!SPKillSwitch.IsActivated(SPAllowDenyListManager.AllowDenyListNoDomainAddedKillSwitch, "06/28/2017", "SPPOP_AllowDenyListNoDomainAddedKillSwitch"))
				{
					flag = this.internalAllowList == null || this.internalAllowList.Count() == 0 || this.IsMatchToDomainNameList(this.internalAllowList[empty], spallowDenyItem, domainName);
				}
				else
				{
					flag = this.internalAllowList == null || this.IsMatchToDomainNameList(this.internalAllowList[empty], spallowDenyItem, domainName);
				}
				break;
			case SharingDomainRestrictionMode.BlockList:
				if (!SPKillSwitch.IsActivated(SPAllowDenyListManager.AllowDenyListNoDomainAddedKillSwitch, "06/28/2017", "SPPOP_AllowDenyListNoDomainAddedKillSwitch"))
				{
					flag = this.internalDenyList == null || this.internalDenyList.Count() == 0 || !this.IsMatchToDomainNameList(this.internalDenyList[empty], spallowDenyItem, domainName);
				}
				else
				{
					flag = this.internalDenyList == null || !this.IsMatchToDomainNameList(this.internalDenyList[empty], spallowDenyItem, domainName);
				}
				break;
			}
			ULS.SendTraceTag(16798794U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "{0} is {1}", new object[]
			{
				domainName,
				flag ? "Allowed" : "Denied"
			});
			return flag;
		}

		// Token: 0x060133F3 RID: 78835 RVA: 0x0076464C File Offset: 0x0076284C
		public bool IsDomainAccessible(string[] domainNames)
		{
			SPArgumentHelper.LogAndThrowOnNullOrEmpty<string>(TaggingUtilities.ReserveTag(21243229U), ULSCat.msoulscat_WSS_Auth, "domainNames", domainNames);
			bool flag;
			if (this.DomainRestrictionModeCached == SharingDomainRestrictionMode.None)
			{
				flag = true;
				ULS.SendTraceTag(21243230U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsDomainAccessible: SharingDomainRestrictionMode is set to None. No need to check domains againt the allow/deny list.");
			}
			else if (this.DomainRestrictionModeCached == SharingDomainRestrictionMode.AllowList)
			{
				flag = domainNames.Any<string>((string s) => this.IsDomainAccessible(s));
				ULS.SendTraceTag(21243231U, ULSCat.msoulscat_WSS_Auth, flag ? ULSTraceLevel.Verbose : ULSTraceLevel.High, "IsDomainAccessible: {0} by the allow list", new object[] { flag ? "Allowed" : "Denied" });
			}
			else
			{
				flag = !domainNames.Any<string>((string s) => !this.IsDomainAccessible(s));
				ULS.SendTraceTag(21243232U, ULSCat.msoulscat_WSS_Auth, flag ? ULSTraceLevel.Verbose : ULSTraceLevel.High, "IsDomainAccessible: {0} by the deny list.", new object[] { flag ? "Allowed" : "Denied" });
			}
			return flag;
		}

		// Token: 0x060133F4 RID: 78836 RVA: 0x00764780 File Offset: 0x00762980
		private void EnsureCache()
		{
			if (!this.m_isInitialized)
			{
				if (this.internalAllowList == null)
				{
					this.internalAllowList = new SPAllowList();
				}
				if (this.internalDenyList == null)
				{
					this.internalDenyList = new SPDenyList();
				}
				ULS.SendTraceTag(16798785U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "If not initialized, need to establish a cache of the list");
				SPAllowDenyStorage.EnsureList(this.m_siteSubscriptionId, delegate(ICollection items)
				{
					SPAllowDenyStorage.EnumerateItems(items, delegate(SPAllowDenyItemType listType, SPAllowDenyItem adItem)
					{
						if (listType == SPAllowDenyItemType.Allow)
						{
							this.internalAllowList.Add(adItem);
							return;
						}
						this.internalDenyList.Add(adItem);
					});
				});
				this.UpdateOriginalTenantItemLists();
				ULS.SendTraceTag(16798786U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Add items into internal allow and deny lists");
				this.m_isInitialized = true;
			}
		}

		// Token: 0x060133F5 RID: 78837 RVA: 0x0076485C File Offset: 0x00762A5C
		private void FlushCache()
		{
			using (SPTenantStore tenantStore = SPTenantStore.LoadFromSiteSubscriptionId(this.m_siteSubscriptionId, false))
			{
				SPSecurity.RunWithElevatedSiteAndWeb(tenantStore.FundamentalWeb, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
				{
					SPSecurity.RunWithAllowUnsafeUpdates(elevatedWeb, delegate
					{
						SPAllowDenyStorage.FlushCache(tenantStore, this.internalAllowList.ToList(), this.internalDenyList.ToList());
					});
				});
			}
		}

		// Token: 0x060133F6 RID: 78838 RVA: 0x007648D4 File Offset: 0x00762AD4
		private void UpdateOriginalTenantItemLists()
		{
			this.originalTenantAllowListString = this.GetTenantItemsString(SharingDomainRestrictionMode.AllowList);
			this.originalTenantDenyListString = this.GetTenantItemsString(SharingDomainRestrictionMode.BlockList);
		}

		// Token: 0x060133F7 RID: 78839 RVA: 0x007648F0 File Offset: 0x00762AF0
		private string GetTenantItemsString(SharingDomainRestrictionMode mode)
		{
			string text = string.Empty;
			try
			{
				switch (mode)
				{
				case SharingDomainRestrictionMode.AllowList:
					text = ((this.internalAllowList != null) ? this.internalAllowList.TenantItemsToString() : string.Empty);
					break;
				case SharingDomainRestrictionMode.BlockList:
					text = ((this.internalDenyList != null) ? this.internalDenyList.TenantItemsToString() : string.Empty);
					break;
				default:
					text = string.Empty;
					break;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17647779U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "GetTenantItemsString: Exception encountered for mode: '{0}'. Ex: '{1}'.", new object[]
				{
					mode,
					ex.ToString()
				});
			}
			return text;
		}

		// Token: 0x060133F8 RID: 78840 RVA: 0x007649A0 File Offset: 0x00762BA0
		private void AuditTenantListItemsUpdate(SharingDomainRestrictionMode currentMode)
		{
			if (currentMode == SharingDomainRestrictionMode.None || !SPAuditLog.Enabled)
			{
				return;
			}
			try
			{
				string tenantItemsString = this.GetTenantItemsString(currentMode);
				SPAuditContext spauditContext = new SPAuditContext();
				if (currentMode == SharingDomainRestrictionMode.AllowList)
				{
					spauditContext.ModifiedProperties.Add(SPAuditPolicy.AllowDomainList, this.originalTenantAllowListString, tenantItemsString, null);
				}
				if (currentMode == SharingDomainRestrictionMode.BlockList)
				{
					spauditContext.ModifiedProperties.Add(SPAuditPolicy.DenyDomainList, this.originalTenantDenyListString, tenantItemsString, null);
				}
				SharePointAuditRecord.WriteTenantItem(SharePointAuditOperation.SharingPolicyChanged, spauditContext);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17647808U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditTenantListItemsUpdate: Exception encountered: '{0}'.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x060133F9 RID: 78841 RVA: 0x00764A7C File Offset: 0x00762C7C
		private bool IsMatchToDomainNameList(List<SPAllowDenyItem> items, SPAllowDenyItem item, string inputDomainName)
		{
			return items != null && (items.Contains(item) || items.Exists((SPAllowDenyItem adItem) => Regex.IsMatch(inputDomainName, "^" + Regex.Escape(adItem.DomainName).Replace("\\*", ".*") + "$", RegexOptions.IgnoreCase)));
		}

		// Token: 0x0400C912 RID: 51474
		private const string DomainRestrictionModeProp = "DomainRestrictionModeProp";

		// Token: 0x0400C913 RID: 51475
		private const string CacheName = "AllowDenyListManagerCache";

		// Token: 0x0400C914 RID: 51476
		private const int CacheMinimumCapacity = 10;

		// Token: 0x0400C915 RID: 51477
		private const int CacheMaximumCapacity = 1000;

		// Token: 0x0400C916 RID: 51478
		private const int ExpirationTimeForCache = 30;

		// Token: 0x0400C917 RID: 51479
		private static readonly Guid AllowDenyListNoDomainAddedKillSwitch = new Guid("9d1bc01a-044f-4150-a738-7f3321493b7c");

		// Token: 0x0400C918 RID: 51480
		private SPAllowDenyList internalAllowList;

		// Token: 0x0400C919 RID: 51481
		private SPAllowDenyList internalDenyList;

		// Token: 0x0400C91A RID: 51482
		private string originalTenantAllowListString;

		// Token: 0x0400C91B RID: 51483
		private string originalTenantDenyListString;

		// Token: 0x0400C91C RID: 51484
		private bool m_isInitialized;

		// Token: 0x0400C91D RID: 51485
		private Guid m_siteSubscriptionId = Guid.Empty;

		// Token: 0x0400C91E RID: 51486
		private static readonly SPWeakReferenceMruCache<Guid, SPAllowDenyListManager> AdlManagerCache = new SPWeakReferenceMruCache<Guid, SPAllowDenyListManager>("AllowDenyListManagerCache", 10, 1000);

		// Token: 0x0400C91F RID: 51487
		internal static readonly string[] ItemTypeStrings = Enum.GetNames(typeof(SPAllowDenyItemType));
	}
}
