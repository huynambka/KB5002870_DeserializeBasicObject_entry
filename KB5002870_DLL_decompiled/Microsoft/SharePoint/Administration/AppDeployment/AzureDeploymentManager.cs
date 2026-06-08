using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.SharePoint.Administration.AppDeployment;

internal sealed class AzureDeploymentManager
{
	internal const string TenantSubscriptionIdKey = "DefaultAzureSubscriptionId";

	private SPSite site;

	private WindowsAzureAppHostingEnvironment providerTypePersistedObject;

	private RemoteWebSiteAccount account;

	public Uri AzureAccountPortalUri => providerTypePersistedObject.AccountPortalUri;

	public Uri AzureManagementPortalUri => providerTypePersistedObject.ManagementPortalUri;

	public AzureDeploymentManager(SPSite site)
	{
		if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps))
		{
			throw new NotImplementedException();
		}
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		this.site = site;
		providerTypePersistedObject = WindowsAzureAppHostingEnvironment.Local;
		if (providerTypePersistedObject == null)
		{
			ULS.SendTraceTag(4507780u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Can't find the WindowsAzureAppDeploymentSettings object.");
		}
	}

	public RemoteWebSiteAccount GetAzureAccount()
	{
		if (account == null)
		{
			account = new RemoteWebSiteAccount(SPServiceContext.GetContext(site));
		}
		return account;
	}

	public void SetSubscription(Guid subscription)
	{
		SPServiceContext context = SPServiceContext.GetContext(site);
		if (context == null)
		{
			ULS.SendTraceTag(4507781u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPServiceContext should not be null.");
			return;
		}
		SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
		if (local != null)
		{
			SPSiteSubscriptionIdentifier siteSubscriptionId = context.SiteSubscriptionId;
			SPSiteSubscription siteSubscription = SPFarm.Local.SiteSubscriptions[siteSubscriptionId];
			SPSiteSubscriptionPropertyCollection properties = local.GetProperties(siteSubscription);
			if (properties != null)
			{
				properties.SetValue("DefaultAzureSubscriptionId", subscription);
				properties.Update();
				return;
			}
			ULS.SendTraceTag(4507782u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Failed to retrieve properties for site subscription {0}.", context.SiteSubscriptionId.Id);
			throw new SPException(SPResource.GetString("SubscriptionSettingsNotConfigured"));
		}
		ULS.SendTraceTag(4507783u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App deployment requires the site subscription settings service to be running.");
		throw new SPException(SPResource.GetString("SubscriptionSettingsNotConfigured"));
	}
}
