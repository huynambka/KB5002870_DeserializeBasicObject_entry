using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IPAddressPolicy
{
	// Token: 0x02002066 RID: 8294
	internal class SPIPAddressPolicyManager
	{
		// Token: 0x06014648 RID: 83528 RVA: 0x007E3980 File Offset: 0x007E1B80
		internal SPIPAddressPolicyManager(Guid subscription)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18483393U), ULSCat.msoulscat_WSS_Auth, "subscription", subscription);
			this.siteSubscription = subscription;
			this.EnsureCache();
		}

		// Token: 0x06014649 RID: 83529 RVA: 0x007E39D4 File Offset: 0x007E1BD4
		private string GetIPAddressAllowList()
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(new SPSiteSubscriptionIdentifier(this.siteSubscription), true);
			string empty = string.Empty;
			if (settings.TryGetProperty("IPAddressAllowList", out empty))
			{
				return empty;
			}
			ULS.SendTraceTag(18483394U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Cannot get current tenant's address list. Default to null");
			return null;
		}

		// Token: 0x0601464A RID: 83530 RVA: 0x007E3A24 File Offset: 0x007E1C24
		private int GetIPAddressWACTokenLifetime()
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(new SPSiteSubscriptionIdentifier(this.siteSubscription), true);
			int num = 15;
			if (settings.TryGetProperty("IPAddressWACTokenLifetime", out num))
			{
				return num;
			}
			ULS.SendTraceTag(18483395U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Cannot get current tenant's WAC Token lifetime. Default to 15 minutes");
			return 15;
		}

		// Token: 0x0601464B RID: 83531 RVA: 0x007E3A70 File Offset: 0x007E1C70
		private void EnsureCache()
		{
			if (!this.isInitialized)
			{
				ULS.SendTraceTag(18483396U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "If not initialized, need to establish a cache of the list");
				this._ipAddressWACTokenLifetime = this.GetIPAddressWACTokenLifetime();
				this._ipAddressAllowList = this.GetIPAddressAllowList();
				if (!string.IsNullOrWhiteSpace(this._ipAddressAllowList))
				{
					string text = string.Copy(this._ipAddressAllowList);
					this.ipAddressPolicy = new SPIPAddressPolicy();
					string[] array = text.Split(new char[] { ',', ' ' });
					List<string> list = new List<string>(array);
					this.ipAddressPolicy.AddToIPList(list);
				}
				this.isInitialized = true;
			}
		}

		// Token: 0x0601464C RID: 83532 RVA: 0x007E3B0D File Offset: 0x007E1D0D
		public static SPIPAddressPolicyManager GetManager(Guid subscription)
		{
			return null;
		}

		// Token: 0x0601464D RID: 83533 RVA: 0x007E3B10 File Offset: 0x007E1D10
		public bool IsAllowedIPAddress(string ipAddress)
		{
			if (!this.isInitialized || this.ipAddressPolicy == null)
			{
				ULS.SendTraceTag(18483401U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Uninitialized Manager/IPAddressPolicy is null. Returning true for IsAllowedIPAddress");
				return true;
			}
			bool flag = this.ipAddressPolicy.CheckIfIPAllowedToAccess(ipAddress);
			ULS.SendTraceTag(18483402U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "IsAllowedIPAddress returning {0} for {1}", new object[] { flag, ipAddress });
			return flag;
		}

		// Token: 0x170061CC RID: 25036
		// (get) Token: 0x0601464E RID: 83534 RVA: 0x007E3B7E File Offset: 0x007E1D7E
		public int IPAddressWACTokenLifetime
		{
			get
			{
				return this._ipAddressWACTokenLifetime;
			}
		}

		// Token: 0x170061CD RID: 25037
		// (get) Token: 0x0601464F RID: 83535 RVA: 0x007E3B86 File Offset: 0x007E1D86
		public string IPAddressAllowList
		{
			get
			{
				return this._ipAddressAllowList;
			}
		}

		// Token: 0x0400D558 RID: 54616
		private const int WACTokenLifetime = 15;

		// Token: 0x0400D559 RID: 54617
		private const string CacheName = "AllowIPAddressManagerCache";

		// Token: 0x0400D55A RID: 54618
		private const int CacheMinimumCapacity = 10;

		// Token: 0x0400D55B RID: 54619
		private const int CacheMaximumCapacity = 1000;

		// Token: 0x0400D55C RID: 54620
		private const int ExpirationTimeForCache = 30;

		// Token: 0x0400D55D RID: 54621
		private const string IPAddressEnforcementProperty = "IPAddressEnforcement";

		// Token: 0x0400D55E RID: 54622
		private const string IPAddressAllowListProperty = "IPAddressAllowList";

		// Token: 0x0400D55F RID: 54623
		private const string IPAddressWACTokenLifetimeProperty = "IPAddressWACTokenLifetime";

		// Token: 0x0400D560 RID: 54624
		private static readonly SPWeakReferenceMruCache<Guid, SPIPAddressPolicyManager> _cache = new SPWeakReferenceMruCache<Guid, SPIPAddressPolicyManager>("AllowIPAddressManagerCache", 10, 1000);

		// Token: 0x0400D561 RID: 54625
		private static object _cacheLock = new object();

		// Token: 0x0400D562 RID: 54626
		private SPIPAddressPolicy ipAddressPolicy;

		// Token: 0x0400D563 RID: 54627
		private bool isInitialized;

		// Token: 0x0400D564 RID: 54628
		private Guid siteSubscription = Guid.Empty;

		// Token: 0x0400D565 RID: 54629
		private string _ipAddressAllowList;

		// Token: 0x0400D566 RID: 54630
		private int _ipAddressWACTokenLifetime = 15;
	}
}
