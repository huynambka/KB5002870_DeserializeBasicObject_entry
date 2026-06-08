namespace Microsoft.SharePoint.Deployment;

internal class XmlSchemaDefinition
{
	public class SPObjectCollectionType
	{
		public const string ListItemFieldCollection = "ListItemFieldCollection";

		public const string SPViewCollection = "SPViewCollection";

		public const string SPFieldCollection = "SPFieldCollection";

		public const string SPFileVersionCollection = "SPFileVersionCollection";

		public const string SPListItemVersionCollection = "SPListItemVersionCollection";

		public const string SPFormCollection = "SPFormCollection";

		public const string SPAttachmentCollection = "SPAttachmentCollection";

		public const string DeploymentWebPartCollection = "SPWebPartCollection";

		public const string SPPersonalizationCollection = "SPPersonalizationCollection";

		public const string SPFieldLinkCollection = "SPFieldLinkCollection";

		public const string SPAlertCollection = "SPAlertCollection";

		public const string SPContentTypeCollection = "SPContentTypeCollection";

		public const string SPEventReceiverDefinitionCollection = "SPEventReceiverDefinitionCollection";

		public const string ListDeletedFields = "ListDeletedFields";

		public const string ListDeletedViews = "ListDeletedViews";

		public const string ListDeletedContentTypes = "ListDeletedContentTypes";

		public const string SPUserResourceCollection = "SPUserResourceCollection";

		public const string SPUserCustomActionCollection = "SPUserCustomActionCollection";

		public const string SPUserSolutionCollection = "SPUserSolutionCollection";

		public const string SPFieldIndexCollection = "SPFieldIndexCollection";

		public const string DeploymentUsers = "DeploymentUsers";

		public const string DeploymentUserX = "DeploymentUserX";

		public const string DeploymentGroups = "DeploymentGroups";

		public const string DeploymentGroupX = "DeploymentGroupX";

		public const string SPLinkCollection = "SPLinkCollection";

		public const string DeploymentScopes = "DeploymentScopes";

		public const string DeploymentRoles = "DeploymentRoles";

		public const string DeploymentRoleX = "DeploymentRoleX";

		public const string DeploymentRoleAssignments = "DeploymentRoleAssignments";

		public const string DeploymentRoleAssignmentX = "DeploymentRoleAssignmentX";

		public const string DeploymentWebMembers = "DeploymentWebMembers";

		public const string SPXmlDocumentCollection = "SPXmlDocumentCollection";

		public const string SPFileVersionEventCollection = "SPFileVersionEventCollection";

		public const string DeploymentSharedWithEvents = "DeploymentSharedWithEvents";

		public const string DeploymentSharedWithMembers = "DeploymentSharedWithMembers";

		public const string SPCommentCollection = "SPCommentCollection";

		public const string SPActivityCollection = "SPActivityCollection";
	}

	public class SecurityModificationType
	{
		public const string Operation = "Operation";

		public const string OperationCode = "OperationCode";

		public const string Add = "Add";

		public const string Delete = "Delete";

		public const string Update = "Update";

		public const string RoleAdd = "RoleAdd";

		public const string RoleDelete = "RoleDelete";

		public const string RoleUpdate = "RoleUpdate";

		public const string RoleAssignmentAdd = "RoleAssignmentAdd";

		public const string RoleAssignmentDelete = "RoleAssignmentDelete";

		public const string MemberAdd = "MemberAdd";

		public const string MemberDelete = "MemberDelete";

		public const string ScopeAdd = "ScopeAdd";

		public const string ScopeDelete = "ScopeDelete";
	}

	public class DeploymentRoles
	{
		public const string ElementName = "Roles";

		public const string WebId = "WebId";

		public const string WebUrl = "WebUrl";
	}

	public class DeploymentRole
	{
		public const string ElementName = "Role";

		public const string XName = "RoleX";

		public const string RoleId = "RoleId";

		public const string Title = "Title";

		public const string Description = "Description";

		public const string PermMask = "PermMask";

		public const string Hidden = "Hidden";

		public const string RoleOrder = "RoleOrder";

		public const string Type = "Type";

		public const string WebId = "WebId";

		public const string WebUrl = "WebUrl";

		public const string UserId = "UserId";

		public const string UserLogin = "UserLogin";
	}

	public class DeploymentRoleAssignments
	{
		public const string ElementName = "RoleAssignments";

		public const string WebId = "WebId";

		public const string WebUrl = "WebUrl";
	}

	public class DeploymentRoleAssignment
	{
		public const string ElementName = "RoleAssignment";

		public const string XName = "RoleAssignmentX";

		public const string ScopeId = "ScopeId";

		public const string RoleDefWebId = "RoleDefWebId";

		public const string RoleDefWebUrl = "RoleDefWebUrl";

		public const string ObjectId = "ObjectId";

		public const string ObjectUrl = "ObjectUrl";

		public const string ObjectType = "ObjectType";

		public const string AnonymousPermMask = "AnonymousPermMask";

		public const string Assignment = "Assignment";

		public const string RoleId = "RoleId";

		public const string RoleName = "RoleName";

		public const string PrincipalId = "PrincipalId";

		public const string UserLogin = "UserLogin";

		public const string GroupTitle = "GroupTitle";
	}

	public class DeploymentWebMembers
	{
		public const string ElementName = "WebMembers";
	}

