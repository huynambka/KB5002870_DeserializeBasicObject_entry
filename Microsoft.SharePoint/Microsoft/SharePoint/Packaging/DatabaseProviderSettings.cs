using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x020026D8 RID: 9944
	internal static class DatabaseProviderSettings
	{
		// Token: 0x06017F46 RID: 98118 RVA: 0x0090FBF0 File Offset: 0x0090DDF0
		public static bool IsEnabled(SPSiteSubscription siteSubscription)
		{
			bool flag;
			if (siteSubscription != null)
			{
				flag = SPTenantAdmin.CheckTenantIsAccessOn(siteSubscription);
				ULS.SendTraceTag(4485153U, DatabaseProviderSettings.ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsEnabled = '{0}'", new object[] { flag });
				if (!SPKillSwitch.IsActivated(new Guid("C4195099-826B-4688-897A-3A1EF97D9C0C"), "3/20/2018", "Access_DatabaseProviderSettings_BlockAppAccess") && flag && !DatabaseProviderSettings.IsExtended(siteSubscription))
				{
					bool flag2 = DatabaseProviderSettings.IsEngaged(siteSubscription);
					bool flag3 = DarkDeploymentUtility.IsFeatureEnabled(flag2 ? ExpFeatureId.AccessServicesBlockAppAccessEngaged : ExpFeatureId.AccessServicesBlockAppAccess, SPContext.Current, Guid.Empty);
					if (flag3)
					{
						flag = false;
						ULS.SendTraceTag(36705110U, DatabaseProviderSettings.ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsEnabled Overridden as 'False'. IsTenantEngaged:'{0}'", new object[] { flag2 });
					}
				}
			}
			else
			{
				flag = true;
				ULS.SendTraceTag(4485154U, DatabaseProviderSettings.ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsEnabled = '{0}'. Choosing default value since sitesubscription is null", new object[] { flag });
			}
			return flag;
		}

		// Token: 0x06017F47 RID: 98119 RVA: 0x0090FCE4 File Offset: 0x0090DEE4
		public static bool IsNewAppEnabled(SPSiteSubscription siteSubscription)
		{
			bool flag;
			if (siteSubscription != null)
			{
				flag = SPTenantAdmin.CheckCreateAccessAppEnabled(siteSubscription);
				ULS.SendTraceTag(22421649U, DatabaseProviderSettings.ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsNewAppEnabled = '{0}'", new object[] { flag });
			}
			else
			{
				flag = true;
				ULS.SendTraceTag(22421650U, DatabaseProviderSettings.ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsNewAppEnabled = '{0}'. Choosing default value since sitesubscription is null", new object[] { flag });
			}
			return flag;
		}

		// Token: 0x06017F48 RID: 98120 RVA: 0x0090FD50 File Offset: 0x0090DF50
		public static bool IsExtended(SPSiteSubscription siteSubscription)
		{
			bool flag;
			if (siteSubscription != null)
			{
				flag = !DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AccessServicesExtended, SPContext.Current, Guid.Empty) || SPTenantAdmin.CheckTenantIsAccessExtended(siteSubscription);
				ULS.SendTraceTag(36320640U, DatabaseProviderSettings.ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsExtended = '{0}'", new object[] { flag });
			}
			else
			{
				flag = true;
				ULS.SendTraceTag(36320641U, DatabaseProviderSettings.ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsExtended = '{0}'. Choosing default value since sitesubscription is null", new object[] { flag });
			}
			return flag;
		}

		// Token: 0x06017F49 RID: 98121 RVA: 0x0090FDD4 File Offset: 0x0090DFD4
		public static bool IsEngaged(SPSiteSubscription siteSubscription)
		{
			bool flag = false;
			if (siteSubscription != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
				if (settings == null || !settings.TryGetProperty("TenantIsAccessEngaged", out flag))
				{
					flag = false;
					ULS.SendTraceTag(36549597U, DatabaseProviderSettings.ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsEngaged. No property with key '{0}' in Site Subscription Settings. Choosing default value '{0}'", new object[] { "TenantIsAccessEngaged", flag });
				}
				else
				{
					ULS.SendTraceTag(36549598U, DatabaseProviderSettings.ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsEngaged. Loaded configuration Site Subscription Setting for Key:'{0}', Value:'{1}'", new object[] { "TenantIsAccessEngaged", flag });
				}
			}
			else
			{
				ULS.SendTraceTag(36549599U, DatabaseProviderSettings.ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsEngaged. Choosing default value '{0}' since sitesubscription is null", new object[] { flag });
			}
			return flag;
		}

		// Token: 0x0400F394 RID: 62356
		private static readonly ULSCatBase ULSCategory = ULSCat.msoulscat_WSS_AppDeployment;
	}
}
