using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.BOX.Shell.Hybrid;

[DataContract(Name = "NavBarDataHybrid", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.BOX.Shell.Hybrid")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
internal class NavBarDataHybrid : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private NavBarLinkDataHybrid AboutMeLinkField;

	private string ClientDataField;

	private NavBarLinkDataHybrid CommunityLinkField;

	private string CorrelationIDField;

	private string CurrentMainLinkElementIDField;

	private NavBarLinkDataHybrid[] CurrentWorkloadHelpSubLinksField;

	private NavBarLinkDataHybrid CurrentWorkloadSettingsLinkField;

	private NavBarLinkDataHybrid[] CurrentWorkloadSettingsSubLinksField;

	private NavBarLinkDataHybrid[] CurrentWorkloadUserSubLinksField;

	private NavBarLinkDataHybrid FeedbackLinkField;

	private bool FlipHelpIconField;

	private bool HasTenantBrandingField;

	private NavBarLinkDataHybrid HelpLinkField;

	private bool IsAuthenticatedField;

	private NavBarLinkDataHybrid LegalLinkField;

	private string LogoIconIDField;

	private string LogoNavigationUrlField;

	private NavBarLinkDataHybrid O365SettingsLinkField;

	private AppDataHybrid[] PinnedAppsField;

	private NavBarLinkDataHybrid PrivacyLinkField;

	private string SessionIDField;

	private NavBarLinkDataHybrid SignOutLinkField;

	private NavBarLinkDataHybrid TenantBackgroundImageUrlField;

	private NavBarLinkDataHybrid TenantLogoNavigationUrlField;

	private NavBarLinkDataHybrid TenantLogoUrlField;

	private string TruncatedUserDisplayNameField;

	private string UserDisplayNameField;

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
	internal NavBarLinkDataHybrid AboutMeLink
	{
		get
		{
			return AboutMeLinkField;
		}
		set
		{
			AboutMeLinkField = value;
		}
	}

	[DataMember]
	internal string ClientData
	{
		get
		{
			return ClientDataField;
		}
		set
		{
			ClientDataField = value;
		}
	}

	[DataMember]
	internal NavBarLinkDataHybrid CommunityLink
	{
		get
		{
			return CommunityLinkField;
		}
		set
		{
			CommunityLinkField = value;
		}
	}

	[DataMember]
	internal string CorrelationID
	{
		get
		{
			return CorrelationIDField;
		}
		set
		{
			CorrelationIDField = value;
		}
	}

	[DataMember]
	internal string CurrentMainLinkElementID
	{
		get
		{
			return CurrentMainLinkElementIDField;
		}
		set
		{
			CurrentMainLinkElementIDField = value;
		}
	}

	[DataMember]
	internal NavBarLinkDataHybrid[] CurrentWorkloadHelpSubLinks
	{
		get
		{
			return CurrentWorkloadHelpSubLinksField;
		}
		set
		{
			CurrentWorkloadHelpSubLinksField = value;
		}
	}

	[DataMember]
	internal NavBarLinkDataHybrid CurrentWorkloadSettingsLink
	{
		get
		{
			return CurrentWorkloadSettingsLinkField;
		}
		set
		{
			CurrentWorkloadSettingsLinkField = value;
		}
	}

	[DataMember]
	internal NavBarLinkDataHybrid[] CurrentWorkloadSettingsSubLinks
	{
		get
		{
			return CurrentWorkloadSettingsSubLinksField;
		}
		set
		{
			CurrentWorkloadSettingsSubLinksField = value;
		}
	}

	[DataMember]
	internal NavBarLinkDataHybrid[] CurrentWorkloadUserSubLinks
	{
		get
		{
			return CurrentWorkloadUserSubLinksField;
		}
		set
		{
			CurrentWorkloadUserSubLinksField = value;
		}
	}

	[DataMember]
	internal NavBarLinkDataHybrid FeedbackLink
	{
		get
		{
			return FeedbackLinkField;
		}
		set
		{
			FeedbackLinkField = value;
		}
	}

	[DataMember]
	internal bool FlipHelpIcon
	{
		get
		{
			return FlipHelpIconField;
		}
		set
		{
			FlipHelpIconField = value;
		}
	}

	[DataMember]
	internal bool HasTenantBranding
	{
		get
		{
			return HasTenantBrandingField;
		}
		set
		{
			HasTenantBrandingField = value;
		}
	}

	[DataMember]
	internal NavBarLinkDataHybrid HelpLink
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
	internal bool IsAuthenticated
	{
		get
		{
			return IsAuthenticatedField;
		}
		set
		{
			IsAuthenticatedField = value;
		}
	}

	[DataMember]
	internal NavBarLinkDataHybrid LegalLink
	{
		get
		{
			return LegalLinkField;
		}
		set
		{
			LegalLinkField = value;
		}
	}

	[DataMember]
	internal string LogoIconID
	{
		get
		{
			return LogoIconIDField;
		}
		set
		{
			LogoIconIDField = value;
		}
	}

	[DataMember]
	internal string LogoNavigationUrl
	{
		get
		{
			return LogoNavigationUrlField;
		}
		set
		{
			LogoNavigationUrlField = value;
		}
	}

	[DataMember]
	internal NavBarLinkDataHybrid O365SettingsLink
	{
		get
		{
			return O365SettingsLinkField;
		}
		set
		{
			O365SettingsLinkField = value;
		}
	}

	[DataMember]
	internal AppDataHybrid[] PinnedApps
	{
		get
		{
			return PinnedAppsField;
		}
		set
		{
			PinnedAppsField = value;
		}
	}

	[DataMember]
	internal NavBarLinkDataHybrid PrivacyLink
	{
		get
		{
			return PrivacyLinkField;
		}
		set
		{
			PrivacyLinkField = value;
		}
	}

	[DataMember]
	internal string SessionID
	{
		get
		{
			return SessionIDField;
		}
		set
		{
			SessionIDField = value;
		}
	}

	[DataMember]
	internal NavBarLinkDataHybrid SignOutLink
	{
		get
		{
			return SignOutLinkField;
		}
		set
		{
			SignOutLinkField = value;
		}
	}

	[DataMember]
	internal NavBarLinkDataHybrid TenantBackgroundImageUrl
	{
		get
		{
			return TenantBackgroundImageUrlField;
		}
		set
		{
			TenantBackgroundImageUrlField = value;
		}
	}

	[DataMember]
	internal NavBarLinkDataHybrid TenantLogoNavigationUrl
	{
		get
		{
			return TenantLogoNavigationUrlField;
		}
		set
		{
			TenantLogoNavigationUrlField = value;
		}
	}

	[DataMember]
	internal NavBarLinkDataHybrid TenantLogoUrl
	{
		get
		{
			return TenantLogoUrlField;
		}
		set
		{
			TenantLogoUrlField = value;
		}
	}

	[DataMember]
	internal string TruncatedUserDisplayName
	{
		get
		{
			return TruncatedUserDisplayNameField;
		}
		set
		{
			TruncatedUserDisplayNameField = value;
		}
	}

	[DataMember]
	internal string UserDisplayName
	{
		get
		{
			return UserDisplayNameField;
		}
		set
		{
			UserDisplayNameField = value;
		}
	}
}
