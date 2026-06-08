using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.MicroService.Internal;

namespace Microsoft.FileServices;

internal class FileServiceConstants
{
	internal enum FieldQueryType
	{
		Eq,
		BeginsWith
	}

	internal static class Annotations
	{
		internal const string ContentNamespace = "content";

		internal const string GraphNamespace = "microsoft.graph";

		internal const string NameNamespace = "name";

		internal const string ConflictBehavior = "conflictBehavior";

		internal const string DownloadUrl = "downloadUrl";

		internal const string SourceUrl = "sourceUrl";

		internal const string ContentDownloadUrl = "content.downloadUrl";

		internal const string GraphDownloadUrl = "microsoft.graph.downloadUrl";

		internal const string PrefixedContentDownloadUrl = "@content.downloadUrl";

		internal const string PrefixedGraphDownloadUrl = "@microsoft.graph.downloadUrl";

		internal const string GraphConflictBehavior = "microsoft.graph.conflictBehavior";

		internal const string NameConflictBehavior = "name.conflictBehavior";

		internal const string PrefixedGraphConflictBehavior = "@microsoft.graph.conflictBehavior";

		internal const string PrefixedNameConflictBehavior = "@name.conflictBehavior";
	}

	internal static class Preferences
	{
		internal const string HonorNonIndexedQueriesWarningMayFailRandomly = "HonorNonIndexedQueriesWarningMayFailRandomly";

		internal const string IncludeCrossGeoResultsWarningMayFailRandomly = "IncludeCrossGeoResultsWarningMayFailRandomly";
	}

	internal static class BaseItem
	{
		public const string Description = "description";

		public const string Name = "name";

		public const string ParentReference = "parentReference";
	}

	internal static class BooleanStrings
	{
		public const string False = "false";

		public const string True = "true";
	}

	internal static class ServerVariables
	{
		public const string BlockThumbnailDimensionResolution = "BlockThumbnailDimensionResolution";

		public const string HydrateFileHash = "HydrateFileHash";

		public const string IsExpandChildrenRequest = "IsExpandChildrenRequest";

		public const string FilterQuery = "Filter";

		public const string TopValue = "Top";

		public const string SkipValue = "Skip";
	}

	internal static class SharingOptions
	{
		public const string users_Scope = "users";

		public const string anonymousLink_Scope = "anonymous";

		public const string organizationLink_Scope = "organization";

		public const string read_Role = "read";

		public const string write_Role = "write";
	}

	internal static class DLPOptions
	{
		[Flags]
		public enum DlpType
		{
			none = 0,
			notify = 1,
			block = 2
		}
	}

	internal static class DriveType
	{
		public const string Business = "business";

		public const string DocumentLibrary = "documentLibrary";
	}

	internal static class ODataOptions
	{
		internal const char Prefix = '$';

		internal const string PrefixAsString = "$";

		internal const string EncodedPrefixAsString = "%24";

		internal const string InstanceAnnotationPrefix = "@";

		internal const string EncodedInstanceAnnotationPrefix = "%40";

		internal const string Count = "count";

		internal const string Expand = "expand";

		internal const string Filter = "filter";

		internal const string Levels = "levels";

		internal const string OrderBy = "orderby";

		internal const string Search = "search";

		internal const string Select = "select";

		internal const string Skip = "skip";

		internal const string SkipToken = "skiptoken";

		internal const string Top = "top";

		internal const string Value = "value";

		internal const string DeltaToken = "deltatoken";

		internal const string PrefixedCount = "$count";

		internal const string PrefixedExpand = "$expand";

		internal const string PrefixedFilter = "$filter";

		internal const string PrefixedLevels = "$levels";

		internal const string PrefixedOrderBy = "$orderby";

		internal const string PrefixedSearch = "$search";

		internal const string PrefixedSelect = "$select";

		internal const string PrefixedSkip = "$skip";

		internal const string PrefixedSkipToken = "$skiptoken";

		internal const string PrefixedTop = "$top";

		internal const string PrefixedValue = "$value";

		internal const string PrefixedDeltaToken = "$deltatoken";

