using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001091 RID: 4241
	internal class SPClientSideManifestCacheManager : IClientSideManifestCacheManager
	{
		// Token: 0x170033F4 RID: 13300
		// (get) Token: 0x0600AB47 RID: 43847 RVA: 0x0044E2DB File Offset: 0x0044C4DB
		internal static IClientSideManifestCacheManager Instance
		{
			get
			{
				if (SPClientSideManifestCacheManager._instance == null)
				{
					SPClientSideManifestCacheManager._instance = new SPClientSideManifestCacheManager();
				}
				return SPClientSideManifestCacheManager._instance;
			}
		}

		// Token: 0x0600AB48 RID: 43848 RVA: 0x0044E2F4 File Offset: 0x0044C4F4
		public void ExpireManifestCache(SPSiteSubscription subscription)
		{
			if (subscription != null)
			{
				SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
				SPSiteSubscriptionPropertyCollection properties = localOrThrow.GetProperties(subscription);
				if (properties.ContainsKey("ClientSideAppUpdateTime"))
				{
					properties.SetValue("ClientSideAppUpdateTime", DateTime.UtcNow);
				}
				else
				{
					properties.Add("ClientSideAppUpdateTime", DateTime.UtcNow);
				}
				properties.Update();
				return;
			}
			ULS.SendTraceTag(25257888U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot update last update time (ClientSideAppUpdateTime) because site subscription is null");
		}

		// Token: 0x04006227 RID: 25127
		private const string ClientSideAppUpdateTime = "ClientSideAppUpdateTime";

		// Token: 0x04006228 RID: 25128
		private static IClientSideManifestCacheManager _instance;
	}
}
