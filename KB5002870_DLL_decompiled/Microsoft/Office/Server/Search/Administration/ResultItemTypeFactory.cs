using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

internal class ResultItemTypeFactory
{
	internal const int DefaultResultTypeCompactId = 0;

	internal const int WordResultTypeCompactId = 1;

	internal const int PowerPointResultTypeCompactId = 2;

	internal const int ExcelResultTypeCompactId = 3;

	internal const int XmlResultTypeCompactId = 4;

	internal const int TextResultTypeCompactId = 5;

	internal const int ListItemResultTypeCompactId = 6;

	internal const int EmailResultTypeCompactId = 7;

	internal const int ImageResultTypeCompactId = 8;

	internal const int DefaultPeopleResultTypeCompactId = 9;

	internal const int VideoResultTypeCompactId = 10;

	internal const int SiteResultTypeCompactId = 11;

	internal const int OneNoteResultTypeCompactId = 12;

	internal const int PublisherResultTypeCompactId = 13;

	internal const int VisioResultTypeCompactId = 14;

	internal const int PDFResultTypeCompactId = 15;

	internal const int WebpageResultTypeCompactId = 16;

	internal const int ZIPResultTypeCompactId = 17;

	internal const int BlogResultTypeCompactId = 18;

	internal const int DiscussionBoardResultTypeCompactId = 19;

	internal const int DocumentLibraryResultTypeCompactId = 20;

	internal const int ListResultTypeCompactId = 21;

	internal const int PictureLibraryResultTypeCompactId = 22;

	internal const int PictureLibraryListItemResultTypeCompactId = 23;

	internal const int SurveyResultTypeCompactId = 24;

	internal const int WikiResultTypeCompactId = 25;

	internal const int AccessResultTypeCompactId = 26;

	internal const int MicroBlogResultTypeCompactId = 27;

	internal const int CommunityResultTypeCompactId = 28;

	internal const int DiscussionResultTypeCompactId = 29;

	internal const int ReplyResultTypeCompactId = 30;

	internal const string DefaultResultTypeInternalID = "5A9777A0-6311-4039-8813-4D641F0FA2CE";

	internal const string DefaultPeopleResultTypeInternalID = "36560553-ADF2-409f-B1B7-462F04DA4A8B";

	internal const string VideoResultTypeInternalID = "15F4277C-4674-45E8-BFBD-D295D168F725";

	internal const string SiteResultTypeInternalID = "A61ABC7C-1CF5-49FB-8865-1F14DC0D8612";

	internal const string WordResultTypeInternalID = "ABB82DEA-ADF3-4F5E-A284-4C899B1E8F2C";

	internal const string PowerPointResultTypeInternalID = "AEFCB9D6-76A1-4B66-A030-35DBB5C6EABB";

	internal const string ExcelResultTypeInternalID = "A17E459C-877A-4867-A7CA-F097816EBCBA";

	internal const string EmailResultTypeInternalID = "AE8B2141-926F-4A66-A438-6B8F24154164";

	internal const string ImageResultTypeInternalID = "AD8CD13E-DA4A-4EEC-B1E2-D449ECDD46CA";

	internal const string ODSResultTypeInternalID = "AE45ECF1-6DAD-4884-9394-0A7F79EC23AD";

	internal const string OneNoteResultTypeInternalID = "DEE0DAC8-0057-4004-948B-9706A1E699BE";

	internal const string ODPResultTypeInternalID = "A7B0B67D-3D12-4DB2-A9C0-E89EBE2FD984";

	internal const string PublisherResultTypeInternalID = "A155A6CA-F29B-4F61-ACEB-7CC177F377A8";

	internal const string VisioResultTypeInternalID = "A930B5DE-A256-4334-A326-7C982B15A6EA";

	internal const string PDFResultTypeInternalID = "AE2C0893-FFA0-4676-A98F-FA0EC5F71CE7";

	internal const string TextResultTypeInternalID = "A57A0853-2F0C-4DF4-B533-C3C8BAE221FE";

	internal const string WebpageResultTypeInternalID = "A8037D72-E453-44A4-98DC-9B3929C3DA6D";

	internal const string ZIPResultTypeInternalID = "A601A69D-4E6C-482A-BE1B-6E916FABE44E";

	internal const string BlogResultTypeInternalID = "A70BDE36-16C2-467E-A78F-3651D7D10E9A";

