using System;

namespace Microsoft.Office.Server.Microfeed;

internal class MicrofeedConstants
{
	internal static Guid AnonymousEditorGuid;

	internal const string AnonymousEditorName = "SHAREPOINT\\writer";

	internal const string At = "@";

	internal const string CAMLEqual = "Eq";

	internal const string CAMLGreaterThan = "Gt";

	internal const string CAMLGreaterThanOrEqual = "Geq";

	internal const string CAMLLessThan = "Lt";

	internal const string CAMLNotEqual = "Neq";

	internal const string CacheMicroBlogPost = "Post";

	internal const string CacheMicroBlogRefReplyPost = "RefReplyPost";

	internal const string CacheMicroBlogRefRootPost = "RefRootPost";

	internal const string ColleagueFollowingPostUniqueId = "92BFF0DF6DF748EF8AD9D93788CB7C6E";

	internal const string CompanyFeedGuidString = "4e1e1a87-a021-47f6-b8b3-26de006f3151";

	internal const string CompanyFeedPublicName = "CompanyFeed";

	internal static Guid CompanyFeedTagGuid;

	internal const string ContentUri = "ContentUri";

	internal const int DEFAULT_ActivityEventUsersBatchSize = 100;

	internal const int DEFAULT_CacheLookupTimeout_ms = 500;

	internal const int DEFAULT_CacheLookupTimeout_s = 0;

	internal const int DEFAULT_MBProfileId = 1;

	internal const int DEFAULT_MaxAttachmentSize = 26214400;

	internal const int DEFAULT_MaxAttachmentsPerRefPost = 0;

	internal const int DEFAULT_MaxAttachmentsPerReply = 0;

	internal const int DEFAULT_MaxAttachmentsPerRootPost = 1;

	internal const int DEFAULT_MaxCacheItemsPerEntity = 100;

	internal const int DEFAULT_MaxContentLength = 10000;

	internal const int DEFAULT_MaxContentLengthMax = 20000;

	internal const int DEFAULT_MaxContentLengthMin = 32;

	internal const int DEFAULT_MaxFollowedColleagues = 500;

	internal const int DEFAULT_MaxFollowedDocuments = 500;

	internal const int DEFAULT_MaxFollowedTags = 500;

	internal const int DEFAULT_MaxLikedPostsInHistory = 1000;

	internal const int DEFAULT_MaxLikersInResponse = 3;

	internal const int DEFAULT_MaxLikersPerPost = 10000;

	internal const int DEFAULT_MaxLikersPerSitePost = 10;

	internal const int DEFAULT_MaxMentionsPerReply = 6;

	internal const int DEFAULT_MaxRefThreadLookups = 20;

	internal const int DEFAULT_MaxRepliesPerRefPost = 0;

	internal const int DEFAULT_MaxRepliesPerReplyPost = 0;

	internal const int DEFAULT_MaxRepliesPerRootPost = 100;

	internal const int DEFAULT_MaxTagsPerPost = 6;

	internal const int DEFAULT_MaxThreadPerCollection = 20;

	internal const int DEFAULT_MaxUpdateRetryAttempts = 12;

	internal const int DEFAULT_MaxUsersInRollup = 10;

	internal const int DEFAULT_MinRepliesPerRootPost = 2;

	internal const int DEFAULT_NullThreadID = 0;

	internal const bool DEFAULT_RefPostsAsync = false;

	internal const int DEFAULT_SPRequestsPerMention = 5;

	internal const string EmptyMediaLinkAttachmentPathString = "http://tempfeedattachmentpath/";

	internal const string EmptyMediaLinkNameString = "0384F497-14C2-4F3F-A097-8BFB4EEDC627";

	internal const string EmptyStatusString = "5E9079CA-7072-4E9D-9846-30FE8743FE6B";

	internal const string False = "False";

	internal const string FieldAttachments = "Attachments";

	internal const string FieldAttributes = "Attributes";

	internal const string FieldAuthor = "PostAuthor";

	internal const string FieldContent = "Content";

	internal const string FieldContentData = "ContentData";

	internal const string FieldCreated = "Created";

	internal const string FieldDefinitionId = "DefinitionId";

	internal const string FieldEMailSubscribers = "eMailSubscribers";

	internal const string FieldEMailUnsubscribed = "eMailUnsubscribed";

	internal const string FieldHashTags = "HashTags";

	internal const string FieldID = "ID";

	internal const string FieldLikedBy = "LikedBy";

	internal const string FieldLikesCount = "LikesCount";

	internal static string[] FieldList_Default;

	internal static string[] FieldList_Delete;

	internal const string FieldMediaActionClickKind = "MediaActionClickKind";

