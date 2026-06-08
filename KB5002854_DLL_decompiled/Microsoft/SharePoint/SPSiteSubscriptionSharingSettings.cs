using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPSiteSubscriptionSharingSettings
{
	internal delegate bool ValidateSharingSettingsCallback(out SharingSettingValidationResult validationResult);

	private const string SiteSubscriptionSharingSettingsCacheKeyPrefix = "Microsoft.SharePoint.SPSiteSubscriptionSharingSettings";

	[ThreadStatic]
	private static bool s_useTenantStoreCache;

	private SPSiteSubscription m_siteSubscription;

	private SPSiteSubscriptionSettings m_siteSubscriptionSettings;

	private string siteSubscriptionSharingSettingsCacheKey;

	private string m_whoCanShareAclsSetting = "";

	private string m_guestSharingGroupAclsSetting;

	private SPAcl<SPShareRights> m_guestSharingGroupAcls;

	private string m_allowSGsAccessToODBSetting;

	private List<string> m_allowSGsAccessToODBList;

	private int anonymousLinkExpirationInDays;

	private string anonymousLinksExpirationModifiedDateStringValue;

	private SharingLinkKind defaultLinkType;

	private SharingLinkKind fileAnonymousLinkPermission;

	private SharingLinkKind folderAnonymousLinkPermission;

	private SPCollaborationTypes collaborationType;

	private bool externalSharingTipsEnabled;

	private string externalSharingHelpLinkUrl;

	private bool preventExternalUsersFromResharing;

	private SharingState odbAccessRequestsSharingState;

	private bool requireAcceptingAccountMatchInvitedAccountEnabled;

	private bool? generateMobileFriendlyUrls;

	private bool ownerNotificationReshare;

	private bool ownerNotificationAccept;

	private bool ownerNotificationAnonymous;

	private bool emailAttestation;

	private TimeSpan emailAttestationReAuthTime;

	private bool emailAuthGuestsDisabled;

	private Role defaultLinkPermission;

	private int? externalUsersLimitPerEmailSharing;

	private int? externalSharingInvitationEmailsTenantOverride;

	private bool m_userAllowedByWhoCanShareSetting;

	private SPAcl<SPShareRights> m_whoCanShareAcls;

	private SharingState m_SharingState;

	private string SiteSubscriptionSharingSettingsCacheKey
	{
		get
		{
			if (siteSubscriptionSharingSettingsCacheKey == null)
			{
				siteSubscriptionSharingSettingsCacheKey = GetSiteSubscriptionSharingSettingsCacheKey(m_siteSubscription.Id.Id);
			}
			return siteSubscriptionSharingSettingsCacheKey;
		}
	}

	internal SPSiteSubscriptionSettings SiteSubscriptionSettings
	{
		get
		{
			if (s_useTenantStoreCache)
			{
				ULS.SendTraceTag(23131545u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSiteSubscriptionSharingSettings.SiteSubscriptionSettings: Start using tenant store cache sharing settings for site subscription: {0} in thread: {1}.", m_siteSubscription.Id.Id.ToString(), Thread.CurrentThread.ManagedThreadId);
				return SPSiteSubscriptionSettings.GetSettings(m_siteSubscription, useCachedValues: true);
			}
			EnsureInit();
			ULS.SendTraceTag(23131546u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSiteSubscriptionSharingSettings.SiteSubscriptionSettings: Start using per request cache sharing settings for site subscription: {0} in thread: {1}.", m_siteSubscription.Id.Id.ToString(), Thread.CurrentThread.ManagedThreadId);
			return m_siteSubscriptionSettings;
		}
	}

	internal string WhoCanShareAclsSetting
	{
		get
		{
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAWhoCanShareSetting))
			{
				m_whoCanShareAclsSetting = GetSiteSubscriptionProperty("WhoCanShareAllowList", "");
				ULS.SendTraceTag(19961373u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.WhoCanShareAclsSetting: who can share settings fetched for site subscription: {0}", m_siteSubscription.Id.Id.ToString());
			}
			return m_whoCanShareAclsSetting;
		}
	}

	internal string GuestSharingGroupAclsSetting
	{
		get
		{
			if (m_guestSharingGroupAclsSetting == null)
			{
				if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
				{
					m_guestSharingGroupAclsSetting = GetSiteSubscriptionProperty("GuestSharingGroupAllowList", "");
					ULS.SendTraceTag(22848389u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.GuestSharingGroupAclsSetting: guest sharing group settings fetched for site subscription: {0}", m_siteSubscription.Id.Id.ToString());
				}
				else
				{
					m_guestSharingGroupAclsSetting = "";
					ULS.SendTraceTag(22848390u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.GuestSharingGroupAclsSetting: flight TAGroupExternalSharingPolicy is not enabled, return default value for guest sharing group settings for site subscription: {0}", m_siteSubscription.Id.Id.ToString());
				}
			}
			return m_guestSharingGroupAclsSetting;
		}
	}

	internal SPAcl<SPShareRights> GuestSharingGroupAcls
	{
		get
		{
			if (m_guestSharingGroupAcls == null && !string.IsNullOrEmpty(GuestSharingGroupAclsSetting))
			{
				m_guestSharingGroupAcls = SPSharingUtility.GetAcls(GuestSharingGroupAclsSetting);
				ULS.SendTraceTag(22848391u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.GuestSharingGroupAcls: guest sharing group acls fetched for site subscription: {0}", m_siteSubscription.Id.Id.ToString());
			}
			return m_guestSharingGroupAcls;
		}
	}

	internal string AllowSGsAccessToODBSetting
	{
		get
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.AllowSelectUsersAccessToODBSetting, m_siteSubscription.Id))
			{
				m_allowSGsAccessToODBSetting = GetSiteSubscriptionProperty("AllowedSecurityGroupsForODBList", "");
				ULS.SendTraceTag(36235102u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.AllowSGsAccessToODBSetting: Allowed security groups access to ODB setting fetched for site subscription {0}.", m_siteSubscription.Id.Id.ToString());
			}
			return m_allowSGsAccessToODBSetting;
		}
	}

	internal List<string> AllowSGsAccessToODBList
	{
		get
		{
			if (!string.IsNullOrEmpty(AllowSGsAccessToODBSetting) && m_allowSGsAccessToODBList == null && VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.AllowSelectUsersAccessToODBSetting, m_siteSubscription.Id))
			{
				m_allowSGsAccessToODBList = JsonConvert.DeserializeObject<List<string>>(AllowSGsAccessToODBSetting);
				ULS.SendTraceTag(36235103u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "AllowSGsAccessToODBSetting: Updated list  of security group principals allowed access to ODB for site subscription: {0}.", m_siteSubscription.Id.Id.ToString());
			}
			return m_allowSGsAccessToODBList;
		}
	}

	internal int AnonymousLinkExpirationInDays
	{
		get
		{
			anonymousLinkExpirationInDays = GetSiteSubscriptionProperty("RequireAnonymousLinksExpireInDays", 0);
			if (!SPCollaborationTypesHelper.IsRequireAnonymousLinksExpireInDaysValid(anonymousLinkExpirationInDays))
			{
				return -1;
			}
			return anonymousLinkExpirationInDays;
		}
	}

	internal string AnonymousLinksExpirationModifiedDateStringValue
	{
		get
		{
			anonymousLinksExpirationModifiedDateStringValue = GetSiteSubscriptionProperty("AnonymousLinksExpirationModifiedDate", null);
			return anonymousLinksExpirationModifiedDateStringValue;
		}
	}

	internal DateTime AnonymousLinksExpirationModifiedDate
	{
		get
		{
			DateTime result = DateTime.UtcNow;
			if (string.IsNullOrWhiteSpace(AnonymousLinksExpirationModifiedDateStringValue) || !DateTime.TryParse(AnonymousLinksExpirationModifiedDateStringValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
			{
				result = DateTime.UtcNow;
			}
			return result;
		}
	}

	internal SharingLinkKind DefaultLinkType
	{
		get
		{
			defaultLinkType = GetSiteSubscriptionProperty("DefaultSharingLinkType", SharingLinkKind.Uninitialized);
			return defaultLinkType;
		}
	}

	internal SharingLinkKind FileAnonymousLinkPermission
	{
		get
		{
			fileAnonymousLinkPermission = GetSiteSubscriptionProperty("FileAnonymousLinkPermission", SharingLinkKind.AnonymousEdit);
			return fileAnonymousLinkPermission;
		}
	}

	internal SharingLinkKind FolderAnonymousLinkPermission
	{
		get
		{
			folderAnonymousLinkPermission = GetSiteSubscriptionProperty("FolderAnonymousLinkPermission", SharingLinkKind.AnonymousEdit);
			return folderAnonymousLinkPermission;
		}
	}

	internal SPCollaborationTypes CollaborationType
	{
		get
		{
			collaborationType = GetSiteSubscriptionProperty("CollaborationTypeKey", SPCollaborationTypes.None);
			return collaborationType;
		}
	}

	internal bool ExternalSharingTipsEnabled
	{
		get
		{
			externalSharingTipsEnabled = GetSiteSubscriptionProperty("ShowExternalSharingTips", defaultValue: false);
			return externalSharingTipsEnabled;
		}
	}

	internal string ExternalSharingHelpLinkUrl
	{
		get
		{
			externalSharingHelpLinkUrl = GetSiteSubscriptionProperty("ExternalSharingHelpLink", ExternalSharingHelpLinkUrlDefault);
			return externalSharingHelpLinkUrl;
		}
	}

	internal bool PreventExternalUsersFromResharing
	{
		get
		{
			preventExternalUsersFromResharing = GetSiteSubscriptionProperty("PreventExternalUsersFromResharing", defaultValue: false);
			return preventExternalUsersFromResharing;
		}
	}

	internal bool RequireAcceptingAccountMatchInvitedAccountEnabled
	{
		get
		{
			requireAcceptingAccountMatchInvitedAccountEnabled = GetSiteSubscriptionProperty("RequireAcceptingAccountMatchInvitedAccount", defaultValue: false);
			return requireAcceptingAccountMatchInvitedAccountEnabled;
		}
	}

	internal bool GenerateMobileFriendlyUrls
	{
		get
		{
			generateMobileFriendlyUrls = GetSiteSubscriptionProperty("GenerateMobileFriendlyUrls", defaultValue: true);
			return generateMobileFriendlyUrls.Value;
		}
	}

	public bool OwnerNotificationReshare
	{
		get
		{
			string text = null;
			text = GetSiteSubscriptionProperty("OwnerNotificationReshare", null);
			if (text == null)
			{
				ownerNotificationReshare = true;
			}
			else
			{
				ownerNotificationReshare = Convert.ToBoolean(text);
			}
			return ownerNotificationReshare;
		}
	}

	public bool OwnerNotificationAccept
	{
		get
		{
			string text = null;
			text = GetSiteSubscriptionProperty("OwnerNotificationAccept", null);
			if (text == null)
			{
				ownerNotificationAccept = true;
			}
			else
			{
				ownerNotificationAccept = Convert.ToBoolean(text);
			}
			return ownerNotificationAccept;
		}
	}

	public bool OwnerNotificationAnonymous
	{
		get
		{
			string text = null;
			text = GetSiteSubscriptionProperty("OwnerNotificationAnonymous", null);
			if (text == null)
			{
				ownerNotificationAnonymous = true;
			}
			else
			{
				ownerNotificationAnonymous = Convert.ToBoolean(text);
			}
			return ownerNotificationAnonymous;
		}
	}

	public bool EmailAttestationRequired
	{
		get
		{
			emailAttestation = GetSiteSubscriptionProperty("EmailAttestationRequired", defaultValue: false);
			return emailAttestation;
		}
	}

	public TimeSpan EmailAttestationReAuthTime
	{
		get
		{
			string siteSubscriptionProperty = GetSiteSubscriptionProperty("EmailAttestationReAuthTime", SPCollaborationTypesHelper.DefaultEmailAttestationTimeSpan);
			if (!TimeSpan.TryParse(siteSubscriptionProperty, out emailAttestationReAuthTime))
			{
				emailAttestationReAuthTime = TimeSpan.FromDays(30.0);
				ULS.SendTraceTag(23352079u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSiteSubscriptionSharingSettings.EmailAttestationReAuthTime: failed to parse stored TimeSpan. value: {0}", siteSubscriptionProperty);
			}
			return emailAttestationReAuthTime;
		}
	}

	public bool EmailAuthGuestsDisabled
	{
		get
		{
			emailAuthGuestsDisabled = GetSiteSubscriptionProperty("EmailAuthGuestsDisabled", defaultValue: false);
			return emailAuthGuestsDisabled;
		}
	}

	internal Role DefaultLinkPermission
	{
		get
		{
			defaultLinkPermission = GetSiteSubscriptionProperty("DefaultLinkPermission", Role.None);
			return defaultLinkPermission;
		}
	}

	internal int ExternalUsersLimitPerEmailSharing
	{
		get
		{
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle))
			{
				if (!externalUsersLimitPerEmailSharing.HasValue)
				{
					externalUsersLimitPerEmailSharing = GetSiteSubscriptionProperty("ExternalUsersLimitPerEmailSharing", 100);
				}
			}
			else
			{
				ULS.SendTraceTag(36487586u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSiteSubscriptionSharingSettings.ExternalUsersLimitPerEmailSharing: flight is not enabled yet.");
				externalUsersLimitPerEmailSharing = 0;
			}
			return externalUsersLimitPerEmailSharing.Value;
		}
		set
		{
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle))
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value should not be less than:" + 1);
				}
				SPCollaborationTypesHelper.SetSiteSubscriptionSetting(m_siteSubscription, "ExternalUsersLimitPerEmailSharing", value);
				ULS.SendTraceTag(36487587u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.ExternalUsersLimitPerEmailSharing: new value:{0} is set.", value);
			}
			else
			{
				ULS.SendTraceTag(36487616u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.ExternalUsersLimitPerEmailSharing: flight is not enabled yet.");
			}
		}
	}

	internal int ExternalSharingInvitationEmailsTenantOverride
	{
		get
		{
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle))
			{
				if (!externalSharingInvitationEmailsTenantOverride.HasValue)
				{
					externalSharingInvitationEmailsTenantOverride = GetSiteSubscriptionProperty("ExternalSharingInvitationEmailsTenantOverride", 0);
				}
			}
			else
			{
				ULS.SendTraceTag(36487617u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.ExternalSharingInvitationEmailsTenantOverride: flight is not enabled yet.");
				externalSharingInvitationEmailsTenantOverride = 0;
			}
			return externalSharingInvitationEmailsTenantOverride.Value;
		}
		set
		{
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle))
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value should not be less than:" + 1);
				}
				SPCollaborationTypesHelper.SetSiteSubscriptionSetting(m_siteSubscription, "ExternalSharingInvitationEmailsTenantOverride", value);
				ULS.SendTraceTag(36487618u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.ExternalSharingInvitationEmailsTenantOverride: new value:{0} is set.", value);
			}
			else
			{
				ULS.SendTraceTag(36487619u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.ExternalSharingInvitationEmailsTenantOverride: flight is not enabled yet.");
			}
		}
	}

	internal bool UserAllowedByWhoCanShareSetting
	{
		get
		{
			m_userAllowedByWhoCanShareSetting = SPSharingSettingsManager.IsCurrentUserAllowedByWhoCanShareSetting(m_siteSubscription);
			ULS.SendTraceTag(19961372u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.UserAllowedByWhoCanShareSetting: who can share setting allowed? {0} on site subscription:{1}", m_userAllowedByWhoCanShareSetting.ToString(), m_siteSubscription.Id.Id.ToString());
			return m_userAllowedByWhoCanShareSetting;
		}
	}

	internal SPAcl<SPShareRights> WhoCanShareAcls
	{
		get
		{
			if (!string.IsNullOrEmpty(WhoCanShareAclsSetting))
			{
				m_whoCanShareAcls = SPSharingUtility.GetAcls(WhoCanShareAclsSetting);
				ULS.SendTraceTag(19961374u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.WhoCanShareAcls: who can share acls fetched for site subscription: {0}", m_siteSubscription.Id.Id.ToString());
			}
			return m_whoCanShareAcls;
		}
	}

	internal static string ExternalSharingHelpLinkUrlDefault => string.Format(CultureInfo.InvariantCulture, "http://office.microsoft.com/{0}/redir/HA102894713.aspx", new object[1] { CultureInfo.CurrentUICulture.Name });

	public SPSiteSubscriptionSharingSettings(SPSiteSubscription siteSubscription)
	{
		if (siteSubscription == null)
		{
			ULS.SendTraceTag(19961371u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSiteSubscriptionSharingSettings: siteSubscription is null.");
			throw new ArgumentNullException("siteSubscription");
		}
		m_siteSubscription = siteSubscription;
	}

	internal SharingState GetODBAccessRequests(SPWeb web)
	{
		if (!SPKillSwitch.IsActivated(new Guid("35DB6F12-DF82-480F-B3C1-30B85F932C95"), "05/09/2017", "Sharing_ODBMCSKillSwitch"))
		{
			odbAccessRequestsSharingState = GetSiteSubscriptionProperty("ODBAccessRequests", SharingState.Unspecified);
		}
		else
		{
			odbAccessRequestsSharingState = SPSharingUtility.GetODBAccessRequestsStateFromTenantAdmin(web);
		}
		ULS.SendTraceTag(20316564u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.GetODBAccessRequests: State of property ODBAccessRequests: {0} for web: {1}", odbAccessRequestsSharingState.ToString(), web.ID.ToString());
		return odbAccessRequestsSharingState;
	}

	internal static bool ValidateWithTenantStoreCache(SPSharedObjectInfo sharedObjectInfo, out SharingSettingValidationResult result, ValidateSharingSettingsCallback callback, [CallerMemberName] string tag = "")
	{
		result = new SharingSettingValidationResult();
		if (sharedObjectInfo == null)
		{
			throw new ArgumentNullException("sharedObjectInfo");
		}
		Guid siteSubscriptionId = Guid.Empty;
		try
		{
			siteSubscriptionId = sharedObjectInfo.Site.SiteSubscription.Id.Id;
		}
		catch
		{
			ULS.SendTraceTag(23131547u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.ValidateWithTenantStoreCache: Can not get site subscription id.");
		}
		try
		{
			SwitchToTenantStoreCache(siteSubscriptionId, tag);
			return callback(out result);
		}
		catch
		{
			throw;
		}
		finally
		{
			RevertToRequestCache(siteSubscriptionId, tag);
		}
	}

	private void EnsureInit()
	{
		InitSettingsFromCache();
		if (m_siteSubscriptionSettings == null)
		{
			ULS.SendTraceTag(20523235u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.EnsureInit: site subscription settings: {0} is not in request cache.", m_siteSubscription.Id.Id.ToString());
			InitSettingsFromStore();
		}
		else
		{
			ULS.SendTraceTag(20525056u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSiteSubscriptionSharingSettings.EnsureInit: site subscription settings: {0} is retrieved from request cache.", m_siteSubscription.Id.Id.ToString());
		}
	}

	private void InitSettingsFromCache()
	{
		HttpContext current = HttpContext.Current;
		m_siteSubscriptionSettings = ((current == null) ? null : ((SPSiteSubscriptionSettings)current.Items[SiteSubscriptionSharingSettingsCacheKey]));
	}

	private void SetSettingsInCache()
	{
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			current.Items[SiteSubscriptionSharingSettingsCacheKey] = m_siteSubscriptionSettings;
			ULS.SendTraceTag(20525057u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.SetSettingsInCache: site subscription settings: {0} is set in request cache.", m_siteSubscription.Id.Id.ToString());
		}
		else
		{
			ULS.SendTraceTag(20525058u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.SetSettingsInCache: HttpContext is null.");
		}
	}

	private void InitSettingsFromStore()
	{
		m_siteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(m_siteSubscription, useCachedValues: false);
		SetSettingsInCache();
		ULS.SendTraceTag(20525059u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSiteSubscriptionSharingSettings.InitSettingsFromStore: site subscription settings: {0} retrieved from store.", m_siteSubscription.Id.Id.ToString());
	}

	internal static void ClearCache(Guid siteSubscriptionId)
	{
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			string text = GetSiteSubscriptionSharingSettingsCacheKey(siteSubscriptionId);
			if (!string.IsNullOrEmpty(text))
			{
				current.Items[text] = null;
				ULS.SendTraceTag(20592795u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.ClearCache: site subscription settings: {0} in request cache is cleared.", siteSubscriptionId.ToString());
			}
			else
			{
				ULS.SendTraceTag(20592796u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.ClearCache: cache key is not valid for tenant:{0}.", siteSubscriptionId.ToString());
			}
		}
		else
		{
			ULS.SendTraceTag(20592797u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.ClearCache: HttpContext is null.");
		}
	}

	private static string GetSiteSubscriptionSharingSettingsCacheKey(Guid siteSubscriptionId)
	{
		if (siteSubscriptionId == Guid.Empty)
		{
			ULS.SendTraceTag(20592798u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.GetSiteSubscriptionSharingSettingsCacheKey: siteSubscriptionId is empty guid. This should be on premise setup.");
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
		{
			"Microsoft.SharePoint.SPSiteSubscriptionSharingSettings",
			siteSubscriptionId.ToString("N")
		});
	}

	internal SharingState GetODBMembersCanShare(SPWeb web)
	{
		if (!SPKillSwitch.IsActivated(new Guid("30033CA9-21FA-41A7-A937-6822B077E669"), "05/09/2017", "Sharing_ODBARKillswitch"))
		{
			m_SharingState = GetSiteSubscriptionProperty("ODBMembersCanShare", SharingState.Unspecified);
		}
		else
		{
			m_SharingState = SPMembersCanShareUtility.GetODBMembersCanShareStateFromTenantAdmin(web);
		}
		ULS.SendTraceTag(20050648u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSiteSubscriptionSharingSettings.ODBMembersCanShare: State of property ODBMembersCanShare {0} for web {1}", m_SharingState.ToString(), web.ID.ToString());
		return m_SharingState;
	}

	private string GetSiteSubscriptionProperty(string propertyName, string defaultValue)
	{
		string value = defaultValue;
		if (!SiteSubscriptionSettings.TryGetProperty(propertyName, out value))
		{
			value = defaultValue;
			LogAbsentTenantSettingsProperty(propertyName);
		}
		else
		{
			LogTenantSettingsPropertyValue(propertyName, value);
		}
		return value;
	}

	private int GetSiteSubscriptionProperty(string propertyName, int defaultValue)
	{
		int value = defaultValue;
		if (!SiteSubscriptionSettings.TryGetProperty(propertyName, out value))
		{
			value = defaultValue;
			LogAbsentTenantSettingsProperty(propertyName);
		}
		else
		{
			LogTenantSettingsPropertyValue(propertyName, value);
		}
		return value;
	}

	private bool GetSiteSubscriptionProperty(string propertyName, bool defaultValue)
	{
		bool value = defaultValue;
		if (!SiteSubscriptionSettings.TryGetProperty(propertyName, out value))
		{
			value = defaultValue;
			LogAbsentTenantSettingsProperty(propertyName);
		}
		else
		{
			LogTenantSettingsPropertyValue(propertyName, value);
		}
		return value;
	}

	private T GetSiteSubscriptionProperty<T>(string propertyName, T defaultValue) where T : struct, IConvertible
	{
		T result = defaultValue;
		if (SiteSubscriptionSettings.TryGetProperty(propertyName, out string value))
		{
			if (!Enum.TryParse<T>(value, ignoreCase: true, out result))
			{
				string output = string.Format(CultureInfo.InvariantCulture, "The collaboration key {0} stored in Subscription property bag is not of String Type.", new object[1] { propertyName });
				ULS.SendTraceTag(20256671u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, output);
			}
			else
			{
				LogTenantSettingsPropertyValue(propertyName, value);
			}
		}
		else
		{
			LogAbsentTenantSettingsProperty(propertyName);
		}
		return result;
	}

	private static void LogAbsentTenantSettingsProperty(string propertyName)
	{
		string output = string.Format(CultureInfo.InvariantCulture, "'{0}' property in tenant cannot be retrieved, because the tenant settings don't exist, or property doesn't exist, or it's not of the intended type.", new object[1] { propertyName });
		ULS.SendTraceTag(20256672u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, output);
	}

	private static void LogTenantSettingsPropertyValue(string propertyName, object propertyValue)
	{
		string output = string.Format(CultureInfo.InvariantCulture, "'{0}' property in tenant is being retrieved as: {1}.", new object[2] { propertyName, propertyValue });
		ULS.SendTraceTag(20256673u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, output);
	}

	private static void SwitchToTenantStoreCache(Guid siteSubscriptionId, [CallerMemberName] string tag = "")
	{
		s_useTenantStoreCache = true;
		ULS.SendTraceTag(23131548u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.SwitchToTenantStoreCache: Switch to Tenant Store Cache for scenario: {0} in thread: {1}, site subscription:{2}.", (tag == null) ? "" : tag, Thread.CurrentThread.ManagedThreadId, siteSubscriptionId.ToString());
	}

	private static void RevertToRequestCache(Guid siteSubscriptionId, [CallerMemberName] string tag = "")
	{
		s_useTenantStoreCache = false;
		ULS.SendTraceTag(23131549u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSiteSubscriptionSharingSettings.RevertToRequestCache: Revert back to Request Cache for scenario: {0} in thread: {1}, site subscription:{2}.", (tag == null) ? "" : tag, Thread.CurrentThread.ManagedThreadId, siteSubscriptionId.ToString());
	}
}