	internal const string DiscussionBoardResultTypeInternalID = "AD8029F3-E4A0-4E7B-8511-54D1E42ABEFA";

	internal const string DocumentLibraryResultTypeInternalID = "A12CA4E2-F368-4C14-B461-A121022F49A4";

	internal const string ListResultTypeInternalID = "ACEF916D-0900-413D-91E9-9A9E706CD595";

	internal const string ListItemResultTypeInternalID = "A1FDC5D6-6C9D-458B-B776-8802659FA65B";

	internal const string PictureLibraryResultTypeInternalID = "A07D6A4E-626F-4CC4-B484-BEFEE8B01DE0";

	internal const string PictureLibraryListItemResultTypeInternalID = "AE82048F-B1B4-4785-B737-C33E006C369F";

	internal const string SurveyResultTypeInternalID = "AA8C0F7F-427F-4746-87AF-D759D2EA98C7";

	internal const string WikiResultTypeInternalID = "A7ED2E4C-FAC6-435A-B372-870D756B2B88";

	internal const string AccessResultTypeInternalID = "AB0150DD-86D7-4661-ADA0-A5FB7A3422C4";

	internal const string MicroBlogResultTypeInternalID = "3301586C-3343-448b-AB24-A0D6A5935795";

	internal const string XMLResultTypeInternalID = "A1AEAA99-B48F-43D9-BDD1-E7AAAE8E389F";

	internal const string CommunityResultTypeInternalID = "AEBA7107-5F66-4180-8EDB-40122D5FDB70";

	internal const string DiscussionResultTypeInternalID = "A03551C7-F530-49EF-B5B0-56AFF721D36F";

	internal const string ReplyResultTypeInternalID = "AA208D92-34B3-4DDC-809E-B84704B86D2F";

	internal const string PeopleTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Person.js";

	internal const string VideoTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Video.js";

	internal const string GenericTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Default.js";

	internal const string OfficeDocumentTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_OfficeDocument.js";

	internal const string WordTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Word.js";

	internal const string PowerPointTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_PowerPoint.js";

	internal const string OneNoteTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_OneNote.js";

	internal const string PictureTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Picture.js";

	internal const string SiteTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Site.js";

	internal const string MicroBlogTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_MicroBlog.js";

	internal const string ExcelTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Excel.js";

	internal const string PDFTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_PDF.js";

	internal const string CommunityTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Community.js";

	internal const string DiscussionTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Discussion.js";

	internal const string ReplyTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_Reply.js";

	internal const string WebPageTemplate = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Item_WebPage.js";

	internal const string DefaultDisplayProperties = "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta";

	internal const string OfficeDocumentDisplayProperties = "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta,ServerRedirectedURL";

	internal const string OfficePreviewableDocumentDisplayProperties = "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta,ServerRedirectedURL,ServerRedirectedEmbedURL,ServerRedirectedPreviewURL";

	internal const string WordPowerPointDisplayProperties = "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta,ServerRedirectedURL,SectionNames,SectionIndexes,ServerRedirectedEmbedURL,ServerRedirectedPreviewURL";

	internal const string PictureDisplayProperties = "Title,Author,Size,Path,Description,EditorOWSUSER,LastModifiedTime,CollapsingStatus,DocId,HitHighlightedSummary,HitHighlightedProperties,FileExtension,ViewsLifeTime,ParentLink,ViewsRecent,FileType,IsContainer,SecondaryFileExtension,DisplayAuthor,docaclmeta,PictureHeight,PictureWidth,ImageDateCreated,PictureThumbnailURL,PictureURL";

	internal const string SiteDisplayProperties = "Title,Path,SiteLogo,SiteDescription,CollapsingStatus,DocId,HitHighlightedProperties,ViewsLifeTime,ViewsRecent,FileExtension,deeplinks,importance,FileType";

	internal const string MicroBlogDisplayProperties = "Title,Write,Author,ListItemID,FullPostBody,PostAuthor,RootPostOwnerID,RootPostID,AttachmentType,AttachmentURI,ReplyCount,LikesCount,MicroBlogType,Created,ModifiedBy,RootPostUniqueID,Tags,";

	internal const string VideoDisplayProperties = "Title,Author,Created,Path,Description,PictureThumbnailURL,PeopleInMedia,MediaDuration,ViewsLifeTime,PictureWidth,PictureHeight,DefaultEncodingURL,ExternalMediaURL,UserEncodingURL,SecondaryFileExtension";

