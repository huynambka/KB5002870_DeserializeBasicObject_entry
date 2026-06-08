namespace Microsoft.SharePoint.Portal;

internal static class GroupConstants
{
	public static class BehaviorNames
	{
		public const string CreateGroup = "CreateGroup";
	}

	public static class CreationOptions
	{
		public const string PLC = "PLC";

		public const string SharePointReadOnlyMembers = "SharePointReadOnlyMembers";

		public const string AllowFileSharingForGuestUsers = "AllowFileSharingForGuestUsers";

		public const string Groupify = "Groupify";

		public const string PreferredSiteAliasPrefix = "SiteAlias:";

		public const string SharePointKeepOldHomepage = "SharePointKeepOldHomepage";
	}

	public static class PropertyNames
	{
		public const string GroupId = "GroupId";

		public const string GroupAlias = "GroupAlias";

		public const string GroupEmail = "GroupEmail";

		public const string GroupPrincipalName = "GroupPrincipalName";

		public const string GroupInboxUrl = "GroupInboxUrl";

		public const string GroupPeopleUrl = "GroupPeopleUrl";

		public const string GroupCalendarUrl = "GroupCalendarUrl";

		public const string GroupPictureUrl = "GroupPictureUrl";

		public const string GroupPictureLastSync = "GroupPictureLastSync";

		public const string GroupType = "GroupType";

		public const string GroupDocumentsUrl = "GroupDocumentsUrl";

		public const string EditGroupUrl = "EditGroupUrl";

		public const string TeamsResources = "TeamsResources";
	}

	public static class ContextPropertyNames
	{
		public const string Id = "Id";

		public const string DisplayName = "DisplayName";

		public const string Description = "Description";

		public const string Alias = "Alias";

		public const string Email = "Email";

		public const string PrincipalName = "PrincipalName";

		public const string IsShareByEmailEnabled = "IsShareByEmailEnabled";

		public const string IsShareByEmailEnabledForTenant = "IsShareByEmailEnabledForTenant";

		public const string HasConfidentialInfo = "HasConfidentialInfo";

		public const string HasConfidentialInfoEnabledForTenant = "HasConfidentialInfoEnabledForTenant";

		public const string ConfidentialInfoLearnMoreUrl = "ConfidentialInfoLearnMoreUrl";

		public const string IsShareByEmailGuestUser = "IsShareByEmailGuestUser";

		public const string IsPrivateGroupsEnabled = "IsPrivateGroupsEnabled";

		public const string Type = "Type";

		public const string SiteUrlPrefix = "SiteUrlPrefix";
	}

	public static class ContextResourceNames
	{
		public const string InboxUrl = "InboxUrl";

		public const string PeopleUrl = "PeopleUrl";

		public const string CalendarUrl = "CalendarUrl";

		public const string DocumentsUrl = "DocumentsUrl";

		public const string EditGroupUrl = "EditGroupUrl";

		public const string PictureUrl = "PictureUrl";

		public const string SiteLogoUrl = "SiteLogoUrl";

		public const string SiteUrl = "SiteUrl";

		public const string NotebookUrl = "NotebookUrl";

		public const string TeamHomeUrlKey = "MicrosoftTeams.TeamHomeURL";
	}

	public static class Pages
	{
		public const string Sharing = "aclinv.aspx";

		public const string Checkin = "checkin.aspx";

		public const string Copy = "copy.aspx";

		public const string CopyResults = "copyresults.aspx";

		public const string CreateNewDocument = "CreateNewDocument.aspx";

		public const string ViewProperties = "DispForm.aspx";

		public const string EditProperties = "EditForm.aspx";

		public const string Profile = "Group.aspx";

		public const string Documents = "GroupsDocuments.aspx";

		public const string RecycleBin = "RecycleBin.aspx";

		public const string GroupRecycleBin = "GroupRecycleBin.aspx";

		public const string GroupOwnerRecycleBin = "GroupOwnerRecycleBin.aspx";

		public const string GroupStatus = "GroupStatus.aspx";

		public const string CreateGroup = "CreateGroup.aspx";

		public const string ListForm = "listform.aspx";

		public const string People = "People.aspx";

		public const string Search = "osssearchresults.aspx";

		public const string Settings = "Settings.aspx";

		public const string Upload = "upload.aspx";

		public const string UserSettings = "userDisp.aspx";

		public const string UserEdit = "userEdit.aspx";

		public const string VersionHistory = "Versions.aspx";

		public const string NewField = "FldNew.aspx";

		public const string NewFieldEx = "FldNewEx.aspx";

		public const string ListEdit = "ListEdit.aspx";

		public const string FieldEdit = "FldEditEx.aspx";

		public const string FieldOrdering = "FormEdt.aspx";

		public const string SimpleListSettings = "SimpleListSettings.aspx";

		public const string SharedWithUs = "SharedWithUs.aspx";

		public const string PendingRequests = "pendingreq.aspx";

		public const string MainApp = "Group.aspx";

		public const string SubNew = "SubNew.aspx";

		public const string ShortcutLink = "ShortcutLink.aspx";

		public const string AlertSubscriptions = "MySubs.aspx";
	}

	public static class GroupNextQueryStringKey
	{
		public const string AppId = "AppId";

		public const string GroupId = "GroupId";

		public const string FolderPath = "id";
	}

	public enum GroupAppRoute
	{
		Files
	}

	public enum GroupSiteRelationship
	{
		Healthy,
		Duplicate,
		GroupDoesNotExist,
		NotGroupAttached
	}

	public const int WebTemplateId = 64;
}
