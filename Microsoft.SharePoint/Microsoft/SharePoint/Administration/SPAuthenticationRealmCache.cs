using System;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200037B RID: 891
	internal sealed class SPAuthenticationRealmCache
	{
		// Token: 0x06002A73 RID: 10867 RVA: 0x001EC805 File Offset: 0x001EAA05
		private SPAuthenticationRealmCache()
		{
			this._cache = new SPWeakReferenceMruCache<string, SPAuthenticationRealmCacheItem>("Authentication Realm Cache", SPSecurityTokenServiceManager.LocalOrThrow.MinAuthenticationRealmCacheItems, SPSecurityTokenServiceManager.LocalOrThrow.MaxAuthenticationRealmCacheItems);
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06002A74 RID: 10868 RVA: 0x001EC831 File Offset: 0x001EAA31
		public static SPAuthenticationRealmCache Current
		{
			get
			{
				if (SPAuthenticationRealmCache._current == null)
				{
					SPAuthenticationRealmCache._current = new SPAuthenticationRealmCache();
				}
				return SPAuthenticationRealmCache._current;
			}
		}

		// Token: 0x06002A75 RID: 10869 RVA: 0x001EC84C File Offset: 0x001EAA4C
		public bool TryGetAuthenticationRealm(SPServiceContext serviceContext, out string authenticationRealm)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			string text = serviceContext.SiteSubscriptionId.Id.ToString();
			authenticationRealm = null;
			SPAuthenticationRealmCacheItem spauthenticationRealmCacheItem;
			if (!this._cache.TryGetValue(text, out spauthenticationRealmCacheItem))
			{
				return false;
			}
			authenticationRealm = spauthenticationRealmCacheItem.Realm;
			return true;
		}

		// Token: 0x06002A76 RID: 10870 RVA: 0x001EC8A8 File Offset: 0x001EAAA8
		internal bool TryGetOrRefreshAuthenticationRealm(SPSiteSubscription siteSubscription, out string authenticationRealm)
		{
			authenticationRealm = null;
			if (siteSubscription == null)
			{
				ULS.SendTraceTag(17400138U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "TryGetOrRefreshAuthenticationRealm: Empty subscription object provided.");
				return false;
			}
			return this.TryGetOrRefreshAuthenticationRealm(siteSubscription.Id, out authenticationRealm);
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x001EC8E4 File Offset: 0x001EAAE4
		private bool TryGetOrRefreshAuthenticationRealm(SPSiteSubscriptionIdentifier siteSubscriptionId, out string authenticationRealm)
		{
			authenticationRealm = null;
			if (null == siteSubscriptionId || Guid.Empty == siteSubscriptionId.Id)
			{
				ULS.SendTraceTag(22141143U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "TryGetOrRefreshAuthenticationRealm: Empty subscription identifier object provided.");
				return false;
			}
			bool flag = false;
			bool flag2 = false;
			try
			{
				Guid id = siteSubscriptionId.Id;
				string text = id.ToString();
				SPAuthenticationRealmCacheItem spauthenticationRealmCacheItem;
				if (this._cache.TryGetValue(text, out spauthenticationRealmCacheItem) && spauthenticationRealmCacheItem != null)
				{
					ULS.SendTraceTag(22141144U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "TryGetOrRefreshAuthenticationRealm: Cache hit. Found realm '{0}' for site subscription: '{1}'.", new object[] { authenticationRealm, text });
					authenticationRealm = spauthenticationRealmCacheItem.Realm;
					flag = true;
				}
				else if (!SPSecurityTokenServiceDiscoveryManager.TryGetAuthenticationRealmForSiteSubscription(siteSubscriptionId, out authenticationRealm, out flag2) || string.IsNullOrEmpty(authenticationRealm))
				{
					ULS.SendTraceTag(22141145U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "TryGetOrRefreshAuthenticationRealm: Failed to find for subscription id: '{0}'.", new object[] { text });
				}
				else
				{
					ULS.SendTraceTag(22141147U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "TryGetOrRefreshAuthenticationRealm: Cache miss. Got realm '{0}' from site subscription: '{1}'.", new object[] { authenticationRealm, text });
					this.TryAddAuthenticationRealm(id, authenticationRealm);
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22141148U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "TryGetOrRefreshAuthenticationRealm: Exception: '{0}'.", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x001ECA40 File Offset: 0x001EAC40
		internal bool TryGetOrRefreshAuthenticationRealm(Guid siteSubscriptionId, out string authenticationRealm)
		{
			bool flag = false;
			authenticationRealm = null;
			try
			{
				if (Guid.Empty == siteSubscriptionId)
				{
					string text = siteSubscriptionId.ToString();
					SPAuthenticationRealmCacheItem spauthenticationRealmCacheItem;
					if (this._cache.TryGetValue(text, out spauthenticationRealmCacheItem) && spauthenticationRealmCacheItem != null)
					{
						authenticationRealm = spauthenticationRealmCacheItem.Realm;
						flag = true;
					}
					else
					{
						authenticationRealm = SPFarm.LocalOrThrow.AuthenticationRealm;
						this.TryAddAuthenticationRealm(siteSubscriptionId, authenticationRealm);
						flag = true;
					}
				}
				else
				{
					SPSiteSubscription spsiteSubscription = SPSiteSubscription.Create(siteSubscriptionId);
					flag = this.TryGetOrRefreshAuthenticationRealm(spsiteSubscription, out authenticationRealm);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17400143U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "TryGetOrRefreshAuthenticationRealm: Exception: '{0}'. SubscriptionId: '{1}'.", new object[]
				{
					ex.ToString(),
					siteSubscriptionId
				});
			}
			return flag;
		}

		// Token: 0x06002A79 RID: 10873 RVA: 0x001ECB04 File Offset: 0x001EAD04
		public string RefreshAuthenticationRealm(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			bool flag = false;
			string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext, out flag);
			this.AddAuthenticationRealm(serviceContext, text);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(19985241U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "RefreshAuthenticationRealm: Failed to refresh AuthenticationRealm from serviceContext: '{0}'.", new object[] { serviceContext.SiteSubscriptionId.Id.ToString() });
			}
			return text;
		}

		// Token: 0x06002A7A RID: 10874 RVA: 0x001ECB7C File Offset: 0x001EAD7C
		private void AddAuthenticationRealm(SPServiceContext serviceContext, string authenticationRealm)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			string text = serviceContext.SiteSubscriptionId.Id.ToString();
			this._cache.Add(text, new SPAuthenticationRealmCacheItem(authenticationRealm), this.GetExpiresAfter());
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x001ECBD0 File Offset: 0x001EADD0
		private bool TryAddAuthenticationRealm(Guid siteSubscriptionId, string authenticationRealm)
		{
			bool flag = false;
			try
			{
				string text = siteSubscriptionId.ToString();
				this._cache.Add(text, new SPAuthenticationRealmCacheItem(authenticationRealm), this.GetExpiresAfter());
				flag = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17400144U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "TryAddAuthenticationRealm: Exception: '{0}'. SubscriptionId: '{1}'.", new object[]
				{
					ex.ToString(),
					siteSubscriptionId
				});
			}
			return flag;
		}

		// Token: 0x06002A7C RID: 10876 RVA: 0x001ECC50 File Offset: 0x001EAE50
		private DateTime GetExpiresAfter()
		{
			return DateTime.UtcNow + SPSecurityTokenServiceManager.LocalOrThrow.AuthenticationRealmCacheLifetime;
		}

		// Token: 0x04001F7F RID: 8063
		private const string AuthenticationRealmCacheName = "Authentication Realm Cache";

		// Token: 0x04001F80 RID: 8064
		private static SPAuthenticationRealmCache _current;

		// Token: 0x04001F81 RID: 8065
		private SPWeakReferenceMruCache<string, SPAuthenticationRealmCacheItem> _cache;
	}
}
