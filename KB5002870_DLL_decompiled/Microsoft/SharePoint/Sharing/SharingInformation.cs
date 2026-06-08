using System;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ServerTypeId = "A683DDD7-7930-4DCC-88FE-DC326C5E514E", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class SharingInformation
{
	private int m_MaxPrincipalsToReturn;

	private SPListItem m_CurrentListItem;

	private UserSharingCapabilities m_usc;

	private PermissionCollection m_PermissionsInformation;

	private PickerSettings m_PickerSettings;

	private DomainRestrictionSettings m_DomainRestrictionSettings;

	private AccessRequestSettings m_AccessRequestSettings;

	[ClientCallableProperty(Name = "canAddExternalPrincipal")]
	public bool CanAddExternalPrincipal { get; set; }

	[ClientCallableProperty(Name = "canAddInternalPrincipal")]
	public bool CanAddInternalPrincipal { get; set; }

	[ClientCallableProperty(Name = "canRequestAccessForGrantAccess")]
	public bool CanRequestAccessForGrantAccess { get; set; }

	[ClientCallableProperty(Name = "blockPeoplePickerAndSharing")]
	internal bool BlockPeoplePickerAndSharing { get; set; }

	[ClientCallableProperty(Name = "canSendEmail")]
	public bool CanSendEmail { get; set; }

	[ClientCallableProperty(Name = "canUseSimplifiedRoles")]
	public bool CanUseSimplifiedRoles { get; set; }

	[ClientCallableProperty(Name = "hasUniquePermissions")]
	public bool HasUniquePermissions { get; set; }

	[ClientCallableProperty(Name = "currentRole")]
	public Role CurrentRole { get; set; }

	[ClientCallableProperty(Name = "sharedObjectType")]
	public SPSharedObjectType SharedObjectType { get; set; }

	[ClientCallableProperty(Name = "directUrl")]
	public string DirectUrl { get; set; }

	[ClientCallableProperty(Name = "webUrl")]
	public string WebUrl { get; set; }

	[ClientCallableProperty(Name = "shareUiUrl")]
	public string ShareUiUrl { get; set; }

	[ClientCallableProperty(Name = "microserviceShareUiUrl")]
	public string MicroserviceShareUiUrl { get; set; }

	[ClientCallableProperty(Name = "defaultLinkKind")]
	public SharingLinkKind DefaultLinkKind { get; set; }

	[ClientCallableProperty(Name = "anonymousLinkExpirationRestrictionDays")]
	public int AnonymousLinkExpirationRestrictionDays { get; set; }

	[ClientCallableProperty(Name = "showExternalSharingWarning")]
	internal bool ShowExternalSharingWarning { get; set; }

	[ClientCallableProperty(Name = "defaultShareLinkPermission")]
	public Role DefaultShareLinkPermission { get; set; }

	[ClientCallableProperty(Name = "sharingAbilities", IsBeta = true)]
	internal SharingAbilities SharingAbilities { get; set; }

	[ClientCallableProperty(Name = "sharingStatus")]
	public SharingStatus SharingStatus { get; set; }

	[ClientCallableProperty(Name = "permissionsInformation", ExcludeFromDefaultRetrieve = true)]
	public PermissionCollection PermissionsInformation
	{
		get
		{
			if (m_PermissionsInformation == null && CurrentRole != Role.None && !SPSecurableObjectExtensions.GetPermissionInfoData(m_CurrentListItem, m_usc, CurrentRole, m_MaxPrincipalsToReturn, out m_PermissionsInformation))
			{
				ULS.SendTraceTag(20572241u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.GetSharingInformation: Failed to Populate PermissionsInformation");
			}
			return m_PermissionsInformation;
		}
	}

	[ClientCallableProperty(Name = "pickerSettings", ExcludeFromDefaultRetrieve = true)]
	public PickerSettings PickerSettings
	{
		get
		{
			if (m_PickerSettings == null)
			{
				m_PickerSettings = new PickerSettings();
				m_PickerSettings.SelectionSet = "User,SecGroup,SPGroup";
				m_PickerSettings.AllowEmailAddresses = CanAddExternalPrincipal;
				m_PickerSettings.PrincipalAccountType = "User,SecGroup,SPGroup";
				m_PickerSettings.AllowOnlyEmailAddresses = SPUtility.IsDutyOfCarePeoplePicker();
				m_PickerSettings.VisibleSuggestions = 5;
				if (m_CurrentListItem.Web.CurrentUser.IsShareByEmailGuestUser)
				{
					m_PickerSettings.PrincipalSource = SPPrincipalSource.UserInfoList;
				}
				SPSiteSubscription siteSubscription = m_CurrentListItem.Web.Site.SiteSubscription;
				if (siteSubscription != null)
				{
					m_PickerSettings.QuerySettings = new PeoplePickerQuerySettings
					{
						IsSharing = true
					};
					bool stringSubscriptionSettingAsBool = SPCollaborationTypesHelper.GetStringSubscriptionSettingAsBool(siteSubscription, SPCollaborationTypesHelper.PropertyName.EveryoneExceptExternalClaim, defaultValue: true);
					if (!stringSubscriptionSettingAsBool)
					{
						m_PickerSettings.QuerySettings.ExcludeAllUsersOnTenantClaim = !stringSubscriptionSettingAsBool;
					}
				}
				else
				{
					ULS.SendTraceTag(20572242u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SharingInformation.PickerSettings: Failed to get listItem.Web.Site.SiteSubscription to get Tenant Settings");
				}
			}
			return m_PickerSettings;
		}
	}

	[ClientCallableProperty(Name = "domainRestrictionSettings", ExcludeFromDefaultRetrieve = true)]
	public DomainRestrictionSettings DomainRestrictionSettings
	{
		get
		{
			if (m_DomainRestrictionSettings == null)
			{
				m_DomainRestrictionSettings = new DomainRestrictionSettings();
				m_DomainRestrictionSettings.RestrictedDomains = string.Empty;
				m_DomainRestrictionSettings.RestrictedDomainsAtSite = string.Empty;
				SPSite site = m_CurrentListItem.Web.Site;
				if (site != null)
				{
					if (!string.IsNullOrWhiteSpace(site.AllowList))
					{
						m_DomainRestrictionSettings.RestrictedDomainsAtSite = site.AllowList;
						m_DomainRestrictionSettings.DomainRestrictionModeAtSite = SharingDomainRestrictionMode.AllowList;
					}
					else if (!string.IsNullOrWhiteSpace(site.DenyList))
					{
						m_DomainRestrictionSettings.RestrictedDomainsAtSite = site.AllowList;
						m_DomainRestrictionSettings.DomainRestrictionModeAtSite = SharingDomainRestrictionMode.BlockList;
					}
				}
				if (site.SiteSubscription != null)
				{
					SPAllowDenyListManager manager = SPAllowDenyListManager.GetManager(site.SiteSubscription);
					m_DomainRestrictionSettings.DomainRestrictionMode = manager.DomainRestrictionMode;
					if (manager.DomainRestrictionMode == SharingDomainRestrictionMode.AllowList)
					{
						m_DomainRestrictionSettings.RestrictedDomains = manager.AllowList.TenantItemsToString();
					}
					else if (manager.DomainRestrictionMode == SharingDomainRestrictionMode.BlockList)
					{
						m_DomainRestrictionSettings.RestrictedDomains = manager.DenyList.TenantItemsToString();
					}
				}
			}
			return m_DomainRestrictionSettings;
		}
	}

	[ClientCallableProperty(Name = "accessRequestSettings", ExcludeFromDefaultRetrieve = true)]
	public AccessRequestSettings AccessRequestSettings
	{
		get
		{
			if (m_AccessRequestSettings == null)
			{
				m_AccessRequestSettings = new AccessRequestSettings();
				if (m_CurrentListItem.Web.RequestAccessEnabled && m_CurrentListItem.ParentList.RequestAccessEnabled)
				{
					try
					{
						if (SPAccessRequestsUtility.DoesUserHavePermsForAccReqList(m_CurrentListItem.Web.FirstUniqueAncestorWeb))
						{
							SPWeb firstUniqueAncestorWeb = m_CurrentListItem.Web.FirstUniqueAncestorWeb;
							WebAccessRequestsPromptStatus webAccessRequestsPromptStatus = SPAccessRequestsUtility.GetWebAccessRequestsPromptStatus(firstUniqueAncestorWeb);
							if (webAccessRequestsPromptStatus.ShouldPromptUserForPendingAccessRequests)
							{
								m_AccessRequestSettings.HasPendingAccessRequests = true;
								m_AccessRequestSettings.PendingAccessRequestsLink = SPAccessRequestsUtility.GetUrlToPendingRequestsPage(firstUniqueAncestorWeb, SPAccessRequestsUtility.RequestsPageType.PendingRequestsAndInvitations);
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(22639897u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SharingInformation.AccessRequestSettings: Exception while getting pending access requests: [{0}]", ex);
					}
					if (!m_CurrentListItem.Web.MembersCanShare)
					{
						m_AccessRequestSettings.RequiresAccessApproval = CurrentRole != Role.Owner;
					}
					else
					{
						m_AccessRequestSettings.RequiresAccessApproval = CurrentRole != Role.Owner && CurrentRole != Role.Edit;
					}
				}
			}
			return m_AccessRequestSettings;
		}
	}

	internal SharingInformation(SPListItem listItem, UserSharingCapabilities usc, int maxPrincipalsToReturn)
	{
		CanAddExternalPrincipal = false;
		CanAddInternalPrincipal = false;
		CanRequestAccessForGrantAccess = false;
		CanSendEmail = false;
		CanUseSimplifiedRoles = false;
		CurrentRole = Role.None;
		HasUniquePermissions = false;
		m_CurrentListItem = listItem;
		m_usc = usc;
		m_MaxPrincipalsToReturn = maxPrincipalsToReturn;
	}
}
