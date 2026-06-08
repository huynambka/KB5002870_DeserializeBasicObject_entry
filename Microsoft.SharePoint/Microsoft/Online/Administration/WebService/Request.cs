using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003BB RID: 955
	[KnownType(typeof(RetryGroupProvisioningRequest))]
	[KnownType(typeof(GetGroupMembershipForUserByNetIdRequest))]
	[KnownType(typeof(GetWellKnownGroupMembershipForUserByUpnRequest))]
	[KnownType(typeof(GetUserLicensesByUpnRequest))]
	[KnownType(typeof(GetUserLicensesRequest))]
	[KnownType(typeof(SetUserLicensesRequest))]
	[KnownType(typeof(SetUserLicensesByUpnRequest))]
	[KnownType(typeof(NavigateUserResultsRequest))]
	[KnownType(typeof(NavigateUserReferenceResultsRequest))]
	[KnownType(typeof(ReadApplicationPasswordsRequest))]
	[DataContract(Name = "Request", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[KnownType(typeof(DeleteApplicationPasswordRequest))]
	[KnownType(typeof(UpdateUserCredentialsRequest))]
	[KnownType(typeof(SetO365ShellUserCustomizationRequest))]
	[KnownType(typeof(SetUserStrongAuthenticationProofTimeRequest))]
	[KnownType(typeof(SetUserStrongAuthenticationRememberDevicesNotIssuedBeforeRequest))]
	[KnownType(typeof(AddUserViewRequest))]
	[KnownType(typeof(GetUserViewRequest))]
	[KnownType(typeof(SetGroupLicensesRequest))]
	[KnownType(typeof(RemoveUserViewRequest))]
	[KnownType(typeof(RemoveUserViewByNameRequest))]
	[KnownType(typeof(SetUserViewRequest))]
	[KnownType(typeof(AddServicePrincipalRequest))]
	[KnownType(typeof(AddServicePrincipalFromTemplateRequest))]
	[KnownType(typeof(AddServicePrincipalCredentialsRequest))]
	[KnownType(typeof(AddServicePrincipalCredentialsBySpnRequest))]
	[KnownType(typeof(AddServicePrincipalCredentialsByAppPrincipalIdRequest))]
	[KnownType(typeof(RemoveFirstPartyServicePrincipalRequest))]
	[KnownType(typeof(RemoveServicePrincipalRequest))]
	[KnownType(typeof(RemoveServicePrincipalByAppPrincipalIdRequest))]
	[KnownType(typeof(RemoveServicePrincipalBySpnRequest))]
	[KnownType(typeof(GetServicePrincipalRequest))]
	[KnownType(typeof(GetServicePrincipalByAppPrincipalIdRequest))]
	[KnownType(typeof(GetServicePrincipalBySpnRequest))]
	[KnownType(typeof(RemoveServicePrincipalCredentialsRequest))]
	[KnownType(typeof(RemoveServicePrincipalCredentialsBySpnRequest))]
	[KnownType(typeof(RemoveServicePrincipalCredentialsByAppPrincipalIdRequest))]
	[KnownType(typeof(SetServicePrincipalRequest))]
	[KnownType(typeof(ListServicePrincipalsRequest))]
	[KnownType(typeof(NavigateServicePrincipalResultsRequest))]
	[KnownType(typeof(ListServicePrincipalCredentialsRequest))]
	[KnownType(typeof(ListServicePrincipalCredentialsByAppPrincipalIdRequest))]
	[KnownType(typeof(ListServicePrincipalCredentialsBySpnRequest))]
	[KnownType(typeof(CreateDelegationEntryRequest))]
	[KnownType(typeof(DeleteDelegationEntryRequest))]
	[KnownType(typeof(UpdateDelegationEntryRequest))]
	[KnownType(typeof(AddOrUpdateKeyGroupRequest))]
	[KnownType(typeof(RemoveKeyGroupRequest))]
	[KnownType(typeof(GetKeyGroupRequest))]
	[KnownType(typeof(RemoveKeysRequest))]
	[KnownType(typeof(AddGroupRequest))]
	[KnownType(typeof(AddWellKnownGroupRequest))]
	[KnownType(typeof(RemoveGroupRequest))]
	[KnownType(typeof(SetGroupRequest))]
	[KnownType(typeof(GetGroupRequest))]
	[KnownType(typeof(ListGroupsRequest))]
	[KnownType(typeof(NavigateGroupResultsRequest))]
	[KnownType(typeof(AddGroupMembersRequest))]
	[KnownType(typeof(RemoveGroupMembersRequest))]
	[KnownType(typeof(ListGroupMembersRequest))]
	[KnownType(typeof(NavigateGroupMemberResultsRequest))]
	[KnownType(typeof(ListGroupReferencesRequest))]
	[KnownType(typeof(NavigateGroupReferenceResultsRequest))]
	[KnownType(typeof(GetGroupErrorsRequest))]
	[KnownType(typeof(GetGroupMembershipForPrincipalRequest))]
	[KnownType(typeof(GetConfigurationSettingsRequest))]
	[KnownType(typeof(GetUsageLocationsRequest))]
	[KnownType(typeof(GetRoleRequest))]
	[KnownType(typeof(GetRoleByNameRequest))]
	[KnownType(typeof(ListRolesForUserRequest))]
	[KnownType(typeof(ListRolesForUserByUpnRequest))]
	[KnownType(typeof(CheckAccessRequest))]
	[KnownType(typeof(AddRoleMembersRequest))]
	[KnownType(typeof(AddRoleMembersByRoleNameRequest))]
	[KnownType(typeof(RemoveRoleMembersRequest))]
	[KnownType(typeof(RemoveRoleMembersByRoleNameRequest))]
	[KnownType(typeof(ListRoleMembersRequest))]
	[KnownType(typeof(NavigateRoleMemberResultsRequest))]
	[KnownType(typeof(AddForeignGroupToRoleRequest))]
	[KnownType(typeof(RemoveForeignGroupFromRoleRequest))]
	[KnownType(typeof(AddRoleScopedMembersRequest))]
	[KnownType(typeof(RemoveRoleScopedMembersRequest))]
	[KnownType(typeof(ListRoleScopedMembersRequest))]
	[KnownType(typeof(NavigateRoleScopedMemberResultsRequest))]
	[KnownType(typeof(AddUserRequest))]
	[KnownType(typeof(AddUser2Request))]
	[KnownType(typeof(RemoveUserRequest))]
	[KnownType(typeof(RemoveUserByUpnRequest))]
	[KnownType(typeof(SetUserRequest))]
	[KnownType(typeof(ChangeUserPrincipalNameRequest))]
	[KnownType(typeof(ChangeUserPrincipalNameByUpnRequest))]
	[KnownType(typeof(ChangeUserPasswordRequest))]
	[KnownType(typeof(ResetUserPasswordRequest))]
	[KnownType(typeof(ResetUserPasswordByUpnRequest))]
	[KnownType(typeof(GetUserRequest))]
	[KnownType(typeof(GetUserByUpnRequest))]
	[KnownType(typeof(GetUserByUpnForStrongAuthenticationRequest))]
	[KnownType(typeof(ActivateUserRequest))]
	[KnownType(typeof(GetUserByLiveIdRequest))]
	[KnownType(typeof(ListUsersRequest))]
	[KnownType(typeof(ListUsersByStrongAuthenticationRequest))]
	[KnownType(typeof(ListUserReferencesRequest))]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[KnownType(typeof(CheckLicensesRequest))]
	[KnownType(typeof(GetUserViewByNameRequest))]
	[KnownType(typeof(GetUserErrorsRequest))]
	[KnownType(typeof(RetryUserProvisioningRequest))]
	[KnownType(typeof(ConvertFederatedUserToManagedRequest))]
	[KnownType(typeof(SetUserPreferencesRequest))]
	[KnownType(typeof(SetUserPhotoRequest))]
	[KnownType(typeof(GetUserPhotoRequest))]
	[KnownType(typeof(SetUserLicensePropertiesRequest))]
	[KnownType(typeof(RestoreUserRequest))]
	[KnownType(typeof(RestoreUserByUpnRequest))]
	[KnownType(typeof(LookupObjectIdByPrincipalNameRequest))]
	[KnownType(typeof(LookupObjectIdByEmailAddressRequest))]
	[KnownType(typeof(LookupObjectNameByIdRequest))]
	[KnownType(typeof(SetRightsManagementUserKeyRequest))]
	[KnownType(typeof(GetRightsManagementUserKeyRequest))]
	[KnownType(typeof(GetMembershipForUserByNetIdRequest))]
	[KnownType(typeof(ResetStrongAuthenticationMethodByUpnRequest))]
	[KnownType(typeof(CreateApplicationPasswordRequest))]
	[KnownType(typeof(LoginUserRequest))]
	[KnownType(typeof(CheckAccessForTenantRequest))]
	[KnownType(typeof(AddUserWithRoleRequest))]
	[KnownType(typeof(AddAdministrativeUnitRequest))]
	[KnownType(typeof(GetAdministrativeUnitRequest))]
	[KnownType(typeof(SetAdministrativeUnitRequest))]
	[KnownType(typeof(RemoveAdministrativeUnitRequest))]
	[KnownType(typeof(ListAdministrativeUnitsRequest))]
	[KnownType(typeof(NavigateAdministrativeUnitResultsRequest))]
	[KnownType(typeof(AddAdministrativeUnitMembersRequest))]
	[KnownType(typeof(RemoveAdministrativeUnitMembersRequest))]
	[KnownType(typeof(ListAdministrativeUnitMembersRequest))]
	[KnownType(typeof(NavigateAdministrativeUnitMemberResultsRequest))]
	[KnownType(typeof(GetApplicationInfoByAppIdRequest))]
	[KnownType(typeof(GetApplicationByAppIdRequest))]
	[KnownType(typeof(AddApplicationRequest))]
	[KnownType(typeof(UpdateApplicationRequest))]
	[KnownType(typeof(GetSubscriptionRequest))]
	[KnownType(typeof(ListAccountSkusRequest))]
	[KnownType(typeof(SetPartnerContractRequest))]
	[KnownType(typeof(SetPartnerInformationRequest))]
	[KnownType(typeof(SetCompanyStrongAuthenticationDetailsRequest))]
	[KnownType(typeof(SetCompanyStrongAuthenticationPolicyRequest))]
	[KnownType(typeof(SetCompanyContactInformationRequest))]
	[KnownType(typeof(SetCompanySecurityComplianceContactInformationRequest))]
	[KnownType(typeof(SetCompanyDirSyncEnabledRequest))]
	[KnownType(typeof(SetAccidentalDeletionThresholdRequest))]
	[KnownType(typeof(SetCompanyPasswordSyncEnabledRequest))]
	[KnownType(typeof(PromoteTenantRequest))]
	[KnownType(typeof(SetPartnerDapEnabledRequest))]
	[KnownType(typeof(SetCompanySettingsRequest))]
	[KnownType(typeof(ListPartnerContractsRequest))]
	[KnownType(typeof(NavigatePartnerContractsRequest))]
	[KnownType(typeof(AddPartnerRequest))]
	[KnownType(typeof(RemovePartnerRequest))]
	[KnownType(typeof(SetApplicationDataRequest))]
	[KnownType(typeof(GetApplicationDataRequest))]
	[KnownType(typeof(GetPasswordPolicyRequest))]
	[KnownType(typeof(SetPasswordPolicyRequest))]
	[KnownType(typeof(SetRightsManagementCompanyPropertiesRequest))]
	[KnownType(typeof(GetTenantsByAlternativeSecurityIdRequest))]
	[KnownType(typeof(SetTenantCustomizationDataRequest))]
	[KnownType(typeof(ListDirSyncProvisioningErrorsRequest))]
	[KnownType(typeof(NavigateDirSyncProvisioningErrorsRequest))]
	[KnownType(typeof(RemoveContactRequest))]
	[KnownType(typeof(GetContactRequest))]
	[KnownType(typeof(ListContactsRequest))]
	[KnownType(typeof(ListContactReferencesRequest))]
	[KnownType(typeof(NavigateContactReferenceResultsRequest))]
	[KnownType(typeof(NavigateContactResultsRequest))]
	[KnownType(typeof(GetContactErrorsRequest))]
	[KnownType(typeof(RetryContactProvisioningRequest))]
	[KnownType(typeof(AddDomainRequest))]
	[KnownType(typeof(VerifyDomainRequest))]
	[KnownType(typeof(VerifyDomain2Request))]
	[KnownType(typeof(VerifyEmailVerifiedDomainRequest))]
	[KnownType(typeof(RemoveDomainRequest))]
	[KnownType(typeof(SetDomainRequest))]
	[KnownType(typeof(SetDomainAuthenticationRequest))]
	[KnownType(typeof(GetDomainFederationSettingsRequest))]
	[KnownType(typeof(SetDomainFederationSettingsRequest))]
	[KnownType(typeof(GetDomainRequest))]
	[KnownType(typeof(ListDomainsRequest))]
	[KnownType(typeof(GetDomainCapabilityDnsRequest))]
	[KnownType(typeof(GetDomainVerificationDnsRequest))]
	[KnownType(typeof(VerifyDomainCapabilityRequest))]
	[KnownType(typeof(AddVerifiedDomainRequest))]
	[KnownType(typeof(UpdateDomainPropertiesRequest))]
	[KnownType(typeof(RemoveGroupLicensesRequest))]
	internal class Request : IExtensibleDataObject
	{
		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06002D93 RID: 11667 RVA: 0x001F45C0 File Offset: 0x001F27C0
		// (set) Token: 0x06002D94 RID: 11668 RVA: 0x001F45C8 File Offset: 0x001F27C8
		public ExtensionDataObject ExtensionData
		{
			get
			{
				return this.extensionDataField;
			}
			set
			{
				this.extensionDataField = value;
			}
		}

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06002D95 RID: 11669 RVA: 0x001F45D1 File Offset: 0x001F27D1
		// (set) Token: 0x06002D96 RID: 11670 RVA: 0x001F45D9 File Offset: 0x001F27D9
		[DataMember]
		public Version BecVersion
		{
			get
			{
				return this.BecVersionField;
			}
			set
			{
				this.BecVersionField = value;
			}
		}

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06002D97 RID: 11671 RVA: 0x001F45E2 File Offset: 0x001F27E2
		// (set) Token: 0x06002D98 RID: 11672 RVA: 0x001F45EA File Offset: 0x001F27EA
		[DataMember]
		public Guid? TenantId
		{
			get
			{
				return this.TenantIdField;
			}
			set
			{
				this.TenantIdField = value;
			}
		}

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06002D99 RID: 11673 RVA: 0x001F45F3 File Offset: 0x001F27F3
		// (set) Token: 0x06002D9A RID: 11674 RVA: 0x001F45FB File Offset: 0x001F27FB
		[DataMember]
		public string VerifiedDomain
		{
			get
			{
				return this.VerifiedDomainField;
			}
			set
			{
				this.VerifiedDomainField = value;
			}
		}

		// Token: 0x040020E4 RID: 8420
		private ExtensionDataObject extensionDataField;

		// Token: 0x040020E5 RID: 8421
		private Version BecVersionField;

		// Token: 0x040020E6 RID: 8422
		private Guid? TenantIdField;

		// Token: 0x040020E7 RID: 8423
		private string VerifiedDomainField;
	}
}
