using System;
using Microsoft.Office.Access.Services;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server;

internal static class DatabaseProviderSettings
{
	private static readonly ULSCatBase ULSCategory = ULSCat.msoulscat_ACCSRV_Host;

	public static bool IsEnabled(SPSiteSubscription siteSubscription)
	{
		bool flag;
		if (siteSubscription != null)
		{
			using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.WFE, "CheckTenantIsAccessOn"))
			{
				flag = SPTenantAdmin.CheckTenantIsAccessOn(siteSubscription);
				monitoredScopeToLogResponseData.AppendNote("Is Access On: " + flag);
			}
			ULS.SendTraceTag(4485153u, ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsEnabled = '{0}'", flag);
			if (!SPKillSwitch.IsActivated(new Guid("C4195099-826B-4688-897A-3A1EF97D9C0C"), "3/20/2018", "Access_DatabaseProviderSettings_BlockAppAccess") && flag && !IsExtended(siteSubscription))
			{
				bool flag2 = IsEngaged(siteSubscription);
				if (new AccessFeature(flag2 ? AccessFeatureId.AccessServicesBlockAppAccessEngaged : AccessFeatureId.AccessServicesBlockAppAccess).IsFeatureFlighted())
				{
					flag = false;
					ULS.SendTraceTag(36705110u, ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsEnabled Overridden as 'False'. IsTenantEngaged:'{0}'", flag2);
				}
			}
		}
		else
		{
			flag = true;
			ULS.SendTraceTag(4485154u, ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsEnabled = '{0}'. Choosing default value since sitesubscription is null", flag);
		}
		return flag;
	}

	public static bool IsNewAppEnabled(SPSiteSubscription siteSubscription)
	{
		bool flag;
		if (siteSubscription != null)
		{
			using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.WFE, "CheckCreateAccessAppEnabled"))
			{
				flag = SPTenantAdmin.CheckCreateAccessAppEnabled(siteSubscription);
				monitoredScopeToLogResponseData.AppendNote("Is Access App Enabled: " + flag);
			}
			ULS.SendTraceTag(22421649u, ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsNewAppEnabled = '{0}'", flag);
		}
		else
		{
			flag = true;
			ULS.SendTraceTag(22421650u, ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsNewAppEnabled = '{0}'. Choosing default value since sitesubscription is null", flag);
		}
		return flag;
	}

	public static bool IsExtended(SPSiteSubscription siteSubscription)
	{
		bool flag;
		if (siteSubscription != null)
		{
			flag = !new AccessFeature(AccessFeatureId.AccessServicesExtended).IsFeatureFlighted() || SPTenantAdmin.CheckTenantIsAccessExtended(siteSubscription);
			ULS.SendTraceTag(36320640u, ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsExtended = '{0}'", flag);
		}
		else
		{
			flag = true;
			ULS.SendTraceTag(36320641u, ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsExtended = '{0}'. Choosing default value since sitesubscription is null", flag);
		}
		return flag;
	}

	public static bool IsEngaged(SPSiteSubscription siteSubscription)
	{
		bool flag = false;
		if (siteSubscription != null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			if (settings == null || !settings.TryGetProperty("TenantIsAccessEngaged", ref flag))
			{
				flag = false;
				ULS.SendTraceTag(36549597u, ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsEngaged. No property with key '{0}' in Site Subscription Settings. Choosing default value '{0}'", "TenantIsAccessEngaged", flag);
			}
			else
			{
				ULS.SendTraceTag(36549598u, ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsEngaged. Loaded configuration Site Subscription Setting for Key:'{0}', Value:'{1}'", "TenantIsAccessEngaged", flag);
			}
		}
		else
		{
			ULS.SendTraceTag(36549599u, ULSCategory, ULSTraceLevel.Medium, "DatabaseProviderSettings.IsEngaged. Choosing default value '{0}' since sitesubscription is null", flag);
		}
		return flag;
	}
}
