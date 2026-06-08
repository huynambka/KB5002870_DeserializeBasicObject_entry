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

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteSubscriptionSettings
{
	private enum SiteSubcriptionGetPropertyValueSourceSetting
	{
		UseValuesFromCache,
		UseValuesFromDB,
		UnAssigned
	}

	internal const string AlwaysUseCachedValues = "AlwaysUseCachedValues:07a17ccd-3ba4-44c8-b49f-11d32a8702a3";

	internal const string AlwaysUseUncachedValues = "AlwaysUseUncachedValues:a7935d32-6fe1-4721-a225-d8c43a44f83c";

	internal const string InTenantStoreEnsureSite = "InTenantStoreEnsureSite:54f12362-d81f-4331-998c-210a2a8e1976";

	private const string SiteSubscriptionSettingsCacheKeyPrefix = "Microsoft.SharePoint.SPSiteSubscriptionSettings";

	internal const string UserAccountDirectoryPathKey = "UserAccountDirectoryPath";

	internal const string AuthRealmKey = "MS.SP.AuthRealm";

	internal const string TenantIdKey = "TenantId";

	internal const string TenantLicenseKey = "TenantLicenses";

	internal const string TenantAdministrationSiteId = "TenantAdministrationSiteId";

	internal const string TenantPortalUrl = "PortalUrl";

	internal const string TenantIsAccessOnKey = "TenantIsAccessOn";

	internal const string TenantAccessAllowNewAppKey = "TenantAccessAllowNewApp";

	internal const string TenantIsAccessExtendedAppKey = "TenantIsAccessExtended";

	internal const string TenantIsAccessEngagedAppKey = "TenantIsAccessEngaged";

	internal const string TenantPreviewModeKey = "TenantPreview";

	internal const string LegacyWorkflowKey = "LegacyWorkflow";

	internal const string AutoDisablePreviewFeaturesKey = "AutoDisablePreviewFeatures";

	internal const string ExcludeOfflineClientSyncKey = "ExcludeOfflineClientSync";

	internal const string OptOutOfGrooveBlockKey = "OptOutOfGrooveBlock";

	internal const string OptOutOfGrooveSoftBlockKey = "OptOutOfGrooveSoftBlock";

	internal const string OptedOutViaAdminPowershellKey = "OptedOutViaAdminPowershell";

	internal const string GrooveStatusModifiedViaAdminPowershellKey = "GrooveStatusModifiedViaAdminPowershell";

	internal const string InfoPathAllowUserFormBrowserEnabling = "InfoPath_AllowUserFormBrowser_Enabling";

	internal const string RestrictUnmanagedSyncClientForTenant = "RestrictUnmanagedSyncClientForTenant";

	internal const string AllowedDomainListForSyncClient = "AllowedDomainListForSyncClient";

	internal const string BlockMacSync = "BlockMacSync";

	internal const string PermissiveBrowserFileHandlingOverride = "PermissiveBrowserFileHandlingOverride";

	internal const string DisallowInfectedFileDownload = "DisallowInfectedFileDownload";

	internal const string ThirdPartyMdmEnabled = "ThirdPartyMdmEnabled";

	internal const string OptOutObjectCachePerRequest = "OptOutObjectCachePerRequest";

	internal const string SearchAllowSynchronousOption = "SearchAllowSyncOption";

	internal const string TenantHolds = "TenantHolds";

	internal const string TenantSyncExtensionExclusionEnabled = "TenantSyncExtensionExclusionEnabled";

	internal const string TenantSyncExtensionExclusionList = "TenantSyncExtensionExclusionList";

	internal const string BlockMsoFbaAndIdcrlChallenges = "SPO-BlockMsoFbaAndIdcrlChallenges";

	internal const string SubscriptionIrmServerUrl = "IrmServerUrl";

	internal const string CompatRangeKey = "CompatRangeKey";

	internal const string UpgradeDateKey = "UpgradeDateKey";

	internal const string SPListNewUXOffPropertyName = "SPListNewUXOff";

	internal const string NewSubsiteInModernOffPropertyName = "NewSubsiteInModernOff";

	internal const string DisableGroupifyPropertyName = "DisableGroupify";

	internal const string TenantComplianceSetting = "TenantComplianceSetting";

	internal const string RestrictAccessUntilScannedbyDlp = "RestrictAccessUntilScannedbyDlp";

	internal const string LastDlpDarTaskStartTimeUtc = "LastDlpDarTaskStartTimeUtc";

	internal const string LastDlpDarTaskEndTimeUtc = "LastDlpDarTaskEndTimeUtc";

	internal const string TenantEnableReviewBasedTag = "TenantEnableReviewBasedTag";

	internal const string HideSyncButtonOnODBPropertyName = "HideSyncButtonOnODB";

	internal const string ShowNGSCDialogForSyncOnODBPropertyName = "ShowNGSCDialogForSyncOnODB";

	internal const string DisableReportProblemDialog = "DisableReportProblemDialog";

	internal const string ShowNGSCDialogForSyncOnTSPropertyName = "ShowNGSCDialogForSyncOnTS";

	internal const string HideSyncSectionForTenantPropertyName = "HideSyncSectionForTenant";

	internal const string PoundPercentKey = "PoundPercent";

	internal const string MaxDomainCountsForAllowDenyListPropertyName = "MaxDomainCountsForAllowDenyList";

	internal const string ExplorerViewPropertyName = "ExplorerViewEnabled";

	private SPSiteSubscriptionMetadata m_subscriptionMetadata;

	private SPSubscriptionSettingsServiceApplicationProxy m_applicationProxy;

	private bool m_UseTenantStore;

	private bool m_IsReadOnlyModeDueToFallBack;

	private bool m_IsFundamentalSiteMissing;

	private bool m_BypassSubscriptionSettingsServiceOnWrite;

	private bool m_ShouldReadFromTenantStore;

	private bool m_UseTenantStoreForFeaturePacks;

	private Guid m_siteSubscriptionId;

	private SiteSubcriptionGetPropertyValueSourceSetting m_useCachedValues;

	private bool m_isRequestCacheMode;

	private int m_FreshnessDelayInMinutes = SPTenantStore.propertyCacheTTLInMin;

	private Dictionary<string, object> m_AdminProperties;

	private Dictionary<string, object> m_Properties;

	private HashSet<SPFeatureDefinition> m_FeatureDefinitions;

	private List<string> m_staticPropertyList;

	private static readonly Guid UseCachedValuesFromTLSInGetSettingsKillSwitch = new Guid("d1d03662-7daf-495a-804a-95544579d9e2");

	private static readonly string UseCachedValuesFromTLSInGetSettingsKillSwitchLastModifiedDate = "5/5/2017";

	private static readonly string UseCachedValuesFromTLSInGetSettingsKillSwitchLabel = "SPSiteSubscriptionSettings_UseCachedValuesFromTLSInGetSettingsKillSwitch";

	private static readonly Guid LoadPropertiesOnceDuringEnsureKillSwitch = new Guid("7a273be3-988e-4382-9383-96abd933a306");

	private static readonly string LoadPropertiesOnceDuringEnsureKillSwitchLastModifiedDate = "5/9/2017";

	private static readonly string LoadPropertiesOnceDuringEnsureKillSwitchLabel = "SPSiteSubscriptionSettings_LoadPropertiesOnceDuringEnsureKillSwitch";

	private Dictionary<string, Guid> m_PropertyKillSwitchDictionary;

	private string EnablePropertyKillSwitchModifiedDate = "02/17/2016";

	private static readonly Guid BSqmEnabledPropertyKillSwitchGuid = new Guid("9881b8bf-1e07-46cf-8eb0-ff08b06b4e1e");

	private static readonly Guid CompatRangeKeyPropertyKillSwitchGuid = new Guid("cc3ab8a8-d5cf-4bfb-b24c-6d977149e728");

	private static readonly Guid MSSPAuthRealmPropertyKillSwitchGuid = new Guid("f1adfcb9-b483-474f-a57c-a66e8ae2e246");

	private static readonly Guid PortalUrlPropertyKillSwitchGuid = new Guid("57d6c93c-dc2c-4966-b233-c9d674018d6c");

	private static readonly Guid TenantAdministrationSiteIdPropertyKillSwitchGuid = new Guid("5e1dfd5b-708f-41d8-bceb-9f4d692a8147");

	private static readonly Guid TenantLicensesPropertyKillSwitchGuid = new Guid("ec54159a-b7c4-415a-96c1-1b594d702fee");

	private static readonly Guid UserAccountDirectoryPathPropertyKillSwitchGuid = new Guid("7ba4ea8b-aa04-4050-a737-58821a673cbf");

	private static readonly Guid SitePagesPropertyKillSwitchGuid = new Guid("CABFDAF5-850E-41E4-A6DB-1BD7323C8FF2");

	private static readonly Guid TenantPreviewPropertyKillSwitchGuid = new Guid("2bbefb2c-3e11-42c5-8a86-f45be79edafd");

	private static readonly Guid IPAddressEnforcementPropertyKillSwitchGuid = new Guid("5A0AA030-BC2F-4E07-85B9-2F93C5CD30EA");

	private static readonly Guid ExternServicesOffPropertyKillSwitchGuid = new Guid("6D5A6B32-828C-40F9-AE9A-E873D6DBE541");

	private static readonly Guid SitePrefixSharingMapPropertyKillSwitchGuid = new Guid("E8DE9D9C-D6B3-42E7-AB6E-8D52A309008D");

	private static readonly Guid CollaborationTypeKeyPropertyKillSwitchGuid = new Guid("f2a56088-5f61-4f6f-825a-749b4aeb42b0");

	private static readonly Guid __AllowStoreOEPropertyKillSwitchGuid = new Guid("0b14e91f-1818-47e6-b682-3acf4793837f");

	private static readonly Guid SSCParentUrlPropertyKillSwitchGuid = new Guid("023f2a45-d9ab-4a59-bfc0-3046fa53f038");

	private static readonly Guid SitePrefixNoACPMapPropertyKillSwitchGuid = new Guid("95247848-d3aa-4067-a210-bc3a40711bd6");

	private static readonly Guid PolicyCenterUrlPropertyKillSwitchGuid = new Guid("172d3e83-73a4-484a-9e7d-53188b327e04");

	private static readonly Guid MsoTenantIdPropertyKillSwitchGuid = new Guid("5a2e09ce-ca23-4e50-ad7f-5c7d9a2a9e25");

	private static readonly Guid IsHybridUnifiedPolicyEnabledPropertyKillSwitchGuid = new Guid("05b69b33-f2c2-4975-944b-aaf1e3d748b5");

	private static readonly Guid OAuthRealmPropertyKillSwitchGuid = new Guid("67c71dff-3bc2-4f20-9a82-74ba10158633");

	private static readonly Guid ExchangeSiteMailboxEnableAutodiscoverPropertyKillSwitchGuid = new Guid("0d228a5e-7bd8-4547-8d11-872d5d41c89f");

	private static readonly Guid ExchangeAutodiscoverDomainPropertyKillSwitchGuid = new Guid("b7672e30-d999-421e-b0e8-8b26718c512a");

	private static readonly Guid ExchangeSiteMailboxECPTemplatePropertyKillSwitchGuid = new Guid("0ee74868-d24f-4766-94ac-ee43b31b5cff");

	private static readonly Guid ExchangeSiteMailboxOWATemplatePropertyKillSwitchGuid = new Guid("5e789f43-4852-4401-8ca0-de61a3480d5d");

	private static readonly Guid ExchangeTeamMailboxDomainPropertyKillSwitchGuid = new Guid("13972ebe-e9ed-4a3f-a6af-68138b591f5a");

	private static readonly Guid ExternalService_ExchangeOnlineDomainPropertyKillSwitchGuid = new Guid("abe9b3bd-baa2-41e6-a7be-ae1e3471190e");

	private static readonly Guid ExternalService_ExchangeSiteMailboxECPTemplatePropertyKillSwitchGuid = new Guid("082e60e7-55a6-4ed5-804e-b0af58ca20d9");

	private static readonly Guid ExternalService_ExchangeSiteMailboxOWATemplatePropertyKillSwitchGuid = new Guid("dd4bcc9a-9c74-48bd-9716-1b0ef6ea428f");

	private static readonly Guid ExchangeTeamMailboxEmailAddressPropertyKillSwitchGuid = new Guid("7233004d-d2a6-42f3-945e-846d625c4c3d");

	private static readonly Guid ExchangeTeamMailboxSiteCollectionUrlPropertyKillSwitchGuid = new Guid("833e0a45-ec99-4324-9473-c33eb92d8804");

	private static readonly Guid ExchangeTeamMailboxSiteIDPropertyKillSwitchGuid = new Guid("b22c0e0e-758c-4b7c-98f5-923a6f6d5089");

	private static readonly Guid ExchangeTeamMailboxOWAUrlPropertyKillSwitchGuid = new Guid("08da9e1a-a15c-4d99-80c5-2853924ed708");

	private static readonly Guid SharingEverEnabledPropertyKillSwitchGuid = new Guid("59bb5cdf-749c-4c06-8dd4-df1be208f4dc");

	private static readonly Guid GuestSharingEnabledPropertyKillSwitchGuid = new Guid("d0658eb7-6a75-4707-ac68-dc7b95f8b5e0");

	private static readonly Guid ShowExternalSharingWarningPropertyKillSwitchGuid = new Guid("65772ab9-0df9-4e4d-a995-97a66e4b8fc6");

	private static readonly Guid ShowExternalSharingTipsPropertyKillSwitchGuid = new Guid("dbbc5e05-47ce-4da3-9daa-14eee82f2812");

	private static readonly Guid ExternalSharingHelpLinkPropertyKillSwitchGuid = new Guid("1bf0e17e-d29e-4ca8-b086-c9c454262491");

	private static readonly Guid AllUserClaimEnabledPropertyKillSwitchGuid = new Guid("c7aae2d8-4b2f-4c9d-aa57-ff2c0e98f4e5");

	private static readonly Guid EveryoneClaimEnabledPropertyKillSwitchGuid = new Guid("d2370f48-992d-41d1-aa1a-79a97d39a37f");

	private static readonly Guid OfficeClientADALDisabledPropertyKillSwitchGuid = new Guid("be5b07b7-bf7b-4395-bd74-1ef5a1df192b");

	private static readonly Guid DutyOfCarePeoplePickerPropertyKillSwitchGuid = new Guid("f57e940e-fd4b-4839-804a-2c3dbd6fddce");

	private static readonly Guid BlockMsoFbaAndIdcrlChallengesPropertyKillSwitchGuid = new Guid("74f5aa50-5190-44a6-997b-3c2200342606");

	private static readonly Guid IPAddressAllowListPropertyKillSwitchGuid = new Guid("0a5f7e32-6d03-47c6-a572-ea4230834f6d");

	private static readonly Guid IPAddressWACTokenLifetimePropertyKillSwitchGuid = new Guid("b482f26c-c63e-4aff-a2b2-fd4996d675d4");

	private static readonly Guid ShowPeoplePickerSuggestionsForGuestUsersPropertyKillSwitchGuid = new Guid("397e60f3-7273-4478-8b98-e77956c336b5");

	private static readonly Guid EveryoneExceptExternalClaimEnabledPropertyKillSwitchGuid = new Guid("72ed1f51-2b39-43ee-aa99-53bf50d80caf");

	private static readonly Guid PreventExternalUsersFromResharingPropertyKillSwitchGuid = new Guid("225f51f6-39bc-4b36-9153-ca5fd45f1120");

	private static readonly Guid ODBMembersCanSharePropertyKillSwitchGuid = new Guid("b759ab46-1bac-432c-94c3-d797ea96b5e5");

	private static readonly Guid ODBAccessRequestsPropertyKillSwitchGuid = new Guid("701c9d08-94d3-4ede-8aac-fa208d6c4419");

	private static readonly Guid RequireAcceptingAccountMatchInvitedAccountPropertyKillSwitchGuid = new Guid("2c472f9a-16bb-42af-8100-e481e4d92d73");

	private static readonly Guid ProvisionSharedWithEveryoneFolderPropertyKillSwitchGuid = new Guid("534089a1-c87f-491a-a89b-a2fb313d9b39");

	private static readonly Guid DefaultSharingLinkTypePropertyKillSwitchGuid = new Guid("9e6cbd8b-d4c8-4c7a-a30f-b7a163f4c3ce");

	private static readonly Guid FolderAnonymousLinkPermissionPropertyKillSwitchGuid = new Guid("4e9f8355-5da8-4e60-a5d0-fd39fcf82817");

	private static readonly Guid FileAnonymousLinkPermissionPropertyKillSwitchGuid = new Guid("159d4db6-1850-4e5e-93a3-8184e890b7f6");

	private static readonly Guid WhoCanShareAllowListPropertyKillSwitchGuid = new Guid("819a9df0-baf1-451a-b11b-aa6f6f72f3db");

	private static readonly Guid OwnerNotificationResharePropertyKillSwitchGuid = new Guid("4ae266c7-6926-4a4a-996c-349771d1c473");

	private static readonly Guid OwnerNotificationAcceptPropertyKillSwitchGuid = new Guid("a0739a27-f634-445e-ad91-416a44928f6b");

	private static readonly Guid TenantWhrValuePropertyKillSwitchGuid = new Guid("80cdbb09-bc54-4c6a-a49f-608d23563eb5");

	private static readonly Guid EnableGuestSignInAccelerationPropertyKillSwitchGuid = new Guid("3358e4e7-e004-4c96-a03d-699f0b4edd2f");

	private static readonly Guid TenantEnableWebDavCookieIssuancePropertyKillSwitchGuid = new Guid("b0ecd0d6-799a-49dc-8572-c84b019ebdb5");

	private static readonly Guid BccExternalSharingInvitationsPropertyKillSwitchGuid = new Guid("eb69be40-4950-48b8-9db8-0d66094b94d1");

	private static readonly Guid BccExternalSharingInvitationsListPropertyKillSwitchGuid = new Guid("694895c2-7967-4dc6-9114-6c707c8b15dc");

	private static readonly Guid RequireAnonymousLinksExpireInDaysPropertyKillSwitchGuid = new Guid("597ca4a6-448e-40ff-a348-26c59f12863c");

	private static readonly Guid DomainRestrictionModePropPropertyKillSwitchGuid = new Guid("f987dcfe-e420-4422-9dd5-556b017e1672");

	private static readonly Guid UseFindPeopleInPeoplePickerPropertyKillSwitchGuid = new Guid("144a4436-976f-4535-8071-f67af20bbf53");

	private static readonly Guid BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicyPropertyKillSwitchGuid = new Guid("1fa8b8aa-c4b1-4189-bb91-b62a3c4f9516");

	private static readonly Guid BlockDownloadOfAllFilesOnUnmanagedDevicesPolicyPropertyKillSwitchGuid = new Guid("8d8f674d-f950-4a3c-a824-0421d15b5d38");

	private static readonly Guid BlockDownloadOfViewableFilesForGuestsPolicyPropertyKillSwitchGuid = new Guid("7145d707-8238-4252-9cb2-03df04ed39c2");

	private static readonly Guid BlockDownloadOfAllFilesForGuestsPolicyPropertyKillSwitchGuid = new Guid("cf638e8f-87e3-4560-bc87-5c748fb8a77c");

	private static readonly Guid YammerActivatedDomainEffectiveDatePropertyKillSwitchGuid = new Guid("2caae336-af31-48c1-b9a1-4ea8e29ef26b");

	private static readonly Guid InfoPath_AllowUserFormBrowser_RenderingPropertyKillSwitchGuid = new Guid("6940ff2f-7d9d-46af-ae84-1f628ced6fd3");

	private static readonly Guid InfoPath_AllowUserFormBrowser_EnablinPropertyKillSwitchGuid = new Guid("3836033f-48bf-4b71-b2bb-a8437bd625e9");

	private static readonly Guid InfoPath_ExemptUserAgents_CustomizePropertyKillSwitchGuid = new Guid("d39fc36f-8542-4503-82fc-1bd884bbc539");

	private static readonly Guid NewTenantEligibilityEvaluationDatePropertyKillSwitchGuid = new Guid("b57cee5c-7191-45cd-8d25-86a7126c4155");

	private static readonly Guid SiteCreationModePropertyKillSwitchGuid = new Guid("2dd17474-8044-49ea-b715-824210b58df6");

	private static readonly Guid CanControlSiteCreationModePropertyKillSwitchGuid = new Guid("0213b15e-1d33-47e7-a92d-cc56017b2dfd");

	private static readonly Guid TenantCanControlSiteCreationModePropertyKillSwitchGuid = new Guid("46d8523f-42f8-44ee-b511-592e3b60085f");

	private static readonly Guid CtrlCreateModePropertyKillSwitchGuid = new Guid("4166ea59-0214-42df-93d9-295917ea48d8");

	private static readonly Guid FeatureIdsPropertyKillSwitchGuid = new Guid("8b9998df-05ad-4f5d-8f43-1c7ea110a56d");

	private static readonly Guid WorkflowServiceAddressPropertyKillSwitchGuid = new Guid("e6e041bf-286c-4569-882b-ab26b5f8c809");

	private static readonly Guid WorkflowServiceAccessControlUriPropertyKillSwitchGuid = new Guid("a908bad0-bba6-4d47-a3fa-295e6da96dfb");

	private static readonly Guid WorkflowServiceSecurityIssuerNamePropertyKillSwitchGuid = new Guid("fce9481a-fd55-4c51-b332-a41be8c3de68");

	private static readonly Guid WorkflowServiceSecurityIssuerTokenPropertyKillSwitchGuid = new Guid("cc0ba40f-a39b-457e-8d9c-dc8b960bff72");

	private static readonly Guid WorkflowServicePrincipalNamePropertyKillSwitchGuid = new Guid("d4ca9e1d-f071-48cb-8109-7d508274b31d");

	private static readonly Guid HostnamePropertyKillSwitchGuid = new Guid("956eec99-8724-46e8-b151-90e51e7a90f3");

	private static readonly Guid KeyGroupIdPropertyKillSwitchGuid = new Guid("70f1ab93-d963-4bb9-abee-01b637ee59b2");

	private static readonly Guid SecurityStatePropertyKillSwitchGuid = new Guid("9bbf410f-1d0c-4f2e-b88f-60334b2990b2");

	private static readonly Guid TenantIdPropertyKillSwitchGuid = new Guid("317cc6e8-41ff-493b-8507-e2a4590c3567");

	private static readonly Guid WorkflowTenantRegistrationStatePropertyKillSwitchGuid = new Guid("ab65aec8-447d-42a3-b150-c12e739d31f5");

	private static readonly Guid WorkflowConnectedStatePropertyKillSwitchGuid = new Guid("63a4eec7-f674-475c-85cb-8a43105b2b23");

	private static readonly Guid SRCH_ENH_FTR_URLPropertyKillSwitchGuid = new Guid("9296f7a5-7b1a-446a-aed1-b6c3d6b4aaea");

	private static readonly Guid SSCShowPropertyKillSwitchGuid = new Guid("bfc857c4-48ac-4023-b6d3-6a1010c961a0");

	private static readonly Guid SSSCNoACPPropertyKillSwitchGuid = new Guid("da008612-ab19-4984-b8dd-c64021f6e90b");

	private static readonly Guid SSC2ndAdminPropertyKillSwitchGuid = new Guid("0714f030-016d-4533-847e-c267d683a916");

	private static readonly Guid SSCFormUrlPropertyKillSwitchGuid = new Guid("a71c26b4-3d0a-4770-97ef-dccc1e2e015f");

	private static readonly Guid __SPOSiteIDPropertyKillSwitchGuid = new Guid("03f783ea-982b-48e7-85a2-18d6ec20eda3");

	private static readonly Guid SSCShowNewGroupPropertyKillSwitchGuid = new Guid("ee47ff3c-08de-4a3e-9ecf-134ed9ef38a0");

	private static readonly Guid SSCShowNewGroupManagedPathPropertyKillSwitchGuid = new Guid("c0b8166c-d79a-42ed-8847-035096f8467a");

	private static readonly Guid NoAccessRedirectUrlPropertyKillSwitchGuid = new Guid("1e1f3900-caff-4ec4-85aa-9769c14beaca");

	private static readonly Guid RoamAppsPropertyKillSwitchGuid = new Guid("2625ad2c-2dec-4cfe-9365-90f0f631fd4a");

	private static readonly Guid AutoDisablePreviewFeaturesPropertyKillSwitchGuid = new Guid("ba96bbe5-d7b6-436f-b4b9-e2a67f3e2b60");

	private static readonly Guid IPFSFormsTenantAdminEnabledPropertyKillSwitchGuid = new Guid("bf1435e2-243f-4a31-a8eb-b61333e48545");

	private static readonly Guid YammerSwitchEffectivePropertyKillSwitchGuid = new Guid("e61f514d-bb5b-4d1e-a00f-8f4dd72fa22d");

	private static readonly Guid YammerEnabledPropertyKillSwitchGuid = new Guid("73193dc5-7908-4a09-a2f4-4627259c73e4");

	private static readonly Guid __AppCatSiteIdPropertyKillSwitchGuid = new Guid("77a055f9-e9a1-4d8a-b592-3704280b5a86");

	private static readonly Guid __AppCatListIdPropertyKillSwitchGuid = new Guid("48fa2189-344e-4edf-8730-079c1721c8f4");

	private static readonly Guid PointPublishingHubSiteUrlPropertyKillSwitchGuid = new Guid("5da14ef2-13f3-4684-bd4b-c4d5bf9d17b8");

	private static readonly Guid VideoPortalSiteUrlPropertyKillSwitchGuid = new Guid("ced76e5a-8a84-4b76-a270-f2397f120328");

	private static readonly Guid CloudVideoServiceUrlPropertyKillSwitchGuid = new Guid("76323779-799c-4ddd-819a-75929a1c1676");

	private static readonly Guid CloudVideoServiceAccountIdPropertyKillSwitchGuid = new Guid("086f93cd-0d1f-46c9-87af-6042e76aef78");

	private static readonly Guid HasPointPublishingCommunitySiteBeenCreatedPropertyPropertyKillSwitchGuid = new Guid("22de8ba0-87bc-45aa-8f8f-9552e88e3448");

	private static readonly Guid SPSocialEnabledPropertyKillSwitchGuid = new Guid("408c400f-88bd-440e-ab88-d5c42ac8c23c");

	private static readonly Guid PTCWebPartLimitDisabledPropertyKillSwitchGuid = new Guid("2d7273ba-3fd2-4481-907e-e411329d4c9a");

	private static readonly Guid AnonymousLinksExpirationModifiedDatePropertyKillSwitchGuid = new Guid("e0104afb-ed07-4718-9d71-0e6754ae6397");

	private static readonly Guid ShowNGSCDialogForSyncOnODBPropertyKillSwitchGuid = new Guid("9c2d3134-6b37-487c-bb6e-ba70889ef913");

	private static readonly Guid IsPublicCdnEnabledPropertyKillSwitchGuid = new Guid("be954d0d-dff1-409c-b2be-e7cf88613ab9");

	private static readonly Guid PublicCdnOriginsPropertyKillSwitchGuid = new Guid("d919ed97-c5d6-4667-a3e8-dcd867478818");

	private static readonly Guid PublicCdnAllowedExtensionsPropertyKillSwitchGuid = new Guid("65b284a1-010b-4d55-92d2-47f49b512d7b");

	private static readonly Guid SdnHiveConfigurationPropertyKillSwitchGuid = new Guid("45635156-bb2a-4d96-b2ae-819d5db0d807");

	private static readonly Guid ip_LastTenantPolicyProcessedSiteAndDbPropertyKillSwitchGuid = new Guid("699a1291-60a4-4b87-8e48-1032347694bf");

	private static readonly Guid IrmServerUrlPropertyKillSwitchGuid = new Guid("63200f04-b4e6-4ff1-82bf-d81656820e1b");

	private static readonly Guid SiteCollectionLimitPropertyKillSwitchGuid = new Guid("241328f5-7070-45fc-a020-266ebfd73e17");

	private static readonly Guid PrivateCdnOriginAuthKeyPropertyKillSwitchGuid = new Guid("cfa2c6f5-4836-4b28-afc9-af3fc4c72701");

	private static readonly Guid IsPrivateCdnEnabledV2PropertyKillSwitchGuid = new Guid("295a4405-76ee-4cd2-9a46-5e88595956b6");

	private static readonly Guid IsPublicCdnEnabledV2PropertyKillSwitchGuid = new Guid("97a329b9-7226-4f5a-943e-c97c880e67f9");

	private static readonly Guid ClientSideAppUpdateTimePropertyKillSwitchGuid = new Guid("8935fbf8-c129-4145-b75e-e7a3ddf7d735");

	private static readonly Guid GoldenLoopEnabledPropertyKillSwitchGuid = new Guid("DA7BD177-2817-43A8-B609-5438B9C4EC9F");

	private static readonly Guid IdleSessionSignOutForUnmanagedDevicesPropertyKillSwitchGuid = new Guid("6af34cc4-e725-4cb6-87be-fc260359cccf");

	private static readonly Guid DisplayNamesOfFileViewersPropertyKillSwitchGuid = new Guid("447E1893-4884-433D-84FA-B422640A30FA");

	private static readonly Guid FilePickerExternalImageSearchEnabledsPropertyKillSwitchGuid = new Guid("7A6658F5-95A7-4494-A948-A44F891356B8");

	private static readonly Guid SiteSessionsDailyLimitPropertyKillSwitchGuid = new Guid("DA762F94-0DF2-4E47-98DD-C0A426876150");

	private static readonly Guid ReadyForBringYourOwnKeyPropertyKillSwitchGuid = new Guid("dfcb85bb-d7ef-438e-a9e7-2f71d607cc3e");

	private static readonly Guid ExplorerViewPropertyKillSwitchGuid = new Guid("549DC445-C686-43DD-B2B9-392F88D1F2AA");

	private bool m_isAdminPropertyValuesFreshFromDB = true;

	private bool m_isPropertyValuesFreshFromDB = true;

	private bool m_isAdminPropertyRefreshInvoked;

	private bool m_isPropertyRefreshInvoked;

	public string Name
	{
		get
		{
			EnsureSubscriptionMetadata();
			return m_subscriptionMetadata.Name;
		}
	}

	internal bool MetadataExists
	{
		get
		{
			EnsureSubscriptionMetadata();
			return m_subscriptionMetadata.Exists;
		}
	}

	internal SPSiteSubscriptionIdentifier SiteSubscriptionId => new SPSiteSubscriptionIdentifier(m_siteSubscriptionId);

	internal static void ThrowIfCriticalPropertyEmpty(Guid siteSubscriptionId, string propertyName, object propertyValue, object propertyOldValue, Type propertyType)
	{
	}

	public static SPSiteSubscriptionSettings GetSettings(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		return GetSettings(serviceContext.SiteSubscriptionId);
	}

	public static SPSiteSubscriptionSettings GetSettings(SPSiteSubscription siteSubscription)
	{
		if (siteSubscription == null)
		{
			throw new ArgumentNullException("siteSubscription");
		}
		return GetSettings(siteSubscription.Id);
	}

	internal static SPSiteSubscriptionSettings GetSettings(SPSiteSubscriptionIdentifier siteSubscriptionId)
	{
		SPSiteSubscriptionSettings sPSiteSubscriptionSettings = GetCachedSettings(siteSubscriptionId);
		if (sPSiteSubscriptionSettings == null)
		{
			sPSiteSubscriptionSettings = new SPSiteSubscriptionSettings(siteSubscriptionId, SiteSubcriptionGetPropertyValueSourceSetting.UnAssigned, SPTenantStore.propertyCacheTTLInMin);
			SetCachedSettings(siteSubscriptionId, sPSiteSubscriptionSettings);
		}
		return sPSiteSubscriptionSettings;
	}

	public static SPSiteSubscriptionSettings GetSettings(SPServiceContext serviceContext, bool useCachedValues)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		return GetSettings(serviceContext);
	}

	public static SPSiteSubscriptionSettings GetSettings(SPSiteSubscription siteSubscription, bool useCachedValues)
	{
		if (siteSubscription == null)
		{
			throw new ArgumentNullException("siteSubscription");
		}
		return GetSettings(siteSubscription);
	}

	internal static SPSiteSubscriptionSettings GetSettings(SPSiteSubscriptionIdentifier siteSubscriptionId, bool useCachedValues)
	{
		return GetSettings(siteSubscriptionId);
	}

	private void LoadAllSiteSubsPropertyKillSwitch()
	{
		m_PropertyKillSwitchDictionary.Add("BSqmEnabled", BSqmEnabledPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("CompatRangeKey", CompatRangeKeyPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("MS.SP.AuthRealm", MSSPAuthRealmPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("PortalUrl", PortalUrlPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("TenantAdministrationSiteId", TenantAdministrationSiteIdPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("TenantLicenses", TenantLicensesPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("UserAccountDirectoryPath", UserAccountDirectoryPathPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SitePagesEnabled", SitePagesPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("TenantPreview", TenantPreviewPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("IPAddressEnforcement", IPAddressEnforcementPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ExternServicesOff", ExternServicesOffPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SitePrefixSharingMap", SitePrefixSharingMapPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("CollaborationTypeKey", CollaborationTypeKeyPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("__AllowStoreOE", __AllowStoreOEPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SSCParentUrl", SSCParentUrlPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SitePrefixNoACPMap", SitePrefixNoACPMapPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("PolicyCenterUrl", PolicyCenterUrlPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("MsoTenantId", MsoTenantIdPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("IsHybridUnifiedPolicyEnabled", IsHybridUnifiedPolicyEnabledPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("OAuthRealm", OAuthRealmPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ExchangeSiteMailboxEnableAutodiscover", ExchangeSiteMailboxEnableAutodiscoverPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ExchangeAutodiscoverDomain", ExchangeAutodiscoverDomainPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ExchangeSiteMailboxECPTemplate", ExchangeSiteMailboxECPTemplatePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ExchangeSiteMailboxOWATemplate", ExchangeSiteMailboxOWATemplatePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ExchangeTeamMailboxDomain", ExchangeTeamMailboxDomainPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ExternalService_ExchangeOnlineDomain", ExternalService_ExchangeOnlineDomainPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ExternalService_ExchangeSiteMailboxECPTemplate", ExternalService_ExchangeSiteMailboxECPTemplatePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ExternalService_ExchangeSiteMailboxOWATemplate", ExternalService_ExchangeSiteMailboxOWATemplatePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ExchangeTeamMailboxEmailAddress", ExchangeTeamMailboxEmailAddressPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ExchangeTeamMailboxSiteCollectionUrl", ExchangeTeamMailboxSiteCollectionUrlPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ExchangeTeamMailboxSiteID", ExchangeTeamMailboxSiteIDPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ExchangeTeamMailboxOWAUrl", ExchangeTeamMailboxOWAUrlPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SharingEverEnabled", SharingEverEnabledPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("GuestSharingEnabled", GuestSharingEnabledPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ShowExternalSharingWarning", ShowExternalSharingWarningPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ShowExternalSharingTips", ShowExternalSharingTipsPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ExternalSharingHelpLink", ExternalSharingHelpLinkPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("AllUserClaimEnabled", AllUserClaimEnabledPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("EveryoneClaimEnabled", EveryoneClaimEnabledPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("OfficeClientADALDisabled", OfficeClientADALDisabledPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("DutyOfCarePeoplePicker", DutyOfCarePeoplePickerPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SPO-BlockMsoFbaAndIdcrlChallenges", BlockMsoFbaAndIdcrlChallengesPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("IPAddressAllowList", IPAddressAllowListPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("IPAddressWACTokenLifetime", IPAddressWACTokenLifetimePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ShowPeoplePickerSuggestionsForGuestUsers", ShowPeoplePickerSuggestionsForGuestUsersPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("EveryoneExceptExternalClaimEnabled", EveryoneExceptExternalClaimEnabledPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("PreventExternalUsersFromResharing", PreventExternalUsersFromResharingPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ODBMembersCanShare", ODBMembersCanSharePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ODBAccessRequests", ODBAccessRequestsPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("RequireAcceptingAccountMatchInvitedAccount", RequireAcceptingAccountMatchInvitedAccountPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ProvisionSharedWithEveryoneFolder", ProvisionSharedWithEveryoneFolderPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("DefaultSharingLinkType", DefaultSharingLinkTypePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("FolderAnonymousLinkPermission", FolderAnonymousLinkPermissionPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("FileAnonymousLinkPermission", FileAnonymousLinkPermissionPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("WhoCanShareAllowList", WhoCanShareAllowListPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("OwnerNotificationReshare", OwnerNotificationResharePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("OwnerNotificationAccept", OwnerNotificationAcceptPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("TenantWhrValue", TenantWhrValuePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("EnableGuestSignInAcceleration", EnableGuestSignInAccelerationPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("TenantEnableWebDavCookieIssuance", TenantEnableWebDavCookieIssuancePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("BccExternalSharingInvitations", BccExternalSharingInvitationsPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("BccExternalSharingInvitationsList", BccExternalSharingInvitationsListPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("RequireAnonymousLinksExpireInDays", RequireAnonymousLinksExpireInDaysPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("DomainRestrictionModeProp", DomainRestrictionModePropPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("UseFindPeopleInPeoplePicker", UseFindPeopleInPeoplePickerPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SPO-BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy", BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicyPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SPO-BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy", BlockDownloadOfAllFilesOnUnmanagedDevicesPolicyPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SPO-BlockDownloadOfViewableFilesForGuestsPolicy", BlockDownloadOfViewableFilesForGuestsPolicyPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SPO-BlockDownloadOfAllFilesForGuestsPolicy", BlockDownloadOfAllFilesForGuestsPolicyPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SPO-IdleSessionSignOutForUnmanagedDevices", IdleSessionSignOutForUnmanagedDevicesPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("YammerActivatedDomainEffectiveDate", YammerActivatedDomainEffectiveDatePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("InfoPath_AllowUserFormBrowser_Rendering", InfoPath_AllowUserFormBrowser_RenderingPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("InfoPath_AllowUserFormBrowser_Enabling", InfoPath_AllowUserFormBrowser_EnablinPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("InfoPath_ExemptUserAgents_Customize", InfoPath_ExemptUserAgents_CustomizePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("NewTenantEligibilityEvaluationDate", NewTenantEligibilityEvaluationDatePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SiteCreationMode", SiteCreationModePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("CanControlSiteCreationMode", CanControlSiteCreationModePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("TenantCanControlSiteCreationMode", TenantCanControlSiteCreationModePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("CtrlCreateMode", CtrlCreateModePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("FeatureIds", FeatureIdsPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("WorkflowServiceAddress", WorkflowServiceAddressPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("WorkflowServiceAccessControlUri", WorkflowServiceAccessControlUriPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("WorkflowServiceSecurityIssuerName", WorkflowServiceSecurityIssuerNamePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("WorkflowServiceSecurityIssuerToken", WorkflowServiceSecurityIssuerTokenPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("WorkflowServicePrincipalName", WorkflowServicePrincipalNamePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("Hostname", HostnamePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("KeyGroupId", KeyGroupIdPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SecurityState", SecurityStatePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("TenantId", TenantIdPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("WorkflowTenantRegistrationState", WorkflowTenantRegistrationStatePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("WorkflowConnectedState", WorkflowConnectedStatePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SRCH_ENH_FTR_URL", SRCH_ENH_FTR_URLPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SSCShow", SSCShowPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SSSCNoACP", SSSCNoACPPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SSC2ndAdmin", SSC2ndAdminPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SSCFormUrl", SSCFormUrlPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("__SPOSiteID", __SPOSiteIDPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SSCShowNewGroup", SSCShowNewGroupPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SSCShowNewGroupManagedPath", SSCShowNewGroupManagedPathPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("NoAccessRedirectUrl", NoAccessRedirectUrlPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("RoamApps", RoamAppsPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("AutoDisablePreviewFeatures", AutoDisablePreviewFeaturesPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("IPFSFormsTenantAdminEnabled", IPFSFormsTenantAdminEnabledPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("YammerSwitchEffective", YammerSwitchEffectivePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("YammerEnabled", YammerEnabledPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("__AppCatSiteId", __AppCatSiteIdPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("__AppCatListId", __AppCatListIdPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("PointPublishingHubSiteUrl", PointPublishingHubSiteUrlPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("VideoPortalSiteUrl", VideoPortalSiteUrlPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("CloudVideoServiceUrl", CloudVideoServiceUrlPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("CloudVideoServiceAccountId", CloudVideoServiceAccountIdPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("HasPointPublishingCommunitySiteBeenCreatedProperty", HasPointPublishingCommunitySiteBeenCreatedPropertyPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SPSocialEnabled", SPSocialEnabledPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("PTCWebPartLimitDisabled", PTCWebPartLimitDisabledPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("AnonymousLinksExpirationModifiedDate", AnonymousLinksExpirationModifiedDatePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ShowNGSCDialogForSyncOnODB", ShowNGSCDialogForSyncOnODBPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("IsPublicCdnEnabled", IsPublicCdnEnabledPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("PublicCdnOrigins", PublicCdnOriginsPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("PublicCdnAllowedExtensions", PublicCdnAllowedExtensionsPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SdnHiveConfiguration", SdnHiveConfigurationPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ip_LastTenantPolicyProcessedSiteAndDb", ip_LastTenantPolicyProcessedSiteAndDbPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("IrmServerUrl", IrmServerUrlPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SiteCollectionLimit", SiteCollectionLimitPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("PrivateCdnOriginAuthKey", PrivateCdnOriginAuthKeyPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("IsPrivateCdnEnabledV2", IsPrivateCdnEnabledV2PropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("IsPublicCdnEnabledV2", IsPublicCdnEnabledV2PropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ClientSideAppUpdateTime", ClientSideAppUpdateTimePropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("GoldenLoopEnabled", GoldenLoopEnabledPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add(SPAnalyticsPrivacySettingsHelper.DisplayNamesOfFileViewersPropertyName, DisplayNamesOfFileViewersPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("FilePickerExternalImageSearchEnabled", FilePickerExternalImageSearchEnabledsPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("SiteSessionsDailyLimit", SiteSessionsDailyLimitPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ReadyForBringYourOwnKey", ReadyForBringYourOwnKeyPropertyKillSwitchGuid);
		m_PropertyKillSwitchDictionary.Add("ExplorerViewEnabled", ExplorerViewPropertyKillSwitchGuid);
	}

	private bool IsPropertyKillSwitchEnabled(Guid killSwitchGuid, string propertyName)
	{
		return SPKillSwitch.IsActivated(killSwitchGuid, EnablePropertyKillSwitchModifiedDate, $"SiteSubscriptionProperty_{propertyName}");
	}

	private void InitializeStaticPropertyList()
	{
		m_PropertyKillSwitchDictionary = new Dictionary<string, Guid>();
		LoadAllSiteSubsPropertyKillSwitch();
		m_staticPropertyList = new List<string>();
		foreach (KeyValuePair<string, Guid> item in m_PropertyKillSwitchDictionary)
		{
			if (!IsPropertyKillSwitchEnabled(item.Value, item.Key))
			{
				m_staticPropertyList.Add(item.Key);
			}
		}
	}

	private static SPSiteSubscriptionSettings GetCachedSettings(Guid siteSubscriptionId)
	{
		SPSiteSubscriptionSettings result = null;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			string key = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
			{
				"Microsoft.SharePoint.SPSiteSubscriptionSettings",
				siteSubscriptionId.ToString("N")
			});
			result = (SPSiteSubscriptionSettings)current.Items[key];
		}
		return result;
	}

	private static void SetCachedSettings(Guid siteSubscriptionId, SPSiteSubscriptionSettings siteSubscriptionSettings)
	{
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			string key = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
			{
				"Microsoft.SharePoint.SPSiteSubscriptionSettings",
				siteSubscriptionId.ToString("N")
			});
			current.Items[key] = siteSubscriptionSettings;
		}
	}

	internal void CheckFlightAndInitializeTenantStore(Guid siteSubscriptionId)
	{
		m_siteSubscriptionId = siteSubscriptionId;
		m_UseTenantStore = false;
		if (siteSubscriptionId != Guid.Empty)
		{
			try
			{
				ULS.SendTraceTag(4747277u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: Checking TenantStore flight to decide whether to initilize TenantStore for SubscriptionId '{0}'...", m_siteSubscriptionId);
				m_UseTenantStore = SPSiteSubscriptionSettingsManager.UseTenantStoreForTenantMetadata(m_siteSubscriptionId, ref m_BypassSubscriptionSettingsServiceOnWrite, ref m_ShouldReadFromTenantStore, ref m_IsReadOnlyModeDueToFallBack, ref m_IsFundamentalSiteMissing);
			}
			catch (Exception ex)
			{
				if (m_UseTenantStore)
				{
					ULS.SendTraceTag(4747279u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionSettings: Error checking flight or creating TenantStore for SubscriptionId '{0}'.", m_siteSubscriptionId);
				}
				ULS.SendTraceTag(4747280u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionSettings: Error checking flight for TenantStore for SubscriptionId '{0}', Exception: '{1}'. Reverting to SiteSubscriptionService...", m_siteSubscriptionId, ex.ToString());
				m_UseTenantStore = false;
			}
		}
		else
		{
			ULS.SendTraceTag(4747281u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionSettings: Constructor did not get a valid SiteSubscriptionId: not checking for flight or initializing TenantStore just yet...", m_siteSubscriptionId);
		}
		if (m_UseTenantStore)
		{
			try
			{
				m_UseTenantStoreForFeaturePacks = SPTenantStore.UseTenantStoreForFeaturePacks;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(5284870u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionSettings: Error checking flight for UseTenantStoreForFeaturePack, not using Farm store for FeaturePacks. Exception '{0}'. Reverting to SiteSubscriptionService...", ex2.ToString());
				m_UseTenantStoreForFeaturePacks = false;
			}
		}
	}

	private SPSiteSubscriptionSettings(Guid siteSubscriptionId, SiteSubcriptionGetPropertyValueSourceSetting useCachedValues, int freshnessDelayInMinutes)
	{
		m_siteSubscriptionId = siteSubscriptionId;
		m_useCachedValues = useCachedValues;
		m_FreshnessDelayInMinutes = freshnessDelayInMinutes;
		m_applicationProxy = SPSubscriptionSettingsServiceApplicationProxy.Local;
		if (!SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(siteSubscriptionId))
		{
			if (null == m_applicationProxy)
			{
				m_AdminProperties = new Dictionary<string, object>();
				m_Properties = new Dictionary<string, object>();
			}
		}
		else
		{
			ULS.SendTraceTag(36501190u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings - ShouldSkipProxy() is TRUE: Ignoring subs-settings proxy");
		}
		InitializeStaticPropertyList();
		CheckFlightAndInitializeTenantStore(siteSubscriptionId);
		if (m_useCachedValues != SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromCache)
		{
			bool flag = SPKillSwitch.IsActivated(UseCachedValuesFromTLSInGetSettingsKillSwitch, UseCachedValuesFromTLSInGetSettingsKillSwitchLastModifiedDate, UseCachedValuesFromTLSInGetSettingsKillSwitchLabel);
			if (m_useCachedValues != SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromCache)
			{
				ULS.SendTraceTag(22848966u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionSettings: ctor: UseCachedValues '{0}' for tenant '{1}' - not using the cache in call-stack '{2}'.", m_useCachedValues.ToString(), siteSubscriptionId.ToString(), SPTenantStore.GetStackTrace());
			}
		}
	}

	internal HashSet<SPFeatureDefinition> GetFeaturePackFeatureDefinitions()
	{
		if (m_FeatureDefinitions == null)
		{
			if (false || (m_UseTenantStore && m_UseTenantStoreForFeaturePacks))
			{
				SPSiteSubscriptionFeaturePack sPSiteSubscriptionFeaturePack = SPSiteSubscriptionFeaturePack.CreateExistingWithSiteSubscription(m_applicationProxy, m_siteSubscriptionId);
				if (sPSiteSubscriptionFeaturePack != null)
				{
					ULS.SendTraceTag(4747282u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: GetFeaturePackFeatureDefinitions: Feature pack with Id '{0}' is avalable for SiteSubscription Id '{1}'.", sPSiteSubscriptionFeaturePack.Id, m_siteSubscriptionId);
					foreach (SPFeatureDefinition featureDefinition in sPSiteSubscriptionFeaturePack.FeatureDefinitions)
					{
						if (m_FeatureDefinitions == null)
						{
							m_FeatureDefinitions = new HashSet<SPFeatureDefinition>();
						}
						m_FeatureDefinitions.Add(featureDefinition);
					}
				}
				else
				{
					ULS.SendTraceTag(4747283u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionSettings: GetFeaturePackFeatureDefinitions: NO Feature pack avalable for SiteSubscription '{0}': assuming all features can be activated.", m_siteSubscriptionId);
				}
			}
			else if (null != m_applicationProxy)
			{
				SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = m_applicationProxy.GetSubscriptionPropertySet(m_siteSubscriptionId, SPSiteSubscriptionSettingsObjectType.FeaturePack);
				if (subscriptionPropertySet != null && subscriptionPropertySet.Exists)
				{
					SPSiteSubscriptionFeaturePack sPSiteSubscriptionFeaturePack2 = SPSiteSubscriptionFeaturePack.CreateExisting(m_applicationProxy, subscriptionPropertySet.PropertySetId, subscriptionPropertySet.Version, subscriptionPropertySet.Xml);
					m_FeatureDefinitions = new HashSet<SPFeatureDefinition>();
					foreach (SPFeatureDefinition featureDefinition2 in sPSiteSubscriptionFeaturePack2.FeatureDefinitions)
					{
						m_FeatureDefinitions.Add(featureDefinition2);
					}
				}
			}
		}
		return m_FeatureDefinitions;
	}

	private bool IsExistsInPropertyStaticList(string propertyName)
	{
		ULS.SendTraceTag(18096286u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: IsExistsInPropertyStaticList:  Checking if '{0}' exists in the m_staticPropertyList.", propertyName);
		bool flag = false;
		try
		{
			lock (m_staticPropertyList)
			{
				foreach (string staticProperty in m_staticPropertyList)
				{
					if (string.Equals(staticProperty.ToUpperInvariant(), propertyName.ToUpperInvariant(), StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						ULS.SendTraceTag(18096287u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: IsExistsInPropertyStaticList: FOUND Property Name: '{0}' in the m_staticPropertyList!", propertyName);
						break;
					}
				}
				if (!flag)
				{
					string output = $"SPSiteSubscriptionSettings: IsExistsInPropertyStaticList: NOT FOUND Property Name: '{propertyName}' in the m_staticPropertyList!";
					ULS.SendTraceTag(18096288u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, output);
				}
			}
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(18096289u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex.ToString());
		}
		return flag;
	}

	private bool ConvertSiteSubcriptionGetPropertyValueSourceSettingToBool(SiteSubcriptionGetPropertyValueSourceSetting setting)
	{
		return setting switch
		{
			SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromDB => false, 
			SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromCache => true, 
			SiteSubcriptionGetPropertyValueSourceSetting.UnAssigned => false, 
			_ => false, 
		};
	}

	private static SiteSubcriptionGetPropertyValueSourceSetting ConvertBoolToSiteSubcriptionGetPropertyValueSourceSetting(bool useCachedValues)
	{
		if (useCachedValues)
		{
			return SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromCache;
		}
		return SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromDB;
	}

	private bool EnsureAdminPropertiesWithSmartCache(string key)
	{
		if (m_UseTenantStore)
		{
			if (m_useCachedValues != SiteSubcriptionGetPropertyValueSourceSetting.UnAssigned)
			{
				bool flag = ConvertSiteSubcriptionGetPropertyValueSourceSettingToBool(m_useCachedValues);
				ULS.SendTraceTag(18096290u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsureAdminPropertiesWithSmartCache: useCachedValue '{0}'. This property '{1}' will use the '{2}' VALUE.", flag.ToString(), key, flag ? "CACHED" : "DB");
				if (!EnsureAdminProperties(flag))
				{
					return false;
				}
			}
			else
			{
				bool flag2 = IsExistsInPropertyStaticList(key);
				ULS.SendTraceTag(18096291u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsureAdminPropertiesWithSmartCache: Back compat mode. This property '{0}' will use the '{1}' VALUE.", key, flag2 ? "CACHED" : "DB");
				if (!EnsureAdminProperties(flag2))
				{
					return false;
				}
			}
		}
		else
		{
			ULS.SendTraceTag(18096320u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: m_UseTenantStore '{0}'!  Reverting to old behavior.", m_UseTenantStore.ToString());
			if (!EnsureAdminProperties())
			{
				return false;
			}
		}
		return true;
	}

	public bool TryGetAdminProperty(string key, out string value)
	{
		value = null;
		if (!EnsureAdminPropertiesWithSmartCache(key))
		{
			return false;
		}
		object value2 = null;
		if (m_AdminProperties.TryGetValue(key, out value2))
		{
			value = (string)value2;
			return true;
		}
		return false;
	}

	public bool TryGetAdminProperty(string key, out int value)
	{
		value = 0;
		if (!EnsureAdminPropertiesWithSmartCache(key))
		{
			return false;
		}
		object value2 = null;
		if (m_AdminProperties.TryGetValue(key, out value2))
		{
			value = (int)value2;
			return true;
		}
		return false;
	}

	public bool TryGetAdminProperty(string key, out long value)
	{
		value = 0L;
		if (!EnsureAdminPropertiesWithSmartCache(key))
		{
			return false;
		}
		object value2 = null;
		if (m_AdminProperties.TryGetValue(key, out value2))
		{
			value = (long)value2;
			return true;
		}
		return false;
	}

	public bool TryGetAdminProperty(string key, out bool value)
	{
		value = false;
		if (!EnsureAdminPropertiesWithSmartCache(key))
		{
			return false;
		}
		object value2 = null;
		if (m_AdminProperties.TryGetValue(key, out value2))
		{
			value = (bool)value2;
			return true;
		}
		return false;
	}

	public bool TryGetAdminProperty(string key, out Guid value)
	{
		value = default(Guid);
		if (!EnsureAdminPropertiesWithSmartCache(key))
		{
			return false;
		}
		object value2 = null;
		if (m_AdminProperties.TryGetValue(key, out value2))
		{
			value = (Guid)value2;
			return true;
		}
		return false;
	}

	public bool TryGetAdminProperty(string key, out DateTime value)
	{
		value = default(DateTime);
		if (!EnsureAdminPropertiesWithSmartCache(key))
		{
			return false;
		}
		object value2 = null;
		if (m_AdminProperties.TryGetValue(key, out value2))
		{
			value = (DateTime)value2;
			return true;
		}
		return false;
	}

	private bool EnsurePropertiesWithSmartCache(string key)
	{
		if (m_UseTenantStore)
		{
			if (m_useCachedValues != SiteSubcriptionGetPropertyValueSourceSetting.UnAssigned)
			{
				bool flag = ConvertSiteSubcriptionGetPropertyValueSourceSettingToBool(m_useCachedValues);
				ULS.SendTraceTag(18096321u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsurePropertiesWithSmartCache: useCachedValue '{0}'. This property '{1}' will use the '{2}' VALUE.", flag.ToString(), key, flag ? "CACHED" : "DB");
				if (!EnsureProperties(flag))
				{
					return false;
				}
			}
			else
			{
				bool flag2 = IsExistsInPropertyStaticList(key);
				ULS.SendTraceTag(18096322u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsurePropertiesWithSmartCache: Back compat mode. This property '{0}' will use the '{1}' VALUE.", key, flag2 ? "CACHED" : "DB");
				if (!EnsureProperties(flag2))
				{
					return false;
				}
			}
		}
		else
		{
			ULS.SendTraceTag(18096323u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: m_UseTenantStore '{0}'!  Reverting to old behavior.", m_UseTenantStore.ToString());
			if (!EnsureProperties())
			{
				return false;
			}
		}
		return true;
	}

	public bool TryGetProperty(string key, out string value)
	{
		value = null;
		if (!EnsurePropertiesWithSmartCache(key))
		{
			return false;
		}
		object value2 = null;
		if (m_Properties.TryGetValue(key, out value2))
		{
			value = value2 as string;
			return true;
		}
		return false;
	}

	public bool TryGetProperty(string key, out int value)
	{
		value = 0;
		if (!EnsurePropertiesWithSmartCache(key))
		{
			return false;
		}
		object value2 = null;
		if (m_Properties.TryGetValue(key, out value2))
		{
			value = (int)value2;
			return true;
		}
		return false;
	}

	public bool TryGetProperty(string key, out long value)
	{
		value = 0L;
		if (!EnsurePropertiesWithSmartCache(key))
		{
			return false;
		}
		object value2 = null;
		if (m_Properties.TryGetValue(key, out value2))
		{
			value = (long)value2;
			return true;
		}
		return false;
	}

	public bool TryGetProperty(string key, out bool value)
	{
		value = false;
		if (!EnsurePropertiesWithSmartCache(key))
		{
			return false;
		}
		object value2 = null;
		if (m_Properties.TryGetValue(key, out value2))
		{
			value = (bool)value2;
			return true;
		}
		return false;
	}

	public bool TryGetProperty(string key, out Guid value)
	{
		value = default(Guid);
		if (!EnsurePropertiesWithSmartCache(key))
		{
			return false;
		}
		object value2 = null;
		if (m_Properties.TryGetValue(key, out value2))
		{
			value = (Guid)value2;
			return true;
		}
		return false;
	}

	public bool TryGetProperty(string key, out DateTime value)
	{
		value = default(DateTime);
		if (!EnsurePropertiesWithSmartCache(key))
		{
			return false;
		}
		object value2 = null;
		if (m_Properties.TryGetValue(key, out value2))
		{
			value = (DateTime)value2;
			return true;
		}
		return false;
	}

	internal bool TryGetPropertyWithDefault(string propertyName, bool defaultValue)
	{
		bool value = defaultValue;
		if (!TryGetProperty(propertyName, out value))
		{
			value = defaultValue;
		}
		return value;
	}

	private void EnsureSubscriptionMetadata()
	{
		if (m_subscriptionMetadata != null)
		{
			return;
		}
		if (m_UseTenantStore && m_ShouldReadFromTenantStore)
		{
			using (SPTenantStore sPTenantStore = SPTenantStore.LoadFromSiteSubscriptionId(m_siteSubscriptionId, ConvertSiteSubcriptionGetPropertyValueSourceSettingToBool(m_useCachedValues)))
			{
				m_subscriptionMetadata = SPSiteSubscriptionMetadata.CreateNewOrExistingWithTenantStore(m_siteSubscriptionId, sPTenantStore.GetProperty("SubscriptionName"), m_applicationProxy);
				return;
			}
		}
		SPSubscriptionMetadata subscriptionMetadata = m_applicationProxy.GetSubscriptionMetadata(m_siteSubscriptionId, m_IsFundamentalSiteMissing);
		if (subscriptionMetadata != null)
		{
			m_subscriptionMetadata = SPSiteSubscriptionMetadata.CreateExisting(subscriptionMetadata, m_applicationProxy);
		}
		else
		{
			m_subscriptionMetadata = SPSiteSubscriptionMetadata.CreateNew(m_siteSubscriptionId, m_applicationProxy);
		}
	}

	private bool EnsureProperties()
	{
		m_useCachedValues = SiteSubcriptionGetPropertyValueSourceSetting.UnAssigned;
		return EnsureProperties(useCachedValues: false);
	}

	private bool EnsureProperties(bool useCachedValues)
	{
		if (!useCachedValues && !m_isPropertyValuesFreshFromDB)
		{
			m_Properties = null;
		}
		if (useCachedValues && m_isRequestCacheMode)
		{
			useCachedValues = false;
		}
		if (SPKillSwitch.IsActivated(LoadPropertiesOnceDuringEnsureKillSwitch, LoadPropertiesOnceDuringEnsureKillSwitchLastModifiedDate, LoadPropertiesOnceDuringEnsureKillSwitchLabel) && m_useCachedValues == SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromDB && !m_isRequestCacheMode)
		{
			m_Properties = null;
			useCachedValues = false;
		}
		if (m_Properties == null)
		{
			if (m_UseTenantStore && m_ShouldReadFromTenantStore)
			{
				string propertyNameFromTypeId = SPTenantStore.GetPropertyNameFromTypeId(SPSiteSubscriptionSettingsObjectType.Properties);
				using SPTenantStore sPTenantStore = SPTenantStore.LoadFromSiteSubscriptionId(m_siteSubscriptionId, useCachedValues, m_FreshnessDelayInMinutes);
				ULS.SendTraceTag(4747286u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsureProperties: Invoking GetProperty for Tenant '{0}'.", m_siteSubscriptionId);
				string property = sPTenantStore.GetProperty(propertyNameFromTypeId);
				if (string.IsNullOrEmpty(property) && useCachedValues && !m_isPropertyRefreshInvoked)
				{
					ULS.SendTraceTag(22848967u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSubscriptionSettings: EnsureProperties: Could not find property '{0}' for tenant '{1}' - forcing an additional refresh.", propertyNameFromTypeId, m_siteSubscriptionId);
					m_isPropertyRefreshInvoked = true;
					sPTenantStore.RefreshTenantStore();
					property = sPTenantStore.GetProperty(propertyNameFromTypeId);
				}
				if (!string.IsNullOrEmpty(property))
				{
					ULS.SendTraceTag(4747287u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsureProperties: Invoking CreateExisting property collection for Tenant '{0}' with xmlData '{1}'.", m_siteSubscriptionId, property);
					SPSiteSubscriptionPropertyCollection sPSiteSubscriptionPropertyCollection = SPSiteSubscriptionPropertyCollection.CreateExisting(m_applicationProxy, m_siteSubscriptionId, SPSiteSubscriptionSettingsObjectType.Properties, SPTenantStore.DefaultPropertySetId, SPTenantStore.DefaultVersion, property);
					m_Properties = sPSiteSubscriptionPropertyCollection.Entries;
					m_isPropertyValuesFreshFromDB = !useCachedValues;
				}
				else
				{
					ULS.SendTraceTag(4747288u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionSettings: EnsureProperties: Creating brand new property collection for Tenant '{0}' with no xmlData.", m_siteSubscriptionId);
					m_Properties = new Dictionary<string, object>();
					m_isPropertyValuesFreshFromDB = !useCachedValues;
				}
			}
			else
			{
				try
				{
					SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = m_applicationProxy.GetSubscriptionPropertySet(m_siteSubscriptionId, SPSiteSubscriptionSettingsObjectType.Properties, m_IsFundamentalSiteMissing);
					if (subscriptionPropertySet.Exists)
					{
						SPSiteSubscriptionPropertyCollection sPSiteSubscriptionPropertyCollection2 = SPSiteSubscriptionPropertyCollection.CreateExisting(m_applicationProxy, m_siteSubscriptionId, SPSiteSubscriptionSettingsObjectType.Properties, subscriptionPropertySet.PropertySetId, subscriptionPropertySet.Version, subscriptionPropertySet.Xml);
						m_Properties = sPSiteSubscriptionPropertyCollection2.Entries;
						m_isPropertyValuesFreshFromDB = !useCachedValues;
					}
					else
					{
						m_Properties = new Dictionary<string, object>();
						m_isPropertyValuesFreshFromDB = !useCachedValues;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4265031u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Failed to retrive SPSiteSubscriptionSettings: {0}", ex.ToString());
					m_isPropertyValuesFreshFromDB = false;
					return false;
				}
			}
		}
		return true;
	}

	private bool EnsureAdminProperties()
	{
		m_useCachedValues = SiteSubcriptionGetPropertyValueSourceSetting.UnAssigned;
		return EnsureAdminProperties(useCachedValues: false);
	}

	private bool EnsureAdminProperties(bool useCachedValues)
	{
		if (!useCachedValues && !m_isAdminPropertyValuesFreshFromDB)
		{
			m_AdminProperties = null;
		}
		if (useCachedValues && m_isRequestCacheMode)
		{
			useCachedValues = false;
		}
		if (SPKillSwitch.IsActivated(LoadPropertiesOnceDuringEnsureKillSwitch, LoadPropertiesOnceDuringEnsureKillSwitchLastModifiedDate, LoadPropertiesOnceDuringEnsureKillSwitchLabel) && m_useCachedValues == SiteSubcriptionGetPropertyValueSourceSetting.UseValuesFromDB && !m_isRequestCacheMode)
		{
			m_AdminProperties = null;
			useCachedValues = false;
		}
		if (m_AdminProperties == null)
		{
			if (m_UseTenantStore && m_ShouldReadFromTenantStore)
			{
				string propertyNameFromTypeId = SPTenantStore.GetPropertyNameFromTypeId(SPSiteSubscriptionSettingsObjectType.AdminProperties);
				using SPTenantStore sPTenantStore = SPTenantStore.LoadFromSiteSubscriptionId(m_siteSubscriptionId, useCachedValues, m_FreshnessDelayInMinutes);
				ULS.SendTraceTag(4747289u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsureAdminProperties: Invoking GetProperty for Tenant '{0}'.", m_siteSubscriptionId);
				string property = sPTenantStore.GetProperty(propertyNameFromTypeId);
				if (string.IsNullOrEmpty(property) && useCachedValues && !m_isAdminPropertyRefreshInvoked)
				{
					ULS.SendTraceTag(22848968u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSiteSubscriptionSettings: EnsureAdminProperties: Could not find property '{0}' for tenant '{1}' - forcing an additional refresh.", propertyNameFromTypeId, m_siteSubscriptionId);
					m_isAdminPropertyRefreshInvoked = true;
					sPTenantStore.RefreshTenantStore();
					property = sPTenantStore.GetProperty(propertyNameFromTypeId);
				}
				if (!string.IsNullOrEmpty(property))
				{
					ULS.SendTraceTag(4747290u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettings: EnsureAdminProperties: Invoking CreateExisting property collection for Tenant '{0}' with xmlData '{1}'.", m_siteSubscriptionId, property);
					SPSiteSubscriptionPropertyCollection sPSiteSubscriptionPropertyCollection = SPSiteSubscriptionPropertyCollection.CreateExisting(m_applicationProxy, m_siteSubscriptionId, SPSiteSubscriptionSettingsObjectType.AdminProperties, SPTenantStore.DefaultPropertySetId, SPTenantStore.DefaultVersion, property);
					m_AdminProperties = sPSiteSubscriptionPropertyCollection.Entries;
					m_isAdminPropertyValuesFreshFromDB = !useCachedValues;
				}
				else
				{
					ULS.SendTraceTag(4747291u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionSettings: EnsureAdminProperties: Creating brand new property collection for Tenant '{0}' with no xmlData.", m_siteSubscriptionId);
					m_AdminProperties = new Dictionary<string, object>();
					m_isAdminPropertyValuesFreshFromDB = !useCachedValues;
				}
			}
			else
			{
				try
				{
					SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = m_applicationProxy.GetSubscriptionPropertySet(m_siteSubscriptionId, SPSiteSubscriptionSettingsObjectType.AdminProperties, m_IsFundamentalSiteMissing);
					if (subscriptionPropertySet.Exists)
					{
						SPSiteSubscriptionPropertyCollection sPSiteSubscriptionPropertyCollection2 = SPSiteSubscriptionPropertyCollection.CreateExisting(m_applicationProxy, m_siteSubscriptionId, SPSiteSubscriptionSettingsObjectType.AdminProperties, subscriptionPropertySet.PropertySetId, subscriptionPropertySet.Version, subscriptionPropertySet.Xml);
						m_AdminProperties = sPSiteSubscriptionPropertyCollection2.Entries;
						m_isAdminPropertyValuesFreshFromDB = !useCachedValues;
					}
					else
					{
						m_AdminProperties = new Dictionary<string, object>();
						m_isAdminPropertyValuesFreshFromDB = !useCachedValues;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4265032u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Failed to retrive admin SPSiteSubscriptionSettings: {0}", ex.ToString());
					m_isAdminPropertyValuesFreshFromDB = false;
					return false;
				}
			}
		}
		return true;
	}
}
