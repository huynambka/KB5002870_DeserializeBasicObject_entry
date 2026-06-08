namespace Microsoft.Office.Server.UserProfiles;

internal sealed class SocialDataStoreConstants
{
	internal const string CTID_FollowedDocument = "0x01FC00A1B06EC3D1F64BC6A842CF614178A523";

	internal const string CTID_FollowedGeneric = "0x01FC00";

	internal const string CTID_FollowedSite = "0x01FC00533CDB8F4EAE447D941948EFAE32BFD5";

	internal const string CTID_MBInfo = "0x0100415C46DF0F4B45939BDEC96C5014A10E";

	internal const string CTID_Namespace = "0x0120001F6E5E1DE9E5447195CFF4F4FC5DDF5B";

	internal const string CTID_Scope = "0x01200029E1F7200C2F49D9A9C5FA014063F220";

	internal static string[] ConsolidatedItemFields;

	internal const string CreatedGreaterOrEqual = "<Geq><FieldRef Name=\"Created\"/><Value Type=\"DateTime\" IncludeTimeValue='TRUE'>{0}</Value></Geq>";

	internal static int DefaultMaxTitleLength;

	internal static string[] DontCareFields;

	internal const string FIELD_ContentTypeId = "ContentTypeId";

	internal const string FIELD_Created = "Created";

	internal const string FIELD_FarmId = "FarmId";

	internal const string FIELD_FileTypeProgid = "FileTypeProgid";

	internal const string FIELD_File_x0020_Type = "File_x0020_Type";

	internal const string FIELD_Flags = "Flags";

	internal const string FIELD_GroupId = "GroupId";

	internal const string FIELD_HasFeed = "HasFeed";

	internal const string FIELD_Hidden = "Hidden";

	internal const string FIELD_IconUrl = "IconUrl";

	internal const string FIELD_ItemChildCount = "ItemChildCount";

	internal const string FIELD_ItemId = "ItemId";

	internal const string FIELD_ItemUniqueId = "ItemUniqueId";

	internal const string FIELD_LastPostId = "LastPostId";

	internal const string FIELD_ListId = "ListId";

	internal const string FIELD_MetaInfo = "MetaInfo";

	internal const string FIELD_ParentUrl = "ParentUrl";

	internal const string FIELD_Pinned = "Pinned";

	internal const string FIELD_ServerRelativeUrl = "Server Relative URL";

	internal const string FIELD_ServerUrlProgid = "ServerUrlProgid";

	internal const string FIELD_SiteId = "SiteId";

	internal const string FIELD_SocialProps = "SocialProperties";

	internal const string FIELD_SubType = "Subtype";

	internal const string FIELD_Title = "Title";

	internal const string FIELD_UnreadMentions = "UnreadMentions";

	internal const string FIELD_Url = "Url";

	internal const string FIELD_WebId = "WebId";

	internal static string[] FollowedItemViewFields;

	internal const string GroupIdEquals = "<Eq><FieldRef Name=\"GroupId\"/><Value Type=\"Guid\">{0}</Value></Eq>";

	internal const string GroupIdIsNullOrEquals = "<Or><IsNull><FieldRef Name=\"GroupId\"/></IsNull><Eq><FieldRef Name=\"GroupId\"/><Value Type=\"Guid\">{0}</Value></Eq></Or>";

	internal const string GroupIdOrUrlEquals = "<Or><Eq><FieldRef Name=\"GroupId\"/><Value Type=\"Guid\">{0}</Value></Eq><Eq><FieldRef Name=\"Url\"/><Value Type=\"Text\">{1}</Value></Eq></Or>";

	internal static string[] GroupsSyncFields;

	internal const string HasFeedEquals = "<Eq><FieldRef Name=\"HasFeed\"/><Value Type=\"Boolean\">{0}</Value></Eq>";

	internal const string HasGroupIdNeq = "<And><IsNotNull><FieldRef Name=\"GroupId\" /></IsNotNull><Neq><FieldRef Name=\"GroupId\" /><Value Type=\"Guid\">{0}</Value></Neq></And>";

	internal const string HiddenEquals = "<Eq><FieldRef Name=\"Hidden\"/><Value Type=\"Boolean\">{0}</Value></Eq>";

	internal static string[] ItemCountFields;

	internal const string ItemRefEquals = "<And><Eq><FieldRef Name=\"ListId\"/><Value Type=\"Guid\">{0}</Value></Eq><Eq><FieldRef Name=\"ItemId\"/><Value Type=\"Integer\">{1}</Value></Eq></And>";

	internal const string ListName = "Social";

	internal static string[] MBInfoFields;

	internal static string[] MigrateItemViewFields;

	internal static string[] MinimalItemFields;

	internal const string NS_FollowedDocuments = "FollowedDocuments";

	internal const string NS_FollowedSites = "FollowedSites";

	internal const string NS_Microblogging = "Microblogging";

	internal const string NameEquals = "<Eq><FieldRef Name=\"Title\"/><Value Type=\"Text\">{0}</Value></Eq>";

	internal const string SCOPE_Private = "Private";

	internal const string SCOPE_Public = "Public";

	internal const string SocialListFeatureId = "FA8379C9-791A-4FB0-812E-D0CFCAC809C8";

	internal const string SubTypeEquals = "<Eq><FieldRef Name=\"Subtype\"/><Value Type=\"Integer\">{0}</Value></Eq>";

	internal const string UrlEquals = "<Eq><FieldRef Name=\"Url\"/><Value Type=\"Text\">{0}</Value></Eq>";
}
