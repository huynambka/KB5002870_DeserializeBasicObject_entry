namespace Microsoft.SharePoint.Deployment;

internal static class SqlDefinition
{
	public enum ErrorCodes
	{
		V_DEPL_ERROR_INVALID_CHANGE_TOKEN = 30000,
		V_DEPL_ERROR_FILE_EXISTS_IN_RECYCLE_BIN
	}

	public static class AddExportObject
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string Id = "@Id";

			public const string Url = "@Url";

			public const string Type = "@Type";

			public const string IncludeDescendants = "@IncludeDescendants";

			public const string IsMajorFileOnly = "@IsMajorFileOnly";

			public const string IsLink = "@IsLink";

			public const string IsSelected = "@IsSelected";

			public const string ReturnValue = "@ReturnValue";
		}

		public const string Command = "proc_DeplAddExportObject";
	}

	public static class AddIncrementalSearchScope
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string Id = "@Id";

			public const string Url = "@Url";

			public const string Type = "@Type";

			public const string IncludeDescendants = "@IncludeDescendants";

			public const string IsMajorFileOnly = "@IsMajorFileOnly";

			public const string ChangeTimeStart = "@ChangeTimeStart";

			public const string ChangeNumberStart = "@ChangeNumberStart";

			public const string ReturnValue = "@ReturnValue";
		}

		public const string Command = "proc_DeplAddIncrementalSearchScope";
	}

	public static class AddSiteToExport
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";
		}

		public const string Command = "exec proc_DeplAddSite @SiteId";
	}

	public static class AddExportObjectDependencies
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string IsMajorFileOnly = "@IsMajorFileOnly";

			public const string LinksOnly = "@LinksOnly";
		}

		public const string Command = "exec proc_DeplAddExportObjectDependencies @SiteId, @IsMajorFileOnly, @LinksOnly";
	}

	public static class AddExportObjectDependenciesForCopyJob
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string IsMajorFileOnly = "@IsMajorFileOnly";

			public const string LinksOnly = "@LinksOnly";

			public const string GetContentTypes = "@GetContentTypes";
		}

		public const string Command = "exec proc_DeplAddExportObjectDependenciesForCopyJob @SiteId, @IsMajorFileOnly, @LinksOnly, @GetContentTypes";
	}

	public static class AddExportObjectLinks
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string IsMajorFileOnly = "@IsMajorFileOnly";
		}

		public static class Columns
		{
			public const int RecordCount = 0;
		}

		public const string Command = "exec proc_DeplAddExportObjectLinks @SiteId, @IsMajorFileOnly";
	}

	public static class GetContentTypesToParse
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string LinksOnly = "@LinksOnly";
		}

		public static class Columns
		{
			public const int ContentTypeId = 0;

			public const int ContentTypeListId = 1;

			public const int ParentWebId = 2;
		}

		public const string Command = "exec proc_DeplGetContentTypesToParse @SiteId, @LinksOnly";
	}

	public static class CalculateIncrementalSearchScope
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";
		}

		public const string Command = "proc_DeplCalculateIncrementalSearchScope";
	}

	public static class GetIncrementalChanges
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string SearchEntireSite = "@SearchEntireSite";

			public const string ChangeTimeStart = "@ChangeTimeStart";

			public const string ChangeNumberStart = "@ChangeNumberStart";

			public const string ChangeTimeEnd = "@ChangeTimeEnd";

			public const string ChangeNumberEnd = "@ChangeNumberEnd";

			public const string IncludeUsers = "@IncludeUsers";

			public const string IncludeGroups = "@IncludeGroups";

			public const string IsMajorFileOnly = "@IsMajorFileOnly";

			public const string ReturnValue = "@ReturnValue";

			public const string MinChangeTime = "@MinChangeTime";

			public const string MinChangeNumber = "@MinChangeNumber";

			public const string IncludeAlerts = "@IncludeAlerts";
		}

		public const string Command = "proc_DeplGetIncrementalChanges";
	}

	public static class OrderExportObjects
	{
		public static class Params
		{
			public const string TestRun = "@TestRun";

			public const string ObjectCount = "@ObjectCount";
		}

		public const string Command = "proc_DeplOrderExportObjects";
	}

	public static class OrderExportObjectsForCopyJob
	{
		public static class Params
		{
			public const string TestRun = "@TestRun";

			public const string ObjectCount = "@ObjectCount";

			public const string SiteId = "@SiteId";
		}

		public const string Command = "proc_DeplOrderExportObjectsForCopyJob";
	}

	public static class GetRootObjects
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";
		}

		public static class Columns
		{
			public const int Id = 0;

			public const int Type = 1;

			public const int ParentId = 2;

			public const int WebUrl = 3;

			public const int Url = 4;

			public const int IsDependency = 5;

			public const int IsSelected = 6;
		}

		public const string Command = "proc_DeplGetRootObjects";
	}

	public static class GetSystemObjects
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";
		}

		public static class Columns
		{
			public const int Id = 0;

			public const int Type = 1;

			public const int Url = 2;
		}

		public const string Command = "proc_DeplGetSystemObjects";
	}

	public static class GetLookupListUrl
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string ListId = "@ListId";

			public const string Url = "@Url";
		}

		public const string Command = "proc_DeplGetLookupListUrl";
	}

	public static class GetNextExportObjectBatch
	{
		public static class Params
		{
			public const string LastOrdinal = "@LastOrdinal";
		}

		public static class Columns
		{
			public const int Id = 0;

			public const int Type = 1;

			public const int ParentId = 2;

			public const int ParentWebId = 3;

			public const int Url = 4;

			public const int Ordinal = 5;

			public const int IsDeleted = 6;

			public const int ContentTypeId = 7;

			public const int ParentWebUrl = 8;

			public const int EventTime = 9;

			public const int ChangeLogId = 10;

			public const int IsSiteRename = 11;

			public const int IsProvisioned = 12;
		}

		public const string Command = "exec proc_DeplGetNextObjectBatch @LastOrdinal ";
	}

	public static class GetFolderDataForExport
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string LastOrdinal = "@LastOrdinal";

			public const string VersionSetting = "@VersionSetting";
		}

		public const string Command = "exec proc_DeplGetFolderData @SiteId, @LastOrdinal, @VersionSetting";
	}

	public static class GetAlertDataForExport
	{
		public static class Columns
		{
			public const int Id = 0;

			public const int ExportObjectUrl = 1;

			public const int ExportObjectOrdinal = 2;

			public const int ParentId = 3;

			public const int WebId = 4;

			public const int ListId = 5;

			public const int ItemDocId = 6;

			public const int ListItemIntId = 7;

			public const int UserId = 8;

			public const int UserEmail = 9;

			public const int SiteUrl = 10;

			public const int WebUrl = 11;

			public const int ListUrl = 12;

			public const int AlertTitle = 13;

			public const int AlertType = 14;

			public const int EventType = 15;

			public const int AlertTemplateName = 16;

			public const int NotifyFreq = 17;

			public const int NotifyTime = 18;

			public const int NotifyTimeUTC = 19;

			public const int AlwaysNotifyBit = 20;

			public const int SystemBit = 21;

			public const int Filter = 22;

			public const int BinaryFilter = 23;

			public const int Properties = 24;

			public const int DeliveryChannel = 25;

			public const int Status = 26;

			public const int Deleted = 27;
		}
	}

	public static class CreateNonListViewFormWebPart
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string DirName = "@DocDirName";

			public const string Name = "@DocLeafName";

			public const string WebPartId = "@WebPartId";

			public const string NeedUpdateQuota = "@UpdateQuota";

			public const string ListId = "@ListId";

			public const string Type = "@Type";

			public const string Flags = "@Flags";

			public const string BaseViewId = "@BaseViewId";

			public const string DisplayName = "@DisplayName";

			public const string ContentTypeId = "@ContentTypeId";

			public const string Version = "@Version";

			public const string PartOrder = "@PartOrder";

			public const string ZoneId = "@ZoneId";

			public const string Level = "@Level";

			public const string IsIncluded = "@IsIncluded";

			public const string FrameState = "@FrameState";

			public const string WebPartTypeId = "@WebPartTypeId";

			public const string Assembly = "@Assembly";

			public const string Class = "@Class";

			public const string SolutionId = "@SolutionId";

			public const string SolutionWebId = "@SolutionWebId";

			public const string AllUsersProperties = "@AllUsersProperties";

			public const string PerUserProperties = "@PerUserProperties";

			public const string WebPartIdProperty = "@WebPartIdProperty";

			public const string Cache = "@Cache";

			public const string Source = "@Source";

			public const string UserId = "@UserId";

			public const string DeleteUsersOtherWebParts = "@bDeleteUsersOtherWebParts";

			public const string RetainObjectIdentity = "@bRetainObjectIdentity";

			public const string ViewFields = "@View";

			public const string DocId = "@DocId";
		}

		public const string Command = "proc_AddNonListViewFormWebPartForUrl ";
	}

	public static class AddLink
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string DirName = "@DirName";

			public const string LeafName = "@LeafName";

			public const string Level = "@Level";

			public const string LinkNumber = "@LinkNumber";

			public const string TargetDirName = "@TargetDirName";

			public const string TargetLeafName = "@TargetLeafName";

			public const string Type = "@Type";

			public const string Security = "@Security";

			public const string Dynamic = "@Dynamic";

			public const string ServerRel = "@ServerRel";

			public const string Search = "@Search";

			public const string WebPartId = "@WP";
		}

		public const string Command = "proc_AL";
	}

	public static class CreateNonListViewFormPersonalization
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string DocId = "@DocId";

			public const string WebPartId = "@WebPartId";

			public const string UserId = "@UserId";

			public const string PartOrder = "@PartOrder";

			public const string ZoneId = "@ZoneId";

			public const string IsIncluded = "@IsIncluded";

			public const string FrameState = "@FrameState";

			public const string UserProperties = "@UserProperties";
		}

		public const string Command = "proc_AddNonListViewFormPersonalization ";
	}

	public static class FileExistsInDatabase
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string WebId = "@WebId";

			public const string DocId = "@DocId";

			public const string Url = "@Url";

			public const string DeleteRecycleBinItems = "@DeleteRecycleBinItems";

			public const string IsDeleted = "@IsDeleted";

			public const string DocExists = "@DocExists";

			public const string DestFileId = "@DestDocId";

			public const string ReturnValue = "@ReturnValue";
		}

		public const string FileExistsCommand = "proc_FileExists ";
	}

	public static class ListItemDataForExport
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string LastOrdinal = "@LastOrdinal";

			public const string VersionSetting = "@VersionSetting";

			public const string ListId = "@ListId";

			public const string MoreColumns = "@Columns";

			public const string IsSolutionGallery = "@IsSolutionGallery";
		}

		public const string Command = "exec proc_DeplGetListItemData @SiteId, @LastOrdinal, @VersionSetting, @ListId, @Columns, @IsSolutionGallery";
	}

	public static class ListItemDataForExportForCopyJob
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string LastOrdinal = "@LastOrdinal";

			public const string VersionSetting = "@VersionSetting";

			public const string ListId = "@ListId";

			public const string MoreColumns = "@Columns";

			public const string IsSolutionGallery = "@IsSolutionGallery";

			public const string GetAttachments = "@GetAttachments";

			public const string GetLinks = "@GetLinks";

			public const string GetEventReceivers = "@GetEventReceivers";
		}

		public const string Command = "exec proc_DeplGetListItemDataForCopyJob @SiteId, @LastOrdinal, @VersionSetting, @ListId, @Columns, @IsSolutionGallery, @GetAttachments, @GetLinks, @GetEventReceivers ";
	}

	public static class GetFileDataForExport
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string LastOrdinal = "@LastOrdinal";

			public const string VersionSetting = "@VersionSetting";
		}

		public const string Command = "exec proc_DeplGetFileData @SiteId, @LastOrdinal, @VersionSetting";
	}

	public static class GetFileDataForExportForCopyJob
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string LastOrdinal = "@LastOrdinal";

			public const string VersionSetting = "@VersionSetting";

			public const string GetWebParts = "@GetWebParts";

			public const string GetLinks = "@GetLinks";

			public const string GetVersionEvents = "GetVersionEvents";
		}

		public const string Command = "exec proc_DeplGetFileDataForCopyJob @SiteId, @LastOrdinal, @VersionSetting, @GetWebParts, @GetLinks, @GetVersionEvents";
	}

	public static class GetListDataForExport
	{
		public static class Params
		{
			public const string LastOrdinal = "@LastOrdinal";

			public const string SiteId = "@SiteId";

			public const string IsIncremental = "@IsIncremental";

			public const string ChangeTimeStart = "@ChangeTimeStart";

			public const string ChangeNumberStart = "@ChangeNumberStart";

			public const string ChangeTimeEnd = "@ChangeTimeEnd";

			public const string ChangeNumberEnd = "@ChangeNumberEnd";
		}

		public const string Command = "proc_DeplGetListData";
	}

	public static class GetContentTypeDataForExport
	{
		public static class Params
		{
			public const string LastOrdinal = "@LastOrdinal";
		}

		public const string Command = "exec proc_DeplGetContentTypeData @LastOrdinal ";
	}

	public static class ExportObjectData
	{
		public const int TableIndex = 0;

		public const string TableName = "ObjectMetaData";

		public const int Id = 0;

		public const int ExportObjectUrl = 1;

		public const int ExportObjectOrdinal = 2;
	}

	public static class WebData
	{
		public const int ParentUrl = 3;

		public const int Url = 4;

		public const int AlternateHeader = 5;

		public const int Configuration = 6;

		public const int Locale = 7;

		public const int Description = 8;

		public const int Flags = 9;

		public const int ParentWebId = 10;

		public const int Language = 11;

		public const int Title = 12;

		public const int Theme = 13;

		public const int TimeCreated = 14;

		public const int TimeLastModified = 15;

		public const int Author = 16;

		public const int WebTemplate = 17;

		public const int Acl = 18;
	}

	public static class FolderData
	{
		public const int ParentWebId = 3;

		public const int LeafName = 4;

		public const int ListId = 5;

		public const int DocLibRowId = 6;

		public const int WelcomePageUrl = 7;

		public const int WelcomePageParameters = 8;

		public const int IsWebRootFolder = 9;

		public const int Acl = 10;

		public const int MetaInfo = 11;

		public const int TimeCreated = 12;

		public const int TimeLastModified = 13;

		public const int ProgId = 14;

		public const int SortBehavior = 15;
	}

	public static class WebPart
	{
		public const string TableName = "WebPart";

		public const int Id = 0;

		public const int ListId = 1;

		public const int Type = 2;

		public const int Flags = 3;

		public const int Hidden = 4;

		public const int Threaded = 5;

		public const int EditorModified = 6;

		public const int ReadOnly = 7;

		public const int Scope = 8;

		public const int RecurrenceRowset = 9;

		public const int ModerationType = 10;

		public const int Personal = 11;

		public const int Ordered = 12;

		public const int DisplayName = 13;

		public const int ContentTypeId = 14;

		public const int Url = 15;

		public const int BaseViewId = 16;

		public const int ViewXml = 17;

		public const int Level = 18;

		public const int IsDefault = 19;

		public const int ZoneId = 20;

		public const int IsIncluded = 21;

		public const int PartOrder = 22;

		public const int FrameState = 23;

		public const int Version = 24;

		public const int WebPartTypeId = 25;

		public const int Assembly = 26;

		public const int Class = 27;

		public const int SolutionId = 28;

		public const int AllUsersProperties = 29;

		public const int PerUserProperties = 30;

		public const int WebPartIdProperty = 31;

		public const int UserId = 32;

		public const int Source = 33;

		public const int CreationTime = 34;

		public const int DocId = 35;

		public const int ListRootFolderUrl = 36;
	}

	public static class WebPartVersion
	{
		public const string TableName = "WebPartVersion";

		public const int Id = 0;

		public const int ListId = 1;

		public const int Type = 2;

		public const int Flags = 3;

		public const int Hidden = 4;

		public const int Threaded = 5;

		public const int EditorModified = 6;

		public const int ReadOnly = 7;

		public const int Scope = 8;

		public const int RecurrenceRowset = 9;

		public const int ModerationType = 10;

		public const int Personal = 11;

		public const int Ordered = 12;

		public const int DisplayName = 13;

		public const int ContentTypeId = 14;

		public const int Url = 15;

		public const int BaseViewId = 16;

		public const int ViewXml = 17;

		public const int Level = 18;

		public const int IsDefault = 19;

		public const int ZoneId = 20;

		public const int IsIncluded = 21;

		public const int PartOrder = 22;

		public const int FrameState = 23;

		public const int Version = 24;

		public const int WebPartTypeId = 25;

		public const int AssemblyId = 26;

		public const int ClassId = 27;

		public const int SolutionId = 28;

		public const int AllUsersProperties = 29;

		public const int PerUserProperties = 30;

		public const int WebPartIdProperty = 31;

		public const int UserId = 32;

		public const int Source = 33;

		public const int CreationTime = 34;

		public const int DocId = 35;

		public const int ListRootFolderUrl = 36;

		public const int PageVersion = 37;
	}

	public static class ListData
	{
		public static class WebParts
		{
			public const int TableIndex = 1;

			public const string TableName = "WebParts";

			public const int Id = 0;

			public const int ListId = 1;

			public const int Type = 2;

			public const int Flags = 3;

			public const int Hidden = 4;

			public const int Threaded = 5;

			public const int EditorModified = 6;

			public const int ReadOnly = 7;

			public const int Scope = 8;

			public const int RecurrenceRowset = 9;

			public const int ModerationType = 10;

			public const int Personal = 11;

			public const int Ordered = 12;

			public const int DisplayName = 13;

			public const int ContentTypeId = 14;

			public const int Url = 15;

			public const int BaseViewId = 16;

			public const int ViewXml = 17;

			public const int Level = 18;

			public const int IsDefault = 19;

			public const int WebPartIdProperty = 20;

			public const int ZoneId = 21;

			public const int IsIncluded = 22;

			public const int PartOrder = 23;

			public const int FrameState = 24;

			public const int WebPartTypeId = 25;

			public const int DocId = 26;

			public const int OnQuickLaunch = 27;

			public const int MobileView = 28;

			public const int MobileDefaultView = 29;

			public const int DefaultViewForContentType = 30;

			public const int LockWeb = 31;

			public const int FailIfEmpty = 32;

			public const int FreeForm = 33;

			public const int FileDialog = 34;

			public const int AggregationView = 35;

			public const int IncludeRootFolder = 36;

			public const int IncludeVersions = 37;

			public const int AllUsersProperties = 38;

			public const int PerUserProperties = 39;
		}

		public static class EventReceivers
		{
			public const int TableIndex = 2;

			public const string TableName = "EventReceivers";

			public const int Id = 0;

			public const int HostId = 1;

			public const int WebId = 2;

			public const int Name = 3;

			public const int HostType = 4;

			public const int ItemId = 5;

			public const int Synchronization = 6;

			public const int Type = 7;

			public const int SequenceNumber = 8;

			public const int Url = 9;

			public const int Assembly = 10;

			public const int Class = 11;

			public const int SourceId = 12;

			public const int SourceType = 13;

			public const int SolutionId = 14;

			public const int Data = 15;

			public const int Filter = 16;

			public const int Credential = 17;
		}

		public static class DeletedFields
		{
			public const int TableIndex = 3;

			public const string TableName = "DeletedFields";

			public const int ListId = 0;

			public const int FieldId = 1;
		}

		public static class DeletedViews
		{
			public const int TableIndex = 4;

			public const string TableName = "DeletedViews";

			public const int ListId = 0;

			public const int ViewId = 1;
		}

		public static class DeletedContentTypes
		{
			public const int TableIndex = 5;

			public const string TableName = "DeletedContentTypes";

			public const int ListId = 0;

			public const int ContentTypeId = 1;
		}

		public static class UserCustomActions
		{
			public const int TableIndex = 6;

			public const string TableName = "UserCustomActions";

			public const int Id = 0;

			public const int ListId = 1;

			public const int CustomAction = 2;

			public const int Version = 3;
		}

		public static class UniqueResources
		{
			public const int TableIndex = 7;

			public const string TableName = "UniqueResources";

			public const string AllResourcesRelation = "AllResourcesRelation";

			public const int ListId = 0;

			public const int Name = 1;

			public const int Type = 2;

			public const int Category = 3;
		}

		public static class AllResources
		{
			public const int TableIndex = 8;

			public const string TableName = "AllResources";

			public const int ListId = 0;

			public const int Name = 1;

			public const int Dirty = 2;

			public const int Language = 3;

			public const int NvarcharVal = 4;

			public const int NtextVal = 5;
		}

		public const string WebPartsRelation = "WebPartsRelation";

		public const string EventReceiversRelation = "EventReceiversRelation";

		public const string DeletedFieldsRelation = "DeletedFieldsRelation";

		public const string DeletedViewsRelation = "DeletedViewsRelation";

		public const string DeletedContentTypesRelation = "DeletedContentTypesRelation";

		public const string ResourcesRelation = "ResourcesRelation";

		public const string UserCustomActionRelation = "UserCustomActionRelation";

		public const int Title = 3;

		public const int Description = 4;

		public const int Modified = 5;

		public const int Created = 6;

		public const int Version = 7;

		public const int BaseType = 8;

		public const int FeatureId = 9;

		public const int ServerTemplate = 10;

		public const int RootFolder = 11;

		public const int Template = 12;

		public const int ReadSecurity = 13;

		public const int WriteSecurity = 14;

		public const int Fields = 15;

		public const int Direction = 16;

		public const int Flags = 17;

		public const int ThumbnailSize = 18;

		public const int WebImageWidth = 19;

		public const int WebImageHeight = 20;

		public const int ImageUrl = 21;

		public const int Author = 22;

		public const int EventSinkAssembly = 23;

		public const int EventSinkClass = 24;

		public const int EventSinkData = 25;

		public const int EmailAlias = 26;

		public const int DocumentTemplateUrl = 27;

		public const int ContentTypes = 28;

		public const int Acl = 29;

		public const int MajorVersionLimit = 30;

		public const int MajorWithMinorVersionsLimit = 31;

		public const int SendToLocation = 32;

		public const int NoThrottleListOperations = 33;

		public const int TitleResource = 34;

		public const int DescriptionResource = 35;

		public const int DataSource = 36;

		public const int ValidationFormula = 37;

		public const int ValidationMessage = 38;

		public const int ScopeId = 39;

		public const int Followable = 40;

		public const int Flags2 = 41;

		public const int ListDefaultComplianceTag = 42;

		public const int ListDefaultComplianceFlags = 43;

		public const int ListDefaultComplianceTagUserId = 44;

		public const int ListDefaultComplianceTagWrittenTime = 45;

		public const int UserModified = 46;
	}

	public static class ListItemData
	{
		public static class FieldsTable
		{
			public const int TableIndex = 1;

			public const string TableName = "FieldsTable";

			public const int Id = 0;

			public const int IntId = 1;

			public const int DocId = 2;

			public const int Version = 3;

			public const int UIVersion = 4;

			public const int RowOrdinal = 5;

			public const int Level = -1;
		}

		public static class MvlFieldsTable
		{
			public const int TableIndex = 2;

			public const string TableName = "MVLFields";

			public const int Id = 0;

			public const int DocId = 1;

			public const int FieldId = 2;

			public const int IntId = 3;

			public const int Version = 4;

			public const int Ordinal = 26;
		}

		public static class ListItemVersionTable
		{
			public const int TableIndex = 3;

			public const string TableName = "VersionTable";
		}

		public static class FieldsVersionTable
		{
			public const int TableIndex = 4;

			public const string TableName = "FieldVersionTable";
		}

		public static class MvlFieldsVersionTable
		{
			public const int TableIndex = 5;

			public const string TableName = "MVLFieldVersion";
		}

		public static class LinksTable
		{
			public const int TableIndex = 6;

			public const string TableName = "LinksTable";

			public const int Id = 0;

			public const int TargetId = 1;

			public const int TargetUrl = 2;

			public const int ColumnCount = 3;
		}

		public static class AttachmentsTable
		{
			public const int TableIndex = 7;

			public const string TableName = "Attachments";

			public const int ListItemId = 0;

			public const int DocId = 1;

			public const int WebId = 2;

			public const int ListId = 3;

			public const int ScopeId = 4;

			public const int MetaInfo = 5;

			public const int TimeCreated = 6;

			public const int TimeLastModified = 7;

			public const int Size = 8;

			public const int DirName = 9;

			public const int LeafName = 10;

			public const int Url = 11;
		}

		public static class EventReceivers
		{
			public const int TableIndex = 8;

			public const string TableName = "EventReceivers";

			public const int Id = 0;

			public const int HostId = 1;

			public const int WebId = 2;

			public const int Name = 3;

			public const int HostType = 4;

			public const int ItemId = 5;

			public const int Synchronization = 6;

			public const int Type = 7;

			public const int SequenceNumber = 8;

			public const int Url = 9;

			public const int Assembly = 10;

			public const int Class = 11;

			public const int SourceId = 12;

			public const int SourceType = 13;

			public const int SolutionId = 14;

			public const int Data = 15;

			public const int Filter = 16;

			public const int Credential = 17;

			public const int ListItemId = 18;
		}

		public static class UserSolutions
		{
			public const int TableIndex = 9;

			public const string TableName = "UserSolutions";

			public const int ExportObjectId = 0;

			public const int Status = 1;
		}

		public const int ParentListId = 3;

		public const int DirName = 4;

		public const int LeafName = 5;

		public const int IntId = 6;

		public const int RowOrdinal = 7;

		public const int Version = 8;

		public const int AuthorId = 9;

		public const int EditorId = 10;

		public const int TimeLastModified = 11;

		public const int TimeCreated = 12;

		public const int Ordering = 13;

		public const int HasAttachments = 14;

		public const int ModerationStatus = 15;

		public const int IsCurrent = 16;

		public const int ItemOrder = 17;

		public const int InstanceId = 18;

		public const int CopySource = 19;

		public const int HasCopyDestinations = 20;

		public const int AuditFlags = 21;

		public const int InheritAuditFlags = 22;

		public const int ContentTypeId = 23;

		public const int ThreadIndex = 24;

		public const int UIVersion = 25;

		public const int DocId = 26;

		public const int DocType = 27;

		public const int FolderId = 28;

		public const int ProgId = 29;

		public const int SortBehavior = 30;

		public const int Acl = 31;

		public const int UserLoginName = 32;

		public const int GroupName = 33;

		public const int ComplianceTag = 34;

		public const int ComplianceFlags = 35;

		public const int ComplianceTagUserId = 36;

		public const int ComplianceTagWrittenTime = 37;

		public const int ETagVersion = 38;

		public const int CommentFlags = 39;

		public const int CommentCount = 40;

		public const int Level = -1;

		public const string ListItemRelation = "ListItemRelation";

		public const string ListItemMvlRelation = "ListItemMvlRelation";

		public const string ListItemVersionRelation = "ListItemVersionRelation";

		public const string ListItemVersionFieldVersionRelation = "ListItemVersionFieldVersionRelation";

		public const string ListItemVersionMvlFieldVersionRelation = "ListItemMvlVersionFieldVersionRelation";

		public const string LinksRelation = "LinksRelation";

		public const string AttachmentsRelation = "AttachmentsRelation";

		public const string EventReceiversRelation = "EventReceiversRelation";

		public const string UserSolutionsRelation = "UserSolutionRelation";
	}

	public static class ContentTypeData
	{
		public const int ContentTypeId = 3;

		public const int ParentWebId = 4;

		public const int ContentTypeListId = 5;
	}

	public static class UpdateWebPropertiesOnImport
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string WebId = "@WebId";

			public const string AlternateCssUrl = "@AlternateCssUrl";

			public const string CustomizedCss = "@CustomizedCssFiles";

			public const string CustomCJUrl = "@CustomCJUrl";

			public const string SecurityProviderId = "@SecurityProviderId";

			public const string ThemeComposite = "@ThemeComposite";

			public const string TimeCreated = "@TimeCreated";

			public const string WebTemplateId = "@WebTemplateId";

			public const string ProvisionConfig = "@ProvisionConfig";
		}

		public const string Command = "exec proc_DeplUpdateWebProperties @SiteId, @WebId, @AlternateCssUrl, @CustomizedCssFiles, @CustomCJUrl, @SecurityProviderId, @ThemeComposite, @TimeCreated, @WebTemplateId, @ProvisionConfig ";
	}

	public static class GetFolderById
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string FolderId = "@FolderId";

			public const string ReturnValue = "@ReturnValue";

			public const string RestoreRecycleBinItems = "@RestoreRecycleBinItems";
		}

		public static class Columns
		{
			public const int ParentWebId = 0;

			public const int Url = 1;
		}

		public const string Command = "proc_DeplGetFolderById ";
	}

	public static class ReserveNextAvailableId
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string WebId = "@WebId";

			public const string ListId = "@ListId";

			public const string ListItemId = "@ListItemId";
		}

		public const string Command = "proc_DeplReserveNextAvailableId ";
	}

	public static class GetParentWebIdForList
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string ListId = "@ListId";
		}

		public static class Columns
		{
			public const int ParentWebId = 0;
		}

		public const string Command = "proc_DeplGetParentWebIdForList ";
	}

	public static class GetListItemByDocId
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string ListId = "@ListId";

			public const string DocId = "@DocId";

			public const string ListItemId = "@ListItemId";

			public const string IsDeleted = "@IsDeleted";
		}

		public static class Columns
		{
			public const int Id = 0;
		}

		public const string Command = "proc_DeplGetListItemByDocId ";
	}

	public static class GetListItemByUrl
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string ListId = "@ListId";

			public const string DirName = "@DirName";

			public const string LeafName = "@LeafName";

			public const string ListItemId = "@ListItemId";

			public const string IsDeleted = "@IsDeleted";
		}

		public static class Columns
		{
			public const int Id = 0;
		}

		public const string Command = "proc_DeplGetListItemByUrl ";
	}

	public static class GetListItemAndReserveId
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string ListId = "@ListId";

			public const string DocId = "@DocId";

			public const string ListItemId = "@ListItemId";

			public const string DeleteRecycleBinItems = "@DeleteRecycleBinItems";

			public const string WantFlags = "@WantFlags";

			public const string RequestGuid = "@RequestGuid";

			public const string IsListItem = "@IsListItem";

			public const string IsDeleted = "@IsDeleted";

			public const string WebId = "@WebId";

			public const string OriginalListItemId = "@OriginalListItemId";

			public const string IsIdTaken = "@IsIdTaken";

			public const string ListItemUrl = "@ListItemUrl";

			public const string ReturnValue = "@ReturnValue";
		}

		public static class Columns
		{
			public const int Id = 0;
		}

		public const string Command = "proc_DeplGetListItemAndReserveId ";
	}

	public static class GetParentWebIdFromDocUrl
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string DocUrl = "@DocUrl";
		}

		public static class Columns
		{
			public const int ParentWebId = 0;

			public const int ParentListId = 1;
		}

		public const string Command = "exec proc_DeplGetParentWebIdFromDocUrl @SiteId, @DocUrl ";
	}

	public static class GetParentWebIdFromDocId
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string DocId = "@DocId";
		}

		public static class Columns
		{
			public const int ParentWebId = 0;

			public const int ParentListId = 1;
		}

		public const string Command = "proc_DeplGetParentWebIdFromDocId ";
	}

	public static class FileData
	{
		public static class DocsTable
		{
			public const int TableIndex = 1;

			public const string TableName = "DocsTable";

			public const int Id = 0;

			public const int Version = 1;

			public const int TimeCreated = 2;

			public const int TimeLastModified = 3;

			public const int DocFlags = 4;

			public const int MetaInfo = 5;

			public const int CheckinComment = 6;

			public const int Level = 7;

			public const int SetupPath = 8;

			public const int SetupPathUser = 9;

			public const int SetupPathVersion = 10;

			public const int HasStream = 11;

			public const int ListId = 12;

			public const int Size = 13;

			public const int ColumnCount = 14;

			static DocsTable()
			{
			}
		}

		public static class WebPart
		{
			public const int TableIndex = 3;
		}

		public static class Personalizations
		{
			public const int TableIndex = 4;

			public const string TableName = "Personalizations";

			public const int WebPartId = 0;

			public const int DocId = 1;

			public const int UserId = 2;

			public const int PartOrder = 3;

			public const int ZoneId = 4;

			public const int IsIncluded = 5;

			public const int FrameState = 6;

			public const int UserProperties = 7;
		}

		public static class FileVersions
		{
			public const int TableIndex = 2;

			public const string TableName = "FileVersions";

			public const int Id = 0;

			public const int Version = 1;

			public const int TimeCreated = 2;

			public const int DocFlags = 3;

			public const int MetaInfo = 4;

			public const int CheckinComment = 5;

			public const int HasStream = 6;

			public const int Size = 7;

			public const int ColumnCount = 8;

			static FileVersions()
			{
			}
		}

		public static class LinksTable
		{
			public const int TableIndex = 5;

			public const string TableName = "LinksTable";

			public const int Id = 0;

			public const int TargetId = 1;

			public const int TargetUrl = 2;

			public const int WebPartId = 3;

			public const int LinkNumber = 4;

			public const int Type = 5;

			public const int Security = 6;

			public const int Dynamic = 7;

			public const int ServerRel = 8;

			public const int Level = 9;

			public const int Search = 10;

			public const int ColumnCount = 11;
		}

		public static class WebPartVersion
		{
			public const int TableIndex = 6;
		}

		public static class FileVersionEvents
		{
			public const int TableIndex = 7;

			public const string TableName = "DocVersionEvents";

			public const int DocId = 0;

			public const int UIVersion = 1;

			public const int Id = 2;

			public const int Type = 3;

			public const int Time = 4;

			public const int UserId = 5;

			public const int Level = 6;
		}

		public const int WebId = 3;

		public const int ListId = 4;

		public const int ParentId = 5;

		public const int ScopeId = 6;

		public const int DocLibRowId = 7;

		public const int MetaInfo = 8;

		public const int Version = 9;

		public const int UIVersion = 10;

		public const int IsGhosted = 11;

		public const int TimeCreated = 12;

		public const int TimeLastModified = 13;

		public const int DirName = 14;

		public const int LeafName = 15;

		public const int SetupPath = 16;

		public const int SetupPathUser = 17;

		public const int SetupPathVersion = 18;

		public const int CheckinComment = 19;

		public const int AuditFlags = 20;

		public const int InheritAuditFlags = 21;

		public const int Level = 22;

		public const int HasStream = 23;

		public const int Size = 24;

		public const int Acl = 25;

		public const int IsSubImage = 26;

		public const int DocFlags = 27;

		public const int ComplianceTag = 28;

		public const int ComplianceFlags = 29;

		public const int ComplianceTagUserId = 30;

		public const int ComplianceTagWrittenTime = 31;

		public const string FileDocsRelation = "FileDocsRelation";

		public const string FileVersionRelation = "FileVersionRelation";

		public const string WebPartRelation = "WebPartRelation";

		public const string PersonalizationsRelation = "PersonalizationsRelation";

		public const string FileLinksRelation = "FileLinksRelation";

		public const string WebPartVersionRelation = "WebPartVersionRelation";

		public const string FileVersionEventsRelation = "FileVersionEventsRelation";
	}

	public static class GetLookupItemData
	{
		public static class Params
		{
			public const string SiteId = "@SiteId";

			public const string ListId = "@ListId";
		}

		public static class Columns
		{
			public const int Id = 0;

			public const int DocId = 1;

			public const int Url = 2;

			public const int Included = 3;
		}

		public const string CreateLookupItemsTable = "create table #LookupItems( Id int not null,ListId uniqueidentifier ,constraint LookupItems_{0}_ID_PK primary key (Id, ListId) ) ";

		public const string InsertCommand = "INSERT INTO #LookupItems VALUES ({0}, '{1}'); ";

		public const string SelectCommand = "proc_DeplGetLookupItemData ";

		public const string DeleteCommand = "DROP TABLE #LookupItems";
	}

	public const string g_ExportObjects = "#ExportObjects";

	public const string g_SecurityObjects = "#SecurityObjects";

	public const string g_LookupItems = "#LookupItems";

	public const string g_IncrementalSearchScope = "#IncrementalSearchScope";

	public const string g_Separator = ", ";

	public const string g_Output = " OUTPUT ";

	public const string DeleteExportObjectsTable = "IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[#ExportObjects]') AND type in (N'U')) DROP TABLE [dbo].[#ExportObjects]";

	public const string DeleteIncrementalSearchTable = "IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[#IncrementalSearchScope]') AND type in (N'U')) DROP TABLE [dbo].[#IncrementalSearchScope]";

	public const string DeleteSecurityObjectsTable = "IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[#SecurityObjects]') AND type in (N'U')) DROP TABLE [dbo].[#SecurityObjects]";

	public const string SelectExportObjectsTable = "SELECT * FROM #ExportObjects";

	public const int ExportObjectBatchSize = 100;

	public static readonly string CreateExportObjectsTable = "CREATE TABLE #ExportObjects( Id uniqueidentifier not null primary key nonclustered,Type tinyint not null ,Level int not null ,ParentId uniqueidentifier null ,ParentWebId uniqueidentifier null ,ParentWebUrl nvarchar(" + 256 + ") COLLATE Latin1_General_CI_AS_KS_WS null ,IncludeDescendants tinyint not null default 0 ,DirName nvarchar(" + 400 + ") COLLATE Latin1_General_CI_AS_KS_WS null ,LeafName nvarchar(" + 400 + ") COLLATE Latin1_General_CI_AS_KS_WS null ,FullUrl nvarchar(" + 400 + ") COLLATE Latin1_General_CI_AS_KS_WS null ,IsDependency tinyint not null default 0 ,IsDeleted tinyint not null default 0 ,IsSiteRename tinyint not null default 0 ,IsProvisioned tinyint not null default 1 ,ContentTypeId varbinary(" + 512 + ") null ,ContentTypeListId uniqueidentifier null ,ParseContentType tinyint not null default 0,IsLink tinyint not null default 0,EventTime datetime null,ChangeLogId bigint null,Ordinal int null ,IsSelected tinyint not null default 0 ,IsIncremental tinyint not null default 0 ) CREATE NONCLUSTERED INDEX exportobjects_url ON #ExportObjects(FullUrl, Type) CREATE NONCLUSTERED INDEX exportobjects_IdIsDeleted ON #ExportObjects(Id, IsDeleted) CREATE NONCLUSTERED INDEX exportobjects_TypeIsDeleted ON #ExportObjects(Type, IsDeleted) INCLUDE (Id, DirName, LeafName) CREATE NONCLUSTERED INDEX exportobjects_TypeParentWeb ON #ExportObjects(Type, ParentWebId) INCLUDE (Id, ParentId, DirName, LeafName, FullUrl, IsDeleted, EventTime)CREATE NONCLUSTERED INDEX exportobjects_DirNameLeafName ON #ExportObjects(DirName, LeafName)";

	public static readonly string CreateIncrementalSearchTable = "CREATE TABLE #IncrementalSearchScope( Id uniqueidentifier not null primary key nonclustered,Type tinyint not null ,Level int not null ,IncludeDescendants tinyint not null default 0 ,ParentId uniqueidentifier null ,ParentWebId uniqueidentifier null ,DirName nvarchar(" + 400 + ") COLLATE Latin1_General_CI_AS_KS_WS null ,LeafName nvarchar(" + 400 + ") COLLATE Latin1_General_CI_AS_KS_WS null ,FullUrl nvarchar(" + 400 + ") COLLATE Latin1_General_CI_AS_KS_WS null ,ChangeTime datetime not null ,ChangeNumber int not null ,IsSelected tinyint not null default 0 ) ";

	public static readonly string CreateSecurityObjectsTable = "CREATE TABLE #SecurityObjects( Id uniqueidentifier not null primary key nonclustered,Type tinyint not null ,ParentWebId uniqueidentifier null ,DirName nvarchar(" + 400 + ") COLLATE Latin1_General_CI_AS_KS_WS null ,LeafName nvarchar(" + 400 + ") COLLATE Latin1_General_CI_AS_KS_WS null ,FullUrl nvarchar(" + 400 + ") COLLATE Latin1_General_CI_AS_KS_WS null ) ";
}