	internal const string DefaultPeopleDisplayProperties = "AboutMe,AccountName,Department,HitHighlightedProperties,Interests,JobTitle,LastModifiedTime,Memberships,PastProjects,Path,PictureURL,PreferredName,Responsibilities,Schools,SipAddress,Skills,WorkEmail,YomiDisplayName";

	internal const string CommunityDisplayProperties = "Title,Path,SiteLogo,SiteDescription,CollapsingStatus,DocId,HitHighlightedProperties,ViewsLifeTime,ViewsRecent,FileExtension,deeplinks,importance,FileType,CommunityMembersCount,CommunityRepliesCount,CommunityTopicsCount";

	internal const string DiscussionDisplayProperties = "Title,AuthorOWSUSER,Path,SiteLogo,SiteDescription,CollapsingStatus,DocId,HitHighlightedProperties,ViewsLifeTime,ViewsRecent,FileExtension,deeplinks,importance,FileType,ReplyCount,LikesCount,DiscussionBestAnswerID,DiscussionCategory,DiscussionPost,Created,DiscussionLikesCount";

	internal const string ReplyDisplayProperties = "Title,AuthorOWSUSER,Path,SiteLogo,SiteDescription,CollapsingStatus,DocId,HitHighlightedProperties,ViewsLifeTime,ViewsRecent,FileExtension,deeplinks,importance,FileType,ReplyCount,LikesCount,DiscussionBestAnswerID,DiscussionCategory,DiscussionPost,Created";

	internal static readonly PropertyRuleCollection DefaultRule = new PropertyRuleCollection();

	internal static readonly PropertyRuleCollection PictureLibraryRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.PictureLibrary });

	internal static readonly PropertyRuleCollection PictureLibraryListItemRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.PictureLibraryListItem });

	internal static readonly PropertyRuleCollection EmailRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.Email });

	internal static readonly PropertyRuleCollection ImageRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.Image });

	internal static readonly PropertyRuleCollection ExcelRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.Excel });

	internal static readonly PropertyRuleCollection OneNoteRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.OneNote });

	internal static readonly PropertyRuleCollection PowerPointRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.PowerPoint });

	internal static readonly PropertyRuleCollection PublisherRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.Publisher });

	internal static readonly PropertyRuleCollection VisioRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.Visio });

	internal static readonly PropertyRuleCollection AccessRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.Access });

	internal static readonly PropertyRuleCollection WordRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.Word });

	internal static readonly PropertyRuleCollection PDFRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.PDF });

	internal static readonly PropertyRuleCollection TextRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.Text });

	internal static readonly PropertyRuleCollection MicroBlogRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.MicroBlog });

	internal static readonly PropertyRuleCollection WebpageRule = new PropertyRuleCollection(new List<PropertyRule>
	{
		PropertyRule.MappedPropertyRules.Webpage,
		PropertyRule.MappedPropertyRules.NoDocumentLibraryContents
	});

	internal static readonly PropertyRuleCollection ZipRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.ZIP });

	internal static readonly PropertyRuleCollection XMLRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.XML });

	internal static readonly PropertyRuleCollection BlogRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.Blog });

	internal static readonly PropertyRuleCollection DiscussionBoardRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.DiscussionBoard });

	internal static readonly PropertyRuleCollection DocLibRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.DocumentLibrary });

	internal static readonly PropertyRuleCollection ListRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.List });

	internal static readonly PropertyRuleCollection SiteRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.Site });

	internal static readonly PropertyRuleCollection SurveyRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.Survey });

	internal static readonly PropertyRuleCollection WikiRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.Wiki });

	internal static readonly PropertyRuleCollection VideoRule = new PropertyRuleCollection(new List<PropertyRule>
	{
		PropertyRule.MappedPropertyRules.SharePointVideo,
		PropertyRule.MappedPropertyRules.VideoFile
	});

	internal static readonly PropertyRuleCollection ListItemRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.ListItem });

	internal static readonly PropertyRuleCollection CommunityRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.Community });

	internal static readonly PropertyRuleCollection DiscussionRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.Discussion });

	internal static readonly PropertyRuleCollection ReplyRule = new PropertyRuleCollection(new List<PropertyRule> { PropertyRule.MappedPropertyRules.Reply });
}
