using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000CDE RID: 3294
	internal sealed class AzureDeploymentManager
	{
		// Token: 0x06008D58 RID: 36184 RVA: 0x003E06CC File Offset: 0x003DE8CC
		public AzureDeploymentManager(SPSite site)
		{
			if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps, null))
			{
				throw new NotImplementedException();
			}
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			this.site = site;
			this.providerTypePersistedObject = WindowsAzureAppHostingEnvironment.Local;
			if (this.providerTypePersistedObject == null)
			{
				ULS.SendTraceTag(4507780U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Can't find the WindowsAzureAppDeploymentSettings object.");
			}
		}

		// Token: 0x06008D59 RID: 36185 RVA: 0x003E0733 File Offset: 0x003DE933
		public RemoteWebSiteAccount GetAzureAccount()
		{
			if (this.account == null)
			{
				this.account = new RemoteWebSiteAccount(SPServiceContext.GetContext(this.site));
			}
			return this.account;
		}

		// Token: 0x17002A51 RID: 10833
		// (get) Token: 0x06008D5A RID: 36186 RVA: 0x003E0759 File Offset: 0x003DE959
		public Uri AzureAccountPortalUri
		{
			get
			{
				return this.providerTypePersistedObject.AccountPortalUri;
			}
		}

		// Token: 0x17002A52 RID: 10834
		// (get) Token: 0x06008D5B RID: 36187 RVA: 0x003E0766 File Offset: 0x003DE966
		public Uri AzureManagementPortalUri
		{
			get
			{
				return this.providerTypePersistedObject.ManagementPortalUri;
			}
		}

		// Token: 0x06008D5C RID: 36188 RVA: 0x003E0774 File Offset: 0x003DE974
		public void SetSubscription(Guid subscription)
		{
			SPServiceContext context = SPServiceContext.GetContext(this.site);
			if (context == null)
			{
				ULS.SendTraceTag(4507781U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPServiceContext should not be null.");
				return;
			}
			SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
			if (local == null)
			{
				ULS.SendTraceTag(4507783U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App deployment requires the site subscription settings service to be running.");
				throw new SPException(SPResource.GetString("SubscriptionSettingsNotConfigured", new object[0]));
			}
			SPSiteSubscriptionIdentifier siteSubscriptionId = context.SiteSubscriptionId;
			SPSiteSubscription spsiteSubscription = SPFarm.Local.SiteSubscriptions[siteSubscriptionId];
			SPSiteSubscriptionPropertyCollection properties = local.GetProperties(spsiteSubscription);
			if (properties != null)
			{
				properties.SetValue("DefaultAzureSubscriptionId", subscription);
				properties.Update();
				return;
			}
			ULS.SendTraceTag(4507782U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Failed to retrieve properties for site subscription {0}.", new object[] { context.SiteSubscriptionId.Id });
			throw new SPException(SPResource.GetString("SubscriptionSettingsNotConfigured", new object[0]));
		}

		// Token: 0x04004F1A RID: 20250
		internal const string TenantSubscriptionIdKey = "DefaultAzureSubscriptionId";

		// Token: 0x04004F1B RID: 20251
		private SPSite site;

		// Token: 0x04004F1C RID: 20252
		private WindowsAzureAppHostingEnvironment providerTypePersistedObject;

		// Token: 0x04004F1D RID: 20253
		private RemoteWebSiteAccount account;
	}
}
