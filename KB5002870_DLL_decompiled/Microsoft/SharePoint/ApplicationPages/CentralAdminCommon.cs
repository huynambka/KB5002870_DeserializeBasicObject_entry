using System;
using System.Collections;
using System.Globalization;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.UserProfiles.Hybrid;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

internal static class CentralAdminCommon
{
	internal static class FeatureSP15MinimumVersion
	{
		internal static readonly Version HybridODB = new Version(15, 0, 4753, 1000);

		internal static readonly Version HybridSites = new Version(15, 0, 4753, 1000);

		internal static readonly Version HybridAppLauncher = new Version(15, 0, 4841, 1000);

		internal static readonly Version HybridB2B = new Version(15, 0, 4753, 1000);

		internal static readonly Version HybridAuditing = new Version(15, 9, 9999, 9999);

		internal static readonly Version HybridTaxonomy = new Version(15, 0, 4875, 1000);

		internal static readonly Version HybridSelfServiceSiteCreation = new Version(15, 0, 4907, 1000);

		internal static readonly Version HybridContentType = new Version(15, 0, 4937, 1000);

		internal static readonly Version HybridSearch = new Version(15, 0, 0, 0);

		internal static readonly Version HybridODBDefaultToCloud = new Version(15, 0, 4971, 1000);
	}

	internal static class FeatureSP16MinimumVersion
	{
		internal static readonly Version HybridODB = new Version(16, 0, 0, 0);

		internal static readonly Version HybridSites = new Version(16, 0, 0, 0);

		internal static readonly Version HybridAppLauncher = new Version(16, 0, 0, 0);

		internal static readonly Version HybridB2B = new Version(16, 0, 0, 0);

		internal static readonly Version HybridAuditing = new Version(16, 0, 4456, 1000);

		internal static readonly Version HybridTaxonomy = new Version(16, 0, 4456, 1000);

		internal static readonly Version HybridSelfServiceSiteCreation = new Version(16, 0, 4666, 1000);

		internal static readonly Version HybridContentType = new Version(16, 0, 4549, 1000);

		internal static readonly Version HybridSearch = new Version(16, 0, 0, 0);

		internal static readonly Version HybridODBDefaultToCloud = new Version(16, 0, 4690, 1000);
	}

	internal static class FeatureSP19MinimumVersion
	{
		internal static readonly Version HybridODB = new Version(16, 0, 10218, 10000);

		internal static readonly Version HybridSites = new Version(16, 0, 10218, 10000);

		internal static readonly Version HybridAppLauncher = new Version(16, 0, 10218, 10000);

		internal static readonly Version HybridB2B = new Version(16, 0, 10218, 10000);

		internal static readonly Version HybridAuditing = new Version(16, 9, 99999, 99999);

		internal static readonly Version HybridTaxonomy = new Version(16, 0, 10218, 10000);

		internal static readonly Version HybridSelfServiceSiteCreation = new Version(16, 0, 10218, 10000);

		internal static readonly Version HybridContentType = new Version(16, 0, 10218, 10000);

		internal static readonly Version HybridSearch = new Version(16, 0, 10218, 10000);

		internal static readonly Version HybridODBDefaultToCloud = new Version(16, 0, 10218, 10000);
	}

	internal const string Anchor_parentWindow = "<a href=\"{0}\" target='_top'>";

	internal const string Anchor_newWindow = "<a href=\"{0}\" target='_blank'>";

	internal const string ForwardLinkAnchor_parentWindow = "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">";

	internal const string ForwardLinkAnchor_newWindow = "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\" target='_blank'>";

	internal const string CloseAnchor = "</a>";

	internal const string BreakHtmlTag = "<br/>";

	internal const string LearnMoreSpoSitesLinkId = "842778";

	internal const string LearnMoreSpoExtranetSitesLinkId = "844785";

	private const string GlobalMySiteRedirectUrl = "/MySite.aspx?MySiteRedirect={0}&Source=SP";

	private static readonly Guid ODBDefaultToCloudKillSwitch = new Guid("fb6b6659-bc59-4968-b1f8-99141a992a53");

