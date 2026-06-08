using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.Online.Administration;

[DataContract(Name = "CompanyInformation", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class CompanyInformation : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private bool? AllowAdHocSubscriptionsField;

	private bool? AllowEmailVerifiedUsersField;

	private string[] AuthorizedServiceInstancesField;

	private AuthorizedService[] AuthorizedServicesField;

	private string CityField;

	private DateTime? CompanyDeletionStartTimeField;

	private string[] CompanyTagsField;

	private CompanyType CompanyTypeField;

	private bool? CompassEnabledField;

	private string CountryField;

	private string CountryLetterCodeField;

	private bool? DapEnabledField;

	private string DefaultUsageLocationField;

	private string DirSyncServiceAccountField;

	private bool? DirectorySynchronizationEnabledField;

	private DirSyncStatus DirectorySynchronizationStatusField;

	private string DisplayNameField;

	private string InitialDomainField;

	private DateTime? LastDirSyncTimeField;

	private DateTime? LastPasswordSyncTimeField;

	private string[] MarketingNotificationEmailsField;

	private Guid? ObjectIdField;

	private bool? PasswordSynchronizationEnabledField;

	private XmlElement PortalSettingsField;

	private string PostalCodeField;

	private string PreferredLanguageField;

	private O365TenantReleaseTrack? ReleaseTrackField;

	private string ReplicationScopeField;

	private bool? RmsViralSignUpEnabledField;

	private string[] SecurityComplianceNotificationEmailsField;

	private string[] SecurityComplianceNotificationPhonesField;

	private bool SelfServePasswordResetEnabledField;

	private ServiceInformation[] ServiceInformationField;

	private ServiceInstanceInformation[] ServiceInstanceInformationField;

	private string StateField;

	private string StreetField;

	private string[] TechnicalNotificationEmailsField;

	private string TelephoneNumberField;

	private Dictionary<string, string> UIExtensibilityUrisField;

	private bool UsersPermissionToCreateGroupsEnabledField;

	private bool UsersPermissionToCreateLOBAppsEnabledField;

	private bool UsersPermissionToReadOtherUsersEnabledField;

	private bool UsersPermissionToUserConsentToAppEnabledField;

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
	public bool? AllowAdHocSubscriptions
	{
		get
		{
			return AllowAdHocSubscriptionsField;
		}
		set
		{
			AllowAdHocSubscriptionsField = value;
		}
	}

	[DataMember]
	public bool? AllowEmailVerifiedUsers
	{
		get
		{
			return AllowEmailVerifiedUsersField;
		}
		set
		{
			AllowEmailVerifiedUsersField = value;
		}
	}

	[DataMember]
	public string[] AuthorizedServiceInstances
	{
		get
		{
			return AuthorizedServiceInstancesField;
		}
		set
		{
			AuthorizedServiceInstancesField = value;
		}
	}

	[DataMember]
	public AuthorizedService[] AuthorizedServices
	{
		get
		{
			return AuthorizedServicesField;
		}
		set
		{
			AuthorizedServicesField = value;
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
	public DateTime? CompanyDeletionStartTime
	{
		get
		{
			return CompanyDeletionStartTimeField;
		}
		set
		{
			CompanyDeletionStartTimeField = value;
		}
	}

	[DataMember]
	public string[] CompanyTags
	{
		get
		{
			return CompanyTagsField;
		}
		set
		{
			CompanyTagsField = value;
		}
	}

	[DataMember]
	public CompanyType CompanyType
	{
		get
		{
			return CompanyTypeField;
		}
		set
		{
			CompanyTypeField = value;
		}
	}

	[DataMember]
	public bool? CompassEnabled
	{
		get
		{
			return CompassEnabledField;
		}
		set
		{
			CompassEnabledField = value;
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
	public string CountryLetterCode
	{
		get
		{
			return CountryLetterCodeField;
		}
		set
		{
			CountryLetterCodeField = value;
		}
	}

	[DataMember]
	public bool? DapEnabled
	{
		get
		{
			return DapEnabledField;
		}
		set
		{
			DapEnabledField = value;
		}
	}

	[DataMember]
	public string DefaultUsageLocation
	{
		get
		{
			return DefaultUsageLocationField;
		}
		set
		{
			DefaultUsageLocationField = value;
		}
	}

	[DataMember]
	public string DirSyncServiceAccount
	{
		get
		{
			return DirSyncServiceAccountField;
		}
		set
		{
			DirSyncServiceAccountField = value;
		}
	}

	[DataMember]
	public bool? DirectorySynchronizationEnabled
	{
		get
		{
			return DirectorySynchronizationEnabledField;
		}
		set
		{
			DirectorySynchronizationEnabledField = value;
		}
	}

	[DataMember]
	public DirSyncStatus DirectorySynchronizationStatus
	{
		get
		{
			return DirectorySynchronizationStatusField;
		}
		set
		{
			DirectorySynchronizationStatusField = value;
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
	public string InitialDomain
	{
		get
		{
			return InitialDomainField;
		}
		set
		{
			InitialDomainField = value;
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
	public DateTime? LastPasswordSyncTime
	{
		get
		{
			return LastPasswordSyncTimeField;
		}
		set
		{
			LastPasswordSyncTimeField = value;
		}
	}

	[DataMember]
	public string[] MarketingNotificationEmails
	{
		get
		{
			return MarketingNotificationEmailsField;
		}
		set
		{
			MarketingNotificationEmailsField = value;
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
	public bool? PasswordSynchronizationEnabled
	{
		get
		{
			return PasswordSynchronizationEnabledField;
		}
		set
		{
			PasswordSynchronizationEnabledField = value;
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
	public O365TenantReleaseTrack? ReleaseTrack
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
	public string ReplicationScope
	{
		get
		{
			return ReplicationScopeField;
		}
		set
		{
			ReplicationScopeField = value;
		}
	}

	[DataMember]
	public bool? RmsViralSignUpEnabled
	{
		get
		{
			return RmsViralSignUpEnabledField;
		}
		set
		{
			RmsViralSignUpEnabledField = value;
		}
	}

	[DataMember]
	public string[] SecurityComplianceNotificationEmails
	{
		get
		{
			return SecurityComplianceNotificationEmailsField;
		}
		set
		{
			SecurityComplianceNotificationEmailsField = value;
		}
	}

	[DataMember]
	public string[] SecurityComplianceNotificationPhones
	{
		get
		{
			return SecurityComplianceNotificationPhonesField;
		}
		set
		{
			SecurityComplianceNotificationPhonesField = value;
		}
	}

	[DataMember]
	public bool SelfServePasswordResetEnabled
	{
		get
		{
			return SelfServePasswordResetEnabledField;
		}
		set
		{
			SelfServePasswordResetEnabledField = value;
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
	public ServiceInstanceInformation[] ServiceInstanceInformation
	{
		get
		{
			return ServiceInstanceInformationField;
		}
		set
		{
			ServiceInstanceInformationField = value;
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
	public string Street
	{
		get
		{
			return StreetField;
		}
		set
		{
			StreetField = value;
		}
	}

	[DataMember]
	public string[] TechnicalNotificationEmails
	{
		get
		{
			return TechnicalNotificationEmailsField;
		}
		set
		{
			TechnicalNotificationEmailsField = value;
		}
	}

	[DataMember]
	public string TelephoneNumber
	{
		get
		{
			return TelephoneNumberField;
		}
		set
		{
			TelephoneNumberField = value;
		}
	}

	[DataMember]
	public Dictionary<string, string> UIExtensibilityUris
	{
		get
		{
			return UIExtensibilityUrisField;
		}
		set
		{
			UIExtensibilityUrisField = value;
		}
	}

	[DataMember]
	public bool UsersPermissionToCreateGroupsEnabled
	{
		get
		{
			return UsersPermissionToCreateGroupsEnabledField;
		}
		set
		{
			UsersPermissionToCreateGroupsEnabledField = value;
		}
	}

	[DataMember]
	public bool UsersPermissionToCreateLOBAppsEnabled
	{
		get
		{
			return UsersPermissionToCreateLOBAppsEnabledField;
		}
		set
		{
			UsersPermissionToCreateLOBAppsEnabledField = value;
		}
	}

	[DataMember]
	public bool UsersPermissionToReadOtherUsersEnabled
	{
		get
		{
			return UsersPermissionToReadOtherUsersEnabledField;
		}
		set
		{
			UsersPermissionToReadOtherUsersEnabledField = value;
		}
	}

	[DataMember]
	public bool UsersPermissionToUserConsentToAppEnabled
	{
		get
		{
			return UsersPermissionToUserConsentToAppEnabledField;
		}
		set
		{
			UsersPermissionToUserConsentToAppEnabledField = value;
		}
	}
}