	public class DeploymentWebMember
	{
		public const string ElementName = "WebMember";

		public const string UserId = "UserId";
	}

	public class SPObject
	{
		public const string Id = "Id";
	}

	public class SPSite : SPObject
	{
		public const string ElementName = "Site";

		public const string UserCustomActions = "UserCustomActions";
	}

	public class SPWeb : SPObject
	{
		public const string ElementName = "Web";

		public const string Name = "Name";

		public const string AdjustHijriDays = "AdjustHijriDays";

		public const string Alerts = "Alerts";

		public const string AlternateCalendarType = "AlternateCalendarType";

		public const string AlternateCssUrl = "AlternateCssUrl";

		public const string AlternateHeader = "AlternateHeader";

		public const string AnonymousState = "AnonymousState";

		public const string Author = "Author";

		public const string CalendarType = "CalendarType";

		public const string Collation = "Collation";

		public const string Configuration = "Configuration";

		public const string Created = "Created";

		public const string SystemCatalogsIncluded = "SystemCatalogsIncluded";

		public const string CustomJSUrl = "CustomJSUrl";

		public const string CurrencyLocaleID = "CurrencyLocaleId";

		public const string CustomizedCssFiles = "CustomizedCssFiles";

		public const string Description = "Description";

		public const string EventReceivers = "EventReceivers";

		public const string FirstWeekOfYear = "FirstWeekOfYear";

		public const string FirstDayOfWeek = "FirstDayOfWeek";

		public const string HasUniqueRoleAssignments = "HasUniqueRoleAssignments";

		public const string HasUniqueRoleDefinitions = "HasUniqueRoleDefinitions";

		public const string IncludeSupportingFolders = "IncludeSupportingFolders";

		public const string IsRootWeb = "IsRootWeb";

		public const string Locale = "Locale";

		public const string Language = "Language";

		public const string MasterUrl = "MasterUrl";

		public const string CustomMasterUrl = "CustomMasterUrl";

		public const string ParentID = "ParentId";

		public const string Properties = "Properties";

		public const string RegionalSettingsLocaleId = "RegionalSettingsLocaleId";

		public const string RequestAccessEmail = "RequestAccessEmail";

		public const string Resources = "Resources";

		public const string RootFolderId = "RootFolderId";

		public const string UserSolutions = "UserSolutions";

		public const string UserCustomActions = "UserCustomActions";

		public const string TimeZoneID = "TimeZoneId";

		public const string Time24 = "Time24";

		public const string Title = "Title";

		public const string ThemedCssFolderUrl = "ThemedCssFolderUrl";

		public const string SecurityProvider = "SecurityProvider";

		public const string ServerRelativeUrl = "ServerRelativeUrl";

		public const string SiteEventReceivers = "SiteEventReceivers";

		public const string SiteLogoUrl = "SiteLogoUrl";

		public const string SiteLogoDescription = "SiteLogoDescription";

		public const string ShowWeeks = "ShowWeeks";

		public const string WebTemplate = "WebTemplate";

		public const string WelcomePageUrl = "WelcomePageUrl";

		public const string WorkDays = "WorkDays";

		public const string WorkDayStartHour = "WorkDayStartHour";

		public const string WorkDayEndHour = "WorkDayEndHour";

		public const string WebMembers = "WebMembers";

		public const string Roles = "Roles";

		public const string RoleAssignments = "RoleAssignments";

		public const string Scopes = "Scopes";

		public const string AppInstanceId = "AppInstanceId";

		public const string AppWebDomainId = "AppWebDomainId";

		public const string AllowAutomaticASPXPageIndexing = "AllowAutomaticASPXPageIndexing";

		public const string NoCrawl = "NoCrawl";

		public const string PresenceEnabled = "PresenceEnabled";

		public const string SyndicationEnabled = "SyndicationEnabled";

		public const string QuickLaunchEnabled = "QuickLaunchEnabled";

		public const string HorizontalQuickLaunch = "HorizontalQuickLaunch";

		public const string HasPendingWebTemplateExtension = "HasPendingWebTemplateExtension";

		public const string TreeViewEnabled = "TreeViewEnabled";

		public const string HideSiteContentsLink = "HideSiteContentsLink";

		public const string ParserEnabled = "ParserEnabled";

		public const string Provisioned = "Provisioned";

		public const string CacheAllSchema = "CacheAllSchema";

		public const string ASPXPageIndexMode = "ASPXPageIndexMode";

		public const string UIVersionConfigurationEnabled = "UIVersionConfigurationEnabled";

		public const string ExcludeFromOfflineClient = "ExcludeFromOfflineClient";

		public const string EnableMinimalDownload = "EnableMinimalDownload";

		public const string DisableAppViews = "DisableAppViews";

		public const string DisableFlows = "DisableFlows";

		public const string CommentsOnSitePagesDisabled = "CommentsOnSitePagesDisabled";

		public const string Features = "Features";

		public const string UseSharedNavigation = "UseSharedNavigation";

		public const string UIVersion = "UIVersion";

		public const string ClientTag = "ClientTag";

		public const string OverwriteTranslationsOnChange = "OverwriteTranslationsOnChange";

		public const string IsMultilingual = "IsMultilingual";

		public const string AlternateUICultures = "AlternateUICultures";