	internal const string FieldMediaActionClickUrl = "MediaActionClickUrl";

	internal const string FieldMediaActionHeight = "MediaActionHeight";

	internal const string FieldMediaActionWidth = "MediaActionWidth";

	internal const string FieldMediaHeight = "MediaHeight";

	internal const string FieldMediaLength = "MediaLength";

	internal const string FieldMediaLinkContentURI = "MediaLinkContentURI";

	internal const string FieldMediaLinkDescription = "MediaLinkDescription";

	internal const string FieldMediaLinkType = "MediaLinkType";

	internal const string FieldMediaLinkUISnippet = "MediaLinkUISnippet";

	internal const string FieldMediaLinkURI = "MediaLinkURI";

	internal const string FieldMediaPreviewHeight = "MediaPreviewHeight";

	internal const string FieldMediaPreviewWidth = "MediaPreviewWidth";

	internal const string FieldMediaWidth = "MediaWidth";

	internal const string FieldMicroBlogType = "MicroBlogType";

	internal const string FieldModified = "Modified";

	internal static readonly string FieldMvlLikersCountId;

	internal static readonly string FieldMvlLikersListId;

	internal const string FieldPeopleCount = "PeopleCount";

	internal const string FieldPeopleList = "PeopleList";

	internal const string FieldPostSource = "PostSource";

	internal const string FieldPostSourceUri = "PostSourceUri";

	internal const string FieldRefReply = "RefReply";

	internal const string FieldRefRoot = "RefRoot";

	internal const string FieldReferenceID = "ReferenceID";

	internal const string FieldRemoteLocation = "RemoteLocation";

	internal const string FieldReplyCount = "ReplyCount";

	internal const string FieldRootPostID = "RootPostID";

	internal const string FieldRootPostOwnerID = "RootPostOwnerID";

	internal const string FieldRootPostUniqueID = "RootPostUniqueID";

	internal const string FieldSearchContent = "SearchContent";

	internal const string FieldTitle = "Title";

	internal const string FieldUniqueId = "UniqueId";

	internal const string GuidFormatString = "N";

	internal const string Href = "<a href=\"{0}\" target=\"_blank\">{1}</a>";

	internal const string Href_CloseTag = "</a>";

	internal const string Href_Http = "<a href=\"http://{0}\" target=\"_blank\">{1}</a>";

	internal const string Href_OpenTag = "<a href=\"{0}\">";

	internal const int MaxEntitiesToShowForCacheFallback = 10;

	internal const string MediaLinkName = "MediaLinkName";

	internal const string MicroBlogThreadReplies = "Replies";

	internal const string MicroBlogThreadRootPost = "RootPost";

	internal const string MicroblogItemPropertyLiker = "Likers";

	internal const string MicroblogItemPropertyLinks = "MediaLinks";

	internal const string MicroblogManagerCurrentUser = "CurrentUser";

	internal const int MySitePersonalWebTemplate = 21;

	internal const string O14ActivityEventPostDefinitionName = "Microsoft.SharePoint.Microfeed.O14ActivityFeedEvent";

	internal const string PublishedFeedListName = "PublishedFeed";

	internal const string PublishedFeedListRelativePath = "/Lists/PublishedFeed";

	internal const string PublishedFeedPrivateFolderTitle = "AB922B82-8406-4E49-B17B-9057BDF09503";

	internal const string PublishedFeedPublicFolderTitle = "FEB96200-6E92-41DB-856B-E8702BCDF33A";

	internal const string RefMentionText = "Mentioned by <a href=\"{0}\" target=\"_blank\">{1}</a>";

	internal const string RelativeDateTimeFormat = "Relative";

	internal const bool RestrictUserUpdates = true;

	internal const string SID_Unknown = "1";

	internal const string SearchResultsAspx = "conversationresults.aspx";

	internal const string SearchTagsParam = "?TermID={0}";

	internal const char SeparatorDotAsChar = '.';

	internal const string SeperatorDoubleSemiColonAsString = ";;";

	internal const char SeperatorPipeAsChar = '|';

	internal const char SeperatorSemiColonAsChar = ';';

	internal const string SeperatorSemiColonAsString = ";";

	internal const string SingleThreadAspx = "ThreadView.aspx";

	internal const string SiteFeedAspx = "newsfeed.aspx";

	internal static readonly string SocialApiVersion;

	internal const string SpsMySiteMicroBlogCtrlFeatureId = "DFA42479-9531-4BAF-8873-FC65B22C9BD4";

	internal const string SpsMySiteMicroBlogListFeatureId = "EA23650B-0340-4708-B465-441A41C37AF7";

