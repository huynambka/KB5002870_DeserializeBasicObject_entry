using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004FE RID: 1278
	[KnownType(typeof(UserViewNotFoundException))]
	[KnownType(typeof(DomainLiveNamespaceUnmanagedException))]
	[KnownType(typeof(DomainLiveNamespaceAuthenticationException))]
	[KnownType(typeof(DomainVerificationMissingDnsRecordException))]
	[KnownType(typeof(InvalidPasswordContainMemberNameException))]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "MsolAdministrationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[KnownType(typeof(InternalServiceException))]
	[KnownType(typeof(IdentityInternalServiceException))]
	[KnownType(typeof(DirectoryInternalServiceException))]
	[KnownType(typeof(InvalidPasswordWeakException))]
	[KnownType(typeof(ObjectNotFoundException))]
	[KnownType(typeof(InvalidContextException))]
	[KnownType(typeof(UserNotFoundException))]
	[KnownType(typeof(CompanyNotFoundException))]
	[KnownType(typeof(ServicePrincipalNotFoundException))]
	[KnownType(typeof(KeyNotFoundException))]
	[KnownType(typeof(ResourceServicePrincipalNotFoundException))]
	[KnownType(typeof(ClientServicePrincipalNotFoundException))]
	[KnownType(typeof(DelegationEntryNotFoundException))]
	[KnownType(typeof(KeyGroupNotFoundException))]
	[KnownType(typeof(GroupNotFoundException))]
	[KnownType(typeof(GroupMemberNotFoundException))]
	[KnownType(typeof(PrincipalNotFoundException))]
	[KnownType(typeof(RoleNotFoundException))]
	[KnownType(typeof(RoleMemberNotFoundException))]
	[KnownType(typeof(AdministrativeUnitNotFoundException))]
	[KnownType(typeof(AdministrativeUnitMemberNotFoundException))]
	[KnownType(typeof(SubscriptionNotFoundException))]
	[KnownType(typeof(ContractNotFoundException))]
	[KnownType(typeof(DomainNotFoundException))]
	[KnownType(typeof(PartnerNotFoundException))]
	[KnownType(typeof(ContactNotFoundException))]
	[KnownType(typeof(ObjectAlreadyExistsException))]
	[KnownType(typeof(DelegationEntryAlreadyExistsException))]
	[KnownType(typeof(GroupAlreadyExistsException))]
	[KnownType(typeof(MemberAlreadyExistsException))]
	[KnownType(typeof(UserAlreadyExistsException))]
	[KnownType(typeof(DomainAlreadyExistsException))]
	[KnownType(typeof(DomainAlreadyExistsInOldSystemException))]
	[KnownType(typeof(DomainNameConflictException))]
	[KnownType(typeof(UserViewReadOnlyException))]
	[KnownType(typeof(ConcurrencyException))]
	[KnownType(typeof(PageNotAvailableException))]
	[KnownType(typeof(InvalidListContextException))]
	[KnownType(typeof(RemoveSelfFromRoleException))]
	[KnownType(typeof(RemoveFromRoleNotAllowedException))]
	[KnownType(typeof(UserRemoveSelfException))]
	[KnownType(typeof(RemoveDirSyncObjectNotAllowedException))]
	[KnownType(typeof(UserConflictAuthenticationException))]
	[KnownType(typeof(RestoreUserLicenseErrorException))]
	[KnownType(typeof(RestoreUserErrorException))]
	[KnownType(typeof(RestoreUserNotAllowedException))]
	[KnownType(typeof(DirSyncStatusChangeNotAllowedException))]
	[KnownType(typeof(DeletionPreventionConfigurationException))]
	[KnownType(typeof(PasswordSyncStatusChangeNotAllowedException))]
	[KnownType(typeof(CompanyTypeNotSupportedException))]
	[KnownType(typeof(CannotDemotePartnerWithActivePartnershipsException))]
	[KnownType(typeof(PartnerNotDapEnabledException))]
	[KnownType(typeof(ContractAlreadyExistsException))]
	[KnownType(typeof(DomainDataOperationException))]
	[KnownType(typeof(DomainNotRootException))]
	[KnownType(typeof(DomainOperationNotAllowedException))]
	[KnownType(typeof(DomainLiveNamespaceExistsException))]
	[KnownType(typeof(DomainNameForbiddenWordException))]
	[KnownType(typeof(DomainCapabilitySetException))]
	[KnownType(typeof(DomainUnexpectedAuthenticationException))]
	[KnownType(typeof(NonWhitelistedServicePlanException))]
	[KnownType(typeof(DomainPendingDeletionException))]
	[KnownType(typeof(DomainVerificationMissingCnameException))]
	[KnownType(typeof(DomainVerificationWrongCnameTargetException))]
	[DebuggerStepThrough]
	[KnownType(typeof(DataOperationException))]
	[KnownType(typeof(DomainLiveNamespaceUriConflictException))]
	[KnownType(typeof(DomainTakeoverNotScheduledException))]
	[KnownType(typeof(DomainNotEmailVerifiedException))]
	[KnownType(typeof(DefaultDomainDeletionException))]
	[KnownType(typeof(InitialDomainDeletionException))]
	[KnownType(typeof(DomainHasChildDomainException))]
	[KnownType(typeof(DomainNotEmptyException))]
	[KnownType(typeof(DomainCapabilityUnsetException))]
	[KnownType(typeof(DomainUsedInApplicationException))]
	[KnownType(typeof(SetUnverifiedDomainAsDefaultException))]
	[KnownType(typeof(DefaultDomainUnsetException))]
	[KnownType(typeof(DefaultDomainInvalidAuthenticationException))]
	[KnownType(typeof(InitialDomainUpdateException))]
	[KnownType(typeof(DomainCapabilityUnavailableException))]
	[KnownType(typeof(DomainOverlappingOperationException))]
	[KnownType(typeof(ServiceNotProvisionedException))]
	[KnownType(typeof(InvalidHeaderException))]
	[KnownType(typeof(BindingRedirectionException))]
	[KnownType(typeof(ThrottlingException))]
	[KnownType(typeof(TransientServiceErrorException))]
	[KnownType(typeof(AccessDeniedException))]
	[KnownType(typeof(ServiceUnavailableException))]
	[KnownType(typeof(UserAccountDisabledException))]
	[KnownType(typeof(InvalidParameterException))]
	[KnownType(typeof(InvalidLicenseConfigurationException))]
	[KnownType(typeof(InvalidUserLicenseException))]
	[KnownType(typeof(InvalidSubscriptionStatusException))]
	[KnownType(typeof(LicenseQuotaExceededException))]
	[KnownType(typeof(InvalidUserLicenseOptionException))]
	[KnownType(typeof(InvalidServicePlanException))]
	[KnownType(typeof(RightsManagementVersionOutOfDateException))]
	[KnownType(typeof(TenantNotPartnerTypeException))]
	[KnownType(typeof(ServiceIsNotOfferedException))]
	[KnownType(typeof(TenantNotTakeoverTargetException))]
	[KnownType(typeof(RequiredPropertyNotSetException))]
	[KnownType(typeof(QuotaExceededException))]
	[KnownType(typeof(MailEnabledGroupsNotSupportedException))]
	[KnownType(typeof(GroupDeletionNotAllowedException))]
	[KnownType(typeof(GroupUpdateNotAllowedException))]
	[KnownType(typeof(RoleUsabilityViolationException))]
	[KnownType(typeof(OperationNotAllowedException))]
	[KnownType(typeof(IdentityTransientErrorException))]
	[KnownType(typeof(IdentityUserInRecycleStateException))]
	[KnownType(typeof(UserAuthenticationUnchangedException))]
	[KnownType(typeof(MailOnlyGroupsNotSupportedException))]
	[KnownType(typeof(PropertyValidationException))]
	[KnownType(typeof(StringLengthValidationException))]
	[KnownType(typeof(ItemCountValidationException))]
	[KnownType(typeof(TooManyApplicationPasswordsException))]
	[KnownType(typeof(TooManyUserViewsException))]
	[KnownType(typeof(TooManySearchResultsException))]
	[KnownType(typeof(TooManyVerifiedDomainException))]
	[KnownType(typeof(TooManyMappedTenantsException))]
	[KnownType(typeof(TooManyUnverifiedDomainException))]
	[KnownType(typeof(PropertyNotSettableException))]
	[KnownType(typeof(UniquenessValidationException))]
	[KnownType(typeof(ServicePrincipalCredentialNotSettableException))]
	[KnownType(typeof(PropertyDomainValidationException))]
	[KnownType(typeof(StringSyntaxValidationException))]
	[KnownType(typeof(InvalidPasswordException))]
	[KnownType(typeof(IncorrectPasswordException))]
	internal class MsolAdministrationException : IExtensibleDataObject
	{
		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x060032C4 RID: 12996 RVA: 0x001F713F File Offset: 0x001F533F
		// (set) Token: 0x060032C5 RID: 12997 RVA: 0x001F7147 File Offset: 0x001F5347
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

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x060032C6 RID: 12998 RVA: 0x001F7150 File Offset: 0x001F5350
		// (set) Token: 0x060032C7 RID: 12999 RVA: 0x001F7158 File Offset: 0x001F5358
		[DataMember]
		public string HelpLink
		{
			get
			{
				return this.HelpLinkField;
			}
			set
			{
				this.HelpLinkField = value;
			}
		}

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x060032C8 RID: 13000 RVA: 0x001F7161 File Offset: 0x001F5361
		// (set) Token: 0x060032C9 RID: 13001 RVA: 0x001F7169 File Offset: 0x001F5369
		[DataMember]
		public string Message
		{
			get
			{
				return this.MessageField;
			}
			set
			{
				this.MessageField = value;
			}
		}

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x060032CA RID: 13002 RVA: 0x001F7172 File Offset: 0x001F5372
		// (set) Token: 0x060032CB RID: 13003 RVA: 0x001F717A File Offset: 0x001F537A
		[DataMember]
		public Guid? OperationId
		{
			get
			{
				return this.OperationIdField;
			}
			set
			{
				this.OperationIdField = value;
			}
		}

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x060032CC RID: 13004 RVA: 0x001F7183 File Offset: 0x001F5383
		// (set) Token: 0x060032CD RID: 13005 RVA: 0x001F718B File Offset: 0x001F538B
		[DataMember]
		public string Source
		{
			get
			{
				return this.SourceField;
			}
			set
			{
				this.SourceField = value;
			}
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x060032CE RID: 13006 RVA: 0x001F7194 File Offset: 0x001F5394
		// (set) Token: 0x060032CF RID: 13007 RVA: 0x001F719C File Offset: 0x001F539C
		[DataMember]
		public string StackTrace
		{
			get
			{
				return this.StackTraceField;
			}
			set
			{
				this.StackTraceField = value;
			}
		}

		// Token: 0x040022DB RID: 8923
		private ExtensionDataObject extensionDataField;

		// Token: 0x040022DC RID: 8924
		private string HelpLinkField;

		// Token: 0x040022DD RID: 8925
		private string MessageField;

		// Token: 0x040022DE RID: 8926
		private Guid? OperationIdField;

		// Token: 0x040022DF RID: 8927
		private string SourceField;

		// Token: 0x040022E0 RID: 8928
		private string StackTraceField;
	}
}