		public const string DesignPackageId = "DesignPackageId";
	}

	public class SPPictureLibrary
	{
		public const string ElementName = "PictureLibrary";

		public const string ThumbnailSize = "ThumbnailSize";

		public const string WebImageWidth = "WebImageWidth";

		public const string WebImageHeight = "WebImageHeight";
	}

	public class SPListItem : SPObject
	{
		public class SPFieldElement
		{
			public const string ElementName = "Field";

			public const string Name = "Name";

			public const string Value = "Value";

			public const string Value2 = "Value2";

			public const string FieldId = "FieldId";

			public const string TextField = "TextField";
		}

		public const string ElementName = "ListItem";

		public const string LinksElementName = "Links";

		public const string EventReceiversElementName = "EventReceivers";

		public const string Alerts = "Alerts";

		public const string Attachments = "Attachments";

		public const string Fields = "Fields";

		public const string SharedWithEvents = "SharedWithEvents";

		public const string DocId = "DocId";

		public const string Name = "Name";

		public const string DirName = "DirName";

		public const string ParentListId = "ParentListId";

		public const string ParentFolderId = "ParentFolderId";

		public const string ParentWebId = "ParentWebId";

		public const string ProgId = "ProgId";

		public const string SortBehavior = "SortBehavior";

		public const string FileUrl = "FileUrl";

		public const string ModerationStatus = "ModerationStatus";

		public const string ModerationComment = "ModerationComment";

		public const string DocType = "DocType";

		public const string IntId = "IntId";

		public const string ContentTypeId = "ContentTypeId";

		public const string ThreadIndex = "ThreadIndex";

		public const string ItemOrder = "Order";

		public const string UserSolutionActivated = "UserSolutionActivated";

		public const string UserLoginNanme = "UserLoginName";

		public const string GroupName = "GroupName";

		public const string ComplianceTag = "ComplianceTag";

		public const string ComplianceFlags = "ComplianceFlags";

		public const string ComplianceTagUserId = "ComplianceTagUserId";

		public const string ComplianceTagWrittenTime = "ComplianceTagWrittenTime";

		public const string ETag = "ETag";

		public const string Activities = "Activities";

		public const string Comments = "Comments";

		public const string CommentFlags = "CommentFlags";
	}

	public static class SPComment
	{
		public const string ElementName = "Comment";

		public const string Id = "Id";

		public const string Text = "Text";

		public const string ParentId = "ParentId";

		public const string UserId = "UserId";

		public const string Created = "Created";

		public const string UIVersion = "UIVersion";

		public const string ModifiedBy = "ModifiedBy";

		public const string ModifiedDate = "ModifiedDate";

		public const string Location = "Location";
	}

	public static class SPActivity
	{
		public const string ElementName = "Activity";

		public const string Value = "Value";
	}

	public class SPAlert
	{
		public const string ElementName = "Alert";

		public const string Id = "Id";

		public const string WebId = "WebId";

		public const string ListId = "ListId";

		public const string DocId = "DocId";

		public const string ParentId = "ParentId";

		public const string ListItemIntId = "ListItemIntId";

		public const string UserId = "UserId";

		public const string ListUrl = "ListUrl";

		public const string ObjectUrl = "ObjectUrl";

		public const string Title = "Title";

		public const string AlertType = "AlertType";

		public const string EventType = "EventType";

		public const string AlertTemplateName = "AlertTemplateName";

		public const string NotifyFrequency = "NotifyFrequency";

		public const string NotifyTime = "NotifyTime";

		public const string AlwaysNotify = "AlwaysNotify";

		public const string Filter = "Filter";

		public const string Properties = "Properties";

		public const string DeliveryChannel = "DeliveryChannel";

		public const string Status = "Status";
	}

	public class DeploymentSharedWithMember
	{
		public const string ElementName = "SharedWithMember";

		public const string Type = "DeploymentSharedWithMember";

		public const string SharedWithId = "SharedWithId";
	}

	public class DeploymentSharedWithMembers
	{
		public const string ElementName = "SharedWithMembers";

		public const string Type = "DeploymentSharedWithMembers";
	}

	public class DeploymentSharedWithEvent
	{
		public const string ElementName = "SharedWithEvent";

		public const string Type = "DeploymentSharedWithEvent";

		public const string SharedById = "SharedById";

		public const string SharingInitiatorId = "SharingInitiatorId";

		public const string SharedTime = "SharedTime";

		public const string SharedWithMembers = "SharedWithMembers";
	}

	public class DeploymentSharedWithEvents
	{
		public const string ElementName = "SharedWithEvents";

		public const string Type = "DeploymentSharedWithEvents";
	}

	public class DeploymentSharedWithObject
	{
		public const string ElementName = "SharedWithObject";

		public const string Type = "DeploymentSharedWithObject";

		public const string Id = "Id";

		public const string WebId = "WebId";

		public const string ListId = "ListId";

		public const string ParentId = "ParentId";

		public const string ListItemIntId = "ListItemIntId";

		public const string DocId = "DocId";

		public const string ListUrl = "ListUrl";

		public const string ObjectUrl = "ObjectUrl";

		public const string SharedWithEvents = "SharedWithEvents";
	}

	public class SPView
	{
		public const string ElementName = "View";

		public const string ID = "Name";

		public const string DefaultView = "DefaultView";

