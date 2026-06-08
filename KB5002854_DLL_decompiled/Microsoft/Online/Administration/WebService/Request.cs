using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "Request", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[KnownType(typeof(ActivateUserRequest))]
[KnownType(typeof(AddAdministrativeUnitMembersRequest))]
[KnownType(typeof(AddAdministrativeUnitRequest))]
[KnownType(typeof(AddApplicationRequest))]
[KnownType(typeof(AddDomainRequest))]
[KnownType(typeof(AddForeignGroupToRoleRequest))]
[KnownType(typeof(AddGroupMembersRequest))]
[KnownType(typeof(AddGroupRequest))]
[KnownType(typeof(AddOrUpdateKeyGroupRequest))]
[KnownType(typeof(AddPartnerRequest))]
[KnownType(typeof(AddRoleMembersByRoleNameRequest))]
[KnownType(typeof(AddRoleMembersRequest))]
[KnownType(typeof(AddRoleScopedMembersRequest))]
[KnownType(typeof(AddServicePrincipalCredentialsByAppPrincipalIdRequest))]
[KnownType(typeof(AddServicePrincipalCredentialsBySpnRequest))]
[KnownType(typeof(AddServicePrincipalCredentialsRequest))]
[KnownType(typeof(AddServicePrincipalFromTemplateRequest))]
[KnownType(typeof(AddServicePrincipalRequest))]
[KnownType(typeof(AddUser2Request))]
[KnownType(typeof(AddUserRequest))]
[KnownType(typeof(AddUserViewRequest))]
[KnownType(typeof(AddUserWithRoleRequest))]
[KnownType(typeof(AddVerifiedDomainRequest))]
[KnownType(typeof(AddWellKnownGroupRequest))]
[KnownType(typeof(ChangeUserPasswordRequest))]
[KnownType(typeof(ChangeUserPrincipalNameByUpnRequest))]
[KnownType(typeof(ChangeUserPrincipalNameRequest))]
[KnownType(typeof(CheckAccessForTenantRequest))]
[KnownType(typeof(CheckAccessRequest))]
[KnownType(typeof(CheckLicensesRequest))]
[KnownType(typeof(ConvertFederatedUserToManagedRequest))]
[KnownType(typeof(CreateApplicationPasswordRequest))]
[KnownType(typeof(CreateDelegationEntryRequest))]
[KnownType(typeof(DeleteApplicationPasswordRequest))]
[KnownType(typeof(DeleteDelegationEntryRequest))]
[KnownType(typeof(GetAdministrativeUnitRequest))]
[KnownType(typeof(GetApplicationByAppIdRequest))]
[KnownType(typeof(GetApplicationDataRequest))]
[KnownType(typeof(GetApplicationInfoByAppIdRequest))]
[KnownType(typeof(GetConfigurationSettingsRequest))]
[KnownType(typeof(GetContactErrorsRequest))]
[KnownType(typeof(GetContactRequest))]
[KnownType(typeof(GetDomainCapabilityDnsRequest))]
[KnownType(typeof(GetDomainFederationSettingsRequest))]
[KnownType(typeof(GetDomainRequest))]
[KnownType(typeof(GetDomainVerificationDnsRequest))]
[KnownType(typeof(GetGroupErrorsRequest))]
[KnownType(typeof(GetGroupMembershipForPrincipalRequest))]
[KnownType(typeof(GetGroupMembershipForUserByNetIdRequest))]
[KnownType(typeof(GetGroupRequest))]
[KnownType(typeof(GetKeyGroupRequest))]
[KnownType(typeof(GetMembershipForUserByNetIdRequest))]
[KnownType(typeof(GetPasswordPolicyRequest))]
[KnownType(typeof(GetRightsManagementUserKeyRequest))]
[KnownType(typeof(GetRoleByNameRequest))]
[KnownType(typeof(GetRoleRequest))]
[KnownType(typeof(GetServicePrincipalByAppPrincipalIdRequest))]
[KnownType(typeof(GetServicePrincipalBySpnRequest))]
[KnownType(typeof(GetServicePrincipalRequest))]
[KnownType(typeof(GetSubscriptionRequest))]
[KnownType(typeof(GetTenantsByAlternativeSecurityIdRequest))]
[KnownType(typeof(GetUsageLocationsRequest))]
[KnownType(typeof(GetUserByLiveIdRequest))]
[KnownType(typeof(GetUserByUpnForStrongAuthenticationRequest))]
[KnownType(typeof(GetUserByUpnRequest))]
[KnownType(typeof(GetUserErrorsRequest))]
[KnownType(typeof(GetUserLicensesByUpnRequest))]
[KnownType(typeof(GetUserLicensesRequest))]
[KnownType(typeof(GetUserPhotoRequest))]
[KnownType(typeof(GetUserRequest))]
[KnownType(typeof(GetUserViewByNameRequest))]
[KnownType(typeof(GetUserViewRequest))]
[KnownType(typeof(GetWellKnownGroupMembershipForUserByUpnRequest))]
[KnownType(typeof(ListAccountSkusRequest))]
[KnownType(typeof(ListAdministrativeUnitMembersRequest))]
[KnownType(typeof(ListAdministrativeUnitsRequest))]
[KnownType(typeof(ListContactReferencesRequest))]
[KnownType(typeof(ListContactsRequest))]
[KnownType(typeof(ListDirSyncProvisioningErrorsRequest))]
[KnownType(typeof(ListDomainsRequest))]
[KnownType(typeof(ListGroupMembersRequest))]
[KnownType(typeof(ListGroupReferencesRequest))]
[KnownType(typeof(ListGroupsRequest))]
[KnownType(typeof(ListPartnerContractsRequest))]
[KnownType(typeof(ListRoleMembersRequest))]
[KnownType(typeof(ListRoleScopedMembersRequest))]
[KnownType(typeof(ListRolesForUserByUpnRequest))]
[KnownType(typeof(ListRolesForUserRequest))]
[KnownType(typeof(ListServicePrincipalCredentialsByAppPrincipalIdRequest))]
[KnownType(typeof(ListServicePrincipalCredentialsBySpnRequest))]
[KnownType(typeof(ListServicePrincipalCredentialsRequest))]
[KnownType(typeof(ListServicePrincipalsRequest))]
[KnownType(typeof(ListUserReferencesRequest))]
[KnownType(typeof(ListUsersByStrongAuthenticationRequest))]
[KnownType(typeof(ListUsersRequest))]
[KnownType(typeof(LoginUserRequest))]
[KnownType(typeof(LookupObjectIdByEmailAddressRequest))]
[KnownType(typeof(LookupObjectIdByPrincipalNameRequest))]
[KnownType(typeof(LookupObjectNameByIdRequest))]
[KnownType(typeof(NavigateAdministrativeUnitMemberResultsRequest))]
[KnownType(typeof(NavigateAdministrativeUnitResultsRequest))]
[KnownType(typeof(NavigateContactReferenceResultsRequest))]
[KnownType(typeof(NavigateContactResultsRequest))]
[KnownType(typeof(NavigateDirSyncProvisioningErrorsRequest))]
[KnownType(typeof(NavigateGroupMemberResultsRequest))]
[KnownType(typeof(NavigateGroupReferenceResultsRequest))]
[KnownType(typeof(NavigateGroupResultsRequest))]
[KnownType(typeof(NavigatePartnerContractsRequest))]
[KnownType(typeof(NavigateRoleMemberResultsRequest))]
[KnownType(typeof(NavigateRoleScopedMemberResultsRequest))]
[KnownType(typeof(NavigateServicePrincipalResultsRequest))]
[KnownType(typeof(NavigateUserReferenceResultsRequest))]
[KnownType(typeof(NavigateUserResultsRequest))]
[KnownType(typeof(PromoteTenantRequest))]
[KnownType(typeof(ReadApplicationPasswordsRequest))]
[KnownType(typeof(RemoveAdministrativeUnitMembersRequest))]
[KnownType(typeof(RemoveAdministrativeUnitRequest))]
[KnownType(typeof(RemoveContactRequest))]
[KnownType(typeof(RemoveDomainRequest))]
[KnownType(typeof(RemoveFirstPartyServicePrincipalRequest))]
[KnownType(typeof(RemoveForeignGroupFromRoleRequest))]
[KnownType(typeof(RemoveGroupLicensesRequest))]
[KnownType(typeof(RemoveGroupMembersRequest))]
[KnownType(typeof(RemoveGroupRequest))]
[KnownType(typeof(RemoveKeyGroupRequest))]
[KnownType(typeof(RemoveKeysRequest))]
[KnownType(typeof(RemovePartnerRequest))]
[KnownType(typeof(RemoveRoleMembersByRoleNameRequest))]
[KnownType(typeof(RemoveRoleMembersRequest))]
[KnownType(typeof(RemoveRoleScopedMembersRequest))]
[KnownType(typeof(RemoveServicePrincipalByAppPrincipalIdRequest))]
[KnownType(typeof(RemoveServicePrincipalBySpnRequest))]
[KnownType(typeof(RemoveServicePrincipalCredentialsByAppPrincipalIdRequest))]
[KnownType(typeof(RemoveServicePrincipalCredentialsBySpnRequest))]
[KnownType(typeof(RemoveServicePrincipalCredentialsRequest))]
[KnownType(typeof(RemoveServicePrincipalRequest))]
[KnownType(typeof(RemoveUserByUpnRequest))]
[KnownType(typeof(RemoveUserRequest))]
[KnownType(typeof(RemoveUserViewByNameRequest))]
[KnownType(typeof(RemoveUserViewRequest))]
[KnownType(typeof(ResetStrongAuthenticationMethodByUpnRequest))]
[KnownType(typeof(ResetUserPasswordByUpnRequest))]
[KnownType(typeof(ResetUserPasswordRequest))]
[KnownType(typeof(RestoreUserByUpnRequest))]
[KnownType(typeof(RestoreUserRequest))]
[KnownType(typeof(RetryContactProvisioningRequest))]
[KnownType(typeof(RetryGroupProvisioningRequest))]
[KnownType(typeof(RetryUserProvisioningRequest))]
[KnownType(typeof(SetAccidentalDeletionThresholdRequest))]
[KnownType(typeof(SetAdministrativeUnitRequest))]
[KnownType(typeof(SetApplicationDataRequest))]
[KnownType(typeof(SetCompanyContactInformationRequest))]
[KnownType(typeof(SetCompanyDirSyncEnabledRequest))]
[KnownType(typeof(SetCompanyPasswordSyncEnabledRequest))]
[KnownType(typeof(SetCompanySecurityComplianceContactInformationRequest))]
[KnownType(typeof(SetCompanySettingsRequest))]
[KnownType(typeof(SetCompanyStrongAuthenticationDetailsRequest))]
[KnownType(typeof(SetCompanyStrongAuthenticationPolicyRequest))]
[KnownType(typeof(SetDomainAuthenticationRequest))]
[KnownType(typeof(SetDomainFederationSettingsRequest))]
[KnownType(typeof(SetDomainRequest))]
[KnownType(typeof(SetGroupLicensesRequest))]
[KnownType(typeof(SetGroupRequest))]
[KnownType(typeof(SetO365ShellUserCustomizationRequest))]
[KnownType(typeof(SetPartnerContractRequest))]
[KnownType(typeof(SetPartnerDapEnabledRequest))]
[KnownType(typeof(SetPartnerInformationRequest))]
[KnownType(typeof(SetPasswordPolicyRequest))]
[KnownType(typeof(SetRightsManagementCompanyPropertiesRequest))]
[KnownType(typeof(SetRightsManagementUserKeyRequest))]
[KnownType(typeof(SetServicePrincipalRequest))]
[KnownType(typeof(SetTenantCustomizationDataRequest))]
[KnownType(typeof(SetUserLicensePropertiesRequest))]
[KnownType(typeof(SetUserLicensesByUpnRequest))]
[KnownType(typeof(SetUserLicensesRequest))]
[KnownType(typeof(SetUserPhotoRequest))]
[KnownType(typeof(SetUserPreferencesRequest))]
[KnownType(typeof(SetUserRequest))]
[KnownType(typeof(SetUserStrongAuthenticationProofTimeRequest))]
[KnownType(typeof(SetUserStrongAuthenticationRememberDevicesNotIssuedBeforeRequest))]
[KnownType(typeof(SetUserViewRequest))]
[KnownType(typeof(UpdateApplicationRequest))]
[KnownType(typeof(UpdateDelegationEntryRequest))]
[KnownType(typeof(UpdateDomainPropertiesRequest))]
[KnownType(typeof(UpdateUserCredentialsRequest))]
[KnownType(typeof(VerifyDomain2Request))]
[KnownType(typeof(VerifyDomainCapabilityRequest))]
[KnownType(typeof(VerifyDomainRequest))]
[KnownType(typeof(VerifyEmailVerifiedDomainRequest))]
internal class Request : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private Version BecVersionField;

	private Guid? TenantIdField;

	private string VerifiedDomainField;

	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
		}
	}

	[DataMember]
	public Version BecVersion
	{
		get
		{
			return BecVersionField;
		}
		set
		{
			BecVersionField = value;
		}
	}

	[DataMember]
	public Guid? TenantId
	{
		get
		{
			return TenantIdField;
		}
		set
		{
			TenantIdField = value;
		}
	}

	[DataMember]
	public string VerifiedDomain
	{
		get
		{
			return VerifiedDomainField;
		}
		set
		{
			VerifiedDomainField = value;
		}
	}
}
