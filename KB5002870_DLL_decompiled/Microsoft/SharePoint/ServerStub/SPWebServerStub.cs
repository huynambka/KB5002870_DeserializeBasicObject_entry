using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPWeb), TargetTypeId = "{a489add2-5d3a-4de8-9445-49259462dceb}")]
internal class SPWebServerStub : SPSecurableObjectServerStub
{
	private static string[] s_valueProperties = new string[63]
	{
		"AllowAutomaticASPXPageIndexing", "AllowCreateDeclarativeWorkflowForCurrentUser", "AllowDesignerForCurrentUser", "AllowMasterPageEditingForCurrentUser", "AllowRevertFromTemplateForCurrentUser", "AllowRssFeeds", "AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser", "AllowSavePublishDeclarativeWorkflowForCurrentUser", "AlternateCssUrl", "AppInstanceId",
		"CommentsOnSitePagesDisabled", "Configuration", "ContainsConfidentialInfo", "Created", "CurrentChangeToken", "CustomMasterUrl", "DepartmentData", "Description", "DesignerDownloadUrlForCurrentUser", "DesignPackageId",
		"DisableAppViews", "DisableFlows", "DocumentLibraryCalloutOfficeWebAppPreviewersDisabled", "EffectiveBasePermissions", "EnableMinimalDownload", "ExcludeFromOfflineClient", "HeaderEmphasis", "HorizontalQuickLaunch", "Id", "IsMultilingual",
		"Language", "LastItemModifiedDate", "LastItemUserModifiedDate", "MasterUrl", "MembersCanShare", "NoCrawl", "NotificationsInOneDriveForBusinessEnabled", "NotificationsInSharePointEnabled", "OverwriteTranslationsOnChange", "ResourcePath",
		"PreviewFeaturesEnabled", "QuickLaunchEnabled", "RecycleBinEnabled", "RequestAccessEmail", "SaveSiteAsTemplateEnabled", "ServerRelativePath", "ServerRelativeUrl", "ShowUrlStructureForCurrentUser", "SiteLogoDescription", "SiteLogoUrl",
		"SupportedUILanguageIds", "SyndicationEnabled", "TenantTagPolicyEnabled", "ThemeData", "ThemedCssFolderUrl", "ThirdPartyMdmEnabled", "Title", "TreeViewEnabled", "UIVersion", "UIVersionConfigurationEnabled",
		"Url", "WebTemplate", "WelcomePage"
	};

	private static string[] s_refProperties = new string[43]
	{
		"Activities", "ActivityLogger", "Alerts", "AllProperties", "AppTiles", "AssociatedMemberGroup", "AssociatedOwnerGroup", "AssociatedVisitorGroup", "Author", "AvailableContentTypes",
		"AvailableFields", "BingMapsInformation", "ClientWebParts", "ContentTypes", "CurrentUser", "DataLeakagePreventionStatusInfo", "DescriptionResource", "EventReceivers", "Features", "Fields",
		"Folders", "Lists", "ListTemplates", "Navigation", "OneDriveSharedItems", "ParentWeb", "PushNotificationSubscribers", "RecycleBin", "RegionalSettings", "RoleDefinitions",
		"RootFolder", "SiteCollectionAppCatalog", "SiteGroups", "SiteUserInfoList", "SiteUsers", "TenantAppCatalog", "ThemeInfo", "TitleResource", "UserCustomActions", "Webs",
		"WebInfos", "WorkflowAssociations", "WorkflowTemplates"
	};

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[29]
	{
		"AllowAutomaticASPXPageIndexing", "AllowCreateDeclarativeWorkflowForCurrentUser", "AllowDesignerForCurrentUser", "AllowMasterPageEditingForCurrentUser", "AllowRevertFromTemplateForCurrentUser", "AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser", "AllowSavePublishDeclarativeWorkflowForCurrentUser", "CommentsOnSitePagesDisabled", "ContainsConfidentialInfo", "DepartmentData",
		"DesignerDownloadUrlForCurrentUser", "DisableAppViews", "DisableFlows", "EffectiveBasePermissions", "ExcludeFromOfflineClient", "MembersCanShare", "NotificationsInOneDriveForBusinessEnabled", "NotificationsInSharePointEnabled", "PreviewFeaturesEnabled", "RequestAccessEmail",
		"SaveSiteAsTemplateEnabled", "ServerRelativePath", "ShowUrlStructureForCurrentUser", "SiteLogoDescription", "SupportedUILanguageIds", "TenantTagPolicyEnabled", "ThemeData", "ThemedCssFolderUrl", "ThirdPartyMdmEnabled"
	};

	private static Guid s_targetTypeId = new Guid("{a489add2-5d3a-4de8-9445-49259462dceb}");

	private static string[] s_keyProperties = new string[1] { "Id" };

	protected override Type TargetType => typeof(SPWeb);

