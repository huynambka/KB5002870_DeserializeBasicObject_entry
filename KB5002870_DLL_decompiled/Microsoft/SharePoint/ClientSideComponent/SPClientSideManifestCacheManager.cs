using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class SPClientSideManifestCacheManager : IClientSideManifestCacheManager
{
	private const string ClientSideAppUpdateTime = "ClientSideAppUpdateTime";

	private static IClientSideManifestCacheManager _instance;

	internal static IClientSideManifestCacheManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SPClientSideManifestCacheManager();
			}
			return _instance;
		}
	}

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
		}
		else
		{
			ULS.SendTraceTag(25257888u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot update last update time (ClientSideAppUpdateTime) because site subscription is null");
		}
	}
}
