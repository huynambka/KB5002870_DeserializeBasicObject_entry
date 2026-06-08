using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class TenantSettingsInfo : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SharingCapability { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int AnonymousLinkExpiration { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool AutoDisablePreviewFeatures { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool BCCExternalSharingInvitations { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool BlockMsoFbaAndIdcrlChallenges { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool CanControlSiteCreationMode { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool DutyOfCarePeoplePicker { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool ExternalSharingHelpLinkPresent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool InfoPath_AllowUserFormBrowser_Enabling { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool InfoPath_AllowUserFormBrowser_Rendering { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool InfoPath_ExemptUserAgents_Customize { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IPFSFormsTenantAdminEnabled { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool OfficeClientADALDisabled { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool ProvisionSharedWithEveryoneFolder { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool RequireAcceptingAccountMatchInvitedAccount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool RestrictUnmanagedSyncClientForTenant { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool ShowEveryoneClaim { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool ShowAllUsersClaim { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool ShowEveryoneExceptUsersClaim { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool SignInAccelerationDomainPresent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SiteCreationMode { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool SPSocialEnabled { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool SSC2ndAdmin { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool SSCFormUrlPresent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool SSCParentUrlPresent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool SSCShow { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool SSCShowNewGroup { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool SSCShowNewGroupManagedPathPresent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool TenantCanControlSiteCreationMode { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool TenantEnableWebDavCookieIssuance { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool TenantWhrValuePresent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool UsePersistentCookiesForExplorerView { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int WorkflowConnectedState { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool YammerEnabled { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool ODBNewUXOff { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool SPListNewUXOff { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SitePrefixNoACPMap { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string GroupCreationNewUX { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool SSCShowNewGroupManagedPathIsDefault { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PolicyOption { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool AllowSiteConfidentiality { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PoundPercent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IPAddressEnforcement { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string IdleSessionSignOutForUnmanagedDevices { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool OptOutOfGrooveBlock { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool OptedOutViaAdminPowershell { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool PermissiveBrowserFileHandlingOverride { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool TenantIsAccessOn { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool TenantAccessAllowNewApp { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DefaultSharingLinkType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool GuestSharingGroupAllowListSettingPopulated { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool WhoCanShareAllowListSettingPopulated { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DomainRestrictionModeProp { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ODBMembersCanShare { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ODBAccessRequests { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool BlockAccessOnUnmanagedDevices { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool LimitedAccessOnUnmanagedDevices { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool ViewOnlyForBlockDownloadPolicy { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FolderAnonymousLinkPermission { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FileAnonymousLinkPermission { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool TenantIsAccessExtended { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool TenantIsAccessEngaged { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool DisplayNamesOfFileViewers { get; private set; }

	public TenantSettingsInfo(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("SiteId", out var value) && value is Guid)
		{
			SiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SharingCapability", out value))
		{
			SharingCapability = value as string;
		}
		if (entry.CustomProperties.TryGetValue("AnonymousLinkExpiration", out value) && value is int)
		{
			AnonymousLinkExpiration = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("AutoDisablePreviewFeatures", out value) && value is bool)
		{
			AutoDisablePreviewFeatures = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("BCCExternalSharingInvitations", out value) && value is bool)
		{
			BCCExternalSharingInvitations = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("BlockMsoFbaAndIdcrlChallenges", out value) && value is bool)
		{
			BlockMsoFbaAndIdcrlChallenges = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("CanControlSiteCreationMode", out value) && value is bool)
		{
			CanControlSiteCreationMode = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("DutyOfCarePeoplePicker", out value) && value is bool)
		{
			DutyOfCarePeoplePicker = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("ExternalSharingHelpLinkPresent", out value) && value is bool)
		{
			ExternalSharingHelpLinkPresent = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("InfoPath_AllowUserFormBrowser_Enabling", out value) && value is bool)
		{
			InfoPath_AllowUserFormBrowser_Enabling = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("InfoPath_AllowUserFormBrowser_Rendering", out value) && value is bool)
		{
			InfoPath_AllowUserFormBrowser_Rendering = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("InfoPath_ExemptUserAgents_Customize", out value) && value is bool)
		{
			InfoPath_ExemptUserAgents_Customize = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("IPFSFormsTenantAdminEnabled", out value) && value is bool)
		{
			IPFSFormsTenantAdminEnabled = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("OfficeClientADALDisabled", out value) && value is bool)
		{
			OfficeClientADALDisabled = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("ProvisionSharedWithEveryoneFolder", out value) && value is bool)
		{
			ProvisionSharedWithEveryoneFolder = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("RequireAcceptingAccountMatchInvitedAccount", out value) && value is bool)
		{
			RequireAcceptingAccountMatchInvitedAccount = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("RestrictUnmanagedSyncClientForTenant", out value) && value is bool)
		{
			RestrictUnmanagedSyncClientForTenant = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("ShowEveryoneClaim", out value) && value is bool)
		{
			ShowEveryoneClaim = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("ShowAllUsersClaim", out value) && value is bool)
		{
			ShowAllUsersClaim = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("ShowEveryoneExceptUsersClaim", out value) && value is bool)
		{
			ShowEveryoneExceptUsersClaim = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("SignInAccelerationDomainPresent", out value) && value is bool)
		{
			SignInAccelerationDomainPresent = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteCreationMode", out value) && value is int)
		{
			SiteCreationMode = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SPSocialEnabled", out value) && value is bool)
		{
			SPSocialEnabled = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("SSC2ndAdmin", out value) && value is bool)
		{
			SSC2ndAdmin = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("SSCFormUrlPresent", out value) && value is bool)
		{
			SSCFormUrlPresent = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("SSCParentUrlPresent", out value) && value is bool)
		{
			SSCParentUrlPresent = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("SSCShow", out value) && value is bool)
		{
			SSCShow = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("SSCShowNewGroup", out value) && value is bool)
		{
			SSCShowNewGroup = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("SSCShowNewGroupManagedPathPresent", out value) && value is bool)
		{
			SSCShowNewGroupManagedPathPresent = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("TenantCanControlSiteCreationMode", out value) && value is bool)
		{
			TenantCanControlSiteCreationMode = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("TenantEnableWebDavCookieIssuance", out value) && value is bool)
		{
			TenantEnableWebDavCookieIssuance = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("TenantWhrValuePresent", out value) && value is bool)
		{
			TenantWhrValuePresent = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("UsePersistentCookiesForExplorerView", out value) && value is bool)
		{
			UsePersistentCookiesForExplorerView = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("WorkflowConnectedState", out value) && value is int)
		{
			WorkflowConnectedState = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("YammerEnabled", out value) && value is bool)
		{
			YammerEnabled = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("ODBNewUXOff", out value) && value is bool)
		{
			ODBNewUXOff = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("SPListNewUXOff", out value) && value is bool)
		{
			SPListNewUXOff = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("SitePrefixNoACPMap", out value))
		{
			SitePrefixNoACPMap = value as string;
		}
		if (entry.CustomProperties.TryGetValue("GroupCreationNewUX", out value))
		{
			GroupCreationNewUX = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SSCShowNewGroupManagedPathIsDefault", out value) && value is bool)
		{
			SSCShowNewGroupManagedPathIsDefault = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("PolicyOption", out value))
		{
			PolicyOption = value as string;
		}
		if (entry.CustomProperties.TryGetValue("AllowSiteConfidentiality", out value) && value is bool)
		{
			AllowSiteConfidentiality = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("PoundPercent", out value))
		{
			PoundPercent = value as string;
		}
		if (entry.CustomProperties.TryGetValue("IPAddressEnforcement", out value) && value is bool)
		{
			IPAddressEnforcement = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("IdleSessionSignOutForUnmanagedDevices", out value))
		{
			IdleSessionSignOutForUnmanagedDevices = value as string;
		}
		if (entry.CustomProperties.TryGetValue("BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy", out value) && value is bool)
		{
			BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy", out value) && value is bool)
		{
			BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("OptOutOfGrooveBlock", out value) && value is bool)
		{
			OptOutOfGrooveBlock = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("OptedOutViaAdminPowershell", out value) && value is bool)
		{
			OptedOutViaAdminPowershell = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("PermissiveBrowserFileHandlingOverride", out value) && value is bool)
		{
			PermissiveBrowserFileHandlingOverride = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("TenantIsAccessOn", out value) && value is bool)
		{
			TenantIsAccessOn = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("TenantAccessAllowNewApp", out value) && value is bool)
		{
			TenantAccessAllowNewApp = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("DefaultSharingLinkType", out value))
		{
			DefaultSharingLinkType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("GuestSharingGroupAllowListSettingPopulated", out value) && value is bool)
		{
			GuestSharingGroupAllowListSettingPopulated = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("WhoCanShareAllowListSettingPopulated", out value) && value is bool)
		{
			WhoCanShareAllowListSettingPopulated = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("DomainRestrictionModeProp", out value))
		{
			DomainRestrictionModeProp = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ODBMembersCanShare", out value))
		{
			ODBMembersCanShare = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ODBAccessRequests", out value))
		{
			ODBAccessRequests = value as string;
		}
		if (entry.CustomProperties.TryGetValue("BlockAccessOnUnmanagedDevices", out value) && value is bool)
		{
			BlockAccessOnUnmanagedDevices = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("LimitedAccessOnUnmanagedDevices", out value) && value is bool)
		{
			LimitedAccessOnUnmanagedDevices = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("ViewOnlyForBlockDownloadPolicy", out value) && value is bool)
		{
			ViewOnlyForBlockDownloadPolicy = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("FolderAnonymousLinkPermission", out value))
		{
			FolderAnonymousLinkPermission = value as string;
		}
		if (entry.CustomProperties.TryGetValue("FileAnonymousLinkPermission", out value))
		{
			FileAnonymousLinkPermission = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TenantIsAccessExtended", out value) && value is bool)
		{
			TenantIsAccessExtended = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("TenantIsAccessEngaged", out value) && value is bool)
		{
			TenantIsAccessEngaged = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("DisplayNamesOfFileViewers", out value) && value is bool)
		{
			DisplayNamesOfFileViewers = (bool)value;
		}
	}
}