	internal const string SpsSiteFeedFeatureId = "15A572C6-E545-4D32-897A-BAB6F5846E18";

	internal const string SystemPostId = "SystemPostId";

	internal const string SystemPostTitle = "9499A11C-5B27-4E29-9612-7471808F89F5";

	internal const string TagProfileAspx = "/HashTagProfile.aspx";

	internal const string True = "True";

	internal const string You = "You";

	internal const string camlQueryFetchRefsOfPostIDAndType = "<Where><And><Eq><FieldRef Name=\"ReferenceID\"/><Value Type=\"Text\">{0}</Value></Eq><Eq><FieldRef Name=\"MicroBlogType\"/><Value Type=\"Integer\">{1}</Value></Eq></And></Where>";

	internal const string camlQueryFetchRepliesForDelete = "<Where><And><Eq><FieldRef Name=\"RootPostID\"/><Value Type=\"String\">{0}</Value></Eq><Eq><FieldRef Name=\"MicroBlogType\"/><Value Type=\"Integer\">{1}</Value></Eq></And></Where>";

	internal const string camlQueryFetchRootPostsNoDate = "<Where>{0}</Where><OrderBy>    <FieldRef Name=\"Modified\" Ascending=\"False\" /></OrderBy><RowLimit>20</RowLimit>";

	internal const string camlQueryFetchRootPostsWithDateRange = "<Where>    <And>       {0}       {1}    </And></Where><OrderBy>    <FieldRef Name=\"Modified\" Ascending=\"False\" /></OrderBy><RowLimit>20</RowLimit>";

	internal const string camlQueryFetchRootPostsWithLowerBound = "<Where>    <And>       {0}       {1}    </And></Where><OrderBy>    <FieldRef Name=\"Modified\" Ascending=\"False\" /></OrderBy><RowLimit>20</RowLimit>";

	internal const string camlQueryForCacheRePopulation = "<Where><And><And><And><Neq><FieldRef Name=\"MicroBlogType\"/><Value Type=\"Integer\">{0}</Value></Neq><Neq><FieldRef Name=\"MicroBlogType\"/><Value Type=\"Integer\">{1}</Value></Neq></And><Neq><FieldRef Name=\"MicroBlogType\"/><Value Type=\"Integer\">{2}</Value></Neq></And><And><IsNotNull><FieldRef Name=\"MicroBlogType\"/></IsNotNull><Gt><FieldRef Name=\"Modified\"/><Value Type=\"DateTime\"><Today OffsetDays=\"{3}\" /></Value></Gt></And></And></Where><OrderBy><FieldRef Name=\"Modified\" Ascending=\"False\"/></OrderBy>";

	internal const string camlQueryForFolder = "<Where><Eq><FieldRef Name=\"Title\"/><Value Type=\"Text\">{0}</Value></Eq></Where>";

	internal const string camlQueryGtId = "<Gt>    <FieldRef Name=\"ID\" />    <Value Type=\"Integer\">{0}</Value></Gt>";

	internal const string camlQueryMicroBlogDateRangeSelector = "<And>   {0}   {1}</And>";

	internal const string camlQueryMicroBlogType = "<Eq>   <FieldRef Name=\"MicroBlogType\"/>   <Value Type=\"Integer\">{0}</Value></Eq>";

	internal const string camlQueryMicroBlogTypeSelector = "<Or>   {0}   {1}</Or>";

	internal const string camlQueryModifiedDate = "<{0}>    <FieldRef Name=\"Modified\" />    <Value IncludeTimeValue=\"TRUE\" Type=\"DateTime\">{1}</Value></{0}>";

	internal const string camlQueryRepliesForRootPost = "<Where><And><Eq><FieldRef Name=\"MicroBlogType\"/><Value Type=\"Integer\">{0}</Value></Eq><Eq><FieldRef Name=\"RootPostID\"/><Value Type=\"Integer\">{1}</Value></Eq></And></Where><OrderBy><FieldRef Name=\"Modified\" Ascending=\"False\"/></OrderBy>";

	internal const string camlQueryRepliesForRootPostThrottlingSafe = "<Where><And><Eq><FieldRef Name=\"RootPostID\"/><Value Type=\"Integer\">{1}</Value></Eq><Eq><FieldRef Name=\"MicroBlogType\"/><Value Type=\"Integer\">{0}</Value></Eq></And></Where><OrderBy><FieldRef Name=\"Modified\" Ascending=\"False\"/></OrderBy>";

	internal const string camlViewForCacheRePopulation = "<View RowLimit=\"{0}\" Scope=\"Recursive\">{1}</View>";

	internal static string[] FieldList_RefMentionHack
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}
}