		public const string Flags = "Flags";

		public const string Type = "Type";

		public const string Hidden = "Hidden";

		public const string Threaded = "Threaded";

		public const string EditorModified = "FPModified";

		public const string ReadOnly = "ReadOnly";

		public const string Scope = "Scope";

		public const string RecurrenceRowset = "RecurrenceRowset";

		public const string ModerationType = "ModerationType";

		public const string Personal = "Personal";

		public const string Ordered = "OrderedView";

		public const string Title = "DisplayName";

		public const string ContentTypeId = "ContentTypeID";

		public const string Url = "Url";

		public const string BaseViewId = "BaseViewID";

		public const string ZoneId = "WebPartZoneID";

		public const string PartOrder = "WebPartOrder";

		public const string WebPartIdProperty = "WebPartIdProperty";

		public const string IsIncluded = "IsIncluded";

		public const string FrameState = "FrameState";

		public const string ViewFileId = "FileId";

		public const string MobileView = "MobileView";

		public const string MobileDefaultView = "MobileDefaultView";

		public const string DefaultViewForContentType = "DefaultViewForContentType";

		public const string LockWeb = "HackLockWeb";

		public const string FailIfEmpty = "FailIfEmpty";

		public const string FreeForm = "FreeForm";

		public const string FileDialog = "FileDialog";

		public const string TabularView = "TabularView";

		public const string AggregationView = "AggregateView";

		public const string IncludeRootFolder = "IncludeRootFolder";

		public const string IncludeVersions = "IncludeVersions";

		public const string SchemaXml = "SchemaXml";
	}

	public class SPPersonalization
	{
		public const string ElementName = "Personalization";

		public const string WebPartId = "WebPartId";

		public const string UserId = "UserId";

		public const string PartOrder = "WebPartOrder";

		public const string ZoneId = "WebPartZoneId";

		public const string IsIncluded = "IsIncluded";

		public const string FrameState = "FrameState";

		public const string UserProperties = "UserProperties";
	}

	public class SPWebPart
	{
		public const string ElementName = "WebPart";

		public const string Id = "Name";

		public const string UserId = "UserId";

		public const string Flags = "Flags";

		public const string Type = "Type";

		public const string Hidden = "Hidden";

		public const string Threaded = "Threaded";

		public const string EditorModified = "FPModified";

		public const string ReadOnly = "ReadOnly";

		public const string Scope = "Scope";

		public const string RecurrenceRowset = "RecurrenceRowset";

		public const string ModerationType = "ModerationType";

		public const string Personal = "Personal";

		public const string Ordered = "OrderedView";

		public const string Title = "DisplayName";

		public const string BaseViewId = "BaseViewID";

		public const string ZoneId = "WebPartZoneID";

		public const string PartOrder = "WebPartOrder";

		public const string IsIncluded = "IsIncluded";

		public const string FrameState = "FrameState";

		public const string SchemaXml = "SchemaXml";

		public const string ListId = "ListId";

		public const string ListRootFolderUrl = "ListRootFolderUrl";

		public const string Version = "Version";

		public const string Source = "Source";

		public const string AllUsersProperties = "AllUsersProperties";

		public const string PerUserProperties = "PerUserProperties";

		public const string WebPartIdProperty = "WebPartIdProperty";

		public const string WebPartTypeId = "WebPartTypeId";

		public const string Assembly = "Assembly";

		public const string Class = "Class";

		public const string SolutionId = "SolutionId";

		public const string ContentTypeId = "ContentTypeId";

		public const string Level = "Level";
	}

	public class SPForm
	{
		public const string ElementName = "Form";

		public const string ID = "Name";

		public const string Type = "Type";

		public const string Url = "Url";

		public const string JSLink = "JSLink";

		public const string WebPartIdProperty = "WebPartIdProperty";

		public const string Flags = "Flags";

		public const string FormFileId = "FileId";
	}

	public sealed class SPEventReceiverDefinition
	{
		public const string ElementName = "EventReceiver";

		public const string ID = "Id";

		public const string Name = "Name";

		public const string WebId = "WebId";

		public const string HostId = "HostId";

		public const string HostType = "HostType";

		public const string ItemId = "ItemId";

		public const string Synchronization = "Synchronization";

		public const string Type = "Type";

		public const string SequenceNumber = "SequenceNumber";

		public const string Url = "Url";

		public const string Assembly = "Assembly";

		public const string Class = "Class";

		public const string SolutionId = "SolutionId";

		public const string Data = "Data";

		public const string Filter = "Filter";

		public const string Credential = "Credential";
	}

	public sealed class SPUserResourceDefinition
	{
		public const string ElementName = "Resource";

		public const string Name = "Name";

		public const string Type = "Type";

		public const string Category = "Category";

		public const string Dirty = "Dirty";

		public const string Language = "Language";

		public const string Value = "Value";
	}

	public sealed class SPUserCustomActionDefinition
	{
		public const string ElementName = "UserCustomAction";

		public const string Id = "Id";

		public const string Version = "Version";

		public const string CustomAction = "CustomAction";
	}

	public sealed class SPUserSolutionDefinition
	{
		public const string ElementName = "UserSolution";

		public const string SolutionName = "SolutionName";

		public const string ValueForFile = "WSPFile";

		public const string SolutionId = "SolutionId";

