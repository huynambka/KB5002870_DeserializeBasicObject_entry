using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPSiteSubscriptionCache
{
	private SPWeb m_web;

	private ulong m_cacheFlags;

	private int m_cacheAgeMinutes = -1;

	private bool m_isTenantStore;

	private static readonly Guid ReadOnlyIntentBypassSaveFlagsToDatabase = new Guid("6f01f972-04fc-44dc-9415-b49463988cf2");

	internal static readonly Guid SPCollaborationTypesHelperForNonAdminCodePathsKillSwitch = new Guid("5d1f79eb-eb48-4668-83ac-84154ca166a4");

	internal static Guid KillDefaultPoundPercentKeyId = new Guid("44fdf45b-fdde-4d5f-a455-9c9d00e2824f");

	internal bool IsEnabled
	{
		get
		{
			if (IsEnabledCore && m_cacheAgeMinutes != -1)
			{
				return m_web.Site.SiteSubscription != null;
			}
			return false;
		}
	}

	private bool IsEnabledCore => m_web.Site.ContentDatabase.SupportsSubSettingsCache;

	internal bool RoamingAppsEnabled => (m_cacheFlags & 1) != 0;

	internal bool ExcludeOfflineClient
	{
		get
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableTenantLevelClientSyncFlag))
			{
				return (m_cacheFlags & 8) != 0;
			}
			return false;
		}
	}

	internal bool CheckDomainJoined => (m_cacheFlags & 0x20) != 0;

	internal bool OptOutOfGrooveBlock => (m_cacheFlags & 0x200) != 0;

	internal bool OptOutOfGrooveSoftBlock => (m_cacheFlags & 0x80000) != 0;

	internal bool PermissiveBrowserFileHandlingOverride => (m_cacheFlags & 0x1000000) != 0;

	internal bool DisallowInfectedFileDownload => (m_cacheFlags & 0x10000000) != 0;

	internal bool InfoPathFormBrowserDisabled => (m_cacheFlags & 0x10) != 0;

	internal bool ThirdPartyMdmEnabled => (m_cacheFlags & 0x40) != 0;

	internal bool OfficeClientADALDisabled => (m_cacheFlags & 0x80) != 0;

	internal bool BlockMsoFbaAndIdcrlChallenges => (m_cacheFlags & 0x400) != 0;

	internal bool OptOutObjectCachePerRequest => (m_cacheFlags & 0x100) != 0;

	internal bool TenantHoldEnabled => (m_cacheFlags & 0x40000) != 0;

	internal bool IsYammerEnabled => (m_cacheFlags & 0x800) != 0;

	internal bool IsIRMEnabledForSiteSubscription => (m_cacheFlags & 0x1000) != 0;

	internal bool TenantSyncExtensionExclusionEnabled => (m_cacheFlags & 0x2000) != 0;

	internal bool SPListNewUXOff => (m_cacheFlags & 0x4000) != 0;

	internal bool PreviewFeaturesEnabled => (m_cacheFlags & 0x200000) != 0;

	internal bool TenantTagPolicyEnabled => (m_cacheFlags & 0x8000) != 0;

	internal bool HideSyncButtonOnODB => (m_cacheFlags & 0x10000) != 0;

	internal bool ShowNGSCDialogForSyncOnODB => (m_cacheFlags & 0x20000) != 0;

	internal bool ShowNGSCDialogForSyncOnTS => (m_cacheFlags & 0x4000000) != 0;

	internal bool HideSyncSectionForTenant => (m_cacheFlags & 0x8000000) != 0;

	internal bool SitePagesEnabled => (m_cacheFlags & 0x100000) != 0;

	internal bool PoundPercentEnabled => (m_cacheFlags & 0x400000) != 0;

	internal bool NoScriptPolicySet => (m_cacheFlags & 0x800000) != 0;

	internal bool DisableReportProblemDialog => (m_cacheFlags & 0x2000000) != 0;

	internal bool NewSubsiteInModernOff => (m_cacheFlags & 0x20000000) != 0;

	internal SPTenantAdmin.ReleaseTrack ReleaseTrack
	{
		get
		{
			if ((m_cacheFlags & 2) != 0)
			{
				return SPTenantAdmin.ReleaseTrack.FirstRelease;
			}
			return SPTenantAdmin.ReleaseTrack.Default;
		}
	}

	internal SPSiteSubscriptionCache(SPWeb web, ulong cacheFlags, int cacheAgeMinutes, bool isTenantStore)
	{
		m_web = web;
		m_cacheFlags = cacheFlags;
		m_cacheAgeMinutes = cacheAgeMinutes;
		m_isTenantStore = isTenantStore;
	}

	internal void EnsureCache()
	{
		if (!IsEnabledCore)
		{
			return;
		}
		bool flag = false;
		double totalMinutes = m_web.Site.WebApplication.WebService.SiteSubscriptionCacheRefreshInterval.TotalMinutes;
		bool flag2 = m_cacheAgeMinutes == -1 || (double)m_cacheAgeMinutes > totalMinutes;
		ULS.SendTraceTag(5017873u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "For web '{0}' the sub settings were cached {1} minutes ago with value 0x{2}. The service's refresh interval is {3} minutes.", m_web.Url, m_cacheAgeMinutes, m_cacheFlags.ToString("X", CultureInfo.InvariantCulture), (totalMinutes + 1.0).ToString(CultureInfo.InvariantCulture));
		SPSite site = m_web.Site;
		bool flag3 = (site.Flags & SPSite.BitField.readOnlyLock) != 0;
		ULS.SendTraceTag(5017874u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Web '" + m_web.Url + "' is " + (flag3 ? string.Empty : "not") + " in a read-only state.");
		bool flag4 = false;
		if (!SPKillSwitch.IsActivated(ReadOnlyIntentBypassSaveFlagsToDatabase, "9/7/2017", "ReadOnlyIntentBypassSaveFlagsToDatabase"))
		{
			flag4 = site.ReadOnlyIntent;
			ULS.SendTraceTag(24666531u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Web {0} has been opened with ReadOnlyIntent = {1}", m_web.Url, site.ReadOnlyIntent.ToString());
		}
		bool flag5 = site.SiteSubscription != null;
		if (flag5)
		{
			ULS.SendTraceTag(6919184u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Web '{0}' has a subscription with id {1}.", m_web.Url, site.SiteSubscription.Id.Id);
			if (SPSiteMaster.ShouldIgnoreSiteMasterSubscriptionSettings())
			{
				flag = site.SiteSubscription.Id.Id == SPSiteMaster.SiteMasterSubscriptionId;
			}
		}
		else
		{
			ULS.SendTraceTag(6919185u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Web '{0}' has NO subscription", m_web.Url);
		}
		ULS.SendTraceTag(5601096u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Web '" + m_web.Url + "' is " + (m_isTenantStore ? string.Empty : "not") + " a tenant store.");
		if (flag)
		{
			ULS.SendTraceTag(19800922u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Web '" + m_web.Url + "' is a site master.");
		}
		else
		{
			ULS.SendTraceTag(19800923u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Web '" + m_web.Url + "' is not a site master.");
		}
		if (flag2 && !flag4 && !flag3 && flag5 && !m_isTenantStore && (!flag || !SPSiteMaster.ShouldIgnoreSiteMasterSubscriptionSettings()))
		{
			ulong cacheFlags = 0uL;
			if (FGetFlagsFromSubSettingsService(out cacheFlags))
			{
				SaveFlagsToDatabase(cacheFlags);
			}
		}
	}

	private bool FGetFlagsFromSubSettingsService(out ulong cacheFlags)
	{
		cacheFlags = 0uL;
		bool result = false;
		if (m_web.Site.SiteSubscription != null)
		{
			try
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(m_web.Site.SiteSubscription);
				if (settings != null)
				{
					bool value = false;
					cacheFlags = m_cacheFlags;
					if (settings.TryGetProperty("RoamApps", out value))
					{
						if (value)
						{
							cacheFlags |= 1uL;
						}
						else
						{
							cacheFlags &= 18446744073709551614uL;
						}
					}
					else
					{
						cacheFlags |= 1uL;
					}
					using (SPTenantStore sPTenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(m_web.Site.SiteSubscription.Id.Id, useTenantStoreCache: true))
					{
						if (sPTenantStore != null)
						{
							SPTenantAdmin.ReleaseTrack releaseTrack = SPTenantAdmin.GetReleaseTrack(sPTenantStore);
							if (releaseTrack == SPTenantAdmin.ReleaseTrack.FirstRelease)
							{
								cacheFlags |= 2uL;
							}
							else
							{
								cacheFlags &= 18446744073709551613uL;
							}
						}
					}
					value = false;
					if (settings.TryGetProperty("ExcludeOfflineClientSync", out value))
					{
						if (value)
						{
							cacheFlags |= 8uL;
						}
						else
						{
							cacheFlags &= 18446744073709551607uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073709551607uL;
					}
					value = false;
					if (settings.TryGetProperty("OptOutOfGrooveBlock", out value))
					{
						if (value)
						{
							cacheFlags |= 512uL;
						}
						else
						{
							cacheFlags &= 18446744073709551103uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073709551103uL;
					}
					value = false;
					if (settings.TryGetProperty("OptOutOfGrooveSoftBlock", out value))
					{
						if (value)
						{
							cacheFlags |= 524288uL;
						}
						else
						{
							cacheFlags &= 18446744073709027327uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073709027327uL;
					}
					value = false;
					if (settings.TryGetProperty("PermissiveBrowserFileHandlingOverride", out value))
					{
						if (value)
						{
							cacheFlags |= 16777216uL;
						}
						else
						{
							cacheFlags &= 18446744073692774399uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073692774399uL;
					}
					value = false;
					if (settings.TryGetProperty("DisallowInfectedFileDownload", out value))
					{
						if (value)
						{
							cacheFlags |= 268435456uL;
						}
						else
						{
							cacheFlags &= 18446744073441116159uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073441116159uL;
					}
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AccessDeprecateIPFS))
					{
						bool value2 = true;
						if (!settings.TryGetProperty("InfoPath_AllowUserFormBrowser_Enabling", out value2))
						{
							value2 = true;
						}
						if (value2)
						{
							cacheFlags &= 18446744073709551599uL;
						}
						else
						{
							cacheFlags |= 16uL;
						}
					}
					value = false;
					if (settings.TryGetProperty("RestrictUnmanagedSyncClientForTenant", out value))
					{
						if (value)
						{
							cacheFlags |= 32uL;
						}
						else
						{
							cacheFlags &= 18446744073709551583uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073709551583uL;
					}
					value = false;
					if (settings.TryGetProperty("ThirdPartyMdmEnabled", out value))
					{
						if (value)
						{
							cacheFlags |= 64uL;
						}
						else
						{
							cacheFlags &= 18446744073709551551uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073709551551uL;
					}
					value = false;
					if (settings.TryGetProperty("OptOutObjectCachePerRequest", out value))
					{
						if (value)
						{
							cacheFlags |= 256uL;
						}
						else
						{
							cacheFlags &= 18446744073709551359uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073709551359uL;
					}
					value = false;
					if (settings.TryGetProperty("DisableReportProblemDialog", out value))
					{
						if (value)
						{
							cacheFlags |= 33554432uL;
						}
						else
						{
							cacheFlags &= 18446744073675997183uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073675997183uL;
					}
					string value3 = null;
					if (settings.TryGetProperty("TenantHolds", out value3))
					{
						if (!string.IsNullOrEmpty(value3))
						{
							cacheFlags |= 262144uL;
						}
						else
						{
							cacheFlags &= 18446744073709289471uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073709289471uL;
					}
					value = false;
					if (settings.TryGetProperty("TenantSyncExtensionExclusionEnabled", out value))
					{
						if (value)
						{
							cacheFlags |= 8192uL;
						}
						else
						{
							cacheFlags &= 18446744073709543423uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073709543423uL;
					}
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOfficeClientADAL))
					{
						value = false;
						if (settings.TryGetProperty("OfficeClientADALDisabled", out value))
						{
							ULS.SendTraceTag(7680461u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found OfficeClientADALDisabled Property. Value: '{0}'", value);
							if (value)
							{
								cacheFlags |= 128uL;
							}
							else
							{
								cacheFlags &= 18446744073709551487uL;
							}
						}
						else
						{
							ULS.SendTraceTag(7680462u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Can't find OfficeClientADALDisabled Property");
							cacheFlags &= 18446744073709551487uL;
						}
					}
					value = false;
					if (settings.TryGetProperty("SPO-BlockMsoFbaAndIdcrlChallenges", out value))
					{
						if (value)
						{
							cacheFlags |= 1024uL;
						}
						else
						{
							cacheFlags &= 18446744073709550591uL;
						}
					}
					else
					{
						ULS.SendTraceTag(9189008u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Can't find SSS property: '{0}'.", "SPO-BlockMsoFbaAndIdcrlChallenges");
						cacheFlags &= 18446744073709550591uL;
					}
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NewsfeedOffByDefault))
					{
						value = false;
						if (settings.TryGetProperty("YammerEnabled", out value))
						{
							if (value)
							{
								cacheFlags |= 2048uL;
							}
							else
							{
								cacheFlags &= 18446744073709549567uL;
							}
						}
						else
						{
							ULS.SendTraceTag(9266779u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Can't find YammerSwitch property: '{0}'.", "YammerEnabled");
							cacheFlags &= 18446744073709549567uL;
						}
					}
					string value4 = null;
					if (settings.TryGetProperty("IrmServerUrl", out value4))
					{
						ULS.SendTraceTag(16778753u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Found IrmServerUrl Property. Value: '{0}'", value4);
						if (!string.IsNullOrEmpty(value4))
						{
							cacheFlags |= 4096uL;
						}
						else
						{
							cacheFlags &= 18446744073709547519uL;
						}
					}
					else
					{
						ULS.SendTraceTag(16778754u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Can't find SSS property: '{0}'.", "IrmServerUrl");
						cacheFlags &= 18446744073709547519uL;
					}
					value = false;
					if (settings.TryGetProperty("SPListNewUXOff", out value))
					{
						if (value)
						{
							cacheFlags |= 16384uL;
						}
						else
						{
							cacheFlags &= 18446744073709535231uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073709535231uL;
					}
					value = false;
					bool value5 = false;
					if (!settings.TryGetProperty("AutoDisablePreviewFeatures", out value5))
					{
						value5 = false;
					}
					if (!value5)
					{
						bool value6 = false;
						if (!settings.TryGetProperty("TenantPreview", out value6))
						{
							value6 = true;
						}
						value = value6;
					}
					if (value)
					{
						cacheFlags |= 2097152uL;
					}
					else
					{
						cacheFlags &= 18446744073707454463uL;
					}
					string value7 = null;
					if (settings.TryGetProperty("TenantComplianceSetting", out value7) && !string.IsNullOrEmpty(value7))
					{
						cacheFlags |= 32768uL;
					}
					value = false;
					if (settings.TryGetProperty("HideSyncButtonOnODB", out value))
					{
						if (value)
						{
							cacheFlags |= 65536uL;
						}
						else
						{
							cacheFlags &= 18446744073709486079uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073709486079uL;
					}
					value = false;
					if (settings.TryGetProperty("ShowNGSCDialogForSyncOnODB", out value))
					{
						if (value)
						{
							cacheFlags |= 131072uL;
						}
						else
						{
							cacheFlags &= 18446744073709420543uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073709420543uL;
					}
					value = false;
					if (settings.TryGetProperty("ShowNGSCDialogForSyncOnTS", out value))
					{
						if (value)
						{
							cacheFlags |= 67108864uL;
						}
						else
						{
							cacheFlags &= 18446744073642442751uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073642442751uL;
					}
					value = false;
					if (settings.TryGetProperty("HideSyncSectionForTenant", out value))
					{
						if (value)
						{
							cacheFlags |= 134217728uL;
						}
						else
						{
							cacheFlags &= 18446744073575333887uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073575333887uL;
					}
					if (m_web.Site.SiteSubscription.IsSitePagesEnabledOnSiteSubscription())
					{
						cacheFlags |= 1048576uL;
					}
					else
					{
						cacheFlags &= 18446744073708503039uL;
					}
					bool defaultValue = (SPKillSwitch.IsActivated(KillDefaultPoundPercentKeyId, "1/9/2018", "SNAP_DefaultPoundPercentKey") ? VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.NoPreferenceAllowsPoundPercent, m_web.Site.SiteSubscription) : m_web.Site.WebApplication.AllowSpecialCharactersInFileFolderNames);
					SetSubscriptionCacheFlag(settings, "PoundPercent", (SubSettingsCache)4194304, ref cacheFlags, defaultValue);
					if (!SPKillSwitch.IsActivated(SPCollaborationTypesHelperForNonAdminCodePathsKillSwitch, "05/04/2017", "SPCollaborationTypesHelperForNonAdminCodePathsKillSwitch"))
					{
						if (SPCollaborationTypesHelper.GetNoACPForKnownSite(settings, "SSSCNoACP") != NoACP.NotTenantControlled && SPCollaborationTypesHelper.GetTenantNoACPForPrefix(settings, m_web.Site.SiteSubscription, "personal") != NoACP.NotTenantControlled)
						{
							cacheFlags |= 8388608uL;
						}
						else
						{
							cacheFlags &= 18446744073701163007uL;
						}
					}
					else if (SPCollaborationTypesHelper.GetNoACPForKnownSite(m_web.Site.SiteSubscription, "SSSCNoACP") != NoACP.NotTenantControlled && SPCollaborationTypesHelper.GetTenantNoACPForPrefix(m_web.Site.SiteSubscription, "personal") != NoACP.NotTenantControlled)
					{
						cacheFlags |= 8388608uL;
					}
					else
					{
						cacheFlags &= 18446744073701163007uL;
					}
					value = false;
					if (settings.TryGetProperty("NewSubsiteInModernOff", out value))
					{
						if (value)
						{
							cacheFlags |= 536870912uL;
						}
						else
						{
							cacheFlags &= 18446744073172680703uL;
						}
					}
					else
					{
						cacheFlags &= 18446744073172680703uL;
					}
					ULS.SendTraceTag(5017876u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Called the subscription settings service and cached flags 0x{0} for subscription {1}", cacheFlags.ToString("X", CultureInfo.InvariantCulture), m_web.Site.SiteSubscription.Id.Id);
					result = true;
				}
				else
				{
					ULS.SendTraceTag(5017877u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "We got a null getting the subscription settings for subscription: {0}", m_web.Site.SiteSubscription.Id.Id);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5017878u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Calling the subscription settings service failed in a bad way. Site: {0} Subscription: {1} - {2}", m_web.Site.ID, m_web.Site.SiteSubscription.Id.Id, ex.ToString());
			}
		}
		else
		{
			ULS.SendTraceTag(5017879u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The site subscription is null. How did we here?");
		}
		return result;
	}

	private static void SetSubscriptionCacheFlag(SPSiteSubscriptionSettings settings, string key, SubSettingsCache subSetting, ref ulong cacheFlags)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		bool value = false;
		ulong num = (ulong)(long)subSetting;
		if (settings.TryGetProperty(key, out value))
		{
			if (value)
			{
				cacheFlags |= num;
			}
			else
			{
				cacheFlags &= ~num;
			}
		}
		else
		{
			cacheFlags &= ~num;
			ULS.SendTraceTag(20066577u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Can't find Property: '{0}'", key);
		}
	}

	private static void SetSubscriptionCacheFlag(SPSiteSubscriptionSettings settings, string key, SubSettingsCache subSetting, ref ulong cacheFlags, bool defaultValue)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		bool value = defaultValue;
		ulong num = (ulong)(long)subSetting;
		if (!settings.TryGetProperty(key, out value))
		{
			value = defaultValue;
			ULS.SendTraceTag(24994701u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Can't find Property: '{0}'", key);
		}
		if (value)
		{
			cacheFlags |= num;
		}
		else
		{
			cacheFlags &= ~num;
		}
	}

	private void SaveFlagsToDatabase(ulong cacheFlags)
	{
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SaveSubSettingsCache(m_web.Site.ID, (long)cacheFlags);
			m_web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue == 0)
			{
				ULS.SendTraceTag(5017880u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Success calling proc_SaveSubSettingsCache site: {0} cache: 0x{1}", m_web.Site.ID, cacheFlags.ToString("X", CultureInfo.InvariantCulture));
			}
			else
			{
				ULS.SendTraceTag(5017881u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed calling proc_SaveSubSettingsCache site: {0} cache: 0x{1} ReturnValue: {2}", m_web.Site.ID, cacheFlags.ToString("X", CultureInfo.InvariantCulture), sPSqlCommand.ReturnValue);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5017882u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed updating sub settings cache for site: {0} cache: 0x{1} - {2}", m_web.Site.ID, cacheFlags.ToString("X", CultureInfo.InvariantCulture), ex.ToString());
		}
		m_cacheFlags = cacheFlags;
		m_cacheAgeMinutes = 0;
	}
}
