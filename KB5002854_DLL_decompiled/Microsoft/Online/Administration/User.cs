using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.Online.Administration;

[DataContract(Name = "User", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[KnownType(typeof(UserExtended))]
internal class User : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private string[] AlternateEmailAddressesField;

	private string[] AlternateMobilePhonesField;

	private AlternativeSecurityId[] AlternativeSecurityIdsField;

	private bool? BlockCredentialField;

	private string CityField;

	private int? CloudExchangeRecipientDisplayTypeField;

	private string CountryField;

	private string DepartmentField;

	private DirSyncProvisioningError[] DirSyncProvisioningErrorsField;

	private string DisplayNameField;

	private ValidationError[] ErrorsField;

	private string FaxField;

	private string FirstNameField;

	private string ImmutableIdField;

	private IndirectLicenseError[] IndirectLicenseErrorsField;

	private bool? IsBlackberryUserField;

	private bool? IsLicensedField;

	private DateTime? LastDirSyncTimeField;

	private string LastNameField;

	private DateTime? LastPasswordChangeTimestampField;

	private bool? LicenseReconciliationNeededField;

	private UserLicense[] LicensesField;

	private string LiveIdField;

	private long? MSExchRecipientTypeDetailsField;

	private string MobilePhoneField;

	private Guid? ObjectIdField;

	private string OfficeField;

	private ProvisioningStatus OverallProvisioningStatusField;

	private bool? PasswordNeverExpiresField;

	private bool? PasswordResetNotRequiredDuringActivateField;

	private string PhoneNumberField;

	private XmlElement PortalSettingsField;

	private string PostalCodeField;

	private string PreferredLanguageField;

	private string[] ProxyAddressesField;

	private O365UserReleaseTrack? ReleaseTrackField;

	private ServiceInformation[] ServiceInformationField;

	private string SignInNameField;

	private DateTime? SoftDeletionTimestampField;

	private string StateField;

	private string StreetAddressField;

	private StrongAuthenticationMethod[] StrongAuthenticationMethodsField;

	private StrongAuthenticationPhoneAppDetail[] StrongAuthenticationPhoneAppDetailsField;

	private long? StrongAuthenticationProofupTimeField;

	private StrongAuthenticationRequirement[] StrongAuthenticationRequirementsField;

	private StrongAuthenticationUserDetails StrongAuthenticationUserDetailsField;

	private bool? StrongPasswordRequiredField;

	private DateTime? StsRefreshTokensValidFromField;

	private string TitleField;

	private string UsageLocationField;

	private string UserLandingPageIdentifierForO365ShellField;

	private string UserPrincipalNameField;

	private string UserThemeIdentifierForO365ShellField;

	private UserType? UserTypeField;

	private ValidationStatus? ValidationStatusField;

	private DateTime? WhenCreatedField;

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
	public string[] AlternateEmailAddresses
	{
		get
		{
			return AlternateEmailAddressesField;
		}
		set
		{
			AlternateEmailAddressesField = value;
		}
	}

	[DataMember]
	public string[] AlternateMobilePhones
	{
		get
		{
			return AlternateMobilePhonesField;
		}
		set
		{
			AlternateMobilePhonesField = value;
		}
	}

	[DataMember]
	public AlternativeSecurityId[] AlternativeSecurityIds
	{
		get
		{
			return AlternativeSecurityIdsField;
		}
		set
		{
			AlternativeSecurityIdsField = value;
		}
	}

	[DataMember]
	public bool? BlockCredential
	{
		get
		{
			return BlockCredentialField;
		}
		set
		{
			BlockCredentialField = value;
		}
	}

	[DataMember]
	public string City
	{
		get
		{
			return CityField;
		}
		set
		{
			CityField = value;
		}
	}

	[DataMember]
	public int? CloudExchangeRecipientDisplayType
	{
		get
		{
			return CloudExchangeRecipientDisplayTypeField;
		}
		set
		{
			CloudExchangeRecipientDisplayTypeField = value;
		}
	}

	[DataMember]
	public string Country
	{
		get
		{
			return CountryField;
		}
		set
		{
			CountryField = value;
		}
	}

	[DataMember]
	public string Department
	{
		get
		{
			return DepartmentField;
		}
		set
		{
			DepartmentField = value;
		}
	}

	[DataMember]
	public DirSyncProvisioningError[] DirSyncProvisioningErrors
	{
		get
		{
			return DirSyncProvisioningErrorsField;
		}
		set
		{
			DirSyncProvisioningErrorsField = value;
		}
	}

	[DataMember]
	public string DisplayName
	{
		get
		{
			return DisplayNameField;
		}
		set
		{
			DisplayNameField = value;
		}
	}

	[DataMember]
	public ValidationError[] Errors
	{
		get
		{
			return ErrorsField;
		}
		set
		{
			ErrorsField = value;
		}
	}

	[DataMember]
	public string Fax
	{
		get
		{
			return FaxField;
		}
		set
		{
			FaxField = value;
		}
	}

	[DataMember]
	public string FirstName
	{
		get
		{
			return FirstNameField;
		}
		set
		{
			FirstNameField = value;
		}
	}

	[DataMember]
	public string ImmutableId
	{
		get
		{
			return ImmutableIdField;
		}
		set
		{
			ImmutableIdField = value;
		}
	}

	[DataMember]
	public IndirectLicenseError[] IndirectLicenseErrors
	{
		get
		{
			return IndirectLicenseErrorsField;
		}
		set
		{
			IndirectLicenseErrorsField = value;
		}
	}

	[DataMember]
	public bool? IsBlackberryUser
	{
		get
		{
			return IsBlackberryUserField;
		}
		set
		{
			IsBlackberryUserField = value;
		}
	}

	[DataMember]
	public bool? IsLicensed
	{
		get
		{
			return IsLicensedField;
		}
		set
		{
			IsLicensedField = value;
		}
	}

	[DataMember]
	public DateTime? LastDirSyncTime
	{
		get
		{
			return LastDirSyncTimeField;
		}
		set
		{
			LastDirSyncTimeField = value;
		}
	}

	[DataMember]
	public string LastName
	{
		get
		{
			return LastNameField;
		}
		set
		{
			LastNameField = value;
		}
	}

	[DataMember]
	public DateTime? LastPasswordChangeTimestamp
	{
		get
		{
			return LastPasswordChangeTimestampField;
		}
		set
		{
			LastPasswordChangeTimestampField = value;
		}
	}

	[DataMember]
	public bool? LicenseReconciliationNeeded
	{
		get
		{
			return LicenseReconciliationNeededField;
		}
		set
		{
			LicenseReconciliationNeededField = value;
		}
	}

	[DataMember]
	public UserLicense[] Licenses
	{
		get
		{
			return LicensesField;
		}
		set
		{
			LicensesField = value;
		}
	}

	[DataMember]
	public string LiveId
	{
		get
		{
			return LiveIdField;
		}
		set
		{
			LiveIdField = value;
		}
	}

	[DataMember]
	public long? MSExchRecipientTypeDetails
	{
		get
		{
			return MSExchRecipientTypeDetailsField;
		}
		set
		{
			MSExchRecipientTypeDetailsField = value;
		}
	}

	[DataMember]
	public string MobilePhone
	{
		get
		{
			return MobilePhoneField;
		}
		set
		{
			MobilePhoneField = value;
		}
	}

	[DataMember]
	public Guid? ObjectId
	{
		get
		{
			return ObjectIdField;
		}
		set
		{
			ObjectIdField = value;
		}
	}

	[DataMember]
	public string Office
	{
		get
		{
			return OfficeField;
		}
		set
		{
			OfficeField = value;
		}
	}

	[DataMember]
	public ProvisioningStatus OverallProvisioningStatus
	{
		get
		{
			return OverallProvisioningStatusField;
		}
		set
		{
			OverallProvisioningStatusField = value;
		}
	}

	[DataMember]
	public bool? PasswordNeverExpires
	{
		get
		{
			return PasswordNeverExpiresField;
		}
		set
		{
			PasswordNeverExpiresField = value;
		}
	}

	[DataMember]
	public bool? PasswordResetNotRequiredDuringActivate
	{
		get
		{
			return PasswordResetNotRequiredDuringActivateField;
		}
		set
		{
			PasswordResetNotRequiredDuringActivateField = value;
		}
	}

	[DataMember]
	public string PhoneNumber
	{
		get
		{
			return PhoneNumberField;
		}
		set
		{
			PhoneNumberField = value;
		}
	}

	[DataMember]
	public XmlElement PortalSettings
	{
		get
		{
			return PortalSettingsField;
		}
		set
		{
			PortalSettingsField = value;
		}
	}

	[DataMember]
	public string PostalCode
	{
		get
		{
			return PostalCodeField;
		}
		set
		{
			PostalCodeField = value;
		}
	}

	[DataMember]
	public string PreferredLanguage
	{
		get
		{
			return PreferredLanguageField;
		}
		set
		{
			PreferredLanguageField = value;
		}
	}

	[DataMember]
	public string[] ProxyAddresses
	{
		get
		{
			return ProxyAddressesField;
		}
		set
		{
			ProxyAddressesField = value;
		}
	}

	[DataMember]
	public O365UserReleaseTrack? ReleaseTrack
	{
		get
		{
			return ReleaseTrackField;
		}
		set
		{
			ReleaseTrackField = value;
		}
	}

	[DataMember]
	public ServiceInformation[] ServiceInformation
	{
		get
		{
			return ServiceInformationField;
		}
		set
		{
			ServiceInformationField = value;
		}
	}

	[DataMember]
	public string SignInName
	{
		get
		{
			return SignInNameField;
		}
		set
		{
			SignInNameField = value;
		}
	}

	[DataMember]
	public DateTime? SoftDeletionTimestamp
	{
		get
		{
			return SoftDeletionTimestampField;
		}
		set
		{
			SoftDeletionTimestampField = value;
		}
	}

	[DataMember]
	public string State
	{
		get
		{
			return StateField;
		}
		set
		{
			StateField = value;
		}
	}

	[DataMember]
	public string StreetAddress
	{
		get
		{
			return StreetAddressField;
		}
		set
		{
			StreetAddressField = value;
		}
	}

	[DataMember]
	public StrongAuthenticationMethod[] StrongAuthenticationMethods
	{
		get
		{
			return StrongAuthenticationMethodsField;
		}
		set
		{
			StrongAuthenticationMethodsField = value;
		}
	}

	[DataMember]
	public StrongAuthenticationPhoneAppDetail[] StrongAuthenticationPhoneAppDetails
	{
		get
		{
			return StrongAuthenticationPhoneAppDetailsField;
		}
		set
		{
			StrongAuthenticationPhoneAppDetailsField = value;
		}
	}

	[DataMember]
	public long? StrongAuthenticationProofupTime
	{
		get
		{
			return StrongAuthenticationProofupTimeField;
		}
		set
		{
			StrongAuthenticationProofupTimeField = value;
		}
	}

	[DataMember]
	public StrongAuthenticationRequirement[] StrongAuthenticationRequirements
	{
		get
		{
			return StrongAuthenticationRequirementsField;
		}
		set
		{
			StrongAuthenticationRequirementsField = value;
		}
	}

	[DataMember]
	public StrongAuthenticationUserDetails StrongAuthenticationUserDetails
	{
		get
		{
			return StrongAuthenticationUserDetailsField;
		}
		set
		{
			StrongAuthenticationUserDetailsField = value;
		}
	}

	[DataMember]
	public bool? StrongPasswordRequired
	{
		get
		{
			return StrongPasswordRequiredField;
		}
		set
		{
			StrongPasswordRequiredField = value;
		}
	}

	[DataMember]
	public DateTime? StsRefreshTokensValidFrom
	{
		get
		{
			return StsRefreshTokensValidFromField;
		}
		set
		{
			StsRefreshTokensValidFromField = value;
		}
	}

	[DataMember]
	public string Title
	{
		get
		{
			return TitleField;
		}
		set
		{
			TitleField = value;
		}
	}

	[DataMember]
	public string UsageLocation
	{
		get
		{
			return UsageLocationField;
		}
		set
		{
			UsageLocationField = value;
		}
	}

	[DataMember]
	public string UserLandingPageIdentifierForO365Shell
	{
		get
		{
			return UserLandingPageIdentifierForO365ShellField;
		}
		set
		{
			UserLandingPageIdentifierForO365ShellField = value;
		}
	}

	[DataMember]
	public string UserPrincipalName
	{
		get
		{
			return UserPrincipalNameField;
		}
		set
		{
			UserPrincipalNameField = value;
		}
	}

	[DataMember]
	public string UserThemeIdentifierForO365Shell
	{
		get
		{
			return UserThemeIdentifierForO365ShellField;
		}
		set
		{
			UserThemeIdentifierForO365ShellField = value;
		}
	}

	[DataMember]
	public UserType? UserType
	{
		get
		{
			return UserTypeField;
		}
		set
		{
			UserTypeField = value;
		}
	}

	[DataMember]
	public ValidationStatus? ValidationStatus
	{
		get
		{
			return ValidationStatusField;
		}
		set
		{
			ValidationStatusField = value;
		}
	}

	[DataMember]
	public DateTime? WhenCreated
	{
		get
		{
			return WhenCreatedField;
		}
		set
		{
			WhenCreatedField = value;
		}
	}
}
