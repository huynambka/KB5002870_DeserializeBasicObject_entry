using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "MsolAdministrationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[KnownType(typeof(AccessDeniedException))]
[KnownType(typeof(AdministrativeUnitMemberNotFoundException))]
[KnownType(typeof(AdministrativeUnitNotFoundException))]
[KnownType(typeof(BindingRedirectionException))]
[KnownType(typeof(CannotDemotePartnerWithActivePartnershipsException))]
[KnownType(typeof(ClientServicePrincipalNotFoundException))]
[KnownType(typeof(CompanyNotFoundException))]
[KnownType(typeof(CompanyTypeNotSupportedException))]
[KnownType(typeof(ConcurrencyException))]
[KnownType(typeof(ContactNotFoundException))]
[KnownType(typeof(ContractAlreadyExistsException))]
[KnownType(typeof(ContractNotFoundException))]
[KnownType(typeof(DataOperationException))]
[KnownType(typeof(DefaultDomainDeletionException))]
[KnownType(typeof(DefaultDomainInvalidAuthenticationException))]
[KnownType(typeof(DefaultDomainUnsetException))]
[KnownType(typeof(DelegationEntryAlreadyExistsException))]
[KnownType(typeof(DelegationEntryNotFoundException))]
[KnownType(typeof(DeletionPreventionConfigurationException))]
[KnownType(typeof(DirSyncStatusChangeNotAllowedException))]
[KnownType(typeof(DirectoryInternalServiceException))]
[KnownType(typeof(DomainAlreadyExistsException))]
[KnownType(typeof(DomainAlreadyExistsInOldSystemException))]
[KnownType(typeof(DomainCapabilitySetException))]
[KnownType(typeof(DomainCapabilityUnavailableException))]
[KnownType(typeof(DomainCapabilityUnsetException))]
[KnownType(typeof(DomainDataOperationException))]
[KnownType(typeof(DomainHasChildDomainException))]
[KnownType(typeof(DomainLiveNamespaceAuthenticationException))]
[KnownType(typeof(DomainLiveNamespaceExistsException))]
[KnownType(typeof(DomainLiveNamespaceUnmanagedException))]
[KnownType(typeof(DomainLiveNamespaceUriConflictException))]
[KnownType(typeof(DomainNameConflictException))]
[KnownType(typeof(DomainNameForbiddenWordException))]
[KnownType(typeof(DomainNotEmailVerifiedException))]
[KnownType(typeof(DomainNotEmptyException))]
[KnownType(typeof(DomainNotFoundException))]
[KnownType(typeof(DomainNotRootException))]
[KnownType(typeof(DomainOperationNotAllowedException))]
[KnownType(typeof(DomainOverlappingOperationException))]
[KnownType(typeof(DomainPendingDeletionException))]
[KnownType(typeof(DomainTakeoverNotScheduledException))]
[KnownType(typeof(DomainUnexpectedAuthenticationException))]
[KnownType(typeof(DomainUsedInApplicationException))]
[KnownType(typeof(DomainVerificationMissingCnameException))]
[KnownType(typeof(DomainVerificationMissingDnsRecordException))]
[KnownType(typeof(DomainVerificationWrongCnameTargetException))]
[KnownType(typeof(GroupAlreadyExistsException))]
[KnownType(typeof(GroupDeletionNotAllowedException))]
[KnownType(typeof(GroupMemberNotFoundException))]
[KnownType(typeof(GroupNotFoundException))]
[KnownType(typeof(GroupUpdateNotAllowedException))]
[KnownType(typeof(IdentityInternalServiceException))]
[KnownType(typeof(IdentityTransientErrorException))]
[KnownType(typeof(IdentityUserInRecycleStateException))]
[KnownType(typeof(IncorrectPasswordException))]
[KnownType(typeof(InitialDomainDeletionException))]
[KnownType(typeof(InitialDomainUpdateException))]
[KnownType(typeof(InternalServiceException))]
[KnownType(typeof(InvalidContextException))]
[KnownType(typeof(InvalidHeaderException))]
[KnownType(typeof(InvalidLicenseConfigurationException))]
[KnownType(typeof(InvalidListContextException))]
[KnownType(typeof(InvalidParameterException))]
[KnownType(typeof(InvalidPasswordContainMemberNameException))]
[KnownType(typeof(InvalidPasswordException))]
[KnownType(typeof(InvalidPasswordWeakException))]
[KnownType(typeof(InvalidServicePlanException))]
[KnownType(typeof(InvalidSubscriptionStatusException))]
[KnownType(typeof(InvalidUserLicenseException))]
[KnownType(typeof(InvalidUserLicenseOptionException))]
[KnownType(typeof(ItemCountValidationException))]
[KnownType(typeof(KeyGroupNotFoundException))]
[KnownType(typeof(KeyNotFoundException))]
[KnownType(typeof(LicenseQuotaExceededException))]
[KnownType(typeof(MailEnabledGroupsNotSupportedException))]
[KnownType(typeof(MailOnlyGroupsNotSupportedException))]
[KnownType(typeof(MemberAlreadyExistsException))]
[KnownType(typeof(NonWhitelistedServicePlanException))]
[KnownType(typeof(ObjectAlreadyExistsException))]
[KnownType(typeof(ObjectNotFoundException))]
[KnownType(typeof(OperationNotAllowedException))]
[KnownType(typeof(PageNotAvailableException))]
[KnownType(typeof(PartnerNotDapEnabledException))]
[KnownType(typeof(PartnerNotFoundException))]
[KnownType(typeof(PasswordSyncStatusChangeNotAllowedException))]
[KnownType(typeof(PrincipalNotFoundException))]
[KnownType(typeof(PropertyDomainValidationException))]
[KnownType(typeof(PropertyNotSettableException))]
[KnownType(typeof(PropertyValidationException))]
[KnownType(typeof(QuotaExceededException))]
[KnownType(typeof(RemoveDirSyncObjectNotAllowedException))]
[KnownType(typeof(RemoveFromRoleNotAllowedException))]
[KnownType(typeof(RemoveSelfFromRoleException))]
[KnownType(typeof(RequiredPropertyNotSetException))]
[KnownType(typeof(ResourceServicePrincipalNotFoundException))]
[KnownType(typeof(RestoreUserErrorException))]
[KnownType(typeof(RestoreUserLicenseErrorException))]
[KnownType(typeof(RestoreUserNotAllowedException))]
[KnownType(typeof(RightsManagementVersionOutOfDateException))]
[KnownType(typeof(RoleMemberNotFoundException))]
[KnownType(typeof(RoleNotFoundException))]
[KnownType(typeof(RoleUsabilityViolationException))]
[KnownType(typeof(ServiceIsNotOfferedException))]
[KnownType(typeof(ServiceNotProvisionedException))]
[KnownType(typeof(ServicePrincipalCredentialNotSettableException))]
[KnownType(typeof(ServicePrincipalNotFoundException))]
[KnownType(typeof(ServiceUnavailableException))]
[KnownType(typeof(SetUnverifiedDomainAsDefaultException))]
[KnownType(typeof(StringLengthValidationException))]
[KnownType(typeof(StringSyntaxValidationException))]
[KnownType(typeof(SubscriptionNotFoundException))]
[KnownType(typeof(TenantNotPartnerTypeException))]
[KnownType(typeof(TenantNotTakeoverTargetException))]
[KnownType(typeof(ThrottlingException))]
[KnownType(typeof(TooManyApplicationPasswordsException))]
[KnownType(typeof(TooManyMappedTenantsException))]
[KnownType(typeof(TooManySearchResultsException))]
[KnownType(typeof(TooManyUnverifiedDomainException))]
[KnownType(typeof(TooManyUserViewsException))]
[KnownType(typeof(TooManyVerifiedDomainException))]
[KnownType(typeof(TransientServiceErrorException))]
[KnownType(typeof(UniquenessValidationException))]
[KnownType(typeof(UserAccountDisabledException))]
[KnownType(typeof(UserAlreadyExistsException))]
[KnownType(typeof(UserAuthenticationUnchangedException))]
[KnownType(typeof(UserConflictAuthenticationException))]
[KnownType(typeof(UserNotFoundException))]
[KnownType(typeof(UserRemoveSelfException))]
[KnownType(typeof(UserViewNotFoundException))]
[KnownType(typeof(UserViewReadOnlyException))]
internal class MsolAdministrationException : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string HelpLinkField;

	private string MessageField;

	private Guid? OperationIdField;

	private string SourceField;

	private string StackTraceField;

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
	public string HelpLink
	{
		get
		{
			return HelpLinkField;
		}
		set
		{
			HelpLinkField = value;
		}
	}

	[DataMember]
	public string Message
	{
		get
		{
			return MessageField;
		}
		set
		{
			MessageField = value;
		}
	}

	[DataMember]
	public Guid? OperationId
	{
		get
		{
			return OperationIdField;
		}
		set
		{
			OperationIdField = value;
		}
	}

	[DataMember]
	public string Source
	{
		get
		{
			return SourceField;
		}
		set
		{
			SourceField = value;
		}
	}

	[DataMember]
	public string StackTrace
	{
		get
		{
			return StackTraceField;
		}
		set
		{
			StackTraceField = value;
		}
	}
}
