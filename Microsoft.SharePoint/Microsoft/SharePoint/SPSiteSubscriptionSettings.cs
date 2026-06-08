using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F0D RID: 7949
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteSubscriptionSettings
	{
		// Token: 0x06013B54 RID: 80724 RVA: 0x007A3BEF File Offset: 0x007A1DEF
		internal static void ThrowIfCriticalPropertyEmpty(Guid siteSubscriptionId, string propertyName, object propertyValue, object propertyOldValue, Type propertyType)
		{
		}

		// Token: 0x06013B55 RID: 80725 RVA: 0x007A3BF1 File Offset: 0x007A1DF1
		public static SPSiteSubscriptionSettings GetSettings(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			return SPSiteSubscriptionSettings.GetSettings(serviceContext.SiteSubscriptionId);
		}

		// Token: 0x06013B56 RID: 80726 RVA: 0x007A3C12 File Offset: 0x007A1E12
		public static SPSiteSubscriptionSettings GetSettings(SPSiteSubscription siteSubscription)
		{
			if (siteSubscription == null)
			{
				throw new ArgumentNullException("siteSubscription");
			}
			return SPSiteSubscriptionSettings.GetSettings(siteSubscription.Id);
		}

		// Token: 0x06013B57 RID: 80727 RVA: 0x007A3C30 File Offset: 0x007A1E30
		internal static SPSiteSubscriptionSettings GetSettings(SPSiteSubscriptionIdentifier siteSubscriptionId)
		{
			SPSiteSubscriptionSettings spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetCachedSettings(siteSubscriptionId);
			if (spsiteSubscriptionSettings == null)
			{
				spsiteSubscriptionSettings = new SPSiteSubscriptionSettings(siteSubscriptionId, SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting.UnAssigned, SPTenantStore.propertyCacheTTLInMin);
				SPSiteSubscriptionSettings.SetCachedSettings(siteSubscriptionId, spsiteSubscriptionSettings);
			}
			return spsiteSubscriptionSettings;
		}

		// Token: 0x06013B58 RID: 80728 RVA: 0x007A3C6B File Offset: 0x007A1E6B
		public static SPSiteSubscriptionSettings GetSettings(SPServiceContext serviceContext, bool useCachedValues)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			return SPSiteSubscriptionSettings.GetSettings(serviceContext);
		}

		// Token: 0x06013B59 RID: 80729 RVA: 0x007A3C87 File Offset: 0x007A1E87
		public static SPSiteSubscriptionSettings GetSettings(SPSiteSubscription siteSubscription, bool useCachedValues)
		{
			if (siteSubscription == null)
			{
				throw new ArgumentNullException("siteSubscription");
			}
			return SPSiteSubscriptionSettings.GetSettings(siteSubscription);
		}

		// Token: 0x06013B5A RID: 80730 RVA: 0x007A3C9D File Offset: 0x007A1E9D
		internal static SPSiteSubscriptionSettings GetSettings(SPSiteSubscriptionIdentifier siteSubscriptionId, bool useCachedValues)
		{
			return SPSiteSubscriptionSettings.GetSettings(siteSubscriptionId);
		}

		// Token: 0x06013B5B RID: 80731 RVA: 0x007A3CA8 File Offset: 0x007A1EA8
		private void LoadAllSiteSubsPropertyKillSwitch()
		{
			this.m_PropertyKillSwitchDictionary.Add("BSqmEnabled", SPSiteSubscriptionSettings.BSqmEnabledPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("CompatRangeKey", SPSiteSubscriptionSettings.CompatRangeKeyPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("MS.SP.AuthRealm", SPSiteSubscriptionSettings.MSSPAuthRealmPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("PortalUrl", SPSiteSubscriptionSettings.PortalUrlPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("TenantAdministrationSiteId", SPSiteSubscriptionSettings.TenantAdministrationSiteIdPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("TenantLicenses", SPSiteSubscriptionSettings.TenantLicensesPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("UserAccountDirectoryPath", SPSiteSubscriptionSettings.UserAccountDirectoryPathPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SitePagesEnabled", SPSiteSubscriptionSettings.SitePagesPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("TenantPreview", SPSiteSubscriptionSettings.TenantPreviewPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("IPAddressEnforcement", SPSiteSubscriptionSettings.IPAddressEnforcementPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ExternServicesOff", SPSiteSubscriptionSettings.ExternServicesOffPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SitePrefixSharingMap", SPSiteSubscriptionSettings.SitePrefixSharingMapPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("CollaborationTypeKey", SPSiteSubscriptionSettings.CollaborationTypeKeyPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("__AllowStoreOE", SPSiteSubscriptionSettings.__AllowStoreOEPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SSCParentUrl", SPSiteSubscriptionSettings.SSCParentUrlPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SitePrefixNoACPMap", SPSiteSubscriptionSettings.SitePrefixNoACPMapPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("PolicyCenterUrl", SPSiteSubscriptionSettings.PolicyCenterUrlPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("MsoTenantId", SPSiteSubscriptionSettings.MsoTenantIdPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("IsHybridUnifiedPolicyEnabled", SPSiteSubscriptionSettings.IsHybridUnifiedPolicyEnabledPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("OAuthRealm", SPSiteSubscriptionSettings.OAuthRealmPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ExchangeSiteMailboxEnableAutodiscover", SPSiteSubscriptionSettings.ExchangeSiteMailboxEnableAutodiscoverPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ExchangeAutodiscoverDomain", SPSiteSubscriptionSettings.ExchangeAutodiscoverDomainPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ExchangeSiteMailboxECPTemplate", SPSiteSubscriptionSettings.ExchangeSiteMailboxECPTemplatePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ExchangeSiteMailboxOWATemplate", SPSiteSubscriptionSettings.ExchangeSiteMailboxOWATemplatePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ExchangeTeamMailboxDomain", SPSiteSubscriptionSettings.ExchangeTeamMailboxDomainPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ExternalService_ExchangeOnlineDomain", SPSiteSubscriptionSettings.ExternalService_ExchangeOnlineDomainPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ExternalService_ExchangeSiteMailboxECPTemplate", SPSiteSubscriptionSettings.ExternalService_ExchangeSiteMailboxECPTemplatePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ExternalService_ExchangeSiteMailboxOWATemplate", SPSiteSubscriptionSettings.ExternalService_ExchangeSiteMailboxOWATemplatePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ExchangeTeamMailboxEmailAddress", SPSiteSubscriptionSettings.ExchangeTeamMailboxEmailAddressPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ExchangeTeamMailboxSiteCollectionUrl", SPSiteSubscriptionSettings.ExchangeTeamMailboxSiteCollectionUrlPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ExchangeTeamMailboxSiteID", SPSiteSubscriptionSettings.ExchangeTeamMailboxSiteIDPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ExchangeTeamMailboxOWAUrl", SPSiteSubscriptionSettings.ExchangeTeamMailboxOWAUrlPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SharingEverEnabled", SPSiteSubscriptionSettings.SharingEverEnabledPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("GuestSharingEnabled", SPSiteSubscriptionSettings.GuestSharingEnabledPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ShowExternalSharingWarning", SPSiteSubscriptionSettings.ShowExternalSharingWarningPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ShowExternalSharingTips", SPSiteSubscriptionSettings.ShowExternalSharingTipsPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ExternalSharingHelpLink", SPSiteSubscriptionSettings.ExternalSharingHelpLinkPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("AllUserClaimEnabled", SPSiteSubscriptionSettings.AllUserClaimEnabledPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("EveryoneClaimEnabled", SPSiteSubscriptionSettings.EveryoneClaimEnabledPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("OfficeClientADALDisabled", SPSiteSubscriptionSettings.OfficeClientADALDisabledPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("DutyOfCarePeoplePicker", SPSiteSubscriptionSettings.DutyOfCarePeoplePickerPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SPO-BlockMsoFbaAndIdcrlChallenges", SPSiteSubscriptionSettings.BlockMsoFbaAndIdcrlChallengesPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("IPAddressAllowList", SPSiteSubscriptionSettings.IPAddressAllowListPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("IPAddressWACTokenLifetime", SPSiteSubscriptionSettings.IPAddressWACTokenLifetimePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ShowPeoplePickerSuggestionsForGuestUsers", SPSiteSubscriptionSettings.ShowPeoplePickerSuggestionsForGuestUsersPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("EveryoneExceptExternalClaimEnabled", SPSiteSubscriptionSettings.EveryoneExceptExternalClaimEnabledPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("PreventExternalUsersFromResharing", SPSiteSubscriptionSettings.PreventExternalUsersFromResharingPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ODBMembersCanShare", SPSiteSubscriptionSettings.ODBMembersCanSharePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ODBAccessRequests", SPSiteSubscriptionSettings.ODBAccessRequestsPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("RequireAcceptingAccountMatchInvitedAccount", SPSiteSubscriptionSettings.RequireAcceptingAccountMatchInvitedAccountPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ProvisionSharedWithEveryoneFolder", SPSiteSubscriptionSettings.ProvisionSharedWithEveryoneFolderPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("DefaultSharingLinkType", SPSiteSubscriptionSettings.DefaultSharingLinkTypePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("FolderAnonymousLinkPermission", SPSiteSubscriptionSettings.FolderAnonymousLinkPermissionPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("FileAnonymousLinkPermission", SPSiteSubscriptionSettings.FileAnonymousLinkPermissionPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("WhoCanShareAllowList", SPSiteSubscriptionSettings.WhoCanShareAllowListPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("OwnerNotificationReshare", SPSiteSubscriptionSettings.OwnerNotificationResharePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("OwnerNotificationAccept", SPSiteSubscriptionSettings.OwnerNotificationAcceptPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("TenantWhrValue", SPSiteSubscriptionSettings.TenantWhrValuePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("EnableGuestSignInAcceleration", SPSiteSubscriptionSettings.EnableGuestSignInAccelerationPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("TenantEnableWebDavCookieIssuance", SPSiteSubscriptionSettings.TenantEnableWebDavCookieIssuancePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("BccExternalSharingInvitations", SPSiteSubscriptionSettings.BccExternalSharingInvitationsPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("BccExternalSharingInvitationsList", SPSiteSubscriptionSettings.BccExternalSharingInvitationsListPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("RequireAnonymousLinksExpireInDays", SPSiteSubscriptionSettings.RequireAnonymousLinksExpireInDaysPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("DomainRestrictionModeProp", SPSiteSubscriptionSettings.DomainRestrictionModePropPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("UseFindPeopleInPeoplePicker", SPSiteSubscriptionSettings.UseFindPeopleInPeoplePickerPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SPO-BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy", SPSiteSubscriptionSettings.BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicyPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SPO-BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy", SPSiteSubscriptionSettings.BlockDownloadOfAllFilesOnUnmanagedDevicesPolicyPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SPO-BlockDownloadOfViewableFilesForGuestsPolicy", SPSiteSubscriptionSettings.BlockDownloadOfViewableFilesForGuestsPolicyPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SPO-BlockDownloadOfAllFilesForGuestsPolicy", SPSiteSubscriptionSettings.BlockDownloadOfAllFilesForGuestsPolicyPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SPO-IdleSessionSignOutForUnmanagedDevices", SPSiteSubscriptionSettings.IdleSessionSignOutForUnmanagedDevicesPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("YammerActivatedDomainEffectiveDate", SPSiteSubscriptionSettings.YammerActivatedDomainEffectiveDatePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("InfoPath_AllowUserFormBrowser_Rendering", SPSiteSubscriptionSettings.InfoPath_AllowUserFormBrowser_RenderingPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("InfoPath_AllowUserFormBrowser_Enabling", SPSiteSubscriptionSettings.InfoPath_AllowUserFormBrowser_EnablinPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("InfoPath_ExemptUserAgents_Customize", SPSiteSubscriptionSettings.InfoPath_ExemptUserAgents_CustomizePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("NewTenantEligibilityEvaluationDate", SPSiteSubscriptionSettings.NewTenantEligibilityEvaluationDatePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SiteCreationMode", SPSiteSubscriptionSettings.SiteCreationModePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("CanControlSiteCreationMode", SPSiteSubscriptionSettings.CanControlSiteCreationModePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("TenantCanControlSiteCreationMode", SPSiteSubscriptionSettings.TenantCanControlSiteCreationModePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("CtrlCreateMode", SPSiteSubscriptionSettings.CtrlCreateModePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("FeatureIds", SPSiteSubscriptionSettings.FeatureIdsPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("WorkflowServiceAddress", SPSiteSubscriptionSettings.WorkflowServiceAddressPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("WorkflowServiceAccessControlUri", SPSiteSubscriptionSettings.WorkflowServiceAccessControlUriPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("WorkflowServiceSecurityIssuerName", SPSiteSubscriptionSettings.WorkflowServiceSecurityIssuerNamePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("WorkflowServiceSecurityIssuerToken", SPSiteSubscriptionSettings.WorkflowServiceSecurityIssuerTokenPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("WorkflowServicePrincipalName", SPSiteSubscriptionSettings.WorkflowServicePrincipalNamePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("Hostname", SPSiteSubscriptionSettings.HostnamePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("KeyGroupId", SPSiteSubscriptionSettings.KeyGroupIdPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SecurityState", SPSiteSubscriptionSettings.SecurityStatePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("TenantId", SPSiteSubscriptionSettings.TenantIdPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("WorkflowTenantRegistrationState", SPSiteSubscriptionSettings.WorkflowTenantRegistrationStatePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("WorkflowConnectedState", SPSiteSubscriptionSettings.WorkflowConnectedStatePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SRCH_ENH_FTR_URL", SPSiteSubscriptionSettings.SRCH_ENH_FTR_URLPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SSCShow", SPSiteSubscriptionSettings.SSCShowPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SSSCNoACP", SPSiteSubscriptionSettings.SSSCNoACPPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SSC2ndAdmin", SPSiteSubscriptionSettings.SSC2ndAdminPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SSCFormUrl", SPSiteSubscriptionSettings.SSCFormUrlPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("__SPOSiteID", SPSiteSubscriptionSettings.__SPOSiteIDPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SSCShowNewGroup", SPSiteSubscriptionSettings.SSCShowNewGroupPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SSCShowNewGroupManagedPath", SPSiteSubscriptionSettings.SSCShowNewGroupManagedPathPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("NoAccessRedirectUrl", SPSiteSubscriptionSettings.NoAccessRedirectUrlPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("RoamApps", SPSiteSubscriptionSettings.RoamAppsPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("AutoDisablePreviewFeatures", SPSiteSubscriptionSettings.AutoDisablePreviewFeaturesPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("IPFSFormsTenantAdminEnabled", SPSiteSubscriptionSettings.IPFSFormsTenantAdminEnabledPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("YammerSwitchEffective", SPSiteSubscriptionSettings.YammerSwitchEffectivePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("YammerEnabled", SPSiteSubscriptionSettings.YammerEnabledPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("__AppCatSiteId", SPSiteSubscriptionSettings.__AppCatSiteIdPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("__AppCatListId", SPSiteSubscriptionSettings.__AppCatListIdPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("PointPublishingHubSiteUrl", SPSiteSubscriptionSettings.PointPublishingHubSiteUrlPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("VideoPortalSiteUrl", SPSiteSubscriptionSettings.VideoPortalSiteUrlPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("CloudVideoServiceUrl", SPSiteSubscriptionSettings.CloudVideoServiceUrlPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("CloudVideoServiceAccountId", SPSiteSubscriptionSettings.CloudVideoServiceAccountIdPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("HasPointPublishingCommunitySiteBeenCreatedProperty", SPSiteSubscriptionSettings.HasPointPublishingCommunitySiteBeenCreatedPropertyPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SPSocialEnabled", SPSiteSubscriptionSettings.SPSocialEnabledPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("PTCWebPartLimitDisabled", SPSiteSubscriptionSettings.PTCWebPartLimitDisabledPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("AnonymousLinksExpirationModifiedDate", SPSiteSubscriptionSettings.AnonymousLinksExpirationModifiedDatePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ShowNGSCDialogForSyncOnODB", SPSiteSubscriptionSettings.ShowNGSCDialogForSyncOnODBPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("IsPublicCdnEnabled", SPSiteSubscriptionSettings.IsPublicCdnEnabledPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("PublicCdnOrigins", SPSiteSubscriptionSettings.PublicCdnOriginsPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("PublicCdnAllowedExtensions", SPSiteSubscriptionSettings.PublicCdnAllowedExtensionsPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SdnHiveConfiguration", SPSiteSubscriptionSettings.SdnHiveConfigurationPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ip_LastTenantPolicyProcessedSiteAndDb", SPSiteSubscriptionSettings.ip_LastTenantPolicyProcessedSiteAndDbPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("IrmServerUrl", SPSiteSubscriptionSettings.IrmServerUrlPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SiteCollectionLimit", SPSiteSubscriptionSettings.SiteCollectionLimitPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("PrivateCdnOriginAuthKey", SPSiteSubscriptionSettings.PrivateCdnOriginAuthKeyPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("IsPrivateCdnEnabledV2", SPSiteSubscriptionSettings.IsPrivateCdnEnabledV2PropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("IsPublicCdnEnabledV2", SPSiteSubscriptionSettings.IsPublicCdnEnabledV2PropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ClientSideAppUpdateTime", SPSiteSubscriptionSettings.ClientSideAppUpdateTimePropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("GoldenLoopEnabled", SPSiteSubscriptionSettings.GoldenLoopEnabledPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add(SPAnalyticsPrivacySettingsHelper.DisplayNamesOfFileViewersPropertyName, SPSiteSubscriptionSettings.DisplayNamesOfFileViewersPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("FilePickerExternalImageSearchEnabled", SPSiteSubscriptionSettings.FilePickerExternalImageSearchEnabledsPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("SiteSessionsDailyLimit", SPSiteSubscriptionSettings.SiteSessionsDailyLimitPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ReadyForBringYourOwnKey", SPSiteSubscriptionSettings.ReadyForBringYourOwnKeyPropertyKillSwitchGuid);
			this.m_PropertyKillSwitchDictionary.Add("ExplorerViewEnabled", SPSiteSubscriptionSettings.ExplorerViewPropertyKillSwitchGuid);
		}

		// Token: 0x06013B5C RID: 80732 RVA: 0x007A479E File Offset: 0x007A299E
		private bool IsPropertyKillSwitchEnabled(Guid killSwitchGuid, string propertyName)
		{
			return SPKillSwitch.IsActivated(killSwitchGuid, this.EnablePropertyKillSwitchModifiedDate, string.Format("SiteSubscriptionProperty_{0}", propertyName));
		}

		// Token: 0x06013B5D RID: 80733 RVA: 0x007A47B8 File Offset: 0x007A29B8
		private void InitializeStaticPropertyList()
		{
			this.m_PropertyKillSwitchDictionary = new Dictionary<string, Guid>();
			this.LoadAllSiteSubsPropertyKillSwitch();
			this.m_staticPropertyList = new List<string>();
			foreach (KeyValuePair<string, Guid> keyValuePair in this.m_PropertyKillSwitchDictionary)
			{
				if (!this.IsPropertyKillSwitchEnabled(keyValuePair.Value, keyValuePair.Key))
				{
					this.m_staticPropertyList.Add(keyValuePair.Key);
				}
			}
		}

		// Token: 0x06013B5E RID: 80734 RVA: 0x007A4848 File Offset: 0x007A2A48
		private static SPSiteSubscriptionSettings GetCachedSettings(Guid siteSubscriptionId)
		{
			SPSiteSubscriptionSettings spsiteSubscriptionSettings = null;
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					"Microsoft.SharePoint.SPSiteSubscriptionSettings",
					siteSubscriptionId.ToString("N")
				});
				spsiteSubscriptionSettings = (SPSiteSubscriptionSettings)httpContext.Items[text];
			}
			return spsiteSubscriptionSettings;
		}

		// Token: 0x06013B5F RID: 80735 RVA: 0x007A48A4 File Offset: 0x007A2AA4
		private static void SetCachedSettings(Guid siteSubscriptionId, SPSiteSubscriptionSettings siteSubscriptionSettings)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					"Microsoft.SharePoint.SPSiteSubscriptionSettings",
					siteSubscriptionId.ToString("N")
				});
				httpContext.Items[text] = siteSubscriptionSettings;
			}
		}

		// Token: 0x06013B60 RID: 80736 RVA: 0x007A48F8 File Offset: 0x007A2AF8
		internal void CheckFlightAndInitializeTenantStore(Guid siteSubscriptionId)
		{
			this.m_siteSubscriptionId = siteSubscriptionId;
			this.m_UseTenantStore = false;
			if (siteSubscriptionId != Guid.Empty)
			{
				try
				{
					ULS.SendTraceTag(4747277U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: Checking TenantStore flight to decide whether to initilize TenantStore for SubscriptionId '{0}'...", new object[] { this.m_siteSubscriptionId });
					this.m_UseTenantStore = SPSiteSubscriptionSettingsManager.UseTenantStoreForTenantMetadata(this.m_siteSubscriptionId, ref this.m_BypassSubscriptionSettingsServiceOnWrite, ref this.m_ShouldReadFromTenantStore, ref this.m_IsReadOnlyModeDueToFallBack, ref this.m_IsFundamentalSiteMissing);
					goto IL_011E;
				}
				catch (Exception ex)
				{
					if (this.m_UseTenantStore)
					{
						ULS.SendTraceTag(4747279U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionSettings: Error checking flight or creating TenantStore for SubscriptionId '{0}'.", new object[] { this.m_siteSubscriptionId });
					}
					ULS.SendTraceTag(4747280U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionSettings: Error checking flight for TenantStore for SubscriptionId '{0}', Exception: '{1}'. Reverting to SiteSubscriptionService...", new object[]
					{
						this.m_siteSubscriptionId,
						ex.ToString()
					});
					this.m_UseTenantStore = false;
					goto IL_011E;
				}
			}
			ULS.SendTraceTag(4747281U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionSettings: Constructor did not get a valid SiteSubscriptionId: not checking for flight or initializing TenantStore just yet...", new object[] { this.m_siteSubscriptionId });
			IL_011E:
			if (this.m_UseTenantStore)
			{
				try
				{
					this.m_UseTenantStoreForFeaturePacks = SPTenantStore.UseTenantStoreForFeaturePacks;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(5284870U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionSettings: Error checking flight for UseTenantStoreForFeaturePack, not using Farm store for FeaturePacks. Exception '{0}'. Reverting to SiteSubscriptionService...", new object[] { ex2.ToString() });
					this.m_UseTenantStoreForFeaturePacks = false;
				}
			}
		}

		// Token: 0x06013B61 RID: 80737 RVA: 0x007A4A88 File Offset: 0x007A2C88
		private SPSiteSubscriptionSettings(Guid siteSubscriptionId, SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting useCachedValues, int freshnessDelayInMinutes)
		{
			this.m_siteSubscriptionId = siteSubscriptionId;
			this.m_useCachedValues = useCachedValues;
			this.m_FreshnessDelayInMinutes = freshnessDelayInMinutes;
			this.m_applicationProxy = SPSubscriptionSettingsServiceApplicationProxy.Local;
			if (!SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(siteSubscriptionId))
			{
				if (null == this.m_applicationProxy)
				{
					this.m_AdminProperties = new Dictionary<string, object>();
					this.m_Properties = new Dictionary<string, object>();
				}
			}
			else
			{
				ULS.SendTraceTag(36501190U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings - ShouldSkipProxy() is TRUE: Ignoring subs-settings proxy");
			}
			this.InitializeStaticPropertyList();
			this.CheckFlightAndInitializeTenantStore(siteSubscriptionId);
			if (this.m_useCachedValues != SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromCache)
			{
				bool flag = SPKillSwitch.IsActivated(SPSiteSubscriptionSettings.UseCachedValuesFromTLSInGetSettingsKillSwitch, SPSiteSubscriptionSettings.UseCachedValuesFromTLSInGetSettingsKillSwitchLastModifiedDate, SPSiteSubscriptionSettings.UseCachedValuesFromTLSInGetSettingsKillSwitchLabel);
				if (this.m_useCachedValues != SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromCache)
				{
					ULS.SendTraceTag(22848966U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionSettings: ctor: UseCachedValues '{0}' for tenant '{1}' - not using the cache in call-stack '{2}'.", new object[]
					{
						this.m_useCachedValues.ToString(),
						siteSubscriptionId.ToString(),
						SPTenantStore.GetStackTrace()
					});
				}
			}
		}

		// Token: 0x17005F37 RID: 24375
		// (get) Token: 0x06013B62 RID: 80738 RVA: 0x007A4BA0 File Offset: 0x007A2DA0
		public string Name
		{
			get
			{
				this.EnsureSubscriptionMetadata();
				return this.m_subscriptionMetadata.Name;
			}
		}

		// Token: 0x17005F38 RID: 24376
		// (get) Token: 0x06013B63 RID: 80739 RVA: 0x007A4BB3 File Offset: 0x007A2DB3
		internal bool MetadataExists
		{
			get
			{
				this.EnsureSubscriptionMetadata();
				return this.m_subscriptionMetadata.Exists;
			}
		}

		// Token: 0x17005F39 RID: 24377
		// (get) Token: 0x06013B64 RID: 80740 RVA: 0x007A4BC6 File Offset: 0x007A2DC6
		internal SPSiteSubscriptionIdentifier SiteSubscriptionId
		{
			get
			{
				return new SPSiteSubscriptionIdentifier(this.m_siteSubscriptionId);
			}
		}

		// Token: 0x06013B65 RID: 80741 RVA: 0x007A4BD4 File Offset: 0x007A2DD4
		internal HashSet<SPFeatureDefinition> GetFeaturePackFeatureDefinitions()
		{
			if (this.m_FeatureDefinitions == null)
			{
				if (false || (this.m_UseTenantStore && this.m_UseTenantStoreForFeaturePacks))
				{
					SPSiteSubscriptionFeaturePack spsiteSubscriptionFeaturePack = SPSiteSubscriptionFeaturePack.CreateExistingWithSiteSubscription(this.m_applicationProxy, this.m_siteSubscriptionId);
					if (spsiteSubscriptionFeaturePack != null)
					{
						ULS.SendTraceTag(4747282U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: GetFeaturePackFeatureDefinitions: Feature pack with Id '{0}' is avalable for SiteSubscription Id '{1}'.", new object[] { spsiteSubscriptionFeaturePack.Id, this.m_siteSubscriptionId });
						using (IEnumerator<SPFeatureDefinition> enumerator = spsiteSubscriptionFeaturePack.FeatureDefinitions.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								SPFeatureDefinition spfeatureDefinition = enumerator.Current;
								if (this.m_FeatureDefinitions == null)
								{
									this.m_FeatureDefinitions = new HashSet<SPFeatureDefinition>();
								}
								this.m_FeatureDefinitions.Add(spfeatureDefinition);
							}
							goto IL_019D;
						}
					}
					ULS.SendTraceTag(4747283U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionSettings: GetFeaturePackFeatureDefinitions: NO Feature pack avalable for SiteSubscription '{0}': assuming all features can be activated.", new object[] { this.m_siteSubscriptionId });
				}
				else if (null != this.m_applicationProxy)
				{
					SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = this.m_applicationProxy.GetSubscriptionPropertySet(this.m_siteSubscriptionId, SPSiteSubscriptionSettingsObjectType.FeaturePack, false);
					if (subscriptionPropertySet != null && subscriptionPropertySet.Exists)
					{
						SPSiteSubscriptionFeaturePack spsiteSubscriptionFeaturePack2 = SPSiteSubscriptionFeaturePack.CreateExisting(this.m_applicationProxy, subscriptionPropertySet.PropertySetId, subscriptionPropertySet.Version, subscriptionPropertySet.Xml);
						this.m_FeatureDefinitions = new HashSet<SPFeatureDefinition>();
						foreach (SPFeatureDefinition spfeatureDefinition2 in spsiteSubscriptionFeaturePack2.FeatureDefinitions)
						{
							this.m_FeatureDefinitions.Add(spfeatureDefinition2);
						}
					}
				}
			}
			IL_019D:
			return this.m_FeatureDefinitions;
		}

		// Token: 0x06013B66 RID: 80742 RVA: 0x007A4DA0 File Offset: 0x007A2FA0
		private bool IsExistsInPropertyStaticList(string propertyName)
		{
			ULS.SendTraceTag(18096286U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: IsExistsInPropertyStaticList:  Checking if '{0}' exists in the m_staticPropertyList.", new object[] { propertyName });
			bool flag = false;
			try
			{
				lock (this.m_staticPropertyList)
				{
					foreach (string text in this.m_staticPropertyList)
					{
						if (string.Equals(text.ToUpperInvariant(), propertyName.ToUpperInvariant(), StringComparison.OrdinalIgnoreCase))
						{
							flag = true;
							ULS.SendTraceTag(18096287U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: IsExistsInPropertyStaticList: FOUND Property Name: '{0}' in the m_staticPropertyList!", new object[] { propertyName });
							break;
						}
					}
					if (!flag)
					{
						string text2 = string.Format("SPSiteSubscriptionSettings: IsExistsInPropertyStaticList: NOT FOUND Property Name: '{0}' in the m_staticPropertyList!", propertyName);
						ULS.SendTraceTag(18096288U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text2);
					}
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(18096289U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex.ToString());
			}
			return flag;
		}

		// Token: 0x06013B67 RID: 80743 RVA: 0x007A4ECC File Offset: 0x007A30CC
		private bool ConvertSiteSubcriptionGetPropertyValueSourceSettingToBool(SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting setting)
		{
			switch (setting)
			{
			case SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromCache:
				return true;
			case SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromDB:
				return false;
			case SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting.UnAssigned:
				return false;
			default:
				return false;
			}
		}

		// Token: 0x06013B68 RID: 80744 RVA: 0x007A4EF6 File Offset: 0x007A30F6
		private static SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting ConvertBoolToSiteSubcriptionGetPropertyValueSourceSetting(bool useCachedValues)
		{
			if (useCachedValues)
			{
				return SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromCache;
			}
			return SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromDB;
		}

		// Token: 0x06013B69 RID: 80745 RVA: 0x007A4F00 File Offset: 0x007A3100
		private bool EnsureAdminPropertiesWithSmartCache(string key)
		{
			if (this.m_UseTenantStore)
			{
				if (this.m_useCachedValues != SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting.UnAssigned)
				{
					bool flag = this.ConvertSiteSubcriptionGetPropertyValueSourceSettingToBool(this.m_useCachedValues);
					ULS.SendTraceTag(18096290U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsureAdminPropertiesWithSmartCache: useCachedValue '{0}'. This property '{1}' will use the '{2}' VALUE.", new object[]
					{
						flag.ToString(),
						key,
						flag ? "CACHED" : "DB"
					});
					if (!this.EnsureAdminProperties(flag))
					{
						return false;
					}
				}
				else
				{
					bool flag2 = this.IsExistsInPropertyStaticList(key);
					ULS.SendTraceTag(18096291U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsureAdminPropertiesWithSmartCache: Back compat mode. This property '{0}' will use the '{1}' VALUE.", new object[]
					{
						key,
						flag2 ? "CACHED" : "DB"
					});
					if (!this.EnsureAdminProperties(flag2))
					{
						return false;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(18096320U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: m_UseTenantStore '{0}'!  Reverting to old behavior.", new object[] { this.m_UseTenantStore.ToString() });
				if (!this.EnsureAdminProperties())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06013B6A RID: 80746 RVA: 0x007A4FFC File Offset: 0x007A31FC
		public bool TryGetAdminProperty(string key, out string value)
		{
			value = null;
			if (!this.EnsureAdminPropertiesWithSmartCache(key))
			{
				return false;
			}
			object obj = null;
			if (this.m_AdminProperties.TryGetValue(key, out obj))
			{
				value = (string)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06013B6B RID: 80747 RVA: 0x007A5034 File Offset: 0x007A3234
		public bool TryGetAdminProperty(string key, out int value)
		{
			value = 0;
			if (!this.EnsureAdminPropertiesWithSmartCache(key))
			{
				return false;
			}
			object obj = null;
			if (this.m_AdminProperties.TryGetValue(key, out obj))
			{
				value = (int)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06013B6C RID: 80748 RVA: 0x007A506C File Offset: 0x007A326C
		public bool TryGetAdminProperty(string key, out long value)
		{
			value = 0L;
			if (!this.EnsureAdminPropertiesWithSmartCache(key))
			{
				return false;
			}
			object obj = null;
			if (this.m_AdminProperties.TryGetValue(key, out obj))
			{
				value = (long)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06013B6D RID: 80749 RVA: 0x007A50A8 File Offset: 0x007A32A8
		public bool TryGetAdminProperty(string key, out bool value)
		{
			value = false;
			if (!this.EnsureAdminPropertiesWithSmartCache(key))
			{
				return false;
			}
			object obj = null;
			if (this.m_AdminProperties.TryGetValue(key, out obj))
			{
				value = (bool)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06013B6E RID: 80750 RVA: 0x007A50E0 File Offset: 0x007A32E0
		public bool TryGetAdminProperty(string key, out Guid value)
		{
			value = default(Guid);
			if (!this.EnsureAdminPropertiesWithSmartCache(key))
			{
				return false;
			}
			object obj = null;
			if (this.m_AdminProperties.TryGetValue(key, out obj))
			{
				value = (Guid)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06013B6F RID: 80751 RVA: 0x007A5120 File Offset: 0x007A3320
		public bool TryGetAdminProperty(string key, out DateTime value)
		{
			value = default(DateTime);
			if (!this.EnsureAdminPropertiesWithSmartCache(key))
			{
				return false;
			}
			object obj = null;
			if (this.m_AdminProperties.TryGetValue(key, out obj))
			{
				value = (DateTime)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06013B70 RID: 80752 RVA: 0x007A5160 File Offset: 0x007A3360
		private bool EnsurePropertiesWithSmartCache(string key)
		{
			if (this.m_UseTenantStore)
			{
				if (this.m_useCachedValues != SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting.UnAssigned)
				{
					bool flag = this.ConvertSiteSubcriptionGetPropertyValueSourceSettingToBool(this.m_useCachedValues);
					ULS.SendTraceTag(18096321U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsurePropertiesWithSmartCache: useCachedValue '{0}'. This property '{1}' will use the '{2}' VALUE.", new object[]
					{
						flag.ToString(),
						key,
						flag ? "CACHED" : "DB"
					});
					if (!this.EnsureProperties(flag))
					{
						return false;
					}
				}
				else
				{
					bool flag2 = this.IsExistsInPropertyStaticList(key);
					ULS.SendTraceTag(18096322U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsurePropertiesWithSmartCache: Back compat mode. This property '{0}' will use the '{1}' VALUE.", new object[]
					{
						key,
						flag2 ? "CACHED" : "DB"
					});
					if (!this.EnsureProperties(flag2))
					{
						return false;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(18096323U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: m_UseTenantStore '{0}'!  Reverting to old behavior.", new object[] { this.m_UseTenantStore.ToString() });
				if (!this.EnsureProperties())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06013B71 RID: 80753 RVA: 0x007A525C File Offset: 0x007A345C
		public bool TryGetProperty(string key, out string value)
		{
			value = null;
			if (!this.EnsurePropertiesWithSmartCache(key))
			{
				return false;
			}
			object obj = null;
			if (this.m_Properties.TryGetValue(key, out obj))
			{
				value = obj as string;
				return true;
			}
			return false;
		}

		// Token: 0x06013B72 RID: 80754 RVA: 0x007A5294 File Offset: 0x007A3494
		public bool TryGetProperty(string key, out int value)
		{
			value = 0;
			if (!this.EnsurePropertiesWithSmartCache(key))
			{
				return false;
			}
			object obj = null;
			if (this.m_Properties.TryGetValue(key, out obj))
			{
				value = (int)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06013B73 RID: 80755 RVA: 0x007A52CC File Offset: 0x007A34CC
		public bool TryGetProperty(string key, out long value)
		{
			value = 0L;
			if (!this.EnsurePropertiesWithSmartCache(key))
			{
				return false;
			}
			object obj = null;
			if (this.m_Properties.TryGetValue(key, out obj))
			{
				value = (long)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06013B74 RID: 80756 RVA: 0x007A5308 File Offset: 0x007A3508
		public bool TryGetProperty(string key, out bool value)
		{
			value = false;
			if (!this.EnsurePropertiesWithSmartCache(key))
			{
				return false;
			}
			object obj = null;
			if (this.m_Properties.TryGetValue(key, out obj))
			{
				value = (bool)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06013B75 RID: 80757 RVA: 0x007A5340 File Offset: 0x007A3540
		public bool TryGetProperty(string key, out Guid value)
		{
			value = default(Guid);
			if (!this.EnsurePropertiesWithSmartCache(key))
			{
				return false;
			}
			object obj = null;
			if (this.m_Properties.TryGetValue(key, out obj))
			{
				value = (Guid)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06013B76 RID: 80758 RVA: 0x007A5380 File Offset: 0x007A3580
		public bool TryGetProperty(string key, out DateTime value)
		{
			value = default(DateTime);
			if (!this.EnsurePropertiesWithSmartCache(key))
			{
				return false;
			}
			object obj = null;
			if (this.m_Properties.TryGetValue(key, out obj))
			{
				value = (DateTime)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06013B77 RID: 80759 RVA: 0x007A53C0 File Offset: 0x007A35C0
		internal bool TryGetPropertyWithDefault(string propertyName, bool defaultValue)
		{
			bool flag = defaultValue;
			if (!this.TryGetProperty(propertyName, out flag))
			{
				flag = defaultValue;
			}
			return flag;
		}

		// Token: 0x06013B78 RID: 80760 RVA: 0x007A53E0 File Offset: 0x007A35E0
		private void EnsureSubscriptionMetadata()
		{
			if (this.m_subscriptionMetadata == null)
			{
				if (this.m_UseTenantStore && this.m_ShouldReadFromTenantStore)
				{
					using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(this.m_siteSubscriptionId, this.ConvertSiteSubcriptionGetPropertyValueSourceSettingToBool(this.m_useCachedValues)))
					{
						this.m_subscriptionMetadata = SPSiteSubscriptionMetadata.CreateNewOrExistingWithTenantStore(this.m_siteSubscriptionId, sptenantStore.GetProperty("SubscriptionName"), this.m_applicationProxy);
						return;
					}
				}
				SPSubscriptionMetadata subscriptionMetadata = this.m_applicationProxy.GetSubscriptionMetadata(this.m_siteSubscriptionId, this.m_IsFundamentalSiteMissing);
				if (subscriptionMetadata != null)
				{
					this.m_subscriptionMetadata = SPSiteSubscriptionMetadata.CreateExisting(subscriptionMetadata, this.m_applicationProxy);
					return;
				}
				this.m_subscriptionMetadata = SPSiteSubscriptionMetadata.CreateNew(this.m_siteSubscriptionId, this.m_applicationProxy);
			}
		}

		// Token: 0x06013B79 RID: 80761 RVA: 0x007A54A4 File Offset: 0x007A36A4
		private bool EnsureProperties()
		{
			this.m_useCachedValues = SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting.UnAssigned;
			return this.EnsureProperties(false);
		}

		// Token: 0x06013B7A RID: 80762 RVA: 0x007A54B4 File Offset: 0x007A36B4
		private bool EnsureProperties(bool useCachedValues)
		{
			if (!useCachedValues && !this.m_isPropertyValuesFreshFromDB)
			{
				this.m_Properties = null;
			}
			if (useCachedValues && this.m_isRequestCacheMode)
			{
				useCachedValues = false;
			}
			bool flag = SPKillSwitch.IsActivated(SPSiteSubscriptionSettings.LoadPropertiesOnceDuringEnsureKillSwitch, SPSiteSubscriptionSettings.LoadPropertiesOnceDuringEnsureKillSwitchLastModifiedDate, SPSiteSubscriptionSettings.LoadPropertiesOnceDuringEnsureKillSwitchLabel);
			if (flag && this.m_useCachedValues == SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromDB && !this.m_isRequestCacheMode)
			{
				this.m_Properties = null;
				useCachedValues = false;
			}
			if (this.m_Properties == null)
			{
				if (this.m_UseTenantStore && this.m_ShouldReadFromTenantStore)
				{
					string propertyNameFromTypeId = SPTenantStore.GetPropertyNameFromTypeId(SPSiteSubscriptionSettingsObjectType.Properties);
					using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(this.m_siteSubscriptionId, useCachedValues, this.m_FreshnessDelayInMinutes))
					{
						ULS.SendTraceTag(4747286U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsureProperties: Invoking GetProperty for Tenant '{0}'.", new object[] { this.m_siteSubscriptionId });
						string text = sptenantStore.GetProperty(propertyNameFromTypeId);
						if (string.IsNullOrEmpty(text) && useCachedValues && !this.m_isPropertyRefreshInvoked)
						{
							ULS.SendTraceTag(22848967U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSubscriptionSettings: EnsureProperties: Could not find property '{0}' for tenant '{1}' - forcing an additional refresh.", new object[] { propertyNameFromTypeId, this.m_siteSubscriptionId });
							this.m_isPropertyRefreshInvoked = true;
							sptenantStore.RefreshTenantStore();
							text = sptenantStore.GetProperty(propertyNameFromTypeId);
						}
						if (!string.IsNullOrEmpty(text))
						{
							ULS.SendTraceTag(4747287U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsureProperties: Invoking CreateExisting property collection for Tenant '{0}' with xmlData '{1}'.", new object[] { this.m_siteSubscriptionId, text });
							SPSiteSubscriptionPropertyCollection spsiteSubscriptionPropertyCollection = SPSiteSubscriptionPropertyCollection.CreateExisting(this.m_applicationProxy, this.m_siteSubscriptionId, SPSiteSubscriptionSettingsObjectType.Properties, SPTenantStore.DefaultPropertySetId, SPTenantStore.DefaultVersion, text);
							this.m_Properties = spsiteSubscriptionPropertyCollection.Entries;
							this.m_isPropertyValuesFreshFromDB = !useCachedValues;
						}
						else
						{
							ULS.SendTraceTag(4747288U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionSettings: EnsureProperties: Creating brand new property collection for Tenant '{0}' with no xmlData.", new object[] { this.m_siteSubscriptionId });
							this.m_Properties = new Dictionary<string, object>();
							this.m_isPropertyValuesFreshFromDB = !useCachedValues;
						}
						return true;
					}
				}
				try
				{
					SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = this.m_applicationProxy.GetSubscriptionPropertySet(this.m_siteSubscriptionId, SPSiteSubscriptionSettingsObjectType.Properties, this.m_IsFundamentalSiteMissing);
					if (subscriptionPropertySet.Exists)
					{
						SPSiteSubscriptionPropertyCollection spsiteSubscriptionPropertyCollection2 = SPSiteSubscriptionPropertyCollection.CreateExisting(this.m_applicationProxy, this.m_siteSubscriptionId, SPSiteSubscriptionSettingsObjectType.Properties, subscriptionPropertySet.PropertySetId, subscriptionPropertySet.Version, subscriptionPropertySet.Xml);
						this.m_Properties = spsiteSubscriptionPropertyCollection2.Entries;
						this.m_isPropertyValuesFreshFromDB = !useCachedValues;
					}
					else
					{
						this.m_Properties = new Dictionary<string, object>();
						this.m_isPropertyValuesFreshFromDB = !useCachedValues;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4265031U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Failed to retrive SPSiteSubscriptionSettings: {0}", new object[] { ex.ToString() });
					this.m_isPropertyValuesFreshFromDB = false;
					return false;
				}
				return true;
			}
			return true;
		}

		// Token: 0x06013B7B RID: 80763 RVA: 0x007A57A8 File Offset: 0x007A39A8
		private bool EnsureAdminProperties()
		{
			this.m_useCachedValues = SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting.UnAssigned;
			return this.EnsureAdminProperties(false);
		}

		// Token: 0x06013B7C RID: 80764 RVA: 0x007A57B8 File Offset: 0x007A39B8
		private bool EnsureAdminProperties(bool useCachedValues)
		{
			if (!useCachedValues && !this.m_isAdminPropertyValuesFreshFromDB)
			{
				this.m_AdminProperties = null;
			}
			if (useCachedValues && this.m_isRequestCacheMode)
			{
				useCachedValues = false;
			}
			bool flag = SPKillSwitch.IsActivated(SPSiteSubscriptionSettings.LoadPropertiesOnceDuringEnsureKillSwitch, SPSiteSubscriptionSettings.LoadPropertiesOnceDuringEnsureKillSwitchLastModifiedDate, SPSiteSubscriptionSettings.LoadPropertiesOnceDuringEnsureKillSwitchLabel);
			if (flag && this.m_useCachedValues == SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromDB && !this.m_isRequestCacheMode)
			{
				this.m_AdminProperties = null;
				useCachedValues = false;
			}
			if (this.m_AdminProperties == null)
			{
				if (this.m_UseTenantStore && this.m_ShouldReadFromTenantStore)
				{
					string propertyNameFromTypeId = SPTenantStore.GetPropertyNameFromTypeId(SPSiteSubscriptionSettingsObjectType.AdminProperties);
					using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(this.m_siteSubscriptionId, useCachedValues, this.m_FreshnessDelayInMinutes))
					{
						ULS.SendTraceTag(4747289U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsureAdminProperties: Invoking GetProperty for Tenant '{0}'.", new object[] { this.m_siteSubscriptionId });
						string text = sptenantStore.GetProperty(propertyNameFromTypeId);
						if (string.IsNullOrEmpty(text) && useCachedValues && !this.m_isAdminPropertyRefreshInvoked)
						{
							ULS.SendTraceTag(22848968U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSubscriptionSettings: EnsureAdminProperties: Could not find property '{0}' for tenant '{1}' - forcing an additional refresh.", new object[] { propertyNameFromTypeId, this.m_siteSubscriptionId });
							this.m_isAdminPropertyRefreshInvoked = true;
							sptenantStore.RefreshTenantStore();
							text = sptenantStore.GetProperty(propertyNameFromTypeId);
						}
						if (!string.IsNullOrEmpty(text))
						{
							ULS.SendTraceTag(4747290U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsureAdminProperties: Invoking CreateExisting property collection for Tenant '{0}' with xmlData '{1}'.", new object[] { this.m_siteSubscriptionId, text });
							SPSiteSubscriptionPropertyCollection spsiteSubscriptionPropertyCollection = SPSiteSubscriptionPropertyCollection.CreateExisting(this.m_applicationProxy, this.m_siteSubscriptionId, SPSiteSubscriptionSettingsObjectType.AdminProperties, SPTenantStore.DefaultPropertySetId, SPTenantStore.DefaultVersion, text);
							this.m_AdminProperties = spsiteSubscriptionPropertyCollection.Entries;
							this.m_isAdminPropertyValuesFreshFromDB = !useCachedValues;
						}
						else
						{
							ULS.SendTraceTag(4747291U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionSettings: EnsureAdminProperties: Creating brand new property collection for Tenant '{0}' with no xmlData.", new object[] { this.m_siteSubscriptionId });
							this.m_AdminProperties = new Dictionary<string, object>();
							this.m_isAdminPropertyValuesFreshFromDB = !useCachedValues;
						}
						return true;
					}
				}
				try
				{
					SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = this.m_applicationProxy.GetSubscriptionPropertySet(this.m_siteSubscriptionId, SPSiteSubscriptionSettingsObjectType.AdminProperties, this.m_IsFundamentalSiteMissing);
					if (subscriptionPropertySet.Exists)
					{
						SPSiteSubscriptionPropertyCollection spsiteSubscriptionPropertyCollection2 = SPSiteSubscriptionPropertyCollection.CreateExisting(this.m_applicationProxy, this.m_siteSubscriptionId, SPSiteSubscriptionSettingsObjectType.AdminProperties, subscriptionPropertySet.PropertySetId, subscriptionPropertySet.Version, subscriptionPropertySet.Xml);
						this.m_AdminProperties = spsiteSubscriptionPropertyCollection2.Entries;
						this.m_isAdminPropertyValuesFreshFromDB = !useCachedValues;
					}
					else
					{
						this.m_AdminProperties = new Dictionary<string, object>();
						this.m_isAdminPropertyValuesFreshFromDB = !useCachedValues;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4265032U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Failed to retrive admin SPSiteSubscriptionSettings: {0}", new object[] { ex.ToString() });
					this.m_isAdminPropertyValuesFreshFromDB = false;
					return false;
				}
				return true;
			}
			return true;
		}

		// Token: 0x0400CDE2 RID: 52706
		internal const string AlwaysUseCachedValues = "AlwaysUseCachedValues:07a17ccd-3ba4-44c8-b49f-11d32a8702a3";

		// Token: 0x0400CDE3 RID: 52707
		internal const string AlwaysUseUncachedValues = "AlwaysUseUncachedValues:a7935d32-6fe1-4721-a225-d8c43a44f83c";

		// Token: 0x0400CDE4 RID: 52708
		internal const string InTenantStoreEnsureSite = "InTenantStoreEnsureSite:54f12362-d81f-4331-998c-210a2a8e1976";

		// Token: 0x0400CDE5 RID: 52709
		private const string SiteSubscriptionSettingsCacheKeyPrefix = "Microsoft.SharePoint.SPSiteSubscriptionSettings";

		// Token: 0x0400CDE6 RID: 52710
		internal const string UserAccountDirectoryPathKey = "UserAccountDirectoryPath";

		// Token: 0x0400CDE7 RID: 52711
		internal const string AuthRealmKey = "MS.SP.AuthRealm";

		// Token: 0x0400CDE8 RID: 52712
		internal const string TenantIdKey = "TenantId";

		// Token: 0x0400CDE9 RID: 52713
		internal const string TenantLicenseKey = "TenantLicenses";

		// Token: 0x0400CDEA RID: 52714
		internal const string TenantAdministrationSiteId = "TenantAdministrationSiteId";

		// Token: 0x0400CDEB RID: 52715
		internal const string TenantPortalUrl = "PortalUrl";

		// Token: 0x0400CDEC RID: 52716
		internal const string TenantIsAccessOnKey = "TenantIsAccessOn";

		// Token: 0x0400CDED RID: 52717
		internal const string TenantAccessAllowNewAppKey = "TenantAccessAllowNewApp";

		// Token: 0x0400CDEE RID: 52718
		internal const string TenantIsAccessExtendedAppKey = "TenantIsAccessExtended";

		// Token: 0x0400CDEF RID: 52719
		internal const string TenantIsAccessEngagedAppKey = "TenantIsAccessEngaged";

		// Token: 0x0400CDF0 RID: 52720
		internal const string TenantPreviewModeKey = "TenantPreview";

		// Token: 0x0400CDF1 RID: 52721
		internal const string LegacyWorkflowKey = "LegacyWorkflow";

		// Token: 0x0400CDF2 RID: 52722
		internal const string AutoDisablePreviewFeaturesKey = "AutoDisablePreviewFeatures";

		// Token: 0x0400CDF3 RID: 52723
		internal const string ExcludeOfflineClientSyncKey = "ExcludeOfflineClientSync";

		// Token: 0x0400CDF4 RID: 52724
		internal const string OptOutOfGrooveBlockKey = "OptOutOfGrooveBlock";

		// Token: 0x0400CDF5 RID: 52725
		internal const string OptOutOfGrooveSoftBlockKey = "OptOutOfGrooveSoftBlock";

		// Token: 0x0400CDF6 RID: 52726
		internal const string OptedOutViaAdminPowershellKey = "OptedOutViaAdminPowershell";

		// Token: 0x0400CDF7 RID: 52727
		internal const string GrooveStatusModifiedViaAdminPowershellKey = "GrooveStatusModifiedViaAdminPowershell";

		// Token: 0x0400CDF8 RID: 52728
		internal const string InfoPathAllowUserFormBrowserEnabling = "InfoPath_AllowUserFormBrowser_Enabling";

		// Token: 0x0400CDF9 RID: 52729
		internal const string RestrictUnmanagedSyncClientForTenant = "RestrictUnmanagedSyncClientForTenant";

		// Token: 0x0400CDFA RID: 52730
		internal const string AllowedDomainListForSyncClient = "AllowedDomainListForSyncClient";

		// Token: 0x0400CDFB RID: 52731
		internal const string BlockMacSync = "BlockMacSync";

		// Token: 0x0400CDFC RID: 52732
		internal const string PermissiveBrowserFileHandlingOverride = "PermissiveBrowserFileHandlingOverride";

		// Token: 0x0400CDFD RID: 52733
		internal const string DisallowInfectedFileDownload = "DisallowInfectedFileDownload";

		// Token: 0x0400CDFE RID: 52734
		internal const string ThirdPartyMdmEnabled = "ThirdPartyMdmEnabled";

		// Token: 0x0400CDFF RID: 52735
		internal const string OptOutObjectCachePerRequest = "OptOutObjectCachePerRequest";

		// Token: 0x0400CE00 RID: 52736
		internal const string SearchAllowSynchronousOption = "SearchAllowSyncOption";

		// Token: 0x0400CE01 RID: 52737
		internal const string TenantHolds = "TenantHolds";

		// Token: 0x0400CE02 RID: 52738
		internal const string TenantSyncExtensionExclusionEnabled = "TenantSyncExtensionExclusionEnabled";

		// Token: 0x0400CE03 RID: 52739
		internal const string TenantSyncExtensionExclusionList = "TenantSyncExtensionExclusionList";

		// Token: 0x0400CE04 RID: 52740
		internal const string BlockMsoFbaAndIdcrlChallenges = "SPO-BlockMsoFbaAndIdcrlChallenges";

		// Token: 0x0400CE05 RID: 52741
		internal const string SubscriptionIrmServerUrl = "IrmServerUrl";

		// Token: 0x0400CE06 RID: 52742
		internal const string CompatRangeKey = "CompatRangeKey";

		// Token: 0x0400CE07 RID: 52743
		internal const string UpgradeDateKey = "UpgradeDateKey";

		// Token: 0x0400CE08 RID: 52744
		internal const string SPListNewUXOffPropertyName = "SPListNewUXOff";

		// Token: 0x0400CE09 RID: 52745
		internal const string NewSubsiteInModernOffPropertyName = "NewSubsiteInModernOff";

		// Token: 0x0400CE0A RID: 52746
		internal const string DisableGroupifyPropertyName = "DisableGroupify";

		// Token: 0x0400CE0B RID: 52747
		internal const string TenantComplianceSetting = "TenantComplianceSetting";

		// Token: 0x0400CE0C RID: 52748
		internal const string RestrictAccessUntilScannedbyDlp = "RestrictAccessUntilScannedbyDlp";

		// Token: 0x0400CE0D RID: 52749
		internal const string LastDlpDarTaskStartTimeUtc = "LastDlpDarTaskStartTimeUtc";

		// Token: 0x0400CE0E RID: 52750
		internal const string LastDlpDarTaskEndTimeUtc = "LastDlpDarTaskEndTimeUtc";

		// Token: 0x0400CE0F RID: 52751
		internal const string TenantEnableReviewBasedTag = "TenantEnableReviewBasedTag";

		// Token: 0x0400CE10 RID: 52752
		internal const string HideSyncButtonOnODBPropertyName = "HideSyncButtonOnODB";

		// Token: 0x0400CE11 RID: 52753
		internal const string ShowNGSCDialogForSyncOnODBPropertyName = "ShowNGSCDialogForSyncOnODB";

		// Token: 0x0400CE12 RID: 52754
		internal const string DisableReportProblemDialog = "DisableReportProblemDialog";

		// Token: 0x0400CE13 RID: 52755
		internal const string ShowNGSCDialogForSyncOnTSPropertyName = "ShowNGSCDialogForSyncOnTS";

		// Token: 0x0400CE14 RID: 52756
		internal const string HideSyncSectionForTenantPropertyName = "HideSyncSectionForTenant";

		// Token: 0x0400CE15 RID: 52757
		internal const string PoundPercentKey = "PoundPercent";

		// Token: 0x0400CE16 RID: 52758
		internal const string MaxDomainCountsForAllowDenyListPropertyName = "MaxDomainCountsForAllowDenyList";

		// Token: 0x0400CE17 RID: 52759
		internal const string ExplorerViewPropertyName = "ExplorerViewEnabled";

		// Token: 0x0400CE18 RID: 52760
		private SPSiteSubscriptionMetadata m_subscriptionMetadata;

		// Token: 0x0400CE19 RID: 52761
		private SPSubscriptionSettingsServiceApplicationProxy m_applicationProxy;

		// Token: 0x0400CE1A RID: 52762
		private bool m_UseTenantStore;

		// Token: 0x0400CE1B RID: 52763
		private bool m_IsReadOnlyModeDueToFallBack;

		// Token: 0x0400CE1C RID: 52764
		private bool m_IsFundamentalSiteMissing;

		// Token: 0x0400CE1D RID: 52765
		private bool m_BypassSubscriptionSettingsServiceOnWrite;

		// Token: 0x0400CE1E RID: 52766
		private bool m_ShouldReadFromTenantStore;

		// Token: 0x0400CE1F RID: 52767
		private bool m_UseTenantStoreForFeaturePacks;

		// Token: 0x0400CE20 RID: 52768
		private Guid m_siteSubscriptionId;

		// Token: 0x0400CE21 RID: 52769
		private SPSiteSubscriptionSettings.SiteSubcriptionGetPropertyValueSourceSetting m_useCachedValues;

		// Token: 0x0400CE22 RID: 52770
		private bool m_isRequestCacheMode;

		// Token: 0x0400CE23 RID: 52771
		private int m_FreshnessDelayInMinutes = SPTenantStore.propertyCacheTTLInMin;

		// Token: 0x0400CE24 RID: 52772
		private Dictionary<string, object> m_AdminProperties;

		// Token: 0x0400CE25 RID: 52773
		private Dictionary<string, object> m_Properties;

		// Token: 0x0400CE26 RID: 52774
		private HashSet<SPFeatureDefinition> m_FeatureDefinitions;

		// Token: 0x0400CE27 RID: 52775
		private List<string> m_staticPropertyList;

		// Token: 0x0400CE28 RID: 52776
		private static readonly Guid UseCachedValuesFromTLSInGetSettingsKillSwitch = new Guid("d1d03662-7daf-495a-804a-95544579d9e2");

		// Token: 0x0400CE29 RID: 52777
		private static readonly string UseCachedValuesFromTLSInGetSettingsKillSwitchLastModifiedDate = "5/5/2017";

		// Token: 0x0400CE2A RID: 52778
		private static readonly string UseCachedValuesFromTLSInGetSettingsKillSwitchLabel = "SPSiteSubscriptionSettings_UseCachedValuesFromTLSInGetSettingsKillSwitch";

		// Token: 0x0400CE2B RID: 52779
		private static readonly Guid LoadPropertiesOnceDuringEnsureKillSwitch = new Guid("7a273be3-988e-4382-9383-96abd933a306");

		// Token: 0x0400CE2C RID: 52780
		private static readonly string LoadPropertiesOnceDuringEnsureKillSwitchLastModifiedDate = "5/9/2017";

		// Token: 0x0400CE2D RID: 52781
		private static readonly string LoadPropertiesOnceDuringEnsureKillSwitchLabel = "SPSiteSubscriptionSettings_LoadPropertiesOnceDuringEnsureKillSwitch";

		// Token: 0x0400CE2E RID: 52782
		private Dictionary<string, Guid> m_PropertyKillSwitchDictionary;

		// Token: 0x0400CE2F RID: 52783
		private string EnablePropertyKillSwitchModifiedDate = "02/17/2016";

		// Token: 0x0400CE30 RID: 52784
		private static readonly Guid BSqmEnabledPropertyKillSwitchGuid = new Guid("9881b8bf-1e07-46cf-8eb0-ff08b06b4e1e");

		// Token: 0x0400CE31 RID: 52785
		private static readonly Guid CompatRangeKeyPropertyKillSwitchGuid = new Guid("cc3ab8a8-d5cf-4bfb-b24c-6d977149e728");

		// Token: 0x0400CE32 RID: 52786
		private static readonly Guid MSSPAuthRealmPropertyKillSwitchGuid = new Guid("f1adfcb9-b483-474f-a57c-a66e8ae2e246");

		// Token: 0x0400CE33 RID: 52787
		private static readonly Guid PortalUrlPropertyKillSwitchGuid = new Guid("57d6c93c-dc2c-4966-b233-c9d674018d6c");

		// Token: 0x0400CE34 RID: 52788
		private static readonly Guid TenantAdministrationSiteIdPropertyKillSwitchGuid = new Guid("5e1dfd5b-708f-41d8-bceb-9f4d692a8147");

		// Token: 0x0400CE35 RID: 52789
		private static readonly Guid TenantLicensesPropertyKillSwitchGuid = new Guid("ec54159a-b7c4-415a-96c1-1b594d702fee");

		// Token: 0x0400CE36 RID: 52790
		private static readonly Guid UserAccountDirectoryPathPropertyKillSwitchGuid = new Guid("7ba4ea8b-aa04-4050-a737-58821a673cbf");

		// Token: 0x0400CE37 RID: 52791
		private static readonly Guid SitePagesPropertyKillSwitchGuid = new Guid("CABFDAF5-850E-41E4-A6DB-1BD7323C8FF2");

		// Token: 0x0400CE38 RID: 52792
		private static readonly Guid TenantPreviewPropertyKillSwitchGuid = new Guid("2bbefb2c-3e11-42c5-8a86-f45be79edafd");

		// Token: 0x0400CE39 RID: 52793
		private static readonly Guid IPAddressEnforcementPropertyKillSwitchGuid = new Guid("5A0AA030-BC2F-4E07-85B9-2F93C5CD30EA");

		// Token: 0x0400CE3A RID: 52794
		private static readonly Guid ExternServicesOffPropertyKillSwitchGuid = new Guid("6D5A6B32-828C-40F9-AE9A-E873D6DBE541");

		// Token: 0x0400CE3B RID: 52795
		private static readonly Guid SitePrefixSharingMapPropertyKillSwitchGuid = new Guid("E8DE9D9C-D6B3-42E7-AB6E-8D52A309008D");

		// Token: 0x0400CE3C RID: 52796
		private static readonly Guid CollaborationTypeKeyPropertyKillSwitchGuid = new Guid("f2a56088-5f61-4f6f-825a-749b4aeb42b0");

		// Token: 0x0400CE3D RID: 52797
		private static readonly Guid __AllowStoreOEPropertyKillSwitchGuid = new Guid("0b14e91f-1818-47e6-b682-3acf4793837f");

		// Token: 0x0400CE3E RID: 52798
		private static readonly Guid SSCParentUrlPropertyKillSwitchGuid = new Guid("023f2a45-d9ab-4a59-bfc0-3046fa53f038");

		// Token: 0x0400CE3F RID: 52799
		private static readonly Guid SitePrefixNoACPMapPropertyKillSwitchGuid = new Guid("95247848-d3aa-4067-a210-bc3a40711bd6");

		// Token: 0x0400CE40 RID: 52800
		private static readonly Guid PolicyCenterUrlPropertyKillSwitchGuid = new Guid("172d3e83-73a4-484a-9e7d-53188b327e04");

		// Token: 0x0400CE41 RID: 52801
		private static readonly Guid MsoTenantIdPropertyKillSwitchGuid = new Guid("5a2e09ce-ca23-4e50-ad7f-5c7d9a2a9e25");

		// Token: 0x0400CE42 RID: 52802
		private static readonly Guid IsHybridUnifiedPolicyEnabledPropertyKillSwitchGuid = new Guid("05b69b33-f2c2-4975-944b-aaf1e3d748b5");

		// Token: 0x0400CE43 RID: 52803
		private static readonly Guid OAuthRealmPropertyKillSwitchGuid = new Guid("67c71dff-3bc2-4f20-9a82-74ba10158633");

		// Token: 0x0400CE44 RID: 52804
		private static readonly Guid ExchangeSiteMailboxEnableAutodiscoverPropertyKillSwitchGuid = new Guid("0d228a5e-7bd8-4547-8d11-872d5d41c89f");

		// Token: 0x0400CE45 RID: 52805
		private static readonly Guid ExchangeAutodiscoverDomainPropertyKillSwitchGuid = new Guid("b7672e30-d999-421e-b0e8-8b26718c512a");

		// Token: 0x0400CE46 RID: 52806
		private static readonly Guid ExchangeSiteMailboxECPTemplatePropertyKillSwitchGuid = new Guid("0ee74868-d24f-4766-94ac-ee43b31b5cff");

		// Token: 0x0400CE47 RID: 52807
		private static readonly Guid ExchangeSiteMailboxOWATemplatePropertyKillSwitchGuid = new Guid("5e789f43-4852-4401-8ca0-de61a3480d5d");

		// Token: 0x0400CE48 RID: 52808
		private static readonly Guid ExchangeTeamMailboxDomainPropertyKillSwitchGuid = new Guid("13972ebe-e9ed-4a3f-a6af-68138b591f5a");

		// Token: 0x0400CE49 RID: 52809
		private static readonly Guid ExternalService_ExchangeOnlineDomainPropertyKillSwitchGuid = new Guid("abe9b3bd-baa2-41e6-a7be-ae1e3471190e");

		// Token: 0x0400CE4A RID: 52810
		private static readonly Guid ExternalService_ExchangeSiteMailboxECPTemplatePropertyKillSwitchGuid = new Guid("082e60e7-55a6-4ed5-804e-b0af58ca20d9");

		// Token: 0x0400CE4B RID: 52811
		private static readonly Guid ExternalService_ExchangeSiteMailboxOWATemplatePropertyKillSwitchGuid = new Guid("dd4bcc9a-9c74-48bd-9716-1b0ef6ea428f");

		// Token: 0x0400CE4C RID: 52812
		private static readonly Guid ExchangeTeamMailboxEmailAddressPropertyKillSwitchGuid = new Guid("7233004d-d2a6-42f3-945e-846d625c4c3d");

		// Token: 0x0400CE4D RID: 52813
		private static readonly Guid ExchangeTeamMailboxSiteCollectionUrlPropertyKillSwitchGuid = new Guid("833e0a45-ec99-4324-9473-c33eb92d8804");

		// Token: 0x0400CE4E RID: 52814
		private static readonly Guid ExchangeTeamMailboxSiteIDPropertyKillSwitchGuid = new Guid("b22c0e0e-758c-4b7c-98f5-923a6f6d5089");

		// Token: 0x0400CE4F RID: 52815
		private static readonly Guid ExchangeTeamMailboxOWAUrlPropertyKillSwitchGuid = new Guid("08da9e1a-a15c-4d99-80c5-2853924ed708");

		// Token: 0x0400CE50 RID: 52816
		private static readonly Guid SharingEverEnabledPropertyKillSwitchGuid = new Guid("59bb5cdf-749c-4c06-8dd4-df1be208f4dc");

		// Token: 0x0400CE51 RID: 52817
		private static readonly Guid GuestSharingEnabledPropertyKillSwitchGuid = new Guid("d0658eb7-6a75-4707-ac68-dc7b95f8b5e0");

		// Token: 0x0400CE52 RID: 52818
		private static readonly Guid ShowExternalSharingWarningPropertyKillSwitchGuid = new Guid("65772ab9-0df9-4e4d-a995-97a66e4b8fc6");

		// Token: 0x0400CE53 RID: 52819
		private static readonly Guid ShowExternalSharingTipsPropertyKillSwitchGuid = new Guid("dbbc5e05-47ce-4da3-9daa-14eee82f2812");

		// Token: 0x0400CE54 RID: 52820
		private static readonly Guid ExternalSharingHelpLinkPropertyKillSwitchGuid = new Guid("1bf0e17e-d29e-4ca8-b086-c9c454262491");

		// Token: 0x0400CE55 RID: 52821
		private static readonly Guid AllUserClaimEnabledPropertyKillSwitchGuid = new Guid("c7aae2d8-4b2f-4c9d-aa57-ff2c0e98f4e5");

		// Token: 0x0400CE56 RID: 52822
		private static readonly Guid EveryoneClaimEnabledPropertyKillSwitchGuid = new Guid("d2370f48-992d-41d1-aa1a-79a97d39a37f");

		// Token: 0x0400CE57 RID: 52823
		private static readonly Guid OfficeClientADALDisabledPropertyKillSwitchGuid = new Guid("be5b07b7-bf7b-4395-bd74-1ef5a1df192b");

		// Token: 0x0400CE58 RID: 52824
		private static readonly Guid DutyOfCarePeoplePickerPropertyKillSwitchGuid = new Guid("f57e940e-fd4b-4839-804a-2c3dbd6fddce");

		// Token: 0x0400CE59 RID: 52825
		private static readonly Guid BlockMsoFbaAndIdcrlChallengesPropertyKillSwitchGuid = new Guid("74f5aa50-5190-44a6-997b-3c2200342606");

		// Token: 0x0400CE5A RID: 52826
		private static readonly Guid IPAddressAllowListPropertyKillSwitchGuid = new Guid("0a5f7e32-6d03-47c6-a572-ea4230834f6d");

		// Token: 0x0400CE5B RID: 52827
		private static readonly Guid IPAddressWACTokenLifetimePropertyKillSwitchGuid = new Guid("b482f26c-c63e-4aff-a2b2-fd4996d675d4");

		// Token: 0x0400CE5C RID: 52828
		private static readonly Guid ShowPeoplePickerSuggestionsForGuestUsersPropertyKillSwitchGuid = new Guid("397e60f3-7273-4478-8b98-e77956c336b5");

		// Token: 0x0400CE5D RID: 52829
		private static readonly Guid EveryoneExceptExternalClaimEnabledPropertyKillSwitchGuid = new Guid("72ed1f51-2b39-43ee-aa99-53bf50d80caf");

		// Token: 0x0400CE5E RID: 52830
		private static readonly Guid PreventExternalUsersFromResharingPropertyKillSwitchGuid = new Guid("225f51f6-39bc-4b36-9153-ca5fd45f1120");

		// Token: 0x0400CE5F RID: 52831
		private static readonly Guid ODBMembersCanSharePropertyKillSwitchGuid = new Guid("b759ab46-1bac-432c-94c3-d797ea96b5e5");

		// Token: 0x0400CE60 RID: 52832
		private static readonly Guid ODBAccessRequestsPropertyKillSwitchGuid = new Guid("701c9d08-94d3-4ede-8aac-fa208d6c4419");

		// Token: 0x0400CE61 RID: 52833
		private static readonly Guid RequireAcceptingAccountMatchInvitedAccountPropertyKillSwitchGuid = new Guid("2c472f9a-16bb-42af-8100-e481e4d92d73");

		// Token: 0x0400CE62 RID: 52834
		private static readonly Guid ProvisionSharedWithEveryoneFolderPropertyKillSwitchGuid = new Guid("534089a1-c87f-491a-a89b-a2fb313d9b39");

		// Token: 0x0400CE63 RID: 52835
		private static readonly Guid DefaultSharingLinkTypePropertyKillSwitchGuid = new Guid("9e6cbd8b-d4c8-4c7a-a30f-b7a163f4c3ce");

		// Token: 0x0400CE64 RID: 52836
		private static readonly Guid FolderAnonymousLinkPermissionPropertyKillSwitchGuid = new Guid("4e9f8355-5da8-4e60-a5d0-fd39fcf82817");

		// Token: 0x0400CE65 RID: 52837
		private static readonly Guid FileAnonymousLinkPermissionPropertyKillSwitchGuid = new Guid("159d4db6-1850-4e5e-93a3-8184e890b7f6");

		// Token: 0x0400CE66 RID: 52838
		private static readonly Guid WhoCanShareAllowListPropertyKillSwitchGuid = new Guid("819a9df0-baf1-451a-b11b-aa6f6f72f3db");

		// Token: 0x0400CE67 RID: 52839
		private static readonly Guid OwnerNotificationResharePropertyKillSwitchGuid = new Guid("4ae266c7-6926-4a4a-996c-349771d1c473");

		// Token: 0x0400CE68 RID: 52840
		private static readonly Guid OwnerNotificationAcceptPropertyKillSwitchGuid = new Guid("a0739a27-f634-445e-ad91-416a44928f6b");

		// Token: 0x0400CE69 RID: 52841
		private static readonly Guid TenantWhrValuePropertyKillSwitchGuid = new Guid("80cdbb09-bc54-4c6a-a49f-608d23563eb5");

		// Token: 0x0400CE6A RID: 52842
		private static readonly Guid EnableGuestSignInAccelerationPropertyKillSwitchGuid = new Guid("3358e4e7-e004-4c96-a03d-699f0b4edd2f");

		// Token: 0x0400CE6B RID: 52843
		private static readonly Guid TenantEnableWebDavCookieIssuancePropertyKillSwitchGuid = new Guid("b0ecd0d6-799a-49dc-8572-c84b019ebdb5");

		// Token: 0x0400CE6C RID: 52844
		private static readonly Guid BccExternalSharingInvitationsPropertyKillSwitchGuid = new Guid("eb69be40-4950-48b8-9db8-0d66094b94d1");

		// Token: 0x0400CE6D RID: 52845
		private static readonly Guid BccExternalSharingInvitationsListPropertyKillSwitchGuid = new Guid("694895c2-7967-4dc6-9114-6c707c8b15dc");

		// Token: 0x0400CE6E RID: 52846
		private static readonly Guid RequireAnonymousLinksExpireInDaysPropertyKillSwitchGuid = new Guid("597ca4a6-448e-40ff-a348-26c59f12863c");

		// Token: 0x0400CE6F RID: 52847
		private static readonly Guid DomainRestrictionModePropPropertyKillSwitchGuid = new Guid("f987dcfe-e420-4422-9dd5-556b017e1672");

		// Token: 0x0400CE70 RID: 52848
		private static readonly Guid UseFindPeopleInPeoplePickerPropertyKillSwitchGuid = new Guid("144a4436-976f-4535-8071-f67af20bbf53");

		// Token: 0x0400CE71 RID: 52849
		private static readonly Guid BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicyPropertyKillSwitchGuid = new Guid("1fa8b8aa-c4b1-4189-bb91-b62a3c4f9516");

		// Token: 0x0400CE72 RID: 52850
		private static readonly Guid BlockDownloadOfAllFilesOnUnmanagedDevicesPolicyPropertyKillSwitchGuid = new Guid("8d8f674d-f950-4a3c-a824-0421d15b5d38");

		// Token: 0x0400CE73 RID: 52851
		private static readonly Guid BlockDownloadOfViewableFilesForGuestsPolicyPropertyKillSwitchGuid = new Guid("7145d707-8238-4252-9cb2-03df04ed39c2");

		// Token: 0x0400CE74 RID: 52852
		private static readonly Guid BlockDownloadOfAllFilesForGuestsPolicyPropertyKillSwitchGuid = new Guid("cf638e8f-87e3-4560-bc87-5c748fb8a77c");

		// Token: 0x0400CE75 RID: 52853
		private static readonly Guid YammerActivatedDomainEffectiveDatePropertyKillSwitchGuid = new Guid("2caae336-af31-48c1-b9a1-4ea8e29ef26b");

		// Token: 0x0400CE76 RID: 52854
		private static readonly Guid InfoPath_AllowUserFormBrowser_RenderingPropertyKillSwitchGuid = new Guid("6940ff2f-7d9d-46af-ae84-1f628ced6fd3");

		// Token: 0x0400CE77 RID: 52855
		private static readonly Guid InfoPath_AllowUserFormBrowser_EnablinPropertyKillSwitchGuid = new Guid("3836033f-48bf-4b71-b2bb-a8437bd625e9");

		// Token: 0x0400CE78 RID: 52856
		private static readonly Guid InfoPath_ExemptUserAgents_CustomizePropertyKillSwitchGuid = new Guid("d39fc36f-8542-4503-82fc-1bd884bbc539");

		// Token: 0x0400CE79 RID: 52857
		private static readonly Guid NewTenantEligibilityEvaluationDatePropertyKillSwitchGuid = new Guid("b57cee5c-7191-45cd-8d25-86a7126c4155");

		// Token: 0x0400CE7A RID: 52858
		private static readonly Guid SiteCreationModePropertyKillSwitchGuid = new Guid("2dd17474-8044-49ea-b715-824210b58df6");

		// Token: 0x0400CE7B RID: 52859
		private static readonly Guid CanControlSiteCreationModePropertyKillSwitchGuid = new Guid("0213b15e-1d33-47e7-a92d-cc56017b2dfd");

		// Token: 0x0400CE7C RID: 52860
		private static readonly Guid TenantCanControlSiteCreationModePropertyKillSwitchGuid = new Guid("46d8523f-42f8-44ee-b511-592e3b60085f");

		// Token: 0x0400CE7D RID: 52861
		private static readonly Guid CtrlCreateModePropertyKillSwitchGuid = new Guid("4166ea59-0214-42df-93d9-295917ea48d8");

		// Token: 0x0400CE7E RID: 52862
		private static readonly Guid FeatureIdsPropertyKillSwitchGuid = new Guid("8b9998df-05ad-4f5d-8f43-1c7ea110a56d");

		// Token: 0x0400CE7F RID: 52863
		private static readonly Guid WorkflowServiceAddressPropertyKillSwitchGuid = new Guid("e6e041bf-286c-4569-882b-ab26b5f8c809");

		// Token: 0x0400CE80 RID: 52864
		private static readonly Guid WorkflowServiceAccessControlUriPropertyKillSwitchGuid = new Guid("a908bad0-bba6-4d47-a3fa-295e6da96dfb");

		// Token: 0x0400CE81 RID: 52865
		private static readonly Guid WorkflowServiceSecurityIssuerNamePropertyKillSwitchGuid = new Guid("fce9481a-fd55-4c51-b332-a41be8c3de68");

		// Token: 0x0400CE82 RID: 52866
		private static readonly Guid WorkflowServiceSecurityIssuerTokenPropertyKillSwitchGuid = new Guid("cc0ba40f-a39b-457e-8d9c-dc8b960bff72");

		// Token: 0x0400CE83 RID: 52867
		private static readonly Guid WorkflowServicePrincipalNamePropertyKillSwitchGuid = new Guid("d4ca9e1d-f071-48cb-8109-7d508274b31d");

		// Token: 0x0400CE84 RID: 52868
		private static readonly Guid HostnamePropertyKillSwitchGuid = new Guid("956eec99-8724-46e8-b151-90e51e7a90f3");

		// Token: 0x0400CE85 RID: 52869
		private static readonly Guid KeyGroupIdPropertyKillSwitchGuid = new Guid("70f1ab93-d963-4bb9-abee-01b637ee59b2");

		// Token: 0x0400CE86 RID: 52870
		private static readonly Guid SecurityStatePropertyKillSwitchGuid = new Guid("9bbf410f-1d0c-4f2e-b88f-60334b2990b2");

		// Token: 0x0400CE87 RID: 52871
		private static readonly Guid TenantIdPropertyKillSwitchGuid = new Guid("317cc6e8-41ff-493b-8507-e2a4590c3567");

		// Token: 0x0400CE88 RID: 52872
		private static readonly Guid WorkflowTenantRegistrationStatePropertyKillSwitchGuid = new Guid("ab65aec8-447d-42a3-b150-c12e739d31f5");

		// Token: 0x0400CE89 RID: 52873
		private static readonly Guid WorkflowConnectedStatePropertyKillSwitchGuid = new Guid("63a4eec7-f674-475c-85cb-8a43105b2b23");

		// Token: 0x0400CE8A RID: 52874
		private static readonly Guid SRCH_ENH_FTR_URLPropertyKillSwitchGuid = new Guid("9296f7a5-7b1a-446a-aed1-b6c3d6b4aaea");

		// Token: 0x0400CE8B RID: 52875
		private static readonly Guid SSCShowPropertyKillSwitchGuid = new Guid("bfc857c4-48ac-4023-b6d3-6a1010c961a0");

		// Token: 0x0400CE8C RID: 52876
		private static readonly Guid SSSCNoACPPropertyKillSwitchGuid = new Guid("da008612-ab19-4984-b8dd-c64021f6e90b");

		// Token: 0x0400CE8D RID: 52877
		private static readonly Guid SSC2ndAdminPropertyKillSwitchGuid = new Guid("0714f030-016d-4533-847e-c267d683a916");

		// Token: 0x0400CE8E RID: 52878
		private static readonly Guid SSCFormUrlPropertyKillSwitchGuid = new Guid("a71c26b4-3d0a-4770-97ef-dccc1e2e015f");

		// Token: 0x0400CE8F RID: 52879
		private static readonly Guid __SPOSiteIDPropertyKillSwitchGuid = new Guid("03f783ea-982b-48e7-85a2-18d6ec20eda3");

		// Token: 0x0400CE90 RID: 52880
		private static readonly Guid SSCShowNewGroupPropertyKillSwitchGuid = new Guid("ee47ff3c-08de-4a3e-9ecf-134ed9ef38a0");

		// Token: 0x0400CE91 RID: 52881
		private static readonly Guid SSCShowNewGroupManagedPathPropertyKillSwitchGuid = new Guid("c0b8166c-d79a-42ed-8847-035096f8467a");

		// Token: 0x0400CE92 RID: 52882
		private static readonly Guid NoAccessRedirectUrlPropertyKillSwitchGuid = new Guid("1e1f3900-caff-4ec4-85aa-9769c14beaca");

		// Token: 0x0400CE93 RID: 52883
		private static readonly Guid RoamAppsPropertyKillSwitchGuid = new Guid("2625ad2c-2dec-4cfe-9365-90f0f631fd4a");

		// Token: 0x0400CE94 RID: 52884
		private static readonly Guid AutoDisablePreviewFeaturesPropertyKillSwitchGuid = new Guid("ba96bbe5-d7b6-436f-b4b9-e2a67f3e2b60");

		// Token: 0x0400CE95 RID: 52885
		private static readonly Guid IPFSFormsTenantAdminEnabledPropertyKillSwitchGuid = new Guid("bf1435e2-243f-4a31-a8eb-b61333e48545");

		// Token: 0x0400CE96 RID: 52886
		private static readonly Guid YammerSwitchEffectivePropertyKillSwitchGuid = new Guid("e61f514d-bb5b-4d1e-a00f-8f4dd72fa22d");

		// Token: 0x0400CE97 RID: 52887
		private static readonly Guid YammerEnabledPropertyKillSwitchGuid = new Guid("73193dc5-7908-4a09-a2f4-4627259c73e4");

		// Token: 0x0400CE98 RID: 52888
		private static readonly Guid __AppCatSiteIdPropertyKillSwitchGuid = new Guid("77a055f9-e9a1-4d8a-b592-3704280b5a86");

		// Token: 0x0400CE99 RID: 52889
		private static readonly Guid __AppCatListIdPropertyKillSwitchGuid = new Guid("48fa2189-344e-4edf-8730-079c1721c8f4");

		// Token: 0x0400CE9A RID: 52890
		private static readonly Guid PointPublishingHubSiteUrlPropertyKillSwitchGuid = new Guid("5da14ef2-13f3-4684-bd4b-c4d5bf9d17b8");

		// Token: 0x0400CE9B RID: 52891
		private static readonly Guid VideoPortalSiteUrlPropertyKillSwitchGuid = new Guid("ced76e5a-8a84-4b76-a270-f2397f120328");

		// Token: 0x0400CE9C RID: 52892
		private static readonly Guid CloudVideoServiceUrlPropertyKillSwitchGuid = new Guid("76323779-799c-4ddd-819a-75929a1c1676");

		// Token: 0x0400CE9D RID: 52893
		private static readonly Guid CloudVideoServiceAccountIdPropertyKillSwitchGuid = new Guid("086f93cd-0d1f-46c9-87af-6042e76aef78");

		// Token: 0x0400CE9E RID: 52894
		private static readonly Guid HasPointPublishingCommunitySiteBeenCreatedPropertyPropertyKillSwitchGuid = new Guid("22de8ba0-87bc-45aa-8f8f-9552e88e3448");

		// Token: 0x0400CE9F RID: 52895
		private static readonly Guid SPSocialEnabledPropertyKillSwitchGuid = new Guid("408c400f-88bd-440e-ab88-d5c42ac8c23c");

		// Token: 0x0400CEA0 RID: 52896
		private static readonly Guid PTCWebPartLimitDisabledPropertyKillSwitchGuid = new Guid("2d7273ba-3fd2-4481-907e-e411329d4c9a");

		// Token: 0x0400CEA1 RID: 52897
		private static readonly Guid AnonymousLinksExpirationModifiedDatePropertyKillSwitchGuid = new Guid("e0104afb-ed07-4718-9d71-0e6754ae6397");

		// Token: 0x0400CEA2 RID: 52898
		private static readonly Guid ShowNGSCDialogForSyncOnODBPropertyKillSwitchGuid = new Guid("9c2d3134-6b37-487c-bb6e-ba70889ef913");

		// Token: 0x0400CEA3 RID: 52899
		private static readonly Guid IsPublicCdnEnabledPropertyKillSwitchGuid = new Guid("be954d0d-dff1-409c-b2be-e7cf88613ab9");

		// Token: 0x0400CEA4 RID: 52900
		private static readonly Guid PublicCdnOriginsPropertyKillSwitchGuid = new Guid("d919ed97-c5d6-4667-a3e8-dcd867478818");

		// Token: 0x0400CEA5 RID: 52901
		private static readonly Guid PublicCdnAllowedExtensionsPropertyKillSwitchGuid = new Guid("65b284a1-010b-4d55-92d2-47f49b512d7b");

		// Token: 0x0400CEA6 RID: 52902
		private static readonly Guid SdnHiveConfigurationPropertyKillSwitchGuid = new Guid("45635156-bb2a-4d96-b2ae-819d5db0d807");

		// Token: 0x0400CEA7 RID: 52903
		private static readonly Guid ip_LastTenantPolicyProcessedSiteAndDbPropertyKillSwitchGuid = new Guid("699a1291-60a4-4b87-8e48-1032347694bf");

		// Token: 0x0400CEA8 RID: 52904
		private static readonly Guid IrmServerUrlPropertyKillSwitchGuid = new Guid("63200f04-b4e6-4ff1-82bf-d81656820e1b");

		// Token: 0x0400CEA9 RID: 52905
		private static readonly Guid SiteCollectionLimitPropertyKillSwitchGuid = new Guid("241328f5-7070-45fc-a020-266ebfd73e17");

		// Token: 0x0400CEAA RID: 52906
		private static readonly Guid PrivateCdnOriginAuthKeyPropertyKillSwitchGuid = new Guid("cfa2c6f5-4836-4b28-afc9-af3fc4c72701");

		// Token: 0x0400CEAB RID: 52907
		private static readonly Guid IsPrivateCdnEnabledV2PropertyKillSwitchGuid = new Guid("295a4405-76ee-4cd2-9a46-5e88595956b6");

		// Token: 0x0400CEAC RID: 52908
		private static readonly Guid IsPublicCdnEnabledV2PropertyKillSwitchGuid = new Guid("97a329b9-7226-4f5a-943e-c97c880e67f9");

		// Token: 0x0400CEAD RID: 52909
		private static readonly Guid ClientSideAppUpdateTimePropertyKillSwitchGuid = new Guid("8935fbf8-c129-4145-b75e-e7a3ddf7d735");

		// Token: 0x0400CEAE RID: 52910
		private static readonly Guid GoldenLoopEnabledPropertyKillSwitchGuid = new Guid("DA7BD177-2817-43A8-B609-5438B9C4EC9F");

		// Token: 0x0400CEAF RID: 52911
		private static readonly Guid IdleSessionSignOutForUnmanagedDevicesPropertyKillSwitchGuid = new Guid("6af34cc4-e725-4cb6-87be-fc260359cccf");

		// Token: 0x0400CEB0 RID: 52912
		private static readonly Guid DisplayNamesOfFileViewersPropertyKillSwitchGuid = new Guid("447E1893-4884-433D-84FA-B422640A30FA");

		// Token: 0x0400CEB1 RID: 52913
		private static readonly Guid FilePickerExternalImageSearchEnabledsPropertyKillSwitchGuid = new Guid("7A6658F5-95A7-4494-A948-A44F891356B8");

		// Token: 0x0400CEB2 RID: 52914
		private static readonly Guid SiteSessionsDailyLimitPropertyKillSwitchGuid = new Guid("DA762F94-0DF2-4E47-98DD-C0A426876150");

		// Token: 0x0400CEB3 RID: 52915
		private static readonly Guid ReadyForBringYourOwnKeyPropertyKillSwitchGuid = new Guid("dfcb85bb-d7ef-438e-a9e7-2f71d607cc3e");

		// Token: 0x0400CEB4 RID: 52916
		private static readonly Guid ExplorerViewPropertyKillSwitchGuid = new Guid("549DC445-C686-43DD-B2B9-392F88D1F2AA");

		// Token: 0x0400CEB5 RID: 52917
		private bool m_isAdminPropertyValuesFreshFromDB = true;

		// Token: 0x0400CEB6 RID: 52918
		private bool m_isPropertyValuesFreshFromDB = true;

		// Token: 0x0400CEB7 RID: 52919
		private bool m_isAdminPropertyRefreshInvoked;

		// Token: 0x0400CEB8 RID: 52920
		private bool m_isPropertyRefreshInvoked;

		// Token: 0x02001F0E RID: 7950
		private enum SiteSubcriptionGetPropertyValueSourceSetting
		{
			// Token: 0x0400CEBA RID: 52922
			UseValuesFromCache,
			// Token: 0x0400CEBB RID: 52923
			UseValuesFromDB,
			// Token: 0x0400CEBC RID: 52924
			UnAssigned
		}
	}
}