		public const string SolutionHash = "SolutionHash";

		public const string ValueForWebPartData = "WebPartDataFile";

		public const string HasAssemblies = "HasAssemblies";

		public const string SolutionLevel = "SolutionLevel";

		public const string FeatureDefinitionScope = "FeatureDefinitionScope";

		public const string Flags = "Flags";

		public const string SolutionFilesChildElementName = "SolutionFiles";
	}

	public sealed class SPUserSolutionFileDefinition
	{
		public const string ElementName = "SolutionFile";

		public const string ContentDataMappingName = "ContentDataMappingName";

		public const string SolutionFilePath = "SolutionFilePath";

		public const string Flags = "Flags";

		public const string LastModifiedTime = "LastModifiedTime";

		public const string FeatureId = "FeatureId";
	}

	public class SPFolder
	{
		public const string ElementName = "Folder";

		public const string Id = "Id";

		public const string Name = "Name";

		public const string Url = "Url";

		public const string ParentFolderId = "ParentFolderId";

		public const string ParentWebId = "ParentWebId";

		public const string ParentWebUrl = "ParentWebUrl";

		public const string ContainingDocumentLibrary = "ContainingDocumentLibrary";

		public const string SortBehavior = "SortBehavior";

		public const string WelcomePageUrl = "WelcomePageUrl";

		public const string WelcomePageParameters = "WelcomePageParameters";

		public const string Properties = "Properties";

		public const string DocLibRowId = "ListItemIntId";

		public const string Author = "Author";

		public const string ModifiedBy = "ModifiedBy";

		public const string TimeCreated = "TimeCreated";

		public const string TimeLastModified = "TimeLastModified";

		public const string Activities = "Activities";
	}

	public sealed class SPFeature : SPObject
	{
		public const string ElementName = "Feature";

		public const string DefinitionId = "DefinitionId";

		public const string WebId = "WebId";

		public const string Properties = "Properties";

		public const string FeatureDefName = "FeatureDefinitionName";

		public const string Version = "Version";

		public const string IsUserSolutionFeature = "IsUserSolutionFeature";

		public const string FeatureDefinitionScope = "FeatureDefinitionScope";
	}

	public class SPFile : SPObject
	{
		public const string ElementName = "File";

		public const string VersionsElementName = "Versions";

		public const string WebPartsName = "WebParts";

		public const string PersonalizationsName = "Personalizations";

		public const string LinksElementName = "Links";

		public const string EventReceivers = "EventReceivers";

		public const string Properties = "Properties";

		public const string Name = "Name";

		public const string Url = "Url";

		public const string ParentWebId = "ParentWebId";

		public const string ParentWebUrl = "ParentWebUrl";

		public const string FailureMessage = "FailureMessage";

		public const string InDocumentLibrary = "InDocumentLibrary";

		public const string Author = "Author";

		public const string ModifiedBy = "ModifiedBy";

		public const string WebId = "WebId";

		public const string ListId = "ListId";

		public const string ParentId = "ParentId";

		public const string Version = "Version";

		public const string IsGhosted = "IsGhosted";

		public const string TimeCreated = "TimeCreated";

		public const string TimeLastModified = "TimeLastModified";

		public const string SetupPath = "SetupPath";

		public const string SetupPathUser = "SetupPathUser";

		public const string SetupPathVersion = "SetupPathVersion";

		public const string CheckinComment = "CheckinComment";

		public const string ValueForFile = "FileValue";

		public const string DocLibRowId = "ListItemIntId";

		public const string WebRelativeFileUrl = "WebRelativeFileUrl";

		public const string VersionEvents = "VersionEvents";

		public const string MD5Hash = "MD5Hash";

		public const string InitializationVector = "InitializationVector";

		public const string NoExecute = "NoExecute";

		public const string ComplianceTag = "ComplianceTag";

		public const string ComplianceFlags = "ComplianceFlags";

		public const string ComplianceTagUserId = "ComplianceTagUserId";

		public const string ComplianceTagWrittenTime = "ComplianceTagWrittenTime";
	}

	public static class SPFileVersionEvent
	{
		public const string ElementName = "VersionEvent";

		public const string Id = "Id";

		public const string UIVersion = "UIVersion";

		public const string Type = "Type";

		public const string Time = "Time";

		public const string UserId = "UserId";
	}

	public sealed class SPContentType
	{
		public const string ElementName = "ContentType";

		public const string Id = "ID";

		public const string Scope = "Scope";

		public const string ParentWebId = "ParentWebId";

		public const string ListId = "ListId";

		public const string Name = "Name";

		public const string Group = "Group";

		public const string Description = "Description";

		public const string Hidden = "Hidden";

		public const string NewDocumentControl = "NewDocumentControl";

		public const string RequireClientRenderingOnNew = "RequireClientRenderingOnNew";

		public const string Sealed = "Sealed";

		public const string ReadOnly = "ReadOnly";

		public const string PushDownChanges = "PushDownChanges";

		public const string Version = "Version";

		public const string NextChildByte = "NextChildByte";

		public const string DocumentTemplate = "DocumentTemplate";

		public const string Fields = "Fields";

		public const string FieldRefs = "FieldRefs";

		public const string Folder = "Folder";

		public const string Locs = "Locs";

		public const string JSLink = "JSLink";

