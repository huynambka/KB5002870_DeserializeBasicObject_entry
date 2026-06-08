using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

internal class OOTBSchemaDefinitionOSS : OOTBSchemaDefinition
{
	public OOTBSchemaDefinitionOSS(ISqlSession sqlSession)
		: base(sqlSession)
	{
	}

	public OOTBSchemaDefinitionOSS(SqlSession sqlSession)
		: base(sqlSession)
	{
	}

	internal void UpgradeManagedPropertiesWithSafeForAnonymous()
	{
		foreach (Property managedProperty in managedProperties)
		{
			if ((managedProperty.Flags & SafeForAnonymous) == SafeForAnonymous)
			{
				UpgradeManagedProperty(managedProperty.Name);
			}
		}
	}

	internal bool ContainsProperty(int pid)
	{
		return managedProperties.Any((Property x) => x.Pid == pid);
	}

	protected override void CreateManagedProperties()
	{
		base.CreateManagedProperties();
		managedProperties.AddRange(new List<Property>
		{
			new Property(0, "All")
			{
				Flags = (Hidden | SafeForAnonymous)
			},
			new Property(1, "body")
			{
				Flags = (NoDelete | Searchable | MappingDisallowed | IncludeInAlertSignature | KeepDuplicates | SafeForAnonymous),
				FullTextWeightGroup = 7,
				Description = "Represents the main part of a document. System defined and should not be changed or overridden"
			},
			new Property(2, "Title")
			{
				Flags = (Queryable | Scoped | Retrievable | Searchable | RespectPriority | IncludeInAlertSignature | SafeForAnonymous),
				Aliases = new string[2] { "DocTitle", "urn:schemas.microsoft.com:fulltextqueryinfo:displaytitle" },
				FullTextWeightGroup = 1
			},
			new Property(3, "Author")
			{
				Flags = (Queryable | Scoped | Retrievable | Sortable | MultipleValues | Searchable | NameNormalized),
				Description = "author",
				Aliases = new string[2] { "DocAuthor", "urn:schemas-microsoft-com:office:office#Author" },
				FullTextWeightGroup = 5
			},
			new Property(4, "LastModifiedTime")
			{
				Flags = (Queryable | Scoped | Retrievable | Sortable | Refinable | SafeForAnonymous),
				Type = ManagedDataType.DateTime,
				Aliases = new string[3] { "Write", "FileWrite", "DAV:getlastmodified" }
			},
			new Property(5, "DetectedLanguageRanking")
			{
				Flags = (IsReadOnly | Retrievable | Sortable | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(6, "Description")
			{
				Flags = (Queryable | Scoped | Retrievable | RespectPriority | IncludeInAlertSignature | SafeForAnonymous),
				Aliases = new string[1] { "urn:schemas.microsoft.com:fulltextqueryinfo:description" }
			},
			new Property(7, "Path")
			{
				Flags = (Retrievable | Queryable | Scoped | UseAAMapping | NoWordBreaker | SafeForAnonymous | RespectPriority),
				Description = "path, DAV:href, VPath, DocAddress or Item",
				Aliases = new string[4] { "DAV:href", "VPath", "DocAddress", "Item" }
			},
			new Property(8, "Contents")
			{
				Flags = (IsReadOnly | Searchable | KeepDuplicates | SafeForAnonymous),
				FullTextWeightGroup = 7
			},
			new Property(9, "ContentExcludeFromSummaries")
			{
				Flags = (Hidden | MappingDisallowed | Searchable | KeepDuplicates | SafeForAnonymous | MultipleValues),
				FullTextWeightGroup = 7
			},
			new Property(10, "AnchorText")
			{
				Flags = (IsReadOnly | Searchable | SafeForAnonymous),
				IndexOptions = 3,
				FullTextWeightGroup = 6,
				UpdateGroup = "link"
			},
			new Property(11, "PictureURL")
			{
				Flags = (Retrievable | Queryable | Scoped | UseAAMapping | SafeForAnonymous),
				Aliases = new string[1] { "urn:schemas.microsoft.com:fulltextqueryinfo:PictureURL" }
			},
			new Property(12, "IndexDocId")
			{
				Flags = (Hidden | Queryable | Retrievable | Scoped | SafeForAnonymous),
				Type = ManagedDataType.Integer,
				Description = "Indexed document ID",
				Aliases = new string[1] { "WorkId" }
			},
			new Property(13, "UserProfile_GUID")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous)
			},
			new Property(15, "AccountName")
			{
				Flags = (Retrievable | Queryable | Scoped | Searchable | SafeForAnonymous),
				FullTextWeightGroup = 9,
				FullTextIndex = "PeopleIdx"
			},
			new Property(16, "FirstName")
			{
				Flags = (Retrievable | Queryable | Scoped | MultipleValues | RespectPriority | NickNameExpansion | Sortable | SafeForAnonymous)
			},
			new Property(17, "LastName")
			{
				Flags = (Retrievable | Queryable | Scoped | RespectPriority | NickNameExpansion | SafeForAnonymous | Sortable)
			},
			new Property(19, "PreferredName")
			{
				Flags = (Retrievable | Queryable | Scoped | Searchable | NickNameExpansion | IncludeInAlertSignature | SafeForAnonymous),
				Aliases = new string[1] { "urn:schemas-microsoft-com:sharepoint:portal:profile:PreferredName" },
				FullTextWeightGroup = 1,
				FullTextIndex = "PeopleIdx"
			},
			new Property(20, "WorkPhone")
			{
				Flags = (Retrievable | Queryable | Scoped | IncludeInAlertSignature | SafeForAnonymous),
				Aliases = new string[1] { "urn:schemas-microsoft-com:sharepoint:portal:profile:WorkPhone" }
			},
			new Property(21, "WorkEmail")
			{
				Flags = (Retrievable | Queryable | Scoped | Searchable | IncludeInAlertSignature),
				Aliases = new string[1] { "urn:schemas-microsoft-com:sharepoint:portal:profile:WorkEmail" },
				FullTextWeightGroup = 11,
				FullTextIndex = "PeopleIdx"
			},
			new Property(23, "OfficeNumber")
			{
				Flags = (Retrievable | Queryable | Scoped | IncludeInAlertSignature | SafeForAnonymous)
			},
			new Property(24, "JobTitle")
			{
				Flags = (Retrievable | Queryable | Scoped | Searchable | RespectPriority | Refinable | IncludeInAlertSignature | SafeForAnonymous),
				Aliases = new string[1] { "urn:schemas-microsoft-com:sharepoint:portal:profile:Title" },
				FullTextWeightGroup = 2,
				FullTextIndex = "PeopleIdx"
			},
			new Property(25, "Department")
			{
				Flags = (Retrievable | Queryable | Scoped | Refinable | IncludeInAlertSignature | SafeForAnonymous),
				Aliases = new string[1] { "urn:schemas-microsoft-com:sharepoint:portal:profile:Department" }
			},
			new Property(26, "AboutMe")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous)
			},
			new Property(27, "UserName")
			{
				Flags = (Retrievable | Queryable | Scoped | Searchable | SafeForAnonymous),
				FullTextWeightGroup = 10,
				FullTextIndex = "PeopleIdx"
			},
			new Property(29, "MobilePhone")
			{
				Flags = (Retrievable | Queryable | Scoped | IncludeInAlertSignature | SafeForAnonymous)
			},
			new Property(33, "PastProjects")
			{
				Flags = (Retrievable | MultipleValues | Queryable | Scoped | SafeForAnonymous)
			},
			new Property(34, "Schools")
			{
				Flags = (Retrievable | MultipleValues | Queryable | Scoped | SafeForAnonymous)
			},
			new Property(35, "Memberships")
			{
				Flags = (Retrievable | MultipleValues | Queryable | Scoped | Searchable | SafeForAnonymous),
				FullTextWeightGroup = 6,
				FullTextIndex = "PeopleIdx"
			},
			new Property(39, "Responsibilities")
			{
				Flags = (Retrievable | MultipleValues | Queryable | Scoped | Searchable | Refinable | IncludeInAlertSignature | SafeForAnonymous),
				Aliases = new string[1] { "Responsibility" },
				FullTextWeightGroup = 3,
				FullTextIndex = "PeopleIdx"
			},
			new Property(40, "Skills")
			{
				Flags = (Retrievable | MultipleValues | Queryable | Scoped | IncludeInAlertSignature | SafeForAnonymous)
			},
			new Property(41, "Interests")
			{
				Flags = (Retrievable | MultipleValues | Queryable | Scoped | IncludeInAlertSignature | SafeForAnonymous)
			},
			new Property(43, "Rank")
			{
				Flags = (NoDelete | Retrievable | IsReadOnly | SafeForAnonymous),
				Type = ManagedDataType.Integer,
				Aliases = new string[1] { "urn:schemas.microsoft.com:fulltextqueryinfo:rank" }
			},
			new Property(45, "IntersiteAnchorText")
			{
				Flags = (IsReadOnly | Searchable | SafeForAnonymous),
				IndexOptions = 3,
				FullTextWeightGroup = 11,
				UpdateGroup = "link"
			},
			new Property(52, "IsDocument")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous),
				Type = ManagedDataType.YesNo,
				Aliases = new string[1] { "urn:schemas.microsoft.com:sharepoint:portal:isdocument" }
			},
			new Property(56, "Filename")
			{
				Flags = (Queryable | Scoped | Sortable | Retrievable | Searchable | RespectPriority | SafeForAnonymous),
				Aliases = new string[1] { "DAV:displayname" },
				FullTextWeightGroup = 2
			},
			new Property(58, "Size")
			{
				Flags = (Retrievable | Queryable | Scoped | Sortable | Refinable | SafeForAnonymous),
				Type = ManagedDataType.Integer,
				Aliases = new string[3] { "DAV:getcontentlength", "PictureSize", "ImageSize" }
			},
			new Property(60, "ContentType")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | SafeForAnonymous),
				Aliases = new string[2] { "MimeType", "DAV:getcontenttype" }
			},
			new Property(62, "SPSiteURL")
			{
				Flags = (Retrievable | Queryable | Scoped | Sortable | Refinable | SafeForAnonymous | UseAAMapping),
				Aliases = new string[1] { "sitename" }
			},
			new Property(63, "SiteID")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous)
			},
			new Property(65, "Created")
			{
				Flags = (Queryable | Scoped | Sortable | Retrievable | RespectPriority | Refinable | SafeForAnonymous),
				Type = ManagedDataType.DateTime,
				Aliases = new string[3] { "DocCreatedTm", "urn:schemas-microsoft-com:office:office#Created", "DAV:creationdate" }
			},
			new Property(68, "NtSdid")
			{
				Flags = (Retrievable | Hidden | SafeForAnonymous),
				Type = ManagedDataType.Integer,
				Aliases = new string[1] { "urn:schemas.microsoft.com:fulltextqueryinfo:sdid" }
			},
			new Property(69, "PluggableSdid")
			{
				Flags = (Retrievable | Hidden | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(70, "TAUCCLICK0")
			{
				Flags = (Hidden | Searchable | SafeForAnonymous),
				FullTextWeightGroup = 0
			},
			new Property(71, "TAUCCLICK1")
			{
				Flags = (Hidden | Searchable | SafeForAnonymous),
				FullTextWeightGroup = 0
			},
			new Property(72, "TAUCCLICK2")
			{
				Flags = (Hidden | Searchable | SafeForAnonymous),
				FullTextWeightGroup = 0
			},
			new Property(73, "TAUCCLICK3")
			{
				Flags = (Hidden | Searchable | SafeForAnonymous),
				FullTextWeightGroup = 0
			},
			new Property(74, "TAUCCLICK4")
			{
				Flags = (Hidden | Searchable | SafeForAnonymous),
				FullTextWeightGroup = 0
			},
			new Property(80, "ServerRedirectedURL")
			{
				Flags = (Retrievable | Queryable | Scoped | UseAAMapping | SafeForAnonymous | RespectPriority)
			},
			new Property(82, "SecondaryFileExtension")
			{
				Flags = (Queryable | Scoped | Retrievable | SafeForAnonymous)
			},
			new Property(83, "TAUCURL")
			{
				Flags = (IsReadOnly | Retrievable | Searchable | SafeForAnonymous),
				FullTextWeightGroup = 8
			},
			new Property(84, "DocSignature")
			{
				Flags = (Queryable | Scoped | SafeForAnonymous),
				Aliases = new string[1] { "urn:schemas.microsoft.com:fulltextqueryinfo:docsignature" }
			},
			new Property(96, "clickdistance")
			{
				Flags = (Sortable | IsReadOnly | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "link"
			},
			new Property(98, "InternalFileType")
			{
				Flags = (IsReadOnly | Retrievable | Sortable | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(99, "QIRExternal")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(100, "QLogClickedText")
			{
				Flags = (IsReadOnly | Searchable | SafeForAnonymous),
				IndexOptions = 3,
				FullTextWeightGroup = 3,
				UpdateGroup = "link"
			},
			new Property(103, "SocialTagId")
			{
				Flags = (IsReadOnly | Queryable | Scoped | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "link"
			},
			new Property(104, "HostingPartition")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | SafeForAnonymous),
				RefinerConfiguration = new RefinerConfiguration
				{
					Type = RefinerType.Latent
				}
			},
			new Property(105, "MetadataAuthor")
			{
				Flags = (Queryable | Scoped | Retrievable | SafeForAnonymous)
			},
			new Property(106, "WikiCategory")
			{
				Flags = (Queryable | Scoped | Retrievable | SafeForAnonymous)
			},
			new Property(128, "DocSubject")
			{
				Flags = (Queryable | Scoped | Retrievable | IncludeInAlertSignature | SafeForAnonymous)
			},
			new Property(129, "DocKeywords")
			{
				Flags = (Queryable | Scoped | IncludeInAlertSignature | SafeForAnonymous),
				Aliases = new string[1] { "urn:schemas-microsoft-com:office:office#Keywords" }
			},
			new Property(130, "DocComments")
			{
				Flags = (Queryable | Scoped | IncludeInAlertSignature | SafeForAnonymous)
			},
			new Property(168, "PictureThumbnailURL")
			{
				Flags = (Retrievable | Queryable | Scoped | RespectPriority | UseAAMapping | SafeForAnonymous)
			},
			new Property(169, "IsEmptyList")
			{
				Flags = (IsReadOnly | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.YesNo
			},
			new Property(170, "DetectedLanguage")
			{
				Flags = (Queryable | Scoped | Retrievable | IsReadOnly | NoWordBreaker | SafeForAnonymous),
				Type = ManagedDataType.Text
			},
			new Property(171, "DocId")
			{
				Flags = (Queryable | Scoped | Retrievable | SafeForAnonymous)
			},
			new Property(174, "ServiceApplicationID")
			{
				Flags = (Queryable | Scoped | Retrievable | SafeForAnonymous)
			},
			new Property(175, "ContentsHidden")
			{
				Flags = (Queryable | Scoped | MultipleValues | Searchable | SafeForAnonymous),
				FullTextWeightGroup = 5,
				FullTextIndex = "PeopleIdx"
			},
			new Property(176, "YomiDisplayName")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous)
			},
			new Property(177, "RankingWeightName")
			{
				Flags = (MultipleValues | Queryable | Scoped | Searchable | KeepDuplicates | SafeForAnonymous),
				FullTextWeightGroup = 13,
				FullTextIndex = "PeopleIdx"
			},
			new Property(178, "RankingWeightHigh")
			{
				Flags = (MultipleValues | Queryable | Scoped | Searchable | KeepDuplicates | SafeForAnonymous),
				FullTextWeightGroup = 7,
				FullTextIndex = "PeopleIdx"
			},
			new Property(179, "RankingWeightLow")
			{
				Flags = (MultipleValues | Queryable | Scoped | Searchable | KeepDuplicates | SafeForAnonymous),
				FullTextWeightGroup = 4,
				FullTextIndex = "PeopleIdx"
			},
			new Property(180, "Pronunciations")
			{
				Flags = (Retrievable | Queryable | Scoped | Searchable | SafeForAnonymous),
				Description = "Pronuciations of people names",
				FullTextWeightGroup = 8,
				FullTextIndex = "PeopleIdx"
			},
			new Property(181, "DisplayDate")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous),
				Type = ManagedDataType.DateTime,
				Aliases = new string[2] { "DatePictureTaken", "ImageCreateDate" }
			},
			new Property(182, "ExpirationTime")
			{
				Type = ManagedDataType.DateTime,
				Flags = (Queryable | Scoped | Sortable | RespectPriority | SafeForAnonymous)
			},
			new Property(183, "InternalExpiresInDays")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(184, "FileType")
			{
				Flags = (Refinable | Queryable | Retrievable | Scoped | NoWordBreaker | SafeForAnonymous | RespectPriority),
				Aliases = new string[1] { "format" }
			},
			new Property(261, "contentclass")
			{
				Flags = (Refinable | Queryable | Scoped | Retrievable | NoWordBreaker | SafeForAnonymous),
				Aliases = new string[1] { "DAV:contentclass" }
			},
			new Property(262, "ExtractedAuthor")
			{
				Flags = (Queryable | Scoped | Retrievable | SafeForAnonymous)
			},
			new Property(263, "ExtractedDate")
			{
				Flags = (Queryable | Scoped | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.DateTime
			},
			new Property(264, "SocialTag")
			{
				Flags = (IsReadOnly | Retrievable | Searchable | Queryable | SafeForAnonymous),
				IndexOptions = 3,
				FullTextWeightGroup = 14,
				UpdateGroup = "link"
			},
			new Property(265, "PopularSocialTags")
			{
				Flags = (Retrievable | IsReadOnly | MultipleValues | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "link"
			},
			new Property(266, "ParentLink")
			{
				Flags = (Retrievable | Queryable | Scoped | UseAAMapping | SafeForAnonymous)
			},
			new Property(267, "LevelsToTop")
			{
				Flags = (IsReadOnly | Retrievable | Sortable | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(268, "WeightedMemberships")
			{
				Flags = (MultipleValues | IsReadOnly | Retrievable | SafeForAnonymous)
			},
			new Property(269, "BaseOfficeLocation")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | SafeForAnonymous)
			},
			new Property(271, "IsDefaultView")
			{
				Flags = (IsReadOnly | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.YesNo
			},
			new Property(298, "BasicScope")
			{
				Flags = (IsReadOnly | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.Binary
			},
			new Property(299, "DuplicateHash")
			{
				Flags = (Queryable | Scoped | Retrievable | MultipleValues | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(300, "CollapsingStatus")
			{
				Flags = (Retrievable | Scoped | NoDelete | MappingDisallowed | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(301, "Duplicates")
			{
				Flags = (IsReadOnly | Retrievable | SafeForAnonymous)
			},
			new Property(302, "GeneratedTitle")
			{
				Flags = (Queryable | Scoped | Retrievable | Searchable | SafeForAnonymous),
				FullTextWeightGroup = 4
			},
			new Property(303, "UrlDepth")
			{
				Flags = (Retrievable | Sortable | Refinable | Queryable | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(306, "QLogClicks")
			{
				Flags = (IsReadOnly | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "link"
			},
			new Property(307, "QLogSkips")
			{
				Flags = (IsReadOnly | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "link"
			},
			new Property(313, "SipAddress")
			{
				Flags = (Queryable | Scoped | Retrievable | Searchable),
				FullTextWeightGroup = 12,
				FullTextIndex = "PeopleIdx"
			},
			new Property(314, "CategoryNavigationUrl")
			{
				Flags = (Queryable | Scoped | SafeForAnonymous)
			},
			new Property(315, "ContentSource")
			{
				Flags = (Queryable | Scoped | Retrievable | SafeForAnonymous | Refinable)
			},
			new Property(316, "NLCodePage")
			{
				Flags = (Queryable | Scoped | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(317, "FollowAllAnchor")
			{
				Flags = (Queryable | Scoped | SafeForAnonymous)
			},
			new Property(319, "FileExtension")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | Sortable | RespectPriority | SafeForAnonymous),
				Description = "file extension"
			},
			new Property(320, "OWS_ItemURL")
			{
				Flags = (IsReadOnly | Retrievable | SafeForAnonymous)
			},
			new Property(321, "DiscoveredTime")
			{
				Flags = (Retrievable | Queryable | IsReadOnly | SafeForAnonymous),
				Type = ManagedDataType.DateTime
			},
			new Property(322, "ContentModifiedTime")
			{
				Flags = (Queryable | IsReadOnly | SafeForAnonymous),
				Type = ManagedDataType.DateTime
			},
			new Property(328, "IsListItem")
			{
				Flags = (IsReadOnly | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.YesNo
			},
			new Property(330, "SameEnumDepthProps")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(338, "WebId")
			{
				Flags = (Retrievable | Queryable | Scoped | NoWordBreaker | SafeForAnonymous)
			},
			new Property(339, "SiteTitle")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous),
				Aliases = new string[1] { "urn:schemas-microsoft-com:office:office#ows_SiteName" }
			},
			new Property(340, "CreatedBy")
			{
				Flags = (Queryable | Scoped | Retrievable | SafeForAnonymous)
			},
			new Property(341, "QLogLastClicks")
			{
				Flags = (IsReadOnly | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "link"
			},
			new Property(342, "ModifiedBy")
			{
				Flags = (Queryable | Scoped | Retrievable | Sortable | RespectPriority | SafeForAnonymous)
			},
			new Property(344, "Notes")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous)
			},
			new Property(345, "StartDate")
			{
				Flags = (Queryable | Scoped | Retrievable | IncludeInAlertSignature | SafeForAnonymous),
				Type = ManagedDataType.DateTime
			},
			new Property(346, "EndDate")
			{
				Flags = (Queryable | Scoped | Retrievable | IncludeInAlertSignature | SafeForAnonymous),
				Type = ManagedDataType.DateTime
			},
			new Property(347, "Priority")
			{
				Flags = (Retrievable | Queryable | Scoped | IncludeInAlertSignature | SafeForAnonymous)
			},
			new Property(350, "AssignedTo")
			{
				Flags = (Queryable | Scoped | Retrievable | IncludeInAlertSignature | SafeForAnonymous)
			},
			new Property(352, "PictureHeight")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous),
				Type = ManagedDataType.Integer,
				Aliases = new string[2] { "ImageHeight", "urn:schemas-microsoft-com:office:office#ows_ImageHeight" }
			},
			new Property(353, "PictureWidth")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous),
				Type = ManagedDataType.Integer,
				Aliases = new string[2] { "ImageWidth", "urn:schemas-microsoft-com:office:office#ows_ImageWidth" }
			},
			new Property(355, "ImageDateCreated")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous),
				Type = ManagedDataType.DateTime
			},
			new Property(356, "Keywords")
			{
				Flags = (Retrievable | Queryable | Scoped | IncludeInAlertSignature | SafeForAnonymous)
			},
			new Property(357, "Purpose")
			{
				Flags = (Queryable | Scoped | IncludeInAlertSignature | SafeForAnonymous)
			},
			new Property(358, "Account")
			{
				Flags = (Queryable | Scoped | Retrievable | SafeForAnonymous)
			},
			new Property(359, "Status")
			{
				Flags = (Retrievable | Queryable | Scoped | IncludeInAlertSignature | SafeForAnonymous)
			},
			new Property(360, "Location")
			{
				Flags = (Retrievable | Queryable | Scoped | Refinable | IncludeInAlertSignature | SafeForAnonymous)
			},
			new Property(377, "OWS_URL")
			{
				Flags = (Queryable | Scoped | SafeForAnonymous)
			},
			new Property(389, "OrgNames")
			{
				Flags = (Queryable | Scoped | MultipleValues | Retrievable | SafeForAnonymous),
				Aliases = new string[1] { "Company" }
			},
			new Property(390, "OrgUrls")
			{
				Flags = (Retrievable | MultipleValues | Queryable | Scoped | UseAAMapping | SafeForAnonymous)
			},
			new Property(391, "CombinedName")
			{
				Flags = (Retrievable | MultipleValues | IsReadOnly | Searchable | NickNameExpansion | SafeForAnonymous),
				FullTextWeightGroup = 14,
				FullTextIndex = "PeopleIdx"
			},
			new Property(392, "HierarchyUrl")
			{
				Flags = (Retrievable | Queryable | Scoped | UseAAMapping | SafeForAnonymous)
			},
			new Property(393, "SocialTagTextUrl")
			{
				Flags = (MultipleValues | Queryable | Scoped | KeepDuplicates | SafeForAnonymous)
			},
			new Property(394, "Colleagues")
			{
				Flags = (Queryable | Scoped | MultipleValues | SafeForAnonymous)
			},
			new Property(395, "PrivateColleagues")
			{
				Flags = (MultipleValues | Queryable | Scoped | SafeForAnonymous)
			},
			new Property(396, "OrgParentNames")
			{
				Flags = (Retrievable | MultipleValues | Queryable | Scoped | SafeForAnonymous)
			},
			new Property(397, "OrgParentUrls")
			{
				Flags = (Retrievable | MultipleValues | Queryable | Scoped | UseAAMapping | SafeForAnonymous)
			},
			new Property(398, "OriginalPath")
			{
				Flags = (Retrievable | UseAAMapping | SafeForAnonymous | RespectPriority),
				Aliases = new string[1] { "url" }
			},
			new Property(399, "SitePath")
			{
				Flags = (Queryable | Retrievable | MultipleValues | UseAAMapping | NoWordBreaker | SafeForAnonymous)
			},
			new Property(501, "anchortextcomplete")
			{
				Flags = (IsReadOnly | Queryable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "link"
			},
			new Property(503, "charset")
			{
				Flags = (Queryable | Scoped | Retrievable | SafeForAnonymous)
			},
			new Property(505, "companies")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | Sortable | MultipleValues | IsReadOnly | NoWordBreaker | SafeForAnonymous)
			},
			new Property(509, "docacl")
			{
				Flags = (Queryable | Scoped | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "security",
				MaxIndexSize = 2097152
			},
			new Property(510, "docaclmeta")
			{
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = (3 | NoWordBreaker),
				UpdateGroup = "security"
			},
			new Property(511, "docrank")
			{
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "link"
			},
			new Property(512, "docvector")
			{
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(513, "domain")
			{
				Flags = (Queryable | Scoped | Retrievable | SafeForAnonymous)
			},
			new Property(516, "hwboost")
			{
				Flags = (Queryable | Scoped | Sortable | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(517, "language")
			{
				Flags = (Queryable | Scoped | Retrievable | NoWordBreaker | SafeForAnonymous)
			},
			new Property(518, "languages")
			{
				Flags = (Queryable | Scoped | Retrievable | MultipleValues | Refinable | NoWordBreaker | SafeForAnonymous)
			},
			new Property(519, "LastAnalyticsUpdateTime")
			{
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.DateTime,
				UpdateGroup = "usage"
			},
			new Property(524, "processingtime")
			{
				Flags = (Queryable | Scoped | Retrievable | Sortable | SafeForAnonymous),
				Type = ManagedDataType.DateTime
			},
			new Property(525, "recommendedfor")
			{
				Flags = (Queryable | Scoped | Sortable | Refinable | MultipleValues | UseAAMapping | NoWordBreaker | URLNormalization | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(527, "RecsClickedLifeTime")
			{
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "usage"
			},
			new Property(528, "RecsClickedRecent")
			{
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "usage"
			},
			new Property(533, "siterank")
			{
				Flags = (Sortable | NoDelete | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "link"
			},
			new Property(534, "teaser")
			{
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(535, "tld")
			{
				Flags = (Queryable | Scoped | Retrievable | SafeForAnonymous)
			},
			new Property(537, "urlkeywords")
			{
				Flags = (Queryable | Scoped | Searchable | SafeForAnonymous),
				FullTextWeightGroup = 4
			},
			new Property(538, "urls")
			{
				Flags = (Queryable | Scoped | Retrievable | MultipleValues | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "link"
			},
			new Property(539, "ViewsLifeTimeUniqueUsers")
			{
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "usage"
			},
			new Property(540, "ViewsLifeTime")
			{
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "usage"
			},
			new Property(541, "ViewsRecent")
			{
				Flags = (Retrievable | Sortable | Queryable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "usage"
			},
			new Property(542, "CCAMetadata")
			{
				Flags = (Retrievable | NoWordBreaker | SafeForAnonymous)
			},
			new Property(543, "ViewsLast1Days")
			{
				Type = ManagedDataType.Integer,
				IndexOptions = 3,
				Flags = (Retrievable | SafeForAnonymous),
				UpdateGroup = "usage"
			},
			new Property(544, "ViewsLast2Days")
			{
				Type = ManagedDataType.Integer,
				IndexOptions = 3,
				Flags = (Retrievable | SafeForAnonymous),
				UpdateGroup = "usage"
			},
			new Property(545, "ViewsLast3Days")
			{
				Type = ManagedDataType.Integer,
				IndexOptions = 3,
				Flags = (Retrievable | SafeForAnonymous),
				UpdateGroup = "usage"
			},
			new Property(546, "ViewsLast4Days")
			{
				Type = ManagedDataType.Integer,
				IndexOptions = 3,
				Flags = (Retrievable | SafeForAnonymous),
				UpdateGroup = "usage"
			},
			new Property(547, "ViewsLast5Days")
			{
				Type = ManagedDataType.Integer,
				IndexOptions = 3,
				Flags = (Retrievable | SafeForAnonymous),
				UpdateGroup = "usage"
			},
			new Property(548, "ViewsLast6Days")
			{
				Type = ManagedDataType.Integer,
				IndexOptions = 3,
				Flags = (Retrievable | SafeForAnonymous),
				UpdateGroup = "usage"
			},
			new Property(549, "ViewsLast7Days")
			{
				Type = ManagedDataType.Integer,
				IndexOptions = 3,
				Flags = (Retrievable | SafeForAnonymous),
				UpdateGroup = "usage"
			},
			new Property(550, "ManagedProperties")
			{
				Description = "Tracking all managed properties in use for each document",
				Flags = (Refinable | MultipleValues),
				MaxResultSize = 2097152,
				MaxNumberOfValues = int.MaxValue
			},
			new Property(551, "owsmetadatafacetinfo")
			{
				Flags = (Queryable | Scoped | Refinable | Retrievable)
			},
			new Property(553, "owstaxidmetadataalltagsinfo")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | MultipleValues)
			},
			new Property(554, "Tags")
			{
				Flags = (Retrievable | Refinable | Queryable | Scoped | MultipleValues)
			},
			new Property(555, "ViewsRecentUniqueUsers")
			{
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "usage"
			},
			new Property(556, "UsageEvent4LifeTime")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(557, "UsageEvent4Recent")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(558, "UsageEvent5LifeTime")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(559, "UsageEvent5Recent")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(560, "UsageEvent6LifeTime")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(561, "UsageEvent6Recent")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(562, "UsageEvent7LifeTime")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(563, "UsageEvent7Recent")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(564, "UsageEvent8LifeTime")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(565, "UsageEvent8Recent")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(566, "UsageEvent9LifeTime")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(567, "UsageEvent9Recent")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(568, "UsageEvent10LifeTime")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(569, "UsageEvent10Recent")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(570, "UsageEvent11LifeTime")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(580, "UsageEvent11Recent")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(581, "UsageEvent12LifeTime")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(582, "UsageEvent12Recent")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(583, "ViewsLast1DaysUniqueUsers")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(584, "ViewsLast2DaysUniqueUsers")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(585, "ViewsLast3DaysUniqueUsers")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(586, "ViewsLast4DaysUniqueUsers")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(587, "ViewsLast5DaysUniqueUsers")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(588, "ViewsLast6DaysUniqueUsers")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(589, "ViewsLast7DaysUniqueUsers")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(590, "ViewsLastMonths1Unique")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(591, "ViewsLastMonths2Unique")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(592, "ViewsLastMonths3Unique")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(593, "PhoneNumber")
			{
				Flags = (Retrievable | Queryable | MultipleValues | SafeForAnonymous)
			},
			new Property(594, "policyacl")
			{
				Flags = (Queryable | Scoped | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "security"
			},
			new Property(595, "policyacl2")
			{
				Flags = (Queryable | Scoped | SafeForAnonymous),
				IndexOptions = 3
			},
			new Property(600, "SiteLogo")
			{
				Flags = (Retrievable | UseAAMapping | SafeForAnonymous)
			},
			new Property(603, "DisplayAuthor")
			{
				Flags = (Refinable | Queryable | Scoped | Retrievable | MultipleValues)
			},
			new Property(604, "DocumentSignature")
			{
				Flags = (Queryable | Scoped | Sortable | Retrievable | MultipleValues | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(605, "DocumentSummary")
			{
				Type = ManagedDataType.Binary,
				Flags = (Retrievable | IsReadOnly | NoDelete | SafeForAnonymous)
			},
			new Property(606, "DocumentSummarySize")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | IsReadOnly | NoDelete | SafeForAnonymous)
			},
			new Property(607, "FirstLevelColleagues")
			{
				Flags = (Queryable | Scoped | Retrievable | MultipleValues | SafeForAnonymous),
				UpdateGroup = "people",
				MaxResultSize = 131072
			},
			new Property(608, "SecondLevelColleagues")
			{
				Flags = (Queryable | Scoped | Retrievable | MultipleValues | SafeForAnonymous),
				UpdateGroup = "people",
				MaxResultSize = 131072
			},
			new Property(609, "ViewsLastMonths1")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(610, "ViewsLastMonths2")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(611, "ViewsLastMonths3")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(612, "FirstLevelMutualFollowings")
			{
				Flags = (Queryable | Scoped | Retrievable | MultipleValues | SafeForAnonymous),
				UpdateGroup = "people",
				MaxResultSize = 131072
			},
			new Property(613, "NumItemsInCollection")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(614, "QueryTerms")
			{
				Flags = (Retrievable | MultipleValues | SafeForAnonymous)
			},
			new Property(615, "Rating")
			{
				Flags = (Retrievable | SafeForAnonymous),
				Type = ManagedDataType.Double
			},
			new Property(616, "SectionIndexes")
			{
				Flags = (Retrievable | MultipleValues | SafeForAnonymous)
			},
			new Property(617, "SectionNames")
			{
				Flags = (Retrievable | MultipleValues | SafeForAnonymous)
			},
			new Property(618, "SiteDescription")
			{
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(619, "SiteMembers")
			{
				Flags = (Retrievable | MultipleValues | SafeForAnonymous)
			},
			new Property(620, "SiteOwners")
			{
				Flags = (Retrievable | MultipleValues | SafeForAnonymous)
			},
			new Property(621, "SitemapPriority")
			{
				Flags = (Retrievable | SafeForAnonymous),
				Type = ManagedDataType.Double
			},
			new Property(622, "SitemapChangeFrequency")
			{
				Flags = (Retrievable | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(623, "UsageEvent1LifeTime")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(624, "UsageEvent1Recent")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(625, "RobotsNoIndex")
			{
				Flags = (Queryable | SafeForAnonymous),
				Type = ManagedDataType.YesNo
			},
			new Property(626, "UsageEvent2LifeTime")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(627, "UsageEvent2Recent")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(629, "UsageEvent3LifeTime")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(630, "UsageEvent3Recent")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(631, "ContentTypeId")
			{
				Flags = (Queryable | Refinable | Retrievable | SafeForAnonymous)
			},
			new Property(632, "PeopleInMedia")
			{
				Flags = (Queryable | Refinable | Retrievable | MultipleValues | SafeForAnonymous)
			},
			new Property(633, "MediaDuration")
			{
				Type = ManagedDataType.Integer,
				Flags = (Queryable | Refinable | Retrievable | SafeForAnonymous)
			},
			new Property(634, "DefaultEncodingURL")
			{
				Flags = (Retrievable | UseAAMapping | SafeForAnonymous)
			},
			new Property(635, "ExternalMediaURL")
			{
				Flags = (Retrievable | UseAAMapping | SafeForAnonymous)
			},
			new Property(636, "IsMyDocuments")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Queryable | Retrievable | SafeForAnonymous),
				Description = "Indicates whether an item is part of the My Documents library"
			},
			new Property(637, "SharedWithInternal")
			{
				Flags = (Retrievable | Queryable | MultipleValues | Refinable | SafeForAnonymous),
				Description = "List of users/groups an item has been shared with"
			},
			new Property(638, "UsageAnalyticsId")
			{
				Flags = (Retrievable | Queryable | RespectPriority | SafeForAnonymous),
				Description = "Used by Item catalog and item catalog front-end to figure out which item id to use to create recommendations"
			},
			new Property(639, "People")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | MultipleValues | NoDelete)
			},
			new Property(640, "ListItemID")
			{
				Flags = (Retrievable | Queryable | SafeForAnonymous)
			},
			new Property(641, "ListID")
			{
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(642, "UserEncodingURL")
			{
				Flags = (Retrievable | UseAAMapping | SafeForAnonymous)
			},
			new Property(643, "acronym")
			{
				Flags = (Retrievable | NoDelete | SafeForAnonymous)
			},
			new Property(644, "acronymexpansion")
			{
				Flags = (Retrievable | NoDelete | SafeForAnonymous)
			},
			new Property(645, "def")
			{
				Flags = (Retrievable | NoDelete | SafeForAnonymous)
			},
			new Property(646, "definitioncontent")
			{
				Flags = (Retrievable | NoDelete | SafeForAnonymous)
			},
			new Property(647, "Genre")
			{
				Flags = (Queryable | Scoped | Retrievable | NoDelete | SafeForAnonymous)
			},
			new Property(648, "fcocount")
			{
				Flags = (Retrievable | NoDelete | MappingDisallowed | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(649, "deeplinks")
			{
				Flags = (Retrievable | Queryable | NoDelete | UseAAMapping | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "link"
			},
			new Property(650, "importance")
			{
				Flags = (Retrievable | Sortable | Queryable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "link"
			},
			new Property(651, "QLogSiteClicks")
			{
				Flags = (IsReadOnly | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "link"
			},
			new Property(652, "QLogSiteSkips")
			{
				Flags = (IsReadOnly | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "link"
			},
			new Property(653, "QLogSiteLastClicks")
			{
				Flags = (IsReadOnly | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "link"
			},
			new Property(654, "SpellingTerms")
			{
				Flags = (IsReadOnly | Searchable | SafeForAnonymous),
				IndexOptions = 3,
				FullTextIndex = "SpTermsIdx",
				TokenNormalization = false
			},
			new Property(656, "PeopleKeywords")
			{
				Flags = (Retrievable | Queryable | Scoped | Refinable | MultipleValues | SafeForAnonymous)
			},
			new Property(657, "EventRate")
			{
				Type = ManagedDataType.Double,
				Flags = (Sortable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(658, "acronymaggre")
			{
				Flags = (Queryable | Scoped | Retrievable | Searchable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "link"
			},
			new Property(659, "acronymexpansionaggre")
			{
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "link"
			},
			new Property(660, "defaggre")
			{
				Flags = (Queryable | Scoped | Retrievable | Searchable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "link"
			},
			new Property(661, "definitioncontentaggre")
			{
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "link"
			},
			new Property(662, "WordCustomRefiner1")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | Sortable | MultipleValues | IsReadOnly | NoWordBreaker | SafeForAnonymous)
			},
			new Property(663, "WordCustomRefiner2")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | Sortable | MultipleValues | IsReadOnly | NoWordBreaker | SafeForAnonymous)
			},
			new Property(664, "WordCustomRefiner3")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | Sortable | MultipleValues | IsReadOnly | NoWordBreaker | SafeForAnonymous)
			},
			new Property(665, "WordCustomRefiner4")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | Sortable | MultipleValues | IsReadOnly | NoWordBreaker | SafeForAnonymous)
			},
			new Property(666, "WordCustomRefiner5")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | Sortable | MultipleValues | IsReadOnly | NoWordBreaker | SafeForAnonymous)
			},
			new Property(667, "WordExactCustomRefiner")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | Sortable | MultipleValues | IsReadOnly | NoWordBreaker | SafeForAnonymous)
			},
			new Property(668, "WordPartCustomRefiner1")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | Sortable | MultipleValues | IsReadOnly | NoWordBreaker | SafeForAnonymous)
			},
			new Property(669, "WordPartCustomRefiner2")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | Sortable | MultipleValues | IsReadOnly | NoWordBreaker | SafeForAnonymous)
			},
			new Property(670, "WordPartCustomRefiner3")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | Sortable | MultipleValues | IsReadOnly | NoWordBreaker | SafeForAnonymous)
			},
			new Property(671, "WordPartCustomRefiner4")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | Sortable | MultipleValues | IsReadOnly | NoWordBreaker | SafeForAnonymous)
			},
			new Property(672, "WordPartCustomRefiner5")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | Sortable | MultipleValues | IsReadOnly | NoWordBreaker | SafeForAnonymous)
			},
			new Property(673, "WordPartExactCustomRefiner")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | Sortable | MultipleValues | IsReadOnly | NoWordBreaker | SafeForAnonymous)
			},
			new Property(674, "IsPartiallyProcessed")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Hidden | Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(676, "FullPostBody")
			{
				Flags = (Retrievable | SafeForAnonymous),
				Description = "Contains the full body of a MicroBlog post"
			},
			new Property(677, "MicroBlogType")
			{
				Type = ManagedDataType.Integer,
				Flags = (Queryable | Retrievable | SafeForAnonymous),
				Description = "Indicates the type of a MicroBlog Post (root post, reply post, etc.)"
			},
			new Property(678, "ReplyCount")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous),
				Description = "Number of replies to this MicroBlog item"
			},
			new Property(679, "LikesCount")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous),
				Description = "Number of people who liked this MicroBlog item"
			},
			new Property(680, "RootPostOwnerID")
			{
				Flags = (Retrievable | Queryable),
				Description = "Full alias of the author of the root post of this post"
			},
			new Property(681, "RootPostID")
			{
				Flags = (Retrievable | Queryable | SafeForAnonymous),
				Description = "ID (place in list) of the root post of this post"
			},
			new Property(682, "AttachmentType")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Refinable | Queryable | SafeForAnonymous),
				Description = "The type of attachment on this MicroBlog Post"
			},
			new Property(683, "AttachmentURI")
			{
				Flags = (Retrievable | UseAAMapping | SafeForAnonymous),
				Description = "URI of attachment on this MicroBlog Post"
			},
			new Property(684, "AttachmentDescription")
			{
				Flags = (Retrievable | SafeForAnonymous),
				Description = "Description of attachment on this MicroBlog Post"
			},
			new Property(685, "RootPostUniqueID")
			{
				Flags = (Retrievable | Queryable | SafeForAnonymous)
			},
			new Property(686, "PostAuthor")
			{
				Flags = (Refinable | Queryable | Scoped | Retrievable | SafeForAnonymous),
				Description = "Username of author of post (replaces System with logical alternatives)"
			},
			new Property(688, "EduEntityId")
			{
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(689, "EduAssignmentCategory")
			{
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(690, "EduAssignmentFormat")
			{
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(691, "EduMaximumScore")
			{
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(692, "DMSDocAccessRight")
			{
				Flags = (Queryable | Retrievable | Sortable | SafeForAnonymous)
			},
			new Property(693, "DMSLeaseTerm")
			{
				Flags = (Searchable | Retrievable | SafeForAnonymous)
			},
			new Property(694, "DMSDocTitle")
			{
				Flags = (Searchable | Queryable | Retrievable | Sortable | SafeForAnonymous)
			},
			new Property(695, "DMSDocAuthor")
			{
				Flags = (Searchable | Queryable | Retrievable | Sortable | Refinable | SafeForAnonymous)
			},
			new Property(696, "IsPublishingCatalog")
			{
				Flags = (Retrievable | Queryable | SafeForAnonymous),
				Description = "Property indicating whether a library is a content catalog"
			},
			new Property(697, "PublishingCatalogSettings")
			{
				Flags = (Retrievable | SafeForAnonymous),
				Description = "Property containing content catalog configuration information"
			},
			new Property(698, "ListUrl")
			{
				Flags = (Retrievable | Queryable | SafeForAnonymous),
				Description = "Property containing rootfolder Url for a list"
			},
			new Property(699, "ServerRedirectedEmbedURL")
			{
				Flags = (Retrievable | UseAAMapping | SafeForAnonymous)
			},
			new Property(700, "ServerRedirectedPreviewURL")
			{
				Flags = (Retrievable | UseAAMapping | SafeForAnonymous)
			},
			new Property(701, "UniqueID")
			{
				Flags = (Retrievable | Queryable | NoWordBreaker | SafeForAnonymous | RespectPriority),
				IndexOptions = 3
			},
			new Property(702, "CombinedUserProfileNames")
			{
				Flags = (Refinable | Queryable | SafeForAnonymous),
				RefinerConfiguration = new RefinerConfiguration
				{
					Type = RefinerType.Latent,
					CutoffMaxBuckets = 1000000
				}
			},
			new Property(703, "SiteClosed")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Queryable | SafeForAnonymous)
			},
			new Property(704, "SPContentType")
			{
				Flags = (Refinable | Queryable | SafeForAnonymous)
			},
			new Property(705, "ProductCatalogGroupNumberOWSTEXT")
			{
				Flags = (Sortable | Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(706, "IsContainer")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(707, "UsageEventItemId")
			{
				Flags = (Refinable | Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(708, "PublishingImage")
			{
				Flags = (Retrievable | UseAAMapping | SafeForAnonymous)
			},
			new Property(709, "ProfileName")
			{
				Flags = (Queryable | Scoped | SafeForAnonymous)
			},
			new Property(710, "ProfileExpertise")
			{
				Flags = (Queryable | Scoped | SafeForAnonymous)
			},
			new Property(711, "IsReport")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Queryable | Retrievable | Searchable | SafeForAnonymous),
				Description = "Is the item a report?",
				TokenNormalization = false
			},
			new Property(712, "IsData")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Queryable | Retrievable | Searchable | SafeForAnonymous),
				Description = "Is the item a data source?",
				TokenNormalization = false
			},
			new Property(713, "owstaxIdProductCatalogItemCategory")
			{
				Flags = (Searchable | Queryable | Retrievable | MultipleValues | Refinable | Scoped | SafeForAnonymous)
			},
			new Property(714, "ItemCategoryText")
			{
				Flags = (Searchable | SafeForAnonymous),
				FullTextWeightGroup = 15
			},
			new Property(715, "Text1")
			{
				Flags = (Searchable | SafeForAnonymous),
				FullTextIndex = "FullTextIndex1",
				FullTextWeightGroup = 1
			},
			new Property(716, "Text2")
			{
				Flags = (Searchable | SafeForAnonymous),
				FullTextIndex = "FullTextIndex2",
				FullTextWeightGroup = 1
			},
			new Property(717, "Text3")
			{
				Flags = (Searchable | SafeForAnonymous),
				FullTextIndex = "FullTextIndex3",
				FullTextWeightGroup = 1
			},
			new Property(718, "SPVersion")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(719, "WebTemplate")
			{
				Flags = (Queryable | Refinable | Retrievable | SafeForAnonymous)
			},
			new Property(720, "FollowRecommendedFor")
			{
				Flags = (Queryable | Scoped | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "link"
			},
			new Property(721, "SiteNumFollowers")
			{
				Flags = (Retrievable | Sortable | SafeForAnonymous),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "link"
			},
			new Property(722, "VideoSetRenditionsInfo")
			{
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(730, "FallbackLanguage")
			{
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(732, "AverageRating")
			{
				Type = ManagedDataType.Decimal,
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(733, "RatingCount")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(734, "AuthorOWSUSER")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable)
			},
			new Property(735, "BodyOWSMTXT")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | SafeForAnonymous),
				MaxResultSize = 2097152
			},
			new Property(736, "CreatedOWSDATE")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(737, "EditorOWSUSER")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable)
			},
			new Property(738, "ExpiresOWSDATE")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(739, "ModifiedOWSDATE")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(740, "PublishingContactOWSUSER")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable)
			},
			new Property(741, "PublishingIsFurlPageOWSBOOL")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(742, "PublishingPageContentOWSHTML")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | SafeForAnonymous),
				MaxResultSize = 2097152
			},
			new Property(743, "PublishingPageLayoutOWSURLH")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(744, "RobotsNoIndexOWSBOOL")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(745, "SBWPageContent1OWSHTML")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | SafeForAnonymous),
				MaxResultSize = 2097152
			},
			new Property(746, "SitemapChangeFrequencyOWSCHCS")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(747, "UIVersionStringOWSTEXT")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(748, "WikiFieldOWSMTXT")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | SafeForAnonymous),
				MaxResultSize = 2097152
			},
			new Property(749, "CommunityMembersCount")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous)
			},
			new Property(750, "CommunityTopicsCount")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous)
			},
			new Property(751, "CommunityRepliesCount")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | Sortable | SafeForAnonymous)
			},
			new Property(752, "DiscussionBestAnswerID")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(753, "DiscussionPost")
			{
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(754, "DiscussionCategory")
			{
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(755, "DiscussionLikesCount")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(756, "encoding")
			{
				Flags = (IsReadOnly | Retrievable | SafeForAnonymous)
			},
			new Property(757, "languageHint")
			{
				Flags = (IsReadOnly | Retrievable | SafeForAnonymous)
			},
			new Property(758, "ViewCountLifetime")
			{
				Flags = (SearchAdminUtils.IsSpo() ? (Retrievable | NoDelete) : (Retrievable | NoDelete | Hidden)),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "lowlatency"
			},
			new Property(759, "LikeCountLifetime")
			{
				Flags = (SearchAdminUtils.IsSpo() ? (Retrievable | NoDelete) : (Retrievable | NoDelete | Hidden)),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "lowlatency"
			},
			new Property(760, "CommentCountLifetime")
			{
				Flags = (SearchAdminUtils.IsSpo() ? (Retrievable | NoDelete) : (Retrievable | NoDelete | Hidden)),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "lowlatency"
			},
			new Property(761, "ShareCountLifetime")
			{
				Flags = (SearchAdminUtils.IsSpo() ? (Retrievable | NoDelete) : (Retrievable | NoDelete | Hidden)),
				IndexOptions = 3,
				Type = ManagedDataType.Integer,
				UpdateGroup = "lowlatency"
			},
			new Property(762, "DocumentPreviewMetadata")
			{
				Flags = (SearchAdminUtils.IsSpo() ? (Retrievable | NoDelete) : (Retrievable | NoDelete | Hidden)),
				IndexOptions = 3,
				Type = ManagedDataType.Text,
				UpdateGroup = "docpreview"
			},
			new Property(763, "ClassificationLastScan")
			{
				Flags = (IsReadOnly | Queryable | Retrievable | Refinable | Sortable | MappingDisallowed),
				Type = ManagedDataType.DateTime,
				Aliases = new string[1] { "LastSensitiveContentScan" }
			},
			new Property(764, "ClassificationType")
			{
				Flags = (IsReadOnly | Queryable | Retrievable | Refinable | MappingDisallowed | MultipleValues | NoWordBreaker),
				Type = ManagedDataType.Text,
				Aliases = new string[1] { "SensitiveType" }
			},
			new Property(765, "ClassificationCount")
			{
				Flags = (IsReadOnly | Queryable | Retrievable | MappingDisallowed | MultipleValues),
				Type = ManagedDataType.Integer,
				Aliases = new string[52]
				{
					"SensitiveMatchCount", "ClassificationCountCreditCardNumber", "ClassificationCountEUDebitCardNumber", "ClassificationCountUSSocialSecurityNumberSSN", "ClassificationCountUSIndividualTaxpayerIdentificationNumberITIN", "ClassificationCountCanadaSocialInsuranceNumber", "ClassificationCountUKNationalInsuranceNumberNINO", "ClassificationCountUKDriversLicenseNumber", "ClassificationCountGermanDriversLicenseNumber", "ClassificationCountGermanPassportNumber",
					"ClassificationCountUKNationalHealthServiceNumber", "ClassificationCountFranceSocialSecurityNumberINSEE", "ClassificationCountFranceDriversLicenseNumber", "ClassificationCountCanadaDriversLicenseNumber", "ClassificationCountUSDriversLicenseNumber", "ClassificationCountJapanDriversLicenseNumber", "ClassificationCountJapanResidentRegistrationNumber", "ClassificationCountJapanSocialInsuranceNumberSIN", "ClassificationCountJapanPassportNumber", "ClassificationCountJapanBankAccountNumber",
					"ClassificationCountFrancePassportNumber", "ClassificationCountUSUKPassportNumber", "ClassificationCountSWIFTCode", "ClassificationCountUSBankAccountNumber", "ClassificationCountABARoutingNumber", "ClassificationCountDrugEnforcementAgencyDEANumber", "ClassificationCountAustraliaMedicalAccountNumber", "ClassificationCountAustraliaTaxFileNumber", "ClassificationCountIsraelNationalID", "ClassificationCountNewZealandMinistryofHealthNumber",
					"ClassificationCountSpainSocialSecurityNumberSSN", "ClassificationCountSwedenNationalID", "ClassificationCountAustraliaBankAccountNumber", "ClassificationCountAustraliaDriversLicenseNumber", "ClassificationCountAustraliaPassportNumber", "ClassificationCountCanadaBankAccountNumber", "ClassificationCountCanadaPassportNumber", "ClassificationCountCanadaPersonalHealthIdentificationNumberPHIN", "ClassificationCountCanadaHealthServiceNumber", "ClassificationCountFranceNationalIDCardCNI",
					"ClassificationCountIPAddress", "ClassificationCountInternationalBankingAccountNumberIBAN", "ClassificationCountIsraelBankAccountNumber", "ClassificationCountItalyDriversLicenseNumber", "ClassificationCountSaudiArabiaNationalID", "ClassificationCountSwedenPassportNumber", "ClassificationCountUKElectoralRollNumber", "ClassificationCountFinlandNationalID", "ClassificationCountTaiwanNationalID", "ClassificationCountPolandNationalIDPESEL",
					"ClassificationCountPolandIdentityCard", "ClassificationCountPolandPassport"
				}
			},
			new Property(766, "ClassificationConfidence")
			{
				Flags = (IsReadOnly | Queryable | Retrievable | MappingDisallowed | MultipleValues),
				Type = ManagedDataType.Integer,
				Aliases = new string[52]
				{
					"SensitiveMatchConfidence", "ClassificationConfidenceCreditCardNumber", "ClassificationConfidenceEUDebitCardNumber", "ClassificationConfidenceUSSocialSecurityNumberSSN", "ClassificationConfidenceUSIndividualTaxpayerIdentificationNumberITIN", "ClassificationConfidenceCanadaSocialInsuranceNumber", "ClassificationConfidenceUKNationalInsuranceNumberNINO", "ClassificationConfidenceUKDriversLicenseNumber", "ClassificationConfidenceGermanDriversLicenseNumber", "ClassificationConfidenceGermanPassportNumber",
					"ClassificationConfidenceUKNationalHealthServiceNumber", "ClassificationConfidenceFranceSocialSecurityNumberINSEE", "ClassificationConfidenceFranceDriversLicenseNumber", "ClassificationConfidenceCanadaDriversLicenseNumber", "ClassificationConfidenceUSDriversLicenseNumber", "ClassificationConfidenceJapanDriversLicenseNumber", "ClassificationConfidenceJapanResidentRegistrationNumber", "ClassificationConfidenceJapanSocialInsuranceNumberSIN", "ClassificationConfidenceJapanPassportNumber", "ClassificationConfidenceJapanBankAccountNumber",
					"ClassificationConfidenceFrancePassportNumber", "ClassificationConfidenceUSUKPassportNumber", "ClassificationConfidenceSWIFTCode", "ClassificationConfidenceUSBankAccountNumber", "ClassificationConfidenceABARoutingNumber", "ClassificationConfidenceDrugEnforcementAgencyDEANumber", "ClassificationConfidenceAustraliaMedicalAccountNumber", "ClassificationConfidenceAustraliaTaxFileNumber", "ClassificationConfidenceIsraelNationalID", "ClassificationConfidenceNewZealandMinistryofHealthNumber",
					"ClassificationConfidenceSpainSocialSecurityNumberSSN", "ClassificationConfidenceSwedenNationalID", "ClassificationConfidenceAustraliaBankAccountNumber", "ClassificationConfidenceAustraliaDriversLicenseNumber", "ClassificationConfidenceAustraliaPassportNumber", "ClassificationConfidenceCanadaBankAccountNumber", "ClassificationConfidenceCanadaPassportNumber", "ClassificationConfidenceCanadaPersonalHealthIdentificationNumberPHIN", "ClassificationConfidenceCanadaHealthServiceNumber", "ClassificationConfidenceFranceNationalIDCardCNI",
					"ClassificationConfidenceIPAddress", "ClassificationConfidenceInternationalBankingAccountNumberIBAN", "ClassificationConfidenceIsraelBankAccountNumber", "ClassificationConfidenceItalyDriversLicenseNumber", "ClassificationConfidenceSaudiArabiaNationalID", "ClassificationConfidenceSwedenPassportNumber", "ClassificationConfidenceUKElectoralRollNumber", "ClassificationConfidenceFinlandNationalID", "ClassificationConfidenceTaiwanNationalID", "ClassificationConfidencePolandNationalIDPESEL",
					"ClassificationConfidencePolandIdentityCard", "ClassificationConfidencePolandPassport"
				}
			},
			new Property(767, "CrawledProperties")
			{
				Description = "Tracking all crawled properties in use for each document",
				Flags = (Refinable | MultipleValues | Hidden),
				MaxResultSize = 2097152,
				MaxNumberOfValues = int.MaxValue
			},
			new Property(768, "owstaxIdVideoPortalItemCategory")
			{
				Flags = (Searchable | Queryable | Retrievable | Refinable | MultipleValues | Scoped)
			},
			new Property(769, "AnalyticsPath")
			{
				Flags = (Retrievable | Queryable | Scoped | NoWordBreaker | SafeForAnonymous),
				IndexOptions = 3,
				UpdateGroup = "usage"
			},
			new Property(770, "VideoProcessingStatus")
			{
				Flags = (Queryable | Retrievable | Scoped | SafeForAnonymous),
				IndexOptions = 3
			},
			new Property(771, "SPWebUrl")
			{
				Type = ManagedDataType.Text,
				Flags = (IsReadOnly | Retrievable | SafeForAnonymous)
			},
			new Property(772, "OfficeGraphEnabled")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(773, "SPS-RecipientTypeDetails")
			{
				Type = ManagedDataType.Integer,
				Flags = (Queryable | Retrievable | Scoped | SafeForAnonymous)
			},
			new Property(774, "SPS-HideFromAddressLists")
			{
				Type = ManagedDataType.Integer,
				Flags = (Queryable | Retrievable | Scoped | SafeForAnonymous)
			},
			new Property(775, "SPS-UserType")
			{
				Type = ManagedDataType.Integer,
				Flags = (Queryable | Retrievable | Scoped | SafeForAnonymous)
			},
			new Property(776, "ItemCategory")
			{
				Flags = (Queryable | Retrievable | Scoped | SafeForAnonymous | NoWordBreaker),
				IndexOptions = 3
			},
			new Property(777, "ChannelVersion")
			{
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3
			},
			new Property(778, "TileColor")
			{
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3
			},
			new Property(779, "SpotlightVideos")
			{
				Flags = (Retrievable | SafeForAnonymous),
				IndexOptions = 3
			},
			new Property(780, "ProgID")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | Queryable | SafeForAnonymous)
			},
			new Property(781, "SiteTemplate")
			{
				Flags = (Queryable | Retrievable | Refinable | Sortable | NoWordBreaker),
				Type = ManagedDataType.Text
			},
			new Property(782, "SiteTemplateId")
			{
				Flags = (Queryable | Retrievable | Refinable | Sortable),
				Type = ManagedDataType.Integer
			},
			new Property(783, "SiteGroup")
			{
				Flags = (IsReadOnly | Queryable | Retrievable | MappingDisallowed | MultipleValues | NoWordBreaker),
				Type = ManagedDataType.Text
			},
			new Property(784, "IRMProtected")
			{
				Flags = (Queryable | Retrievable | Refinable | Sortable),
				Type = ManagedDataType.YesNo
			},
			new Property(785, "IRMTemplateName")
			{
				Flags = (Queryable | Retrievable | Refinable | Sortable | NoWordBreaker),
				Type = ManagedDataType.Text
			},
			new Property(786, "Restricted")
			{
				Flags = (Queryable | Retrievable | Refinable | Sortable),
				Type = ManagedDataType.YesNo
			},
			new Property(787, "ViewableByExternalUsers")
			{
				Flags = (Queryable | Retrievable | Refinable | Sortable),
				Type = ManagedDataType.YesNo,
				IndexOptions = 3,
				UpdateGroup = "security"
			},
			new Property(788, "ViewableByAnonymousUsers")
			{
				Flags = (Queryable | Retrievable | Refinable | Sortable),
				Type = ManagedDataType.YesNo,
				IndexOptions = 3,
				UpdateGroup = "security"
			},
			new Property(789, "PolicyTags")
			{
				Flags = (Queryable | MultipleValues | MappingDisallowed | IsReadOnly | Retrievable),
				Type = ManagedDataType.Integer
			},
			new Property(790, "LinkingUrl")
			{
				Flags = (Retrievable | Queryable | NoWordBreaker | Scoped | UseAAMapping | SafeForAnonymous)
			},
			new Property(791, "AADObjectID")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | SafeForAnonymous | NoWordBreaker | Sortable),
				Description = "The GUID that represents the global identifier from MSODS"
			},
			new Property(792, "DlcDocId")
			{
				Flags = (Queryable | Scoped | Retrievable | SafeForAnonymous)
			},
			new Property(793, "SharedWithDetails")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | NoWordBreaker),
				Description = "JSON blob that represents the shared with details info",
				MaxResultSize = 2097152
			},
			new Property(794, "HideFromDelve")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Queryable | NoDelete | IsReadOnly),
				Description = "Property to identify content that should not be shown in Delve"
			},
			new Property(795, "WebApplicationId")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous)
			},
			new Property(796, "LastSharedByUser")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | Scoped | NoWordBreaker),
				Description = "Property to identify the last sharer info"
			},
			new Property(797, "LastSharedByTime")
			{
				Type = ManagedDataType.DateTime,
				Flags = (Retrievable | Scoped),
				Description = "Property to identify the last sharing time info"
			},
			new Property(798, "ParentId")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | NoWordBreaker)
			},
			new Property(799, "PageTags")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | MultipleValues)
			},
			new Property(800, "PageLevel")
			{
				Type = ManagedDataType.Text,
				Flags = Retrievable
			},
			new Property(801, "PageAuthorInitials")
			{
				Type = ManagedDataType.Text,
				Flags = Retrievable
			},
			new Property(802, "PageLastModifierInitials")
			{
				Type = ManagedDataType.Text,
				Flags = Retrievable
			},
			new Property(803, "SectionColor")
			{
				Type = ManagedDataType.Text,
				Flags = Retrievable
			},
			new Property(804, "IsInRecycleBin")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Queryable | Retrievable)
			},
			new Property(805, "IsOneNotePage")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Queryable | Retrievable)
			},
			new Property(806, "CreatedById")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | NoWordBreaker)
			},
			new Property(807, "ModifiedById")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | NoWordBreaker)
			},
			new Property(808, "WebUrl")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | UseAAMapping)
			},
			new Property(809, "ClientUrl")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | UseAAMapping)
			},
			new Property(810, "PageAppId")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | NoWordBreaker)
			},
			new Property(811, "PageID")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | NoWordBreaker)
			},
			new Property(812, "HtmlFileType")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable)
			},
			new Property(813, "ContentDatabaseId")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous)
			},
			new Property(814, "SharedWithUsersOWSUSER")
			{
				Flags = (Retrievable | Queryable | SafeForAnonymous),
				MaxIndexSize = 2097152
			},
			new Property(815, "STSHashtagsCollection")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | Queryable | Searchable | NoWordBreaker | IsReadOnly | MultipleValues | SafeForAnonymous | MappingDisallowed | Hidden),
				Description = "Multi-lookup of hash tags",
				MaxResultSize = 2097152,
				FullTextWeightGroup = 14
			},
			new Property(816, "ComplianceTag")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | Refinable | Sortable),
				Description = "Property to identify the compliance tag for tag based hold rentention policy"
			},
			new Property(817, "ComplianceTagWrittenTime")
			{
				Type = ManagedDataType.DateTime,
				Flags = (Queryable | Retrievable | Refinable | Sortable),
				Description = "Property to identify the tagged date for tag based hold rentention policy"
			},
			new Property(818, "IsClassificationProcessingLimitExceeded")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous)
			},
			new Property(819, "PartitionKey")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous | NoWordBreaker | NoDelete | MappingDisallowed | IsReadOnly),
				IndexOptions = 32,
				Description = "Property which can be used for generic partitioning of documents"
			},
			new Property(820, "ClassificationContext")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | Scoped | MappingDisallowed | IsReadOnly | MultipleValues),
				Description = "Property holding classification context of documents."
			},
			new Property(821, "PromotedState")
			{
				Flags = (Queryable | Scoped | Retrievable | Sortable | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(822, "FirstPublishedDate")
			{
				Flags = (Queryable | Scoped | Retrievable | Sortable | Refinable | SafeForAnonymous),
				Type = ManagedDataType.DateTime
			},
			new Property(823, "IsAllDayEvent")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Retrievable | Queryable | IsReadOnly | SafeForAnonymous)
			},
			new Property(824, "DocumentLink")
			{
				Flags = (Queryable | Scoped | Retrievable | SafeForAnonymous | UseAAMapping | NoWordBreaker | IsReadOnly),
				Type = ManagedDataType.Text
			},
			new Property(825, "NotebookType")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(826, "FolderType")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(827, "DefaultSectionNames")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | SafeForAnonymous)
			},
			new Property(828, "CultureName")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(829, "AppVersion")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(830, "Owner")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(831, "Is_Collaboration_Space_Locked")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(832, "Teachers")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | SafeForAnonymous | MultipleValues)
			},
			new Property(833, "Students")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | SafeForAnonymous | MultipleValues)
			},
			new Property(834, "Student_Groups")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | SafeForAnonymous | MultipleValues)
			},
			new Property(835, "Has_Teacher_Only_SectionGroup")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(836, "Leaders")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | SafeForAnonymous | MultipleValues)
			},
			new Property(837, "Members")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | SafeForAnonymous | MultipleValues)
			},
			new Property(838, "Member_Groups")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | SafeForAnonymous | MultipleValues)
			},
			new Property(839, "Has_Leader_Only_SectionGroup")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(840, "GroupId")
			{
				Flags = (Retrievable | Queryable | Scoped | NoWordBreaker | SafeForAnonymous)
			},
			new Property(841, "ObjectEmbeddings")
			{
				Type = ManagedDataType.Text,
				Flags = (Retrievable | Queryable | LanguageNeutralWordBreaker | MultipleValues | SafeForAnonymous)
			},
			new Property(842, "eDiscoveryAttributeFilter")
			{
				Flags = (Queryable | NoDelete | Hidden | MappingDisallowed | IsReadOnly | NoWordBreaker | Scoped),
				Aliases = new string[1] { "ComplianceAttribute" }
			},
			new Property(843, "LastModifiedTimeForRetention")
			{
				Type = ManagedDataType.DateTime,
				Flags = (Queryable | Retrievable | Refinable | Sortable),
				Description = "Property to identify the tagged date for tag based hold rentention policy"
			},
			new Property(844, "AutoTagClassificationId")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | Refinable | NoWordBreaker),
				Description = "Property to identify the auto tag classification ID"
			},
			new Property(845, "ComplianceAssetId")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable),
				Description = "Property to identify the compliance asset Id of a document"
			},
			new Property(846, "DepartmentId")
			{
				Flags = (Retrievable | Refinable | Queryable | Scoped | NoWordBreaker | SafeForAnonymous)
			},
			new Property(847, "TagEventDate")
			{
				Type = ManagedDataType.DateTime,
				Flags = (Queryable | Retrievable),
				Description = "Property to identify the label event date of a document"
			},
			new Property(848, "PublishingRollupImageOWSIMGEX")
			{
				Flags = (Retrievable | SafeForAnonymous),
				Aliases = new string[1] { "PublishingRollupImageOWSIMGE" },
				MaxResultSize = 65536
			},
			new Property(849, "PublishingPageImageOWSIMGEX")
			{
				Flags = (Retrievable | SafeForAnonymous),
				Aliases = new string[1] { "PublishingPageImageOWSIMGE" },
				MaxResultSize = 65536
			},
			new Property(850, "Color")
			{
				Flags = (Retrievable | NoWordBreaker | SafeForAnonymous),
				Type = ManagedDataType.Text
			},
			new Property(851, "GeoLocation")
			{
				Flags = (Retrievable | Refinable | Queryable | Scoped | NoWordBreaker | SafeForAnonymous)
			},
			new Property(852, "MediaServiceAutoTags")
			{
				Flags = (Searchable | Queryable | Retrievable),
				Description = "Extracted media objects"
			},
			new Property(853, "MediaServiceLocation")
			{
				Flags = (Searchable | Queryable | Retrievable),
				Description = "Country, State, City where the photo was taken"
			},
			new Property(854, "MediaServiceMetadata")
			{
				Flags = (Queryable | Retrievable),
				Description = "Metadata from the photo"
			},
			new Property(855, "IsHubSite")
			{
				Flags = (Queryable | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.YesNo
			},
			new Property(856, "NormSiteID")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous | NoDelete | IsReadOnly | NoWordBreaker),
				IndexOptions = 3,
				Description = "Normalized version of the SiteID managed property"
			},
			new Property(857, "NormWebID")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous | NoDelete | IsReadOnly | NoWordBreaker),
				IndexOptions = 3,
				Description = "Normalized version of the WebId managed property"
			},
			new Property(858, "NormUniqueID")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous | NoDelete | IsReadOnly | NoWordBreaker | RespectPriority),
				IndexOptions = 3,
				Description = "Normalized version of the UniqueID managed property"
			},
			new Property(859, "NormListID")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous | NoDelete | IsReadOnly | NoWordBreaker),
				IndexOptions = 3,
				Description = "Normalized version of the ListID managed property"
			},
			new Property(2000000001, "EntityName")
			{
				Flags = (Queryable | Scoped | Retrievable | Hidden | SafeForAnonymous)
			},
			new Property(2000000002, "EntityNamespace")
			{
				Flags = (Queryable | Scoped | Retrievable | Hidden | SafeForAnonymous)
			},
			new Property(2000000003, "XLFormulaCount")
			{
				Type = ManagedDataType.Decimal,
				Flags = (Retrievable | NoDelete | MappingDisallowed | IsReadOnly | SafeForAnonymous)
			},
			new Property(2000000004, "XLFormulaCountRngID")
			{
				Type = ManagedDataType.Integer,
				Flags = (Queryable | Sortable | Retrievable | Refinable | NoDelete | MappingDisallowed | IsReadOnly | SafeForAnonymous)
			},
			new Property(2000000005, "XLWorksheetCount")
			{
				Type = ManagedDataType.Decimal,
				Flags = (Retrievable | NoDelete | MappingDisallowed | IsReadOnly | SafeForAnonymous)
			},
			new Property(2000000006, "XLWorksheetCountRngID")
			{
				Type = ManagedDataType.Integer,
				Flags = (Queryable | Sortable | Retrievable | Refinable | NoDelete | MappingDisallowed | IsReadOnly | SafeForAnonymous)
			},
			new Property(2000000007, "XLLinkedWkbkCount")
			{
				Type = ManagedDataType.Decimal,
				Flags = (Retrievable | NoDelete | MappingDisallowed | IsReadOnly | SafeForAnonymous)
			},
			new Property(2000000008, "XLLinkedWkbkCountRngID")
			{
				Type = ManagedDataType.Integer,
				Flags = (Queryable | Sortable | Retrievable | Refinable | NoDelete | MappingDisallowed | IsReadOnly | SafeForAnonymous)
			},
			new Property(2000000009, "XLLinkedWorkbooksText")
			{
				Type = ManagedDataType.Text,
				Flags = (Queryable | Retrievable | MultipleValues | NoDelete | MappingDisallowed | IsReadOnly | SafeForAnonymous)
			},
			new Property(2000000010, "XLDataConnCount")
			{
				Type = ManagedDataType.Decimal,
				Flags = (Retrievable | NoDelete | MappingDisallowed | IsReadOnly | SafeForAnonymous)
			},
			new Property(2000000011, "XLDataConnCountRngID")
			{
				Type = ManagedDataType.Integer,
				Flags = (Queryable | Sortable | Retrievable | Refinable | NoDelete | MappingDisallowed | IsReadOnly | SafeForAnonymous)
			},
			new Property(2000000012, "XLUniqueFormulaSetCountRngID")
			{
				Type = ManagedDataType.Integer,
				Flags = (Queryable | Sortable | Retrievable | Refinable | NoDelete | MappingDisallowed | IsReadOnly | SafeForAnonymous)
			},
			new Property(2000000013, "XLUniqueFormulaSetCount")
			{
				Type = ManagedDataType.Integer,
				Flags = (Retrievable | NoDelete | MappingDisallowed | IsReadOnly | SafeForAnonymous)
			},
			new Property(2000000014, "IsExternalContent")
			{
				Type = ManagedDataType.YesNo,
				Flags = (Queryable | Sortable | Retrievable | Refinable | NoDelete | MappingDisallowed | IsReadOnly | SafeForAnonymous)
			},
			new Property(2000000015, "PrivacyIndicator")
			{
				Flags = (Queryable | Retrievable | NoDelete | MappingDisallowed | IsReadOnly),
				IndexOptions = 3,
				UpdateGroup = "security"
			},
			new Property(2147418016, "DirLink")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418018, "Robots")
			{
				Flags = (Hidden | Retrievable | RespectPriority | SafeForAnonymous)
			},
			new Property(2147418019, "RedirectedURL")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418020, "DirLinkWithTime")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.Binary
			},
			new Property(2147418021, "DirLinkSecurityUpdate")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.Binary
			},
			new Property(2147418022, "FollowAll")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418023, "FollowNone")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418024, "NormalizedForwardURL")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418025, "NormalizedURL")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418026, "EndAnchor")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418027, "SecurityBlob")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.Binary
			},
			new Property(2147418028, "AnchorLink")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418029, "URLAnchor")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418031, "SecurityProvider")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418033, "BaseHref")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418034, "CRC")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(2147418035, "ChangeID")
			{
				Flags = (Hidden | Retrievable | MultipleValues | SafeForAnonymous)
			},
			new Property(2147418036, "CrawlObjectID")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418037, "IndexRare")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.YesNo
			},
			new Property(2147418038, "SiteContainer")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.YesNo
			},
			new Property(2147418039, "LinkHRef")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418040, "LinkOfficeChild")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418041, "LinkOfficeChildList")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418042, "PluggableSecurityBlob")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.Binary
			},
			new Property(2147418043, "NonDocument")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.YesNo
			},
			new Property(2147418044, "ows_MetadataFacetInfo")
			{
				Flags = (Retrievable | Hidden | Refinable | Queryable)
			},
			new Property(2147418045, "ows_SPLocationInfo")
			{
				Flags = (Retrievable | Hidden | SafeForAnonymous)
			},
			new Property(2147418046, "TempAuthor")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418048, "ChangeIDEnd")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418049, "TAUCCLICKNOTIFY")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418050, "TAUCTITLE")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418051, "TAUCDISPLAYURL")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418053, "SecurityId")
			{
				Flags = (Hidden | Retrievable | MultipleValues | SafeForAnonymous)
			},
			new Property(2147418054, "PHFlags")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(2147418056, "RankPrecalTop")
			{
				Flags = (Hidden | Retrievable | Searchable | SafeForAnonymous),
				FullTextWeightGroup = 9
			},
			new Property(2147418057, "RankPrecalBottom")
			{
				Flags = (Hidden | Retrievable | Searchable | SafeForAnonymous),
				FullTextWeightGroup = 10
			},
			new Property(2147418058, "CrawlLogLevel")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(2147418059, "ows_taxId_SPLocationInfo")
			{
				Flags = Hidden
			},
			new Property(2147418060, "ows_taxId_SPLocationSite")
			{
				Flags = Hidden
			},
			new Property(2147418061, "ows_taxId_SPLocationList")
			{
				Flags = Hidden
			},
			new Property(2147418062, "TempLastModifiedTime")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous),
				Type = ManagedDataType.DateTime
			},
			new Property(2147418063, "ExcludeFromSummary")
			{
				Flags = (Retrievable | SafeForAnonymous)
			},
			new Property(2147418080, "Scope")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			},
			new Property(2147418088, "SocialDistance")
			{
				Flags = (Retrievable | Hidden | RespectPriority | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(2147418089, "PluggableSecurityTrimmerId")
			{
				Flags = (Retrievable | Hidden | SafeForAnonymous),
				Type = ManagedDataType.Integer
			},
			new Property(2147418090, "CrawlUrl")
			{
				Flags = (Retrievable | Hidden | SafeForAnonymous)
			},
			new Property(2147418091, "Summary Description")
			{
				Flags = (Retrievable | Hidden | SafeForAnonymous)
			},
			new Property(2147418092, "HitHighlightedProperties")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous)
			},
			new Property(2147418093, "RankDetail")
			{
				Flags = (Retrievable | Queryable | Scoped | RespectPriority | SafeForAnonymous)
			},
			new Property(2147418094, "HitHighlightedSummary")
			{
				Flags = (Retrievable | Queryable | Scoped | SafeForAnonymous)
			},
			new Property(2147418095, "Site")
			{
				Flags = (Queryable | Scoped | Retrievable | Refinable | SafeForAnonymous),
				Aliases = new string[1] { "urn:schemas.microsoft.com:fulltextqueryinfo:sitename" }
			},
			new Property(2147450879, "DefaultProperties")
			{
				Flags = (Hidden | Retrievable | SafeForAnonymous)
			}
		});
		int num = 1000000000;
		AddCopies(100, "RefinableString", ManagedDataType.Text, Sortable | Queryable | Refinable | MultipleValues | Retrievable, num);
		AddCopies(50, "Int", ManagedDataType.Integer, Queryable, num + 100);
		AddCopies(10, "Date", ManagedDataType.DateTime, Queryable, num + 200);
		AddCopies(10, "Decimal", ManagedDataType.Decimal, Queryable, num + 300);
		AddCopies(10, "Double", ManagedDataType.Double, Queryable, num + 400);
		AddCopies(50, "RefinableInt", ManagedDataType.Integer, Sortable | Queryable | Refinable | MultipleValues | Retrievable, num + 500);
		AddCopies(20, "RefinableDate", ManagedDataType.DateTime, Sortable | Queryable | Refinable | MultipleValues | Retrievable, num + 600);
		AddCopies(5, "RefinableDateSingle", ManagedDataType.DateTime, Sortable | Queryable | Refinable | Retrievable, num + 650);
		AddCopies(2, "RefinableDateInvariant", ManagedDataType.DateTime, Sortable | Queryable | Refinable | Retrievable, num + 660);
		AddCopies(10, "RefinableDecimal", ManagedDataType.Decimal, Sortable | Queryable | Refinable | MultipleValues | Retrievable, num + 700);
		AddCopies(10, "RefinableDouble", ManagedDataType.Double, Sortable | Queryable | Refinable | MultipleValues | Retrievable, num + 800);
		AddCopies(100, "RefinableString", ManagedDataType.Text, Sortable | Queryable | Refinable | MultipleValues | Retrievable, num + 900, 100);
	}

	private void AddCopies(int num, string name, ManagedDataType type, int flags, int propertyId)
	{
		AddCopies(num, name, type, flags, propertyId, 0);
	}

	private void AddCopies(int num, string name, ManagedDataType type, int flags, int propertyId, int startIndex)
	{
		for (int i = 0; i < num; i++)
		{
			managedProperties.Add(new Property(propertyId++, name + (startIndex + i).ToString("D2"))
			{
				Type = type,
				Flags = (flags | SafeForAnonymous)
			});
		}
	}

	protected override void CreateCategories()
	{
		base.CreateCategories();
		categories.AddRange(new List<CrawledPropertyCategory>
		{
			new CrawledPropertyCategory("00020328-0000-0000-C000-000000000046", LocStringId.Search_DatabaseManage_Mail, "Mapi", "Dav:"),
			new CrawledPropertyCategory("00020329-0000-0000-C000-000000000046", LocStringId.Search_DatabaseManage_SharePoint, "characterization", "Dav:")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("00110329-0000-0110-C000-000000111146", LocStringId.PeopleSearch_Scope, "People Profile Info", "urn:schemas-microsoft-com:sharepoint:portal:profile:")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("00120329-0000-0120-C000-000000121246", LocStringId.Search_DatabaseManage_XML, "xml filter", "urn:schemas.microsoft.com:fulltextqueryinfo:xmlfilter:")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("00130329-0000-0130-C000-000000131346", LocStringId.Search_DatabaseManage_SharePoint, "SharePoint Properties", "urn:schemas-microsoft-com:office:office#ows_")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("00140329-0000-0140-C000-000000141446", LocStringId.Search_DatabaseManage_SharePoint, "SharePoint Portal Properties", "urn:schemas-microsoft-com:sharepoint:portal:")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("158D7563-AEFF-4DBF-BF16-4A1445F0366C", LocStringId.Search_DatabaseManage_SharePoint, "SharePoint Taxonomy Properties", "")
			{
				Flags = (DiscoverNewProperties | Queryable | Searchable | Retrievable | Scoped | MapToContents | MultipleValues)
			},
			new CrawledPropertyCategory("00020386-0000-0000-C000-000000000046", LocStringId.Search_DatabaseManage_Mail, "public strings", "Dav:")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("0B63E343-9CCC-11D0-BCDB-00805FCCCE04", LocStringId.Search_DatabaseManage_Basic, "SPSSearch Gatherer", "urn:schemas-microsoft-com:SPSSearch:")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("0B63E350-9CCC-11D0-BCDB-00805FCCCE04", LocStringId.Search_DatabaseManage_Basic, "SPSSearch", "urn:schemas-microsoft-com:SPSSearch:")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("012357bd-1113-171d-1f25-292bb0b0b0b0", LocStringId.Search_DatabaseManage_Internal, "Generated", ""),
			new CrawledPropertyCategory("C8360241-47EF-101A-A5f1-02608c9EEBAC", LocStringId.Search_DatabaseManage_Internal, "Filter Meta Data", ""),
			new CrawledPropertyCategory("13795680-4F98-11D3-96DD-00C04F6888FF", LocStringId.Search_DatabaseManage_Tiff, "EPaper", "")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("2EDEBA9A-0FA8-4020-8A8B-30C3CDF34CCD", LocStringId.Search_DatabaseManage_BusinessData, "Business Data", "")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("2FA1FA6A-0916-4D0A-A742-D42136C2D43E", LocStringId.Search_DatabaseManage_Tiff, "NB doc", "")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("49691c90-7e17-101a-a91c-08002B2ECDA9", LocStringId.Search_DatabaseManage_Basic, "query", "urn:schemas.microsoft.com:fulltextqueryinfo:")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("560C36C0-503A-11CF-BAA1-00004C752A9A", LocStringId.Search_DatabaseManage_Basic, "GathererCharacterization", "urn:schemas.microsoft.com:fulltextqueryinfo:")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("5D58C06D-3094-412C-BDCC-8A201A3A2BDC", LocStringId.Search_DatabaseManage_Tiff, "EPaper Image Glocbal", "")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("60D6BD9A-FD54-46C0-9511-F276B66E0F94", LocStringId.Search_DatabaseManage_Tiff, "NT Imaging", "")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("70EB7A10-55D9-11CF-B75B-00AA0051FE20", LocStringId.Search_DatabaseManage_Web, "htmlinfo", "urn:schemas.microsoft.com:htmlinfo:")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("A373E438-7A87-11D3-B1C1-00C04F68155C", LocStringId.Search_DatabaseManage_Notes, "notes", "")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("AA568EEC-E0E5-11CF-8FDA-00AA00A14F93", LocStringId.Search_DatabaseManage_Mail, "exchange", "")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("B725F130-47EF-101A-A5F1-02608C9EEBAC", LocStringId.Search_DatabaseManage_Basic, "storage", "urn:schemas.microsoft.com:fulltextqueryinfo:")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("C82BF596-B831-11D0-B733-00AA00A1EBD2", LocStringId.Search_DatabaseManage_Web, "NetLib info", "urn:schemas.microsoft.com:htmlinfo:linkinfo:")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("C82BF597-B831-11D0-B733-00AA00A1EBD2", LocStringId.Search_DatabaseManage_Web, "html linkinfo", "urn:schemas.microsoft.com:htmlinfo:linkinfo:")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("D1B5D3F0-C0B3-11CF-9A92-00A0C908DBF1", LocStringId.Search_DatabaseManage_Web, "html meta info", "urn:schemas.microsoft.com:htmlinfo:metainfo:")
			{
				Flags = DiscoverNewProperties
			},
			new CrawledPropertyCategory("D5CDD502-2E9C-101B-9397-08002B2CF9AE", LocStringId.Search_DatabaseManage_Office, "doc summary info", "urn:schemas-microsoft-com:office:office#")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("D5CDD505-2E9C-101B-9397-08002B2CF9AE", LocStringId.Search_DatabaseManage_Office, "user defined", "urn:schemas-microsoft-com:office:office#")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("F29F85E0-4FF9-1068-AB91-08002B27B3D9", LocStringId.Search_DatabaseManage_Office, "summary info", "urn:schemas-microsoft-com:office:office#")
			{
				Flags = (DiscoverNewProperties | MapToContents)
			},
			new CrawledPropertyCategory("28636AA6-953D-11D2-B5D6-00C04FD918D0", LocStringId.Search_DatabaseManage_Internal, "Computer Name", ""),
			new CrawledPropertyCategory("41CF5AE0-F75A-4806-BD87-59C7D9248EB9", LocStringId.Search_DatabaseManage_Internal, "File Name", ""),
			new CrawledPropertyCategory("6B8DA074-3B5C-43BC-886F-0A2CDCE00B6F", LocStringId.Search_DatabaseManage_Internal, "Item Name", ""),
			new CrawledPropertyCategory("E4F10A3C-49E6-405D-8288-A23BD4EEAA6C", LocStringId.Search_DatabaseManage_Internal, "File Extension", ""),
			new CrawledPropertyCategory("E3E0584C-B788-4A5A-BB20-7F5A44C9ACDD", LocStringId.Search_DatabaseManage_Internal, "Account Name", ""),
			new CrawledPropertyCategory("DABD30ED-0043-4789-A7F8-D013A4736622", LocStringId.Search_DatabaseManage_Internal, "Friendly Path Name", ""),
			new CrawledPropertyCategory("9B174B34-40FF-11D2-A27E-00C04FC30871", LocStringId.Search_DatabaseManage_Internal, "File Owner", ""),
			new CrawledPropertyCategory("1E3EE840-BC2B-476C-8237-2ACD1A839B22", LocStringId.Search_DatabaseManage_Internal, "Kind", ""),
			new CrawledPropertyCategory("9B174B35-40FF-11D2-A27E-00C04FC30871", LocStringId.Search_DatabaseManage_Internal, "Is Root", ""),
			new CrawledPropertyCategory("DFB9A04D-362F-4CA3-B30B-0254B17B5B84", LocStringId.Search_DatabaseManage_Internal, "Parsing Bind Context", ""),
			new CrawledPropertyCategory("0BE3FD71-3F87-40E0-AEAD-0294CF674635", LocStringId.Search_DatabaseManage_Internal, "", ""),
			new CrawledPropertyCategory("B9B4B3FC-2B51-4A42-B5D8-324146AFCF25", LocStringId.Search_DatabaseManage_Internal, "Link Comment", ""),
			new CrawledPropertyCategory("7A7D76F4-B630-4BD7-95FF-37CC51A975C9", LocStringId.Search_DatabaseManage_Internal, "Link Target Extension", ""),
			new CrawledPropertyCategory("446D16B1-8DAD-4870-A748-402EA43D788C", LocStringId.Search_DatabaseManage_Internal, "Thumbnail Cache", ""),
			new CrawledPropertyCategory("EF884C5B-2BFE-41BB-AAE5-76EEDF4F9902", LocStringId.Search_DatabaseManage_Internal, "Is Shared", ""),
			new CrawledPropertyCategory("3D75E4F5-A391-4952-81F7-C7072FE53025", LocStringId.Search_DatabaseManage_Internal, "FileReparsePointTag", ""),
			new CrawledPropertyCategory("A94688B6-7D9F-4570-A648-E3DFC0AB2B3F", LocStringId.Search_DatabaseManage_Internal, "Offline Availability", ""),
			new CrawledPropertyCategory("6D24888F-4718-4BDA-AFED-EA0FB4386CD8", LocStringId.Search_DatabaseManage_Internal, "Offline Status", ""),
			new CrawledPropertyCategory("ED280121-B677-4E2A-8FBC-0D9E2325B0A2", LocStringId.Search_DatabaseManage_SharePoint, "SharePoint Auto Discovered Queryable | Scoped Properties", "")
			{
				Flags = (DiscoverNewProperties | Retrievable | Queryable | Scoped)
			},
			new CrawledPropertyCategory("FEA84DF6-A0FC-492C-9AA7-D28B8DCB08B3", LocStringId.Search_DatabaseManage_SharePoint, "SharePoint Auto Discovered Properties", "")
			{
				Flags = (DiscoverNewProperties | Retrievable | Scoped)
			},
			new CrawledPropertyCategory("64AE120F-487D-445A-8D5A-5258F99CB970", LocStringId.Search_DatabaseManage_DocumentParser, "Document Parser", "")
			{
				Flags = DiscoverNewProperties
			},
			new CrawledPropertyCategory("E835446C-937B-4492-95F3-D89988B01039", LocStringId.Search_DatabaseManage_MetadataExtractor, "MetadataExtractor", "")
		});
	}

	protected override void CreateCrawledProperties()
	{
		base.CreateCrawledProperties();
		CrawledPropertyCategory crawledPropertyCategory = FindCategory("00020329-0000-0000-C000-000000000046");
		crawledPropertyCategory.AddProperty("urn:schemas.microsoft.com:fulltextqueryinfo:xmlfilter:Doc/http://www.w3.org/XML/1998/namespace:lang", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("urn:schemas.microsoft.com:fulltextqueryinfo:xmlfilter:Doc/SPS_ContentId", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("urn:schemas.microsoft.com:fulltextqueryinfo:xmlfilter:Doc/SPS_LanguageLocale", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("urn:schemas.microsoft.com:fulltextqueryinfo:xmlfilter:Doc/SPS_ContentType", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("DAV:iscollection", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("urn:schemas.microsoft.com:sharepoint:portal:isdocument", isEnum: false, mappedToContent: false, "").AddMapping("IsDocument", 1);
		crawledPropertyCategory.AddProperty("DAV:contentclass", isEnum: false, mappedToContent: false, "").AddMapping("contentclass", 1);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:publishing:PluggableSecurityTrimmerId", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:publishing:PluggableSecurityTrimmerId").AddMapping("PluggableSecurityTrimmerId", 0);
		crawledPropertyCategory.AddProperty("2147418090", isEnum: true, mappedToContent: false, "").AddMapping("CrawlUrl", 0);
		crawledPropertyCategory = FindCategory("00140329-0000-0140-C000-000000141446");
		crawledPropertyCategory.AddProperty("DAV:contentclass", isEnum: false, mappedToContent: false, "DAV:contentclass").AddMapping("contentclass", 0).AddMapping("ContentExcludeFromSummaries", 0);
		crawledPropertyCategory.AddProperty("DAV:iscollection", isEnum: false, mappedToContent: false, "DAV:iscollection");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:publishing:BestBetKeywords", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:publishing:BestBetKeywords");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:publishing:HomeBestBetKeywords", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:publishing:HomeBestBetKeywords");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:objectid", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:objectid");
		crawledPropertyCategory.AddProperty("urn:schemas.microsoft.com:sharepoint:portal:isdocument", isEnum: false, mappedToContent: false, "urn:schemas.microsoft.com:sharepoint:portal:isdocument").AddMapping("IsDocument", 0);
		crawledPropertyCategory = FindCategory("00110329-0000-0110-C000-000000111146");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:AboutMe", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:AboutMe").AddMapping("AboutMe", 0).AddMapping("ContentsHidden", 9)
			.AddMapping("Description", 8);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:AccountName", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:AccountName").AddMapping("AccountName", 0).AddMapping("RankingWeightName", 3);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:Assistant", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:Assistant");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:CellPhone", isEnum: false, mappedToContent: true, "urn:schemas-microsoft-com:sharepoint:portal:profile:CellPhone").AddMapping("ContentsHidden", 5).AddMapping("MobilePhone", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:Department", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:Department").AddMapping("Department", 0).AddMapping("RankingWeightHigh", 1);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:Fax", isEnum: false, mappedToContent: true, "urn:schemas-microsoft-com:sharepoint:portal:profile:Fax").AddMapping("ContentsHidden", 6);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:FirstName", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:FirstName").AddMapping("FirstName", 0).AddMapping("Pronunciations", 0)
			.AddMapping("ProfileName", 1);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:HomePhone", isEnum: false, mappedToContent: true, "urn:schemas-microsoft-com:sharepoint:portal:profile:HomePhone").AddMapping("ContentsHidden", 7);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:LastName", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:LastName").AddMapping("LastName", 0).AddMapping("Pronunciations", 1)
			.AddMapping("ProfileName", 2);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:Manager", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:Manager");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:CombinedName", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:CombinedName").AddMapping("CombinedName", 0).AddMapping("RankingWeightName", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:socialdata:SocialTagTextUrl", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:socialdata:SocialTagTextUrl").AddMapping("SocialTagTextUrl", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:Colleagues", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:Colleagues").AddMapping("Colleagues", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:ColleaguesNonPublic", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:ColleaguesNonPublic").AddMapping("PrivateColleagues", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:OrganizationParentNames", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:OrganizationParentNames").AddMapping("ContentsHidden", 10).AddMapping("OrgParentNames", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:OrganizationParentURLs", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:OrganizationParentURLs").AddMapping("OrgParentUrls", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:Office", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:Office").AddMapping("ContentsHidden", 1).AddMapping("OfficeNumber", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:PersonalSpace", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:PersonalSpace");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:PictureURL", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:PictureURL").AddMapping("PictureURL", 1);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:PreferredName", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:PreferredName").AddMapping("PreferredName", 0).AddMapping("Pronunciations", 2)
			.AddMapping("Title", 8)
			.AddMapping("ProfileName", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:PublicSiteRedirect", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:PublicSiteRedirect");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:QuickLinks", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:QuickLinks").AddMapping("Memberships", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SID", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SID");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:Title", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:Title").AddMapping("JobTitle", 1);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-JobTitle", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-JobTitle").AddMapping("JobTitle", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:UserName", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:UserName").AddMapping("RankingWeightName", 1).AddMapping("UserName", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:UserProfile_GUID", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:UserProfile_GUID").AddMapping("UserProfile_GUID", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:WebSite", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:WebSite");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:WorkEmail", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:WorkEmail").AddMapping("RankingWeightName", 2).AddMapping("WorkEmail", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:WorkPhone", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:WorkPhone").AddMapping("ContentsHidden", 4).AddMapping("WorkPhone", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Dotted-line", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Dotted-line");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-DataSource", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-DataSource");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Interests", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Interests").AddMapping("Interests", 0).AddMapping("RankingWeightLow", 1)
			.AddMapping("PeopleKeywords", 2);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-MemberOf", isEnum: false, mappedToContent: true, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-MemberOf").AddMapping("ContentsHidden", 8);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-MySiteWizard", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-MySiteWizard");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Peers", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Peers");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Responsibility", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Responsibility").AddMapping("Responsibilities", 0).AddMapping("PeopleKeywords", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Skills", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Skills").AddMapping("RankingWeightLow", 0).AddMapping("Skills", 0)
			.AddMapping("PeopleKeywords", 1);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-SipAddress", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-SipAddress").AddMapping("RankingWeightName", 4).AddMapping("SipAddress", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-ProxyAddresses", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-ProxyAddresses");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PastProjects", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PastProjects").AddMapping("ContentsHidden", 2).AddMapping("PastProjects", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-School", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-School").AddMapping("ContentsHidden", 3).AddMapping("Schools", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Birthday", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Birthday");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-HireDate", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-HireDate");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:OrganizationNames", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:OrganizationNames").AddMapping("OrgNames", 0).AddMapping("RankingWeightHigh", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:OrganizationURLs", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:OrganizationURLs").AddMapping("OrgUrls", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:ProfileHierarchyViewUrl", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:ProfileHierarchyViewUrl").AddMapping("HierarchyUrl", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:WeightedMemberships", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:WeightedMemberships").AddMapping("WeightedMemberships", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:LevelsToTop", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:LevelsToTop").AddMapping("LevelsToTop", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Location", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Location").AddMapping("BaseOfficeLocation", 0).AddMapping("ContentsHidden", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PhoneticDisplayName", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PhoneticDisplayName").AddMapping("Pronunciations", 3).AddMapping("YomiDisplayName", 0)
			.AddMapping("ProfileName", 3);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PhoneticFirstName", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PhoneticFirstName").AddMapping("FirstName", 1).AddMapping("Pronunciations", 4)
			.AddMapping("ProfileName", 4);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PhoneticLastName", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PhoneticLastName").AddMapping("LastName", 1).AddMapping("Pronunciations", 5)
			.AddMapping("ProfileName", 5);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:OfficeGraphEnabled", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:OfficeGraphEnabled").AddMapping("OfficeGraphEnabled", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-RecipientTypeDetails", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-RecipientTypeDetails").AddMapping("SPS-RecipientTypeDetails", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-HideFromAddressLists", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-HideFromAddressLists").AddMapping("SPS-HideFromAddressLists", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-UserType", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-UserType").AddMapping("SPS-UserType", 0);
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:profile:msOnline-ObjectId", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:profile:msOnline-ObjectId").AddMapping("AADObjectID", 0);
		crawledPropertyCategory = FindCategory("00020386-0000-0000-C000-000000000046");
		crawledPropertyCategory.AddProperty("Content-Class", isEnum: false, mappedToContent: false, "").AddMapping("contentclass", 3);
		crawledPropertyCategory = FindCategory("0B63E343-9CCC-11D0-BCDB-00805FCCCE04");
		crawledPropertyCategory.AddProperty("10", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("11", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("12", isEnum: true, mappedToContent: false, "").AddMapping("DirLinkWithTime", 0);
		crawledPropertyCategory.AddProperty("13", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("14", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("15", isEnum: true, mappedToContent: false, "").AddMapping("DirLinkSecurityUpdate", 0);
		crawledPropertyCategory.AddProperty("16", isEnum: true, mappedToContent: false, "").AddMapping("LastModifiedTime", 3);
		crawledPropertyCategory.AddProperty("17", isEnum: true, mappedToContent: false, "").AddMapping("FollowAll", 0);
		crawledPropertyCategory.AddProperty("18", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("19", isEnum: true, mappedToContent: false, "").AddMapping("NonDocument", 0);
		crawledPropertyCategory.AddProperty("2", isEnum: true, mappedToContent: false, "").AddMapping("DirLink", 0);
		crawledPropertyCategory.AddProperty("20", isEnum: true, mappedToContent: false, "").AddMapping("IndexRare", 0);
		crawledPropertyCategory.AddProperty("21", isEnum: true, mappedToContent: false, "").AddMapping("SiteContainer", 0);
		crawledPropertyCategory.AddProperty("22", isEnum: true, mappedToContent: false, "").AddMapping("IsDocument", 2);
		crawledPropertyCategory.AddProperty("23", isEnum: true, mappedToContent: false, "").AddMapping("NormalizedForwardURL", 0);
		crawledPropertyCategory.AddProperty("24", isEnum: true, mappedToContent: false, "").AddMapping("NormalizedURL", 0);
		crawledPropertyCategory.AddProperty("25", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("26", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("27", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("28", isEnum: true, mappedToContent: false, "urn:schemas.microsoft.com:fulltextqueryinfo:anchortext").AddMapping("AnchorText", 0);
		crawledPropertyCategory.AddProperty("29", isEnum: true, mappedToContent: false, "").AddMapping("AnchorLink", 0);
		crawledPropertyCategory.AddProperty("3", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("30", isEnum: true, mappedToContent: false, "").AddMapping("PluggableSecurityBlob", 0);
		crawledPropertyCategory.AddProperty("31", isEnum: true, mappedToContent: false, "").AddMapping("FollowAllAnchor", 0);
		crawledPropertyCategory.AddProperty("36", isEnum: true, mappedToContent: false, "").AddMapping("ContentExcludeFromSummaries", 1);
		crawledPropertyCategory.AddProperty("4", isEnum: true, mappedToContent: false, "urn:schemas.microsoft.com:fulltextqueryinfo:sitename");
		crawledPropertyCategory.AddProperty("5", isEnum: true, mappedToContent: false, "").AddMapping("RedirectedURL", 0).AddMapping("ContentExcludeFromSummaries", 2);
		crawledPropertyCategory.AddProperty("6", isEnum: true, mappedToContent: false, "").AddMapping("SecurityBlob", 0);
		crawledPropertyCategory.AddProperty("7", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("8", isEnum: true, mappedToContent: false, "").AddMapping("SecurityProvider", 0);
		crawledPropertyCategory.AddProperty("9", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("DAV:contentclass", isEnum: false, mappedToContent: false, "").AddMapping("contentclass", 2);
		crawledPropertyCategory.AddProperty("EmbeddedContent", isEnum: false, mappedToContent: true, "").AddMapping("ExcludeFromSummary", 0);
		crawledPropertyCategory.AddProperty("FileExtension", isEnum: false, mappedToContent: false, "").AddMapping("FileExtension", 0);
		crawledPropertyCategory = FindCategory("0B63E350-9CCC-11D0-BCDB-00805FCCCE04");
		crawledPropertyCategory.AddProperty("2", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("4", isEnum: true, mappedToContent: false, "urn:schemas.microsoft.com:fulltextqueryinfo:GatherTimeModified");
		crawledPropertyCategory.AddProperty("5", isEnum: true, mappedToContent: false, "DAV:getcontenttype").AddMapping("ContentType", 0);
		crawledPropertyCategory.AddProperty("6", isEnum: true, mappedToContent: false, "urn:schemas.microsoft.com:fulltextqueryinfo:docsignature").AddMapping("DocSignature", 0);
		crawledPropertyCategory.AddProperty("7", isEnum: true, mappedToContent: false, "http://schemas.microsoft.com/exchange/rootfid");
		crawledPropertyCategory.AddProperty("urn:schemas-microsoft-com:sharepoint:portal:area:CategoryUrlNavigation", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:sharepoint:portal:area:CategoryUrlNavigation").AddMapping("CategoryNavigationUrl", 0);
		crawledPropertyCategory.AddProperty("urn:schemas.microsoft.com:fulltextqueryinfo:displaytitle", isEnum: false, mappedToContent: false, "urn:schemas.microsoft.com:fulltextqueryinfo:displaytitle").AddMapping("Title", 9).AddMapping("ContentExcludeFromSummaries", 3);
		crawledPropertyCategory = FindCategory("49691C90-7E17-101A-A91C-08002B2ECDA9");
		crawledPropertyCategory.AddProperty("4", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("8", isEnum: true, mappedToContent: false, "urn:schemas.microsoft.com:fulltextqueryinfo:reversedname");
		crawledPropertyCategory.AddProperty("9", isEnum: true, mappedToContent: false, "DAV:href").AddMapping("Path", 2).AddMapping("OriginalPath", 2)
			.AddMapping("Title", 12);
		crawledPropertyCategory.AddProperty("#9SafeEncoded", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory = FindCategory("560C36C0-503A-11CF-BAA1-00004C752A9A");
		crawledPropertyCategory.AddProperty("2", isEnum: true, mappedToContent: false, "urn:schemas.microsoft.com:fulltextqueryinfo:description").AddMapping("Summary Description", 0);
		crawledPropertyCategory = FindCategory("70EB7A10-55D9-11CF-B75B-00AA0051FE20");
		crawledPropertyCategory.AddProperty("2", isEnum: true, mappedToContent: false, "urn:schemas.microsoft.com:htmlinfo:href").AddMapping("Path", 3).AddMapping("OriginalPath", 3);
		crawledPropertyCategory.AddProperty("3", isEnum: true, mappedToContent: true, "urn:schemas.microsoft.com:htmlinfo:htmlheading1");
		crawledPropertyCategory.AddProperty("4", isEnum: true, mappedToContent: true, "urn:schemas.microsoft.com:htmlinfo:htmlheading2");
		crawledPropertyCategory.AddProperty("5", isEnum: true, mappedToContent: true, "urn:schemas.microsoft.com:htmlinfo:htmlheading3");
		crawledPropertyCategory.AddProperty("6", isEnum: true, mappedToContent: true, "urn:schemas.microsoft.com:htmlinfo:htmlheading4");
		crawledPropertyCategory.AddProperty("7", isEnum: true, mappedToContent: true, "urn:schemas.microsoft.com:htmlinfo:htmlheading5");
		crawledPropertyCategory.AddProperty("8", isEnum: true, mappedToContent: true, "urn:schemas.microsoft.com:htmlinfo:htmlheading6");
		crawledPropertyCategory.AddProperty("IMG.ALT", isEnum: false, mappedToContent: false, "urn:schemas.microsoft.com:htmlinfo:img_alt");
		crawledPropertyCategory.AddProperty("INPUT.ALT", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory = FindCategory("AA568EEC-E0E5-11CF-8FDA-00AA00A14F93");
		crawledPropertyCategory.AddProperty("5", isEnum: false, mappedToContent: false, "").AddMapping("Title", 7);
		crawledPropertyCategory.AddProperty("6", isEnum: false, mappedToContent: false, "").AddMapping("Author", 2).AddMapping("MetadataAuthor", 2)
			.AddMapping("People", 3);
		crawledPropertyCategory.AddProperty("7", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("att:pri-content-type", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("att:sub-content-type", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("Content-class", isEnum: false, mappedToContent: false, "").AddMapping("contentclass", 5);
		crawledPropertyCategory.AddProperty("par:content-type:charset", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("Thread-Index", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("Thread-Topic", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("To", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("X-MimeOLE", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("X-MS-Has-Attach", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("X-MS-TNEF-Correlator", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory = FindCategory("B725F130-47EF-101A-A5F1-02608C9EEBAC");
		crawledPropertyCategory.AddProperty("-2147483646", isEnum: true, mappedToContent: false, "urn:schemas.microsoft.com:fulltextqueryinfo:sdid").AddMapping("NtSdid", 0);
		crawledPropertyCategory.AddProperty("10", isEnum: true, mappedToContent: false, "DAV:displayname").AddMapping("Filename", 1).AddMapping("Title", 11);
		crawledPropertyCategory.AddProperty("11", isEnum: true, mappedToContent: false, "urn:schemas.microsoft.com:fulltextqueryinfo:path").AddMapping("Path", 1).AddMapping("OriginalPath", 1);
		crawledPropertyCategory.AddProperty("12", isEnum: true, mappedToContent: false, "DAV:getcontentlength").AddMapping("Size", 0);
		crawledPropertyCategory.AddProperty("14", isEnum: true, mappedToContent: false, "DAV:getlastmodified").AddMapping("LastModifiedTime", 2);
		crawledPropertyCategory.AddProperty("15", isEnum: true, mappedToContent: false, "DAV:creationdate").AddMapping("Created", 2);
		crawledPropertyCategory.AddProperty("16", isEnum: true, mappedToContent: false, "DAV:lastaccessed");
		crawledPropertyCategory.AddProperty("19", isEnum: true, mappedToContent: false, "urn:schemas.microsoft.com:fulltextqueryinfo:contents").AddMapping("Contents", 2);
		crawledPropertyCategory.AddProperty("2", isEnum: true, mappedToContent: true, "DAV:parentname");
		crawledPropertyCategory.AddProperty("7", isEnum: true, mappedToContent: false, "").AddMapping("IsContainer", 0);
		crawledPropertyCategory.AddProperty("PageId", isEnum: false, mappedToContent: false, "").AddMapping("PageID", 0).AddMapping("UniqueID", 0)
			.AddMapping("NormUniqueID", 0);
		crawledPropertyCategory.AddProperty("Tags", isEnum: false, mappedToContent: false, "").AddMapping("PageTags", 0);
		crawledPropertyCategory.AddProperty("PageLevel", isEnum: false, mappedToContent: false, "").AddMapping("PageLevel", 0);
		crawledPropertyCategory.AddProperty("AuthorInitials", isEnum: false, mappedToContent: false, "").AddMapping("PageAuthorInitials", 0);
		crawledPropertyCategory.AddProperty("LastModifierInitials", isEnum: false, mappedToContent: false, "").AddMapping("PageLastModifierInitials", 0);
		crawledPropertyCategory.AddProperty("SectionColor", isEnum: false, mappedToContent: false, "").AddMapping("SectionColor", 0);
		crawledPropertyCategory.AddProperty("InRecycleBin", isEnum: false, mappedToContent: false, "").AddMapping("IsInRecycleBin", 0);
		crawledPropertyCategory.AddProperty("Title", isEnum: false, mappedToContent: false, "").AddMapping("Title", 0);
		crawledPropertyCategory.AddProperty("LastModifier", isEnum: false, mappedToContent: false, "").AddMapping("ModifiedBy", 4);
		crawledPropertyCategory.AddProperty("WebUrl", isEnum: false, mappedToContent: false, "").AddMapping("WebUrl", 0).AddMapping("ServerRedirectedURL", 0);
		crawledPropertyCategory.AddProperty("ClientUrl", isEnum: false, mappedToContent: false, "").AddMapping("ClientUrl", 0).AddMapping("Path", 0)
			.AddMapping("OriginalPath", 0);
		crawledPropertyCategory.AddProperty("AppId", isEnum: false, mappedToContent: false, "").AddMapping("PageAppId", 0);
		crawledPropertyCategory.AddProperty("FullText", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("CreatedTime", isEnum: false, mappedToContent: false, "").AddMapping("Created", 0);
		crawledPropertyCategory.AddProperty("LastModifiedTime", isEnum: false, mappedToContent: false, "").AddMapping("LastModifiedTime", 0);
		crawledPropertyCategory = FindCategory("C82BF596-B831-11D0-B733-00AA00A1EBD2");
		crawledPropertyCategory.AddProperty("2", isEnum: true, mappedToContent: false, "urn:schemas.microsoft.com:fulltextqueryinfo:detectedlanguage");
		crawledPropertyCategory.AddProperty("3", isEnum: true, mappedToContent: false, "urn:schemas.microsoft.com:fulltextqueryinfo:htmlcomment");
		crawledPropertyCategory.AddProperty("4", isEnum: true, mappedToContent: false, "").AddMapping("NLCodePage", 0);
		crawledPropertyCategory = FindCategory("C82BF597-B831-11D0-B733-00AA00A1EBD2");
		crawledPropertyCategory.AddProperty("A.ENDANCHOR", isEnum: false, mappedToContent: false, "").AddMapping("EndAnchor", 1);
		crawledPropertyCategory.AddProperty("A.HREF", isEnum: false, mappedToContent: false, "urn:schemas.microsoft.com:htmlinfo:a_href").AddMapping("AnchorLink", 1);
		crawledPropertyCategory.AddProperty("APPLET.CODE", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 12);
		crawledPropertyCategory.AddProperty("APPLET.CODEBASE", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("AREA.HREF", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("BASE.HREF", isEnum: false, mappedToContent: false, "urn:schemas.microsoft.com:htmlinfo:linkinfo:base_href").AddMapping("BaseHref", 0);
		crawledPropertyCategory.AddProperty("BGSOUND.SRC", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 5);
		crawledPropertyCategory.AddProperty("BODY.BACKGROUND", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 13);
		crawledPropertyCategory.AddProperty("EMBED.SRC", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("FRAME.SRC", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 6);
		crawledPropertyCategory.AddProperty("GENERATOR", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("IFRAME.SRC", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 7);
		crawledPropertyCategory.AddProperty("IMG.DYNSRC", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 4);
		crawledPropertyCategory.AddProperty("IMG.SRC", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 3);
		crawledPropertyCategory.AddProperty("INPUT.SRC", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 8);
		crawledPropertyCategory.AddProperty("LINK.HREF", isEnum: false, mappedToContent: false, "urn:schemas.microsoft.com:htmlinfo:linkinfo:link_href").AddMapping("LinkHRef", 0);
		crawledPropertyCategory.AddProperty("LINK.OFFICECHILD", isEnum: false, mappedToContent: true, "").AddMapping("ExcludeFromSummary", 1).AddMapping("LinkOfficeChild", 0);
		crawledPropertyCategory.AddProperty("LINK.OFFICECHILDLIST", isEnum: false, mappedToContent: false, "").AddMapping("LinkOfficeChildList", 0).AddMapping("SameEnumDepthProps", 0);
		crawledPropertyCategory.AddProperty("LINK.STYLESHEET", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 1);
		crawledPropertyCategory.AddProperty("META.URL", isEnum: false, mappedToContent: false, "urn:schemas.microsoft.com:htmlinfo:linkinfo:meta_url").AddMapping("SameEnumDepthProps", 9);
		crawledPropertyCategory.AddProperty("OBJECT.CODE", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 11);
		crawledPropertyCategory.AddProperty("OBJECT.CODEBASE", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("SCRIPT", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 2);
		crawledPropertyCategory.AddProperty("STYLE", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 10);
		crawledPropertyCategory.AddProperty("TABLE.BACKGROUND", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 14);
		crawledPropertyCategory.AddProperty("TD.BACKGROUND", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 15);
		crawledPropertyCategory.AddProperty("TH.BACKGROUND", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 16);
		crawledPropertyCategory.AddProperty("TR.BACKGROUND", isEnum: false, mappedToContent: false, "").AddMapping("SameEnumDepthProps", 17);
		crawledPropertyCategory = FindCategory("D1B5D3F0-C0B3-11CF-9A92-00A0C908DBF1");
		crawledPropertyCategory.AddProperty("ROBOTS", isEnum: false, mappedToContent: false, "").AddMapping("Robots", 0);
		crawledPropertyCategory.AddProperty("DESCRIPTION", isEnum: false, mappedToContent: true, "").AddMapping("Description", 2);
		crawledPropertyCategory.AddProperty("TOPIC", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("HELPAWSKEYWORD", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory = FindCategory("D5CDD502-2E9C-101B-9397-08002B2CF9AE");
		crawledPropertyCategory.AddProperty("2", isEnum: true, mappedToContent: true, "urn:schemas-microsoft-com:office:office#Category");
		crawledPropertyCategory.AddProperty("3", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("8", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("13", isEnum: true, mappedToContent: false, "urn:schemas-microsoft-com:office:office#partTitles");
		crawledPropertyCategory.AddProperty("14", isEnum: true, mappedToContent: true, "urn:schemas-microsoft-com:office:office#Manager");
		crawledPropertyCategory.AddProperty("15", isEnum: true, mappedToContent: false, "urn:schemas-microsoft-com:office:office#Company");
		crawledPropertyCategory.AddProperty("ContentTypeId", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("0xf", isEnum: true, mappedToContent: false, "urn:schemas-microsoft-com:office:office#Company");
		crawledPropertyCategory = FindCategory("D5CDD505-2E9C-101B-9397-08002B2CF9AE");
		crawledPropertyCategory.AddProperty("TaxKeyword", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ContentTypeId", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("_dlc_DocIdItemGuid", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory = FindCategory("00130329-0000-0130-C000-000000131346");
		crawledPropertyCategory.AddProperty("ChangeID", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ChangeID").AddMapping("ChangeID", 0);
		crawledPropertyCategory.AddProperty("ChangeIDEnd", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ChangeIDEnd").AddMapping("ChangeIDEnd", 0);
		crawledPropertyCategory.AddProperty("Community_MembersCount", isEnum: false, mappedToContent: false, "").AddMapping("CommunityMembersCount", 0);
		crawledPropertyCategory.AddProperty("Community_RepliesCount", isEnum: false, mappedToContent: false, "").AddMapping("CommunityRepliesCount", 0);
		crawledPropertyCategory.AddProperty("Community_TopicsCount", isEnum: false, mappedToContent: false, "").AddMapping("CommunityTopicsCount", 0);
		crawledPropertyCategory.AddProperty("CrawlLogLevel", isEnum: false, mappedToContent: false, "").AddMapping("CrawlLogLevel", 0);
		crawledPropertyCategory.AddProperty("CRC", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#CRC").AddMapping("CRC", 0);
		crawledPropertyCategory.AddProperty("ObjectID", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ObjectID").AddMapping("CrawlObjectID", 0);
		crawledPropertyCategory.AddProperty("ows__dlc_DocId", isEnum: false, mappedToContent: true, "").AddMapping("DlcDocId", 0).AddMapping("ExcludeFromSummary", 4);
		crawledPropertyCategory.AddProperty("ows__dlc_DocIdUrl", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows__UIVersionString", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_AlternateThumbnailUrl", isEnum: false, mappedToContent: false, "").AddMapping("PictureThumbnailURL", 0);
		crawledPropertyCategory.AddProperty("ows_Announcement_x0020_Expires", isEnum: false, mappedToContent: false, "").AddMapping("ExpirationTime", 0);
		crawledPropertyCategory.AddProperty("ows_Assigned_x0020_To", isEnum: false, mappedToContent: true, "").AddMapping("AssignedTo", 1);
		crawledPropertyCategory.AddProperty("ows_AssignedTo", isEnum: false, mappedToContent: true, "").AddMapping("AssignedTo", 0);
		crawledPropertyCategory.AddProperty("ows_Attributes", isEnum: false, mappedToContent: false, "").AddMapping("Contents", 5);
		crawledPropertyCategory.AddProperty("ows_AuthorUserId", isEnum: false, mappedToContent: false, "").AddMapping("CreatedById", 0);
		crawledPropertyCategory.AddProperty("ows_BaseName", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ows_BaseName").AddMapping("Title", 4);
		crawledPropertyCategory.AddProperty("ows_BestAnswerId", isEnum: false, mappedToContent: false, "").AddMapping("DiscussionBestAnswerID", 0);
		crawledPropertyCategory.AddProperty("ows_Body", isEnum: false, mappedToContent: false, "").AddMapping("DiscussionPost", 0).AddMapping("Contents", 4);
		crawledPropertyCategory.AddProperty("ows_BodyAndMore", isEnum: false, mappedToContent: false, "").AddMapping("ContentExcludeFromSummaries", 29);
		crawledPropertyCategory.AddProperty("ows_CategoriesLookup", isEnum: false, mappedToContent: true, "").AddMapping("DiscussionCategory", 0);
		crawledPropertyCategory.AddProperty("ows_Category", isEnum: false, mappedToContent: true, "").AddMapping("DiscussionCategory", 1);
		crawledPropertyCategory.AddProperty("ows_Cell_x0020_Phone", isEnum: false, mappedToContent: true, "").AddMapping("MobilePhone", 2);
		crawledPropertyCategory.AddProperty("ows_CellPhone", isEnum: false, mappedToContent: true, "").AddMapping("MobilePhone", 1);
		crawledPropertyCategory.AddProperty("ows_Company", isEnum: false, mappedToContent: true, "").AddMapping("OrgNames", 1);
		crawledPropertyCategory.AddProperty("ows_ConnectionType", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_Content", isEnum: false, mappedToContent: false, "").AddMapping("Contents", 6);
		crawledPropertyCategory.AddProperty("ows_ContentData", isEnum: false, mappedToContent: false, "").AddMapping("ContentExcludeFromSummaries", 24);
		crawledPropertyCategory.AddProperty("ows_ContentType", isEnum: false, mappedToContent: false, "").AddMapping("ContentType", 1).AddMapping("SPContentType", 0);
		crawledPropertyCategory.AddProperty("ows_Created", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_Created_x0020_By", isEnum: false, mappedToContent: true, "").AddMapping("CreatedBy", 0);
		crawledPropertyCategory.AddProperty("ows_Created_x0020_Date", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_DefinitionID", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_Department", isEnum: false, mappedToContent: true, "").AddMapping("Department", 1);
		crawledPropertyCategory.AddProperty("ows_DescendantLikesCount", isEnum: false, mappedToContent: false, "").AddMapping("DiscussionLikesCount", 0);
		crawledPropertyCategory.AddProperty("ows_Description", isEnum: false, mappedToContent: true, "urn:schemas-microsoft-com:office:office#ows_Description").AddMapping("Description", 5);
		crawledPropertyCategory.AddProperty("ows_DocIcon", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_Edit", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_EMail", isEnum: false, mappedToContent: true, "").AddMapping("WorkEmail", 1);
		crawledPropertyCategory.AddProperty("ows_EMail_x0020_", isEnum: false, mappedToContent: true, "").AddMapping("WorkEmail", 2);
		crawledPropertyCategory.AddProperty("ows_eMailSubscribers", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_eMailUnsubscribed", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_EncodedAbsThumbnailUrl", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ows_EncodedAbsThumbnailUrl").AddMapping("PictureThumbnailURL", 1);
		crawledPropertyCategory.AddProperty("ows_End_Anchor", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ows_End_Anchor").AddMapping("EndAnchor", 0);
		crawledPropertyCategory.AddProperty("ows_End_x0020_Date", isEnum: false, mappedToContent: false, "").AddMapping("EndDate", 0);
		crawledPropertyCategory.AddProperty("ows_EndDate", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_Expires", isEnum: false, mappedToContent: false, "").AddMapping("ExpirationTime", 1);
		crawledPropertyCategory.AddProperty("ows_File_x0020_Type", isEnum: false, mappedToContent: false, "").AddMapping("FileExtension", 1).AddMapping("SecondaryFileExtension", 1)
			.AddMapping("FileType", 1);
		crawledPropertyCategory.AddProperty("ows_FileDirRef", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_FileLeafRef", isEnum: false, mappedToContent: false, "").AddMapping("ContentExcludeFromSummaries", 6).AddMapping("Filename", 0);
		crawledPropertyCategory.AddProperty("ows_FileRef", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_FileSizeDisplay", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_FileType", isEnum: false, mappedToContent: false, "").AddMapping("FileExtension", 2).AddMapping("SecondaryFileExtension", 0);
		crawledPropertyCategory.AddProperty("ows_First_x0020_Name", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("ows_FirstName", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("ows_FolderChildCount", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ows_FolderChildCount");
		crawledPropertyCategory.AddProperty("ows_Full_x0020_Name", isEnum: false, mappedToContent: true, "").AddMapping("UserName", 2);
		crawledPropertyCategory.AddProperty("ows_FullName", isEnum: false, mappedToContent: true, "").AddMapping("UserName", 1);
		crawledPropertyCategory.AddProperty("ows_Home_x0020_Phone", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("ows_HomePhone", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("ows_Image_x0020_CreateDate", isEnum: false, mappedToContent: false, "").AddMapping("DisplayDate", 1).AddMapping("ImageDateCreated", 1);
		crawledPropertyCategory.AddProperty("ows_ImageCreateDate", isEnum: false, mappedToContent: false, "").AddMapping("DisplayDate", 0).AddMapping("ImageDateCreated", 0);
		crawledPropertyCategory.AddProperty("ows_ImageHeight", isEnum: false, mappedToContent: false, "").AddMapping("PictureHeight", 0);
		crawledPropertyCategory.AddProperty("ows_ImageSize", isEnum: false, mappedToContent: false, "").AddMapping("Size", 1);
		crawledPropertyCategory.AddProperty("ows_Image", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_ImageWidth", isEnum: false, mappedToContent: false, "").AddMapping("PictureWidth", 0);
		crawledPropertyCategory.AddProperty("ows_IsData", isEnum: false, mappedToContent: true, "urn:schemas-microsoft-com:office:office#ows_IsData").AddMapping("IsData", 0);
		crawledPropertyCategory.AddProperty("IsData", isEnum: true, mappedToContent: true, "urn:schemas-microsoft-com:office:office#IsData").AddMapping("IsData", 2);
		crawledPropertyCategory.AddProperty("ows_IsDefaultView", isEnum: false, mappedToContent: false, "").AddMapping("IsDefaultView", 0);
		crawledPropertyCategory.AddProperty("ows_IsEmptyList", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ows_IsEmptyList").AddMapping("IsEmptyList", 0);
		crawledPropertyCategory.AddProperty("ows_isItem", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ows_isItem").AddMapping("IsListItem", 0);
		crawledPropertyCategory.AddProperty("ows_IsMyDocuments", isEnum: false, mappedToContent: true, "urn:schemas-microsoft-com:office:office#ows_IsMyDocuments").AddMapping("IsMyDocuments", 0);
		crawledPropertyCategory.AddProperty("ows_IsReport", isEnum: false, mappedToContent: true, "urn:schemas-microsoft-com:office:office#ows_IsReport").AddMapping("IsReport", 0);
		crawledPropertyCategory.AddProperty("IsReport", isEnum: true, mappedToContent: true, "urn:schemas-microsoft-com:office:office#IsReport").AddMapping("IsReport", 2);
		crawledPropertyCategory.AddProperty("ows_Issue_x0020_Status", isEnum: false, mappedToContent: true, "").AddMapping("Status", 0);
		crawledPropertyCategory.AddProperty("ows_ItemChildCount", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ows_ItemChildCount").AddMapping("ReplyCount", 1);
		crawledPropertyCategory.AddProperty("ows_ItemURL", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ows_ItemURL");
		crawledPropertyCategory.AddProperty("ows_Job_x0020_Title", isEnum: false, mappedToContent: true, "").AddMapping("JobTitle", 3);
		crawledPropertyCategory.AddProperty("ows_JobTitle", isEnum: false, mappedToContent: true, "").AddMapping("JobTitle", 2);
		crawledPropertyCategory.AddProperty("ows_Keywords", isEnum: false, mappedToContent: true, "").AddMapping("Keywords", 0);
		crawledPropertyCategory.AddProperty("ows_Last_x0020_Modified", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_Last_x0020_Name", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("ows_LastName", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("ows_LastReplyBy", isEnum: false, mappedToContent: false, "").AddMapping("ContentExcludeFromSummaries", 34);
		crawledPropertyCategory.AddProperty("ows_LikedBy", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_LikesCount", isEnum: false, mappedToContent: false, "").AddMapping("LikesCount", 0);
		crawledPropertyCategory.AddProperty("ows_LinkFilename", isEnum: false, mappedToContent: false, "").AddMapping("ContentExcludeFromSummaries", 7);
		crawledPropertyCategory.AddProperty("ows_LinkFilenameNoMenu", isEnum: false, mappedToContent: false, "").AddMapping("ContentExcludeFromSummaries", 8);
		crawledPropertyCategory.AddProperty("ows_ListID", isEnum: false, mappedToContent: false, "").AddMapping("ListID", 0).AddMapping("ContentExcludeFromSummaries", 9)
			.AddMapping("NormListID", 0);
		crawledPropertyCategory.AddProperty("ows_ListItemID", isEnum: false, mappedToContent: false, "").AddMapping("ListItemID", 0);
		crawledPropertyCategory.AddProperty("ows_Location", isEnum: false, mappedToContent: true, "").AddMapping("Location", 0);
		crawledPropertyCategory.AddProperty("ows_Manager", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("ows_MediaLinkDescription", isEnum: false, mappedToContent: false, "").AddMapping("AttachmentDescription", 0);
		crawledPropertyCategory.AddProperty("ows_MediaLinkType", isEnum: false, mappedToContent: false, "").AddMapping("AttachmentType", 0);
		crawledPropertyCategory.AddProperty("ows_MediaLinkUISnippet", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_MediaLinkURI", isEnum: false, mappedToContent: false, "").AddMapping("AttachmentURI", 0);
		crawledPropertyCategory.AddProperty("ows_MemberLookup", isEnum: false, mappedToContent: false, "").AddMapping("ContentExcludeFromSummaries", 36);
		crawledPropertyCategory.AddProperty("ows_MicroBlogType", isEnum: false, mappedToContent: false, "").AddMapping("MicroBlogType", 0);
		crawledPropertyCategory.AddProperty("ows_Modified", isEnum: false, mappedToContent: false, "").AddMapping("LastModifiedTimeForRetention", 0).AddMapping("LastModifiedTime", 4);
		crawledPropertyCategory.AddProperty("ows_Modified_x0020_By", isEnum: false, mappedToContent: true, "").AddMapping("ModifiedBy", 1);
		crawledPropertyCategory.AddProperty("ows_ModifiedBy", isEnum: false, mappedToContent: true, "").AddMapping("ModifiedBy", 0);
		crawledPropertyCategory.AddProperty("ows_MyEditor", isEnum: false, mappedToContent: false, "").AddMapping("ContentExcludeFromSummaries", 32);
		crawledPropertyCategory.AddProperty("ows_Name", isEnum: false, mappedToContent: true, "").AddMapping("Account", 0);
		crawledPropertyCategory.AddProperty("ows_Note", isEnum: false, mappedToContent: true, "").AddMapping("Notes", 0);
		crawledPropertyCategory.AddProperty("ows_Notes", isEnum: false, mappedToContent: true, "").AddMapping("AboutMe", 1).AddMapping("Notes", 1);
		crawledPropertyCategory.AddProperty("ows_ParentItemEditor", isEnum: false, mappedToContent: false, "").AddMapping("ContentExcludeFromSummaries", 31);
		crawledPropertyCategory.AddProperty("ows_PeopleCount", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_PeopleList", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_Percent_x0020_Complete", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_Percent_x0020_Completed", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_PercentComplete", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_PersonViewMinimal", isEnum: false, mappedToContent: false, "").AddMapping("ContentExcludeFromSummaries", 33);
		crawledPropertyCategory.AddProperty("ows_Picture", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_PictureURL", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ows_PictureURL").AddMapping("PictureURL", 0);
		crawledPropertyCategory.AddProperty("ows_PostAuthor", isEnum: false, mappedToContent: false, "").AddMapping("PostAuthor", 0);
		crawledPropertyCategory.AddProperty("ows_PostSource", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_Priority", isEnum: false, mappedToContent: true, "").AddMapping("Priority", 0);
		crawledPropertyCategory.AddProperty("ows_ProgId", isEnum: false, mappedToContent: false, "").AddMapping("ProgID", 0);
		crawledPropertyCategory.AddProperty("ows_Purpose", isEnum: false, mappedToContent: true, "").AddMapping("Purpose", 0);
		crawledPropertyCategory.AddProperty("ows_RobotsNoIndex", isEnum: false, mappedToContent: false, "").AddMapping("RobotsNoIndex", 0);
		crawledPropertyCategory.AddProperty("ows_ReferenceID", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_RefReply", isEnum: false, mappedToContent: false, "").AddMapping("ContentExcludeFromSummaries", 25);
		crawledPropertyCategory.AddProperty("ows_RefRoot", isEnum: false, mappedToContent: false, "").AddMapping("ContentExcludeFromSummaries", 26);
		crawledPropertyCategory.AddProperty("ows_ReplyCount", isEnum: false, mappedToContent: false, "").AddMapping("ReplyCount", 0);
		crawledPropertyCategory.AddProperty("ows_ReplyNoGif", isEnum: false, mappedToContent: false, "").AddMapping("ContentExcludeFromSummaries", 28);
		crawledPropertyCategory.AddProperty("ows_RootPostID", isEnum: false, mappedToContent: false, "").AddMapping("RootPostID", 0);
		crawledPropertyCategory.AddProperty("ows_RootPostOwnerID", isEnum: false, mappedToContent: false, "").AddMapping("RootPostOwnerID", 0);
		crawledPropertyCategory.AddProperty("ows_RootPostUniqueID", isEnum: false, mappedToContent: false, "").AddMapping("RootPostUniqueID", 0);
		crawledPropertyCategory.AddProperty("ows_SearchContent", isEnum: false, mappedToContent: true, "").AddMapping("Contents", 3).AddMapping("FullPostBody", 0);
		crawledPropertyCategory.AddProperty("ows_ServerRedirectedUrl", isEnum: false, mappedToContent: false, "").AddMapping("ServerRedirectedURL", 1);
		crawledPropertyCategory.AddProperty("ows_ServerRedirectedEmbedUrl", isEnum: false, mappedToContent: false, "").AddMapping("ServerRedirectedEmbedURL", 0);
		crawledPropertyCategory.AddProperty("ows_ServerRedirectedPreviewUrl", isEnum: false, mappedToContent: false, "").AddMapping("ServerRedirectedPreviewURL", 0);
		crawledPropertyCategory.AddProperty("ows_SharedWithInternal", isEnum: false, mappedToContent: true, "urn:schemas-microsoft-com:office:office#ows_SharedWithInternal").AddMapping("SharedWithInternal", 0);
		crawledPropertyCategory.AddProperty("ows_SiteDescription", isEnum: false, mappedToContent: true, "urn:schemas-microsoft-com:office:office#ows_SiteDescription").AddMapping("Description", 7).AddMapping("SiteDescription", 0);
		crawledPropertyCategory.AddProperty("ows_SiteID", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ows_SiteID").AddMapping("SiteID", 0).AddMapping("ContentExcludeFromSummaries", 11)
			.AddMapping("NormSiteID", 0);
		crawledPropertyCategory.AddProperty("ows_SiteName", isEnum: false, mappedToContent: false, "").AddMapping("SiteTitle", 0);
		crawledPropertyCategory.AddProperty("ows_SPSDescription", isEnum: false, mappedToContent: true, "urn:schemas-microsoft-com:office:office#ows_SPSDescription").AddMapping("Description", 6);
		crawledPropertyCategory.AddProperty("ows_SPSiteURL", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ows_SPSiteURL").AddMapping("SPSiteURL", 0);
		crawledPropertyCategory.AddProperty("ows_Start_x0020_date", isEnum: false, mappedToContent: false, "").AddMapping("StartDate", 0);
		crawledPropertyCategory.AddProperty("ows_StartDate", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_Task_x0020_Status", isEnum: false, mappedToContent: true, "").AddMapping("Status", 1);
		crawledPropertyCategory.AddProperty("ows_TaxKeyword", isEnum: false, mappedToContent: true, "").AddMapping("ExcludeFromSummary", 5);
		crawledPropertyCategory.AddProperty("ows_Threading", isEnum: false, mappedToContent: false, "").AddMapping("ContentExcludeFromSummaries", 27);
		crawledPropertyCategory.AddProperty("ows_Title", isEnum: false, mappedToContent: false, "").AddMapping("Title", 10);
		crawledPropertyCategory.AddProperty("ows_URL", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ows_URL").AddMapping("OWS_URL", 0);
		crawledPropertyCategory.AddProperty("ows_URL_Anchor", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#ows_URL_Anchor").AddMapping("URLAnchor", 0);
		crawledPropertyCategory.AddProperty("ows_WebId", isEnum: false, mappedToContent: false, "").AddMapping("WebId", 0).AddMapping("NormWebID", 0);
		crawledPropertyCategory.AddProperty("ows_GroupId", isEnum: false, mappedToContent: false, "").AddMapping("GroupId", 0);
		crawledPropertyCategory.AddProperty("ows_DepartmentId", isEnum: false, mappedToContent: false, "").AddMapping("DepartmentId", 0);
		crawledPropertyCategory.AddProperty("ows_GeoLocation", isEnum: false, mappedToContent: false, "").AddMapping("GeoLocation", 0);
		crawledPropertyCategory.AddProperty("ows_eDiscoveryAttributeFilter", isEnum: false, mappedToContent: false, "").AddMapping("eDiscoveryAttributeFilter", 0);
		crawledPropertyCategory.AddProperty("ows_Wiki_x0020_Page_x0020_Categories", isEnum: false, mappedToContent: true, "").AddMapping("WikiCategory", 0);
		crawledPropertyCategory.AddProperty("ows_Work_x0020_Fax", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("ows_Work_x0020_Phone", isEnum: false, mappedToContent: true, "").AddMapping("WorkPhone", 2);
		crawledPropertyCategory.AddProperty("ows_WorkAddress", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("ows_WorkCity", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("ows_WorkCountry", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("ows_WorkFax", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("ows_WorkPhone", isEnum: false, mappedToContent: true, "").AddMapping("WorkPhone", 1);
		crawledPropertyCategory.AddProperty("ows_WorkState", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("ows_WorkZip", isEnum: false, mappedToContent: true, "");
		crawledPropertyCategory.AddProperty("PHFlags", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#PHFlags").AddMapping("PHFlags", 0);
		crawledPropertyCategory.AddProperty("SecurityId", isEnum: false, mappedToContent: false, "urn:schemas-microsoft-com:office:office#SecurityId").AddMapping("SecurityId", 0).AddMapping("ContentExcludeFromSummaries", 12);
		crawledPropertyCategory.AddProperty("ows_VideoSetDescription", isEnum: false, mappedToContent: false, "").AddMapping("Description", 3).AddMapping("Contents", 0);
		crawledPropertyCategory.AddProperty("ows_VideoWidthInPixels", isEnum: false, mappedToContent: false, "").AddMapping("PictureWidth", 1);
		crawledPropertyCategory.AddProperty("ows_VideoHeightInPixels", isEnum: false, mappedToContent: false, "").AddMapping("PictureHeight", 1);
		crawledPropertyCategory.AddProperty("ows_ContentTypeId", isEnum: false, mappedToContent: false, "").AddMapping("ContentTypeId", 0).AddMapping("ContentExcludeFromSummaries", 13);
		crawledPropertyCategory.AddProperty("ows_PeopleInMedia", isEnum: false, mappedToContent: false, "").AddMapping("PeopleInMedia", 0);
		crawledPropertyCategory.AddProperty("ows_MediaLengthInSeconds", isEnum: false, mappedToContent: false, "").AddMapping("MediaDuration", 0);
		crawledPropertyCategory.AddProperty("ows_VideoSetDefaultEncoding", isEnum: false, mappedToContent: false, "").AddMapping("DefaultEncodingURL", 0);
		crawledPropertyCategory.AddProperty("ows_VideoSetUserOverrideEncoding", isEnum: false, mappedToContent: false, "").AddMapping("UserEncodingURL", 0);
		crawledPropertyCategory.AddProperty("ows_VideoSetExternalLink", isEnum: false, mappedToContent: false, "").AddMapping("ExternalMediaURL", 0);
		crawledPropertyCategory.AddProperty("ows_ProductCatalogGroupNumber", isEnum: false, mappedToContent: false, "").AddMapping("ProductCatalogGroupNumberOWSTEXT", 0);
		crawledPropertyCategory.AddProperty("ows_ProductCatalogItemNumber", isEnum: false, mappedToContent: false, "").AddMapping("UsageAnalyticsId", 1).AddMapping("UsageEventItemId", 0);
		crawledPropertyCategory.AddProperty("LogoURL", isEnum: false, mappedToContent: false, "").AddMapping("SiteLogo", 0);
		crawledPropertyCategory.AddProperty("ows_ParentURL", isEnum: false, mappedToContent: false, "").AddMapping("ParentLink", 0);
		crawledPropertyCategory.AddProperty("ows_ProductCatalogLanguageTag", isEnum: false, mappedToContent: false, "").AddMapping("language", 0);
		crawledPropertyCategory.AddProperty("ows_EduEntityId", isEnum: false, mappedToContent: false, "").AddMapping("EduEntityId", 0);
		crawledPropertyCategory.AddProperty("ows_EduAssignmentCategory", isEnum: false, mappedToContent: false, "").AddMapping("EduAssignmentCategory", 0);
		crawledPropertyCategory.AddProperty("ows_EduAssignmentFormat", isEnum: false, mappedToContent: false, "").AddMapping("EduAssignmentFormat", 0);
		crawledPropertyCategory.AddProperty("ows_EduMaximumScore", isEnum: false, mappedToContent: false, "").AddMapping("EduMaximumScore", 0);
		crawledPropertyCategory.AddProperty("ows_NotebookType", isEnum: false, mappedToContent: false, "").AddMapping("NotebookType", 0);
		crawledPropertyCategory.AddProperty("ows_FolderType", isEnum: false, mappedToContent: false, "").AddMapping("FolderType", 0);
		crawledPropertyCategory.AddProperty("ows_DefaultSectionNames", isEnum: false, mappedToContent: false, "").AddMapping("DefaultSectionNames", 0);
		crawledPropertyCategory.AddProperty("ows_CultureName", isEnum: false, mappedToContent: false, "").AddMapping("CultureName", 0);
		crawledPropertyCategory.AddProperty("ows_AppVersion", isEnum: false, mappedToContent: false, "").AddMapping("AppVersion", 0);
		crawledPropertyCategory.AddProperty("ows_Owner", isEnum: false, mappedToContent: false, "").AddMapping("Owner", 0);
		crawledPropertyCategory.AddProperty("ows_Is_Collaboration_Space_Locked", isEnum: false, mappedToContent: false, "").AddMapping("Is_Collaboration_Space_Locked", 0);
		crawledPropertyCategory.AddProperty("ows_Teachers", isEnum: false, mappedToContent: false, "").AddMapping("Teachers", 0);
		crawledPropertyCategory.AddProperty("ows_Students", isEnum: false, mappedToContent: false, "").AddMapping("Students", 0);
		crawledPropertyCategory.AddProperty("ows_Student_Groups", isEnum: false, mappedToContent: false, "").AddMapping("Student_Groups", 0);
		crawledPropertyCategory.AddProperty("ows_Has_Teacher_Only_SectionGroup", isEnum: false, mappedToContent: false, "").AddMapping("Has_Teacher_Only_SectionGroup", 0);
		crawledPropertyCategory.AddProperty("ows_Leaders", isEnum: false, mappedToContent: false, "").AddMapping("Leaders", 0);
		crawledPropertyCategory.AddProperty("ows_Members", isEnum: false, mappedToContent: false, "").AddMapping("Members", 0);
		crawledPropertyCategory.AddProperty("ows_Member_Groups", isEnum: false, mappedToContent: false, "").AddMapping("Member_Groups", 0);
		crawledPropertyCategory.AddProperty("ows_Has_Leader_Only_SectionGroup", isEnum: false, mappedToContent: false, "").AddMapping("Has_Leader_Only_SectionGroup", 0);
		crawledPropertyCategory.AddProperty("ows_DMSDocAccessRight", isEnum: false, mappedToContent: false, "").AddMapping("DMSDocAccessRight", 0);
		crawledPropertyCategory.AddProperty("ows_DMSLeaseTerm", isEnum: false, mappedToContent: false, "").AddMapping("DMSLeaseTerm", 0);
		crawledPropertyCategory.AddProperty("ows_DMSDocTitle", isEnum: false, mappedToContent: false, "").AddMapping("DMSDocTitle", 0);
		crawledPropertyCategory.AddProperty("ows_DMSDocAuthor", isEnum: false, mappedToContent: false, "").AddMapping("DMSDocAuthor", 0);
		crawledPropertyCategory.AddProperty("ows_DMSDocAuthorURL", isEnum: false, mappedToContent: false, "").AddMapping("OriginalPath", 4);
		crawledPropertyCategory.AddProperty("ows_DMSAbstract", isEnum: false, mappedToContent: false, "").AddMapping("Description", 9);
		crawledPropertyCategory.AddProperty("ows_DMSCoverImage", isEnum: false, mappedToContent: false, "").AddMapping("PictureThumbnailURL", 2);
		crawledPropertyCategory.AddProperty("ows_DMSCategory", isEnum: false, mappedToContent: false, "").AddMapping("ows_MetadataFacetInfo", 1);
		crawledPropertyCategory.AddProperty("ows_DMSReleaseDate", isEnum: false, mappedToContent: false, "").AddMapping("StartDate", 1);
		crawledPropertyCategory.AddProperty("ows_UniqueID", isEnum: false, mappedToContent: false, "").AddMapping("UniqueID", 1).AddMapping("ContentExcludeFromSummaries", 15)
			.AddMapping("NormUniqueID", 1);
		crawledPropertyCategory.AddProperty("IsPublishingCatalog", isEnum: false, mappedToContent: false, "").AddMapping("IsPublishingCatalog", 0);
		crawledPropertyCategory.AddProperty("PublishingCatalogSettings", isEnum: false, mappedToContent: false, "").AddMapping("PublishingCatalogSettings", 0);
		crawledPropertyCategory.AddProperty("ListUrl", isEnum: false, mappedToContent: false, "").AddMapping("ListUrl", 0);
		crawledPropertyCategory.AddProperty("ows_DocumentSetDescription", isEnum: false, mappedToContent: false, "").AddMapping("Description", 4).AddMapping("Contents", 1);
		crawledPropertyCategory.AddProperty("ows_SPVersion", isEnum: false, mappedToContent: false, "").AddMapping("SPVersion", 0);
		crawledPropertyCategory.AddProperty("ows_EncodedAbsUrl", isEnum: false, mappedToContent: false, "").AddMapping("DefaultEncodingURL", 1);
		crawledPropertyCategory.AddProperty("WebTemplate", isEnum: false, mappedToContent: false, "").AddMapping("WebTemplate", 0);
		crawledPropertyCategory.AddProperty("ows_VideoSetRenditionsInfo", isEnum: false, mappedToContent: false, "").AddMapping("VideoSetRenditionsInfo", 0);
		crawledPropertyCategory.AddProperty("TermTitle", isEnum: false, mappedToContent: false, "").AddMapping("Title", 2);
		crawledPropertyCategory.AddProperty("ows_AverageRating", isEnum: false, mappedToContent: false, "").AddMapping("AverageRating", 0);
		crawledPropertyCategory.AddProperty("ows_RatingCount", isEnum: false, mappedToContent: false, "").AddMapping("RatingCount", 0);
		crawledPropertyCategory.AddProperty("Item.Path", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("Item.Extension", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("Item.UniqueWebId", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("Item.ParentId", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_PublishingContact", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_PublishingPageLayout", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("EntityNamespace", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_SitemapChangeFrequency", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("EntityName", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_VideoProcessingStatus", isEnum: false, mappedToContent: false, "").AddMapping("VideoProcessingStatus", 0);
		crawledPropertyCategory.AddProperty("ows_ItemCategory", isEnum: false, mappedToContent: false, "").AddMapping("ItemCategory", 0);
		crawledPropertyCategory.AddProperty("ows_ChannelVersion", isEnum: false, mappedToContent: false, "").AddMapping("ChannelVersion", 0);
		crawledPropertyCategory.AddProperty("ows_TileColor", isEnum: false, mappedToContent: false, "").AddMapping("TileColor", 0);
		crawledPropertyCategory.AddProperty("ows_SpotlightVideos", isEnum: false, mappedToContent: false, "").AddMapping("SpotlightVideos", 0);
		crawledPropertyCategory.AddProperty("ows_LinkingUrl", isEnum: false, mappedToContent: false, "").AddMapping("LinkingUrl", 0);
		crawledPropertyCategory.AddProperty("IsExternalContent", isEnum: false, mappedToContent: false, string.Empty).AddMapping("IsExternalContent", 0);
		crawledPropertyCategory.AddProperty("ows_SharedWithDetails", isEnum: false, mappedToContent: false, "").AddMapping("SharedWithDetails", 0);
		crawledPropertyCategory.AddProperty("ows_HideFromDelve", isEnum: false, mappedToContent: false, "").AddMapping("HideFromDelve", 0);
		crawledPropertyCategory.AddProperty("ows_IsOneNotePage", isEnum: false, mappedToContent: false, "").AddMapping("IsOneNotePage", 0);
		crawledPropertyCategory.AddProperty("ows_Html_x0020_File_x0020_Type", isEnum: false, mappedToContent: false, "").AddMapping("HtmlFileType", 0);
		crawledPropertyCategory.AddProperty("ows_ParentUniqueId", isEnum: false, mappedToContent: false, "").AddMapping("ParentId", 0);
		crawledPropertyCategory.AddProperty("ows_InRecycleBin", isEnum: false, mappedToContent: false, "").AddMapping("IsInRecycleBin", 1);
		crawledPropertyCategory.AddProperty("ows__STS_x0020_Hashtags", isEnum: false, mappedToContent: false, "").AddMapping("STSHashtagsCollection", 0);
		crawledPropertyCategory.AddProperty("ows__STS_x0020_AppliedHashtags", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("ows_fAllDayEvent", isEnum: false, mappedToContent: false, string.Empty).AddMapping("IsAllDayEvent", 0);
		crawledPropertyCategory.AddProperty("ows_DocumentLink", isEnum: false, mappedToContent: false, "").AddMapping("DocumentLink", 0);
		crawledPropertyCategory.AddProperty("ThemePrimary", isEnum: false, mappedToContent: false, "").AddMapping("Color", 0);
		crawledPropertyCategory.AddProperty("ows_MediaServiceAutoTags", isEnum: false, mappedToContent: false, string.Empty).AddMapping("MediaServiceAutoTags", 0);
		crawledPropertyCategory.AddProperty("ows_MediaServiceLocation", isEnum: false, mappedToContent: false, string.Empty).AddMapping("MediaServiceLocation", 0);
		crawledPropertyCategory.AddProperty("ows_IsHubSite", isEnum: false, mappedToContent: false, "").AddMapping("IsHubSite", 0);
		crawledPropertyCategory.AddProperty("ows_SiteTemplate", isEnum: false, mappedToContent: false, "").AddMapping("SiteTemplate", 0);
		crawledPropertyCategory.AddProperty("ows_SiteTemplateId", isEnum: false, mappedToContent: false, "").AddMapping("SiteTemplateId", 0);
		crawledPropertyCategory.AddProperty("ows_IRMProtected", isEnum: false, mappedToContent: false, "").AddMapping("IRMProtected", 0);
		crawledPropertyCategory.AddProperty("ows_IRMTemplateName", isEnum: false, mappedToContent: false, "").AddMapping("IRMTemplateName", 0);
		crawledPropertyCategory.AddProperty("ows_Restricted", isEnum: false, mappedToContent: false, "").AddMapping("Restricted", 0);
		crawledPropertyCategory.AddProperty("ows_ViewableByExternalUsers", isEnum: false, mappedToContent: false, "").AddMapping("ViewableByExternalUsers", 0);
		crawledPropertyCategory.AddProperty("ows_ViewableByAnonymousUsers", isEnum: false, mappedToContent: false, "").AddMapping("ViewableByAnonymousUsers", 0);
		crawledPropertyCategory.AddProperty("ows_WebApplicationId", isEnum: false, mappedToContent: false, "").AddMapping("WebApplicationId", 0);
		crawledPropertyCategory.AddProperty("ows_ContentDatabaseId", isEnum: false, mappedToContent: false, "").AddMapping("ContentDatabaseId", 0);
		crawledPropertyCategory.AddProperty("ows_LastSharedByUser", isEnum: false, mappedToContent: false, "").AddMapping("LastSharedByUser", 0);
		crawledPropertyCategory.AddProperty("ows_LastSharedByTime", isEnum: false, mappedToContent: false, "").AddMapping("LastSharedByTime", 0);
		crawledPropertyCategory.AddProperty("ows__ComplianceTag", isEnum: false, mappedToContent: false, "").AddMapping("ComplianceTag", 0);
		crawledPropertyCategory.AddProperty("ows__ComplianceTagWrittenTime", isEnum: false, mappedToContent: false, "").AddMapping("ComplianceTagWrittenTime", 0);
		crawledPropertyCategory.AddProperty("ows_ComplianceAssetId", isEnum: false, mappedToContent: false, "").AddMapping("ComplianceAssetId", 0);
		crawledPropertyCategory.AddProperty("ows_TagEventDate", isEnum: false, mappedToContent: false, "").AddMapping("TagEventDate", 0);
		crawledPropertyCategory.AddProperty("ows_BannerImageUrl", isEnum: false, mappedToContent: false, "").AddMapping("PictureThumbnailURL", 4);
		crawledPropertyCategory.AddProperty("ows_PromotedState", isEnum: false, mappedToContent: false, "").AddMapping("PromotedState", 0);
		crawledPropertyCategory.AddProperty("ows_FirstPublishedDate", isEnum: false, mappedToContent: false, "").AddMapping("FirstPublishedDate", 0);
		crawledPropertyCategory = FindCategory("158D7563-AEFF-4dbf-BF16-4A1445F0366C");
		crawledPropertyCategory.AddProperty("ows_MetadataFacetInfo", isEnum: false, mappedToContent: false, "").AddMapping("ows_MetadataFacetInfo", 0).AddMapping("owsmetadatafacetinfo", 0)
			.AddMapping("ContentExcludeFromSummaries", 17);
		crawledPropertyCategory.AddProperty("ows_SPLocationInfo", isEnum: false, mappedToContent: false, "").AddMapping("ows_SPLocationInfo", 0);
		crawledPropertyCategory.AddProperty("ows_taxId_SPLocationInfo", isEnum: false, mappedToContent: false, "").AddMapping("ows_taxId_SPLocationInfo", 0);
		crawledPropertyCategory.AddProperty("ows_taxId_SPLocationList", isEnum: false, mappedToContent: false, "").AddMapping("ows_taxId_SPLocationList", 0).AddMapping("ContentExcludeFromSummaries", 19);
		crawledPropertyCategory.AddProperty("ows_taxId_SPLocationSite", isEnum: false, mappedToContent: false, "").AddMapping("ows_taxId_SPLocationSite", 0).AddMapping("SPWebUrl", 0);
		crawledPropertyCategory.AddProperty("owstaxIdSPLocationInfo", isEnum: false, mappedToContent: false, "").AddMapping("ows_taxId_SPLocationInfo", 1);
		crawledPropertyCategory.AddProperty("owstaxIdSPLocationList", isEnum: false, mappedToContent: false, "").AddMapping("ows_taxId_SPLocationList", 1);
		crawledPropertyCategory.AddProperty("owstaxIdSPLocationSite", isEnum: false, mappedToContent: false, "").AddMapping("ows_taxId_SPLocationSite", 1);
		crawledPropertyCategory.AddProperty("ows_taxId_MetadataAllTagsInfo", isEnum: false, mappedToContent: false, "").AddMapping("owstaxidmetadataalltagsinfo", 0).AddMapping("ContentExcludeFromSummaries", 21)
			.AddMapping("Tags", 3);
		crawledPropertyCategory.AddProperty("ows_taxId_ProductCatalogItemCategory", isEnum: false, mappedToContent: false, "").AddMapping("owstaxIdProductCatalogItemCategory", 0);
		crawledPropertyCategory.AddProperty("ProductCatalogItemCategory", isEnum: false, mappedToContent: false, "").AddMapping("ItemCategoryText", 0);
		crawledPropertyCategory.AddProperty("ows_taxId_VideoCategory", isEnum: false, mappedToContent: false, "").AddMapping("owstaxIdVideoPortalItemCategory", 0);
		crawledPropertyCategory = FindCategory("F29F85E0-4FF9-1068-AB91-08002B27B3D9");
		crawledPropertyCategory.AddProperty("12", isEnum: true, mappedToContent: false, "urn:schemas-microsoft-com:office:office#Created").AddMapping("Created", 1);
		crawledPropertyCategory.AddProperty("13", isEnum: true, mappedToContent: false, "urn:schemas-microsoft-com:office:office#LastSaved");
		crawledPropertyCategory.AddProperty("18", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("2", isEnum: true, mappedToContent: false, "urn:schemas-microsoft-com:office:office#Title").AddMapping("Title", 3).AddMapping("ContentExcludeFromSummaries", 22);
		crawledPropertyCategory.AddProperty("3", isEnum: true, mappedToContent: true, "urn:schemas-microsoft-com:office:office#Subject").AddMapping("DocSubject", 1);
		crawledPropertyCategory.AddProperty("4", isEnum: true, mappedToContent: false, "urn:schemas-microsoft-com:office:office#Author").AddMapping("Author", 3).AddMapping("MetadataAuthor", 3)
			.AddMapping("People", 4)
			.AddMapping("CreatedBy", 1);
		crawledPropertyCategory.AddProperty("5", isEnum: true, mappedToContent: false, "urn:schemas-microsoft-com:office:office#Keywords").AddMapping("DocKeywords", 0);
		crawledPropertyCategory.AddProperty("6", isEnum: true, mappedToContent: true, "urn:schemas-microsoft-com:office:office#Description").AddMapping("Description", 1).AddMapping("DocComments", 1)
			.AddMapping("ExcludeFromSummary", 3);
		crawledPropertyCategory.AddProperty("7", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory.AddProperty("8", isEnum: true, mappedToContent: false, "urn:schemas-microsoft-com:office:office#LastAuthor").AddMapping("ModifiedBy", 3).AddMapping("Author", 7);
		crawledPropertyCategory.AddProperty("9", isEnum: true, mappedToContent: false, "");
		crawledPropertyCategory = FindCategory("2EDEBA9A-0FA8-4020-8A8B-30C3CDF34CCD");
		crawledPropertyCategory.AddProperty("EntityName", isEnum: false, mappedToContent: false, "").AddMapping("EntityName", 0);
		crawledPropertyCategory.AddProperty("EntityNamespace", isEnum: false, mappedToContent: false, "").AddMapping("EntityNamespace", 0);
		crawledPropertyCategory.AddProperty("docaclmeta", isEnum: false, mappedToContent: false, "").AddMapping("docaclmeta", 0);
		crawledPropertyCategory = FindCategory("A373E438-7A87-11D3-B1C1-00C04F68155C");
		crawledPropertyCategory.AddProperty("Author", isEnum: false, mappedToContent: false, "").AddMapping("Author", 4).AddMapping("MetadataAuthor", 4)
			.AddMapping("People", 5);
		crawledPropertyCategory.AddProperty("lastaccessed", isEnum: false, mappedToContent: false, "").AddMapping("LastModifiedTime", 5);
		crawledPropertyCategory.AddProperty("creationdate", isEnum: false, mappedToContent: false, "");
		crawledPropertyCategory = FindCategory("ED280121-B677-4E2A-8FBC-0D9E2325B0A2");
		crawledPropertyCategory.AddProperty("ows_People", isEnum: false, mappedToContent: false, "").AddMapping("People", 0);
		crawledPropertyCategory.AddProperty("ows_q_TEXT_TranslationLanguage", isEnum: false, mappedToContent: false, "").AddMapping("DetectedLanguage", 1);
		crawledPropertyCategory.AddProperty("ows_q_USER_Author", isEnum: false, mappedToContent: false, "").AddMapping("AuthorOWSUSER", 0);
		crawledPropertyCategory.AddProperty("ows_q_DATE_Created", isEnum: false, mappedToContent: false, "").AddMapping("CreatedOWSDATE", 0);
		crawledPropertyCategory.AddProperty("ows_q_USER_Editor", isEnum: false, mappedToContent: false, "").AddMapping("EditorOWSUSER", 0).AddMapping("ModifiedById", 0);
		crawledPropertyCategory.AddProperty("ows_q_DATE_Expires", isEnum: false, mappedToContent: false, "").AddMapping("ExpiresOWSDATE", 0);
		crawledPropertyCategory.AddProperty("ows_q_DATE_Modified", isEnum: false, mappedToContent: false, "").AddMapping("ModifiedOWSDATE", 0);
		crawledPropertyCategory.AddProperty("ows_q_USER_PublishingContact", isEnum: false, mappedToContent: false, "").AddMapping("PublishingContactOWSUSER", 0);
		crawledPropertyCategory.AddProperty("ows_q_BOOL_PublishingIsFurlPage", isEnum: false, mappedToContent: false, "").AddMapping("PublishingIsFurlPageOWSBOOL", 0);
		crawledPropertyCategory.AddProperty("ows_q_URLH_PublishingPageLayout", isEnum: false, mappedToContent: false, "").AddMapping("PublishingPageLayoutOWSURLH", 0);
		crawledPropertyCategory.AddProperty("ows_q_BOOL_RobotsNoIndex", isEnum: false, mappedToContent: false, "").AddMapping("RobotsNoIndexOWSBOOL", 0);
		crawledPropertyCategory.AddProperty("ows_q_CHCS_SitemapChangeFrequency", isEnum: false, mappedToContent: false, "").AddMapping("SitemapChangeFrequencyOWSCHCS", 0);
		crawledPropertyCategory.AddProperty("ows_q_TEXT__UIVersionString", isEnum: false, mappedToContent: false, "").AddMapping("UIVersionStringOWSTEXT", 0);
		crawledPropertyCategory.AddProperty("ows_q_USER_SharedWithUsers", isEnum: false, mappedToContent: false, "").AddMapping("SharedWithUsersOWSUSER", 0);
		crawledPropertyCategory = FindCategory("012357BD-1113-171D-1F25-292BB0B0B0B0");
		crawledPropertyCategory.AddProperty("107", isEnum: true, mappedToContent: false, "").AddMapping("FallbackLanguage", 0);
		crawledPropertyCategory.AddProperty("3", isEnum: true, mappedToContent: false, "").AddMapping("Author", 5);
		crawledPropertyCategory.AddProperty("105", isEnum: true, mappedToContent: false, "").AddMapping("Author", 6);
		crawledPropertyCategory = FindCategory("FEA84DF6-A0FC-492C-9AA7-D28B8DCB08B3");
		crawledPropertyCategory.AddProperty("ows_r_IMGE_PublishingRollupImage", isEnum: false, mappedToContent: true, "").AddMapping("PublishingImage", 0).AddMapping("PublishingRollupImageOWSIMGEX", 0);
		crawledPropertyCategory.AddProperty("ows_r_IMGE_PublishingPageImage", isEnum: false, mappedToContent: true, "").AddMapping("PublishingImage", 1).AddMapping("PublishingPageImageOWSIMGEX", 0);
		crawledPropertyCategory.AddProperty("ows_r_MTXT_Body", isEnum: false, mappedToContent: true, "").AddMapping("BodyOWSMTXT", 1);
		crawledPropertyCategory.AddProperty("ows_r_HTML_PublishingPageContent", isEnum: false, mappedToContent: true, "").AddMapping("PublishingPageContentOWSHTML", 1);
		crawledPropertyCategory.AddProperty("ows_r_HTML_SBWPageContent1", isEnum: false, mappedToContent: true, "").AddMapping("SBWPageContent1OWSHTML", 1);
		crawledPropertyCategory.AddProperty("ows_r_MTXT_WikiField", isEnum: false, mappedToContent: true, "").AddMapping("WikiFieldOWSMTXT", 1);
		crawledPropertyCategory = FindCategory("64AE120F-487D-445A-8D5A-5258F99CB970");
		crawledPropertyCategory.AddProperty("Title", isEnum: false, mappedToContent: false, string.Empty).AddMapping("Title", 5);
		crawledPropertyCategory.AddProperty("Author", isEnum: false, mappedToContent: false, string.Empty).AddMapping("Author", 0).AddMapping("MetadataAuthor", 0)
			.AddMapping("People", 1);
		crawledPropertyCategory.AddProperty("MailSubject", isEnum: false, mappedToContent: false, string.Empty).AddMapping("Title", 6);
		crawledPropertyCategory.AddProperty("MailFrom", isEnum: false, mappedToContent: false, string.Empty).AddMapping("Author", 1).AddMapping("MetadataAuthor", 1)
			.AddMapping("People", 2);
		crawledPropertyCategory.AddProperty("Exchange.ContentClass", isEnum: false, mappedToContent: false, string.Empty).AddMapping("contentclass", 4);
		crawledPropertyCategory.AddProperty("Subject", isEnum: false, mappedToContent: false, string.Empty).AddMapping("DocSubject", 0);
		crawledPropertyCategory.AddProperty("Description", isEnum: false, mappedToContent: false, string.Empty).AddMapping("Description", 0).AddMapping("DocComments", 0)
			.AddMapping("ExcludeFromSummary", 2);
		crawledPropertyCategory.AddProperty("LastModifiedBy", isEnum: false, mappedToContent: false, string.Empty).AddMapping("ModifiedBy", 2);
		crawledPropertyCategory.AddProperty("LastSavedDateTime", isEnum: false, mappedToContent: false, string.Empty).AddMapping("LastModifiedTime", 1);
		crawledPropertyCategory.AddProperty("FileType", isEnum: false, mappedToContent: false, string.Empty).AddMapping("FileType", 0);
		crawledPropertyCategory.AddProperty("IsPartiallyProcessed", isEnum: false, mappedToContent: false, string.Empty).AddMapping("IsPartiallyProcessed", 0);
		crawledPropertyCategory.AddProperty("Content-Type", isEnum: false, mappedToContent: false, string.Empty).AddMapping("ContentExcludeFromSummaries", 23);
		crawledPropertyCategory.AddProperty("MediaServiceMetadata", isEnum: false, mappedToContent: false, string.Empty).AddMapping("MediaServiceMetadata", 0);
		crawledPropertyCategory.AddProperty("MetadataExtractorTitle", isEnum: false, mappedToContent: false, string.Empty).AddMapping("Title", 13);
		crawledPropertyCategory.AddProperty("MetadataExtractorAuthor", isEnum: false, mappedToContent: false, string.Empty).AddMapping("Author", 9);
		crawledPropertyCategory.AddProperty("XLFormulaCount", isEnum: false, mappedToContent: false, string.Empty).AddMapping("XLFormulaCount", 0);
		crawledPropertyCategory.AddProperty("XLFormulaCountRngID", isEnum: false, mappedToContent: false, string.Empty).AddMapping("XLFormulaCountRngID", 0);
		crawledPropertyCategory.AddProperty("XLWorksheetCount", isEnum: false, mappedToContent: false, string.Empty).AddMapping("XLWorksheetCount", 0);
		crawledPropertyCategory.AddProperty("XLWorksheetCountRngID", isEnum: false, mappedToContent: false, string.Empty).AddMapping("XLWorksheetCountRngID", 0);
		crawledPropertyCategory.AddProperty("XLLinkedWkbkCount", isEnum: false, mappedToContent: false, string.Empty).AddMapping("XLLinkedWkbkCount", 0);
		crawledPropertyCategory.AddProperty("XLLinkedWkbkCountRngID", isEnum: false, mappedToContent: false, string.Empty).AddMapping("XLLinkedWkbkCountRngID", 0);
		crawledPropertyCategory.AddProperty("XLLinkedWorkbooksText", isEnum: false, mappedToContent: false, string.Empty).AddMapping("XLLinkedWorkbooksText", 0);
		crawledPropertyCategory.AddProperty("XLDataConnCount", isEnum: false, mappedToContent: false, string.Empty).AddMapping("XLDataConnCount", 0);
		crawledPropertyCategory.AddProperty("XLDataConnCountRngID", isEnum: false, mappedToContent: false, string.Empty).AddMapping("XLDataConnCountRngID", 0);
		crawledPropertyCategory.AddProperty("XLUniqueFormulaSetCountRngID", isEnum: false, mappedToContent: false, string.Empty).AddMapping("XLUniqueFormulaSetCountRngID", 0);
		crawledPropertyCategory.AddProperty("XLUniqueFormulaSetCount", isEnum: false, mappedToContent: false, string.Empty).AddMapping("XLUniqueFormulaSetCount", 0);
		crawledPropertyCategory.AddProperty("PictureThumbnailURL", isEnum: false, mappedToContent: false, string.Empty).AddMapping("PictureThumbnailURL", 3);
		crawledPropertyCategory.AddProperty("NumberOfTables", isEnum: false, mappedToContent: false, string.Empty).AddMapping("ObjectEmbeddings", 0);
		crawledPropertyCategory.AddProperty("NumberOfTablesInt", isEnum: false, mappedToContent: false, string.Empty);
		crawledPropertyCategory.AddProperty("NumberOfCharts", isEnum: false, mappedToContent: false, string.Empty).AddMapping("ObjectEmbeddings", 1);
		crawledPropertyCategory.AddProperty("NumberOfChartsInt", isEnum: false, mappedToContent: false, string.Empty);
		crawledPropertyCategory.AddProperty("NumberOfSmartArt", isEnum: false, mappedToContent: false, string.Empty).AddMapping("ObjectEmbeddings", 2);
		crawledPropertyCategory.AddProperty("NumberOfSmartArtInt", isEnum: false, mappedToContent: false, string.Empty);
		crawledPropertyCategory.AddProperty("NumberOfImages", isEnum: false, mappedToContent: false, string.Empty).AddMapping("ObjectEmbeddings", 3);
		crawledPropertyCategory.AddProperty("NumberOfImagesInt", isEnum: false, mappedToContent: false, string.Empty);
		crawledPropertyCategory.AddProperty("NumberOfOLEObjects", isEnum: false, mappedToContent: false, string.Empty).AddMapping("ObjectEmbeddings", 4);
		crawledPropertyCategory.AddProperty("NumberOfOLEObjectsInt", isEnum: false, mappedToContent: false, string.Empty);
		crawledPropertyCategory.AddProperty("NumberOfTapSlides", isEnum: false, mappedToContent: false, string.Empty).AddMapping("ObjectEmbeddings", 5);
		crawledPropertyCategory.AddProperty("NumberOfTapSlidesInt", isEnum: false, mappedToContent: false, string.Empty);
		crawledPropertyCategory.AddProperty("NumberOfTextSections", isEnum: false, mappedToContent: false, string.Empty).AddMapping("ObjectEmbeddings", 6);
		crawledPropertyCategory.AddProperty("NumberOfTextSectionsInt", isEnum: false, mappedToContent: false, string.Empty);
		crawledPropertyCategory = FindCategory("E835446C-937B-4492-95F3-D89988B01039");
		crawledPropertyCategory.AddProperty("MetadataExtractorTitle", isEnum: false, mappedToContent: false, string.Empty).AddMapping("Title", 1);
		crawledPropertyCategory.AddProperty("MetadataExtractorAuthor", isEnum: false, mappedToContent: false, string.Empty).AddMapping("Author", 8);
	}
}
