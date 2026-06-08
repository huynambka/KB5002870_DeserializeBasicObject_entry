using System.Collections.Generic;
using System.Collections.Specialized;

namespace Microsoft.Office.Server.Search.Query;

internal static class Configuration
{
	internal const bool TrimDuplicates = true;

	internal const bool StemmingEnabled = true;

	internal const bool PhoneticEnabled = false;

	internal const bool NicknamesEnabled = false;

	internal const bool AllNoiseIgnored = true;

	internal const bool EnableUrlSmashing = true;

	internal const bool TotalResultsProvided = false;

	internal const bool NoiseWordsProvided = false;

	internal const int TimeOutMin = 100;

	internal const int TimeOutDefault = 15000;

	internal const int TimeOutMax = 60000;

	internal const int MinimumPartialQueryTimeout = 1200;

	internal const int RowLimitDefault = 50;

	internal const int RowLimitVideoIntentsDefault = 4;

	internal const int RowLimitVideoResultsDefault = 24;

	internal const int RowLimitPeopleNameIntentDefault = 4;

	internal const int RowLimitPeopleNameIntentLimited = 2;

	internal const int RowLimitConversationTagsIntentLimited = 2;

	internal const int RowLimitMin = 1;

	internal const int RowLimitMax = 10000;

	internal const int RowLimitMaxDefault = 500;

	internal const int StartPositionDefault = 0;

	internal const int TotalRowsExactMinimum = 0;

	internal const int SummaryLength = 180;

	internal const int MaxSnippetLength = 180;

	internal const int DesiredSnippetLength = 90;

	internal const int KeywordsMaxLen = 4096;

	internal const int SqlCommandMaxLen = 4096;

	internal const int KeywordsMaxNestedParenthesis = 10;

	internal const double ThresholdVideoCommonlyClickedProperty = 0.33;

	internal const int MaxNumberofRankingModels = 1000;

	internal const bool OrderingHitHighlightedPropertiesEnabled = false;

	internal const int HitHighlightedMultivaluePropertyLimit = -1;

	internal const int SPHomeMaxQueryTextLength = 16384;

	private static KeywordInclusion m_KeywordInclusion;

	private static StringCollection m_Properties;

	private static StringCollection peopleProperties;

	private static StringCollection fastSearchProperties;

	private static string[] videoProperties;

	private static string[] conversationsProperties;

	private static string[] reportAndDataProperties;

	private static SortCollection m_SortList;

	private static HashSet<string> m_eDiscoveryTemplates;

	internal static KeywordInclusion KeywordInclusion => m_KeywordInclusion;

	internal static StringCollection Properties => m_Properties;

	internal static StringCollection PeopleProperties => peopleProperties;

	internal static StringCollection FASTSearchProperties => fastSearchProperties;

	internal static string[] VideoProperties => videoProperties;

	internal static string[] ConversationsProperties => conversationsProperties;

	internal static string[] ReportAndDataProperties => reportAndDataProperties;

	internal static SortCollection SortList => m_SortList;

	internal static HashSet<string> EDiscoveryTemplates => m_eDiscoveryTemplates;

	static Configuration()
	{
		m_KeywordInclusion = KeywordInclusion.AllKeywords;
		m_Properties = new StringCollection();
		peopleProperties = new StringCollection();
		fastSearchProperties = null;
		videoProperties = null;
		conversationsProperties = null;
		reportAndDataProperties = null;
		m_SortList = new SortCollection();
		m_Properties = new StringCollection
		{
			"WorkId", "Rank", "Title", "Author", "Size", "Path", "Description", "Write", "CollapsingStatus", "HitHighlightedSummary",
			"HitHighlightedProperties", "contentclass", "PictureThumbnailURL", "ServerRedirectedURL", "ServerRedirectedEmbedURL", "ServerRedirectedPreviewURL", "FileExtension", "ContentTypeId", "ParentLink", "ViewsLifeTime",
			"ViewsRecent", "SectionNames", "SectionIndexes", "SiteLogo", "SiteDescription", "deeplinks", "importance", "SiteName", "IsDocument", "LastModifiedTime",
			"FileType", "IsContainer", "WebTemplate", "ResultTypeIdList", "ResultTypeId", "SecondaryFileExtension", "RenderTemplateId", "DocId", "docaclmeta", "SPWebUrl",
			"UniqueId", "ProgId", "LinkingUrl"
		};
		peopleProperties = new StringCollection
		{
			"AboutMe", "AccountName", "BaseOfficeLocation", "Department", "HitHighlightedProperties", "Interests", "JobTitle", "LastModifiedTime", "Memberships", "PastProjects",
			"Path", "PictureURL", "PreferredName", "RenderTemplateId", "Responsibilities", "ResultTypeId", "ResultTypeIdList", "Schools", "ServiceApplicationID", "SipAddress",
			"Skills", "UserProfile_GUID", "WorkEmail", "WorkId", "YomiDisplayName", "docaclmeta"
		};
		fastSearchProperties = new StringCollection
		{
			"WorkId", "Rank", "Title", "Author", "Size", "Path", "Body", "Description", "Write", "SiteName",
			"CollapsingStatus", "HitHighlightedSummary", "HitHighlightedProperties", "ContentClass", "IsDocument", "PictureThumbnailURL", "Url", "ServerRedirectedUrl", "FileExtension", "SpSiteUrl",
			"docvector", "fcocount", "fcoid", "PictureWidth", "PictureHeight", "docaclmeta"
		};
		videoProperties = new string[17]
		{
			"Title", "Author", "Created", "Path", "Description", "PictureThumbnailURL", "PeopleInMedia", "MediaDuration", "ViewsLifeTime", "ContentTypeId",
			"PictureWidth", "PictureHeight", "DefaultEncodingURL", "ExternalMediaURL", "UserEncodingURL", "SecondaryFileExtension", "docaclmeta"
		};
		conversationsProperties = new string[35]
		{
			"Title", "Write", "Author", "ListItemID", "FullPostBody", "PostAuthor", "RootPostOwnerID", "RootPostID", "AttachmentType", "AttachmentURI",
			"ReplyCount", "LikesCount", "MicroBlogType", "Created", "ModifiedBy", "RootPostUniqueID", "Tags", "SiteLogo", "SiteDescription", "CollapsingStatus",
			"DocId", "HitHighlightedProperties", "ViewsLifeTime", "ViewsRecent", "FileExtension", "deeplinks", "importance", "FileType", "CommunityMembersCount", "CommunityRepliesCount",
			"CommunityTopicsCount", "DiscussionLikesCount", "DiscussionBestAnswerID", "DiscussionCategory", "docaclmeta"
		};
		reportAndDataProperties = new string[19]
		{
			"WorkId", "Rank", "Title", "Author", "Size", "Path", "Description", "Write", "SiteName", "CollapsingStatus",
			"HitHighlightedSummary", "HitHighlightedProperties", "ContentClass", "IsDocument", "PictureThumbnailURL", "ServerRedirectedUrl", "FileExtension", "SpSiteUrl", "docaclmeta"
		};
		m_SortList = new SortCollection { 
		{
			"Rank",
			SortDirection.Descending
		} };
		m_eDiscoveryTemplates = new HashSet<string> { "EDISC", "EDISC#0", "EDISC#1", "TBH", "TBH#0" };
	}
}
