using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class CoreProperty : PropertyBase
{
	internal const int MAXLength_Description = 256;

	internal const int MAXLength_DisplayName = 75;

	internal const int MAXLength_Name = 50;

	internal const int MAXLength_VocVal = 400;

	public const string PROFILEURI_PREFIX = "urn:schemas-microsoft-com:sharepoint:portal:profile:";

	public const string URI_ADGUID = "ADGuid";

	public const string URI_AboutMe = "urn:schemas-microsoft-com:sharepoint:portal:profile:AboutMe";

	public const string URI_AccountName = "urn:schemas-microsoft-com:sharepoint:portal:profile:AccountName";

	public const string URI_BlogWebId = "urn:schemas-microsoft-com:sharepoint:portal:profile:BlogWebId";

	public const string URI_Department = "urn:schemas-microsoft-com:sharepoint:portal:profile:Department";

	public const string URI_Dottedline = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Dotted-line";

	public const string URI_FeedIdentifier = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-FeedIdentifier";

	public const string URI_FirstName = "urn:schemas-microsoft-com:sharepoint:portal:profile:FirstName";

	public const string URI_HashTags = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-HashTags";

	public const string URI_Interests = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Interests";

	public const string URI_JobTitle = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-JobTitle";

	public const string URI_LastName = "urn:schemas-microsoft-com:sharepoint:portal:profile:LastName";

	public const string URI_Manager = "urn:schemas-microsoft-com:sharepoint:portal:profile:Manager";

	public const string URI_Office = "urn:schemas-microsoft-com:sharepoint:portal:profile:Office";

	public const string URI_Peers = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Peers";

	public const string URI_PersonalSpace = "urn:schemas-microsoft-com:sharepoint:portal:profile:PersonalSpace";

	public const string URI_PreferredName = "urn:schemas-microsoft-com:sharepoint:portal:profile:PreferredName";

	public const string URI_PrivacyActivity = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PrivacyActivity";

	public const string URI_PrivacyPeople = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PrivacyPeople";

	public const string URI_PublicSiteRedirect = "urn:schemas-microsoft-com:sharepoint:portal:profile:PublicSiteRedirect";

	public const string URI_ResourceAccountName = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-ResourceAccountName";

	public const string URI_ResourceSID = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-ResourceSID";

	public const string URI_Responsibility = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Responsibility";

	public const string URI_SID = "urn:schemas-microsoft-com:sharepoint:portal:profile:SID";

	public const string URI_SPSDepartment = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Department";

	public const string URI_Skills = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Skills";

	public const string URI_Title = "urn:schemas-microsoft-com:sharepoint:portal:profile:Title";

	public const string URI_UserGuid = "urn:schemas-microsoft-com:sharepoint:portal:profile:UserProfile_GUID";

	public const string URI_UserName = "urn:schemas-microsoft-com:sharepoint:portal:profile:UserName";

	public const string URI_WebSite = "urn:schemas-microsoft-com:sharepoint:portal:profile:WebSite";

	public const string URI_WorkEmail = "urn:schemas-microsoft-com:sharepoint:portal:profile:WorkEmail";

	public const string URI_WorkPhone = "urn:schemas-microsoft-com:sharepoint:portal:profile:WorkPhone";

	internal string m_OldName;

	internal const string xmlELE_Vocabulary = "VOCABULARY";

	internal const string xmlELE_Vocabulary_Term = "TERM";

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

	internal bool IsExpanded
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsInternal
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

	public override bool IsSection
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsTaxonomic
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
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

	public override string Name
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal override long PropertyID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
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

	public TermSet TermSet
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Guid? TermSetId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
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

	internal override string URI
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int UseCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal CoreProperty(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, Microsoft.Office.Server.UserProfiles.GroupPropertyId groupPropertyId)
	{
	}

	internal CoreProperty(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, bool isSection)
	{
	}

	internal CoreProperty(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, string propertyURI)
	{
	}

	internal CoreProperty(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, string name, bool isSection)
	{
	}

	internal CoreProperty(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, IDataRecord record)
	{
	}

	public SPField GetUserInfoListField(SPSite site)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void Commit()
	{
	}

	protected override void AddToCollection()
	{
	}

	internal static string GetOutputSeparator(MultiValueSeparator separator)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetOutputSeparator(MultiValueSeparator separator, bool isPlainText)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static char[] GetInputSeparators(MultiValueSeparator separator)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override void InitializeLocalizedText(SqlDataReader dr)
	{
	}

	internal override void ActionValidate(DBAction action)
	{
	}

	internal override void TypeValidate(DBAction action)
	{
	}

	internal PropertyDataType ValidateType()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ValidateDisplayNames()
	{
	}

	protected override void LoadPropertyDefinition()
	{
	}

	protected override void LoadPropertyDefinition(IDataRecord record)
	{
	}

	protected override void WriteRemovePropertyAttributesXML(XmlTextWriter xmlDoc)
	{
	}

	protected override void WriteUpdatePropertyAttributesXML(XmlTextWriter xmlDoc, DBAction action)
	{
	}

	protected override void UpdateLocalizedData()
	{
	}
}