		public const string XmlDocuments = "XmlDocuments";

		public const string ResourceFolderId = "ResourceFolderId";

		public const string EventReceivers = "EventReceivers";

		public const string FeatureId = "FeatureId";
	}

	public class DeploymentFieldTemplate
	{
		public const string ElementName = "FieldTemplate";

		public const string Id = "Id";

		public const string ParentWebId = "ParentWebId";

		public const string Scope = "Scope";

		public const string Name = "Name";

		public const string Group = "Group";

		public const string Description = "Description";

		public const string Field = "Field";

		public const string PushChangesToList = "PushChangesToList";
	}

	public class SPFieldLinkElement
	{
		public const string ElementName = "FieldLink";

		public const string Required = "Required";

		public const string Hidden = "Hidden";

		public const string Default = "Default";

		public const string Name = "Name";

		public const string Customization = "Customization";
	}

	public class SPAttachmentElement
	{
		public const string ElementName = "Attachment";

		public const string FileUrl = "FileUrl";
	}

	public class Dictionary
	{
		public const string ElementName = "Properties";

		public const string Type = "Dictionary";
	}

	public class DictionaryEntry
	{
		public const string ElementName = "Property";

		public const string Type = "DictionaryEntry";

		public const string Name = "Name";

		public const string Value = "Value";

		public const string ValueType = "Type";

		public const string Access = "Access";
	}

	public sealed class SPLink
	{
		public const string ElementName = "Link";

		public const string TargetId = "TargetId";

		public const string TargetUrl = "TargetUrl";

		public const string WebPartId = "WebPartId";

		public const string LinkNumber = "LinkNumber";

		public const string Type = "Type";

		public const string Security = "Security";

		public const string Dynamic = "Dynamic";

		public const string ServerRel = "ServerRel";

		public const string Level = "Level";

		public const string Search = "Search";

		public const string IsDirty = "IsDirty";
	}

	public class DeletedField
	{
		public const string ElementName = "DeletedField";

		public const string FieldId = "FieldId";
	}

	public class DeletedView
	{
		public const string ElementName = "DeletedView";

		public const string ViewId = "Id";
	}

	public class DeletedContentType
	{
		public const string ElementName = "DeletedContentType";

		public const string ContentTypeId = "ContentTypeId";
	}

	public class DeploymentWebStructure
	{
		public const string ElementName = "WebStructure";

		public const string WebId = "WebId";

		public const string WebUrl = "WebUrl";

		public const string Data = "Data";
	}

	public class RootObjectMap
	{
		public class RootObjectMapEntry
		{
			public const string ElementName = "RootObject";

			public const string Id = "Id";

			public const string Type = "Type";

			public const string ParentId = "ParentId";

			public const string Url = "Url";

			public const string WebUrl = "WebUrl";

			public const string IsDependency = "IsDependency";
		}

		public const string ElementName = "RootObjects";
	}

	public class UserGroupMap
	{
		public const string ElementName = "UserGroupMap";
	}

	public class LookupListMap
	{
		public class LookupList
		{
			public class LookupItems
			{
				public class LookupItem
				{
					public const string ElementName = "LookupItem";

					public const string Id = "Id";

					public const string DocId = "DocId";

					public const string Url = "Url";

					public const string Included = "Included";
				}

				public const string ElementName = "LookupItems";
			}

			public const string ElementName = "LookupList";

			public const string Id = "Id";

			public const string Url = "Url";

			public const string Included = "Included";
		}

		public const string ElementName = "LookupLists";
	}

	public class SPGenericObjectCollection
	{
		public const string ElementName = "SPObjects";
	}

	public class SPObjectType
	{
		public const string SPSite = "SPSite";

		public const string SPWeb = "SPWeb";

		public const string SPList = "SPList";

		public const string SPDocumentLibrary = "SPDocumentLibrary";

		public const string SPPictureLibrary = "SPPictureLibrary";

		public const string SPListItem = "SPListItem";

		public const string SPFolder = "SPFolder";

		public const string SPFile = "SPFile";

		public const string SPContentType = "SPContentType";

		public const string DeploymentFieldTemplate = "DeploymentFieldTemplate";

		public const string SPModule = "SPModule";

		public const string SPWebTemplate = "SPWebTemplate";

		public const string SPDocumentTemplate = "SPDocumentTemplate";

		public const string SPListTemplate = "SPListTemplate";

		public const string DeploymentWebStructure = "DeploymentWebStructure";

		public const string SPFeature = "SPFeature";

		public const string SPAlert = "SPAlert";

		public const string DeploymentSharedWithObject = "DeploymentSharedWithObject";

		public const string DeploymentSharedWithEvent = "DeploymentSharedWithEvent";

		public const string DeploymentSharedWithMember = "DeploymentSharedWithMember";

		public const string SPComment = "SPComment";

		public const string SPActivity = "SPActivity";
	}

	public class SystemData
	{
		public class SystemObjectMap
		{
			public class SystemObject
			{
				public const string ElementName = "SystemObject";

				public const string Id = "Id";

				public const string Type = "Type";

				public const string Url = "Url";
			}

			public const string ElementName = "SystemObjects";
		}

		public class RootWebOnlyLists
		{
			public class List
			{
				public const string ElementName = "List";

				public const string Id = "Id";
			}

			public const string ElementName = "RootWebOnlyLists";
		}