		internal const string EncodedPrefixedCount = "%24count";

		internal const string EncodedPrefixedExpand = "%24expand";

		internal const string EncodedPrefixedFilter = "%24filter";

		internal const string EncodedPrefixedLevels = "%24levels";

		internal const string EncodedPrefixedOrderBy = "%24orderby";

		internal const string EncodedPrefixedSearch = "%24search";

		internal const string EncodedPrefixedSelect = "%24select";

		internal const string EncodedPrefixedSkip = "%24skip";

		internal const string EncodedPrefixedSkipToken = "%24skiptoken";

		internal const string EncodedPrefixedTop = "%24top";

		internal const string EncodedPrefixedValue = "%24value";

		internal const string EncodedPrefixedDeltaToken = "%24deltatoken";

		internal static readonly string[] All = new string[11]
		{
			"count", "expand", "filter", "levels", "orderby", "search", "select", "skip", "skiptoken", "top",
			"deltatoken"
		};

		internal static readonly string[] PrefixedAll = new string[11]
		{
			"$count", "$expand", "$filter", "$levels", "$orderby", "$search", "$select", "$skip", "$skiptoken", "$top",
			"$deltatoken"
		};

		internal static readonly HashSet<string> PrefixedAllowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "$deltatoken", "$expand", "$filter", "$orderby", "$search", "$select", "$skiptoken", "$top" };
	}

	internal const string Namespace_Action = "action";

	internal const string Namespace_OneDrive = "oneDrive";

	internal const string Namespace_Upload = "upload";

	internal const string Namespace_View = "view";

	internal const string FileServiceDriveEntitySetName = "drives";

	internal const string FileServiceFileEntitySetName = "files";

	internal const string FileServiceThumbnailEntitySetName = "thumbnails";

	internal const string AuthorFieldName = "Author";

	internal const string AuthorNameFieldName = "Author_x005f_Name";

	internal const string AuthorTitleFieldName = "Author_x005f_Title";

	internal const string EditorFieldName = "Editor";

	internal const string EditorNameFieldName = "Editor_x005f_Name";

	internal const string EditorTitleFieldName = "Editor_x005f_Title";

	internal const string AppAuthorFieldName = "AppAuthor";

	internal const string AppEditorFieldName = "AppEditor";

	internal const string FolderChildCountName = "FolderChildCount";

	internal const string MetaInfoFieldName = "MetaInfo";

	internal const int DefaultRowLimit = 200;

	internal const string DefaultThumbnailSetId = "0";

	internal const string OneNoteSearchResultTypeId = "12";

	internal const string ContentRangeHeaderKey = "Content-Range";

	internal const string ODataVersionHeaderKey = "ODATA-VERSION";

	internal const string RangeHeaderKey = "Range";

	internal const string AcceptRangeHeaderValue_Bytes = "bytes";

	internal const string ContentTypeHeaderValue_Stream = "application/octet-stream";

	internal const string ContentTypeHeaderValue_StubFile = "application/ms-stubfile";

	internal const string ODataVersion3HeaderValue = "3.0";

	internal const string HttpVerbGet = "GET";

	internal const string HttpVerbPatch = "PATCH";

	internal const string HttpVerbPost = "POST";

	internal const string HttpVerbPut = "PUT";

	internal const string HttpVerbDelete = "DELETE";

	internal const string HttpVerbHead = "HEAD";

	internal const string GuidParamName = "guid";

	internal const string PathParamName = "path";

	internal const string DeferredCommitParamName = "dc";

	internal const string OverwriteParamName = "overwrite";

	internal const string NameConflictDefaultValue = "replace";

	internal const string NameConflictFailValue = "fail";

	internal const string NameConflictReplaceValue = "replace";

	internal const string NameConflictRenameValue = "rename";

	internal const string Header_AllowPostToNewItem = "X-AllowPostToNewItem";

	internal const string Header_IfMatch = "If-Match";

	internal const string Header_Authorization = "Authorization";

	internal const string Header_SharePointCTag = "X-SP-CONTENTTAG";

	internal const string Header_Prefer = "Prefer";

	internal const string Header_PreferTemplateOption = "ms-response-templates";

	internal const string Header_PreferenceApplied = "Preference-Applied";

	internal const string Header_OwnerEmail = "OwnerEmail";

	internal const string Header_EncodedItemId = "EncodedItemId";

	internal const string Header_X_AGS_RouteKey = "X-AGS-RouteKey";

	internal const string Header_X_AGS_RouteKeyApplicationEndpointList = "X-AGS-RouteKeyApplicationEndpointList";

	internal const string Header_X_AGSRESP_RouteKey = "X-AGSRESP-RouteKey";

	internal const string Header_X_AGSRESP_RouteKeyApplicationEndpointList = "X-AGSRESP-RouteKeyApplicationEndpointList";

	internal const string Header_X_AGSRESP_TransparentRedirect = "X-AGSRESP-TransparentRedirect";

	internal const string Prefer_AutoRedeem = "autoredeem";

	internal const string Prefer_DeltaShowRemovedAsDeleted = "deltashowremovedasdeleted";

	internal const string Prefer_DeltaTraversePermissionGaps = "deltatraversepermissiongaps";

	internal const string Prefer_RedeemSharingLink = "redeemsharinglink";

	internal const string Prefer_RedeemSharingLinkIfNecessary = "redeemsharinglinkifnecessary";

	internal const string Prefer_GetDefaultLink = "getdefaultlink";

	internal const string DriveStateExceeded = "exceeded";

	internal const string DriveStateNormal = "normal";

	internal const string DriveStateNearing = "nearing";

	internal const string ViewLinkId = "QTIwQjJBQ0YtMDI2Qi00QjM2LUE0QTMtRTYxMDJDM0JDNzYx";

	internal const string EditLinkId = "OEJBNjA4Q0MtN0Q2MC00RjEzLUEyNzItOEIzQUI5M0ZCOEQ3";

	internal const string OrgViewLinkId = "N0JCQTQ2MzItRTAxQi00RDlBLUFEMkEtNEZCMTZDRkFDODM3";

	internal const string OrgEditLinkId = "QTBFQTRGRDItNURFMS00MjkyLUE1QTgtMjhBQUU3RTAzN0Iy";

	internal const string CompositeIdPattern = "[A-Z0-9]{2}[A-Z2-7]{32}";

	internal const string GuidPattern = "[0-9a-fA-F]{8}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{12}";

	internal const int LargeThumbnailHeight = 800;

	internal const int LargeThumbnailWidth = 800;

	internal const string DriveCompositeIdPattern = "b![a-zA-Z0-9\\-_]{64}";

	internal const char OldDriveCompositeIdSeparator = ',';

	internal const string OldDriveCompositeIdPattern = "[a-zA-Z0-9\\-_]{147}";

	internal const string EarliestDeltaToken = "earliest";

	internal const string LatestDeltaToken = "latest";

	internal const int MediumThumbnailHeight = 176;

	internal const int MediumThumbnailWidth = 176;

	internal const int SmallThumbnailHeight = 96;

	internal const int SmallThumbnailWidth = 96;

	internal const string QueryParameter_Force303 = "force303";

	internal const string QueryParameter_SearchQueryText = "q";

	internal const string QueryParameter_Token = "token";

	internal const string QueryParameter_AllowExternal = "allowExternal";

	internal const string SharedDocumentsFolderResourceId = "shareddocuments_Folder";

	internal const string DocumentsFolderResourceId = "documents_Folder";

	internal const string ContentClass = "STS_ListItem_DocumentLibrary";

	internal const string UrlSegment_Me = "me";

	internal const string UrlSegment_Drive = "drive";

	internal const string UrlSegment_DriveItem = "driveItem";

	internal const string UrlSegment_Drives = "drives";

	internal const string UrlSegment_MeDrive = "me/drive";

	internal const string UrlSegment_DriveRoot = "drive/root";

	internal const string UrlSegment_DriveItems = "drive/items";

	internal const string UrlSegment_List = "list";

	internal const string UrlSegment_Lists = "lists";

	internal const string UrlSegment_Apps = "apps";

	internal const string UrlSegment_Actions = "actions";

	internal const string UrlSegment_Analytics = "analytics";

	internal const string UrlSegment_Thumbnails = "thumbnails";

	internal const string UrlSegment_Formats = "formats";

	internal const string UrlSegment_SWM = "view.sharedWithMe";

	internal const string UrlSegment_Recent = "view.recent";

	internal const string UrlSegment_Permissions = "permissions";

	internal const string UrlSegment_Special = "special";

	internal const string UrlSegment_Subscriptions = "subscriptions";

	internal const string UrlSegment_Versions = "versions";

	internal const string UrlSegment_Streams = "streams";

	internal const string UrlSegment_Site = "site";

	internal const string UrlSegment_Sites = "sites";

	internal const string UrlSegment_StreamContent = "streamContent";

	internal const string UrlSegment_GetById = "getById";

	internal const string UrlSegment_GetByIdThenPath = "getByIdThenPath";

	internal const string UrlSegment_GetByPath = "getByPath";

	internal const string UrlSegment_GetByRelativePath = "getByRelativePath";

	internal const string UrlSegment_GetBaseItemByUrl = "getBaseItemByUrl";

	internal const string UrlSegment_GetCustomThumbnail = "getCustomThumbnail";

	internal const string UrlSegment_Children = "children";

	internal const string UrlSegment_AppData = "appdata";

	internal const string UrlSegment_RootColon = "root:";

	internal const string UrlSegment_RootItem = "items('root')";

	internal const string UrlSegment_AppDataItem = "items('appdata')";

	internal const string UrlSegment_SharePoint = "sharePoint";

	internal const string UrlSegment_TrackedItems = "trackedItems";

	internal const string UrlSegment_Columns = "columns";

	internal const string UrlSegment_ColumnLinks = "columnLinks";

	internal const string UrlSegment_ContentTypes = "contentTypes";

	internal const string UrlSegment_ThumbnailContent = "thumbnailContent";

	internal const string UrlSegment_Content = "content";

	internal const string UrlSegment_CreateSession = "createSession";

	internal const string UrlSegment_CreateUploadSession = "createUploadSession";

	internal const string UrlSegment_UploadSession = "uploadSession";

	internal const string UrlSegment_GetUploadStatus = "getUploadStatus";

	internal const string UrlSegment_Force303 = "force303";

	internal const string UrlSegment_Internal = "internal";

	internal const string UrlSegment_UploadContent = "uploadContent";

	internal const string UrlSegment_Operations = "operations";

	internal const string QueryOption_Children = "children/";

	internal const string ItemStream_OriginalContentName = "content";

	internal const string ItemStream_RequestHeader_IfNotExistReturnOriginal = "X-MeTA-IfNotExist-ReturnOriginal";

	internal const string Property_Item_Image = "image";

	internal const string Property_Item_Video = "video";

	internal const string Property_Item_Photo = "photo";

	internal const string Property_Item_Commands = "commands";

	internal const string Property_System = "system";

	internal const string AsyncOperationStatus_Completed = "completed";

	internal const string Type_ColumnDefinition = "columnDefinition";

	internal const string Type_ColumnDefinitionFullyQualified = "oneDrive.columnDefinition";

	internal const string Type_Item = "item";

	internal const string Type_ItemFullyQualified = "oneDrive.item";

	internal const string EntityTag_CTagPrefix = "\"c:";

	internal const string EntityContainerFullName = "microsoft.coreServices.entityContainer";

	internal const string FullControlPermissions = "allsites.fullcontrol";

	internal const string Exo_FilesReadAll_Permissions = "Files.Read.All";

	internal const string Exo_GroupReadWriteAllAndFilesReadAll_Permissions = "Group.Read.Shared Files.Read.All Group.ReadWrite.All";

	internal const string Exo_SitesReadAll_Permissions = "Sites.Read.All";

	internal const string API_V2_PATH = "_api/v2.0";

	internal const string API_V21_PATH = "_api/v2.1";

	internal const string Exo_Skip_File_Security_Trimming_Permissions = "Privilege.SkipFileSecurityTrimming";

	internal const string Exo_Skip_File_Security_Trimming_Skip_Client_Access_Rules_Permissions = "Privilege.SkipFileSecurityTrimming Privilege.SkipClientAccessRules";

	internal const string UtcDateTimeFormat = "yyyy-MM-dd'T'HH:mm:ss.fff'Z'";

	internal const int DefaultPageSize = 200;

	internal const int GroupsDefaultPageSize = 50;

	internal const string CreatedDateTime_ClientFieldName = "CreatedDateTime_Client";

	internal const string LastModifiedDateTime_ClientFieldName = "LastModifiedDateTime_Client";

	internal const int SizeOfGuid = 16;

	internal const int ItemIdLength = 34;

	internal const int ItemIdPrefixLength = 2;

	internal const string ItemIdPrefix_V1 = "01";

	internal const string DriveCompositeIdPrefix = "b!";

	internal const string Base64EncodedUrlPrefix = "u!";

	internal const string V20 = "2.0";

	internal const string FileServiceV2UrlPathPartition = "v2.0";

	internal const string ApiEndPointWithV2UrlPathPartition = "/_api/v2.0/";

	internal const string ClientSvcEndPointWithV2UrlPathPartition = "/_vti_bin/client.svc/v2.0/";

	internal const string V21 = "2.1";

	internal const string FileServiceV21UrlPathPartition = "v2.1";

	internal const string ApiEndPointWithV21UrlPathPartition = "/_api/v2.1/";

	internal const string ClientSvcEndPointWithV21UrlPathPartition = "/_vti_bin/client.svc/v2.1/";

	internal const string TokenParamName = "token";

	internal const string UrlSegment_Items = "items";

	internal const string UrlSegment_Shares = "shares";

	internal const string UrlSegment_Root = "root";

	internal const string UrlSegment_Delta = "/view.delta";

	internal static string TempFilePrefix;

	internal static string CompactTempFilePrefix;

	internal static string ItemTypeFolder;

	internal static string ItemTypeFile;

	internal static string ItemODataTypeFolder;

	internal static string ItemODataTypeFile;

	internal static string SPPrefix;

	internal static string FileItemRootPath;

	internal static string DeltaRootFolderName;

	internal static readonly Guid AllowDeferredCommitKillSwitch;

	internal static readonly Guid RenameKillSwitch;

	internal static readonly Guid FlexibleLinksKillSwitch;

	internal static readonly Guid SizeAndModifiedFieldsKillSwitch;

	internal static readonly Guid AuthZChecksKillSwitch;

	internal static readonly Guid NonClientFileRestoreKillSwitch;

	internal static readonly Guid RetrieveOwnerEmailKillSwitch;

	internal static readonly Guid DetectActivitiesExpandForFileAnalytics;

	internal static readonly Guid AnalyticsHelperSetHttpWebRequestProxyToNull;

	internal static readonly Guid SearchClientTypeKillSwitch;

	internal static readonly Guid AnalyticsHelperEnsureOutboundHttpConnection;

	internal static readonly Guid AnalyticsUpdateQueryStringFromPrivacySettings;

	internal static readonly Guid AnalyticsPermissionScope;

	internal static readonly Guid AnalyticsHelperXAnchorMailbox;

	internal static readonly Guid LimitResultsToCurrentSiteKillSwitch;

	internal static readonly Guid HonorFlexibleLinksKillSwitch;

	internal static readonly Guid DefaultExchangeEndPoint;

	internal static readonly Guid ExchangePathToGroupSites;

	internal static readonly Guid ExtractAuthHeaderFromRequestKillSwitch;

	internal static readonly Guid UseGroupIdForGroupDetection;

	internal static readonly Guid UseCamlQueryBuilderToEncodePagingTokenKillSwitch;

	internal static readonly Guid CapTopInsteadOfFailingKillSwitch;

	internal static readonly Guid UseMoveCopyHelperKillSwitch;

	internal static readonly Guid UseSharedFileServiceHelperForIdsKillSwitch;

	internal static readonly Guid UseSiteIdTenantIdForMailboxPath;

	internal static readonly Guid NewScopeForBypassSecurityTrimming;

	internal static readonly Guid ExposeMalwareFacetKillSwitch;

	internal static readonly Guid DisableAnalayticsSearchKillSwitch;

	internal static readonly Guid AlignSystemDefinitionWithVroomKillSwitch;

	internal static readonly Guid AppDataKillSwitch;

	internal static readonly Guid ConvertMinValueDateTimeToNullKillSwitch;

	internal static readonly Guid UseViewListItemsPermsKillSwitch;

	internal static readonly string[] AppsTrustedForAccessWopi;

	internal static readonly string[] AppsTrustedForPutAlternateStream;

	internal static readonly Dictionary<string, string> InvalidItemNames;

	internal static readonly HashSet<string> ImageExtensions;

	internal static readonly Dictionary<string, ExpFeatureId?> ExtensionsWithThumbnails;

	internal static string FileItemRoot;

	internal static string FileItemRootId;

	internal static readonly Guid FileItemRootIdGuid;

	static FileServiceConstants()
	{
		TempFilePrefix = "~temp_";
		CompactTempFilePrefix = "~tmp";
		ItemTypeFolder = "Folder";
		ItemTypeFile = "File";
		ItemODataTypeFolder = "Microsoft.FileServices.Folder";
		ItemODataTypeFile = "Microsoft.FileServices.File";
		SPPrefix = "SP.";
		FileItemRootPath = "/";
		DeltaRootFolderName = "rootfolder";
		AllowDeferredCommitKillSwitch = Guid.Parse("9C5C834F-425D-42AA-922E-B3C4CE35BD82");
		RenameKillSwitch = Guid.Parse("C8135F47-6924-4491-ACEC-DB5C0DDCEA8E");
		FlexibleLinksKillSwitch = Guid.Parse("79D16D23-373A-41FC-B49C-8FD6383135D1");
		SizeAndModifiedFieldsKillSwitch = Guid.Parse("ACDC7EC0-6924-4A26-B6C4-0098C6A8D3C3");
		AuthZChecksKillSwitch = Guid.Parse("5DCDD350-BFD0-4317-A857-586875691349");
		NonClientFileRestoreKillSwitch = new Guid("8691D198-68F4-4B84-8BA1-3ADE44B4E406");
		RetrieveOwnerEmailKillSwitch = Guid.Parse("DC6183FC-09CC-470C-85C3-222E571FAF71");
		DetectActivitiesExpandForFileAnalytics = Guid.Parse("C2A9EC6C-F01E-4EB6-A8F8-B8595FEBB540");
		AnalyticsHelperSetHttpWebRequestProxyToNull = Guid.Parse("FC46E351-3E2D-4CD4-AB29-997E34F625A5");
		SearchClientTypeKillSwitch = Guid.Parse("AB7A56C9-3D4E-477A-8938-16B9EDA69DE5");
		AnalyticsHelperEnsureOutboundHttpConnection = Guid.Parse("2FEE33EF-F312-4EAB-8ECB-9A7A886A2D55");
		AnalyticsUpdateQueryStringFromPrivacySettings = Guid.Parse("BC5B1E79-7C17-4B8D-BD8C-0FA7D5F69617");
		AnalyticsPermissionScope = Guid.Parse("357d0e13-1f43-44bc-9374-6efe6e27e1f1");
		AnalyticsHelperXAnchorMailbox = Guid.Parse("80CAE65F-97F2-4E40-B810-71C911EA56B7");
		LimitResultsToCurrentSiteKillSwitch = Guid.Parse("1C50D7F8-077C-40C4-910D-80C04D019F81");
		HonorFlexibleLinksKillSwitch = Guid.Parse("2029594C-380B-44AA-9F83-CA66E8D05D0E");
		DefaultExchangeEndPoint = Guid.Parse("b4bfe000-bee3-4b20-b76f-2904922d3bc3");
		ExchangePathToGroupSites = Guid.Parse("611c42b3-d03d-4f72-ad46-1b36dc71eb83");
		ExtractAuthHeaderFromRequestKillSwitch = Guid.Parse("0BB26322-69F2-44FC-BA6F-256223A03B8F");
		UseGroupIdForGroupDetection = Guid.Parse("163e769e-9eda-4cb3-a094-6262d573acde");
		UseCamlQueryBuilderToEncodePagingTokenKillSwitch = Guid.Parse("ae218170-2aea-4301-bfd6-48588b930135");
		CapTopInsteadOfFailingKillSwitch = Guid.Parse("b6bab8fd-2860-4eff-9d61-f376066ce91a");
		UseMoveCopyHelperKillSwitch = Guid.Parse("f2ed3952-bd44-4a3f-a7ee-e528feadb8e4");
		UseSharedFileServiceHelperForIdsKillSwitch = Guid.Parse("1b10fc82-dcca-4a8e-97e7-d078b68d51ba");
		UseSiteIdTenantIdForMailboxPath = Guid.Parse("9f23c232-4af9-402d-bffa-7365114375da");
		NewScopeForBypassSecurityTrimming = Guid.Parse("68adc405-a4ac-4c3a-a589-1acb32f8e3f7");
		ExposeMalwareFacetKillSwitch = Guid.Parse("8582a577-0c69-4c00-b697-9935a8017dd8");
		DisableAnalayticsSearchKillSwitch = Guid.Parse("a5ded5f3-788d-4f57-824a-4cf31042bf62");
		AlignSystemDefinitionWithVroomKillSwitch = Guid.Parse("9250d319-c136-4a47-9f49-32b280d75bd4");
		AppDataKillSwitch = Guid.Parse("BCA01032-2D21-417B-BE55-F4D9ED1A0EE3");
		ConvertMinValueDateTimeToNullKillSwitch = Guid.Parse("3c1b599d-0039-4c4e-a124-0a0c5fc1a907");
		UseViewListItemsPermsKillSwitch = Guid.Parse("0AC1C86B-A950-4212-8BB9-D9DC4F0596B7");
		AppsTrustedForAccessWopi = new string[3] { "00000003-0000-0000-c000-000000000000", "944f0bd1-117b-4b1c-af26-804ed95e767e", "0cd196ee-71bf-4fd6-a57c-b491ffd4fb1e" };
		AppsTrustedForPutAlternateStream = new string[2] { "944f0bd1-117b-4b1c-af26-804ed95e767e", "0cd196ee-71bf-4fd6-a57c-b491ffd4fb1e" };
		InvalidItemNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { { "forms", "Name is reserved for list forms folder." } };
		ImageExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			".dcm", ".dcm30", ".dic", ".dicm", ".dicom", ".gif", ".jpeg", ".jpe", ".jpg", ".bmp",
			".png", ".tiff", ".tif", ".ico"
		};
		ExtensionsWithThumbnails = new Dictionary<string, ExpFeatureId?>(ImageExtensions.ToDictionary((string x) => x, (string x) => (ExpFeatureId?)null), StringComparer.OrdinalIgnoreCase)
		{
			{ ".doc", null },
			{ ".docx", null },
			{ ".htm", null },
			{ ".html", null },
			{ ".key", null },
			{ ".markdown", null },
			{ ".md", null },
			{ ".numbers", null },
			{ ".odf", null },
			{ ".pages", null },
			{ ".pdf", null },
			{ ".pot", null },
			{ ".potm", null },
			{ ".potx", null },
			{ ".pps", null },
			{ ".ppsm", null },
			{ ".ppsx", null },
			{ ".ppt", null },
			{ ".pptm", null },
			{ ".pptx", null },
			{ ".txt", null },
			{ ".xls", null },
			{ ".xlsm", null },
			{ ".xlsx", null }
		};
		FileItemRoot = "root";
		FileItemRootId = "EA8CC6BE-FFDB-43D7-976F-BC7DA445C639";
		FileItemRootIdGuid = new Guid(FileItemRootId);
		foreach (string videoMediaType in MediaTAUrlGenerator.VideoMediaTypes)
		{
			ExtensionsWithThumbnails.Add("." + videoMediaType, ExpFeatureId.FileServiceV2UseMediaTAForVideoThumbnails);
		}
	}
}
