using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000076 RID: 118
	internal class TenantSettingsInfo : SPSimpleUsageEvent
	{
		// Token: 0x06000403 RID: 1027 RVA: 0x0007A2B4 File Offset: 0x000784B4
		public TenantSettingsInfo(Guid pSiteId, string pSharingCapability, int pAnonymousLinkExpiration, bool pAutoDisablePreviewFeatures, bool pBCCExternalSharingInvitations, bool pBlockMsoFbaAndIdcrlChallenges, bool pCanControlSiteCreationMode, bool pDutyOfCarePeoplePicker, bool pExternalSharingHelpLinkPresent, bool pInfoPath_AllowUserFormBrowser_Enabling, bool pInfoPath_AllowUserFormBrowser_Rendering, bool pInfoPath_ExemptUserAgents_Customize, bool pIPFSFormsTenantAdminEnabled, bool pOfficeClientADALDisabled, bool pProvisionSharedWithEveryoneFolder, bool pRequireAcceptingAccountMatchInvitedAccount, bool pRestrictUnmanagedSyncClientForTenant, bool pShowEveryoneClaim, bool pShowAllUsersClaim, bool pShowEveryoneExceptUsersClaim, bool pSignInAccelerationDomainPresent, int pSiteCreationMode, bool pSPSocialEnabled, bool pSSC2ndAdmin, bool pSSCFormUrlPresent, bool pSSCParentUrlPresent, bool pSSCShow, bool pSSCShowNewGroup, bool pSSCShowNewGroupManagedPathPresent, bool pTenantCanControlSiteCreationMode, bool pTenantEnableWebDavCookieIssuance, bool pTenantWhrValuePresent, bool pUsePersistentCookiesForExplorerView, int pWorkflowConnectedState, bool pYammerEnabled, bool pODBNewUXOff, bool pSPListNewUXOff, string pSitePrefixNoACPMap, string pGroupCreationNewUX, bool pSSCShowNewGroupManagedPathIsDefault, string pPolicyOption, bool pAllowSiteConfidentiality, string pPoundPercent, bool pIPAddressEnforcement, string pIdleSessionSignOutForUnmanagedDevices, bool pBlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy, bool pBlockDownloadOfAllFilesOnUnmanagedDevicesPolicy, bool pOptOutOfGrooveBlock, bool pOptedOutViaAdminPowershell, bool pPermissiveBrowserFileHandlingOverride, bool pTenantIsAccessOn, bool pTenantAccessAllowNewApp, string pDefaultSharingLinkType, bool pGuestSharingGroupAllowListSettingPopulated, bool pWhoCanShareAllowListSettingPopulated, string pDomainRestrictionModeProp, string pODBMembersCanShare, string pODBAccessRequests, bool pBlockAccessOnUnmanagedDevices, bool pLimitedAccessOnUnmanagedDevices, bool pViewOnlyForBlockDownloadPolicy, string pFolderAnonymousLinkPermission, string pFileAnonymousLinkPermission, bool pTenantIsAccessExtended, bool pTenantIsAccessEngaged, bool pDisplayNamesOfFileViewers)
		{
			this.SiteId = pSiteId;
			this.SharingCapability = pSharingCapability;
			this.AnonymousLinkExpiration = pAnonymousLinkExpiration;
			this.AutoDisablePreviewFeatures = pAutoDisablePreviewFeatures;
			this.BCCExternalSharingInvitations = pBCCExternalSharingInvitations;
			this.BlockMsoFbaAndIdcrlChallenges = pBlockMsoFbaAndIdcrlChallenges;
			this.CanControlSiteCreationMode = pCanControlSiteCreationMode;
			this.DutyOfCarePeoplePicker = pDutyOfCarePeoplePicker;
			this.ExternalSharingHelpLinkPresent = pExternalSharingHelpLinkPresent;
			this.InfoPath_AllowUserFormBrowser_Enabling = pInfoPath_AllowUserFormBrowser_Enabling;
			this.InfoPath_AllowUserFormBrowser_Rendering = pInfoPath_AllowUserFormBrowser_Rendering;
			this.InfoPath_ExemptUserAgents_Customize = pInfoPath_ExemptUserAgents_Customize;
			this.IPFSFormsTenantAdminEnabled = pIPFSFormsTenantAdminEnabled;
			this.OfficeClientADALDisabled = pOfficeClientADALDisabled;
			this.ProvisionSharedWithEveryoneFolder = pProvisionSharedWithEveryoneFolder;
			this.RequireAcceptingAccountMatchInvitedAccount = pRequireAcceptingAccountMatchInvitedAccount;
			this.RestrictUnmanagedSyncClientForTenant = pRestrictUnmanagedSyncClientForTenant;
			this.ShowEveryoneClaim = pShowEveryoneClaim;
			this.ShowAllUsersClaim = pShowAllUsersClaim;
			this.ShowEveryoneExceptUsersClaim = pShowEveryoneExceptUsersClaim;
			this.SignInAccelerationDomainPresent = pSignInAccelerationDomainPresent;
			this.SiteCreationMode = pSiteCreationMode;
			this.SPSocialEnabled = pSPSocialEnabled;
			this.SSC2ndAdmin = pSSC2ndAdmin;
			this.SSCFormUrlPresent = pSSCFormUrlPresent;
			this.SSCParentUrlPresent = pSSCParentUrlPresent;
			this.SSCShow = pSSCShow;
			this.SSCShowNewGroup = pSSCShowNewGroup;
			this.SSCShowNewGroupManagedPathPresent = pSSCShowNewGroupManagedPathPresent;
			this.TenantCanControlSiteCreationMode = pTenantCanControlSiteCreationMode;
			this.TenantEnableWebDavCookieIssuance = pTenantEnableWebDavCookieIssuance;
			this.TenantWhrValuePresent = pTenantWhrValuePresent;
			this.UsePersistentCookiesForExplorerView = pUsePersistentCookiesForExplorerView;
			this.WorkflowConnectedState = pWorkflowConnectedState;
			this.YammerEnabled = pYammerEnabled;
			this.ODBNewUXOff = pODBNewUXOff;
			this.SPListNewUXOff = pSPListNewUXOff;
			this.SitePrefixNoACPMap = pSitePrefixNoACPMap;
			this.GroupCreationNewUX = pGroupCreationNewUX;
			this.SSCShowNewGroupManagedPathIsDefault = pSSCShowNewGroupManagedPathIsDefault;
			this.PolicyOption = pPolicyOption;
			this.AllowSiteConfidentiality = pAllowSiteConfidentiality;
			this.PoundPercent = pPoundPercent;
			this.IPAddressEnforcement = pIPAddressEnforcement;
			this.IdleSessionSignOutForUnmanagedDevices = pIdleSessionSignOutForUnmanagedDevices;
			this.BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy = pBlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy;
			this.BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy = pBlockDownloadOfAllFilesOnUnmanagedDevicesPolicy;
			this.OptOutOfGrooveBlock = pOptOutOfGrooveBlock;
			this.OptedOutViaAdminPowershell = pOptedOutViaAdminPowershell;
			this.PermissiveBrowserFileHandlingOverride = pPermissiveBrowserFileHandlingOverride;
			this.TenantIsAccessOn = pTenantIsAccessOn;
			this.TenantAccessAllowNewApp = pTenantAccessAllowNewApp;
			this.DefaultSharingLinkType = pDefaultSharingLinkType;
			this.GuestSharingGroupAllowListSettingPopulated = pGuestSharingGroupAllowListSettingPopulated;
			this.WhoCanShareAllowListSettingPopulated = pWhoCanShareAllowListSettingPopulated;
			this.DomainRestrictionModeProp = pDomainRestrictionModeProp;
			this.ODBMembersCanShare = pODBMembersCanShare;
			this.ODBAccessRequests = pODBAccessRequests;
			this.BlockAccessOnUnmanagedDevices = pBlockAccessOnUnmanagedDevices;
			this.LimitedAccessOnUnmanagedDevices = pLimitedAccessOnUnmanagedDevices;
			this.ViewOnlyForBlockDownloadPolicy = pViewOnlyForBlockDownloadPolicy;
			this.FolderAnonymousLinkPermission = pFolderAnonymousLinkPermission;
			this.FileAnonymousLinkPermission = pFileAnonymousLinkPermission;
			this.TenantIsAccessExtended = pTenantIsAccessExtended;
			this.TenantIsAccessEngaged = pTenantIsAccessEngaged;
			this.DisplayNamesOfFileViewers = pDisplayNamesOfFileViewers;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0007A4D4 File Offset: 0x000786D4
		internal TenantSettingsInfo()
		{
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0007A4DC File Offset: 0x000786DC
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SiteId", this.SiteId },
					{ "SharingCapability", this.SharingCapability },
					{ "AnonymousLinkExpiration", this.AnonymousLinkExpiration },
					{ "AutoDisablePreviewFeatures", this.AutoDisablePreviewFeatures },
					{ "BCCExternalSharingInvitations", this.BCCExternalSharingInvitations },
					{ "BlockMsoFbaAndIdcrlChallenges", this.BlockMsoFbaAndIdcrlChallenges },
					{ "CanControlSiteCreationMode", this.CanControlSiteCreationMode },
					{ "DutyOfCarePeoplePicker", this.DutyOfCarePeoplePicker },
					{ "ExternalSharingHelpLinkPresent", this.ExternalSharingHelpLinkPresent },
					{ "InfoPath_AllowUserFormBrowser_Enabling", this.InfoPath_AllowUserFormBrowser_Enabling },
					{ "InfoPath_AllowUserFormBrowser_Rendering", this.InfoPath_AllowUserFormBrowser_Rendering },
					{ "InfoPath_ExemptUserAgents_Customize", this.InfoPath_ExemptUserAgents_Customize },
					{ "IPFSFormsTenantAdminEnabled", this.IPFSFormsTenantAdminEnabled },
					{ "OfficeClientADALDisabled", this.OfficeClientADALDisabled },
					{ "ProvisionSharedWithEveryoneFolder", this.ProvisionSharedWithEveryoneFolder },
					{ "RequireAcceptingAccountMatchInvitedAccount", this.RequireAcceptingAccountMatchInvitedAccount },
					{ "RestrictUnmanagedSyncClientForTenant", this.RestrictUnmanagedSyncClientForTenant },
					{ "ShowEveryoneClaim", this.ShowEveryoneClaim },
					{ "ShowAllUsersClaim", this.ShowAllUsersClaim },
					{ "ShowEveryoneExceptUsersClaim", this.ShowEveryoneExceptUsersClaim },
					{ "SignInAccelerationDomainPresent", this.SignInAccelerationDomainPresent },
					{ "SiteCreationMode", this.SiteCreationMode },
					{ "SPSocialEnabled", this.SPSocialEnabled },
					{ "SSC2ndAdmin", this.SSC2ndAdmin },
					{ "SSCFormUrlPresent", this.SSCFormUrlPresent },
					{ "SSCParentUrlPresent", this.SSCParentUrlPresent },
					{ "SSCShow", this.SSCShow },
					{ "SSCShowNewGroup", this.SSCShowNewGroup },
					{ "SSCShowNewGroupManagedPathPresent", this.SSCShowNewGroupManagedPathPresent },
					{ "TenantCanControlSiteCreationMode", this.TenantCanControlSiteCreationMode },
					{ "TenantEnableWebDavCookieIssuance", this.TenantEnableWebDavCookieIssuance },
					{ "TenantWhrValuePresent", this.TenantWhrValuePresent },
					{ "UsePersistentCookiesForExplorerView", this.UsePersistentCookiesForExplorerView },
					{ "WorkflowConnectedState", this.WorkflowConnectedState },
					{ "YammerEnabled", this.YammerEnabled },
					{ "ODBNewUXOff", this.ODBNewUXOff },
					{ "SPListNewUXOff", this.SPListNewUXOff },
					{ "SitePrefixNoACPMap", this.SitePrefixNoACPMap },
					{ "GroupCreationNewUX", this.GroupCreationNewUX },
					{ "SSCShowNewGroupManagedPathIsDefault", this.SSCShowNewGroupManagedPathIsDefault },
					{ "PolicyOption", this.PolicyOption },
					{ "AllowSiteConfidentiality", this.AllowSiteConfidentiality },
					{ "PoundPercent", this.PoundPercent },
					{ "IPAddressEnforcement", this.IPAddressEnforcement },
					{ "IdleSessionSignOutForUnmanagedDevices", this.IdleSessionSignOutForUnmanagedDevices },
					{ "BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy", this.BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy },
					{ "BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy", this.BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy },
					{ "OptOutOfGrooveBlock", this.OptOutOfGrooveBlock },
					{ "OptedOutViaAdminPowershell", this.OptedOutViaAdminPowershell },
					{ "PermissiveBrowserFileHandlingOverride", this.PermissiveBrowserFileHandlingOverride },
					{ "TenantIsAccessOn", this.TenantIsAccessOn },
					{ "TenantAccessAllowNewApp", this.TenantAccessAllowNewApp },
					{ "DefaultSharingLinkType", this.DefaultSharingLinkType },
					{ "GuestSharingGroupAllowListSettingPopulated", this.GuestSharingGroupAllowListSettingPopulated },
					{ "WhoCanShareAllowListSettingPopulated", this.WhoCanShareAllowListSettingPopulated },
					{ "DomainRestrictionModeProp", this.DomainRestrictionModeProp },
					{ "ODBMembersCanShare", this.ODBMembersCanShare },
					{ "ODBAccessRequests", this.ODBAccessRequests },
					{ "BlockAccessOnUnmanagedDevices", this.BlockAccessOnUnmanagedDevices },
					{ "LimitedAccessOnUnmanagedDevices", this.LimitedAccessOnUnmanagedDevices },
					{ "ViewOnlyForBlockDownloadPolicy", this.ViewOnlyForBlockDownloadPolicy },
					{ "FolderAnonymousLinkPermission", this.FolderAnonymousLinkPermission },
					{ "FileAnonymousLinkPermission", this.FileAnonymousLinkPermission },
					{ "TenantIsAccessExtended", this.TenantIsAccessExtended },
					{ "TenantIsAccessEngaged", this.TenantIsAccessEngaged },
					{ "DisplayNamesOfFileViewers", this.DisplayNamesOfFileViewers }
				};
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0007AA60 File Offset: 0x00078C60
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("TenantSettingsInfo", this.PropertyDictionary);
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0007AA74 File Offset: 0x00078C74
		public static void WriteLog(Guid pSiteId, string pSharingCapability, int pAnonymousLinkExpiration, bool pAutoDisablePreviewFeatures, bool pBCCExternalSharingInvitations, bool pBlockMsoFbaAndIdcrlChallenges, bool pCanControlSiteCreationMode, bool pDutyOfCarePeoplePicker, bool pExternalSharingHelpLinkPresent, bool pInfoPath_AllowUserFormBrowser_Enabling, bool pInfoPath_AllowUserFormBrowser_Rendering, bool pInfoPath_ExemptUserAgents_Customize, bool pIPFSFormsTenantAdminEnabled, bool pOfficeClientADALDisabled, bool pProvisionSharedWithEveryoneFolder, bool pRequireAcceptingAccountMatchInvitedAccount, bool pRestrictUnmanagedSyncClientForTenant, bool pShowEveryoneClaim, bool pShowAllUsersClaim, bool pShowEveryoneExceptUsersClaim, bool pSignInAccelerationDomainPresent, int pSiteCreationMode, bool pSPSocialEnabled, bool pSSC2ndAdmin, bool pSSCFormUrlPresent, bool pSSCParentUrlPresent, bool pSSCShow, bool pSSCShowNewGroup, bool pSSCShowNewGroupManagedPathPresent, bool pTenantCanControlSiteCreationMode, bool pTenantEnableWebDavCookieIssuance, bool pTenantWhrValuePresent, bool pUsePersistentCookiesForExplorerView, int pWorkflowConnectedState, bool pYammerEnabled, bool pODBNewUXOff, bool pSPListNewUXOff, string pSitePrefixNoACPMap, string pGroupCreationNewUX, bool pSSCShowNewGroupManagedPathIsDefault, string pPolicyOption, bool pAllowSiteConfidentiality, string pPoundPercent, bool pIPAddressEnforcement, string pIdleSessionSignOutForUnmanagedDevices, bool pBlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy, bool pBlockDownloadOfAllFilesOnUnmanagedDevicesPolicy, bool pOptOutOfGrooveBlock, bool pOptedOutViaAdminPowershell, bool pPermissiveBrowserFileHandlingOverride, bool pTenantIsAccessOn, bool pTenantAccessAllowNewApp, string pDefaultSharingLinkType, bool pGuestSharingGroupAllowListSettingPopulated, bool pWhoCanShareAllowListSettingPopulated, string pDomainRestrictionModeProp, string pODBMembersCanShare, string pODBAccessRequests, bool pBlockAccessOnUnmanagedDevices, bool pLimitedAccessOnUnmanagedDevices, bool pViewOnlyForBlockDownloadPolicy, string pFolderAnonymousLinkPermission, string pFileAnonymousLinkPermission, bool pTenantIsAccessExtended, bool pTenantIsAccessEngaged, bool pDisplayNamesOfFileViewers)
		{
			SPSimpleUsageEventLog.WriteLog("TenantSettingsInfo", new Dictionary<string, object>
			{
				{ "SiteId", pSiteId },
				{ "SharingCapability", pSharingCapability },
				{ "AnonymousLinkExpiration", pAnonymousLinkExpiration },
				{ "AutoDisablePreviewFeatures", pAutoDisablePreviewFeatures },
				{ "BCCExternalSharingInvitations", pBCCExternalSharingInvitations },
				{ "BlockMsoFbaAndIdcrlChallenges", pBlockMsoFbaAndIdcrlChallenges },
				{ "CanControlSiteCreationMode", pCanControlSiteCreationMode },
				{ "DutyOfCarePeoplePicker", pDutyOfCarePeoplePicker },
				{ "ExternalSharingHelpLinkPresent", pExternalSharingHelpLinkPresent },
				{ "InfoPath_AllowUserFormBrowser_Enabling", pInfoPath_AllowUserFormBrowser_Enabling },
				{ "InfoPath_AllowUserFormBrowser_Rendering", pInfoPath_AllowUserFormBrowser_Rendering },
				{ "InfoPath_ExemptUserAgents_Customize", pInfoPath_ExemptUserAgents_Customize },
				{ "IPFSFormsTenantAdminEnabled", pIPFSFormsTenantAdminEnabled },
				{ "OfficeClientADALDisabled", pOfficeClientADALDisabled },
				{ "ProvisionSharedWithEveryoneFolder", pProvisionSharedWithEveryoneFolder },
				{ "RequireAcceptingAccountMatchInvitedAccount", pRequireAcceptingAccountMatchInvitedAccount },
				{ "RestrictUnmanagedSyncClientForTenant", pRestrictUnmanagedSyncClientForTenant },
				{ "ShowEveryoneClaim", pShowEveryoneClaim },
				{ "ShowAllUsersClaim", pShowAllUsersClaim },
				{ "ShowEveryoneExceptUsersClaim", pShowEveryoneExceptUsersClaim },
				{ "SignInAccelerationDomainPresent", pSignInAccelerationDomainPresent },
				{ "SiteCreationMode", pSiteCreationMode },
				{ "SPSocialEnabled", pSPSocialEnabled },
				{ "SSC2ndAdmin", pSSC2ndAdmin },
				{ "SSCFormUrlPresent", pSSCFormUrlPresent },
				{ "SSCParentUrlPresent", pSSCParentUrlPresent },
				{ "SSCShow", pSSCShow },
				{ "SSCShowNewGroup", pSSCShowNewGroup },
				{ "SSCShowNewGroupManagedPathPresent", pSSCShowNewGroupManagedPathPresent },
				{ "TenantCanControlSiteCreationMode", pTenantCanControlSiteCreationMode },
				{ "TenantEnableWebDavCookieIssuance", pTenantEnableWebDavCookieIssuance },
				{ "TenantWhrValuePresent", pTenantWhrValuePresent },
				{ "UsePersistentCookiesForExplorerView", pUsePersistentCookiesForExplorerView },
				{ "WorkflowConnectedState", pWorkflowConnectedState },
				{ "YammerEnabled", pYammerEnabled },
				{ "ODBNewUXOff", pODBNewUXOff },
				{ "SPListNewUXOff", pSPListNewUXOff },
				{ "SitePrefixNoACPMap", pSitePrefixNoACPMap },
				{ "GroupCreationNewUX", pGroupCreationNewUX },
				{ "SSCShowNewGroupManagedPathIsDefault", pSSCShowNewGroupManagedPathIsDefault },
				{ "PolicyOption", pPolicyOption },
				{ "AllowSiteConfidentiality", pAllowSiteConfidentiality },
				{ "PoundPercent", pPoundPercent },
				{ "IPAddressEnforcement", pIPAddressEnforcement },
				{ "IdleSessionSignOutForUnmanagedDevices", pIdleSessionSignOutForUnmanagedDevices },
				{ "BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy", pBlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy },
				{ "BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy", pBlockDownloadOfAllFilesOnUnmanagedDevicesPolicy },
				{ "OptOutOfGrooveBlock", pOptOutOfGrooveBlock },
				{ "OptedOutViaAdminPowershell", pOptedOutViaAdminPowershell },
				{ "PermissiveBrowserFileHandlingOverride", pPermissiveBrowserFileHandlingOverride },
				{ "TenantIsAccessOn", pTenantIsAccessOn },
				{ "TenantAccessAllowNewApp", pTenantAccessAllowNewApp },
				{ "DefaultSharingLinkType", pDefaultSharingLinkType },
				{ "GuestSharingGroupAllowListSettingPopulated", pGuestSharingGroupAllowListSettingPopulated },
				{ "WhoCanShareAllowListSettingPopulated", pWhoCanShareAllowListSettingPopulated },
				{ "DomainRestrictionModeProp", pDomainRestrictionModeProp },
				{ "ODBMembersCanShare", pODBMembersCanShare },
				{ "ODBAccessRequests", pODBAccessRequests },
				{ "BlockAccessOnUnmanagedDevices", pBlockAccessOnUnmanagedDevices },
				{ "LimitedAccessOnUnmanagedDevices", pLimitedAccessOnUnmanagedDevices },
				{ "ViewOnlyForBlockDownloadPolicy", pViewOnlyForBlockDownloadPolicy },
				{ "FolderAnonymousLinkPermission", pFolderAnonymousLinkPermission },
				{ "FileAnonymousLinkPermission", pFileAnonymousLinkPermission },
				{ "TenantIsAccessExtended", pTenantIsAccessExtended },
				{ "TenantIsAccessEngaged", pTenantIsAccessEngaged },
				{ "DisplayNamesOfFileViewers", pDisplayNamesOfFileViewers }
			});
		}

		// Token: 0x04000267 RID: 615
		internal Guid SiteId;

		// Token: 0x04000268 RID: 616
		internal string SharingCapability;

		// Token: 0x04000269 RID: 617
		internal int AnonymousLinkExpiration;

		// Token: 0x0400026A RID: 618
		internal bool AutoDisablePreviewFeatures;

		// Token: 0x0400026B RID: 619
		internal bool BCCExternalSharingInvitations;

		// Token: 0x0400026C RID: 620
		internal bool BlockMsoFbaAndIdcrlChallenges;

		// Token: 0x0400026D RID: 621
		internal bool CanControlSiteCreationMode;

		// Token: 0x0400026E RID: 622
		internal bool DutyOfCarePeoplePicker;

		// Token: 0x0400026F RID: 623
		internal bool ExternalSharingHelpLinkPresent;

		// Token: 0x04000270 RID: 624
		internal bool InfoPath_AllowUserFormBrowser_Enabling;

		// Token: 0x04000271 RID: 625
		internal bool InfoPath_AllowUserFormBrowser_Rendering;

		// Token: 0x04000272 RID: 626
		internal bool InfoPath_ExemptUserAgents_Customize;

		// Token: 0x04000273 RID: 627
		internal bool IPFSFormsTenantAdminEnabled;

		// Token: 0x04000274 RID: 628
		internal bool OfficeClientADALDisabled;

		// Token: 0x04000275 RID: 629
		internal bool ProvisionSharedWithEveryoneFolder;

		// Token: 0x04000276 RID: 630
		internal bool RequireAcceptingAccountMatchInvitedAccount;

		// Token: 0x04000277 RID: 631
		internal bool RestrictUnmanagedSyncClientForTenant;

		// Token: 0x04000278 RID: 632
		internal bool ShowEveryoneClaim;

		// Token: 0x04000279 RID: 633
		internal bool ShowAllUsersClaim;

		// Token: 0x0400027A RID: 634
		internal bool ShowEveryoneExceptUsersClaim;

		// Token: 0x0400027B RID: 635
		internal bool SignInAccelerationDomainPresent;

		// Token: 0x0400027C RID: 636
		internal int SiteCreationMode;

		// Token: 0x0400027D RID: 637
		internal bool SPSocialEnabled;

		// Token: 0x0400027E RID: 638
		internal bool SSC2ndAdmin;

		// Token: 0x0400027F RID: 639
		internal bool SSCFormUrlPresent;

		// Token: 0x04000280 RID: 640
		internal bool SSCParentUrlPresent;

		// Token: 0x04000281 RID: 641
		internal bool SSCShow;

		// Token: 0x04000282 RID: 642
		internal bool SSCShowNewGroup;

		// Token: 0x04000283 RID: 643
		internal bool SSCShowNewGroupManagedPathPresent;

		// Token: 0x04000284 RID: 644
		internal bool TenantCanControlSiteCreationMode;

		// Token: 0x04000285 RID: 645
		internal bool TenantEnableWebDavCookieIssuance;

		// Token: 0x04000286 RID: 646
		internal bool TenantWhrValuePresent;

		// Token: 0x04000287 RID: 647
		internal bool UsePersistentCookiesForExplorerView;

		// Token: 0x04000288 RID: 648
		internal int WorkflowConnectedState;

		// Token: 0x04000289 RID: 649
		internal bool YammerEnabled;

		// Token: 0x0400028A RID: 650
		internal bool ODBNewUXOff;

		// Token: 0x0400028B RID: 651
		internal bool SPListNewUXOff;

		// Token: 0x0400028C RID: 652
		internal string SitePrefixNoACPMap;

		// Token: 0x0400028D RID: 653
		internal string GroupCreationNewUX;

		// Token: 0x0400028E RID: 654
		internal bool SSCShowNewGroupManagedPathIsDefault;

		// Token: 0x0400028F RID: 655
		internal string PolicyOption;

		// Token: 0x04000290 RID: 656
		internal bool AllowSiteConfidentiality;

		// Token: 0x04000291 RID: 657
		internal string PoundPercent;

		// Token: 0x04000292 RID: 658
		internal bool IPAddressEnforcement;

		// Token: 0x04000293 RID: 659
		internal string IdleSessionSignOutForUnmanagedDevices;

		// Token: 0x04000294 RID: 660
		internal bool BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy;

		// Token: 0x04000295 RID: 661
		internal bool BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy;

		// Token: 0x04000296 RID: 662
		internal bool OptOutOfGrooveBlock;

		// Token: 0x04000297 RID: 663
		internal bool OptedOutViaAdminPowershell;

		// Token: 0x04000298 RID: 664
		internal bool PermissiveBrowserFileHandlingOverride;

		// Token: 0x04000299 RID: 665
		internal bool TenantIsAccessOn;

		// Token: 0x0400029A RID: 666
		internal bool TenantAccessAllowNewApp;

		// Token: 0x0400029B RID: 667
		internal string DefaultSharingLinkType;

		// Token: 0x0400029C RID: 668
		internal bool GuestSharingGroupAllowListSettingPopulated;

		// Token: 0x0400029D RID: 669
		internal bool WhoCanShareAllowListSettingPopulated;

		// Token: 0x0400029E RID: 670
		internal string DomainRestrictionModeProp;

		// Token: 0x0400029F RID: 671
		internal string ODBMembersCanShare;

		// Token: 0x040002A0 RID: 672
		internal string ODBAccessRequests;

		// Token: 0x040002A1 RID: 673
		internal bool BlockAccessOnUnmanagedDevices;

		// Token: 0x040002A2 RID: 674
		internal bool LimitedAccessOnUnmanagedDevices;

		// Token: 0x040002A3 RID: 675
		internal bool ViewOnlyForBlockDownloadPolicy;

		// Token: 0x040002A4 RID: 676
		internal string FolderAnonymousLinkPermission;

		// Token: 0x040002A5 RID: 677
		internal string FileAnonymousLinkPermission;

		// Token: 0x040002A6 RID: 678
		internal bool TenantIsAccessExtended;

		// Token: 0x040002A7 RID: 679
		internal bool TenantIsAccessEngaged;

		// Token: 0x040002A8 RID: 680
		internal bool DisplayNamesOfFileViewers;
	}
}