		public class SchemaVersion
		{
			public const string ElementName = "SchemaVersion";

			public const string Version = "Version";

			public const string Build = "Build";

			public const string DatabaseVersion = "DatabaseVersion";

			public const string SiteVersion = "SiteVersion";

			public const string ObjectsProcessed = "ObjectsProcessed";
		}

		public class ManifestFiles
		{
			public class ManifestFile
			{
				public const string ElementName = "ManifestFile";

				public const string Name = "Name";
			}

			public const string ElementName = "ManifestFiles";
		}

		public const string ElementName = "SystemData";
	}

	public class ImportRequirementsMap
	{
		public class RequirementMapEntry
		{
			public const string ElementName = "Requirement";

			public const string Type = "Type";

			public const string Id = "Id";

			public const string Name = "Name";

			public const string Data = "Data";
		}

		public const string ElementName = "Requirements";
	}

	public class ViewFormsList
	{
		public class ViewFormsEntry
		{
			public const string ElementName = "ViewForm";

			public const string Id = "Id";

			public const string Type = "Type";
		}

		public const string ElementName = "ViewFormsList";
	}

	public class SPGenericObject
	{
		public const string Type = "SPGenericObject";

		public const string ElementName = "SPObject";

		public const string ID = "Id";

		public const string ObjectType = "ObjectType";

		public const string ParentID = "ParentId";

		public const string Name = "Name";

		public const string IsDeleted = "IsDeleted";

		public const string IsSiteRename = "IsSiteRename";

		public const string ParentWebId = "ParentWebId";

		public const string Url = "Url";

		public const string ContentTypeId = "ContentTypeId";

		public const string ParentWebUrl = "ParentWebUrl";
	}

	public class DeploymentUsers
	{
		public const string ElementName = "Users";
	}

	public class DeploymentUser
	{
		public const string ElementName = "User";

		public const string XName = "UserX";

		public const string ID = "Id";

		public const string Name = "Name";

		public const string Login = "Login";

		public const string Email = "Email";

		public const string IsSiteAdmin = "IsSiteAdmin";

		public const string IsDomainGroup = "IsDomainGroup";

		public const string IsDeleted = "IsDeleted";

		public const string SystemId = "SystemId";

		public const string MobilePhone = "MobilePhone";

		public const string Flags = "Flags";
	}

	public class DeploymentGroups
	{
		public const string ElementName = "Groups";
	}

	public class DeploymentGroup
	{
		public const string ElementName = "Group";

		public const string XName = "GroupX";

		public const string ID = "Id";

		public const string Name = "Name";

		public const string Description = "Description";

		public const string Owner = "Owner";

		public const string OwnerLogin = "OwnerLogin";

		public const string OwnerIsUser = "OwnerIsUser";

		public const string Member = "Member";

		public const string UserId = "UserId";

		public const string UserLogin = "UserLogin";

		public const string OnlyAllowMembersViewMembership = "OnlyAllowMembersViewMembership";

		public const string AllowMembersEditMembership = "AllowMembersEditMembership";

		public const string AllowRequestToJoinLeave = "AllowRequestToJoinLeave";

		public const string AutoAcceptRequestToJoinLeave = "AutoAcceptRequestToJoinLeave";

		public const string RequestToJoinLeaveEmailSetting = "RequestToJoinLeaveEmailSetting";
	}

	public class SPList : SPObject
	{
		public const string ElementName = "List";

		public const string RootFolderUrl = "RootFolderUrl";

		public const string ParentWebID = "ParentWebId";

		public const string ParentWebUrl = "ParentWebUrl";

		public const string AllowDeletion = "AllowDeletion";

		public const string AllowMultiResponses = "AllowMultiResponses";

		public const string Author = "Author";

		public const string BaseTemplate = "BaseTemplate";

		public const string BaseType = "BaseType";

		public const string CalculatedFieldBehavior = "CalculatedFieldBehavior";

		public const string ContentTypesEnabled = "ContentTypesEnabled";

		public const string Created = "Created";

		public const string Modified = "Modified";

		public const string UserModified = "UserModified";

		public const string Description = "Description";

		public const string DescriptionResource = "DescriptionResource";

		public const string Direction = "Direction";

		public const string DocumentTemplateId = "DocumentTemplateId";

		public const string DraftVersionVisibility = "DraftVersionVisibility";

		public const string DefaultItemOpen = "DefaultItemOpen";

		public const string DefaultItemOpenUseListSetting = "DefaultItemOpenUseListSetting";

		public const string EmailAlias = "EmailAlias";

		public const string EnableAssignToEmail = "EnableAssignToEmail";

		public const string EnableAttachments = "EnableAttachments";

		public const string EnableContentTypes = "EnableContentTypes";

		public const string EnableMinorVersions = "EnableMinorVersions";

		public const string EnableModeration = "EnableModeration";

		public const string EnableVersioning = "EnableVersioning";

		public const string EnableDeployWithDependentList = "EnableDeployWithDependentList";

		public const string EnableFolderCreation = "EnableFolderCreation";

		public const string EnableSyndication = "EnableSyndication";

		public const string EnforceDataValidation = "EnforceDataValidation";

		public const string EventSinkAssembly = "EventSinkAssembly";

		public const string EventSinkClass = "EventSinkClass";