	internal static bool IsHybridConfigured()
	{
		SPServiceContext current = SPServiceContext.Current;
		if (current != (SPServiceContext)null)
		{
			ULS.SendTraceTag(25747867u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)50, "IsHybridConfigured: Checking for Hybrid configuration.");
			SPO365LinkSettings sPO365LinkSettings = null;
			try
			{
				HybridSettingsManager hybridSettingsManager = new HybridSettingsManager(current);
				sPO365LinkSettings = hybridSettingsManager.PersonalSiteLinkConfiguration;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25747868u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)50, "IsHybridConfigured: Cannot load Hybrid settings. Returning False. '{0}'", new object[1] { ex.Message });
				return false;
			}
			if (sPO365LinkSettings == null || string.IsNullOrEmpty(sPO365LinkSettings.MySiteHostUrl))
			{
				ULS.SendTraceTag(25747869u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)50, "IsHybridConfigured: Hybrid is not configured.");
				return false;
			}
			ULS.SendTraceTag(25747870u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)50, "IsHybridConfigured: Hybrid is configured.");
			return true;
		}
		return false;
	}

	internal static string HybridGetRemotePersonalSiteurl()
	{
		string result = string.Empty;
		UserProfile userProfile = null;
		try
		{
			userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25747871u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)50, "HybridGetRemotePersonalSiteurl: Cannot load User Profile. Returning Null. '{0}'", new object[1] { ex.Message });
			return null;
		}
		if (userProfile != null)
		{
			Uri hybridRemotePersonalSiteHostUrl = userProfile.HybridRemotePersonalSiteHostUrl;
			if (hybridRemotePersonalSiteHostUrl != null)
			{
				result = hybridRemotePersonalSiteHostUrl.ToString();
			}
		}
		else
		{
			ULS.SendTraceTag(25747872u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)10, "HybridGetRemotePersonalSiteurl: Profile not found for user");
		}
		return result;
	}

	internal static string HybridGetSpoUrl(string redirectTo)
	{
		string result = string.Empty;
		string text = HybridGetRemotePersonalSiteurl();
		if (!string.IsNullOrEmpty(text))
		{
			result = SPUrlUtility.CombineUrl(text, SPUrlUtility.CombineUrl(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, string.Format(CultureInfo.InvariantCulture, "/MySite.aspx?MySiteRedirect={0}&Source=SP", new object[1] { redirectTo })));
		}
		return result;
	}

	internal static bool OneDriveDefaultToCloudEnabled()
	{
		SPKillSwitch.IsActivated(ODBDefaultToCloudKillSwitch, "2/12/2018", "SOX_ODBDefaultToCloud");
		if (!IsHybridConfigured())
		{
			return false;
		}
		SPServiceContext current = SPServiceContext.Current;
		if (current != (SPServiceContext)null)
		{
			ULS.SendTraceTag(35136330u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)50, "OneDriveDefaultToCloudEnabled(): Checking for Hybrid configuration.");
			SPO365LinkSettings sPO365LinkSettings = null;
			try
			{
				HybridSettingsManager hybridSettingsManager = new HybridSettingsManager(current);
				sPO365LinkSettings = hybridSettingsManager.PersonalSiteLinkConfiguration;
				return sPO365LinkSettings.OnedriveDefaultToCloudEnabled;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35136331u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)50, "OneDriveDefaultToCloudEnabled(): Cannot load Hybrid settings. Returning False. '{0}'", new object[1] { ex.Message });
			}
		}
		return false;
	}

	internal static bool CheckServiceStatus(IEnumerable services, string serviceName, Type serviceType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (services != null)
		{
			foreach (SPPersistedObject service in services)
			{
				SPPersistedObject val = service;
				if (((object)val).GetType().Equals(serviceType) && (int)val.Status == 0)
				{
					return true;
				}
				ULS.SendTraceTag(35456206u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Runtime, (ULSTraceLevel)100, "{0} is not online.", new object[1] { serviceName });
			}
		}
		return false;
	}

	internal static bool IsHybridPrerequisitesMet()
	{
		SPKillSwitch.IsActivated(ODBDefaultToCloudKillSwitch, "2/12/2018", "SOX_ODBDefaultToCloud");
		try
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			if ((SPPersistedObject)(object)localOrThrow == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(35456207u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Runtime, (ULSTraceLevel)10, "Farm does not exist.");
				return false;
			}
			if (!localOrThrow.CurrentUserIsAdministrator())
			{
				ULS.SendTraceTag(35456208u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Runtime, (ULSTraceLevel)10, "Account is not farm administrator.");
				return false;
			}
			if (!IsMinVersionRequirementMet(localOrThrow.BuildVersion))
			{
				ULS.SendTraceTag(35456209u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Runtime, (ULSTraceLevel)10, "SharePoint farm version doesn't meet the minimum version requirements.");
				return false;
			}
			if (!IsAppManagementServiceInstanceOnline(localOrThrow))
			{
				ULS.SendTraceTag(35456210u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Runtime, (ULSTraceLevel)10, "AppManagementServiceInstance is not online.");
				return false;
			}
			if (!IsAppManagementServiceApplicationOnline(localOrThrow))
			{
				ULS.SendTraceTag(35456211u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Runtime, (ULSTraceLevel)10, "AppManagementServiceApplication is not online.");
				return false;
			}
			if (!IsAppManagementServiceApplicationProxyOnline(localOrThrow))
			{
				ULS.SendTraceTag(35456212u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Runtime, (ULSTraceLevel)10, "AppManagementServiceApplicationProxy is not online.");
				return false;
			}
			if (!IsUserProfileApplicationProxyOnline(localOrThrow))
			{
				ULS.SendTraceTag(35456213u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Runtime, (ULSTraceLevel)10, "UserProfileApplicationProxy is not online.");
				return false;
			}
			if (!IsSPO365LinkSettingsCmdletAccessible())
			{
				ULS.SendTraceTag(35456214u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Runtime, (ULSTraceLevel)10, "SPO365LinkSettings cmdlet is not accessible.");
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35456215u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "An exception occured while checking Hybrid prerequisites: {0}", new object[1] { ex.Message });
			return false;
		}
	}

	internal static bool IsMinVersionRequirementMet(Version spFarmVersion)
	{
		bool result = false;
		if (spFarmVersion != null)
		{
			if (spFarmVersion.Major == 15)
			{
				result = spFarmVersion >= FeatureSP15MinimumVersion.HybridODB || spFarmVersion >= FeatureSP15MinimumVersion.HybridSites || spFarmVersion >= FeatureSP15MinimumVersion.HybridAppLauncher || spFarmVersion >= FeatureSP15MinimumVersion.HybridB2B || spFarmVersion >= FeatureSP15MinimumVersion.HybridAuditing || spFarmVersion >= FeatureSP15MinimumVersion.HybridTaxonomy || spFarmVersion >= FeatureSP15MinimumVersion.HybridContentType || spFarmVersion >= FeatureSP15MinimumVersion.HybridSelfServiceSiteCreation || spFarmVersion >= FeatureSP15MinimumVersion.HybridSearch || spFarmVersion >= FeatureSP15MinimumVersion.HybridODBDefaultToCloud;
			}
			else if (spFarmVersion.Major == 16 && spFarmVersion.Build < 10000)
			{
				result = spFarmVersion >= FeatureSP16MinimumVersion.HybridODB || spFarmVersion >= FeatureSP16MinimumVersion.HybridSites || spFarmVersion >= FeatureSP16MinimumVersion.HybridAppLauncher || spFarmVersion >= FeatureSP16MinimumVersion.HybridB2B || spFarmVersion >= FeatureSP16MinimumVersion.HybridAuditing || spFarmVersion >= FeatureSP16MinimumVersion.HybridTaxonomy || spFarmVersion >= FeatureSP16MinimumVersion.HybridContentType || spFarmVersion >= FeatureSP16MinimumVersion.HybridSelfServiceSiteCreation || spFarmVersion >= FeatureSP16MinimumVersion.HybridSearch || spFarmVersion >= FeatureSP16MinimumVersion.HybridODBDefaultToCloud;
			}
			else if (spFarmVersion.Major == 16 && spFarmVersion.Build > 10000)
			{
				result = spFarmVersion >= FeatureSP19MinimumVersion.HybridODB || spFarmVersion >= FeatureSP19MinimumVersion.HybridSites || spFarmVersion >= FeatureSP19MinimumVersion.HybridAppLauncher || spFarmVersion >= FeatureSP19MinimumVersion.HybridB2B || spFarmVersion >= FeatureSP19MinimumVersion.HybridAuditing || spFarmVersion >= FeatureSP19MinimumVersion.HybridTaxonomy || spFarmVersion >= FeatureSP19MinimumVersion.HybridContentType || spFarmVersion >= FeatureSP19MinimumVersion.HybridSelfServiceSiteCreation || spFarmVersion >= FeatureSP19MinimumVersion.HybridSearch || spFarmVersion >= FeatureSP19MinimumVersion.HybridODBDefaultToCloud;
			}
		}
		return result;
	}

	internal static bool IsAppManagementServiceInstanceOnline(SPFarm farm)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)farm != (SPPersistedObject)null && farm.Servers != null)
		{
			foreach (SPServer item in (SPPersistedObjectCollection<SPServer>)(object)farm.Servers)
			{
				if ((SPPersistedObject)(object)item != (SPPersistedObject)null && (int)item.Role != 0)
				{
					SPServiceInstanceCollection serviceInstances = item.ServiceInstances;
					if (CheckServiceStatus((IEnumerable)serviceInstances, "App Management Service Instance", typeof(AppManagementServiceInstance)))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	internal static bool IsAppManagementServiceApplicationOnline(SPFarm farm)
	{
		if ((SPPersistedObject)(object)farm != (SPPersistedObject)null && farm.Services != null)
		{
			AppManagementService value = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<AppManagementService>();
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				SPServiceApplicationCollection applications = ((SPService)value).Applications;
				return CheckServiceStatus((IEnumerable)applications, "App Management Service Application", typeof(AppManagementServiceApplication));
			}
		}
		return false;
	}

	internal static bool IsAppManagementServiceApplicationProxyOnline(SPFarm farm)
	{
		if ((SPPersistedObject)(object)farm != (SPPersistedObject)null && farm.Services != null)
		{
			AppManagementServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<AppManagementServiceProxy>();
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				SPServiceApplicationProxyCollection applicationProxies = ((SPServiceProxy)value).ApplicationProxies;
				return CheckServiceStatus((IEnumerable)applicationProxies, "App Management Service Application Proxy", typeof(AppManagementServiceApplicationProxy));
			}
		}
		return false;
	}

	internal static bool IsUserProfileApplicationProxyOnline(SPFarm farm)
	{
		if ((SPPersistedObject)(object)farm != (SPPersistedObject)null && farm.ServiceProxies != null)
		{
			UserProfileServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)farm.ServiceProxies).GetValue<UserProfileServiceProxy>();
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				UserProfileApplicationProxyCollection applicationProxies = value.ApplicationProxies;
				return CheckServiceStatus((IEnumerable)(object)applicationProxies, "User Profile Application Proxy", typeof(UserProfileApplicationProxy));
			}
		}
		return false;
	}

	internal static bool IsSPO365LinkSettingsCmdletAccessible()
	{
		SPO365LinkSettings sPO365LinkSettings = null;
		try
		{
			HybridSettingsManager hybridSettingsManager = new HybridSettingsManager();
			sPO365LinkSettings = hybridSettingsManager.PersonalSiteLinkConfiguration;
			if (sPO365LinkSettings != null)
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35456216u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebControls, (ULSTraceLevel)50, "isSPO365LinkSettingsCmdletAccessible: Cannot load Hybrid settings. Returning False. '{0}'", new object[1] { ex.Message });
			return false;
		}
		return false;
	}
}
