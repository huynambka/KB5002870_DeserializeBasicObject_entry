using System;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E38 RID: 7736
	[ClientCallableType(IsBeta = true, ServerTypeId = "A683DDD7-7930-4DCC-88FE-DC326C5E514E", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class SharingInformation
	{
		// Token: 0x17005BFB RID: 23547
		// (get) Token: 0x0601313B RID: 78139 RVA: 0x0075BE3B File Offset: 0x0075A03B
		// (set) Token: 0x0601313C RID: 78140 RVA: 0x0075BE43 File Offset: 0x0075A043
		[ClientCallableProperty(Name = "canAddExternalPrincipal")]
		public bool CanAddExternalPrincipal { get; set; }

		// Token: 0x17005BFC RID: 23548
		// (get) Token: 0x0601313D RID: 78141 RVA: 0x0075BE4C File Offset: 0x0075A04C
		// (set) Token: 0x0601313E RID: 78142 RVA: 0x0075BE54 File Offset: 0x0075A054
		[ClientCallableProperty(Name = "canAddInternalPrincipal")]
		public bool CanAddInternalPrincipal { get; set; }

		// Token: 0x17005BFD RID: 23549
		// (get) Token: 0x0601313F RID: 78143 RVA: 0x0075BE5D File Offset: 0x0075A05D
		// (set) Token: 0x06013140 RID: 78144 RVA: 0x0075BE65 File Offset: 0x0075A065
		[ClientCallableProperty(Name = "canRequestAccessForGrantAccess")]
		public bool CanRequestAccessForGrantAccess { get; set; }

		// Token: 0x17005BFE RID: 23550
		// (get) Token: 0x06013141 RID: 78145 RVA: 0x0075BE6E File Offset: 0x0075A06E
		// (set) Token: 0x06013142 RID: 78146 RVA: 0x0075BE76 File Offset: 0x0075A076
		[ClientCallableProperty(Name = "blockPeoplePickerAndSharing")]
		internal bool BlockPeoplePickerAndSharing { get; set; }

		// Token: 0x17005BFF RID: 23551
		// (get) Token: 0x06013143 RID: 78147 RVA: 0x0075BE7F File Offset: 0x0075A07F
		// (set) Token: 0x06013144 RID: 78148 RVA: 0x0075BE87 File Offset: 0x0075A087
		[ClientCallableProperty(Name = "canSendEmail")]
		public bool CanSendEmail { get; set; }

		// Token: 0x17005C00 RID: 23552
		// (get) Token: 0x06013145 RID: 78149 RVA: 0x0075BE90 File Offset: 0x0075A090
		// (set) Token: 0x06013146 RID: 78150 RVA: 0x0075BE98 File Offset: 0x0075A098
		[ClientCallableProperty(Name = "canUseSimplifiedRoles")]
		public bool CanUseSimplifiedRoles { get; set; }

		// Token: 0x17005C01 RID: 23553
		// (get) Token: 0x06013147 RID: 78151 RVA: 0x0075BEA1 File Offset: 0x0075A0A1
		// (set) Token: 0x06013148 RID: 78152 RVA: 0x0075BEA9 File Offset: 0x0075A0A9
		[ClientCallableProperty(Name = "hasUniquePermissions")]
		public bool HasUniquePermissions { get; set; }

		// Token: 0x17005C02 RID: 23554
		// (get) Token: 0x06013149 RID: 78153 RVA: 0x0075BEB2 File Offset: 0x0075A0B2
		// (set) Token: 0x0601314A RID: 78154 RVA: 0x0075BEBA File Offset: 0x0075A0BA
		[ClientCallableProperty(Name = "currentRole")]
		public Role CurrentRole { get; set; }

		// Token: 0x17005C03 RID: 23555
		// (get) Token: 0x0601314B RID: 78155 RVA: 0x0075BEC3 File Offset: 0x0075A0C3
		// (set) Token: 0x0601314C RID: 78156 RVA: 0x0075BECB File Offset: 0x0075A0CB
		[ClientCallableProperty(Name = "sharedObjectType")]
		public SPSharedObjectType SharedObjectType { get; set; }

		// Token: 0x17005C04 RID: 23556
		// (get) Token: 0x0601314D RID: 78157 RVA: 0x0075BED4 File Offset: 0x0075A0D4
		// (set) Token: 0x0601314E RID: 78158 RVA: 0x0075BEDC File Offset: 0x0075A0DC
		[ClientCallableProperty(Name = "directUrl")]
		public string DirectUrl { get; set; }

		// Token: 0x17005C05 RID: 23557
		// (get) Token: 0x0601314F RID: 78159 RVA: 0x0075BEE5 File Offset: 0x0075A0E5
		// (set) Token: 0x06013150 RID: 78160 RVA: 0x0075BEED File Offset: 0x0075A0ED
		[ClientCallableProperty(Name = "webUrl")]
		public string WebUrl { get; set; }

		// Token: 0x17005C06 RID: 23558
		// (get) Token: 0x06013151 RID: 78161 RVA: 0x0075BEF6 File Offset: 0x0075A0F6
		// (set) Token: 0x06013152 RID: 78162 RVA: 0x0075BEFE File Offset: 0x0075A0FE
		[ClientCallableProperty(Name = "shareUiUrl")]
		public string ShareUiUrl { get; set; }

		// Token: 0x17005C07 RID: 23559
		// (get) Token: 0x06013153 RID: 78163 RVA: 0x0075BF07 File Offset: 0x0075A107
		// (set) Token: 0x06013154 RID: 78164 RVA: 0x0075BF0F File Offset: 0x0075A10F
		[ClientCallableProperty(Name = "microserviceShareUiUrl")]
		public string MicroserviceShareUiUrl { get; set; }

		// Token: 0x17005C08 RID: 23560
		// (get) Token: 0x06013155 RID: 78165 RVA: 0x0075BF18 File Offset: 0x0075A118
		// (set) Token: 0x06013156 RID: 78166 RVA: 0x0075BF20 File Offset: 0x0075A120
		[ClientCallableProperty(Name = "defaultLinkKind")]
		public SharingLinkKind DefaultLinkKind { get; set; }

		// Token: 0x17005C09 RID: 23561
		// (get) Token: 0x06013157 RID: 78167 RVA: 0x0075BF29 File Offset: 0x0075A129
		// (set) Token: 0x06013158 RID: 78168 RVA: 0x0075BF31 File Offset: 0x0075A131
		[ClientCallableProperty(Name = "anonymousLinkExpirationRestrictionDays")]
		public int AnonymousLinkExpirationRestrictionDays { get; set; }

		// Token: 0x17005C0A RID: 23562
		// (get) Token: 0x06013159 RID: 78169 RVA: 0x0075BF3A File Offset: 0x0075A13A
		// (set) Token: 0x0601315A RID: 78170 RVA: 0x0075BF42 File Offset: 0x0075A142
		[ClientCallableProperty(Name = "showExternalSharingWarning")]
		internal bool ShowExternalSharingWarning { get; set; }

		// Token: 0x17005C0B RID: 23563
		// (get) Token: 0x0601315B RID: 78171 RVA: 0x0075BF4B File Offset: 0x0075A14B
		// (set) Token: 0x0601315C RID: 78172 RVA: 0x0075BF53 File Offset: 0x0075A153
		[ClientCallableProperty(Name = "defaultShareLinkPermission")]
		public Role DefaultShareLinkPermission { get; set; }

		// Token: 0x17005C0C RID: 23564
		// (get) Token: 0x0601315D RID: 78173 RVA: 0x0075BF5C File Offset: 0x0075A15C
		// (set) Token: 0x0601315E RID: 78174 RVA: 0x0075BF64 File Offset: 0x0075A164
		[ClientCallableProperty(Name = "sharingAbilities", IsBeta = true)]
		internal SharingAbilities SharingAbilities { get; set; }

		// Token: 0x17005C0D RID: 23565
		// (get) Token: 0x0601315F RID: 78175 RVA: 0x0075BF6D File Offset: 0x0075A16D
		// (set) Token: 0x06013160 RID: 78176 RVA: 0x0075BF75 File Offset: 0x0075A175
		[ClientCallableProperty(Name = "sharingStatus")]
		public SharingStatus SharingStatus { get; set; }

		// Token: 0x17005C0E RID: 23566
		// (get) Token: 0x06013161 RID: 78177 RVA: 0x0075BF80 File Offset: 0x0075A180
		[ClientCallableProperty(Name = "permissionsInformation", ExcludeFromDefaultRetrieve = true)]
		public PermissionCollection PermissionsInformation
		{
			get
			{
				if (this.m_PermissionsInformation == null && this.CurrentRole != Role.None && !SPSecurableObjectExtensions.GetPermissionInfoData(this.m_CurrentListItem, this.m_usc, this.CurrentRole, this.m_MaxPrincipalsToReturn, out this.m_PermissionsInformation))
				{
					ULS.SendTraceTag(20572241U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.GetSharingInformation: Failed to Populate PermissionsInformation");
				}
				return this.m_PermissionsInformation;
			}
		}

		// Token: 0x17005C0F RID: 23567
		// (get) Token: 0x06013162 RID: 78178 RVA: 0x0075BFE0 File Offset: 0x0075A1E0
		[ClientCallableProperty(Name = "pickerSettings", ExcludeFromDefaultRetrieve = true)]
		public PickerSettings PickerSettings
		{
			get
			{
				if (this.m_PickerSettings == null)
				{
					this.m_PickerSettings = new PickerSettings();
					this.m_PickerSettings.SelectionSet = "User,SecGroup,SPGroup";
					this.m_PickerSettings.AllowEmailAddresses = this.CanAddExternalPrincipal;
					this.m_PickerSettings.PrincipalAccountType = "User,SecGroup,SPGroup";
					this.m_PickerSettings.AllowOnlyEmailAddresses = SPUtility.IsDutyOfCarePeoplePicker();
					this.m_PickerSettings.VisibleSuggestions = 5;
					if (this.m_CurrentListItem.Web.CurrentUser.IsShareByEmailGuestUser)
					{
						this.m_PickerSettings.PrincipalSource = SPPrincipalSource.UserInfoList;
					}
					SPSiteSubscription siteSubscription = this.m_CurrentListItem.Web.Site.SiteSubscription;
					if (siteSubscription != null)
					{
						this.m_PickerSettings.QuerySettings = new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.PeoplePickerQuerySettings
						{
							IsSharing = true
						};
						bool stringSubscriptionSettingAsBool = SPCollaborationTypesHelper.GetStringSubscriptionSettingAsBool(siteSubscription, SPCollaborationTypesHelper.PropertyName.EveryoneExceptExternalClaim, true);
						if (!stringSubscriptionSettingAsBool)
						{
							this.m_PickerSettings.QuerySettings.ExcludeAllUsersOnTenantClaim = !stringSubscriptionSettingAsBool;
						}
					}
					else
					{
						ULS.SendTraceTag(20572242U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SharingInformation.PickerSettings: Failed to get listItem.Web.Site.SiteSubscription to get Tenant Settings");
					}
				}
				return this.m_PickerSettings;
			}
		}

		// Token: 0x17005C10 RID: 23568
		// (get) Token: 0x06013163 RID: 78179 RVA: 0x0075C0E4 File Offset: 0x0075A2E4
		[ClientCallableProperty(Name = "domainRestrictionSettings", ExcludeFromDefaultRetrieve = true)]
		public DomainRestrictionSettings DomainRestrictionSettings
		{
			get
			{
				if (this.m_DomainRestrictionSettings == null)
				{
					this.m_DomainRestrictionSettings = new DomainRestrictionSettings();
					this.m_DomainRestrictionSettings.RestrictedDomains = string.Empty;
					this.m_DomainRestrictionSettings.RestrictedDomainsAtSite = string.Empty;
					SPSite site = this.m_CurrentListItem.Web.Site;
					if (site != null)
					{
						if (!string.IsNullOrWhiteSpace(site.AllowList))
						{
							this.m_DomainRestrictionSettings.RestrictedDomainsAtSite = site.AllowList;
							this.m_DomainRestrictionSettings.DomainRestrictionModeAtSite = SharingDomainRestrictionMode.AllowList;
						}
						else if (!string.IsNullOrWhiteSpace(site.DenyList))
						{
							this.m_DomainRestrictionSettings.RestrictedDomainsAtSite = site.AllowList;
							this.m_DomainRestrictionSettings.DomainRestrictionModeAtSite = SharingDomainRestrictionMode.BlockList;
						}
					}
					if (site.SiteSubscription != null)
					{
						SPAllowDenyListManager manager = SPAllowDenyListManager.GetManager(site.SiteSubscription);
						this.m_DomainRestrictionSettings.DomainRestrictionMode = manager.DomainRestrictionMode;
						if (manager.DomainRestrictionMode == SharingDomainRestrictionMode.AllowList)
						{
							this.m_DomainRestrictionSettings.RestrictedDomains = manager.AllowList.TenantItemsToString();
						}
						else if (manager.DomainRestrictionMode == SharingDomainRestrictionMode.BlockList)
						{
							this.m_DomainRestrictionSettings.RestrictedDomains = manager.DenyList.TenantItemsToString();
						}
					}
				}
				return this.m_DomainRestrictionSettings;
			}
		}

		// Token: 0x17005C11 RID: 23569
		// (get) Token: 0x06013164 RID: 78180 RVA: 0x0075C1FC File Offset: 0x0075A3FC
		[ClientCallableProperty(Name = "accessRequestSettings", ExcludeFromDefaultRetrieve = true)]
		public AccessRequestSettings AccessRequestSettings
		{
			get
			{
				if (this.m_AccessRequestSettings == null)
				{
					this.m_AccessRequestSettings = new AccessRequestSettings();
					if (this.m_CurrentListItem.Web.RequestAccessEnabled && this.m_CurrentListItem.ParentList.RequestAccessEnabled)
					{
						try
						{
							if (SPAccessRequestsUtility.DoesUserHavePermsForAccReqList(this.m_CurrentListItem.Web.FirstUniqueAncestorWeb))
							{
								SPWeb firstUniqueAncestorWeb = this.m_CurrentListItem.Web.FirstUniqueAncestorWeb;
								WebAccessRequestsPromptStatus webAccessRequestsPromptStatus = SPAccessRequestsUtility.GetWebAccessRequestsPromptStatus(firstUniqueAncestorWeb);
								if (webAccessRequestsPromptStatus.ShouldPromptUserForPendingAccessRequests)
								{
									this.m_AccessRequestSettings.HasPendingAccessRequests = true;
									this.m_AccessRequestSettings.PendingAccessRequestsLink = SPAccessRequestsUtility.GetUrlToPendingRequestsPage(firstUniqueAncestorWeb, SPAccessRequestsUtility.RequestsPageType.PendingRequestsAndInvitations);
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(22639897U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SharingInformation.AccessRequestSettings: Exception while getting pending access requests: [{0}]", new object[] { ex });
						}
						if (!this.m_CurrentListItem.Web.MembersCanShare)
						{
							this.m_AccessRequestSettings.RequiresAccessApproval = this.CurrentRole != Role.Owner;
						}
						else
						{
							this.m_AccessRequestSettings.RequiresAccessApproval = this.CurrentRole != Role.Owner && this.CurrentRole != Role.Edit;
						}
					}
				}
				return this.m_AccessRequestSettings;
			}
		}

		// Token: 0x06013165 RID: 78181 RVA: 0x0075C32C File Offset: 0x0075A52C
		internal SharingInformation(SPListItem listItem, UserSharingCapabilities usc, int maxPrincipalsToReturn)
		{
			this.CanAddExternalPrincipal = false;
			this.CanAddInternalPrincipal = false;
			this.CanRequestAccessForGrantAccess = false;
			this.CanSendEmail = false;
			this.CanUseSimplifiedRoles = false;
			this.CurrentRole = Role.None;
			this.HasUniquePermissions = false;
			this.m_CurrentListItem = listItem;
			this.m_usc = usc;
			this.m_MaxPrincipalsToReturn = maxPrincipalsToReturn;
		}

		// Token: 0x0400C7CE RID: 51150
		private int m_MaxPrincipalsToReturn;

		// Token: 0x0400C7CF RID: 51151
		private SPListItem m_CurrentListItem;

		// Token: 0x0400C7D0 RID: 51152
		private UserSharingCapabilities m_usc;

		// Token: 0x0400C7D1 RID: 51153
		private PermissionCollection m_PermissionsInformation;

		// Token: 0x0400C7D2 RID: 51154
		private PickerSettings m_PickerSettings;

		// Token: 0x0400C7D3 RID: 51155
		private DomainRestrictionSettings m_DomainRestrictionSettings;

		// Token: 0x0400C7D4 RID: 51156
		private AccessRequestSettings m_AccessRequestSettings;
	}
}