	protected override Type TargetBaseType => typeof(SPSecurableObject);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Web";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override IEnumerable<string> EntityKeyPropertyNames => s_keyProperties;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static bool DoesUserHavePermissions_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPBasePermissions_Client val = DataConverter.GetObject<SPBasePermissions_Client>(argument, proxyContext);
		return target.DoesUserHavePermissions_Client(val);
	}

	private static SPBasePermissions_Client GetUserEffectivePermissions_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetUserEffectivePermissions_Client(text);
	}

	private static void ResetRoleInheritance_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		((SPSecurableObject)target).ResetRoleInheritance();
	}

	private static void BreakRoleInheritance_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		((SPSecurableObject)target).BreakRoleInheritance(flag, flag2);
	}

	private static void CreateDefaultAssociatedGroups_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text3 = DataConverter.ToString(argument, proxyContext);
		target.CreateDefaultAssociatedGroups(text, text2, text3);
	}

	private static SPPushNotificationSubscriber RegisterPushNotificationSubscriber_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.RegisterPushNotificationSubscriber(guid, text);
	}

	private static void UnregisterPushNotificationSubscriber_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		target.UnregisterPushNotificationSubscriber(guid);
	}

	private static SPPushNotificationSubscriberCollection GetPushNotificationSubscribersByArgs_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetPushNotificationSubscribersByArgs(text);
	}

	private static SPPushNotificationSubscriberCollection GetPushNotificationSubscribersByUser_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetPushNotificationSubscribersByUser(text);
	}

	private static bool DoesPushNotificationSubscriberExist_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.DoesPushNotificationSubscriberExist(guid);
	}

	private static SPPushNotificationSubscriber GetPushNotificationSubscriber_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetPushNotificationSubscriber(guid);
	}

	private static SPUser GetUserById_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return target.GetUserById(num);
	}

	private static IEnumerable<SPClientSideComponentQueryResult> GetClientSideComponentsById_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid[] array = DataConverter.ToGuidArray(argument, proxyContext);
		return target.GetClientSideComponentsById(array);
	}

	private static IEnumerable<SPClientSideComponentQueryResult> GetClientSideComponents_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPClientSideComponentIdentifier[] objectArray = DataConverter.GetObjectArray<SPClientSideComponentIdentifier>(argument, proxyContext);
		return target.GetClientSideComponents(objectArray);
	}

	private static IList<SPClientSideComponentQueryResult> GetClientSideWebParts_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return target.GetClientSideWebParts(flag);
	}

	private static StorageEntity GetStorageEntity_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetStorageEntity(text);
	}

	private static void SetStorageEntity_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text3 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text4 = DataConverter.ToString(argument, proxyContext);
		target.SetStorageEntity(text, text2, text3, text4);
	}

	private static void RemoveStorageEntity_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.RemoveStorageEntity(text);
	}

	private static SharingLinkData GetSharingLinkData_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetSharingLinkData(text);
	}

	private static string MapToIcon_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		IconSize val = DataConverter.ToEnum<IconSize>(argument, proxyContext);
		return target.MapToIcon(text, text2, val);
	}

	private static SPListTemplateCollection GetCustomListTemplates_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetCustomListTemplates();
	}

	private static SPWebTemplateCollection GetAvailableWebTemplates_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		uint num = DataConverter.ToUInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return target.GetAvailableWebTemplates(num, flag);
	}

	private static SPList GetCatalog_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return target.GetCatalog_Client(num);
	}

	private static SPRecycleBinItemCollection GetRecycleBinItems_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPRecycleBinOrderBy val = DataConverter.ToEnum<SPRecycleBinOrderBy>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		SPRecycleBinItemState val2 = DataConverter.ToEnum<SPRecycleBinItemState>(argument, proxyContext);
		return target.GetRecycleBinItems_Client(text, num, flag, val, val2);
	}

	private static SPRecycleBinItemCollection GetRecycleBinItemsByQueryInfo_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPRecycleBinQueryInformation val = DataConverter.GetObject<SPRecycleBinQueryInformation>(argument, proxyContext);
		return target.GetRecycleBinItemsByQueryInfo_Client(val);
	}

	private static SPChangeCollection GetChanges_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPChangeQuery val = DataConverter.GetObject<SPChangeQuery>(argument, proxyContext);
		return target.GetChanges(val);
	}

	private static SPFile GetFileById_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetFile(guid);
	}

	private static SPFolder GetFolderById_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetFolder(guid);
	}

	private static SPFile GetFileByLinkingUrl_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetFileByLinkingUrl(text);
	}

	private static SPFile GetFileByGuestUrl_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetFileByGuestUrl(text);
	}

	private static SPFile GetFileByGuestUrlEnsureAccess_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return target.GetFileByGuestUrl(text, flag);
	}

	private static SPFile GetFileByGuestUrlExtended_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SharingLinkAccessRequest val = DataConverter.GetObject<SharingLinkAccessRequest>(argument, proxyContext);
		return target.GetFileByGuestUrlExtended(text, val);
	}

	private static SPFile GetFileByWOPIFrameUrl_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetFileByWOPIFrameUrl(text);
	}

	private static SPFile GetFileByUrl_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetFileByUrl(text);
	}

	private static SPFolder GetFolderByServerRelativeUrl_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetFolderByServerRelativeUrl_Client(text);
	}

	private static SPFolder GetFolderByServerRelativePath_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		return target.GetFolderByServerRelativePath_Client(val);
	}

	private static SPFolder GetFolderByGuestUrl_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return target.GetFolderByGuestUrl(text, flag);
	}

	private static SPFolder GetFolderByGuestUrlExtended_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SharingLinkAccessRequest val = DataConverter.GetObject<SharingLinkAccessRequest>(argument, proxyContext);
		return target.GetFolderByGuestUrlExtended(text, val);
	}

	private static SPList GetList_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetList(text);
	}

	private static SPList GetListUsingPath_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		return target.GetList(val);
	}

	private static SPListItem GetListItem_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetListItem(text);
	}

	private static SPListItem GetListItemUsingPath_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		return target.GetListItem(val);
	}

	private static SPListItem GetListItemByResourceId_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetListItemByResourceId(text);
	}

	private static Entity GetEntity_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return target.GetEntity_Client(text, text2);
	}

	private static SPAppBdcCatalog GetAppBdcCatalogForAppInstance_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetAppBdcCatalogForAppInstance(guid);
	}

	private static SPAppBdcCatalog GetAppBdcCatalog_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetAppBdcCatalog();
	}

	private static SPWebCollection GetSubwebsForCurrentUser_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPSubwebQuery val = DataConverter.GetObject<SPSubwebQuery>(argument, proxyContext);
		return target.GetSubwebsForCurrentUser(val);
	}

	private static SPWebInformationCollection GetSubwebsFilteredForCurrentUser_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		short num2 = DataConverter.ToInt16(argument, proxyContext);
		return target.GetSubwebsForCurrentUser_Rest(num, num2);
	}

	private static Stream GetOnePageContextAsStream_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetOnePageContextAsStream();
	}

	private static void ApplyWebTemplate_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.ApplyWebTemplate(text);
	}

	private static void DeleteObject_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static void Update_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static SPView GetViewFromUrl_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetViewFromUrl(text);
	}

	private static SPView GetViewFromPath_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		return target.GetViewFromPath(val);
	}

	private static SPFile GetFileByServerRelativeUrl_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetFileByServerRelativeUrl_Client(text);
	}

	private static SPFile GetFileByServerRelativePath_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		return target.GetFileByServerRelativePath_Client(val);
	}

	private static SPList DefaultDocumentLibrary_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.DefaultDocumentLibrary();
	}

	private static string GetRegionalDateTimeSchema_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.DateTimeSchema();
	}

	private static string ParseDateTime_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num2 = DataConverter.ToInt32(argument, proxyContext);
		return target.ParseDateTime(text, num, num2);
	}

	private static void IncrementSiteClientTag_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.IncrementSiteClientTag();
	}

	private static SPAppInstance GetAppInstanceById_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetAppInstanceById(guid);
	}

	private static IList<SPAppInstance> GetAppInstancesByProductId_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetAppInstancesByProductId(guid);
	}

	private static SPAppInstance LoadAndInstallAppInSpecifiedLocale_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return target.LoadAndInstallAppInSpecifiedLocale(stream, num);
	}

	private static SPAppInstance LoadApp_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return target.LoadApp(stream, num);
	}

	private static SPAppInstance LoadAndInstallApp_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		return target.LoadAndInstallApp(stream);
	}

	private static void AddSupportedUILanguage_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		target.AddSupportedUILanguage_Client(num);
	}

	private static void RemoveSupportedUILanguage_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		target.RemoveSupportedUILanguage_Client(num);
	}

	private static string ProcessExternalNotification_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		return target.ProcessExternalNotification(stream);
	}

	private static Stream ExecuteRemoteLOB_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		return target.ExecuteRemoteLOB(stream);
	}

	private static SPUser EnsureUser_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.EnsureUser(text);
	}

	private static string HubSiteData_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return target.HubSiteData(flag);
	}

	private static void SyncHubSiteTheme_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.SyncHubSiteTheme();
	}

	private static void ApplyTheme_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text3 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		target.ApplyTheme(text, text2, text3, flag);
	}

	private static SPList GetNewsList_MethodProxy(SPWeb target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return target.GetNewsList(flag);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWeb val = (SPWeb)((target is SPWeb) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "DoesUserHavePermissions":
			isVoid = false;
			CheckBlockedMethod("DoesUserHavePermissions", proxyContext);
			return DoesUserHavePermissions_MethodProxy(val, xmlargs, proxyContext);
		case "GetUserEffectivePermissions":
			isVoid = false;
			CheckBlockedMethod("GetUserEffectivePermissions", proxyContext);
			return GetUserEffectivePermissions_MethodProxy(val, xmlargs, proxyContext);
		case "ResetRoleInheritance":
			isVoid = true;
			CheckBlockedMethod("ResetRoleInheritance", proxyContext);
			ResetRoleInheritance_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "BreakRoleInheritance":
			isVoid = true;
			CheckBlockedMethod("BreakRoleInheritance", proxyContext);
			BreakRoleInheritance_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CreateDefaultAssociatedGroups":
			isVoid = true;
			CheckBlockedMethod("CreateDefaultAssociatedGroups", proxyContext);
			CreateDefaultAssociatedGroups_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RegisterPushNotificationSubscriber":
			isVoid = false;
			CheckBlockedMethod("RegisterPushNotificationSubscriber", proxyContext);
			return RegisterPushNotificationSubscriber_MethodProxy(val, xmlargs, proxyContext);
		case "UnregisterPushNotificationSubscriber":
			isVoid = true;
			CheckBlockedMethod("UnregisterPushNotificationSubscriber", proxyContext);
			UnregisterPushNotificationSubscriber_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetPushNotificationSubscribersByArgs":
			isVoid = false;
			CheckBlockedMethod("GetPushNotificationSubscribersByArgs", proxyContext);
			return GetPushNotificationSubscribersByArgs_MethodProxy(val, xmlargs, proxyContext);
		case "GetPushNotificationSubscribersByUser":
			isVoid = false;
			CheckBlockedMethod("GetPushNotificationSubscribersByUser", proxyContext);
			return GetPushNotificationSubscribersByUser_MethodProxy(val, xmlargs, proxyContext);
		case "DoesPushNotificationSubscriberExist":
			isVoid = false;
			CheckBlockedMethod("DoesPushNotificationSubscriberExist", proxyContext);
			return DoesPushNotificationSubscriberExist_MethodProxy(val, xmlargs, proxyContext);
		case "GetPushNotificationSubscriber":
			isVoid = false;
			CheckBlockedMethod("GetPushNotificationSubscriber", proxyContext);
			return GetPushNotificationSubscriber_MethodProxy(val, xmlargs, proxyContext);
		case "GetUserById":
			isVoid = false;
			CheckBlockedMethod("GetUserById", proxyContext);
			return GetUserById_MethodProxy(val, xmlargs, proxyContext);
		case "GetClientSideComponentsById":
			isVoid = false;
			CheckBlockedMethod("GetClientSideComponentsById", proxyContext);
			return GetClientSideComponentsById_MethodProxy(val, xmlargs, proxyContext);
		case "GetClientSideComponents":
			isVoid = false;
			CheckBlockedMethod("GetClientSideComponents", proxyContext);
			return GetClientSideComponents_MethodProxy(val, xmlargs, proxyContext);
		case "GetClientSideWebParts":
			isVoid = false;
			CheckBlockedMethod("GetClientSideWebParts", proxyContext);
			return GetClientSideWebParts_MethodProxy(val, xmlargs, proxyContext);
		case "GetStorageEntity":
			isVoid = false;
			CheckBlockedMethod("GetStorageEntity", proxyContext);
			return GetStorageEntity_MethodProxy(val, xmlargs, proxyContext);
		case "SetStorageEntity":
			isVoid = true;
			CheckBlockedMethod("SetStorageEntity", proxyContext);
			SetStorageEntity_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RemoveStorageEntity":
			isVoid = true;
			CheckBlockedMethod("RemoveStorageEntity", proxyContext);
			RemoveStorageEntity_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetSharingLinkData":
			isVoid = false;
			CheckBlockedMethod("GetSharingLinkData", proxyContext);
			return GetSharingLinkData_MethodProxy(val, xmlargs, proxyContext);
		case "MapToIcon":
			isVoid = false;
			CheckBlockedMethod("MapToIcon", proxyContext);
			return MapToIcon_MethodProxy(val, xmlargs, proxyContext);
		case "GetCustomListTemplates":
			isVoid = false;
			CheckBlockedMethod("GetCustomListTemplates", proxyContext);
			return GetCustomListTemplates_MethodProxy(val, xmlargs, proxyContext);
		case "GetAvailableWebTemplates":
			isVoid = false;
			CheckBlockedMethod("GetAvailableWebTemplates", proxyContext);
			return GetAvailableWebTemplates_MethodProxy(val, xmlargs, proxyContext);
		case "GetCatalog":
			isVoid = false;
			CheckBlockedMethod("GetCatalog", proxyContext);
			return GetCatalog_MethodProxy(val, xmlargs, proxyContext);
		case "GetRecycleBinItems":
			isVoid = false;
			CheckBlockedMethod("GetRecycleBinItems", proxyContext);
			return GetRecycleBinItems_MethodProxy(val, xmlargs, proxyContext);
		case "GetRecycleBinItemsByQueryInfo":
			isVoid = false;
			CheckBlockedMethod("GetRecycleBinItemsByQueryInfo", proxyContext);
			return GetRecycleBinItemsByQueryInfo_MethodProxy(val, xmlargs, proxyContext);
		case "GetChanges":
			isVoid = false;
			CheckBlockedMethod("GetChanges", proxyContext);
			return GetChanges_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileById":
			isVoid = false;
			CheckBlockedMethod("GetFileById", proxyContext);
			return GetFileById_MethodProxy(val, xmlargs, proxyContext);
		case "GetFolderById":
			isVoid = false;
			CheckBlockedMethod("GetFolderById", proxyContext);
			return GetFolderById_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByLinkingUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileByLinkingUrl", proxyContext);
			return GetFileByLinkingUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByGuestUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileByGuestUrl", proxyContext);
			return GetFileByGuestUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByGuestUrlEnsureAccess":
			isVoid = false;
			CheckBlockedMethod("GetFileByGuestUrlEnsureAccess", proxyContext);
			return GetFileByGuestUrlEnsureAccess_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByGuestUrlExtended":
			isVoid = false;
			CheckBlockedMethod("GetFileByGuestUrlExtended", proxyContext);
			return GetFileByGuestUrlExtended_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByWOPIFrameUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileByWOPIFrameUrl", proxyContext);
			return GetFileByWOPIFrameUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileByUrl", proxyContext);
			return GetFileByUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFolderByServerRelativeUrl":
			isVoid = false;
			CheckBlockedMethod("GetFolderByServerRelativeUrl", proxyContext);
			return GetFolderByServerRelativeUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFolderByServerRelativePath":
			isVoid = false;
			CheckBlockedMethod("GetFolderByServerRelativePath", proxyContext);
			return GetFolderByServerRelativePath_MethodProxy(val, xmlargs, proxyContext);
		case "GetFolderByGuestUrl":
			isVoid = false;
			CheckBlockedMethod("GetFolderByGuestUrl", proxyContext);
			return GetFolderByGuestUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFolderByGuestUrlExtended":
			isVoid = false;
			CheckBlockedMethod("GetFolderByGuestUrlExtended", proxyContext);
			return GetFolderByGuestUrlExtended_MethodProxy(val, xmlargs, proxyContext);
		case "GetList":
			isVoid = false;
			CheckBlockedMethod("GetList", proxyContext);
			return GetList_MethodProxy(val, xmlargs, proxyContext);
		case "GetListUsingPath":
			isVoid = false;
			CheckBlockedMethod("GetListUsingPath", proxyContext);
			return GetListUsingPath_MethodProxy(val, xmlargs, proxyContext);
		case "GetListItem":
			isVoid = false;
			CheckBlockedMethod("GetListItem", proxyContext);
			return GetListItem_MethodProxy(val, xmlargs, proxyContext);
		case "GetListItemUsingPath":
			isVoid = false;
			CheckBlockedMethod("GetListItemUsingPath", proxyContext);
			return GetListItemUsingPath_MethodProxy(val, xmlargs, proxyContext);
		case "GetListItemByResourceId":
			isVoid = false;
			CheckBlockedMethod("GetListItemByResourceId", proxyContext);
			return GetListItemByResourceId_MethodProxy(val, xmlargs, proxyContext);
		case "GetEntity":
			isVoid = false;
			CheckBlockedMethod("GetEntity", proxyContext);
			return GetEntity_MethodProxy(val, xmlargs, proxyContext);
		case "GetAppBdcCatalogForAppInstance":
			isVoid = false;
			CheckBlockedMethod("GetAppBdcCatalogForAppInstance", proxyContext);
			return GetAppBdcCatalogForAppInstance_MethodProxy(val, xmlargs, proxyContext);
		case "GetAppBdcCatalog":
			isVoid = false;
			CheckBlockedMethod("GetAppBdcCatalog", proxyContext);
			return GetAppBdcCatalog_MethodProxy(val, xmlargs, proxyContext);
		case "GetSubwebsForCurrentUser":
			isVoid = false;
			CheckBlockedMethod("GetSubwebsForCurrentUser", proxyContext);
			return GetSubwebsForCurrentUser_MethodProxy(val, xmlargs, proxyContext);
		case "GetSubwebsFilteredForCurrentUser":
			isVoid = false;
			CheckBlockedMethod("GetSubwebsFilteredForCurrentUser", proxyContext);
			return GetSubwebsFilteredForCurrentUser_MethodProxy(val, xmlargs, proxyContext);
		case "GetOnePageContextAsStream":
			isVoid = false;
			CheckBlockedMethod("GetOnePageContextAsStream", proxyContext);
			return GetOnePageContextAsStream_MethodProxy(val, xmlargs, proxyContext);
		case "ApplyWebTemplate":
			isVoid = true;
			CheckBlockedMethod("ApplyWebTemplate", proxyContext);
			ApplyWebTemplate_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetViewFromUrl":
			isVoid = false;
			CheckBlockedMethod("GetViewFromUrl", proxyContext);
			return GetViewFromUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetViewFromPath":
			isVoid = false;
			CheckBlockedMethod("GetViewFromPath", proxyContext);
			return GetViewFromPath_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByServerRelativeUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileByServerRelativeUrl", proxyContext);
			return GetFileByServerRelativeUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByServerRelativePath":
			isVoid = false;
			CheckBlockedMethod("GetFileByServerRelativePath", proxyContext);
			return GetFileByServerRelativePath_MethodProxy(val, xmlargs, proxyContext);
		case "DefaultDocumentLibrary":
			isVoid = false;
			CheckBlockedMethod("DefaultDocumentLibrary", proxyContext);
			return DefaultDocumentLibrary_MethodProxy(val, xmlargs, proxyContext);
		case "GetRegionalDateTimeSchema":
			isVoid = false;
			CheckBlockedMethod("GetRegionalDateTimeSchema", proxyContext);
			return GetRegionalDateTimeSchema_MethodProxy(val, xmlargs, proxyContext);
		case "ParseDateTime":
			isVoid = false;
			CheckBlockedMethod("ParseDateTime", proxyContext);
			return ParseDateTime_MethodProxy(val, xmlargs, proxyContext);
		case "IncrementSiteClientTag":
			isVoid = true;
			CheckBlockedMethod("IncrementSiteClientTag", proxyContext);
			IncrementSiteClientTag_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetAppInstanceById":
			isVoid = false;
			CheckBlockedMethod("GetAppInstanceById", proxyContext);
			return GetAppInstanceById_MethodProxy(val, xmlargs, proxyContext);
		case "GetAppInstancesByProductId":
			isVoid = false;
			CheckBlockedMethod("GetAppInstancesByProductId", proxyContext);
			return GetAppInstancesByProductId_MethodProxy(val, xmlargs, proxyContext);
		case "LoadAndInstallAppInSpecifiedLocale":
			isVoid = false;
			CheckBlockedMethod("LoadAndInstallAppInSpecifiedLocale", proxyContext);
			return LoadAndInstallAppInSpecifiedLocale_MethodProxy(val, xmlargs, proxyContext);
		case "LoadApp":
			isVoid = false;
			CheckBlockedMethod("LoadApp", proxyContext);
			return LoadApp_MethodProxy(val, xmlargs, proxyContext);
		case "LoadAndInstallApp":
			isVoid = false;
			CheckBlockedMethod("LoadAndInstallApp", proxyContext);
			return LoadAndInstallApp_MethodProxy(val, xmlargs, proxyContext);
		case "AddSupportedUILanguage":
			isVoid = true;
			CheckBlockedMethod("AddSupportedUILanguage", proxyContext);
			AddSupportedUILanguage_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RemoveSupportedUILanguage":
			isVoid = true;
			CheckBlockedMethod("RemoveSupportedUILanguage", proxyContext);
			RemoveSupportedUILanguage_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ProcessExternalNotification":
			isVoid = false;
			CheckBlockedMethod("ProcessExternalNotification", proxyContext);
			return ProcessExternalNotification_MethodProxy(val, xmlargs, proxyContext);
		case "ExecuteRemoteLOB":
			isVoid = false;
			CheckBlockedMethod("ExecuteRemoteLOB", proxyContext);
			return ExecuteRemoteLOB_MethodProxy(val, xmlargs, proxyContext);
		case "EnsureUser":
			isVoid = false;
			CheckBlockedMethod("EnsureUser", proxyContext);
			return EnsureUser_MethodProxy(val, xmlargs, proxyContext);
		case "HubSiteData":
			isVoid = false;
			CheckBlockedMethod("HubSiteData", proxyContext);
			return HubSiteData_MethodProxy(val, xmlargs, proxyContext);
		case "SyncHubSiteTheme":
			isVoid = true;
			CheckBlockedMethod("SyncHubSiteTheme", proxyContext);
			SyncHubSiteTheme_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ApplyTheme":
			isVoid = true;
			CheckBlockedMethod("ApplyTheme", proxyContext);
			ApplyTheme_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetNewsList":
			isVoid = false;
			CheckBlockedMethod("GetNewsList", proxyContext);
			return GetNewsList_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0b66: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWeb val = (SPWeb)((target is SPWeb) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Activities":
			CheckBlockedGetProperty("Activities", proxyContext);
			return val.Activities;
		case "ActivityLogger":
			CheckBlockedGetProperty("ActivityLogger", proxyContext);
			return val.ActivityLogger;
		case "Alerts":
			CheckBlockedGetProperty("Alerts", proxyContext);
			return val.Alerts;
		case "AllowAutomaticASPXPageIndexing":
			CheckBlockedGetProperty("AllowAutomaticASPXPageIndexing", proxyContext);
			return val.AllowAutomaticASPXPageIndexing;
		case "AllowCreateDeclarativeWorkflowForCurrentUser":
			CheckBlockedGetProperty("AllowCreateDeclarativeWorkflowForCurrentUser", proxyContext);
			return val.AllowCreateDeclarativeWorkflowForCurrentUser;
		case "AllowDesignerForCurrentUser":
			CheckBlockedGetProperty("AllowDesignerForCurrentUser", proxyContext);
			return val.AllowDesignerForCurrentUser;
		case "AllowMasterPageEditingForCurrentUser":
			CheckBlockedGetProperty("AllowMasterPageEditingForCurrentUser", proxyContext);
			return val.AllowMasterPageEditingForCurrentUser;
		case "AllowRevertFromTemplateForCurrentUser":
			CheckBlockedGetProperty("AllowRevertFromTemplateForCurrentUser", proxyContext);
			return val.AllowRevertFromTemplateForCurrentUser;
		case "AllowRssFeeds":
			CheckBlockedGetProperty("AllowRssFeeds", proxyContext);
			return val.AllowRssFeeds;
		case "AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser":
			CheckBlockedGetProperty("AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser", proxyContext);
			return val.AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser;
		case "AllowSavePublishDeclarativeWorkflowForCurrentUser":
			CheckBlockedGetProperty("AllowSavePublishDeclarativeWorkflowForCurrentUser", proxyContext);
			return val.AllowSavePublishDeclarativeWorkflowForCurrentUser;
		case "AllProperties":
			CheckBlockedGetProperty("AllProperties", proxyContext);
			return val.AllProperties_Client;
		case "AlternateCssUrl":
			CheckBlockedGetProperty("AlternateCssUrl", proxyContext);
			return val.AlternateCssUrl;
		case "AppInstanceId":
			CheckBlockedGetProperty("AppInstanceId", proxyContext);
			return val.AppInstanceId;
		case "AppTiles":
			CheckBlockedGetProperty("AppTiles", proxyContext);
			return val.AppTiles;
		case "AssociatedMemberGroup":
			CheckBlockedGetProperty("AssociatedMemberGroup", proxyContext);
			return val.AssociatedMemberGroup;
		case "AssociatedOwnerGroup":
			CheckBlockedGetProperty("AssociatedOwnerGroup", proxyContext);
			return val.AssociatedOwnerGroup;
		case "AssociatedVisitorGroup":
			CheckBlockedGetProperty("AssociatedVisitorGroup", proxyContext);
			return val.AssociatedVisitorGroup;
		case "Author":
			CheckBlockedGetProperty("Author", proxyContext);
			return val.Author;
		case "AvailableContentTypes":
			CheckBlockedGetProperty("AvailableContentTypes", proxyContext);
			return val.AvailableContentTypes;
		case "AvailableFields":
			CheckBlockedGetProperty("AvailableFields", proxyContext);
			return val.AvailableFields;
		case "BingMapsInformation":
			CheckBlockedGetProperty("BingMapsInformation", proxyContext);
			return val.BingMapsInformation;
		case "ClientWebParts":
			CheckBlockedGetProperty("ClientWebParts", proxyContext);
			return val.ClientWebParts;
		case "CommentsOnSitePagesDisabled":
			CheckBlockedGetProperty("CommentsOnSitePagesDisabled", proxyContext);
			return val.CommentsOnSitePagesDisabled;
		case "Configuration":
			CheckBlockedGetProperty("Configuration", proxyContext);
			return val.Configuration;
		case "ContainsConfidentialInfo":
			CheckBlockedGetProperty("ContainsConfidentialInfo", proxyContext);
			return val.ContainsConfidentialInfo;
		case "ContentTypes":
			CheckBlockedGetProperty("ContentTypes", proxyContext);
			return val.ContentTypes;
		case "Created":
			CheckBlockedGetProperty("Created", proxyContext);
			return val.Created;
		case "CurrentChangeToken":
			CheckBlockedGetProperty("CurrentChangeToken", proxyContext);
			return val.CurrentChangeToken;
		case "CurrentUser":
			CheckBlockedGetProperty("CurrentUser", proxyContext);
			return val.CurrentUser;
		case "CustomMasterUrl":
			CheckBlockedGetProperty("CustomMasterUrl", proxyContext);
			return val.CustomMasterUrl;
		case "DataLeakagePreventionStatusInfo":
			CheckBlockedGetProperty("DataLeakagePreventionStatusInfo", proxyContext);
			return val.DataLeakagePreventionStatusInfo;
		case "DepartmentData":
			CheckBlockedGetProperty("DepartmentData", proxyContext);
			return val.DepartmentData;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return val.Description;
		case "DescriptionResource":
			CheckBlockedGetProperty("DescriptionResource", proxyContext);
			return val.DescriptionResource;
		case "DesignerDownloadUrlForCurrentUser":
			CheckBlockedGetProperty("DesignerDownloadUrlForCurrentUser", proxyContext);
			return val.DesignerDownloadUrlForCurrentUser;
		case "DesignPackageId":
			CheckBlockedGetProperty("DesignPackageId", proxyContext);
			return val.DesignPackageId;
		case "DisableAppViews":
			CheckBlockedGetProperty("DisableAppViews", proxyContext);
			return val.DisableAppViews;
		case "DisableFlows":
			CheckBlockedGetProperty("DisableFlows", proxyContext);
			return val.DisableFlows;
		case "DocumentLibraryCalloutOfficeWebAppPreviewersDisabled":
			CheckBlockedGetProperty("DocumentLibraryCalloutOfficeWebAppPreviewersDisabled", proxyContext);
			return val.DocumentLibraryCalloutOfficeWebAppPreviewersDisabled;
		case "EffectiveBasePermissions":
			CheckBlockedGetProperty("EffectiveBasePermissions", proxyContext);
			return val.EffectiveBasePermissions_Client;
		case "EnableMinimalDownload":
			CheckBlockedGetProperty("EnableMinimalDownload", proxyContext);
			return val.EnableMinimalDownload;
		case "EventReceivers":
			CheckBlockedGetProperty("EventReceivers", proxyContext);
			return val.EventReceivers;
		case "ExcludeFromOfflineClient":
			CheckBlockedGetProperty("ExcludeFromOfflineClient", proxyContext);
			return val.ExcludeFromOfflineClient;
		case "Features":
			CheckBlockedGetProperty("Features", proxyContext);
			return val.Features;
		case "Fields":
			CheckBlockedGetProperty("Fields", proxyContext);
			return val.Fields;
		case "Folders":
			CheckBlockedGetProperty("Folders", proxyContext);
			return val.Folders;
		case "HeaderEmphasis":
			CheckBlockedGetProperty("HeaderEmphasis", proxyContext);
			return val.HeaderEmphasis;
		case "HorizontalQuickLaunch":
			CheckBlockedGetProperty("HorizontalQuickLaunch", proxyContext);
			return val.HorizontalQuickLaunch;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.ID;
		case "IsMultilingual":
			CheckBlockedGetProperty("IsMultilingual", proxyContext);
			return val.IsMultilingual;
		case "Language":
			CheckBlockedGetProperty("Language", proxyContext);
			return val.Language;
		case "LastItemModifiedDate":
			CheckBlockedGetProperty("LastItemModifiedDate", proxyContext);
			return val.LastItemModifiedDate;
		case "LastItemUserModifiedDate":
			CheckBlockedGetProperty("LastItemUserModifiedDate", proxyContext);
			return val.LastItemUserModifiedDate;
		case "Lists":
			CheckBlockedGetProperty("Lists", proxyContext);
			return val.Lists_Client;
		case "ListTemplates":
			CheckBlockedGetProperty("ListTemplates", proxyContext);
			return val.ListTemplates;
		case "MasterUrl":
			CheckBlockedGetProperty("MasterUrl", proxyContext);
			return val.MasterUrl;
		case "MembersCanShare":
			CheckBlockedGetProperty("MembersCanShare", proxyContext);
			return val.MembersCanShare;
		case "Navigation":
			CheckBlockedGetProperty("Navigation", proxyContext);
			return val.Navigation;
		case "NoCrawl":
			CheckBlockedGetProperty("NoCrawl", proxyContext);
			return val.NoCrawl;
		case "NotificationsInOneDriveForBusinessEnabled":
			CheckBlockedGetProperty("NotificationsInOneDriveForBusinessEnabled", proxyContext);
			return val.NotificationsInOneDriveForBusinessEnabled;
		case "NotificationsInSharePointEnabled":
			CheckBlockedGetProperty("NotificationsInSharePointEnabled", proxyContext);
			return val.NotificationsInSharePointEnabled;
		case "OneDriveSharedItems":
			CheckBlockedGetProperty("OneDriveSharedItems", proxyContext);
			return val.OneDriveSharedItems;
		case "OverwriteTranslationsOnChange":
			CheckBlockedGetProperty("OverwriteTranslationsOnChange", proxyContext);
			return val.OverwriteTranslationsOnChange;
		case "ParentWeb":
			CheckBlockedGetProperty("ParentWeb", proxyContext);
			return val.ParentWeb_Client;
		case "ResourcePath":
			CheckBlockedGetProperty("ResourcePath", proxyContext);
			return val.Path;
		case "PreviewFeaturesEnabled":
			CheckBlockedGetProperty("PreviewFeaturesEnabled", proxyContext);
			return val.PreviewFeaturesEnabled;
		case "PushNotificationSubscribers":
			CheckBlockedGetProperty("PushNotificationSubscribers", proxyContext);
			return val.PushNotificationSubscribers;
		case "QuickLaunchEnabled":
			CheckBlockedGetProperty("QuickLaunchEnabled", proxyContext);
			return val.QuickLaunchEnabled;
		case "RecycleBin":
			CheckBlockedGetProperty("RecycleBin", proxyContext);
			return val.RecycleBin;
		case "RecycleBinEnabled":
			CheckBlockedGetProperty("RecycleBinEnabled", proxyContext);
			return val.RecycleBinEnabled;
		case "RegionalSettings":
			CheckBlockedGetProperty("RegionalSettings", proxyContext);
			return val.RegionalSettings;
		case "RequestAccessEmail":
			CheckBlockedGetProperty("RequestAccessEmail", proxyContext);
			return val.RequestAccessEmail;
		case "RoleDefinitions":
			CheckBlockedGetProperty("RoleDefinitions", proxyContext);
			return val.RoleDefinitions;
		case "RootFolder":
			CheckBlockedGetProperty("RootFolder", proxyContext);
			return val.RootFolder;
		case "SaveSiteAsTemplateEnabled":
			CheckBlockedGetProperty("SaveSiteAsTemplateEnabled", proxyContext);
			return val.SaveSiteAsTemplateEnabled;
		case "ServerRelativePath":
			CheckBlockedGetProperty("ServerRelativePath", proxyContext);
			return val.ServerRelativePath;
		case "ServerRelativeUrl":
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			return val.ServerRelativeUrl;
		case "ShowUrlStructureForCurrentUser":
			CheckBlockedGetProperty("ShowUrlStructureForCurrentUser", proxyContext);
			return val.ShowUrlStructureForCurrentUser;
		case "SiteCollectionAppCatalog":
			CheckBlockedGetProperty("SiteCollectionAppCatalog", proxyContext);
			return val.SiteCollectionAppCatalog;
		case "SiteGroups":
			CheckBlockedGetProperty("SiteGroups", proxyContext);
			return val.SiteGroups;
		case "SiteLogoDescription":
			CheckBlockedGetProperty("SiteLogoDescription", proxyContext);
			return val.SiteLogoDescription;
		case "SiteLogoUrl":
			CheckBlockedGetProperty("SiteLogoUrl", proxyContext);
			return val.SiteLogoUrl;
		case "SiteUserInfoList":
			CheckBlockedGetProperty("SiteUserInfoList", proxyContext);
			return val.SiteUserInfoList;
		case "SiteUsers":
			CheckBlockedGetProperty("SiteUsers", proxyContext);
			return val.SiteUsers;
		case "SupportedUILanguageIds":
			CheckBlockedGetProperty("SupportedUILanguageIds", proxyContext);
			return val.SupportedUILanguageIds;
		case "SyndicationEnabled":
			CheckBlockedGetProperty("SyndicationEnabled", proxyContext);
			return val.SyndicationEnabled;
		case "TenantAppCatalog":
			CheckBlockedGetProperty("TenantAppCatalog", proxyContext);
			return val.TenantAppCatalog;
		case "TenantTagPolicyEnabled":
			CheckBlockedGetProperty("TenantTagPolicyEnabled", proxyContext);
			return val.TenantTagPolicyEnabled;
		case "ThemeData":
			CheckBlockedGetProperty("ThemeData", proxyContext);
			return val.ThemeData;
		case "ThemedCssFolderUrl":
			CheckBlockedGetProperty("ThemedCssFolderUrl", proxyContext);
			return val.ThemedCssFolderUrl;
		case "ThemeInfo":
			CheckBlockedGetProperty("ThemeInfo", proxyContext);
			return val.ThemeInfo;
		case "ThirdPartyMdmEnabled":
			CheckBlockedGetProperty("ThirdPartyMdmEnabled", proxyContext);
			return val.ThirdPartyMdmEnabled;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "TitleResource":
			CheckBlockedGetProperty("TitleResource", proxyContext);
			return val.TitleResource;
		case "TreeViewEnabled":
			CheckBlockedGetProperty("TreeViewEnabled", proxyContext);
			return val.TreeViewEnabled;
		case "UIVersion":
			CheckBlockedGetProperty("UIVersion", proxyContext);
			return val.UIVersion;
		case "UIVersionConfigurationEnabled":
			CheckBlockedGetProperty("UIVersionConfigurationEnabled", proxyContext);
			return val.UIVersionConfigurationEnabled;
		case "Url":
			CheckBlockedGetProperty("Url", proxyContext);
			return val.Url;
		case "UserCustomActions":
			CheckBlockedGetProperty("UserCustomActions", proxyContext);
			return val.UserCustomActions;
		case "Webs":
			CheckBlockedGetProperty("Webs", proxyContext);
			return val.Webs;
		case "WebInfos":
			CheckBlockedGetProperty("WebInfos", proxyContext);
			return val.Webs_Client;
		case "WebTemplate":
			CheckBlockedGetProperty("WebTemplate", proxyContext);
			return val.WebTemplate;
		case "WelcomePage":
			CheckBlockedGetProperty("WelcomePage", proxyContext);
			return val.WelcomePage;
		case "WorkflowAssociations":
			CheckBlockedGetProperty("WorkflowAssociations", proxyContext);
			return val.WorkflowAssociations;
		case "WorkflowTemplates":
			CheckBlockedGetProperty("WorkflowTemplates", proxyContext);
			return val.WorkflowTemplates;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWeb val = (SPWeb)((target is SPWeb) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AllowAutomaticASPXPageIndexing":
			CheckBlockedSetProperty("AllowAutomaticASPXPageIndexing", proxyContext);
			val.AllowAutomaticASPXPageIndexing = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AlternateCssUrl":
			CheckBlockedSetProperty("AlternateCssUrl", proxyContext);
			val.AlternateCssUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "AssociatedMemberGroup":
			CheckBlockedSetProperty("AssociatedMemberGroup", proxyContext);
			val.AssociatedMemberGroup = DataConverter.GetObject<SPGroup>(node, proxyContext);
			break;
		case "AssociatedOwnerGroup":
			CheckBlockedSetProperty("AssociatedOwnerGroup", proxyContext);
			val.AssociatedOwnerGroup = DataConverter.GetObject<SPGroup>(node, proxyContext);
			break;
		case "AssociatedVisitorGroup":
			CheckBlockedSetProperty("AssociatedVisitorGroup", proxyContext);
			val.AssociatedVisitorGroup = DataConverter.GetObject<SPGroup>(node, proxyContext);
			break;
		case "CommentsOnSitePagesDisabled":
			CheckBlockedSetProperty("CommentsOnSitePagesDisabled", proxyContext);
			val.CommentsOnSitePagesDisabled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ContainsConfidentialInfo":
			CheckBlockedSetProperty("ContainsConfidentialInfo", proxyContext);
			val.ContainsConfidentialInfo = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "CustomMasterUrl":
			CheckBlockedSetProperty("CustomMasterUrl", proxyContext);
			val.CustomMasterUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = DataConverter.ToString(node, proxyContext);
			break;
		case "DesignPackageId":
			CheckBlockedSetProperty("DesignPackageId", proxyContext);
			val.DesignPackageId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "DisableAppViews":
			CheckBlockedSetProperty("DisableAppViews", proxyContext);
			val.DisableAppViews = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "DisableFlows":
			CheckBlockedSetProperty("DisableFlows", proxyContext);
			val.DisableFlows = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "EnableMinimalDownload":
			CheckBlockedSetProperty("EnableMinimalDownload", proxyContext);
			val.EnableMinimalDownload = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ExcludeFromOfflineClient":
			CheckBlockedSetProperty("ExcludeFromOfflineClient", proxyContext);
			val.ExcludeFromOfflineClient = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "HeaderEmphasis":
			CheckBlockedSetProperty("HeaderEmphasis", proxyContext);
			val.HeaderEmphasis = DataConverter.ToEnum<SPVariantThemeType>(node, proxyContext);
			break;
		case "HorizontalQuickLaunch":
			CheckBlockedSetProperty("HorizontalQuickLaunch", proxyContext);
			val.HorizontalQuickLaunch = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IsMultilingual":
			CheckBlockedSetProperty("IsMultilingual", proxyContext);
			val.IsMultilingual = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "MasterUrl":
			CheckBlockedSetProperty("MasterUrl", proxyContext);
			val.MasterUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "MembersCanShare":
			CheckBlockedSetProperty("MembersCanShare", proxyContext);
			val.MembersCanShare = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "NoCrawl":
			CheckBlockedSetProperty("NoCrawl", proxyContext);
			val.NoCrawl = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "OverwriteTranslationsOnChange":
			CheckBlockedSetProperty("OverwriteTranslationsOnChange", proxyContext);
			val.OverwriteTranslationsOnChange = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "QuickLaunchEnabled":
			CheckBlockedSetProperty("QuickLaunchEnabled", proxyContext);
			val.QuickLaunchEnabled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "RequestAccessEmail":
			CheckBlockedSetProperty("RequestAccessEmail", proxyContext);
			val.RequestAccessEmail = DataConverter.ToString(node, proxyContext);
			break;
		case "SaveSiteAsTemplateEnabled":
			CheckBlockedSetProperty("SaveSiteAsTemplateEnabled", proxyContext);
			val.SaveSiteAsTemplateEnabled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ServerRelativeUrl":
			CheckBlockedSetProperty("ServerRelativeUrl", proxyContext);
			val.ServerRelativeUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "SiteLogoDescription":
			CheckBlockedSetProperty("SiteLogoDescription", proxyContext);
			val.SiteLogoDescription = DataConverter.ToString(node, proxyContext);
			break;
		case "SiteLogoUrl":
			CheckBlockedSetProperty("SiteLogoUrl", proxyContext);
			val.SiteLogoUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "SyndicationEnabled":
			CheckBlockedSetProperty("SyndicationEnabled", proxyContext);
			val.SyndicationEnabled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ThemedCssFolderUrl":
			CheckBlockedSetProperty("ThemedCssFolderUrl", proxyContext);
			val.ThemedCssFolderUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = DataConverter.ToString(node, proxyContext);
			break;
		case "TreeViewEnabled":
			CheckBlockedSetProperty("TreeViewEnabled", proxyContext);
			val.TreeViewEnabled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "UIVersion":
			CheckBlockedSetProperty("UIVersion", proxyContext);
			val.UIVersion = DataConverter.ToInt32(node, proxyContext);
			break;
		case "UIVersionConfigurationEnabled":
			CheckBlockedSetProperty("UIVersionConfigurationEnabled", proxyContext);
			val.UIVersionConfigurationEnabled = DataConverter.ToBoolean(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	private static SharingResult ShareObject_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text3 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag3 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		string text4 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 8);
		string text5 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 9);
		bool flag4 = DataConverter.ToBoolean(argument, proxyContext);
		return SPWeb.ShareObject(text, text2, text3, num, flag, flag2, flag3, text4, text5, flag4);
	}

	private static SharingResult ForwardObjectLink_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text3 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text4 = DataConverter.ToString(argument, proxyContext);
		return SPWeb.ForwardObjectLink(text, text2, text3, text4);
	}

	private static SharingResult UnshareObject_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPWeb.UnshareObject(text);
	}

	private static ObjectSharingSettings GetObjectSharingSettings_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return SPWeb.GetObjectSharingSettings(text, num, flag);
	}

	private static string CreateAnonymousLink_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return SPWeb.CreateAnonymousLink(text, flag);
	}

	private static string CreateAnonymousLinkWithExpiration_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return SPWeb.CreateAnonymousLink(text, flag, text2);
	}

	private static void DeleteAllAnonymousLinksForObject_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		SPWeb.DeleteAllAnonymousLinksForObject(text);
	}

	private static void DeleteAnonymousLinkForObject_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		SPWeb.DeleteAnonymousLinkForObject(text, flag, flag2);
	}

	private static string CreateOrganizationSharingLink_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return SPWeb.CreateOrganizationSharingLink(text, flag);
	}

	private static void DestroyOrganizationSharingLink_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		SPWeb.DestroyOrganizationSharingLink(text, flag, flag2);
	}

	private static SharingLinkKind GetSharingLinkKind_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPWeb.GetSharingLinkKind(text);
	}

	private static string GetWebUrlFromPageUrl_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPWeb.GetWebUrlFromPageUrl(text);
	}

	private static SPContextWebInformation GetContextWebInformation_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPWeb.GetContextWebInformation();
	}

	private static List<SPDocumentLibraryInformation> GetDocumentLibraries_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPWeb.GetDocumentLibraries(text);
	}

	private static List<SPDocumentLibraryInformation> GetDocumentAndMediaLibraries_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return SPWeb.GetDocumentAndMediaLibraries(text, flag);
	}

	private static SPDocumentLibraryInformation DefaultDocumentLibraryUrl_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPWeb.DefaultDocumentLibraryUrl(text);
	}

	private static string GetContextWebThemeData_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPWeb.GetContextWebThemeData();
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "ShareObject":
			isVoid = false;
			CheckBlockedMethod("ShareObject", proxyContext);
			return ShareObject_MethodProxy(xmlargs, proxyContext);
		case "ForwardObjectLink":
			isVoid = false;
			CheckBlockedMethod("ForwardObjectLink", proxyContext);
			return ForwardObjectLink_MethodProxy(xmlargs, proxyContext);
		case "UnshareObject":
			isVoid = false;
			CheckBlockedMethod("UnshareObject", proxyContext);
			return UnshareObject_MethodProxy(xmlargs, proxyContext);
		case "GetObjectSharingSettings":
			isVoid = false;
			CheckBlockedMethod("GetObjectSharingSettings", proxyContext);
			return GetObjectSharingSettings_MethodProxy(xmlargs, proxyContext);
		case "CreateAnonymousLink":
			isVoid = false;
			CheckBlockedMethod("CreateAnonymousLink", proxyContext);
			return CreateAnonymousLink_MethodProxy(xmlargs, proxyContext);
		case "CreateAnonymousLinkWithExpiration":
			isVoid = false;
			CheckBlockedMethod("CreateAnonymousLinkWithExpiration", proxyContext);
			return CreateAnonymousLinkWithExpiration_MethodProxy(xmlargs, proxyContext);
		case "DeleteAllAnonymousLinksForObject":
			isVoid = true;
			CheckBlockedMethod("DeleteAllAnonymousLinksForObject", proxyContext);
			DeleteAllAnonymousLinksForObject_MethodProxy(xmlargs, proxyContext);
			return null;
		case "DeleteAnonymousLinkForObject":
			isVoid = true;
			CheckBlockedMethod("DeleteAnonymousLinkForObject", proxyContext);
			DeleteAnonymousLinkForObject_MethodProxy(xmlargs, proxyContext);
			return null;
		case "CreateOrganizationSharingLink":
			isVoid = false;
			CheckBlockedMethod("CreateOrganizationSharingLink", proxyContext);
			return CreateOrganizationSharingLink_MethodProxy(xmlargs, proxyContext);
		case "DestroyOrganizationSharingLink":
			isVoid = true;
			CheckBlockedMethod("DestroyOrganizationSharingLink", proxyContext);
			DestroyOrganizationSharingLink_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetSharingLinkKind":
			isVoid = false;
			CheckBlockedMethod("GetSharingLinkKind", proxyContext);
			return GetSharingLinkKind_MethodProxy(xmlargs, proxyContext);
		case "GetWebUrlFromPageUrl":
			isVoid = false;
			CheckBlockedMethod("GetWebUrlFromPageUrl", proxyContext);
			return GetWebUrlFromPageUrl_MethodProxy(xmlargs, proxyContext);
		case "GetContextWebInformation":
			isVoid = false;
			CheckBlockedMethod("GetContextWebInformation", proxyContext);
			return GetContextWebInformation_MethodProxy(xmlargs, proxyContext);
		case "GetDocumentLibraries":
			isVoid = false;
			CheckBlockedMethod("GetDocumentLibraries", proxyContext);
			return GetDocumentLibraries_MethodProxy(xmlargs, proxyContext);
		case "GetDocumentAndMediaLibraries":
			isVoid = false;
			CheckBlockedMethod("GetDocumentAndMediaLibraries", proxyContext);
			return GetDocumentAndMediaLibraries_MethodProxy(xmlargs, proxyContext);
		case "DefaultDocumentLibraryUrl":
			isVoid = false;
			CheckBlockedMethod("DefaultDocumentLibraryUrl", proxyContext);
			return DefaultDocumentLibraryUrl_MethodProxy(xmlargs, proxyContext);
		case "GetContextWebThemeData":
			isVoid = false;
			CheckBlockedMethod("GetContextWebThemeData", proxyContext);
			return GetContextWebThemeData_MethodProxy(xmlargs, proxyContext);
		default:
			throw new ArgumentOutOfRangeException(methodName);
		}
	}

	protected override bool HasProperty(string propName, bool valueObject)
	{
		if (valueObject && Array.IndexOf(s_valueProperties, propName) >= 0)
		{
			return true;
		}
		if (!valueObject && Array.IndexOf(s_refProperties, propName) >= 0)
		{
			return true;
		}
		return base.HasProperty(propName, valueObject);
	}

	protected override bool ExcludeFromDefaultRetrieve(string propName)
	{
		if (Array.IndexOf(s_excludeFromDefaultRetrieveProperties, propName) >= 0)
		{
			return true;
		}
		return base.ExcludeFromDefaultRetrieve(propName);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		//IL_15c0: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPWeb val = (SPWeb)((target is SPWeb) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Activities":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Activities", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Activities, field.ObjectQuery, proxyContext);
			break;
		case "ActivityLogger":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActivityLogger", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ActivityLogger, field.ObjectQuery, proxyContext);
			break;
		case "Alerts":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Alerts", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Alerts, field.ObjectQuery, proxyContext);
			break;
		case "AllowAutomaticASPXPageIndexing":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowAutomaticASPXPageIndexing", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowAutomaticASPXPageIndexing, proxyContext);
			break;
		case "AllowCreateDeclarativeWorkflowForCurrentUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowCreateDeclarativeWorkflowForCurrentUser", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowCreateDeclarativeWorkflowForCurrentUser, proxyContext);
			break;
		case "AllowDesignerForCurrentUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowDesignerForCurrentUser", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowDesignerForCurrentUser, proxyContext);
			break;
		case "AllowMasterPageEditingForCurrentUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowMasterPageEditingForCurrentUser", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowMasterPageEditingForCurrentUser, proxyContext);
			break;
		case "AllowRevertFromTemplateForCurrentUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowRevertFromTemplateForCurrentUser", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowRevertFromTemplateForCurrentUser, proxyContext);
			break;
		case "AllowRssFeeds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowRssFeeds", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowRssFeeds, proxyContext);
			break;
		case "AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser, proxyContext);
			break;
		case "AllowSavePublishDeclarativeWorkflowForCurrentUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowSavePublishDeclarativeWorkflowForCurrentUser", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowSavePublishDeclarativeWorkflowForCurrentUser, proxyContext);
			break;
		case "AllProperties":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllProperties", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.AllProperties_Client, field.ObjectQuery, proxyContext);
			break;
		case "AlternateCssUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AlternateCssUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AlternateCssUrl, proxyContext);
			break;
		case "AppInstanceId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AppInstanceId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.AppInstanceId, proxyContext);
			break;
		case "AppTiles":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AppTiles", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.AppTiles, field.ObjectQuery, proxyContext);
			break;
		case "AssociatedMemberGroup":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AssociatedMemberGroup", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.AssociatedMemberGroup, field.ObjectQuery, proxyContext);
			break;
		case "AssociatedOwnerGroup":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AssociatedOwnerGroup", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.AssociatedOwnerGroup, field.ObjectQuery, proxyContext);
			break;
		case "AssociatedVisitorGroup":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AssociatedVisitorGroup", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.AssociatedVisitorGroup, field.ObjectQuery, proxyContext);
			break;
		case "Author":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Author", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Author, field.ObjectQuery, proxyContext);
			break;
		case "AvailableContentTypes":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AvailableContentTypes", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.AvailableContentTypes, field.ObjectQuery, proxyContext);
			break;
		case "AvailableFields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AvailableFields", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.AvailableFields, field.ObjectQuery, proxyContext);
			break;
		case "BingMapsInformation":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BingMapsInformation", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.BingMapsInformation, field.ObjectQuery, proxyContext);
			break;
		case "ClientWebParts":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ClientWebParts", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ClientWebParts, field.ObjectQuery, proxyContext);
			break;
		case "CommentsOnSitePagesDisabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CommentsOnSitePagesDisabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CommentsOnSitePagesDisabled, proxyContext);
			break;
		case "Configuration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Configuration", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, val.Configuration, proxyContext);
			break;
		case "ContainsConfidentialInfo":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ContainsConfidentialInfo", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ContainsConfidentialInfo, proxyContext);
			break;
		case "ContentTypes":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ContentTypes", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ContentTypes, field.ObjectQuery, proxyContext);
			break;
		case "Created":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Created", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.Created, proxyContext);
			break;
		case "CurrentChangeToken":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrentChangeToken", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPChangeToken>(writer, val.CurrentChangeToken, proxyContext);
			break;
		case "CurrentUser":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CurrentUser", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.CurrentUser, field.ObjectQuery, proxyContext);
			break;
		case "CustomMasterUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomMasterUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.CustomMasterUrl, proxyContext);
			break;
		case "DataLeakagePreventionStatusInfo":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DataLeakagePreventionStatusInfo", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.DataLeakagePreventionStatusInfo, field.ObjectQuery, proxyContext);
			break;
		case "DepartmentData":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DepartmentData", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DepartmentData, proxyContext);
			break;
		case "Description":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Description", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Description, proxyContext);
			break;
		case "DescriptionResource":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DescriptionResource", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.DescriptionResource, field.ObjectQuery, proxyContext);
			break;
		case "DesignerDownloadUrlForCurrentUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DesignerDownloadUrlForCurrentUser", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DesignerDownloadUrlForCurrentUser, proxyContext);
			break;
		case "DesignPackageId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DesignPackageId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.DesignPackageId, proxyContext);
			break;
		case "DisableAppViews":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DisableAppViews", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.DisableAppViews, proxyContext);
			break;
		case "DisableFlows":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DisableFlows", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.DisableFlows, proxyContext);
			break;
		case "DocumentLibraryCalloutOfficeWebAppPreviewersDisabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DocumentLibraryCalloutOfficeWebAppPreviewersDisabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.DocumentLibraryCalloutOfficeWebAppPreviewersDisabled, proxyContext);
			break;
		case "EffectiveBasePermissions":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EffectiveBasePermissions", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPBasePermissions_Client>(writer, val.EffectiveBasePermissions_Client, proxyContext);
			break;
		case "EnableMinimalDownload":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnableMinimalDownload", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.EnableMinimalDownload, proxyContext);
			break;
		case "EventReceivers":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EventReceivers", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.EventReceivers, field.ObjectQuery, proxyContext);
			break;
		case "ExcludeFromOfflineClient":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExcludeFromOfflineClient", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ExcludeFromOfflineClient, proxyContext);
			break;
		case "Features":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Features", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Features, field.ObjectQuery, proxyContext);
			break;
		case "Fields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Fields", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Fields, field.ObjectQuery, proxyContext);
			break;
		case "Folders":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Folders", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Folders, field.ObjectQuery, proxyContext);
			break;
		case "HeaderEmphasis":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HeaderEmphasis", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPVariantThemeType>(writer, val.HeaderEmphasis, proxyContext);
			break;
		case "HorizontalQuickLaunch":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HorizontalQuickLaunch", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.HorizontalQuickLaunch, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.ID, proxyContext);
			break;
		case "IsMultilingual":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsMultilingual", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsMultilingual, proxyContext);
			break;
		case "Language":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Language", proxyContext);
			flag = true;
			DataConverter.WriteUInt32(writer, val.Language, proxyContext);
			break;
		case "LastItemModifiedDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LastItemModifiedDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.LastItemModifiedDate, proxyContext);
			break;
		case "LastItemUserModifiedDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LastItemUserModifiedDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.LastItemUserModifiedDate, proxyContext);
			break;
		case "Lists":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Lists", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Lists_Client, field.ObjectQuery, proxyContext);
			break;
		case "ListTemplates":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListTemplates", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ListTemplates, field.ObjectQuery, proxyContext);
			break;
		case "MasterUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MasterUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.MasterUrl, proxyContext);
			break;
		case "MembersCanShare":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MembersCanShare", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.MembersCanShare, proxyContext);
			break;
		case "Navigation":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Navigation", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Navigation, field.ObjectQuery, proxyContext);
			break;
		case "NoCrawl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NoCrawl", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.NoCrawl, proxyContext);
			break;
		case "NotificationsInOneDriveForBusinessEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NotificationsInOneDriveForBusinessEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.NotificationsInOneDriveForBusinessEnabled, proxyContext);
			break;
		case "NotificationsInSharePointEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NotificationsInSharePointEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.NotificationsInSharePointEnabled, proxyContext);
			break;
		case "OneDriveSharedItems":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OneDriveSharedItems", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.OneDriveSharedItems, field.ObjectQuery, proxyContext);
			break;
		case "OverwriteTranslationsOnChange":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OverwriteTranslationsOnChange", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.OverwriteTranslationsOnChange, proxyContext);
			break;
		case "ParentWeb":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ParentWeb", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ParentWeb_Client, field.ObjectQuery, proxyContext);
			break;
		case "ResourcePath":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ResourcePath", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.Path, proxyContext);
			break;
		case "PreviewFeaturesEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PreviewFeaturesEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.PreviewFeaturesEnabled, proxyContext);
			break;
		case "PushNotificationSubscribers":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PushNotificationSubscribers", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.PushNotificationSubscribers, field.ObjectQuery, proxyContext);
			break;
		case "QuickLaunchEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("QuickLaunchEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.QuickLaunchEnabled, proxyContext);
			break;
		case "RecycleBin":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RecycleBin", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.RecycleBin, field.ObjectQuery, proxyContext);
			break;
		case "RecycleBinEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RecycleBinEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.RecycleBinEnabled, proxyContext);
			break;
		case "RegionalSettings":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegionalSettings", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.RegionalSettings, field.ObjectQuery, proxyContext);
			break;
		case "RequestAccessEmail":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RequestAccessEmail", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.RequestAccessEmail, proxyContext);
			break;
		case "RoleDefinitions":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RoleDefinitions", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.RoleDefinitions, field.ObjectQuery, proxyContext);
			break;
		case "RootFolder":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RootFolder", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.RootFolder, field.ObjectQuery, proxyContext);
			break;
		case "SaveSiteAsTemplateEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SaveSiteAsTemplateEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.SaveSiteAsTemplateEnabled, proxyContext);
			break;
		case "ServerRelativePath":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ServerRelativePath", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.ServerRelativePath, proxyContext);
			break;
		case "ServerRelativeUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ServerRelativeUrl, proxyContext);
			break;
		case "ShowUrlStructureForCurrentUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShowUrlStructureForCurrentUser", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ShowUrlStructureForCurrentUser, proxyContext);
			break;
		case "SiteCollectionAppCatalog":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteCollectionAppCatalog", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.SiteCollectionAppCatalog, field.ObjectQuery, proxyContext);
			break;
		case "SiteGroups":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteGroups", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.SiteGroups, field.ObjectQuery, proxyContext);
			break;
		case "SiteLogoDescription":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteLogoDescription", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SiteLogoDescription, proxyContext);
			break;
		case "SiteLogoUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteLogoUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SiteLogoUrl, proxyContext);
			break;
		case "SiteUserInfoList":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteUserInfoList", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.SiteUserInfoList, field.ObjectQuery, proxyContext);
			break;
		case "SiteUsers":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteUsers", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.SiteUsers, field.ObjectQuery, proxyContext);
			break;
		case "SupportedUILanguageIds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SupportedUILanguageIds", proxyContext);
			flag = true;
			DataConverter.WriteAsJsonArray(writer, val.SupportedUILanguageIds, proxyContext);
			break;
		case "SyndicationEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SyndicationEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.SyndicationEnabled, proxyContext);
			break;
		case "TenantAppCatalog":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TenantAppCatalog", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.TenantAppCatalog, field.ObjectQuery, proxyContext);
			break;
		case "TenantTagPolicyEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TenantTagPolicyEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.TenantTagPolicyEnabled, proxyContext);
			break;
		case "ThemeData":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ThemeData", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ThemeData, proxyContext);
			break;
		case "ThemedCssFolderUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ThemedCssFolderUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ThemedCssFolderUrl, proxyContext);
			break;
		case "ThemeInfo":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ThemeInfo", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ThemeInfo, field.ObjectQuery, proxyContext);
			break;
		case "ThirdPartyMdmEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ThirdPartyMdmEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ThirdPartyMdmEnabled, proxyContext);
			break;
		case "Title":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Title", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Title, proxyContext);
			break;
		case "TitleResource":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TitleResource", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.TitleResource, field.ObjectQuery, proxyContext);
			break;
		case "TreeViewEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TreeViewEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.TreeViewEnabled, proxyContext);
			break;
		case "UIVersion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UIVersion", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.UIVersion, proxyContext);
			break;
		case "UIVersionConfigurationEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UIVersionConfigurationEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.UIVersionConfigurationEnabled, proxyContext);
			break;
		case "Url":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Url", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Url, proxyContext);
			break;
		case "UserCustomActions":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UserCustomActions", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.UserCustomActions, field.ObjectQuery, proxyContext);
			break;
		case "Webs":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Webs", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Webs, field.ObjectQuery, proxyContext);
			break;
		case "WebInfos":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebInfos", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Webs_Client, field.ObjectQuery, proxyContext);
			break;
		case "WebTemplate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebTemplate", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.WebTemplate, proxyContext);
			break;
		case "WelcomePage":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WelcomePage", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.WelcomePage, proxyContext);
			break;
		case "WorkflowAssociations":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkflowAssociations", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.WorkflowAssociations, field.ObjectQuery, proxyContext);
			break;
		case "WorkflowTemplates":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkflowTemplates", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.WorkflowTemplates, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		SPWeb val = (SPWeb)((target is SPWeb) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AllowRssFeeds", proxyContext);
			writer.WriteName("AllowRssFeeds");
			proxyContext.BeginPerformanceMarker("AllowRssFeeds");
			DataConverter.WriteBoolean(writer, val.AllowRssFeeds, proxyContext);
			proxyContext.EndPerformanceMarker("AllowRssFeeds");
			CheckBlockedGetProperty("AlternateCssUrl", proxyContext);
			writer.WriteName("AlternateCssUrl");
			proxyContext.BeginPerformanceMarker("AlternateCssUrl");
			DataConverter.WriteString(writer, val.AlternateCssUrl, proxyContext);
			proxyContext.EndPerformanceMarker("AlternateCssUrl");
			CheckBlockedGetProperty("AppInstanceId", proxyContext);
			writer.WriteName("AppInstanceId");
			proxyContext.BeginPerformanceMarker("AppInstanceId");
			DataConverter.WriteGuid(writer, val.AppInstanceId, proxyContext);
			proxyContext.EndPerformanceMarker("AppInstanceId");
			CheckBlockedGetProperty("Configuration", proxyContext);
			writer.WriteName("Configuration");
			proxyContext.BeginPerformanceMarker("Configuration");
			DataConverter.WriteInt16(writer, val.Configuration, proxyContext);
			proxyContext.EndPerformanceMarker("Configuration");
			CheckBlockedGetProperty("Created", proxyContext);
			writer.WriteName("Created");
			proxyContext.BeginPerformanceMarker("Created");
			DataConverter.WriteDateTime(writer, val.Created, proxyContext);
			proxyContext.EndPerformanceMarker("Created");
			CheckBlockedGetProperty("CurrentChangeToken", proxyContext);
			writer.WriteName("CurrentChangeToken");
			proxyContext.BeginPerformanceMarker("CurrentChangeToken");
			DataConverter.WriteAsJson<SPChangeToken>(writer, val.CurrentChangeToken, proxyContext);
			proxyContext.EndPerformanceMarker("CurrentChangeToken");
			CheckBlockedGetProperty("CustomMasterUrl", proxyContext);
			writer.WriteName("CustomMasterUrl");
			proxyContext.BeginPerformanceMarker("CustomMasterUrl");
			DataConverter.WriteString(writer, val.CustomMasterUrl, proxyContext);
			proxyContext.EndPerformanceMarker("CustomMasterUrl");
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("DesignPackageId", proxyContext);
			writer.WriteName("DesignPackageId");
			proxyContext.BeginPerformanceMarker("DesignPackageId");
			DataConverter.WriteGuid(writer, val.DesignPackageId, proxyContext);
			proxyContext.EndPerformanceMarker("DesignPackageId");
			CheckBlockedGetProperty("DocumentLibraryCalloutOfficeWebAppPreviewersDisabled", proxyContext);
			writer.WriteName("DocumentLibraryCalloutOfficeWebAppPreviewersDisabled");
			proxyContext.BeginPerformanceMarker("DocumentLibraryCalloutOfficeWebAppPreviewersDisabled");
			DataConverter.WriteBoolean(writer, val.DocumentLibraryCalloutOfficeWebAppPreviewersDisabled, proxyContext);
			proxyContext.EndPerformanceMarker("DocumentLibraryCalloutOfficeWebAppPreviewersDisabled");
			CheckBlockedGetProperty("EnableMinimalDownload", proxyContext);
			writer.WriteName("EnableMinimalDownload");
			proxyContext.BeginPerformanceMarker("EnableMinimalDownload");
			DataConverter.WriteBoolean(writer, val.EnableMinimalDownload, proxyContext);
			proxyContext.EndPerformanceMarker("EnableMinimalDownload");
			CheckBlockedGetProperty("HeaderEmphasis", proxyContext);
			writer.WriteName("HeaderEmphasis");
			proxyContext.BeginPerformanceMarker("HeaderEmphasis");
			DataConverter.WriteEnum<SPVariantThemeType>(writer, val.HeaderEmphasis, proxyContext);
			proxyContext.EndPerformanceMarker("HeaderEmphasis");
			CheckBlockedGetProperty("HorizontalQuickLaunch", proxyContext);
			writer.WriteName("HorizontalQuickLaunch");
			proxyContext.BeginPerformanceMarker("HorizontalQuickLaunch");
			DataConverter.WriteBoolean(writer, val.HorizontalQuickLaunch, proxyContext);
			proxyContext.EndPerformanceMarker("HorizontalQuickLaunch");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, val.ID, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("IsMultilingual", proxyContext);
			writer.WriteName("IsMultilingual");
			proxyContext.BeginPerformanceMarker("IsMultilingual");
			DataConverter.WriteBoolean(writer, val.IsMultilingual, proxyContext);
			proxyContext.EndPerformanceMarker("IsMultilingual");
			CheckBlockedGetProperty("Language", proxyContext);
			writer.WriteName("Language");
			proxyContext.BeginPerformanceMarker("Language");
			DataConverter.WriteUInt32(writer, val.Language, proxyContext);
			proxyContext.EndPerformanceMarker("Language");
			CheckBlockedGetProperty("LastItemModifiedDate", proxyContext);
			writer.WriteName("LastItemModifiedDate");
			proxyContext.BeginPerformanceMarker("LastItemModifiedDate");
			DataConverter.WriteDateTime(writer, val.LastItemModifiedDate, proxyContext);
			proxyContext.EndPerformanceMarker("LastItemModifiedDate");
			CheckBlockedGetProperty("LastItemUserModifiedDate", proxyContext);
			writer.WriteName("LastItemUserModifiedDate");
			proxyContext.BeginPerformanceMarker("LastItemUserModifiedDate");
			DataConverter.WriteDateTime(writer, val.LastItemUserModifiedDate, proxyContext);
			proxyContext.EndPerformanceMarker("LastItemUserModifiedDate");
			CheckBlockedGetProperty("MasterUrl", proxyContext);
			writer.WriteName("MasterUrl");
			proxyContext.BeginPerformanceMarker("MasterUrl");
			DataConverter.WriteString(writer, val.MasterUrl, proxyContext);
			proxyContext.EndPerformanceMarker("MasterUrl");
			CheckBlockedGetProperty("NoCrawl", proxyContext);
			writer.WriteName("NoCrawl");
			proxyContext.BeginPerformanceMarker("NoCrawl");
			DataConverter.WriteBoolean(writer, val.NoCrawl, proxyContext);
			proxyContext.EndPerformanceMarker("NoCrawl");
			CheckBlockedGetProperty("OverwriteTranslationsOnChange", proxyContext);
			writer.WriteName("OverwriteTranslationsOnChange");
			proxyContext.BeginPerformanceMarker("OverwriteTranslationsOnChange");
			DataConverter.WriteBoolean(writer, val.OverwriteTranslationsOnChange, proxyContext);
			proxyContext.EndPerformanceMarker("OverwriteTranslationsOnChange");
			CheckBlockedGetProperty("ResourcePath", proxyContext);
			writer.WriteName("ResourcePath");
			proxyContext.BeginPerformanceMarker("ResourcePath");
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.Path, proxyContext);
			proxyContext.EndPerformanceMarker("ResourcePath");
			CheckBlockedGetProperty("QuickLaunchEnabled", proxyContext);
			writer.WriteName("QuickLaunchEnabled");
			proxyContext.BeginPerformanceMarker("QuickLaunchEnabled");
			DataConverter.WriteBoolean(writer, val.QuickLaunchEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("QuickLaunchEnabled");
			CheckBlockedGetProperty("RecycleBinEnabled", proxyContext);
			writer.WriteName("RecycleBinEnabled");
			proxyContext.BeginPerformanceMarker("RecycleBinEnabled");
			DataConverter.WriteBoolean(writer, val.RecycleBinEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("RecycleBinEnabled");
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			writer.WriteName("ServerRelativeUrl");
			proxyContext.BeginPerformanceMarker("ServerRelativeUrl");
			DataConverter.WriteString(writer, val.ServerRelativeUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRelativeUrl");
			CheckBlockedGetProperty("SiteLogoUrl", proxyContext);
			writer.WriteName("SiteLogoUrl");
			proxyContext.BeginPerformanceMarker("SiteLogoUrl");
			DataConverter.WriteString(writer, val.SiteLogoUrl, proxyContext);
			proxyContext.EndPerformanceMarker("SiteLogoUrl");
			CheckBlockedGetProperty("SyndicationEnabled", proxyContext);
			writer.WriteName("SyndicationEnabled");
			proxyContext.BeginPerformanceMarker("SyndicationEnabled");
			DataConverter.WriteBoolean(writer, val.SyndicationEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("SyndicationEnabled");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
			CheckBlockedGetProperty("TreeViewEnabled", proxyContext);
			writer.WriteName("TreeViewEnabled");
			proxyContext.BeginPerformanceMarker("TreeViewEnabled");
			DataConverter.WriteBoolean(writer, val.TreeViewEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("TreeViewEnabled");
			CheckBlockedGetProperty("UIVersion", proxyContext);
			writer.WriteName("UIVersion");
			proxyContext.BeginPerformanceMarker("UIVersion");
			DataConverter.WriteInt32(writer, val.UIVersion, proxyContext);
			proxyContext.EndPerformanceMarker("UIVersion");
			CheckBlockedGetProperty("UIVersionConfigurationEnabled", proxyContext);
			writer.WriteName("UIVersionConfigurationEnabled");
			proxyContext.BeginPerformanceMarker("UIVersionConfigurationEnabled");
			DataConverter.WriteBoolean(writer, val.UIVersionConfigurationEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("UIVersionConfigurationEnabled");
			CheckBlockedGetProperty("Url", proxyContext);
			writer.WriteName("Url");
			proxyContext.BeginPerformanceMarker("Url");
			DataConverter.WriteString(writer, val.Url, proxyContext);
			proxyContext.EndPerformanceMarker("Url");
			CheckBlockedGetProperty("WebTemplate", proxyContext);
			writer.WriteName("WebTemplate");
			proxyContext.BeginPerformanceMarker("WebTemplate");
			DataConverter.WriteString(writer, val.WebTemplate, proxyContext);
			proxyContext.EndPerformanceMarker("WebTemplate");
			CheckBlockedGetProperty("WelcomePage", proxyContext);
			writer.WriteName("WelcomePage");
			proxyContext.BeginPerformanceMarker("WelcomePage");
			DataConverter.WriteString(writer, val.WelcomePage, proxyContext);
			proxyContext.EndPerformanceMarker("WelcomePage");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPWeb val = (SPWeb)((target is SPWeb) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPWeb val = (SPWeb)((target is SPWeb) ? target : null);
		if (val == null)
		{
			return null;
		}
		return SPObjectUrlPath.GetUrlPath(val);
	}

	protected override bool IsMethodBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsMethodBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsMethodBlocked(name, proxyContext);
	}

	protected override bool IsGetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsGetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsGetPropertyBlocked(name, proxyContext);
	}

	protected override bool IsSetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsSetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsSetPropertyBlocked(name, proxyContext);
	}

	private static bool DoesUserHavePermissions_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPBasePermissions_Client val = argument.ConvertTo<SPBasePermissions_Client>();
		return target.DoesUserHavePermissions_Client(val);
	}

	private static SPBasePermissions_Client GetUserEffectivePermissions_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetUserEffectivePermissions_Client(text);
	}

	private static void ResetRoleInheritance_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		((SPSecurableObject)target).ResetRoleInheritance();
	}

	private static void BreakRoleInheritance_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag2 = argument.ConvertTo<bool>();
		((SPSecurableObject)target).BreakRoleInheritance(flag, flag2);
	}

	private static void CreateDefaultAssociatedGroups_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text3 = argument.ConvertTo<string>();
		target.CreateDefaultAssociatedGroups(text, text2, text3);
	}

	private static SPPushNotificationSubscriber RegisterPushNotificationSubscriber_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		return target.RegisterPushNotificationSubscriber(guid, text);
	}

	private static void UnregisterPushNotificationSubscriber_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		target.UnregisterPushNotificationSubscriber(guid);
	}

	private static SPPushNotificationSubscriberCollection GetPushNotificationSubscribersByArgs_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetPushNotificationSubscribersByArgs(text);
	}

	private static SPPushNotificationSubscriberCollection GetPushNotificationSubscribersByUser_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetPushNotificationSubscribersByUser(text);
	}

	private static bool DoesPushNotificationSubscriberExist_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.DoesPushNotificationSubscriberExist(guid);
	}

	private static SPPushNotificationSubscriber GetPushNotificationSubscriber_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.GetPushNotificationSubscriber(guid);
	}

	private static SPUser GetUserById_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		return target.GetUserById(num);
	}

	private static IEnumerable<SPClientSideComponentQueryResult> GetClientSideComponentsById_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid[] array = argument.ConvertTo<Guid[]>();
		return target.GetClientSideComponentsById(array);
	}

	private static IEnumerable<SPClientSideComponentQueryResult> GetClientSideComponents_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPClientSideComponentIdentifier[] array = argument.ConvertTo<SPClientSideComponentIdentifier[]>();
		return target.GetClientSideComponents(array);
	}

	private static IList<SPClientSideComponentQueryResult> GetClientSideWebParts_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = argument.ConvertTo<bool>();
		return target.GetClientSideWebParts(flag);
	}

	private static StorageEntity GetStorageEntity_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetStorageEntity(text);
	}

	private static void SetStorageEntity_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text3 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text4 = argument.ConvertTo<string>();
		target.SetStorageEntity(text, text2, text3, text4);
	}

	private static void RemoveStorageEntity_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.RemoveStorageEntity(text);
	}

	private static SharingLinkData GetSharingLinkData_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetSharingLinkData(text);
	}

	private static string MapToIcon_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		IconSize val = argument.ConvertTo<IconSize>();
		return target.MapToIcon(text, text2, val);
	}

	private static SPListTemplateCollection GetCustomListTemplates_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetCustomListTemplates();
	}

	private static SPWebTemplateCollection GetAvailableWebTemplates_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		uint num = argument.ConvertTo<uint>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		return target.GetAvailableWebTemplates(num, flag);
	}

	private static SPList GetCatalog_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		return target.GetCatalog_Client(num);
	}

	private static SPRecycleBinItemCollection GetRecycleBinItems_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPRecycleBinOrderBy val = argument.ConvertTo<SPRecycleBinOrderBy>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		SPRecycleBinItemState val2 = argument.ConvertTo<SPRecycleBinItemState>();
		return target.GetRecycleBinItems_Client(text, num, flag, val, val2);
	}

	private static SPRecycleBinItemCollection GetRecycleBinItemsByQueryInfo_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPRecycleBinQueryInformation val = argument.ConvertTo<SPRecycleBinQueryInformation>();
		return target.GetRecycleBinItemsByQueryInfo_Client(val);
	}

	private static SPChangeCollection GetChanges_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPChangeQuery val = argument.ConvertTo<SPChangeQuery>();
		return target.GetChanges(val);
	}

	private static SPFile GetFileById_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.GetFile(guid);
	}

	private static SPFolder GetFolderById_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.GetFolder(guid);
	}

	private static SPFile GetFileByLinkingUrl_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetFileByLinkingUrl(text);
	}

	private static SPFile GetFileByGuestUrl_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetFileByGuestUrl(text);
	}

	private static SPFile GetFileByGuestUrlEnsureAccess_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		return target.GetFileByGuestUrl(text, flag);
	}

	private static SPFile GetFileByGuestUrlExtended_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SharingLinkAccessRequest val = argument.ConvertTo<SharingLinkAccessRequest>();
		return target.GetFileByGuestUrlExtended(text, val);
	}

	private static SPFile GetFileByWOPIFrameUrl_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetFileByWOPIFrameUrl(text);
	}

	private static SPFile GetFileByUrl_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetFileByUrl(text);
	}

	private static SPFolder GetFolderByServerRelativeUrl_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetFolderByServerRelativeUrl_Client(text);
	}

	private static SPFolder GetFolderByServerRelativePath_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		return target.GetFolderByServerRelativePath_Client(val);
	}

	private static SPFolder GetFolderByGuestUrl_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		return target.GetFolderByGuestUrl(text, flag);
	}

	private static SPFolder GetFolderByGuestUrlExtended_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SharingLinkAccessRequest val = argument.ConvertTo<SharingLinkAccessRequest>();
		return target.GetFolderByGuestUrlExtended(text, val);
	}

	private static SPList GetList_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetList(text);
	}

	private static SPList GetListUsingPath_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		return target.GetList(val);
	}

	private static SPListItem GetListItem_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetListItem(text);
	}

	private static SPListItem GetListItemUsingPath_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		return target.GetListItem(val);
	}

	private static SPListItem GetListItemByResourceId_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetListItemByResourceId(text);
	}

	private static Entity GetEntity_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		return target.GetEntity_Client(text, text2);
	}

	private static SPAppBdcCatalog GetAppBdcCatalogForAppInstance_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.GetAppBdcCatalogForAppInstance(guid);
	}

	private static SPAppBdcCatalog GetAppBdcCatalog_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetAppBdcCatalog();
	}

	private static SPWebCollection GetSubwebsForCurrentUser_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPSubwebQuery val = argument.ConvertTo<SPSubwebQuery>();
		return target.GetSubwebsForCurrentUser(val);
	}

	private static SPWebInformationCollection GetSubwebsFilteredForCurrentUser_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		short num2 = argument.ConvertTo<short>();
		return target.GetSubwebsForCurrentUser_Rest(num, num2);
	}

	private static Stream GetOnePageContextAsStream_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetOnePageContextAsStream();
	}

	private static void ApplyWebTemplate_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.ApplyWebTemplate(text);
	}

	private static void DeleteObject_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static void Update_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static SPView GetViewFromUrl_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetViewFromUrl(text);
	}

	private static SPView GetViewFromPath_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		return target.GetViewFromPath(val);
	}

	private static SPFile GetFileByServerRelativeUrl_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetFileByServerRelativeUrl_Client(text);
	}

	private static SPFile GetFileByServerRelativePath_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		return target.GetFileByServerRelativePath_Client(val);
	}

	private static SPList DefaultDocumentLibrary_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.DefaultDocumentLibrary();
	}

	private static string GetRegionalDateTimeSchema_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.DateTimeSchema();
	}

	private static string ParseDateTime_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num2 = argument.ConvertTo<int>();
		return target.ParseDateTime(text, num, num2);
	}

	private static void IncrementSiteClientTag_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.IncrementSiteClientTag();
	}

	private static SPAppInstance GetAppInstanceById_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.GetAppInstanceById(guid);
	}

	private static IList<SPAppInstance> GetAppInstancesByProductId_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.GetAppInstancesByProductId(guid);
	}

	private static SPAppInstance LoadAndInstallAppInSpecifiedLocale_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = argument.ConvertTo<Stream>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		return target.LoadAndInstallAppInSpecifiedLocale(stream, num);
	}

	private static SPAppInstance LoadApp_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = argument.ConvertTo<Stream>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		return target.LoadApp(stream, num);
	}

	private static SPAppInstance LoadAndInstallApp_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = argument.ConvertTo<Stream>();
		return target.LoadAndInstallApp(stream);
	}

	private static void AddSupportedUILanguage_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		target.AddSupportedUILanguage_Client(num);
	}

	private static void RemoveSupportedUILanguage_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		target.RemoveSupportedUILanguage_Client(num);
	}

	private static string ProcessExternalNotification_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = argument.ConvertTo<Stream>();
		return target.ProcessExternalNotification(stream);
	}

	private static Stream ExecuteRemoteLOB_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = argument.ConvertTo<Stream>();
		return target.ExecuteRemoteLOB(stream);
	}

	private static SPUser EnsureUser_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.EnsureUser(text);
	}

	private static string HubSiteData_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = argument.ConvertTo<bool>();
		return target.HubSiteData(flag);
	}

	private static void SyncHubSiteTheme_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.SyncHubSiteTheme();
	}

	private static void ApplyTheme_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text3 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag = argument.ConvertTo<bool>();
		target.ApplyTheme(text, text2, text3, flag);
	}

	private static SPList GetNewsList_MethodProxy(SPWeb target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = argument.ConvertTo<bool>();
		return target.GetNewsList(flag);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWeb val = (SPWeb)((target is SPWeb) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "DoesUserHavePermissions":
			isVoid = false;
			CheckBlockedMethod("DoesUserHavePermissions", proxyContext);
			return DoesUserHavePermissions_MethodProxy(val, xmlargs, proxyContext);
		case "GetUserEffectivePermissions":
			isVoid = false;
			CheckBlockedMethod("GetUserEffectivePermissions", proxyContext);
			return GetUserEffectivePermissions_MethodProxy(val, xmlargs, proxyContext);
		case "ResetRoleInheritance":
			isVoid = true;
			CheckBlockedMethod("ResetRoleInheritance", proxyContext);
			ResetRoleInheritance_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "BreakRoleInheritance":
			isVoid = true;
			CheckBlockedMethod("BreakRoleInheritance", proxyContext);
			BreakRoleInheritance_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CreateDefaultAssociatedGroups":
			isVoid = true;
			CheckBlockedMethod("CreateDefaultAssociatedGroups", proxyContext);
			CreateDefaultAssociatedGroups_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RegisterPushNotificationSubscriber":
			isVoid = false;
			CheckBlockedMethod("RegisterPushNotificationSubscriber", proxyContext);
			return RegisterPushNotificationSubscriber_MethodProxy(val, xmlargs, proxyContext);
		case "UnregisterPushNotificationSubscriber":
			isVoid = true;
			CheckBlockedMethod("UnregisterPushNotificationSubscriber", proxyContext);
			UnregisterPushNotificationSubscriber_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetPushNotificationSubscribersByArgs":
			isVoid = false;
			CheckBlockedMethod("GetPushNotificationSubscribersByArgs", proxyContext);
			return GetPushNotificationSubscribersByArgs_MethodProxy(val, xmlargs, proxyContext);
		case "GetPushNotificationSubscribersByUser":
			isVoid = false;
			CheckBlockedMethod("GetPushNotificationSubscribersByUser", proxyContext);
			return GetPushNotificationSubscribersByUser_MethodProxy(val, xmlargs, proxyContext);
		case "DoesPushNotificationSubscriberExist":
			isVoid = false;
			CheckBlockedMethod("DoesPushNotificationSubscriberExist", proxyContext);
			return DoesPushNotificationSubscriberExist_MethodProxy(val, xmlargs, proxyContext);
		case "GetPushNotificationSubscriber":
			isVoid = false;
			CheckBlockedMethod("GetPushNotificationSubscriber", proxyContext);
			return GetPushNotificationSubscriber_MethodProxy(val, xmlargs, proxyContext);
		case "GetUserById":
			isVoid = false;
			CheckBlockedMethod("GetUserById", proxyContext);
			return GetUserById_MethodProxy(val, xmlargs, proxyContext);
		case "GetClientSideComponentsById":
			isVoid = false;
			CheckBlockedMethod("GetClientSideComponentsById", proxyContext);
			return GetClientSideComponentsById_MethodProxy(val, xmlargs, proxyContext);
		case "GetClientSideComponents":
			isVoid = false;
			CheckBlockedMethod("GetClientSideComponents", proxyContext);
			return GetClientSideComponents_MethodProxy(val, xmlargs, proxyContext);
		case "GetClientSideWebParts":
			isVoid = false;
			CheckBlockedMethod("GetClientSideWebParts", proxyContext);
			return GetClientSideWebParts_MethodProxy(val, xmlargs, proxyContext);
		case "GetStorageEntity":
			isVoid = false;
			CheckBlockedMethod("GetStorageEntity", proxyContext);
			return GetStorageEntity_MethodProxy(val, xmlargs, proxyContext);
		case "SetStorageEntity":
			isVoid = true;
			CheckBlockedMethod("SetStorageEntity", proxyContext);
			SetStorageEntity_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RemoveStorageEntity":
			isVoid = true;
			CheckBlockedMethod("RemoveStorageEntity", proxyContext);
			RemoveStorageEntity_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetSharingLinkData":
			isVoid = false;
			CheckBlockedMethod("GetSharingLinkData", proxyContext);
			return GetSharingLinkData_MethodProxy(val, xmlargs, proxyContext);
		case "MapToIcon":
			isVoid = false;
			CheckBlockedMethod("MapToIcon", proxyContext);
			return MapToIcon_MethodProxy(val, xmlargs, proxyContext);
		case "GetCustomListTemplates":
			isVoid = false;
			CheckBlockedMethod("GetCustomListTemplates", proxyContext);
			return GetCustomListTemplates_MethodProxy(val, xmlargs, proxyContext);
		case "GetAvailableWebTemplates":
			isVoid = false;
			CheckBlockedMethod("GetAvailableWebTemplates", proxyContext);
			return GetAvailableWebTemplates_MethodProxy(val, xmlargs, proxyContext);
		case "GetCatalog":
			isVoid = false;
			CheckBlockedMethod("GetCatalog", proxyContext);
			return GetCatalog_MethodProxy(val, xmlargs, proxyContext);
		case "GetRecycleBinItems":
			isVoid = false;
			CheckBlockedMethod("GetRecycleBinItems", proxyContext);
			return GetRecycleBinItems_MethodProxy(val, xmlargs, proxyContext);
		case "GetRecycleBinItemsByQueryInfo":
			isVoid = false;
			CheckBlockedMethod("GetRecycleBinItemsByQueryInfo", proxyContext);
			return GetRecycleBinItemsByQueryInfo_MethodProxy(val, xmlargs, proxyContext);
		case "GetChanges":
			isVoid = false;
			CheckBlockedMethod("GetChanges", proxyContext);
			return GetChanges_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileById":
			isVoid = false;
			CheckBlockedMethod("GetFileById", proxyContext);
			return GetFileById_MethodProxy(val, xmlargs, proxyContext);
		case "GetFolderById":
			isVoid = false;
			CheckBlockedMethod("GetFolderById", proxyContext);
			return GetFolderById_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByLinkingUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileByLinkingUrl", proxyContext);
			return GetFileByLinkingUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByGuestUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileByGuestUrl", proxyContext);
			return GetFileByGuestUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByGuestUrlEnsureAccess":
			isVoid = false;
			CheckBlockedMethod("GetFileByGuestUrlEnsureAccess", proxyContext);
			return GetFileByGuestUrlEnsureAccess_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByGuestUrlExtended":
			isVoid = false;
			CheckBlockedMethod("GetFileByGuestUrlExtended", proxyContext);
			return GetFileByGuestUrlExtended_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByWOPIFrameUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileByWOPIFrameUrl", proxyContext);
			return GetFileByWOPIFrameUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileByUrl", proxyContext);
			return GetFileByUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFolderByServerRelativeUrl":
			isVoid = false;
			CheckBlockedMethod("GetFolderByServerRelativeUrl", proxyContext);
			return GetFolderByServerRelativeUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFolderByServerRelativePath":
			isVoid = false;
			CheckBlockedMethod("GetFolderByServerRelativePath", proxyContext);
			return GetFolderByServerRelativePath_MethodProxy(val, xmlargs, proxyContext);
		case "GetFolderByGuestUrl":
			isVoid = false;
			CheckBlockedMethod("GetFolderByGuestUrl", proxyContext);
			return GetFolderByGuestUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFolderByGuestUrlExtended":
			isVoid = false;
			CheckBlockedMethod("GetFolderByGuestUrlExtended", proxyContext);
			return GetFolderByGuestUrlExtended_MethodProxy(val, xmlargs, proxyContext);
		case "GetList":
			isVoid = false;
			CheckBlockedMethod("GetList", proxyContext);
			return GetList_MethodProxy(val, xmlargs, proxyContext);
		case "GetListUsingPath":
			isVoid = false;
			CheckBlockedMethod("GetListUsingPath", proxyContext);
			return GetListUsingPath_MethodProxy(val, xmlargs, proxyContext);
		case "GetListItem":
			isVoid = false;
			CheckBlockedMethod("GetListItem", proxyContext);
			return GetListItem_MethodProxy(val, xmlargs, proxyContext);
		case "GetListItemUsingPath":
			isVoid = false;
			CheckBlockedMethod("GetListItemUsingPath", proxyContext);
			return GetListItemUsingPath_MethodProxy(val, xmlargs, proxyContext);
		case "GetListItemByResourceId":
			isVoid = false;
			CheckBlockedMethod("GetListItemByResourceId", proxyContext);
			return GetListItemByResourceId_MethodProxy(val, xmlargs, proxyContext);
		case "GetEntity":
			isVoid = false;
			CheckBlockedMethod("GetEntity", proxyContext);
			return GetEntity_MethodProxy(val, xmlargs, proxyContext);
		case "GetAppBdcCatalogForAppInstance":
			isVoid = false;
			CheckBlockedMethod("GetAppBdcCatalogForAppInstance", proxyContext);
			return GetAppBdcCatalogForAppInstance_MethodProxy(val, xmlargs, proxyContext);
		case "GetAppBdcCatalog":
			isVoid = false;
			CheckBlockedMethod("GetAppBdcCatalog", proxyContext);
			return GetAppBdcCatalog_MethodProxy(val, xmlargs, proxyContext);
		case "GetSubwebsForCurrentUser":
			isVoid = false;
			CheckBlockedMethod("GetSubwebsForCurrentUser", proxyContext);
			return GetSubwebsForCurrentUser_MethodProxy(val, xmlargs, proxyContext);
		case "GetSubwebsFilteredForCurrentUser":
			isVoid = false;
			CheckBlockedMethod("GetSubwebsFilteredForCurrentUser", proxyContext);
			return GetSubwebsFilteredForCurrentUser_MethodProxy(val, xmlargs, proxyContext);
		case "GetOnePageContextAsStream":
			isVoid = false;
			CheckBlockedMethod("GetOnePageContextAsStream", proxyContext);
			return GetOnePageContextAsStream_MethodProxy(val, xmlargs, proxyContext);
		case "ApplyWebTemplate":
			isVoid = true;
			CheckBlockedMethod("ApplyWebTemplate", proxyContext);
			ApplyWebTemplate_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetViewFromUrl":
			isVoid = false;
			CheckBlockedMethod("GetViewFromUrl", proxyContext);
			return GetViewFromUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetViewFromPath":
			isVoid = false;
			CheckBlockedMethod("GetViewFromPath", proxyContext);
			return GetViewFromPath_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByServerRelativeUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileByServerRelativeUrl", proxyContext);
			return GetFileByServerRelativeUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetFileByServerRelativePath":
			isVoid = false;
			CheckBlockedMethod("GetFileByServerRelativePath", proxyContext);
			return GetFileByServerRelativePath_MethodProxy(val, xmlargs, proxyContext);
		case "DefaultDocumentLibrary":
			isVoid = false;
			CheckBlockedMethod("DefaultDocumentLibrary", proxyContext);
			return DefaultDocumentLibrary_MethodProxy(val, xmlargs, proxyContext);
		case "GetRegionalDateTimeSchema":
			isVoid = false;
			CheckBlockedMethod("GetRegionalDateTimeSchema", proxyContext);
			return GetRegionalDateTimeSchema_MethodProxy(val, xmlargs, proxyContext);
		case "ParseDateTime":
			isVoid = false;
			CheckBlockedMethod("ParseDateTime", proxyContext);
			return ParseDateTime_MethodProxy(val, xmlargs, proxyContext);
		case "IncrementSiteClientTag":
			isVoid = true;
			CheckBlockedMethod("IncrementSiteClientTag", proxyContext);
			IncrementSiteClientTag_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetAppInstanceById":
			isVoid = false;
			CheckBlockedMethod("GetAppInstanceById", proxyContext);
			return GetAppInstanceById_MethodProxy(val, xmlargs, proxyContext);
		case "GetAppInstancesByProductId":
			isVoid = false;
			CheckBlockedMethod("GetAppInstancesByProductId", proxyContext);
			return GetAppInstancesByProductId_MethodProxy(val, xmlargs, proxyContext);
		case "LoadAndInstallAppInSpecifiedLocale":
			isVoid = false;
			CheckBlockedMethod("LoadAndInstallAppInSpecifiedLocale", proxyContext);
			return LoadAndInstallAppInSpecifiedLocale_MethodProxy(val, xmlargs, proxyContext);
		case "LoadApp":
			isVoid = false;
			CheckBlockedMethod("LoadApp", proxyContext);
			return LoadApp_MethodProxy(val, xmlargs, proxyContext);
		case "LoadAndInstallApp":
			isVoid = false;
			CheckBlockedMethod("LoadAndInstallApp", proxyContext);
			return LoadAndInstallApp_MethodProxy(val, xmlargs, proxyContext);
		case "AddSupportedUILanguage":
			isVoid = true;
			CheckBlockedMethod("AddSupportedUILanguage", proxyContext);
			AddSupportedUILanguage_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RemoveSupportedUILanguage":
			isVoid = true;
			CheckBlockedMethod("RemoveSupportedUILanguage", proxyContext);
			RemoveSupportedUILanguage_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ProcessExternalNotification":
			isVoid = false;
			CheckBlockedMethod("ProcessExternalNotification", proxyContext);
			return ProcessExternalNotification_MethodProxy(val, xmlargs, proxyContext);
		case "ExecuteRemoteLOB":
			isVoid = false;
			CheckBlockedMethod("ExecuteRemoteLOB", proxyContext);
			return ExecuteRemoteLOB_MethodProxy(val, xmlargs, proxyContext);
		case "EnsureUser":
			isVoid = false;
			CheckBlockedMethod("EnsureUser", proxyContext);
			return EnsureUser_MethodProxy(val, xmlargs, proxyContext);
		case "HubSiteData":
			isVoid = false;
			CheckBlockedMethod("HubSiteData", proxyContext);
			return HubSiteData_MethodProxy(val, xmlargs, proxyContext);
		case "SyncHubSiteTheme":
			isVoid = true;
			CheckBlockedMethod("SyncHubSiteTheme", proxyContext);
			SyncHubSiteTheme_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ApplyTheme":
			isVoid = true;
			CheckBlockedMethod("ApplyTheme", proxyContext);
			ApplyTheme_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetNewsList":
			isVoid = false;
			CheckBlockedMethod("GetNewsList", proxyContext);
			return GetNewsList_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static SharingResult ShareObject_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text3 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag2 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag3 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		string text4 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 8);
		string text5 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 9);
		bool flag4 = argument.ConvertTo<bool>();
		return SPWeb.ShareObject(text, text2, text3, num, flag, flag2, flag3, text4, text5, flag4);
	}

	private static SharingResult ForwardObjectLink_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text3 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text4 = argument.ConvertTo<string>();
		return SPWeb.ForwardObjectLink(text, text2, text3, text4);
	}

	private static SharingResult UnshareObject_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return SPWeb.UnshareObject(text);
	}

	private static ObjectSharingSettings GetObjectSharingSettings_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = argument.ConvertTo<bool>();
		return SPWeb.GetObjectSharingSettings(text, num, flag);
	}

	private static string CreateAnonymousLink_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		return SPWeb.CreateAnonymousLink(text, flag);
	}

	private static string CreateAnonymousLinkWithExpiration_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		return SPWeb.CreateAnonymousLink(text, flag, text2);
	}

	private static void DeleteAllAnonymousLinksForObject_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		SPWeb.DeleteAllAnonymousLinksForObject(text);
	}

	private static void DeleteAnonymousLinkForObject_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag2 = argument.ConvertTo<bool>();
		SPWeb.DeleteAnonymousLinkForObject(text, flag, flag2);
	}

	private static string CreateOrganizationSharingLink_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		return SPWeb.CreateOrganizationSharingLink(text, flag);
	}

	private static void DestroyOrganizationSharingLink_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag2 = argument.ConvertTo<bool>();
		SPWeb.DestroyOrganizationSharingLink(text, flag, flag2);
	}

	private static SharingLinkKind GetSharingLinkKind_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return SPWeb.GetSharingLinkKind(text);
	}

	private static string GetWebUrlFromPageUrl_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return SPWeb.GetWebUrlFromPageUrl(text);
	}

	private static SPContextWebInformation GetContextWebInformation_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPWeb.GetContextWebInformation();
	}

	private static List<SPDocumentLibraryInformation> GetDocumentLibraries_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return SPWeb.GetDocumentLibraries(text);
	}

	private static List<SPDocumentLibraryInformation> GetDocumentAndMediaLibraries_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		return SPWeb.GetDocumentAndMediaLibraries(text, flag);
	}

	private static SPDocumentLibraryInformation DefaultDocumentLibraryUrl_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return SPWeb.DefaultDocumentLibraryUrl(text);
	}

	private static string GetContextWebThemeData_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPWeb.GetContextWebThemeData();
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "ShareObject":
			isVoid = false;
			CheckBlockedMethod("ShareObject", proxyContext);
			return ShareObject_MethodProxy(xmlargs, proxyContext);
		case "ForwardObjectLink":
			isVoid = false;
			CheckBlockedMethod("ForwardObjectLink", proxyContext);
			return ForwardObjectLink_MethodProxy(xmlargs, proxyContext);
		case "UnshareObject":
			isVoid = false;
			CheckBlockedMethod("UnshareObject", proxyContext);
			return UnshareObject_MethodProxy(xmlargs, proxyContext);
		case "GetObjectSharingSettings":
			isVoid = false;
			CheckBlockedMethod("GetObjectSharingSettings", proxyContext);
			return GetObjectSharingSettings_MethodProxy(xmlargs, proxyContext);
		case "CreateAnonymousLink":
			isVoid = false;
			CheckBlockedMethod("CreateAnonymousLink", proxyContext);
			return CreateAnonymousLink_MethodProxy(xmlargs, proxyContext);
		case "CreateAnonymousLinkWithExpiration":
			isVoid = false;
			CheckBlockedMethod("CreateAnonymousLinkWithExpiration", proxyContext);
			return CreateAnonymousLinkWithExpiration_MethodProxy(xmlargs, proxyContext);
		case "DeleteAllAnonymousLinksForObject":
			isVoid = true;
			CheckBlockedMethod("DeleteAllAnonymousLinksForObject", proxyContext);
			DeleteAllAnonymousLinksForObject_MethodProxy(xmlargs, proxyContext);
			return null;
		case "DeleteAnonymousLinkForObject":
			isVoid = true;
			CheckBlockedMethod("DeleteAnonymousLinkForObject", proxyContext);
			DeleteAnonymousLinkForObject_MethodProxy(xmlargs, proxyContext);
			return null;
		case "CreateOrganizationSharingLink":
			isVoid = false;
			CheckBlockedMethod("CreateOrganizationSharingLink", proxyContext);
			return CreateOrganizationSharingLink_MethodProxy(xmlargs, proxyContext);
		case "DestroyOrganizationSharingLink":
			isVoid = true;
			CheckBlockedMethod("DestroyOrganizationSharingLink", proxyContext);
			DestroyOrganizationSharingLink_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetSharingLinkKind":
			isVoid = false;
			CheckBlockedMethod("GetSharingLinkKind", proxyContext);
			return GetSharingLinkKind_MethodProxy(xmlargs, proxyContext);
		case "GetWebUrlFromPageUrl":
			isVoid = false;
			CheckBlockedMethod("GetWebUrlFromPageUrl", proxyContext);
			return GetWebUrlFromPageUrl_MethodProxy(xmlargs, proxyContext);
		case "GetContextWebInformation":
			isVoid = false;
			CheckBlockedMethod("GetContextWebInformation", proxyContext);
			return GetContextWebInformation_MethodProxy(xmlargs, proxyContext);
		case "GetDocumentLibraries":
			isVoid = false;
			CheckBlockedMethod("GetDocumentLibraries", proxyContext);
			return GetDocumentLibraries_MethodProxy(xmlargs, proxyContext);
		case "GetDocumentAndMediaLibraries":
			isVoid = false;
			CheckBlockedMethod("GetDocumentAndMediaLibraries", proxyContext);
			return GetDocumentAndMediaLibraries_MethodProxy(xmlargs, proxyContext);
		case "DefaultDocumentLibraryUrl":
			isVoid = false;
			CheckBlockedMethod("DefaultDocumentLibraryUrl", proxyContext);
			return DefaultDocumentLibraryUrl_MethodProxy(xmlargs, proxyContext);
		case "GetContextWebThemeData":
			isVoid = false;
			CheckBlockedMethod("GetContextWebThemeData", proxyContext);
			return GetContextWebThemeData_MethodProxy(xmlargs, proxyContext);
		default:
			throw new ArgumentOutOfRangeException(methodName);
		}
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPWeb val = (SPWeb)((target is SPWeb) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AllowAutomaticASPXPageIndexing":
			CheckBlockedSetProperty("AllowAutomaticASPXPageIndexing", proxyContext);
			val.AllowAutomaticASPXPageIndexing = node.ConvertTo<bool>();
			break;
		case "AlternateCssUrl":
			CheckBlockedSetProperty("AlternateCssUrl", proxyContext);
			val.AlternateCssUrl = node.ConvertTo<string>();
			break;
		case "AssociatedMemberGroup":
			CheckBlockedSetProperty("AssociatedMemberGroup", proxyContext);
			val.AssociatedMemberGroup = node.ConvertTo<SPGroup>();
			break;
		case "AssociatedOwnerGroup":
			CheckBlockedSetProperty("AssociatedOwnerGroup", proxyContext);
			val.AssociatedOwnerGroup = node.ConvertTo<SPGroup>();
			break;
		case "AssociatedVisitorGroup":
			CheckBlockedSetProperty("AssociatedVisitorGroup", proxyContext);
			val.AssociatedVisitorGroup = node.ConvertTo<SPGroup>();
			break;
		case "CommentsOnSitePagesDisabled":
			CheckBlockedSetProperty("CommentsOnSitePagesDisabled", proxyContext);
			val.CommentsOnSitePagesDisabled = node.ConvertTo<bool>();
			break;
		case "ContainsConfidentialInfo":
			CheckBlockedSetProperty("ContainsConfidentialInfo", proxyContext);
			val.ContainsConfidentialInfo = node.ConvertTo<bool>();
			break;
		case "CustomMasterUrl":
			CheckBlockedSetProperty("CustomMasterUrl", proxyContext);
			val.CustomMasterUrl = node.ConvertTo<string>();
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = node.ConvertTo<string>();
			break;
		case "DesignPackageId":
			CheckBlockedSetProperty("DesignPackageId", proxyContext);
			val.DesignPackageId = node.ConvertTo<Guid>();
			break;
		case "DisableAppViews":
			CheckBlockedSetProperty("DisableAppViews", proxyContext);
			val.DisableAppViews = node.ConvertTo<bool>();
			break;
		case "DisableFlows":
			CheckBlockedSetProperty("DisableFlows", proxyContext);
			val.DisableFlows = node.ConvertTo<bool>();
			break;
		case "EnableMinimalDownload":
			CheckBlockedSetProperty("EnableMinimalDownload", proxyContext);
			val.EnableMinimalDownload = node.ConvertTo<bool>();
			break;
		case "ExcludeFromOfflineClient":
			CheckBlockedSetProperty("ExcludeFromOfflineClient", proxyContext);
			val.ExcludeFromOfflineClient = node.ConvertTo<bool>();
			break;
		case "HeaderEmphasis":
			CheckBlockedSetProperty("HeaderEmphasis", proxyContext);
			val.HeaderEmphasis = node.ConvertTo<SPVariantThemeType>();
			break;
		case "HorizontalQuickLaunch":
			CheckBlockedSetProperty("HorizontalQuickLaunch", proxyContext);
			val.HorizontalQuickLaunch = node.ConvertTo<bool>();
			break;
		case "IsMultilingual":
			CheckBlockedSetProperty("IsMultilingual", proxyContext);
			val.IsMultilingual = node.ConvertTo<bool>();
			break;
		case "MasterUrl":
			CheckBlockedSetProperty("MasterUrl", proxyContext);
			val.MasterUrl = node.ConvertTo<string>();
			break;
		case "MembersCanShare":
			CheckBlockedSetProperty("MembersCanShare", proxyContext);
			val.MembersCanShare = node.ConvertTo<bool>();
			break;
		case "NoCrawl":
			CheckBlockedSetProperty("NoCrawl", proxyContext);
			val.NoCrawl = node.ConvertTo<bool>();
			break;
		case "OverwriteTranslationsOnChange":
			CheckBlockedSetProperty("OverwriteTranslationsOnChange", proxyContext);
			val.OverwriteTranslationsOnChange = node.ConvertTo<bool>();
			break;
		case "QuickLaunchEnabled":
			CheckBlockedSetProperty("QuickLaunchEnabled", proxyContext);
			val.QuickLaunchEnabled = node.ConvertTo<bool>();
			break;
		case "RequestAccessEmail":
			CheckBlockedSetProperty("RequestAccessEmail", proxyContext);
			val.RequestAccessEmail = node.ConvertTo<string>();
			break;
		case "SaveSiteAsTemplateEnabled":
			CheckBlockedSetProperty("SaveSiteAsTemplateEnabled", proxyContext);
			val.SaveSiteAsTemplateEnabled = node.ConvertTo<bool>();
			break;
		case "ServerRelativeUrl":
			CheckBlockedSetProperty("ServerRelativeUrl", proxyContext);
			val.ServerRelativeUrl = node.ConvertTo<string>();
			break;
		case "SiteLogoDescription":
			CheckBlockedSetProperty("SiteLogoDescription", proxyContext);
			val.SiteLogoDescription = node.ConvertTo<string>();
			break;
		case "SiteLogoUrl":
			CheckBlockedSetProperty("SiteLogoUrl", proxyContext);
			val.SiteLogoUrl = node.ConvertTo<string>();
			break;
		case "SyndicationEnabled":
			CheckBlockedSetProperty("SyndicationEnabled", proxyContext);
			val.SyndicationEnabled = node.ConvertTo<bool>();
			break;
		case "ThemedCssFolderUrl":
			CheckBlockedSetProperty("ThemedCssFolderUrl", proxyContext);
			val.ThemedCssFolderUrl = node.ConvertTo<string>();
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = node.ConvertTo<string>();
			break;
		case "TreeViewEnabled":
			CheckBlockedSetProperty("TreeViewEnabled", proxyContext);
			val.TreeViewEnabled = node.ConvertTo<bool>();
			break;
		case "UIVersion":
			CheckBlockedSetProperty("UIVersion", proxyContext);
			val.UIVersion = node.ConvertTo<int>();
			break;
		case "UIVersionConfigurationEnabled":
			CheckBlockedSetProperty("UIVersionConfigurationEnabled", proxyContext);
			val.UIVersionConfigurationEnabled = node.ConvertTo<bool>();
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	protected override IEnumerable<MethodInformation> GetMethods(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (MethodInformation method in base.GetMethods(proxyContext))
		{
			yield return method;
		}
		MethodInformation item = new MethodInformation
		{
			Name = "AddSupportedUILanguage",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "AddSupportedUILanguage_Client",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "lcid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ApplyTheme",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ApplyTheme",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "colorPaletteUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fontSchemeUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "backgroundImageUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "shareGenerated",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ApplyWebTemplate",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ApplyWebTemplate",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "webTemplate",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "BreakRoleInheritance",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "BreakRoleInheritance",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "copyRoleAssignments",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "clearSubscopes",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateAnonymousLink",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateAnonymousLink",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "isEditLink",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateAnonymousLinkWithExpiration",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateAnonymousLink",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "isEditLink",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "expirationString",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateDefaultAssociatedGroups",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateDefaultAssociatedGroups",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "userLogin",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "userLogin2",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "groupNameSeed",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateOrganizationSharingLink",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateOrganizationSharingLink",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "isEditLink",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "DefaultDocumentLibrary",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DefaultDocumentLibrary",
			WildcardPath = false,
			ReturnType = typeof(SPList),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "DefaultDocumentLibraryUrl",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DefaultDocumentLibraryUrl",
			WildcardPath = false,
			ReturnType = typeof(SPDocumentLibraryInformation),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "webUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeleteAllAnonymousLinksForObject",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteAllAnonymousLinksForObject",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeleteAnonymousLinkForObject",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteAnonymousLinkForObject",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "isEditLink",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "removeAssociatedSharingLinkGroup",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "DeleteObject",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Delete",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "DestroyOrganizationSharingLink",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DestroyOrganizationSharingLink",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "isEditLink",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "removeAssociatedSharingLinkGroup",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DoesPushNotificationSubscriberExist",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DoesPushNotificationSubscriberExist",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "deviceAppInstanceId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DoesUserHavePermissions",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DoesUserHavePermissions_Client",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "permissionMask",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPBasePermissions_Client),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "EnsureUser",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "EnsureUser",
			WildcardPath = false,
			ReturnType = typeof(SPUser),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "logonName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ExecuteRemoteLOB",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "ExecuteRemoteLOB",
			WildcardPath = false,
			ReturnType = typeof(Stream),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "inputStream",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Stream),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ForwardObjectLink",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ForwardObjectLink",
			WildcardPath = false,
			ReturnType = typeof(SharingResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "peoplePickerInput",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "emailSubject",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "emailBody",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetAppBdcCatalog",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAppBdcCatalog",
			WildcardPath = false,
			ReturnType = typeof(SPAppBdcCatalog),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "GetAppBdcCatalogForAppInstance",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAppBdcCatalogForAppInstance",
			WildcardPath = false,
			ReturnType = typeof(SPAppBdcCatalog),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appInstanceId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetAppInstanceById",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAppInstanceById",
			WildcardPath = false,
			ReturnType = typeof(SPAppInstance),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appInstanceId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetAppInstancesByProductId",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAppInstancesByProductId",
			WildcardPath = false,
			ReturnType = typeof(IList<SPAppInstance>),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "productId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetAvailableWebTemplates",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAvailableWebTemplates",
			WildcardPath = false,
			ReturnType = typeof(SPWebTemplateCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "lcid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(uint),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "doIncludeCrossLanguage",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetCatalog",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetCatalog_Client",
			WildcardPath = false,
			ReturnType = typeof(SPList),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "typeCatalog",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetChanges",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetChanges",
			WildcardPath = false,
			ReturnType = typeof(SPChangeCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "query",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPChangeQuery),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetClientSideComponents",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetClientSideComponents",
			WildcardPath = false,
			ReturnType = typeof(IEnumerable<SPClientSideComponentQueryResult>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "components",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPClientSideComponentIdentifier[]),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetClientSideComponentsById",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetClientSideComponentsById",
			WildcardPath = false,
			ReturnType = typeof(IEnumerable<SPClientSideComponentQueryResult>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "componentIds",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid[]),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetClientSideWebParts",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetClientSideWebParts",
			WildcardPath = false,
			ReturnType = typeof(IList<SPClientSideComponentQueryResult>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "includeErrors",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = false
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetContextWebInformation",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetContextWebInformation",
			WildcardPath = false,
			ReturnType = typeof(SPContextWebInformation),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.None,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "GetContextWebThemeData",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetContextWebThemeData",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.None,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "GetCustomListTemplates",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetCustomListTemplates",
			WildcardPath = false,
			ReturnType = typeof(SPListTemplateCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "GetDocumentAndMediaLibraries",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetDocumentAndMediaLibraries",
			WildcardPath = false,
			ReturnType = typeof(List<SPDocumentLibraryInformation>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "webFullUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "includePageLibraries",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetDocumentLibraries",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetDocumentLibraries",
			WildcardPath = false,
			ReturnType = typeof(List<SPDocumentLibraryInformation>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "webFullUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetEntity",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetEntity_Client",
			WildcardPath = false,
			ReturnType = typeof(Entity),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "namespace",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "name",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFileByGuestUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFileByGuestUrl",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.None,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "guestUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFileByGuestUrlEnsureAccess",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFileByGuestUrl",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.None,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "guestUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "ensureAccess",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFileByGuestUrlExtended",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetFileByGuestUrlExtended",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "guestUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "requestSettings",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SharingLinkAccessRequest),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFileById",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFile",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "uniqueId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFileByLinkingUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFileByLinkingUrl",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "linkingUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFileByServerRelativePath",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFileByServerRelativePath_Client",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "serverRelativePath",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFileByServerRelativeUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFileByServerRelativeUrl_Client",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "serverRelativeUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFileByUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFileByUrl",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fileUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFileByWOPIFrameUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFileByWOPIFrameUrl",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "wopiFrameUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFolderByGuestUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetFolderByGuestUrl",
			WildcardPath = false,
			ReturnType = typeof(SPFolder),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "guestUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "ensureAccess",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFolderByGuestUrlExtended",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetFolderByGuestUrlExtended",
			WildcardPath = false,
			ReturnType = typeof(SPFolder),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "guestUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "requestSettings",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SharingLinkAccessRequest),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFolderById",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFolder",
			WildcardPath = false,
			ReturnType = typeof(SPFolder),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "uniqueId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFolderByServerRelativePath",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFolderByServerRelativePath_Client",
			WildcardPath = false,
			ReturnType = typeof(SPFolder),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "serverRelativePath",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetFolderByServerRelativeUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFolderByServerRelativeUrl_Client",
			WildcardPath = false,
			ReturnType = typeof(SPFolder),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "serverRelativeUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetList",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetList",
			WildcardPath = false,
			ReturnType = typeof(SPList),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "strUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetListItem",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetListItem",
			WildcardPath = false,
			ReturnType = typeof(SPListItem),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "strUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetListItemByResourceId",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetListItemByResourceId",
			WildcardPath = false,
			ReturnType = typeof(SPListItem),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "resourceId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetListItemUsingPath",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetListItem",
			WildcardPath = false,
			ReturnType = typeof(SPListItem),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "path",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetListUsingPath",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetList",
			WildcardPath = false,
			ReturnType = typeof(SPList),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "path",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetNewsList",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetNewsList",
			WildcardPath = false,
			ReturnType = typeof(SPList),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "allowCreate",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetObjectSharingSettings",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetObjectSharingSettings",
			WildcardPath = false,
			ReturnType = typeof(ObjectSharingSettings),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "objectUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "groupId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "useSimplifiedRoles",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetOnePageContextAsStream",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetOnePageContextAsStream",
			WildcardPath = false,
			ReturnType = typeof(Stream),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "GetPushNotificationSubscriber",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetPushNotificationSubscriber",
			WildcardPath = false,
			ReturnType = typeof(SPPushNotificationSubscriber),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "deviceAppInstanceId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetPushNotificationSubscribersByArgs",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetPushNotificationSubscribersByArgs",
			WildcardPath = false,
			ReturnType = typeof(SPPushNotificationSubscriberCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "customArgs",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetPushNotificationSubscribersByUser",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetPushNotificationSubscribersByUser",
			WildcardPath = false,
			ReturnType = typeof(SPPushNotificationSubscriberCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "userName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetRecycleBinItems",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetRecycleBinItems_Client",
			WildcardPath = false,
			ReturnType = typeof(SPRecycleBinItemCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "pagingInfo",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "rowLimit",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "isAscending",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "orderBy",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPRecycleBinOrderBy),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "itemState",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPRecycleBinItemState),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetRecycleBinItemsByQueryInfo",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetRecycleBinItemsByQueryInfo_Client",
			WildcardPath = false,
			ReturnType = typeof(SPRecycleBinItemCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "queryInfo",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPRecycleBinQueryInformation),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetRegionalDateTimeSchema",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "DateTimeSchema",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item = new MethodInformation
		{
			Name = "GetSharingLinkData",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetSharingLinkData",
			WildcardPath = false,
			ReturnType = typeof(SharingLinkData),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "linkUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetSharingLinkKind",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetSharingLinkKind",
			WildcardPath = false,
			ReturnType = typeof(SharingLinkKind),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fileUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetStorageEntity",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetStorageEntity",
			WildcardPath = false,
			ReturnType = typeof(StorageEntity),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "key",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetSubwebsFilteredForCurrentUser",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetSubwebsForCurrentUser_Rest",
			WildcardPath = false,
			ReturnType = typeof(SPWebInformationCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "nWebTemplateFilter",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "nConfigurationFilter",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(short),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetSubwebsForCurrentUser",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetSubwebsForCurrentUser",
			WildcardPath = false,
			ReturnType = typeof(SPWebCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "query",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPSubwebQuery),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetUserById",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetUserById",
			WildcardPath = false,
			ReturnType = typeof(SPUser),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.DefaultExceptAnonymous,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "userId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetUserEffectivePermissions",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetUserEffectivePermissions_Client",
			WildcardPath = false,
			ReturnType = typeof(SPBasePermissions_Client),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "userName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetViewFromPath",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetViewFromPath",
			WildcardPath = false,
			ReturnType = typeof(SPView),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listPath",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetViewFromUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetViewFromUrl",
			WildcardPath = false,
			ReturnType = typeof(SPView),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetWebUrlFromPageUrl",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.RESTful),
			OriginalName = "GetWebUrlFromPageUrl",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "pageFullUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "HubSiteData",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "HubSiteData",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "forceRefresh",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "IncrementSiteClientTag",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "IncrementSiteClientTag",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "LoadAndInstallApp",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "LoadAndInstallApp",
			WildcardPath = false,
			ReturnType = typeof(SPAppInstance),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appPackageStream",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Stream),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "LoadAndInstallAppInSpecifiedLocale",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "LoadAndInstallAppInSpecifiedLocale",
			WildcardPath = false,
			ReturnType = typeof(SPAppInstance),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appPackageStream",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Stream),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "installationLocaleLCID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "LoadApp",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "LoadApp",
			WildcardPath = false,
			ReturnType = typeof(SPAppInstance),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appPackageStream",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Stream),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "installationLocaleLCID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "MapToIcon",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "MapToIcon",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fileName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "progId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "size",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(IconSize),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ParseDateTime",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "ParseDateTime",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "value",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "displayFormat",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "calendarType",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ProcessExternalNotification",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "ProcessExternalNotification",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "stream",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Stream),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RegisterPushNotificationSubscriber",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RegisterPushNotificationSubscriber",
			WildcardPath = false,
			ReturnType = typeof(SPPushNotificationSubscriber),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "deviceAppInstanceId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "serviceToken",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RemoveStorageEntity",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RemoveStorageEntity",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "key",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RemoveSupportedUILanguage",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RemoveSupportedUILanguage_Client",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "lcid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "ResetRoleInheritance",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ResetRoleInheritance",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "SetStorageEntity",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SetStorageEntity",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "key",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "value",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "description",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "comments",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ShareObject",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ShareObject",
			WildcardPath = false,
			ReturnType = typeof(SharingResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "peoplePickerInput",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "roleValue",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "groupId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "propagateAcl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "sendEmail",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "includeAnonymousLinkInEmail",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "emailSubject",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "emailBody",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "useSimplifiedRoles",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "SyncHubSiteTheme",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "SyncHubSiteTheme",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item = new MethodInformation
		{
			Name = "UnregisterPushNotificationSubscriber",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UnregisterPushNotificationSubscriber",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "deviceAppInstanceId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UnshareObject",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UnshareObject",
			WildcardPath = false,
			ReturnType = typeof(SharingResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "Update",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Update",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
	}

	protected override IEnumerable<PropertyInformation> GetProperties(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (PropertyInformation property in base.GetProperties(proxyContext))
		{
			yield return property;
		}
		yield return new PropertyInformation
		{
			Name = "Activities",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPActivityEntitySet),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Activities",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ActivityLogger",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPActivityLogger),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ActivityLogger",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Alerts",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPAlertCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Alerts",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowAutomaticASPXPageIndexing",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowAutomaticASPXPageIndexing",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowCreateDeclarativeWorkflowForCurrentUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowCreateDeclarativeWorkflowForCurrentUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowDesignerForCurrentUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowDesignerForCurrentUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowMasterPageEditingForCurrentUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowMasterPageEditingForCurrentUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowRevertFromTemplateForCurrentUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowRevertFromTemplateForCurrentUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowRssFeeds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowRssFeeds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowSavePublishDeclarativeWorkflowForCurrentUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowSavePublishDeclarativeWorkflowForCurrentUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllProperties",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPPropertyValues),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AllProperties_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AlternateCssUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AlternateCssUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AppInstanceId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "AppInstanceId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AppTiles",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPAppTileCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AppTiles",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AssociatedMemberGroup",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPGroup),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AssociatedMemberGroup",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.DefaultExceptAnonymous,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AssociatedOwnerGroup",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPGroup),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AssociatedOwnerGroup",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.DefaultExceptAnonymous,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AssociatedVisitorGroup",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPGroup),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AssociatedVisitorGroup",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.DefaultExceptAnonymous,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Author",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Author",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AvailableContentTypes",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPContentTypeCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AvailableContentTypes",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AvailableFields",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFieldCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AvailableFields",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BingMapsInformation",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPBingMapsInformation),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "BingMapsInformation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ClientWebParts",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPClientWebPartWrapperCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ClientWebParts",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CommentsOnSitePagesDisabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CommentsOnSitePagesDisabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Configuration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(short),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "Configuration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContainsConfidentialInfo",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ContainsConfidentialInfo",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContentTypes",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPContentTypeCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentTypes",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Created",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Created",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CurrentChangeToken",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPChangeToken),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CurrentChangeToken",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CurrentUser",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CurrentUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CustomMasterUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomMasterUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DataLeakagePreventionStatusInfo",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPDataLeakagePreventionStatusInfo),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DataLeakagePreventionStatusInfo",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DepartmentData",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DepartmentData",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.None,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Description",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Description",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DescriptionResource",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUserResource),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DescriptionResource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DesignerDownloadUrlForCurrentUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DesignerDownloadUrlForCurrentUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DesignPackageId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "DesignPackageId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DisableAppViews",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "DisableAppViews",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DisableFlows",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "DisableFlows",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DocumentLibraryCalloutOfficeWebAppPreviewersDisabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "DocumentLibraryCalloutOfficeWebAppPreviewersDisabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EffectiveBasePermissions",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPBasePermissions_Client),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EffectiveBasePermissions_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnableMinimalDownload",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnableMinimalDownload",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EventReceivers",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPEventReceiverDefinitionCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EventReceivers",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ExcludeFromOfflineClient",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ExcludeFromOfflineClient",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Features",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFeatureCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Features",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Fields",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFieldCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Fields",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Folders",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFolderCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Folders",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HeaderEmphasis",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPVariantThemeType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPVariantThemeType)0,
			OriginalName = "HeaderEmphasis",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HorizontalQuickLaunch",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HorizontalQuickLaunch",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsMultilingual",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsMultilingual",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Language",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(uint),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0u,
			OriginalName = "Language",
			RESTfulPropertyType = typeof(int),
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LastItemModifiedDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "LastItemModifiedDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LastItemUserModifiedDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "LastItemUserModifiedDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Lists",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPListCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Lists_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListTemplates",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPListTemplateCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ListTemplates",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MasterUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "MasterUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MembersCanShare",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "MembersCanShare",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Navigation",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPNavigation),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Navigation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NoCrawl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "NoCrawl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NotificationsInOneDriveForBusinessEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "NotificationsInOneDriveForBusinessEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NotificationsInSharePointEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "NotificationsInSharePointEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OneDriveSharedItems",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SharedDocInfoSet),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "OneDriveSharedItems",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OverwriteTranslationsOnChange",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "OverwriteTranslationsOnChange",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ParentWeb",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPWebInformation),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ParentWeb_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ResourcePath",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPResourcePath),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Path",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PreviewFeaturesEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "PreviewFeaturesEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PushNotificationSubscribers",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPPushNotificationSubscriberCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PushNotificationSubscribers",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "QuickLaunchEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "QuickLaunchEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RecycleBin",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPRecycleBinItemCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RecycleBin",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RecycleBinEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "RecycleBinEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RegionalSettings",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPRegionalSettings),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RegionalSettings",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RequestAccessEmail",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RequestAccessEmail",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RoleDefinitions",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPRoleDefinitionCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RoleDefinitions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.DefaultExceptAnonymous,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RootFolder",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFolder),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RootFolder",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SaveSiteAsTemplateEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "SaveSiteAsTemplateEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ServerRelativePath",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPResourcePath),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServerRelativePath",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ServerRelativeUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServerRelativeUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShowUrlStructureForCurrentUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShowUrlStructureForCurrentUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteCollectionAppCatalog",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPSiteCollectionCorporateCatalogAccessor),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteCollectionAppCatalog",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteGroups",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPGroupCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteGroups",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.DefaultExceptAnonymous,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteLogoDescription",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteLogoDescription",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteLogoUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteLogoUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteUserInfoList",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPList),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteUserInfoList",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.DefaultExceptAnonymous,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SiteUsers",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUserCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SiteUsers",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.DefaultExceptAnonymous,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SupportedUILanguageIds",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(IEnumerable<int>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SupportedUILanguageIds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SyndicationEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "SyndicationEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TenantAppCatalog",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPTenantCorporateCatalogAccessor),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TenantAppCatalog",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TenantTagPolicyEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "TenantTagPolicyEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ThemeData",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ThemeData",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.None,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ThemedCssFolderUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ThemedCssFolderUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ThemeInfo",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPThemeInfo),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ThemeInfo",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ThirdPartyMdmEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ThirdPartyMdmEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Title",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Title",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TitleResource",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUserResource),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TitleResource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TreeViewEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "TreeViewEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UIVersion",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "UIVersion",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UIVersionConfigurationEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "UIVersionConfigurationEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Url",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Url",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UserCustomActions",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUserCustomActionCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "UserCustomActions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Webs",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPWebCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Webs",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebInfos",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPWebInformationCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Webs_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebTemplate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WebTemplate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WelcomePage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WelcomePage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowAssociations",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPWorkflowAssociationCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WorkflowAssociations",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowTemplates",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPWorkflowTemplateCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WorkflowTemplates",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