		public const string EventSinkData = "EventSinkData";

		public const string ExcludeFromTemplate = "ExcludeFromTemplate";

		public const string ExcludeFromOfflineClient = "ExcludeFromOfflineClient";

		public const string Flags = "Flags";

		public const string Flags2 = "Flags2";

		public const string Followable = "Followable";

		public const string ForceCheckout = "ForceCheckout";

		public const string ForceDefaultContentType = "ForceDefaultContentType";

		public const string FetchPropertyBagForListView = "FetchPropertyBagForListView";

		public const string HasUniqueRoleAssignments = "HasUniqueRoleAssignments";

		public const string Hidden = "Hidden";

		public const string ImageUrl = "ImageUrl";

		public const string IrmEnabled = "IrmEnabled";

		public const string IrmExpire = "IrmExpire";

		public const string IrmReject = "IrmReject";

		public const string MultipleDataList = "MultipleDataList";

		public const string MajorVersionLimit = "MajorVersionLimit";

		public const string MajorWithMinorVersionsLimit = "MajorWithMinorVersionsLimit";

		public const string NavigateForFormsPages = "NavigateForFormsPages";

		public const string NeedUpdateSiteClientTag = "NeedUpdateSiteClientTag";

		public const string NoCrawl = "NoCrawl";

		public const string OnQuickLaunch = "OnQuickLaunch";

		public const string QuickLaunchHeading = "QuickLaunchHeading";

		public const string Ordered = "Ordered";

		public const string ParserDisabled = "ParserDisabled";

		public const string CrawlNonDefaultViews = "CrawlNonDefaultViews";

		public const string ReadSecurity = "ReadSecurity";

		public const string RequestAccessEnabled = "RequestAccessEnabled";

		public const string RootFolderID = "RootFolderId";

		public const string FileSavePostProcessingEnabled = "FileSavePostProcessingEnabled";

		public const string Experience = "Experience";

		public const string SendToLocationName = "SendToLocationName";

		public const string SendToLocationUrl = "SendToLocationUrl";

		public const string ShowUser = "ShowUser";

		public const string Title = "Title";

		public const string TitleResource = "TitleResource";

		public const string TemplateFeatureId = "TemplateFeatureId";

		public const string DataSource = "DataSource";

		public const string ValidationFormula = "ValidationFormula";

		public const string ValidationMessage = "ValidationMessage";

		public const string Version = "Version";

		public const string WriteSecurity = "WriteSecurity";

		public const string Alerts = "Alerts";

		public const string ContentTypes = "ContentTypes";

		public const string Views = "Views";

		public const string Fields = "Fields";

		public const string Forms = "Forms";

		public const string EventReceivers = "EventReceivers";

		public const string DeletedFields = "DeletedFields";

		public const string DeletedViews = "DeletedViews";

		public const string DeletedContentTypes = "DeletedContentTypes";

		public const string Resources = "Resources";

		public const string UserCustomActions = "UserCustomActions";

		public const string FieldIndexes = "FieldIndexes";

		public const string EnablePeopleSelector = "EnablePeopleSelector";

		public const string EnableResourceSelector = "EnableResourceSelector";

		public const string NoThrottleListOperations = "NoThrottleListOperations";

		public const string PreserveEmptyValues = "PreserveEmptyValues";

		public const string StrictTypeCoercion = "StrictTypeCoercion";

		public const string DisableGridEditing = "DisableGridEditing";

		public const string BrowserFileHandling = "BrowserFileHandling";

		public const string ReadOnlyUI = "ReadOnlyUI";

		public const string RestrictUserUpdates = "RestrictUserUpdates";

		public const string IncludedInMyFilesScope = "IncludedInMyFilesScope";

		public const string EnableManagedIndexes = "EnableManagedIndexes";

		public const string ListDefaultComplianceTag = "ListDefaultComplianceTag";

		public const string ListDefaultComplianceFlags = "ListDefaultComplianceFlags";

		public const string ListDefaultComplianceTagUserId = "ListDefaultComplianceTagUserId";

		public const string ListDefaultComplianceTagWrittenTime = "ListDefaultComplianceTagWrittenTime";

		public const string ExemptFromBlockDownloadOfNonViewableFiles = "ExemptFromBlockDownloadOfNonViewableFiles";
	}

	public class SPDocumentLibrary
	{
		public const string ElementName = "DocumentLibrary";

		public const string DocumentTemplateUrl = "DocumentTemplateUrl";

		public const string IsCatalog = "IsCatalog";

		public const string EmailInsertsFolder = "EmailInsertsFolder";
	}

	public const string SPViewStyle = "ViewStyle";

	public const string Field = "Field";

	public const string Namespace = "urn:deployment-manifest-schema";

	public const string ExportSettingsNamespace = "urn:deployment-exportsettings-schema";

	public const string LookupListNamespace = "urn:deployment-lookuplistmap-schema";

	public const string RequirementsNamespace = "urn:deployment-requirements-schema";

	public const string RootObjectNamespace = "urn:deployment-rootobjectmap-schema";

	public const string SystemDataNamespace = "urn:deployment-systemdata-schema";

	public const string UserGroupNamespace = "urn:deployment-usergroupmap-schema";

	public const string ViewFormsNamespace = "urn:deployment-viewformlist-schema";

	public const string Version = "15.0.0.0";
}
