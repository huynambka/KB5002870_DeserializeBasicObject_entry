using System;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Property : IPrivacyPolicyItem
{
	internal enum DBAction
	{
		Delete = 2,
		Insert = 0,
		Update = 1
	}

	internal const int MAXLength_Description = 512;

	internal const int MAXLength_DisplayName = 50;

	internal const int MAXLength_Name = 50;

	internal const int MAXLength_VocVal = 400;

	public const string PROFILEURI_PREFIX = "urn:schemas-microsoft-com:sharepoint:portal:profile:";

	public const string URI_ADGUID = "ADGuid";

	public const string URI_AboutMe = "urn:schemas-microsoft-com:sharepoint:portal:profile:AboutMe";

	public const string URI_AccountName = "urn:schemas-microsoft-com:sharepoint:portal:profile:AccountName";

	public const string URI_BlogWebId = "urn:schemas-microsoft-com:sharepoint:portal:profile:BlogWebId";

	public const string URI_DelveFlags = "urn:schemas-microsoft-com:sharepoint:portal:profile:DelveFlags";

	public const string URI_Department = "urn:schemas-microsoft-com:sharepoint:portal:profile:Department";

	public const string URI_DisplayOrder = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-DisplayOrder";

	public const string URI_DistinguishedName = "DistinguishedName";

	public const string URI_Dottedline = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Dotted-line";

	public const string URI_EmailOptin = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-EmailOptin";

	public const string URI_FeedIdentifier = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-FeedIdentifier";

	public const string URI_FirstName = "urn:schemas-microsoft-com:sharepoint:portal:profile:FirstName";

	public const string URI_FirstRunExperience = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-O15FirstRunExperience";

	public const string URI_HashTags = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-HashTags";

	public const string URI_HideFromAddressLists = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-HideFromAddressLists";

	public const string URI_Interests = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Interests";

	public const string URI_JobTitle = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-JobTitle";

	public const string URI_LastName = "urn:schemas-microsoft-com:sharepoint:portal:profile:LastName";

	public const string URI_Location = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Location";

	public const string URI_Manager = "urn:schemas-microsoft-com:sharepoint:portal:profile:Manager";

	public const string URI_Office = "urn:schemas-microsoft-com:sharepoint:portal:profile:Office";

	public const string URI_OfficeGraphEnabled = "urn:schemas-microsoft-com:sharepoint:portal:profile:OfficeGraphEnabled";

	public const string URI_Peers = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Peers";

	public const string URI_PersonalSiteCapabilities = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PersonalSiteCapabilities";

	public const string URI_PersonalSiteFirstCreationError = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PersonalSiteFirstCreationError";

	public const string URI_PersonalSiteFirstCreationTime = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PersonalSiteFirstCreationTime";

	public const string URI_PersonalSiteInstantiationState = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PersonalSiteInstantiationState";

	public const string URI_PersonalSiteLastCreationTime = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PersonalSiteLastCreationTime";

	public const string URI_PersonalSiteNumberOfRetries = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PersonalSiteNumberOfRetries";

	public const string URI_PersonalSpace = "urn:schemas-microsoft-com:sharepoint:portal:profile:PersonalSpace";

	public const string URI_PhoneticDisplayName = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PhoneticDisplayName";

	public const string URI_PhoneticFirstName = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PhoneticFirstName";

	public const string URI_PhoneticLastName = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PhoneticLastName";

	public const string URI_PreferredDataLocation = "urn:schemas-microsoft-com:sharepoint:portal:profile:PreferredDataLocation";

	public const string URI_PreferredName = "urn:schemas-microsoft-com:sharepoint:portal:profile:PreferredName";

	public const string URI_PrivacyActivity = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PrivacyActivity";

	public const string URI_PrivacyContent = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PrivacyContent";

	public const string URI_PrivacyPeople = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PrivacyPeople";

	public const string URI_PublicSiteRedirect = "urn:schemas-microsoft-com:sharepoint:portal:profile:PublicSiteRedirect";

	public const string URI_PulseMRUPeople = "urn:schemas-microsoft-com:sharepoint:portal:profile:PulseMRUPeople";

	public const string URI_RecipientTypeDetails = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-RecipientTypeDetails";

	public const string URI_ResourceAccountName = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-ResourceAccountName";

	public const string URI_ResourceSID = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-ResourceSID";

	public const string URI_Responsibility = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Responsibility";

	public const string URI_SID = "urn:schemas-microsoft-com:sharepoint:portal:profile:SID";

	public const string URI_SPSDepartment = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Department";

	public const string URI_Skills = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Skills";

	public const string URI_SourceObjectDN = "SourceObjectDN";

	public const string URI_StatusNotes = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-StatusNotes";

	public const string URI_TimeZone = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-TimeZone";

	public const string URI_Title = "urn:schemas-microsoft-com:sharepoint:portal:profile:Title";

	public const string URI_UserGuid = "urn:schemas-microsoft-com:sharepoint:portal:profile:UserProfile_GUID";

	public const string URI_UserName = "urn:schemas-microsoft-com:sharepoint:portal:profile:UserName";

	public const string URI_UserType = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-UserType";

	public const string URI_WebSite = "urn:schemas-microsoft-com:sharepoint:portal:profile:WebSite";

	public const string URI_WorkEmail = "urn:schemas-microsoft-com:sharepoint:portal:profile:WorkEmail";

	public const string URI_WorkPhone = "urn:schemas-microsoft-com:sharepoint:portal:profile:WorkPhone";

	internal ProfileSubtypeProperty m_SubtypeProperty;

	internal const string xmlATR_DisplayOrder = "DisplayOrder";

	internal const string xmlATR_ProfileName = "ProfileName";

	internal const string xmlATR_PropName = "PropertyName";

	internal const string xmlATR_UpdateFlag = "bUpdate";

	internal const string xmlELE_Profile = "PROFILE";

	internal const string xmlELE_Property = "PROPERTY";

	internal const string xmlELE_Vocabulary = "VOCABULARY";

	internal const string xmlELE_Vocabulary_Term = "TERM";

	internal const string xmlROOT = "MSPROFILE";

	public bool AllowPolicyOverride
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("Use CoreProperty's TermSet to retrieve taxonomic information for this property.")]
	public ChoiceList ChoiceList
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("Use CoreProperty's TermSet to retrieve taxonomic information for this property.")]
	public ChoiceTypes ChoiceType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal PropertyDataTypeCollection DataTypes
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int DefaultLanguage
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Privacy DefaultPrivacy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string Description
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public LocalizedStringManager DescriptionLocalized
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public LocalizedStringManager DisplayNameLocalized
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int DisplayOrder
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsAdminEditable
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsAlias
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool IsAuxiliary
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsAvailableByWebService
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsColleagueEventLog
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool IsExpanded
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsImported
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsMultivalued
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	[Obsolete("Use DefaultPrivacy and UserOverridePrivacy properties to set privacy settings")]
	internal bool IsPrivate
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool IsReplicable
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool IsRequired
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsSearchable
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool IsSection
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsSystem
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsTaxonomic
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsUpgrade
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool IsUpgradePrivate
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool IsUserEditable
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool IsVisibleOnEditor
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool IsVisibleOnViewer
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int Length
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string ManagedPropertyName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int MaximumShown
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string Name
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public PrivacyPolicy PrivacyPolicy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public MultiValueSeparator Separator
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string SubtypeName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ProfileSubtypeProperty SubtypeProperty
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string Type
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string URI
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool UserOverridePrivacy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Property(SPServiceContext serviceContext, string strPropURI, string strPropName, string strSectionName)
	{
	}

	internal Property(SPServiceContext serviceContext, long propertyId)
	{
	}

	internal Property(SPServiceContext serviceContext, bool fIsSection)
	{
	}

	internal Property(ProfileSubtypeProperty subtypeProperty)
	{
	}

	public void Commit()
	{
	}

	public SPField GetUserInfoListField(SPSite site)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static char[] GetInputSeparators(MultiValueSeparator separator)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetOutputSeparator(MultiValueSeparator separator)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetOutputSeparator(MultiValueSeparator separator, bool bPlainText)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
