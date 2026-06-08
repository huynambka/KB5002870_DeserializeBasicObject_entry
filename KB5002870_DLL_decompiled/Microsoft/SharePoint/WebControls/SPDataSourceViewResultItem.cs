using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Web.Configuration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDataSourceViewResultItem : ICustomTypeDescriptor
{
	internal class PropertyName
	{
		private string name;

		private string nameLower;

		internal string Name => name;

		internal string NameLower => nameLower;

		internal PropertyName(string name)
		{
			this.name = name;
			nameLower = name.ToLower(CultureInfo.InvariantCulture);
		}
	}

	internal class SPListItemSystemProperties
	{
		public static readonly SPDataSourceViewPropertyDescriptor Attachments;

		public static readonly SPDataSourceViewPropertyDescriptor Audit;

		public static readonly SPDataSourceViewPropertyDescriptor CopyDestinations;

		public static readonly SPDataSourceViewPropertyDescriptor CopyFieldMask;

		public static readonly SPDataSourceViewPropertyDescriptor CopySource;

		public static readonly SPDataSourceViewPropertyDescriptor EffectiveBasePermissions;

		public static readonly SPDataSourceViewPropertyDescriptor Fields;

		public static readonly SPDataSourceViewPropertyDescriptor File;

		public static readonly SPDataSourceViewPropertyDescriptor FileSystemObjectType;

		public static readonly SPDataSourceViewPropertyDescriptor FirstUniqueAncestor;

		public static readonly SPDataSourceViewPropertyDescriptor Folder;

		public static readonly SPDataSourceViewPropertyDescriptor HasUniqueRoleAssignments;

		public static readonly SPDataSourceViewPropertyDescriptor ID;

		public static readonly SPDataSourceViewPropertyDescriptor Index;

		public static readonly SPDataSourceViewPropertyDescriptor IsNew;

		public static readonly SPDataSourceViewPropertyDescriptor ListItems;

		public static readonly SPDataSourceViewPropertyDescriptor ModerationInformation;

		public static readonly SPDataSourceViewPropertyDescriptor Name;

		public static readonly SPDataSourceViewPropertyDescriptor ParentList;

		public static readonly SPDataSourceViewPropertyDescriptor Properties;

		public static readonly SPDataSourceViewPropertyDescriptor RecurrenceID;

		public static readonly SPDataSourceViewPropertyDescriptor ReusableAcl;

		public static readonly SPDataSourceViewPropertyDescriptor RoleAssignments;

		public static readonly SPDataSourceViewPropertyDescriptor Title;

		public static readonly SPDataSourceViewPropertyDescriptor ToDoTasks;

		public static readonly SPDataSourceViewPropertyDescriptor UniqueId;

		public static readonly SPDataSourceViewPropertyDescriptor Url;

		public static readonly SPDataSourceViewPropertyDescriptor Versions;

		public static readonly SPDataSourceViewPropertyDescriptor Web;

		public static readonly SPDataSourceViewPropertyDescriptor Workflows;

		public static readonly SPDataSourceViewPropertyDescriptor Xml;

		public static readonly SPDataSourceViewPropertyDescriptor HasAttachments;

		public static readonly SPDataSourceViewPropertyDescriptor HasFile;

		public static Dictionary<string, SPDataSourceViewPropertyDescriptor> DescriptorDictionary;

		static SPListItemSystemProperties()
		{
			Attachments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Attachments", typeof(SPAttachmentCollection));
			Audit = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Audit", typeof(SPAudit));
			CopyDestinations = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CopyDestinations", typeof(SPCopyDestinationCollection));
			CopyFieldMask = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CopyFieldMask", typeof(SPCopyFieldMask));
			CopySource = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CopySource", typeof(string));
			EffectiveBasePermissions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EffectiveBasePermissions", typeof(SPBasePermissions));
			Fields = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Fields", typeof(SPFieldCollection));
			File = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "File", typeof(SPFile));
			FileSystemObjectType = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "FileSystemObjectType", typeof(SPFileSystemObjectType));
			FirstUniqueAncestor = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "FirstUniqueAncestor", typeof(ISecurableObject));
			Folder = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Folder", typeof(SPFolder));
			HasUniqueRoleAssignments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasUniqueRoleAssignments", typeof(bool));
			ID = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ID", typeof(int));
			Index = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Index", typeof(int));
			IsNew = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "IsNew", typeof(bool));
			ListItems = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ListItems", typeof(SPListItemCollection));
			ModerationInformation = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ModerationInformation", typeof(SPModerationInformation));
			Name = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Name", typeof(string));
			ParentList = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ParentList", typeof(SPList));
			Properties = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Properties", typeof(Hashtable));
			RecurrenceID = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RecurrenceID", typeof(string));
			ReusableAcl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ReusableAcl", typeof(SPReusableAcl));
			RoleAssignments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RoleAssignments", typeof(SPRoleAssignmentCollection));
			Title = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Title", typeof(string));
			ToDoTasks = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ToDoTasks", typeof(SPWorkflowTaskCollection));
			UniqueId = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "UniqueId", typeof(Guid));
			Url = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Url", typeof(string));
			Versions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Versions", typeof(SPListItemVersionCollection));
			Web = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Web", typeof(SPWeb));
			Workflows = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Workflows", typeof(SPWorkflowCollection));
			Xml = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Xml", typeof(string));
			HasAttachments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasAttachments", typeof(bool));
			HasFile = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasFile", typeof(bool));
			DescriptorDictionary = null;
			DescriptorDictionary = CreateDescriptorDictionary(typeof(SPListItemSystemProperties).GetFields());
		}
	}

	internal class SPWebSystemProperties
	{
		public static readonly SPDataSourceViewPropertyDescriptor Alerts;

		public static readonly SPDataSourceViewPropertyDescriptor AllowAnonymousAccess;

		public static readonly SPDataSourceViewPropertyDescriptor AllowGlobalCatalog;

		public static readonly SPDataSourceViewPropertyDescriptor AllowP2P;

		public static readonly SPDataSourceViewPropertyDescriptor AllProperties;

		public static readonly SPDataSourceViewPropertyDescriptor AllUsers;

		public static readonly SPDataSourceViewPropertyDescriptor AlternateCssUrl;

		public static readonly SPDataSourceViewPropertyDescriptor AlternateHeader;

		public static readonly SPDataSourceViewPropertyDescriptor AnonymousPermMask64;

		public static readonly SPDataSourceViewPropertyDescriptor AnonymousState;

		public static readonly SPDataSourceViewPropertyDescriptor Audit;

		public static readonly SPDataSourceViewPropertyDescriptor AuthenticationMode;

		public static readonly SPDataSourceViewPropertyDescriptor Author;

		public static readonly SPDataSourceViewPropertyDescriptor AvailableContentTypes;

		public static readonly SPDataSourceViewPropertyDescriptor AvailableFields;

		public static readonly SPDataSourceViewPropertyDescriptor Configuration;

		public static readonly SPDataSourceViewPropertyDescriptor ContentTypes;

		public static readonly SPDataSourceViewPropertyDescriptor Context;

		public static readonly SPDataSourceViewPropertyDescriptor Created;

		public static readonly SPDataSourceViewPropertyDescriptor CurrencyLocaleID;

		public static readonly SPDataSourceViewPropertyDescriptor CurrentChangeToken;

		public static readonly SPDataSourceViewPropertyDescriptor CurrentUser;

		public static readonly SPDataSourceViewPropertyDescriptor CustomizationMode;

		public static readonly SPDataSourceViewPropertyDescriptor CustomJSUrl;

		public static readonly SPDataSourceViewPropertyDescriptor DataRetrievalServicesSettings;

		public static readonly SPDataSourceViewPropertyDescriptor DefaultUrl;

		public static readonly SPDataSourceViewPropertyDescriptor Description;

		public static readonly SPDataSourceViewPropertyDescriptor DocTemplates;

		public static readonly SPDataSourceViewPropertyDescriptor EffectiveBasePermissions;

		public static readonly SPDataSourceViewPropertyDescriptor EffectivePresenceEnabled;

		public static readonly SPDataSourceViewPropertyDescriptor EventHandlersEnabled;

		public static readonly SPDataSourceViewPropertyDescriptor EventReceivers;

		public static readonly SPDataSourceViewPropertyDescriptor ExecuteUrl;

		public static readonly SPDataSourceViewPropertyDescriptor Exists;

		public static readonly SPDataSourceViewPropertyDescriptor ExternalSecurityProviderSetting;

		public static readonly SPDataSourceViewPropertyDescriptor Features;

		public static readonly SPDataSourceViewPropertyDescriptor Fields;

		public static readonly SPDataSourceViewPropertyDescriptor FieldTypeDefinitionCollection;

		public static readonly SPDataSourceViewPropertyDescriptor Files;

		public static readonly SPDataSourceViewPropertyDescriptor FirstUniqueAncestor;

		public static readonly SPDataSourceViewPropertyDescriptor FirstUniqueAncestorWeb;

		public static readonly SPDataSourceViewPropertyDescriptor FirstUniqueRoleDefinitionWeb;

		public static readonly SPDataSourceViewPropertyDescriptor Folders;

		public static readonly SPDataSourceViewPropertyDescriptor Groups;

		public static readonly SPDataSourceViewPropertyDescriptor HasExternalSecurityProvider;

		public static readonly SPDataSourceViewPropertyDescriptor HasUniquePerm;

		public static readonly SPDataSourceViewPropertyDescriptor HasUniqueRoleAssignments;

		public static readonly SPDataSourceViewPropertyDescriptor HasUniqueRoleDefinitions;

		public static readonly SPDataSourceViewPropertyDescriptor ID;

		public static readonly SPDataSourceViewPropertyDescriptor IgnoreCheckOutLock;

		public static readonly SPDataSourceViewPropertyDescriptor IncludeSupportingFolders;

		public static readonly SPDataSourceViewPropertyDescriptor IsADAccountCreationMode;

		public static readonly SPDataSourceViewPropertyDescriptor IsADEmailEnabled;

		public static readonly SPDataSourceViewPropertyDescriptor IsParsingWebPartPage;

		public static readonly SPDataSourceViewPropertyDescriptor IsRootWeb;

		public static readonly SPDataSourceViewPropertyDescriptor Language;

		public static readonly SPDataSourceViewPropertyDescriptor LastItemModifiedDate;

		public static readonly SPDataSourceViewPropertyDescriptor Lists;

		public static readonly SPDataSourceViewPropertyDescriptor ListTemplates;

		public static readonly SPDataSourceViewPropertyDescriptor Locale;

		public static readonly SPDataSourceViewPropertyDescriptor MasterUrl;

		public static readonly SPDataSourceViewPropertyDescriptor CustomMasterUrl;

		public static readonly SPDataSourceViewPropertyDescriptor MeetingCount;

		public static readonly SPDataSourceViewPropertyDescriptor MeetingInformation;

		public static readonly SPDataSourceViewPropertyDescriptor Modules;

		public static readonly SPDataSourceViewPropertyDescriptor Name;

		public static readonly SPDataSourceViewPropertyDescriptor ParentWeb;

		public static readonly SPDataSourceViewPropertyDescriptor ParentWebId;

		public static readonly SPDataSourceViewPropertyDescriptor Permissions;

		public static readonly SPDataSourceViewPropertyDescriptor PersonalizationMode;

		public static readonly SPDataSourceViewPropertyDescriptor PortalMember;

		public static readonly SPDataSourceViewPropertyDescriptor PortalName;

		public static readonly SPDataSourceViewPropertyDescriptor PortalSubscriptionUrl;

		public static readonly SPDataSourceViewPropertyDescriptor PortalUrl;

		public static readonly SPDataSourceViewPropertyDescriptor PresenceEnabled;

		public static readonly SPDataSourceViewPropertyDescriptor Properties;

		public static readonly SPDataSourceViewPropertyDescriptor RecycleBin;

		public static readonly SPDataSourceViewPropertyDescriptor RegionalSettings;

		public static readonly SPDataSourceViewPropertyDescriptor ReusableAcl;

		public static readonly SPDataSourceViewPropertyDescriptor RoleAssignments;

		public static readonly SPDataSourceViewPropertyDescriptor RoleDefinitions;

		public static readonly SPDataSourceViewPropertyDescriptor Roles;

		public static readonly SPDataSourceViewPropertyDescriptor RootFolder;

		public static readonly SPDataSourceViewPropertyDescriptor SafeControls;

		public static readonly SPDataSourceViewPropertyDescriptor ServerNow;

		public static readonly SPDataSourceViewPropertyDescriptor ServerRelativeUrl;

		public static readonly SPDataSourceViewPropertyDescriptor Site;

		public static readonly SPDataSourceViewPropertyDescriptor SiteGroups;

		public static readonly SPDataSourceViewPropertyDescriptor SiteUserInfoList;

		public static readonly SPDataSourceViewPropertyDescriptor SiteUsers;

		public static readonly SPDataSourceViewPropertyDescriptor SyndicationEnabled;

		public static readonly SPDataSourceViewPropertyDescriptor Theme;

		public static readonly SPDataSourceViewPropertyDescriptor ThemeCssUrl;

		public static readonly SPDataSourceViewPropertyDescriptor Title;

		public static readonly SPDataSourceViewPropertyDescriptor TypeCache;

		public static readonly SPDataSourceViewPropertyDescriptor Url;

		public static readonly SPDataSourceViewPropertyDescriptor UserInfoListId;

		public static readonly SPDataSourceViewPropertyDescriptor UserIsSiteAdmin;

		public static readonly SPDataSourceViewPropertyDescriptor UserIsWebAdmin;

		public static readonly SPDataSourceViewPropertyDescriptor Users;

		public static readonly SPDataSourceViewPropertyDescriptor ViewMode;

		public static readonly SPDataSourceViewPropertyDescriptor ViewStyles;

		public static readonly SPDataSourceViewPropertyDescriptor Webs;

		public static readonly SPDataSourceViewPropertyDescriptor WebTemplate;

		public static readonly SPDataSourceViewPropertyDescriptor WebTemplateId;

		public static Dictionary<string, SPDataSourceViewPropertyDescriptor> DescriptorDictionary;

		static SPWebSystemProperties()
		{
			Alerts = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Alerts", typeof(SPAlertCollection));
			AllowAnonymousAccess = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllowAnonymousAccess", typeof(bool));
			AllowGlobalCatalog = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllowGlobalCatalog", typeof(bool));
			AllowP2P = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllowP2P", typeof(bool));
			AllProperties = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllProperties", typeof(Hashtable));
			AllUsers = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllUsers", typeof(SPUserCollection));
			AlternateCssUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AlternateCssUrl", typeof(string));
			AlternateHeader = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AlternateHeader", typeof(string));
			AnonymousPermMask64 = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AnonymousPermMask64", typeof(SPBasePermissions));
			AnonymousState = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AnonymousState", typeof(SPWeb.WebAnonymousState));
			Audit = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Audit", typeof(SPAudit));
			AuthenticationMode = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AuthenticationMode", typeof(AuthenticationMode));
			Author = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Author", typeof(SPUser));
			AvailableContentTypes = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AvailableContentTypes", typeof(SPContentTypeCollection));
			AvailableFields = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AvailableFields", typeof(SPFieldCollection));
			Configuration = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Configuration", typeof(short));
			ContentTypes = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ContentTypes", typeof(SPContentTypeCollection));
			Context = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Context", typeof(SPContext));
			Created = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Created", typeof(DateTime));
			CurrencyLocaleID = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CurrencyLocaleID", typeof(int));
			CurrentChangeToken = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CurrentChangeToken", typeof(SPChangeToken));
			CurrentUser = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CurrentUser", typeof(SPUser));
			CustomizationMode = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CustomizationMode", typeof(bool));
			CustomJSUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CustomJSUrl", typeof(string));
			DataRetrievalServicesSettings = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "DataRetrievalServicesSettings", typeof(SPDataRetrievalServicesSettings));
			DefaultUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "DefaultUrl", typeof(string));
			Description = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Description", typeof(string));
			DocTemplates = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "DocTemplates", typeof(SPDocTemplateCollection));
			EffectiveBasePermissions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EffectiveBasePermissions", typeof(SPBasePermissions));
			EffectivePresenceEnabled = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EffectivePresenceEnabled", typeof(bool));
			EventHandlersEnabled = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EventHandlersEnabled", typeof(bool));
			EventReceivers = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EventReceivers", typeof(SPEventReceiverDefinitionCollection));
			ExecuteUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ExecuteUrl", typeof(string));
			Exists = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Exists", typeof(bool));
			ExternalSecurityProviderSetting = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ExternalSecurityProviderSetting", typeof(string));
			Features = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Features", typeof(SPFeatureCollection));
			Fields = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Fields", typeof(SPFieldCollection));
			FieldTypeDefinitionCollection = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "FieldTypeDefinitionCollection", typeof(SPFieldTypeDefinitionCollection));
			Files = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Files", typeof(SPFileCollection));
			FirstUniqueAncestor = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "FirstUniqueAncestor", typeof(ISecurableObject));
			FirstUniqueAncestorWeb = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "FirstUniqueAncestorWeb", typeof(SPWeb));
			FirstUniqueRoleDefinitionWeb = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "FirstUniqueRoleDefinitionWeb", typeof(SPWeb));
			Folders = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Folders", typeof(SPFolderCollection));
			Groups = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Groups", typeof(SPGroupCollection));
			HasExternalSecurityProvider = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasExternalSecurityProvider", typeof(bool));
			HasUniquePerm = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasUniquePerm", typeof(bool));
			HasUniqueRoleAssignments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasUniqueRoleAssignments", typeof(bool));
			HasUniqueRoleDefinitions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasUniqueRoleDefinitions", typeof(bool));
			ID = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ID", typeof(Guid));
			IgnoreCheckOutLock = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "IgnoreCheckOutLock", typeof(bool));
			IncludeSupportingFolders = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "IncludeSupportingFolders", typeof(bool));
			IsADAccountCreationMode = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "IsADAccountCreationMode", typeof(bool));
			IsADEmailEnabled = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "IsADEmailEnabled", typeof(bool));
			IsParsingWebPartPage = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "IsParsingWebPartPage", typeof(bool));
			IsRootWeb = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "IsRootWeb", typeof(bool));
			Language = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Language", typeof(uint));
			LastItemModifiedDate = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "LastItemModifiedDate", typeof(DateTime));
			Lists = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Lists", typeof(SPListCollection));
			ListTemplates = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ListTemplates", typeof(SPListTemplateCollection));
			Locale = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Locale", typeof(CultureInfo));
			MasterUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "MasterUrl", typeof(string));
			CustomMasterUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CustomMasterUrl", typeof(string));
			MeetingCount = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "MeetingCount", typeof(short));
			MeetingInformation = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "MeetingInformation", typeof(SPMeeting));
			Modules = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Modules", typeof(SPModuleCollection));
			Name = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Name", typeof(string));
			ParentWeb = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ParentWeb", typeof(SPWeb));
			ParentWebId = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ParentWebId", typeof(Guid));
			Permissions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Permissions", typeof(SPPermissionCollection));
			PersonalizationMode = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "PersonalizationMode", typeof(bool));
			PortalMember = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "PortalMember", typeof(bool));
			PortalName = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "PortalName", typeof(string));
			PortalSubscriptionUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "PortalSubscriptionUrl", typeof(string));
			PortalUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "PortalUrl", typeof(string));
			PresenceEnabled = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "PresenceEnabled", typeof(bool));
			Properties = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Properties", typeof(SPPropertyBag));
			RecycleBin = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RecycleBin", typeof(SPRecycleBinItemCollection));
			RegionalSettings = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RegionalSettings", typeof(SPRegionalSettings));
			ReusableAcl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ReusableAcl", typeof(SPReusableAcl));
			RoleAssignments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RoleAssignments", typeof(SPRoleAssignmentCollection));
			RoleDefinitions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RoleDefinitions", typeof(SPRoleDefinitionCollection));
			Roles = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Roles", typeof(SPRoleCollection));
			RootFolder = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RootFolder", typeof(SPFolder));
			SafeControls = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SafeControls", typeof(SafeControls));
			ServerNow = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ServerNow", typeof(DateTime));
			ServerRelativeUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ServerRelativeUrl", typeof(string));
			Site = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Site", typeof(SPSite));
			SiteGroups = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SiteGroups", typeof(SPGroupCollection));
			SiteUserInfoList = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SiteUserInfoList", typeof(SPList));
			SiteUsers = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SiteUsers", typeof(SPUserCollection));
			SyndicationEnabled = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SyndicationEnabled", typeof(bool));
			Theme = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Theme", typeof(string));
			ThemeCssUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ThemeCssUrl", typeof(string));
			Title = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Title", typeof(string));
			TypeCache = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "TypeCache", typeof(TypeCache));
			Url = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Url", typeof(string));
			UserInfoListId = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "UserInfoListId", typeof(Guid));
			UserIsSiteAdmin = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "UserIsSiteAdmin", typeof(bool));
			UserIsWebAdmin = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "UserIsWebAdmin", typeof(bool));
			Users = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Users", typeof(SPUserCollection));
			ViewMode = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ViewMode", typeof(bool));
			ViewStyles = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ViewStyles", typeof(SPViewStyleCollection));
			Webs = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Webs", typeof(SPWebCollection));
			WebTemplate = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "WebTemplate", typeof(string));
			WebTemplateId = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "WebTemplateId", typeof(int));
			DescriptorDictionary = null;
			DescriptorDictionary = CreateDescriptorDictionary(typeof(SPWebSystemProperties).GetFields());
		}
	}

	internal class SPListSystemProperties
	{
		public static readonly SPDataSourceViewPropertyDescriptor AlertTemplate;

		public static readonly SPDataSourceViewPropertyDescriptor AllowContentTypes;

		public static readonly SPDataSourceViewPropertyDescriptor AllowDeletion;

		public static readonly SPDataSourceViewPropertyDescriptor AllowMultiResponses;

		public static readonly SPDataSourceViewPropertyDescriptor AnonymousPermMask;

		public static readonly SPDataSourceViewPropertyDescriptor AnonymousPermMask64;

		public static readonly SPDataSourceViewPropertyDescriptor Audit;

		public static readonly SPDataSourceViewPropertyDescriptor Author;

		public static readonly SPDataSourceViewPropertyDescriptor BaseTemplate;

		public static readonly SPDataSourceViewPropertyDescriptor BaseType;

		public static readonly SPDataSourceViewPropertyDescriptor CanReceiveEmail;

		public static readonly SPDataSourceViewPropertyDescriptor ContentTypes;

		public static readonly SPDataSourceViewPropertyDescriptor ContentTypesEnabled;

		public static readonly SPDataSourceViewPropertyDescriptor Created;

		public static readonly SPDataSourceViewPropertyDescriptor CurrentChangeToken;

		public static readonly SPDataSourceViewPropertyDescriptor DefaultView;

		public static readonly SPDataSourceViewPropertyDescriptor DefaultViewUrl;

		public static readonly SPDataSourceViewPropertyDescriptor Description;

		public static readonly SPDataSourceViewPropertyDescriptor Direction;

		public static readonly SPDataSourceViewPropertyDescriptor DraftVersionVisibility;

		public static readonly SPDataSourceViewPropertyDescriptor EffectiveBasePermissions;

		public static readonly SPDataSourceViewPropertyDescriptor EmailAlias;

		public static readonly SPDataSourceViewPropertyDescriptor EnableAssignToEmail;

		public static readonly SPDataSourceViewPropertyDescriptor EnableAttachments;

		public static readonly SPDataSourceViewPropertyDescriptor EnableMinorVersions;

		public static readonly SPDataSourceViewPropertyDescriptor EnableModeration;

		public static readonly SPDataSourceViewPropertyDescriptor EnableSyndication;

		public static readonly SPDataSourceViewPropertyDescriptor EnableVersioning;

		public static readonly SPDataSourceViewPropertyDescriptor EventReceivers;

		public static readonly SPDataSourceViewPropertyDescriptor EventSinkAssembly;

		public static readonly SPDataSourceViewPropertyDescriptor EventSinkClass;

		public static readonly SPDataSourceViewPropertyDescriptor EventSinkData;

		public static readonly SPDataSourceViewPropertyDescriptor ExcludeFromTemplate;

		public static readonly SPDataSourceViewPropertyDescriptor Fields;

		public static readonly SPDataSourceViewPropertyDescriptor FirstUniqueAncestor;

		public static readonly SPDataSourceViewPropertyDescriptor Flags;

		public static readonly SPDataSourceViewPropertyDescriptor ForceCheckout;

		public static readonly SPDataSourceViewPropertyDescriptor Forms;

		public static readonly SPDataSourceViewPropertyDescriptor HasExternalEmailHandler;

		public static readonly SPDataSourceViewPropertyDescriptor HasUniqueRoleAssignments;

		public static readonly SPDataSourceViewPropertyDescriptor Hidden;

		public static readonly SPDataSourceViewPropertyDescriptor ID;

		public static readonly SPDataSourceViewPropertyDescriptor ImageUrl;

		public static readonly SPDataSourceViewPropertyDescriptor InternalName;

		public static readonly SPDataSourceViewPropertyDescriptor ItemCount;

		public static readonly SPDataSourceViewPropertyDescriptor Items;

		public static readonly SPDataSourceViewPropertyDescriptor LastItemDeletedDate;

		public static readonly SPDataSourceViewPropertyDescriptor LastItemModifiedDate;

		public static readonly SPDataSourceViewPropertyDescriptor Lists;

		public static readonly SPDataSourceViewPropertyDescriptor MultipleDataList;

		public static readonly SPDataSourceViewPropertyDescriptor OnQuickLaunch;

		public static readonly SPDataSourceViewPropertyDescriptor Ordered;

		public static readonly SPDataSourceViewPropertyDescriptor ParentWeb;

		public static readonly SPDataSourceViewPropertyDescriptor ParentWebUrl;

		public static readonly SPDataSourceViewPropertyDescriptor Permissions;

		public static readonly SPDataSourceViewPropertyDescriptor Properties;

		public static readonly SPDataSourceViewPropertyDescriptor PropertiesXml;

		public static readonly SPDataSourceViewPropertyDescriptor ReadSecurity;

		public static readonly SPDataSourceViewPropertyDescriptor ReusableAcl;

		public static readonly SPDataSourceViewPropertyDescriptor RoleAssignments;

		public static readonly SPDataSourceViewPropertyDescriptor RootFolder;

		public static readonly SPDataSourceViewPropertyDescriptor RootFolderUrl;

		public static readonly SPDataSourceViewPropertyDescriptor SchemaXml;

		public static readonly SPDataSourceViewPropertyDescriptor SendToLocationName;

		public static readonly SPDataSourceViewPropertyDescriptor SendToLocationUrl;

		public static readonly SPDataSourceViewPropertyDescriptor ShowUser;

		public static readonly SPDataSourceViewPropertyDescriptor Title;

		public static readonly SPDataSourceViewPropertyDescriptor Version;

		public static readonly SPDataSourceViewPropertyDescriptor Views;

		public static readonly SPDataSourceViewPropertyDescriptor WorkflowAssociations;

		public static readonly SPDataSourceViewPropertyDescriptor WriteSecurity;

		public static Dictionary<string, SPDataSourceViewPropertyDescriptor> DescriptorDictionary;

		static SPListSystemProperties()
		{
			AlertTemplate = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AlertTemplate", typeof(SPAlertTemplate));
			AllowContentTypes = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllowContentTypes", typeof(bool));
			AllowDeletion = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllowDeletion", typeof(bool));
			AllowMultiResponses = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AllowMultiResponses", typeof(bool));
			AnonymousPermMask = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AnonymousPermMask", typeof(SPRights));
			AnonymousPermMask64 = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "AnonymousPermMask64", typeof(SPBasePermissions));
			Audit = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Audit", typeof(SPAudit));
			Author = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Author", typeof(SPUser));
			BaseTemplate = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "BaseTemplate", typeof(SPListTemplateType));
			BaseType = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "BaseType", typeof(SPBaseType));
			CanReceiveEmail = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CanReceiveEmail", typeof(bool));
			ContentTypes = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ContentTypes", typeof(SPContentTypeCollection));
			ContentTypesEnabled = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ContentTypesEnabled", typeof(bool));
			Created = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Created", typeof(DateTime));
			CurrentChangeToken = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "CurrentChangeToken", typeof(SPChangeToken));
			DefaultView = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "DefaultView", typeof(SPView));
			DefaultViewUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "DefaultViewUrl", typeof(string));
			Description = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Description", typeof(string));
			Direction = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Direction", typeof(string));
			DraftVersionVisibility = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "DraftVersionVisibility", typeof(DraftVisibilityType));
			EffectiveBasePermissions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EffectiveBasePermissions", typeof(SPBasePermissions));
			EmailAlias = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EmailAlias", typeof(string));
			EnableAssignToEmail = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EnableAssignToEmail", typeof(bool));
			EnableAttachments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EnableAttachments", typeof(bool));
			EnableMinorVersions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EnableMinorVersions", typeof(bool));
			EnableModeration = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EnableModeration", typeof(bool));
			EnableSyndication = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EnableSyndication", typeof(bool));
			EnableVersioning = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EnableVersioning", typeof(bool));
			EventReceivers = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EventReceivers", typeof(SPEventReceiverDefinitionCollection));
			EventSinkAssembly = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EventSinkAssembly", typeof(string));
			EventSinkClass = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EventSinkClass", typeof(string));
			EventSinkData = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "EventSinkData", typeof(string));
			ExcludeFromTemplate = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ExcludeFromTemplate", typeof(bool));
			Fields = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Fields", typeof(SPFieldCollection));
			FirstUniqueAncestor = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "FirstUniqueAncestor", typeof(ISecurableObject));
			Flags = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Flags", typeof(uint));
			ForceCheckout = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ForceCheckout", typeof(bool));
			Forms = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Forms", typeof(SPFormCollection));
			HasExternalEmailHandler = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasExternalEmailHandler", typeof(bool));
			HasUniqueRoleAssignments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "HasUniqueRoleAssignments", typeof(bool));
			Hidden = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Hidden", typeof(bool));
			ID = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ID", typeof(Guid));
			ImageUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ImageUrl", typeof(string));
			InternalName = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "InternalName", typeof(string));
			ItemCount = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ItemCount", typeof(int));
			Items = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Items", typeof(SPListItemCollection));
			LastItemDeletedDate = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "LastItemDeletedDate", typeof(DateTime));
			LastItemModifiedDate = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "LastItemModifiedDate", typeof(DateTime));
			Lists = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Lists", typeof(SPListCollection));
			MultipleDataList = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "MultipleDataList", typeof(bool));
			OnQuickLaunch = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "OnQuickLaunch", typeof(bool));
			Ordered = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Ordered", typeof(bool));
			ParentWeb = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ParentWeb", typeof(SPWeb));
			ParentWebUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ParentWebUrl", typeof(string));
			Permissions = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Permissions", typeof(SPPermissionCollection));
			Properties = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Properties", typeof(Hashtable));
			PropertiesXml = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "PropertiesXml", typeof(string));
			ReadSecurity = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ReadSecurity", typeof(int));
			ReusableAcl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ReusableAcl", typeof(SPReusableAcl));
			RoleAssignments = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RoleAssignments", typeof(SPRoleAssignmentCollection));
			RootFolder = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RootFolder", typeof(SPFolder));
			RootFolderUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "RootFolderUrl", typeof(string));
			SchemaXml = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SchemaXml", typeof(string));
			SendToLocationName = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SendToLocationName", typeof(string));
			SendToLocationUrl = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "SendToLocationUrl", typeof(string));
			ShowUser = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "ShowUser", typeof(bool));
			Title = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Title", typeof(string));
			Version = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Version", typeof(int));
			Views = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "Views", typeof(SPViewCollection));
			WorkflowAssociations = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "WorkflowAssociations", typeof(SPWorkflowAssociationCollection));
			WriteSecurity = new SPDataSourceViewPropertyDescriptor(SPDataSource.SystemPropertyPrefix + "WriteSecurity", typeof(int));
			DescriptorDictionary = null;
			DescriptorDictionary = CreateDescriptorDictionary(typeof(SPListSystemProperties).GetFields());
		}
	}

	private SPDataSourceView dataSourceView;

	private object resultItem;

	private bool useInternalName;

	private bool includeHidden;

	private string[] fieldList;

	public SPDataSourceView DataSourceView => dataSourceView;

	public object ResultItem => resultItem;

	public bool UseInternalName => useInternalName;

	public bool IncludeHidden => includeHidden;

	public SPDataSourceViewResultItem(SPDataSourceView dataSourceView, object resultItem, string[] fieldList, bool useInternalName, bool includeHidden)
	{
		this.dataSourceView = dataSourceView;
		this.resultItem = resultItem;
		this.useInternalName = useInternalName;
		this.includeHidden = includeHidden;
		this.fieldList = fieldList;
	}

	internal static Dictionary<string, SPDataSourceViewPropertyDescriptor> CreateDescriptorDictionary(FieldInfo[] fields)
	{
		Dictionary<string, SPDataSourceViewPropertyDescriptor> dictionary = new Dictionary<string, SPDataSourceViewPropertyDescriptor>();
		foreach (FieldInfo fieldInfo in fields)
		{
			Type fieldType = fieldInfo.FieldType;
			Type typeFromHandle = typeof(SPDataSourceViewPropertyDescriptor);
			if (fieldType == typeFromHandle)
			{
				SPDataSourceViewPropertyDescriptor sPDataSourceViewPropertyDescriptor = (SPDataSourceViewPropertyDescriptor)fieldInfo.GetValue(null);
				dictionary.Add(sPDataSourceViewPropertyDescriptor.ColumnNameLower, sPDataSourceViewPropertyDescriptor);
			}
		}
		return dictionary;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	System.ComponentModel.AttributeCollection ICustomTypeDescriptor.GetAttributes()
	{
		return TypeDescriptor.GetAttributes(this, noCustomTypeDesc: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string ICustomTypeDescriptor.GetClassName()
	{
		return TypeDescriptor.GetClassName(this, noCustomTypeDesc: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string ICustomTypeDescriptor.GetComponentName()
	{
		return TypeDescriptor.GetComponentName(this, noCustomTypeDesc: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	TypeConverter ICustomTypeDescriptor.GetConverter()
	{
		return TypeDescriptor.GetConverter(this, noCustomTypeDesc: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
	{
		return TypeDescriptor.GetDefaultEvent(this, noCustomTypeDesc: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
	{
		return TypeDescriptor.GetDefaultProperty(this, noCustomTypeDesc: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
	{
		return TypeDescriptor.GetEditor(this, editorBaseType, noCustomTypeDesc: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
	{
		return TypeDescriptor.GetEvents(this, noCustomTypeDesc: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
	{
		return TypeDescriptor.GetEvents(this, attributes, noCustomTypeDesc: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor descriptor)
	{
		return this;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
	{
		if (DataSourceView.PropertyDescriptorCache != null)
		{
			return DataSourceView.PropertyDescriptorCache;
		}
		PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
		if (ResultItem is SPListItem)
		{
			SPListItem sPListItem = ResultItem as SPListItem;
			if (fieldList == null)
			{
				foreach (SPField field in sPListItem.Fields)
				{
					if (includeHidden || !SPDataSourceView.IsFieldExcluded(field))
					{
						string valueForUICulture = field.TitleResource.GetValueForUICulture(sPListItem.Web.UICulture);
						string columnName = (UseInternalName ? field.InternalName : valueForUICulture);
						SPDataSourceViewPropertyDescriptor value = new SPDataSourceViewPropertyDescriptor(columnName, GetListItemFieldType(sPListItem.Fields, sPListItem, valueForUICulture));
						propertyDescriptorCollection.Add(value);
					}
				}
			}
			else
			{
				for (int i = 0; i < fieldList.Length; i++)
				{
					if (fieldList[i] != null)
					{
						string text = fieldList[i];
						SPDataSourceViewPropertyDescriptor value2 = new SPDataSourceViewPropertyDescriptor(text, GetListItemFieldType(sPListItem.Fields, sPListItem, text));
						propertyDescriptorCollection.Add(value2);
					}
				}
			}
			foreach (KeyValuePair<string, SPDataSourceViewPropertyDescriptor> item in SPListItemSystemProperties.DescriptorDictionary)
			{
				propertyDescriptorCollection.Add(item.Value);
			}
		}
		else if (ResultItem is SPWeb)
		{
			foreach (KeyValuePair<string, SPDataSourceViewPropertyDescriptor> item2 in SPWebSystemProperties.DescriptorDictionary)
			{
				propertyDescriptorCollection.Add(item2.Value);
			}
		}
		else
		{
			if (!(ResultItem is SPList))
			{
				throw new InvalidOperationException(SPResource.GetString("ObjectTypeNotCompatibleWithSPDataSourceViewResultItem"));
			}
			foreach (KeyValuePair<string, SPDataSourceViewPropertyDescriptor> item3 in SPListSystemProperties.DescriptorDictionary)
			{
				propertyDescriptorCollection.Add(item3.Value);
			}
		}
		if (DataSourceView.IsResultItemSchemaHomogeneous)
		{
			DataSourceView.PropertyDescriptorCache = propertyDescriptorCollection;
		}
		return propertyDescriptorCollection;
	}

	internal PropertyDescriptorCollection GetPropertyCollection()
	{
		return ((ICustomTypeDescriptor)this).GetProperties();
	}

	internal static Type GetListItemFieldType(SPFieldCollection fields, SPListItem listItem, string fieldName)
	{
		if (SPDataSource.IsSystemPropertyName(fieldName))
		{
			PropertyDescriptor propertyDescriptor = SPListItemSystemProperties.DescriptorDictionary[fieldName.ToLower(CultureInfo.InvariantCulture)];
			if (propertyDescriptor == null)
			{
				throw new InvalidOperationException(SPResource.GetString("TheSpecifiedPropertyNameDoesNotExist", fieldName));
			}
			return propertyDescriptor.PropertyType;
		}
		Type fieldValueType = fields.GetField(fieldName).FieldValueType;
		if (fieldValueType != null)
		{
			return fieldValueType;
		}
		try
		{
			object value = listItem.GetValue(fieldName, bThrowException: false);
			if (value != null)
			{
				return value.GetType();
			}
		}
		catch (ArgumentException)
		{
		}
		return typeof(object);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attribute)
	{
		return ((ICustomTypeDescriptor)this).GetProperties();
	}
}
