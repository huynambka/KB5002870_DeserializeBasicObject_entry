using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class TenantSettingsInfo : SPSimpleUsageEvent
{
	internal Guid SiteId;

	internal string SharingCapability;

	internal int AnonymousLinkExpiration;

	internal bool AutoDisablePreviewFeatures;

	internal bool BCCExternalSharingInvitations;

	internal bool BlockMsoFbaAndIdcrlChallenges;

	internal bool CanControlSiteCreationMode;

	internal bool DutyOfCarePeoplePicker;

	internal bool ExternalSharingHelpLinkPresent;

	internal bool InfoPath_AllowUserFormBrowser_Enabling;

	internal bool InfoPath_AllowUserFormBrowser_Rendering;

	internal bool InfoPath_ExemptUserAgents_Customize;

	internal bool IPFSFormsTenantAdminEnabled;

	internal bool OfficeClientADALDisabled;

	internal bool ProvisionSharedWithEveryoneFolder;

	internal bool RequireAcceptingAccountMatchInvitedAccount;

	internal bool RestrictUnmanagedSyncClientForTenant;

	internal bool ShowEveryoneClaim;

	internal bool ShowAllUsersClaim;

	internal bool ShowEveryoneExceptUsersClaim;

	internal bool SignInAccelerationDomainPresent;

	internal int SiteCreationMode;

	internal bool SPSocialEnabled;

	internal bool SSC2ndAdmin;

	internal bool SSCFormUrlPresent;

	internal bool SSCParentUrlPresent;

	internal bool SSCShow;

	internal bool SSCShowNewGroup;

	internal bool SSCShowNewGroupManagedPathPresent;

	internal bool TenantCanControlSiteCreationMode;

	internal bool TenantEnableWebDavCookieIssuance;

	internal bool TenantWhrValuePresent;

	internal bool UsePersistentCookiesForExplorerView;

	internal int WorkflowConnectedState;

	internal bool YammerEnabled;

	internal bool ODBNewUXOff;

	internal bool SPListNewUXOff;

	internal string SitePrefixNoACPMap;

	internal string GroupCreationNewUX;

	internal bool SSCShowNewGroupManagedPathIsDefault;

	internal string PolicyOption;

	internal bool AllowSiteConfidentiality;

	internal string PoundPercent;

	internal bool IPAddressEnforcement;

	internal string IdleSessionSignOutForUnmanagedDevices;

	internal bool BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy;

	internal bool BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy;

	internal bool OptOutOfGrooveBlock;

	internal bool OptedOutViaAdminPowershell;

	internal bool PermissiveBrowserFileHandlingOverride;

	internal bool TenantIsAccessOn;

	internal bool TenantAccessAllowNewApp;

	internal string DefaultSharingLinkType;

	internal bool GuestSharingGroupAllowListSettingPopulated;

	internal bool WhoCanShareAllowListSettingPopulated;

	internal string DomainRestrictionModeProp;

	internal string ODBMembersCanShare;

	internal string ODBAccessRequests;

	internal bool BlockAccessOnUnmanagedDevices;

	internal bool LimitedAccessOnUnmanagedDevices;

	internal bool ViewOnlyForBlockDownloadPolicy;

	internal string FolderAnonymousLinkPermission;

	internal string FileAnonymousLinkPermission;

	internal bool TenantIsAccessExtended;

	internal bool TenantIsAccessEngaged;

	internal bool DisplayNamesOfFileViewers;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("SharingCapability", SharingCapability);
			dictionary.Add("AnonymousLinkExpiration", AnonymousLinkExpiration);
			dictionary.Add("AutoDisablePreviewFeatures", AutoDisablePreviewFeatures);
			dictionary.Add("BCCExternalSharingInvitations", BCCExternalSharingInvitations);
			dictionary.Add("BlockMsoFbaAndIdcrlChallenges", BlockMsoFbaAndIdcrlChallenges);
			dictionary.Add("CanControlSiteCreationMode", CanControlSiteCreationMode);
			dictionary.Add("DutyOfCarePeoplePicker", DutyOfCarePeoplePicker);
			dictionary.Add("ExternalSharingHelpLinkPresent", ExternalSharingHelpLinkPresent);
			dictionary.Add("InfoPath_AllowUserFormBrowser_Enabling", InfoPath_AllowUserFormBrowser_Enabling);
			dictionary.Add("InfoPath_AllowUserFormBrowser_Rendering", InfoPath_AllowUserFormBrowser_Rendering);
			dictionary.Add("InfoPath_ExemptUserAgents_Customize", InfoPath_ExemptUserAgents_Customize);
			dictionary.Add("IPFSFormsTenantAdminEnabled", IPFSFormsTenantAdminEnabled);
			dictionary.Add("OfficeClientADALDisabled", OfficeClientADALDisabled);
			dictionary.Add("ProvisionSharedWithEveryoneFolder", ProvisionSharedWithEveryoneFolder);
			dictionary.Add("RequireAcceptingAccountMatchInvitedAccount", RequireAcceptingAccountMatchInvitedAccount);
			dictionary.Add("RestrictUnmanagedSyncClientForTenant", RestrictUnmanagedSyncClientForTenant);
			dictionary.Add("ShowEveryoneClaim", ShowEveryoneClaim);
			dictionary.Add("ShowAllUsersClaim", ShowAllUsersClaim);
			dictionary.Add("ShowEveryoneExceptUsersClaim", ShowEveryoneExceptUsersClaim);
			dictionary.Add("SignInAccelerationDomainPresent", SignInAccelerationDomainPresent);
			dictionary.Add("SiteCreationMode", SiteCreationMode);
			dictionary.Add("SPSocialEnabled", SPSocialEnabled);
			dictionary.Add("SSC2ndAdmin", SSC2ndAdmin);
			dictionary.Add("SSCFormUrlPresent", SSCFormUrlPresent);
			dictionary.Add("SSCParentUrlPresent", SSCParentUrlPresent);
			dictionary.Add("SSCShow", SSCShow);
			dictionary.Add("SSCShowNewGroup", SSCShowNewGroup);
			dictionary.Add("SSCShowNewGroupManagedPathPresent", SSCShowNewGroupManagedPathPresent);
			dictionary.Add("TenantCanControlSiteCreationMode", TenantCanControlSiteCreationMode);
			dictionary.Add("TenantEnableWebDavCookieIssuance", TenantEnableWebDavCookieIssuance);
			dictionary.Add("TenantWhrValuePresent", TenantWhrValuePresent);
			dictionary.Add("UsePersistentCookiesForExplorerView", UsePersistentCookiesForExplorerView);
			dictionary.Add("WorkflowConnectedState", WorkflowConnectedState);
			dictionary.Add("YammerEnabled", YammerEnabled);
			dictionary.Add("ODBNewUXOff", ODBNewUXOff);
			dictionary.Add("SPListNewUXOff", SPListNewUXOff);
			dictionary.Add("SitePrefixNoACPMap", SitePrefixNoACPMap);
			dictionary.Add("GroupCreationNewUX", GroupCreationNewUX);
			dictionary.Add("SSCShowNewGroupManagedPathIsDefault", SSCShowNewGroupManagedPathIsDefault);
			dictionary.Add("PolicyOption", PolicyOption);
			dictionary.Add("AllowSiteConfidentiality", AllowSiteConfidentiality);
			dictionary.Add("PoundPercent", PoundPercent);
			dictionary.Add("IPAddressEnforcement", IPAddressEnforcement);
			dictionary.Add("IdleSessionSignOutForUnmanagedDevices", IdleSessionSignOutForUnmanagedDevices);
			dictionary.Add("BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy", BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy);
			dictionary.Add("BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy", BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy);
			dictionary.Add("OptOutOfGrooveBlock", OptOutOfGrooveBlock);
			dictionary.Add("OptedOutViaAdminPowershell", OptedOutViaAdminPowershell);
			dictionary.Add("PermissiveBrowserFileHandlingOverride", PermissiveBrowserFileHandlingOverride);
			dictionary.Add("TenantIsAccessOn", TenantIsAccessOn);
			dictionary.Add("TenantAccessAllowNewApp", TenantAccessAllowNewApp);
			dictionary.Add("DefaultSharingLinkType", DefaultSharingLinkType);
			dictionary.Add("GuestSharingGroupAllowListSettingPopulated", GuestSharingGroupAllowListSettingPopulated);
			dictionary.Add("WhoCanShareAllowListSettingPopulated", WhoCanShareAllowListSettingPopulated);
			dictionary.Add("DomainRestrictionModeProp", DomainRestrictionModeProp);
			dictionary.Add("ODBMembersCanShare", ODBMembersCanShare);
			dictionary.Add("ODBAccessRequests", ODBAccessRequests);
			dictionary.Add("BlockAccessOnUnmanagedDevices", BlockAccessOnUnmanagedDevices);
			dictionary.Add("LimitedAccessOnUnmanagedDevices", LimitedAccessOnUnmanagedDevices);
			dictionary.Add("ViewOnlyForBlockDownloadPolicy", ViewOnlyForBlockDownloadPolicy);
			dictionary.Add("FolderAnonymousLinkPermission", FolderAnonymousLinkPermission);
			dictionary.Add("FileAnonymousLinkPermission", FileAnonymousLinkPermission);
			dictionary.Add("TenantIsAccessExtended", TenantIsAccessExtended);
			dictionary.Add("TenantIsAccessEngaged", TenantIsAccessEngaged);
			dictionary.Add("DisplayNamesOfFileViewers", DisplayNamesOfFileViewers);
			return dictionary;
		}
	}

	public TenantSettingsInfo(Guid pSiteId, string pSharingCapability, int pAnonymousLinkExpiration, bool pAutoDisablePreviewFeatures, bool pBCCExternalSharingInvitations, bool pBlockMsoFbaAndIdcrlChallenges, bool pCanControlSiteCreationMode, bool pDutyOfCarePeoplePicker, bool pExternalSharingHelpLinkPresent, bool pInfoPath_AllowUserFormBrowser_Enabling, bool pInfoPath_AllowUserFormBrowser_Rendering, bool pInfoPath_ExemptUserAgents_Customize, bool pIPFSFormsTenantAdminEnabled, bool pOfficeClientADALDisabled, bool pProvisionSharedWithEveryoneFolder, bool pRequireAcceptingAccountMatchInvitedAccount, bool pRestrictUnmanagedSyncClientForTenant, bool pShowEveryoneClaim, bool pShowAllUsersClaim, bool pShowEveryoneExceptUsersClaim, bool pSignInAccelerationDomainPresent, int pSiteCreationMode, bool pSPSocialEnabled, bool pSSC2ndAdmin, bool pSSCFormUrlPresent, bool pSSCParentUrlPresent, bool pSSCShow, bool pSSCShowNewGroup, bool pSSCShowNewGroupManagedPathPresent, bool pTenantCanControlSiteCreationMode, bool pTenantEnableWebDavCookieIssuance, bool pTenantWhrValuePresent, bool pUsePersistentCookiesForExplorerView, int pWorkflowConnectedState, bool pYammerEnabled, bool pODBNewUXOff, bool pSPListNewUXOff, string pSitePrefixNoACPMap, string pGroupCreationNewUX, bool pSSCShowNewGroupManagedPathIsDefault, string pPolicyOption, bool pAllowSiteConfidentiality, string pPoundPercent, bool pIPAddressEnforcement, string pIdleSessionSignOutForUnmanagedDevices, bool pBlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy, bool pBlockDownloadOfAllFilesOnUnmanagedDevicesPolicy, bool pOptOutOfGrooveBlock, bool pOptedOutViaAdminPowershell, bool pPermissiveBrowserFileHandlingOverride, bool pTenantIsAccessOn, bool pTenantAccessAllowNewApp, string pDefaultSharingLinkType, bool pGuestSharingGroupAllowListSettingPopulated, bool pWhoCanShareAllowListSettingPopulated, string pDomainRestrictionModeProp, string pODBMembersCanShare, string pODBAccessRequests, bool pBlockAccessOnUnmanagedDevices, bool pLimitedAccessOnUnmanagedDevices, bool pViewOnlyForBlockDownloadPolicy, string pFolderAnonymousLinkPermission, string pFileAnonymousLinkPermission, bool pTenantIsAccessExtended, bool pTenantIsAccessEngaged, bool pDisplayNamesOfFileViewers)
	{
		SiteId = pSiteId;
		SharingCapability = pSharingCapability;
		AnonymousLinkExpiration = pAnonymousLinkExpiration;
		AutoDisablePreviewFeatures = pAutoDisablePreviewFeatures;
		BCCExternalSharingInvitations = pBCCExternalSharingInvitations;
		BlockMsoFbaAndIdcrlChallenges = pBlockMsoFbaAndIdcrlChallenges;
		CanControlSiteCreationMode = pCanControlSiteCreationMode;
		DutyOfCarePeoplePicker = pDutyOfCarePeoplePicker;
		ExternalSharingHelpLinkPresent = pExternalSharingHelpLinkPresent;
		InfoPath_AllowUserFormBrowser_Enabling = pInfoPath_AllowUserFormBrowser_Enabling;
		InfoPath_AllowUserFormBrowser_Rendering = pInfoPath_AllowUserFormBrowser_Rendering;
		InfoPath_ExemptUserAgents_Customize = pInfoPath_ExemptUserAgents_Customize;
		IPFSFormsTenantAdminEnabled = pIPFSFormsTenantAdminEnabled;
		OfficeClientADALDisabled = pOfficeClientADALDisabled;
		ProvisionSharedWithEveryoneFolder = pProvisionSharedWithEveryoneFolder;
		RequireAcceptingAccountMatchInvitedAccount = pRequireAcceptingAccountMatchInvitedAccount;
		RestrictUnmanagedSyncClientForTenant = pRestrictUnmanagedSyncClientForTenant;
		ShowEveryoneClaim = pShowEveryoneClaim;
		ShowAllUsersClaim = pShowAllUsersClaim;
		ShowEveryoneExceptUsersClaim = pShowEveryoneExceptUsersClaim;
		SignInAccelerationDomainPresent = pSignInAccelerationDomainPresent;
		SiteCreationMode = pSiteCreationMode;
		SPSocialEnabled = pSPSocialEnabled;
		SSC2ndAdmin = pSSC2ndAdmin;
		SSCFormUrlPresent = pSSCFormUrlPresent;
		SSCParentUrlPresent = pSSCParentUrlPresent;
		SSCShow = pSSCShow;
		SSCShowNewGroup = pSSCShowNewGroup;
		SSCShowNewGroupManagedPathPresent = pSSCShowNewGroupManagedPathPresent;
		TenantCanControlSiteCreationMode = pTenantCanControlSiteCreationMode;
		TenantEnableWebDavCookieIssuance = pTenantEnableWebDavCookieIssuance;
		TenantWhrValuePresent = pTenantWhrValuePresent;
		UsePersistentCookiesForExplorerView = pUsePersistentCookiesForExplorerView;
		WorkflowConnectedState = pWorkflowConnectedState;
		YammerEnabled = pYammerEnabled;
		ODBNewUXOff = pODBNewUXOff;
		SPListNewUXOff = pSPListNewUXOff;
		SitePrefixNoACPMap = pSitePrefixNoACPMap;
		GroupCreationNewUX = pGroupCreationNewUX;
		SSCShowNewGroupManagedPathIsDefault = pSSCShowNewGroupManagedPathIsDefault;
		PolicyOption = pPolicyOption;
		AllowSiteConfidentiality = pAllowSiteConfidentiality;
		PoundPercent = pPoundPercent;
		IPAddressEnforcement = pIPAddressEnforcement;
		IdleSessionSignOutForUnmanagedDevices = pIdleSessionSignOutForUnmanagedDevices;
		BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy = pBlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy;
		BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy = pBlockDownloadOfAllFilesOnUnmanagedDevicesPolicy;
		OptOutOfGrooveBlock = pOptOutOfGrooveBlock;
		OptedOutViaAdminPowershell = pOptedOutViaAdminPowershell;
		PermissiveBrowserFileHandlingOverride = pPermissiveBrowserFileHandlingOverride;
		TenantIsAccessOn = pTenantIsAccessOn;
		TenantAccessAllowNewApp = pTenantAccessAllowNewApp;
		DefaultSharingLinkType = pDefaultSharingLinkType;
		GuestSharingGroupAllowListSettingPopulated = pGuestSharingGroupAllowListSettingPopulated;
		WhoCanShareAllowListSettingPopulated = pWhoCanShareAllowListSettingPopulated;
		DomainRestrictionModeProp = pDomainRestrictionModeProp;
		ODBMembersCanShare = pODBMembersCanShare;
		ODBAccessRequests = pODBAccessRequests;
		BlockAccessOnUnmanagedDevices = pBlockAccessOnUnmanagedDevices;
		LimitedAccessOnUnmanagedDevices = pLimitedAccessOnUnmanagedDevices;
		ViewOnlyForBlockDownloadPolicy = pViewOnlyForBlockDownloadPolicy;
		FolderAnonymousLinkPermission = pFolderAnonymousLinkPermission;
		FileAnonymousLinkPermission = pFileAnonymousLinkPermission;
		TenantIsAccessExtended = pTenantIsAccessExtended;
		TenantIsAccessEngaged = pTenantIsAccessEngaged;
		DisplayNamesOfFileViewers = pDisplayNamesOfFileViewers;
	}

	internal TenantSettingsInfo()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("TenantSettingsInfo", PropertyDictionary);
	}

	public static void WriteLog(Guid pSiteId, string pSharingCapability, int pAnonymousLinkExpiration, bool pAutoDisablePreviewFeatures, bool pBCCExternalSharingInvitations, bool pBlockMsoFbaAndIdcrlChallenges, bool pCanControlSiteCreationMode, bool pDutyOfCarePeoplePicker, bool pExternalSharingHelpLinkPresent, bool pInfoPath_AllowUserFormBrowser_Enabling, bool pInfoPath_AllowUserFormBrowser_Rendering, bool pInfoPath_ExemptUserAgents_Customize, bool pIPFSFormsTenantAdminEnabled, bool pOfficeClientADALDisabled, bool pProvisionSharedWithEveryoneFolder, bool pRequireAcceptingAccountMatchInvitedAccount, bool pRestrictUnmanagedSyncClientForTenant, bool pShowEveryoneClaim, bool pShowAllUsersClaim, bool pShowEveryoneExceptUsersClaim, bool pSignInAccelerationDomainPresent, int pSiteCreationMode, bool pSPSocialEnabled, bool pSSC2ndAdmin, bool pSSCFormUrlPresent, bool pSSCParentUrlPresent, bool pSSCShow, bool pSSCShowNewGroup, bool pSSCShowNewGroupManagedPathPresent, bool pTenantCanControlSiteCreationMode, bool pTenantEnableWebDavCookieIssuance, bool pTenantWhrValuePresent, bool pUsePersistentCookiesForExplorerView, int pWorkflowConnectedState, bool pYammerEnabled, bool pODBNewUXOff, bool pSPListNewUXOff, string pSitePrefixNoACPMap, string pGroupCreationNewUX, bool pSSCShowNewGroupManagedPathIsDefault, string pPolicyOption, bool pAllowSiteConfidentiality, string pPoundPercent, bool pIPAddressEnforcement, string pIdleSessionSignOutForUnmanagedDevices, bool pBlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy, bool pBlockDownloadOfAllFilesOnUnmanagedDevicesPolicy, bool pOptOutOfGrooveBlock, bool pOptedOutViaAdminPowershell, bool pPermissiveBrowserFileHandlingOverride, bool pTenantIsAccessOn, bool pTenantAccessAllowNewApp, string pDefaultSharingLinkType, bool pGuestSharingGroupAllowListSettingPopulated, bool pWhoCanShareAllowListSettingPopulated, string pDomainRestrictionModeProp, string pODBMembersCanShare, string pODBAccessRequests, bool pBlockAccessOnUnmanagedDevices, bool pLimitedAccessOnUnmanagedDevices, bool pViewOnlyForBlockDownloadPolicy, string pFolderAnonymousLinkPermission, string pFileAnonymousLinkPermission, bool pTenantIsAccessExtended, bool pTenantIsAccessEngaged, bool pDisplayNamesOfFileViewers)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("SharingCapability", pSharingCapability);
		dictionary.Add("AnonymousLinkExpiration", pAnonymousLinkExpiration);
		dictionary.Add("AutoDisablePreviewFeatures", pAutoDisablePreviewFeatures);
		dictionary.Add("BCCExternalSharingInvitations", pBCCExternalSharingInvitations);
		dictionary.Add("BlockMsoFbaAndIdcrlChallenges", pBlockMsoFbaAndIdcrlChallenges);
		dictionary.Add("CanControlSiteCreationMode", pCanControlSiteCreationMode);
		dictionary.Add("DutyOfCarePeoplePicker", pDutyOfCarePeoplePicker);
		dictionary.Add("ExternalSharingHelpLinkPresent", pExternalSharingHelpLinkPresent);
		dictionary.Add("InfoPath_AllowUserFormBrowser_Enabling", pInfoPath_AllowUserFormBrowser_Enabling);
		dictionary.Add("InfoPath_AllowUserFormBrowser_Rendering", pInfoPath_AllowUserFormBrowser_Rendering);
		dictionary.Add("InfoPath_ExemptUserAgents_Customize", pInfoPath_ExemptUserAgents_Customize);
		dictionary.Add("IPFSFormsTenantAdminEnabled", pIPFSFormsTenantAdminEnabled);
		dictionary.Add("OfficeClientADALDisabled", pOfficeClientADALDisabled);
		dictionary.Add("ProvisionSharedWithEveryoneFolder", pProvisionSharedWithEveryoneFolder);
		dictionary.Add("RequireAcceptingAccountMatchInvitedAccount", pRequireAcceptingAccountMatchInvitedAccount);
		dictionary.Add("RestrictUnmanagedSyncClientForTenant", pRestrictUnmanagedSyncClientForTenant);
		dictionary.Add("ShowEveryoneClaim", pShowEveryoneClaim);
		dictionary.Add("ShowAllUsersClaim", pShowAllUsersClaim);
		dictionary.Add("ShowEveryoneExceptUsersClaim", pShowEveryoneExceptUsersClaim);
		dictionary.Add("SignInAccelerationDomainPresent", pSignInAccelerationDomainPresent);
		dictionary.Add("SiteCreationMode", pSiteCreationMode);
		dictionary.Add("SPSocialEnabled", pSPSocialEnabled);
		dictionary.Add("SSC2ndAdmin", pSSC2ndAdmin);
		dictionary.Add("SSCFormUrlPresent", pSSCFormUrlPresent);
		dictionary.Add("SSCParentUrlPresent", pSSCParentUrlPresent);
		dictionary.Add("SSCShow", pSSCShow);
		dictionary.Add("SSCShowNewGroup", pSSCShowNewGroup);
		dictionary.Add("SSCShowNewGroupManagedPathPresent", pSSCShowNewGroupManagedPathPresent);
		dictionary.Add("TenantCanControlSiteCreationMode", pTenantCanControlSiteCreationMode);
		dictionary.Add("TenantEnableWebDavCookieIssuance", pTenantEnableWebDavCookieIssuance);
		dictionary.Add("TenantWhrValuePresent", pTenantWhrValuePresent);
		dictionary.Add("UsePersistentCookiesForExplorerView", pUsePersistentCookiesForExplorerView);
		dictionary.Add("WorkflowConnectedState", pWorkflowConnectedState);
		dictionary.Add("YammerEnabled", pYammerEnabled);
		dictionary.Add("ODBNewUXOff", pODBNewUXOff);
		dictionary.Add("SPListNewUXOff", pSPListNewUXOff);
		dictionary.Add("SitePrefixNoACPMap", pSitePrefixNoACPMap);
		dictionary.Add("GroupCreationNewUX", pGroupCreationNewUX);
		dictionary.Add("SSCShowNewGroupManagedPathIsDefault", pSSCShowNewGroupManagedPathIsDefault);
		dictionary.Add("PolicyOption", pPolicyOption);
		dictionary.Add("AllowSiteConfidentiality", pAllowSiteConfidentiality);
		dictionary.Add("PoundPercent", pPoundPercent);
		dictionary.Add("IPAddressEnforcement", pIPAddressEnforcement);
		dictionary.Add("IdleSessionSignOutForUnmanagedDevices", pIdleSessionSignOutForUnmanagedDevices);
		dictionary.Add("BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy", pBlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy);
		dictionary.Add("BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy", pBlockDownloadOfAllFilesOnUnmanagedDevicesPolicy);
		dictionary.Add("OptOutOfGrooveBlock", pOptOutOfGrooveBlock);
		dictionary.Add("OptedOutViaAdminPowershell", pOptedOutViaAdminPowershell);
		dictionary.Add("PermissiveBrowserFileHandlingOverride", pPermissiveBrowserFileHandlingOverride);
		dictionary.Add("TenantIsAccessOn", pTenantIsAccessOn);
		dictionary.Add("TenantAccessAllowNewApp", pTenantAccessAllowNewApp);
		dictionary.Add("DefaultSharingLinkType", pDefaultSharingLinkType);
		dictionary.Add("GuestSharingGroupAllowListSettingPopulated", pGuestSharingGroupAllowListSettingPopulated);
		dictionary.Add("WhoCanShareAllowListSettingPopulated", pWhoCanShareAllowListSettingPopulated);
		dictionary.Add("DomainRestrictionModeProp", pDomainRestrictionModeProp);
		dictionary.Add("ODBMembersCanShare", pODBMembersCanShare);
		dictionary.Add("ODBAccessRequests", pODBAccessRequests);
		dictionary.Add("BlockAccessOnUnmanagedDevices", pBlockAccessOnUnmanagedDevices);
		dictionary.Add("LimitedAccessOnUnmanagedDevices", pLimitedAccessOnUnmanagedDevices);
		dictionary.Add("ViewOnlyForBlockDownloadPolicy", pViewOnlyForBlockDownloadPolicy);
		dictionary.Add("FolderAnonymousLinkPermission", pFolderAnonymousLinkPermission);
		dictionary.Add("FileAnonymousLinkPermission", pFileAnonymousLinkPermission);
		dictionary.Add("TenantIsAccessExtended", pTenantIsAccessExtended);
		dictionary.Add("TenantIsAccessEngaged", pTenantIsAccessEngaged);
		dictionary.Add("DisplayNamesOfFileViewers", pDisplayNamesOfFileViewers);
		SPSimpleUsageEventLog.WriteLog("TenantSettingsInfo", dictionary);
	}
}
