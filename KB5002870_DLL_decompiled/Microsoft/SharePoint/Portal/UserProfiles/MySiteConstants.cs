using System;

namespace Microsoft.SharePoint.Portal.UserProfiles;

internal static class MySiteConstants
{
	internal const int WssBlogWebTemplate = 9;

	internal const int MySiteHostWebTemplate = 54;

	internal const int MySitePersonalizationWebTemplate = 22;

	internal const int MySitePersonalWebTemplate = 21;

	internal const string FollowedContentPageLocation = "/Social/FollowedContent.aspx";

	internal const string FollowedSitesPageLocation = "/Social/Sites.aspx";

	internal const string PromotedSitesListName = "Promoted Sites";

	internal const string SharedWithMePageLocation = "/Documents/Forms/SharedWithMe.aspx";

	internal const string SitesDocumentsPageLocation = "/Social/SitesDocuments.aspx";

	internal const string SitesDocumentsFeatureVersion = "15.0.14.0";

	internal const string SharedFoldersViewFeatureVersion = "15.0.19.0";

	internal const string MyBraryFirstRunPageLocation = "/MyBraryFirstRun.aspx";

	internal const string MySiteAdminRecycleBinPage = "/AdminRecycleBin.aspx";

	internal const string MySiteRecycleBinQueryParam_Origin = "mysite";

	internal const string RecentDocumentsPageLocation = "/RecentDocuments.aspx";

	internal const string CheckLicenseInAD_QueryString = "CheckLicenseInAD";

	internal const string AdminCenterOnlineSites = "online";

	internal const int QuickLaunchHeading_Id = 1025;

	internal const int QuickLaunchRecent_Id = 1033;

	internal static readonly Guid Name_FieldID = new Guid("8553196d-ec8d-4564-9861-3dbe931050c8");

	internal static readonly Guid Title_FieldID = new Guid("fa564e0f-0c70-4ab9-b863-0177e6ddd247");

	internal static readonly Guid IsMyDocuments_FieldID = new Guid("8100a343-029a-470a-ae87-27e8d038d781");

	internal static readonly Guid SharedWithInternal_FieldID = new Guid("6898f701-4b04-49fc-b1f9-77392f75ddbc");

	internal static readonly Guid ContentType_FieldID = new Guid("c042a256-787d-4a6f-8a8a-cf6ab767f12d");

	public static Guid MySiteDocumentLibraryFeatureGuid => new Guid("E9C0FF81-D821-4771-8B4C-246AA7E5E9EB");

	internal static Guid MySiteContentFollowingListFeatureGuid => new Guid("A34E5458-8D20-4C0D-B137-E1390F5824A1");

	internal static Guid MySiteMicroBlogCtrlFeatureGuid => new Guid("DFA42479-9531-4BAF-8873-FC65B22C9BD4");

	internal static Guid MySiteMicroBlogListFeatureGuid => new Guid("EA23650B-0340-4708-B465-441A41C37AF7");

	internal static Guid MySiteRecentDocumentsFeatureGuid => new Guid("3780FFC1-1634-46E7-B6D6-40F30AA7561F");

	internal static Guid MUIWebFeatureId => new Guid("9EABD738-48B1-4A40-A109-AA75458ED7EA");

	internal static Guid OSearchHealthReportsFeatureGuid => new Guid("E792E296-5D7F-47C7-9DFA-52EAE2104C3B");

	internal static Guid PeopleMySiteNavigationGuid => new Guid("6ADFF05C-D581-4C05-A6B9-920F15EC6FD9");

	internal static Guid MySiteQuickLaunchGuid => new Guid("034947CC-C424-47CD-A8D1-6014F0E36925");

	internal static Guid MySiteUnifiedQuickLaunchGuid => new Guid("EAA41F18-8E4A-4894-BAEE-60A87F026E42");

	internal static Guid MySiteMasterGuid => new Guid("FB01CA75-B306-4fc2-AB27-B4814BF823D1");

	internal static Guid MySiteUnifiedNavigationGuid => new Guid("41BAA678-AD62-41ef-87E6-62C8917FC0AD");

	internal static int MySitePersonalWebTemplateId => 21;

	internal static int MySiteHostWebTemplateId => 54;
}
