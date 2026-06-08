using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Webhooks;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPList), TargetTypeId = "{d89f0b18-614e-4b4a-bac0-fd6142b55448}")]
internal class SPListServerStub : SPSecurableObjectServerStub
{
	private static string[] s_valueProperties = new string[72]
	{
		"AllowContentTypes", "AllowDeletion", "BaseTemplate", "BaseType", "BrowserFileHandling", "ContentTypesEnabled", "CrawlNonDefaultViews", "Created", "CurrentChangeToken", "CustomActionElements",
		"DataSource", "DefaultContentApprovalWorkflowId", "DefaultDisplayFormUrl", "DefaultEditFormUrl", "DefaultItemOpenUseListSetting", "DefaultNewFormUrl", "DefaultViewPath", "DefaultViewUrl", "Description", "Direction",
		"DocumentTemplateUrl", "DraftVersionVisibility", "EffectiveBasePermissions", "EffectiveBasePermissionsForUI", "EnableAssignToEmail", "EnableAttachments", "EnableFolderCreation", "EnableMinorVersions", "EnableModeration", "EnableVersioning",
		"EntityTypeName", "ExcludeFromOfflineClient", "ExemptFromBlockDownloadOfNonViewableFiles", "FileSavePostProcessingEnabled", "ForceCheckout", "HasExternalDataSource", "Hidden", "Id", "ImagePath", "ImageUrl",
		"IrmEnabled", "IrmExpire", "IrmReject", "IsApplicationList", "IsCatalog", "IsEnterpriseGalleryLibrary", "IsPrivate", "IsSiteAssetsLibrary", "IsSystemList", "ItemCount",
		"LastItemDeletedDate", "LastItemModifiedDate", "LastItemUserModifiedDate", "ListExperienceOptions", "ListItemEntityTypeFullName", "MajorVersionLimit", "MajorWithMinorVersionsLimit", "MultipleDataList", "NoCrawl", "OnQuickLaunch",
		"PageRenderType", "ParentWebPath", "ParentWebUrl", "ParserDisabled", "ReadSecurity", "SchemaXml", "ServerTemplateCanCreateFolders", "TemplateFeatureId", "Title", "ValidationFormula",
		"ValidationMessage", "WriteSecurity"
	};

	private static string[] s_refProperties = new string[17]
	{
		"Activities", "ContentTypes", "CreatablesInfo", "DefaultView", "DescriptionResource", "EventReceivers", "Fields", "Forms", "InformationRightsManagementSettings", "Items",
		"ParentWeb", "RootFolder", "Subscriptions", "TitleResource", "UserCustomActions", "Views", "WorkflowAssociations"
	};

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[22]
	{
		"AllowDeletion", "BrowserFileHandling", "DataSource", "DefaultDisplayFormUrl", "DefaultEditFormUrl", "DefaultNewFormUrl", "DefaultViewPath", "DefaultViewUrl", "EffectiveBasePermissions", "EffectiveBasePermissionsForUI",
		"EnableAssignToEmail", "ExcludeFromOfflineClient", "IsEnterpriseGalleryLibrary", "IsSiteAssetsLibrary", "IsSystemList", "OnQuickLaunch", "PageRenderType", "ReadSecurity", "SchemaXml", "ValidationFormula",
		"ValidationMessage", "WriteSecurity"
	};

	private static Guid s_targetTypeId = new Guid("{d89f0b18-614e-4b4a-bac0-fd6142b55448}");

	private static string[] s_keyProperties = new string[1] { "Id" };

	protected override Type TargetType => typeof(SPList);

	protected override Type TargetBaseType => typeof(SPSecurableObject);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.List";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override IEnumerable<string> EntityKeyPropertyNames => s_keyProperties;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override bool TryGetObjectFromUrlPathSegment(object value, string pathSegment, ProxyContext proxyContext, out object result)
	{
		SPList val = (SPList)((value is SPList) ? value : null);
		if (val == null)
		{
			result = null;
			return false;
		}
		if (pathSegment == val.EntityTypeName)
		{
			result = val;
			return true;
		}
		result = null;
		return false;
	}

	private static string GetSpecialFolderUrl_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SpecialFolderType val = DataConverter.ToEnum<SpecialFolderType>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetSpecialFolderUrl(val, flag, guid);
	}

	private static string GetWebDavUrl_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetWebDavUrl(text);
	}

	private static SPCheckedOutFileCollection GetCheckedOutFiles_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetCheckedOutFiles();
	}

	private static SPBasePermissions_Client GetUserEffectivePermissions_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetUserEffectivePermissions_Client(text);
	}

	private static void ResetRoleInheritance_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		((SPSecurableObject)target).ResetRoleInheritance();
	}

	private static void BreakRoleInheritance_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		((SPSecurableObject)target).BreakRoleInheritance(flag, flag2);
	}

	private static SPListBloomFilter GetBloomFilter_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return target.GetBloomFilter(num);
	}

	private static SPListBloomFilter GetBloomFilterWithCustomFields_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		List<string> list = DataConverter.ToList<string>(argument, proxyContext);
		return target.GetBloomFilterWithCustomFields(num, list);
	}

	private static string SaveAsNewView_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		Uri uri = DataConverter.GetObject<Uri>(argument, proxyContext);
		return target.SaveAsNewView(text, text2, flag, uri);
	}

	private static SPView CreateMappedView_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppViewCreationInfo val = DataConverter.GetObject<SPAppViewCreationInfo>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPVisualizationAppTarget val2 = DataConverter.ToEnum<SPVisualizationAppTarget>(argument, proxyContext);
		return target.CreateMappedView(val, val2);
	}

	private static SPVisualizationAppSynchronizationResult ValidateAppName_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.ValidateAppName(text);
	}

	private static SPView PublishMappedView_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPVisualizationAppTarget val = DataConverter.ToEnum<SPVisualizationAppTarget>(argument, proxyContext);
		return target.PublishMappedView(guid, val);
	}

	private static SPView UnpublishMappedView_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPVisualizationAppTarget val = DataConverter.ToEnum<SPVisualizationAppTarget>(argument, proxyContext);
		return target.UnpublishMappedView(guid, val);
	}

	private static SPVisualizationAppSynchronizationResult GetMappedApp_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPVisualizationAppTarget val = DataConverter.ToEnum<SPVisualizationAppTarget>(argument, proxyContext);
		return target.GetMappedApp(guid, val);
	}

	private static SPVisualizationAppSynchronizationResult GetMappedApps_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPVisualizationAppTarget val = DataConverter.ToEnum<SPVisualizationAppTarget>(argument, proxyContext);
		return target.GetMappedApps(val);
	}

	private static SPFlowSynchronizationResult SyncFlowTemplates_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.SyncFlowTemplates(text);
	}

	private static SPFlowSynchronizationResult SyncFlowInstances_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.SyncFlowInstances();
	}

	private static SPFlowSynchronizationResult SyncFlowInstance_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.SyncFlowInstance(guid);
	}

	private static SPFlowSynchronizationResult SyncFlowCallbackUrl_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.SyncFlowCallbackUrl(text);
	}

	private static string CreateDocumentAndGetEditLink_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = DataConverter.ToString(argument, proxyContext);
		return target.CreateDocumentAndGetEditLink(text, text2, num, text3);
	}

	private static string CreateDocumentWithDefaultName_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return target.CreateDocumentWithDefaultName(text, text2);
	}

	private static SPListItem CreateDocument_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFolder val = DataConverter.GetObject<SPFolder>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPDocumentTemplateType val2 = DataConverter.ToEnum<SPDocumentTemplateType>(argument, proxyContext);
		return target.CreateDocument(text, val, val2);
	}

	private static SPListItem CreateDocumentFromTemplateStream_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFolder val = DataConverter.GetObject<SPFolder>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		return target.CreateDocument(text, val, text2, stream);
	}

	private static SPListItem CreateDocumentFromTemplateBytes_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFolder val = DataConverter.GetObject<SPFolder>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		byte[] array = DataConverter.ToByteArray(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return target.CreateDocument(text, val, array, text2);
	}

	private static SPListItem CreateDocumentFromTemplate_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFolder val = DataConverter.GetObject<SPFolder>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return target.CreateDocument(text, val, text2);
	}

	private static SPListItem CreateDocumentFromTemplateUsingPath_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFolder val2 = DataConverter.GetObject<SPFolder>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPResourcePath val3 = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		return target.CreateDocument(val, val2, val3);
	}

	private static void SaveAsTemplate_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text3 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		target.SaveAsTemplate(text, text2, text3, flag);
	}

	private static int ReserveListItemId_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.ReserveListItemId();
	}

	private static void Update_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static SPView GetView_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetView(guid);
	}

	private static List<SPListItemFormUpdateValue> BulkValidateUpdateListItems_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		List<int> list = DataConverter.ToList<int>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		List<SPListItemFormUpdateValue> list2 = DataConverter.ToList<SPListItemFormUpdateValue>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return target.BulkValidateUpdateListItems_Client(list, list2, flag, text, text2);
	}

	private static void DeleteObject_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static Guid Recycle_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.Recycle();
	}

	private static SPChangeCollection GetChanges_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPChangeQuery val = DataConverter.GetObject<SPChangeQuery>(argument, proxyContext);
		return target.GetChanges(val);
	}

	private static Stream GetListItemChangesSinceToken_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPChangeLogItemQuery val = DataConverter.GetObject<SPChangeLogItemQuery>(argument, proxyContext);
		return target.GetListItemChangesSinceToken(val);
	}

	private static SPActivityEntitySet getFileExtendedActivities_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		List<Guid> list = DataConverter.ToList<Guid>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return target.GetFileExtendedActivities(list, flag);
	}

	private static string RenderExtendedListFormData_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num2 = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPRenderExtendedListFormDataOptions val = DataConverter.ToEnum<SPRenderExtendedListFormDataOptions>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		int num3 = DataConverter.ToInt32(argument, proxyContext);
		return target.RenderExtendedListFormData(num, text, num2, val, num3);
	}

	private static string RenderListFormData_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num2 = DataConverter.ToInt32(argument, proxyContext);
		return target.RenderListFormData(num, text, num2);
	}

	private static string RenderListData_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.RenderListData(text);
	}

	private static Stream RenderListDataAsStream_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPRenderListDataParameters val = DataConverter.GetObject<SPRenderListDataParameters>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPRenderListDataOverrideParameters val2 = DataConverter.GetObject<SPRenderListDataOverrideParameters>(argument, proxyContext);
		return target.RenderListDataAsStream(val, val2);
	}

	private static Stream RenderListFilterData_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPRenderListFilterDataParameters val = DataConverter.GetObject<SPRenderListFilterDataParameters>(argument, proxyContext);
		return target.RenderListFilterData(val);
	}

	private static Stream RenderListContextMenuData_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPRenderListContextMenuDataParameters val = DataConverter.GetObject<SPRenderListContextMenuDataParameters>(argument, proxyContext);
		return target.RenderListContextMenuData(val);
	}

	private static SPListItemCollection GetItems_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPQuery val = DataConverter.GetObject<SPQuery>(argument, proxyContext);
		return target.GetItems(val);
	}

	private static SPListItem GetItemById_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return target.GetItemById_Client(num);
	}

	private static SPListItem GetItemByStringId_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetItemByStringId_Client(text);
	}

	private static void SetExemptFromBlockDownloadOfNonViewableFiles_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool exemptFromBlockDownloadOfNonViewableFiles = DataConverter.ToBoolean(argument, proxyContext);
		target.SetExemptFromBlockDownloadOfNonViewableFiles(exemptFromBlockDownloadOfNonViewableFiles);
	}

	private static SPListItem GetItemByUniqueId_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetItemByUniqueId_Client(guid);
	}

	private static SPRelatedFieldCollection GetRelatedFields_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetRelatedFields();
	}

	private static SPRelatedFieldExtendedDataCollection GetRelatedFieldsExtendedData_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetRelatedFieldsExtendedData_Client();
	}

	private static SPListItem AddItem_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItemCreationInformation val = DataConverter.GetObject<SPListItemCreationInformation>(argument, proxyContext);
		return target.AddItem(val);
	}

	private static SPListItem AddItemUsingPath_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItemCreationInformationUsingPath val = DataConverter.GetObject<SPListItemCreationInformationUsingPath>(argument, proxyContext);
		return target.AddItemUsingPath(val);
	}

	private static List<SPListItemFormUpdateValue> AddValidateUpdateItem_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItemCreationInformation val = DataConverter.GetObject<SPListItemCreationInformation>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		List<SPListItemFormUpdateValue> list = DataConverter.ToList<SPListItemFormUpdateValue>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.AddValidateUpdateItem(val, list, flag, text);
	}

	private static List<SPListItemFormUpdateValue> AddValidateUpdateItemUsingPath_MethodProxy(SPList target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItemCreationInformationUsingPath val = DataConverter.GetObject<SPListItemCreationInformationUsingPath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		List<SPListItemFormUpdateValue> list = DataConverter.ToList<SPListItemFormUpdateValue>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.AddValidateUpdateItem(val, list, flag, text);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPList val = (SPList)((target is SPList) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetSpecialFolderUrl":
			isVoid = false;
			CheckBlockedMethod("GetSpecialFolderUrl", proxyContext);
			return GetSpecialFolderUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetWebDavUrl":
			isVoid = false;
			CheckBlockedMethod("GetWebDavUrl", proxyContext);
			return GetWebDavUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetCheckedOutFiles":
			isVoid = false;
			CheckBlockedMethod("GetCheckedOutFiles", proxyContext);
			return GetCheckedOutFiles_MethodProxy(val, xmlargs, proxyContext);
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
		case "GetBloomFilter":
			isVoid = false;
			CheckBlockedMethod("GetBloomFilter", proxyContext);
			return GetBloomFilter_MethodProxy(val, xmlargs, proxyContext);
		case "GetBloomFilterWithCustomFields":
			isVoid = false;
			CheckBlockedMethod("GetBloomFilterWithCustomFields", proxyContext);
			return GetBloomFilterWithCustomFields_MethodProxy(val, xmlargs, proxyContext);
		case "SaveAsNewView":
			isVoid = false;
			CheckBlockedMethod("SaveAsNewView", proxyContext);
			return SaveAsNewView_MethodProxy(val, xmlargs, proxyContext);
		case "CreateMappedView":
			isVoid = false;
			CheckBlockedMethod("CreateMappedView", proxyContext);
			return CreateMappedView_MethodProxy(val, xmlargs, proxyContext);
		case "ValidateAppName":
			isVoid = false;
			CheckBlockedMethod("ValidateAppName", proxyContext);
			return ValidateAppName_MethodProxy(val, xmlargs, proxyContext);
		case "PublishMappedView":
			isVoid = false;
			CheckBlockedMethod("PublishMappedView", proxyContext);
			return PublishMappedView_MethodProxy(val, xmlargs, proxyContext);
		case "UnpublishMappedView":
			isVoid = false;
			CheckBlockedMethod("UnpublishMappedView", proxyContext);
			return UnpublishMappedView_MethodProxy(val, xmlargs, proxyContext);
		case "GetMappedApp":
			isVoid = false;
			CheckBlockedMethod("GetMappedApp", proxyContext);
			return GetMappedApp_MethodProxy(val, xmlargs, proxyContext);
		case "GetMappedApps":
			isVoid = false;
			CheckBlockedMethod("GetMappedApps", proxyContext);
			return GetMappedApps_MethodProxy(val, xmlargs, proxyContext);
		case "SyncFlowTemplates":
			isVoid = false;
			CheckBlockedMethod("SyncFlowTemplates", proxyContext);
			return SyncFlowTemplates_MethodProxy(val, xmlargs, proxyContext);
		case "SyncFlowInstances":
			isVoid = false;
			CheckBlockedMethod("SyncFlowInstances", proxyContext);
			return SyncFlowInstances_MethodProxy(val, xmlargs, proxyContext);
		case "SyncFlowInstance":
			isVoid = false;
			CheckBlockedMethod("SyncFlowInstance", proxyContext);
			return SyncFlowInstance_MethodProxy(val, xmlargs, proxyContext);
		case "SyncFlowCallbackUrl":
			isVoid = false;
			CheckBlockedMethod("SyncFlowCallbackUrl", proxyContext);
			return SyncFlowCallbackUrl_MethodProxy(val, xmlargs, proxyContext);
		case "CreateDocumentAndGetEditLink":
			isVoid = false;
			CheckBlockedMethod("CreateDocumentAndGetEditLink", proxyContext);
			return CreateDocumentAndGetEditLink_MethodProxy(val, xmlargs, proxyContext);
		case "CreateDocumentWithDefaultName":
			isVoid = false;
			CheckBlockedMethod("CreateDocumentWithDefaultName", proxyContext);
			return CreateDocumentWithDefaultName_MethodProxy(val, xmlargs, proxyContext);
		case "CreateDocument":
			isVoid = false;
			CheckBlockedMethod("CreateDocument", proxyContext);
			return CreateDocument_MethodProxy(val, xmlargs, proxyContext);
		case "CreateDocumentFromTemplateStream":
			isVoid = false;
			CheckBlockedMethod("CreateDocumentFromTemplateStream", proxyContext);
			return CreateDocumentFromTemplateStream_MethodProxy(val, xmlargs, proxyContext);
		case "CreateDocumentFromTemplateBytes":
			isVoid = false;
			CheckBlockedMethod("CreateDocumentFromTemplateBytes", proxyContext);
			return CreateDocumentFromTemplateBytes_MethodProxy(val, xmlargs, proxyContext);
		case "CreateDocumentFromTemplate":
			isVoid = false;
			CheckBlockedMethod("CreateDocumentFromTemplate", proxyContext);
			return CreateDocumentFromTemplate_MethodProxy(val, xmlargs, proxyContext);
		case "CreateDocumentFromTemplateUsingPath":
			isVoid = false;
			CheckBlockedMethod("CreateDocumentFromTemplateUsingPath", proxyContext);
			return CreateDocumentFromTemplateUsingPath_MethodProxy(val, xmlargs, proxyContext);
		case "SaveAsTemplate":
			isVoid = true;
			CheckBlockedMethod("SaveAsTemplate", proxyContext);
			SaveAsTemplate_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ReserveListItemId":
			isVoid = false;
			CheckBlockedMethod("ReserveListItemId", proxyContext);
			return ReserveListItemId_MethodProxy(val, xmlargs, proxyContext);
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetView":
			isVoid = false;
			CheckBlockedMethod("GetView", proxyContext);
			return GetView_MethodProxy(val, xmlargs, proxyContext);
		case "BulkValidateUpdateListItems":
			isVoid = false;
			CheckBlockedMethod("BulkValidateUpdateListItems", proxyContext);
			return BulkValidateUpdateListItems_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Recycle":
			isVoid = false;
			CheckBlockedMethod("Recycle", proxyContext);
			return Recycle_MethodProxy(val, xmlargs, proxyContext);
		case "GetChanges":
			isVoid = false;
			CheckBlockedMethod("GetChanges", proxyContext);
			return GetChanges_MethodProxy(val, xmlargs, proxyContext);
		case "GetListItemChangesSinceToken":
			isVoid = false;
			CheckBlockedMethod("GetListItemChangesSinceToken", proxyContext);
			return GetListItemChangesSinceToken_MethodProxy(val, xmlargs, proxyContext);
		case "getFileExtendedActivities":
			isVoid = false;
			CheckBlockedMethod("getFileExtendedActivities", proxyContext);
			return getFileExtendedActivities_MethodProxy(val, xmlargs, proxyContext);
		case "RenderExtendedListFormData":
			isVoid = false;
			CheckBlockedMethod("RenderExtendedListFormData", proxyContext);
			return RenderExtendedListFormData_MethodProxy(val, xmlargs, proxyContext);
		case "RenderListFormData":
			isVoid = false;
			CheckBlockedMethod("RenderListFormData", proxyContext);
			return RenderListFormData_MethodProxy(val, xmlargs, proxyContext);
		case "RenderListData":
			isVoid = false;
			CheckBlockedMethod("RenderListData", proxyContext);
			return RenderListData_MethodProxy(val, xmlargs, proxyContext);
		case "RenderListDataAsStream":
			isVoid = false;
			CheckBlockedMethod("RenderListDataAsStream", proxyContext);
			return RenderListDataAsStream_MethodProxy(val, xmlargs, proxyContext);
		case "RenderListFilterData":
			isVoid = false;
			CheckBlockedMethod("RenderListFilterData", proxyContext);
			return RenderListFilterData_MethodProxy(val, xmlargs, proxyContext);
		case "RenderListContextMenuData":
			isVoid = false;
			CheckBlockedMethod("RenderListContextMenuData", proxyContext);
			return RenderListContextMenuData_MethodProxy(val, xmlargs, proxyContext);
		case "GetItems":
			isVoid = false;
			CheckBlockedMethod("GetItems", proxyContext);
			return GetItems_MethodProxy(val, xmlargs, proxyContext);
		case "GetItemById":
			isVoid = false;
			CheckBlockedMethod("GetItemById", proxyContext);
			return GetItemById_MethodProxy(val, xmlargs, proxyContext);
		case "GetItemByStringId":
			isVoid = false;
			CheckBlockedMethod("GetItemByStringId", proxyContext);
			return GetItemByStringId_MethodProxy(val, xmlargs, proxyContext);
		case "SetExemptFromBlockDownloadOfNonViewableFiles":
			isVoid = true;
			CheckBlockedMethod("SetExemptFromBlockDownloadOfNonViewableFiles", proxyContext);
			SetExemptFromBlockDownloadOfNonViewableFiles_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetItemByUniqueId":
			isVoid = false;
			CheckBlockedMethod("GetItemByUniqueId", proxyContext);
			return GetItemByUniqueId_MethodProxy(val, xmlargs, proxyContext);
		case "GetRelatedFields":
			isVoid = false;
			CheckBlockedMethod("GetRelatedFields", proxyContext);
			return GetRelatedFields_MethodProxy(val, xmlargs, proxyContext);
		case "GetRelatedFieldsExtendedData":
			isVoid = false;
			CheckBlockedMethod("GetRelatedFieldsExtendedData", proxyContext);
			return GetRelatedFieldsExtendedData_MethodProxy(val, xmlargs, proxyContext);
		case "AddItem":
			isVoid = false;
			CheckBlockedMethod("AddItem", proxyContext);
			return AddItem_MethodProxy(val, xmlargs, proxyContext);
		case "AddItemUsingPath":
			isVoid = false;
			CheckBlockedMethod("AddItemUsingPath", proxyContext);
			return AddItemUsingPath_MethodProxy(val, xmlargs, proxyContext);
		case "AddValidateUpdateItem":
			isVoid = false;
			CheckBlockedMethod("AddValidateUpdateItem", proxyContext);
			return AddValidateUpdateItem_MethodProxy(val, xmlargs, proxyContext);
		case "AddValidateUpdateItemUsingPath":
			isVoid = false;
			CheckBlockedMethod("AddValidateUpdateItemUsingPath", proxyContext);
			return AddValidateUpdateItemUsingPath_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0889: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c72: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPList val = (SPList)((target is SPList) ? target : null);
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
		case "AllowContentTypes":
			CheckBlockedGetProperty("AllowContentTypes", proxyContext);
			return val.AllowContentTypes;
		case "AllowDeletion":
			CheckBlockedGetProperty("AllowDeletion", proxyContext);
			return val.AllowDeletion;
		case "BaseTemplate":
			CheckBlockedGetProperty("BaseTemplate", proxyContext);
			return val.BaseTemplate_Client;
		case "BaseType":
			CheckBlockedGetProperty("BaseType", proxyContext);
			return val.BaseType;
		case "BrowserFileHandling":
			CheckBlockedGetProperty("BrowserFileHandling", proxyContext);
			return val.BrowserFileHandling;
		case "ContentTypes":
			CheckBlockedGetProperty("ContentTypes", proxyContext);
			return val.ContentTypes;
		case "ContentTypesEnabled":
			CheckBlockedGetProperty("ContentTypesEnabled", proxyContext);
			return val.ContentTypesEnabled;
		case "CrawlNonDefaultViews":
			CheckBlockedGetProperty("CrawlNonDefaultViews", proxyContext);
			return val.CrawlNonDefaultViews;
		case "CreatablesInfo":
			CheckBlockedGetProperty("CreatablesInfo", proxyContext);
			return val.CreatablesInfo;
		case "Created":
			CheckBlockedGetProperty("Created", proxyContext);
			return val.Created;
		case "CurrentChangeToken":
			CheckBlockedGetProperty("CurrentChangeToken", proxyContext);
			return val.CurrentChangeToken;
		case "CustomActionElements":
			CheckBlockedGetProperty("CustomActionElements", proxyContext);
			return val.CustomActionElements;
		case "DataSource":
			CheckBlockedGetProperty("DataSource", proxyContext);
			return val.DataSource;
		case "DefaultContentApprovalWorkflowId":
			CheckBlockedGetProperty("DefaultContentApprovalWorkflowId", proxyContext);
			return val.DefaultContentApprovalWorkflowId;
		case "DefaultDisplayFormUrl":
			CheckBlockedGetProperty("DefaultDisplayFormUrl", proxyContext);
			return val.DefaultDisplayFormUrl;
		case "DefaultEditFormUrl":
			CheckBlockedGetProperty("DefaultEditFormUrl", proxyContext);
			return val.DefaultEditFormUrl;
		case "DefaultItemOpenUseListSetting":
			CheckBlockedGetProperty("DefaultItemOpenUseListSetting", proxyContext);
			return val.DefaultItemOpenUseListSetting;
		case "DefaultNewFormUrl":
			CheckBlockedGetProperty("DefaultNewFormUrl", proxyContext);
			return val.DefaultNewFormUrl;
		case "DefaultView":
			CheckBlockedGetProperty("DefaultView", proxyContext);
			return val.DefaultView;
		case "DefaultViewPath":
			CheckBlockedGetProperty("DefaultViewPath", proxyContext);
			return val.DefaultViewPath;
		case "DefaultViewUrl":
			CheckBlockedGetProperty("DefaultViewUrl", proxyContext);
			return val.DefaultViewUrl;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return val.Description;
		case "DescriptionResource":
			CheckBlockedGetProperty("DescriptionResource", proxyContext);
			return val.DescriptionResource;
		case "Direction":
			CheckBlockedGetProperty("Direction", proxyContext);
			return val.Direction;
		case "DocumentTemplateUrl":
			CheckBlockedGetProperty("DocumentTemplateUrl", proxyContext);
			return val.DocumentTemplateUrl_Client;
		case "DraftVersionVisibility":
			CheckBlockedGetProperty("DraftVersionVisibility", proxyContext);
			return val.DraftVersionVisibility;
		case "EffectiveBasePermissions":
			CheckBlockedGetProperty("EffectiveBasePermissions", proxyContext);
			return val.EffectiveBasePermissions_Client;
		case "EffectiveBasePermissionsForUI":
			CheckBlockedGetProperty("EffectiveBasePermissionsForUI", proxyContext);
			return val.EffectiveBasePermissionsForUI_Client;
		case "EnableAssignToEmail":
			CheckBlockedGetProperty("EnableAssignToEmail", proxyContext);
			return val.EnableAssignToEmail;
		case "EnableAttachments":
			CheckBlockedGetProperty("EnableAttachments", proxyContext);
			return val.EnableAttachments;
		case "EnableFolderCreation":
			CheckBlockedGetProperty("EnableFolderCreation", proxyContext);
			return val.EnableFolderCreation;
		case "EnableMinorVersions":
			CheckBlockedGetProperty("EnableMinorVersions", proxyContext);
			return val.EnableMinorVersions;
		case "EnableModeration":
			CheckBlockedGetProperty("EnableModeration", proxyContext);
			return val.EnableModeration;
		case "EnableVersioning":
			CheckBlockedGetProperty("EnableVersioning", proxyContext);
			return val.EnableVersioning;
		case "EntityTypeName":
			CheckBlockedGetProperty("EntityTypeName", proxyContext);
			return val.EntityTypeName;
		case "EventReceivers":
			CheckBlockedGetProperty("EventReceivers", proxyContext);
			return val.EventReceivers;
		case "ExcludeFromOfflineClient":
			CheckBlockedGetProperty("ExcludeFromOfflineClient", proxyContext);
			return val.ExcludeFromOfflineClient;
		case "ExemptFromBlockDownloadOfNonViewableFiles":
			CheckBlockedGetProperty("ExemptFromBlockDownloadOfNonViewableFiles", proxyContext);
			return val.ExemptFromBlockDownloadOfNonViewableFiles;
		case "Fields":
			CheckBlockedGetProperty("Fields", proxyContext);
			return val.Fields;
		case "FileSavePostProcessingEnabled":
			CheckBlockedGetProperty("FileSavePostProcessingEnabled", proxyContext);
			return val.FileSavePostProcessingEnabled;
		case "ForceCheckout":
			CheckBlockedGetProperty("ForceCheckout", proxyContext);
			return val.ForceCheckout;
		case "Forms":
			CheckBlockedGetProperty("Forms", proxyContext);
			return val.Forms;
		case "HasExternalDataSource":
			CheckBlockedGetProperty("HasExternalDataSource", proxyContext);
			return val.HasExternalDataSource;
		case "Hidden":
			CheckBlockedGetProperty("Hidden", proxyContext);
			return val.Hidden;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.ID;
		case "ImagePath":
			CheckBlockedGetProperty("ImagePath", proxyContext);
			return val.ImagePath;
		case "ImageUrl":
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			return val.ImageUrl;
		case "InformationRightsManagementSettings":
			CheckBlockedGetProperty("InformationRightsManagementSettings", proxyContext);
			return val.InformationRightsManagementSettings;
		case "IrmEnabled":
			CheckBlockedGetProperty("IrmEnabled", proxyContext);
			return val.IrmEnabled;
		case "IrmExpire":
			CheckBlockedGetProperty("IrmExpire", proxyContext);
			return val.IrmExpire;
		case "IrmReject":
			CheckBlockedGetProperty("IrmReject", proxyContext);
			return val.IrmReject;
		case "IsApplicationList":
			CheckBlockedGetProperty("IsApplicationList", proxyContext);
			return val.IsApplicationList;
		case "IsCatalog":
			CheckBlockedGetProperty("IsCatalog", proxyContext);
			return val.IsCatalog_Client;
		case "IsEnterpriseGalleryLibrary":
			CheckBlockedGetProperty("IsEnterpriseGalleryLibrary", proxyContext);
			return val.IsEnterpriseGalleryLibrary;
		case "IsPrivate":
			CheckBlockedGetProperty("IsPrivate", proxyContext);
			return val.IsPrivate;
		case "IsSiteAssetsLibrary":
			CheckBlockedGetProperty("IsSiteAssetsLibrary", proxyContext);
			return val.IsSiteAssetsLibrary;
		case "IsSystemList":
			CheckBlockedGetProperty("IsSystemList", proxyContext);
			return val.IsSystemList;
		case "ItemCount":
			CheckBlockedGetProperty("ItemCount", proxyContext);
			return val.ItemCount;
		case "Items":
			CheckBlockedGetProperty("Items", proxyContext);
			return val.ItemEntitySet;
		case "LastItemDeletedDate":
			CheckBlockedGetProperty("LastItemDeletedDate", proxyContext);
			return val.LastItemDeletedDate;
		case "LastItemModifiedDate":
			CheckBlockedGetProperty("LastItemModifiedDate", proxyContext);
			return val.LastItemModifiedDate;
		case "LastItemUserModifiedDate":
			CheckBlockedGetProperty("LastItemUserModifiedDate", proxyContext);
			return val.LastItemUserModifiedDate;
		case "ListExperienceOptions":
			CheckBlockedGetProperty("ListExperienceOptions", proxyContext);
			return val.ListExperienceOptions;
		case "ListItemEntityTypeFullName":
			CheckBlockedGetProperty("ListItemEntityTypeFullName", proxyContext);
			return val.ListItemEntityTypeFullName;
		case "MajorVersionLimit":
			CheckBlockedGetProperty("MajorVersionLimit", proxyContext);
			return val.MajorVersionLimit;
		case "MajorWithMinorVersionsLimit":
			CheckBlockedGetProperty("MajorWithMinorVersionsLimit", proxyContext);
			return val.MajorWithMinorVersionsLimit;
		case "MultipleDataList":
			CheckBlockedGetProperty("MultipleDataList", proxyContext);
			return val.MultipleDataList;
		case "NoCrawl":
			CheckBlockedGetProperty("NoCrawl", proxyContext);
			return val.NoCrawl;
		case "OnQuickLaunch":
			CheckBlockedGetProperty("OnQuickLaunch", proxyContext);
			return val.OnQuickLaunch;
		case "PageRenderType":
			CheckBlockedGetProperty("PageRenderType", proxyContext);
			return val.PageRenderType;
		case "ParentWeb":
			CheckBlockedGetProperty("ParentWeb", proxyContext);
			return val.ParentWeb;
		case "ParentWebPath":
			CheckBlockedGetProperty("ParentWebPath", proxyContext);
			return val.ParentWebPath;
		case "ParentWebUrl":
			CheckBlockedGetProperty("ParentWebUrl", proxyContext);
			return val.ParentWebUrl;
		case "ParserDisabled":
			CheckBlockedGetProperty("ParserDisabled", proxyContext);
			return val.ParserDisabled;
		case "ReadSecurity":
			CheckBlockedGetProperty("ReadSecurity", proxyContext);
			return val.ReadSecurity;
		case "RootFolder":
			CheckBlockedGetProperty("RootFolder", proxyContext);
			return val.RootFolder;
		case "SchemaXml":
			CheckBlockedGetProperty("SchemaXml", proxyContext);
			return val.SchemaXml;
		case "ServerTemplateCanCreateFolders":
			CheckBlockedGetProperty("ServerTemplateCanCreateFolders", proxyContext);
			return val.ServerTemplateCanCreateFolders;
		case "Subscriptions":
			CheckBlockedGetProperty("Subscriptions", proxyContext);
			return val.Subscriptions;
		case "TemplateFeatureId":
			CheckBlockedGetProperty("TemplateFeatureId", proxyContext);
			return val.TemplateFeatureId;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "TitleResource":
			CheckBlockedGetProperty("TitleResource", proxyContext);
			return val.TitleResource;
		case "UserCustomActions":
			CheckBlockedGetProperty("UserCustomActions", proxyContext);
			return val.UserCustomActions;
		case "ValidationFormula":
			CheckBlockedGetProperty("ValidationFormula", proxyContext);
			return val.ValidationFormula;
		case "ValidationMessage":
			CheckBlockedGetProperty("ValidationMessage", proxyContext);
			return val.ValidationMessage;
		case "Views":
			CheckBlockedGetProperty("Views", proxyContext);
			return val.Views;
		case "WorkflowAssociations":
			CheckBlockedGetProperty("WorkflowAssociations", proxyContext);
			return val.WorkflowAssociations;
		case "WriteSecurity":
			CheckBlockedGetProperty("WriteSecurity", proxyContext);
			return val.WriteSecurity;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPList val = (SPList)((target is SPList) ? target : null);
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
		case "AllowDeletion":
			CheckBlockedSetProperty("AllowDeletion", proxyContext);
			val.AllowDeletion = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ContentTypesEnabled":
			CheckBlockedSetProperty("ContentTypesEnabled", proxyContext);
			val.ContentTypesEnabled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "CrawlNonDefaultViews":
			CheckBlockedSetProperty("CrawlNonDefaultViews", proxyContext);
			val.CrawlNonDefaultViews = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "DefaultContentApprovalWorkflowId":
			CheckBlockedSetProperty("DefaultContentApprovalWorkflowId", proxyContext);
			val.DefaultContentApprovalWorkflowId = DataConverter.ToGuid(node, proxyContext);
			break;
		case "DefaultDisplayFormUrl":
			CheckBlockedSetProperty("DefaultDisplayFormUrl", proxyContext);
			val.DefaultDisplayFormUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "DefaultEditFormUrl":
			CheckBlockedSetProperty("DefaultEditFormUrl", proxyContext);
			val.DefaultEditFormUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "DefaultNewFormUrl":
			CheckBlockedSetProperty("DefaultNewFormUrl", proxyContext);
			val.DefaultNewFormUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = DataConverter.ToString(node, proxyContext);
			break;
		case "Direction":
			CheckBlockedSetProperty("Direction", proxyContext);
			val.Direction = DataConverter.ToString(node, proxyContext);
			break;
		case "DocumentTemplateUrl":
			CheckBlockedSetProperty("DocumentTemplateUrl", proxyContext);
			val.DocumentTemplateUrl_Client = DataConverter.ToString(node, proxyContext);
			break;
		case "DraftVersionVisibility":
			CheckBlockedSetProperty("DraftVersionVisibility", proxyContext);
			val.DraftVersionVisibility = DataConverter.ToEnum<DraftVisibilityType>(node, proxyContext);
			break;
		case "EnableAssignToEmail":
			CheckBlockedSetProperty("EnableAssignToEmail", proxyContext);
			val.EnableAssignToEmail = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "EnableAttachments":
			CheckBlockedSetProperty("EnableAttachments", proxyContext);
			val.EnableAttachments = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "EnableFolderCreation":
			CheckBlockedSetProperty("EnableFolderCreation", proxyContext);
			val.EnableFolderCreation = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "EnableMinorVersions":
			CheckBlockedSetProperty("EnableMinorVersions", proxyContext);
			val.EnableMinorVersions = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "EnableModeration":
			CheckBlockedSetProperty("EnableModeration", proxyContext);
			val.EnableModeration = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "EnableVersioning":
			CheckBlockedSetProperty("EnableVersioning", proxyContext);
			val.EnableVersioning = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ExcludeFromOfflineClient":
			CheckBlockedSetProperty("ExcludeFromOfflineClient", proxyContext);
			val.ExcludeFromOfflineClient = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ExemptFromBlockDownloadOfNonViewableFiles":
			CheckBlockedSetProperty("ExemptFromBlockDownloadOfNonViewableFiles", proxyContext);
			val.ExemptFromBlockDownloadOfNonViewableFiles = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ForceCheckout":
			CheckBlockedSetProperty("ForceCheckout", proxyContext);
			val.ForceCheckout = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Hidden":
			CheckBlockedSetProperty("Hidden", proxyContext);
			val.Hidden = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ImagePath":
			CheckBlockedSetProperty("ImagePath", proxyContext);
			val.ImagePath = DataConverter.GetObject<SPResourcePath>(node, proxyContext);
			break;
		case "ImageUrl":
			CheckBlockedSetProperty("ImageUrl", proxyContext);
			val.ImageUrl = DataConverter.ToString(node, proxyContext);
			break;
		case "IrmEnabled":
			CheckBlockedSetProperty("IrmEnabled", proxyContext);
			val.IrmEnabled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IrmExpire":
			CheckBlockedSetProperty("IrmExpire", proxyContext);
			val.IrmExpire = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IrmReject":
			CheckBlockedSetProperty("IrmReject", proxyContext);
			val.IrmReject = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IsApplicationList":
			CheckBlockedSetProperty("IsApplicationList", proxyContext);
			val.IsApplicationList = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IsEnterpriseGalleryLibrary":
			CheckBlockedSetProperty("IsEnterpriseGalleryLibrary", proxyContext);
			val.IsEnterpriseGalleryLibrary = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "LastItemModifiedDate":
			CheckBlockedSetProperty("LastItemModifiedDate", proxyContext);
			val.LastItemModifiedDate = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "LastItemUserModifiedDate":
			CheckBlockedSetProperty("LastItemUserModifiedDate", proxyContext);
			val.LastItemUserModifiedDate = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "ListExperienceOptions":
			CheckBlockedSetProperty("ListExperienceOptions", proxyContext);
			val.ListExperienceOptions = DataConverter.ToEnum<SPListExperience>(node, proxyContext);
			break;
		case "MajorVersionLimit":
			CheckBlockedSetProperty("MajorVersionLimit", proxyContext);
			val.MajorVersionLimit = DataConverter.ToInt32(node, proxyContext);
			break;
		case "MajorWithMinorVersionsLimit":
			CheckBlockedSetProperty("MajorWithMinorVersionsLimit", proxyContext);
			val.MajorWithMinorVersionsLimit = DataConverter.ToInt32(node, proxyContext);
			break;
		case "MultipleDataList":
			CheckBlockedSetProperty("MultipleDataList", proxyContext);
			val.MultipleDataList = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "NoCrawl":
			CheckBlockedSetProperty("NoCrawl", proxyContext);
			val.NoCrawl = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "OnQuickLaunch":
			CheckBlockedSetProperty("OnQuickLaunch", proxyContext);
			val.OnQuickLaunch = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ParserDisabled":
			CheckBlockedSetProperty("ParserDisabled", proxyContext);
			val.ParserDisabled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ReadSecurity":
			CheckBlockedSetProperty("ReadSecurity", proxyContext);
			val.ReadSecurity = DataConverter.ToInt32(node, proxyContext);
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = DataConverter.ToString(node, proxyContext);
			break;
		case "ValidationFormula":
			CheckBlockedSetProperty("ValidationFormula", proxyContext);
			val.ValidationFormula = DataConverter.ToString(node, proxyContext);
			break;
		case "ValidationMessage":
			CheckBlockedSetProperty("ValidationMessage", proxyContext);
			val.ValidationMessage = DataConverter.ToString(node, proxyContext);
			break;
		case "WriteSecurity":
			CheckBlockedSetProperty("WriteSecurity", proxyContext);
			val.WriteSecurity = DataConverter.ToInt32(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	private static Stream GetListDataAsStream_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPRenderListDataParameters val = DataConverter.GetObject<SPRenderListDataParameters>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPRenderListDataOverrideParameters val2 = DataConverter.GetObject<SPRenderListDataOverrideParameters>(argument, proxyContext);
		return SPList.GetListDataAsStream(text, val, val2);
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetListDataAsStream")
		{
			isVoid = false;
			CheckBlockedMethod("GetListDataAsStream", proxyContext);
			return GetListDataAsStream_MethodProxy(xmlargs, proxyContext);
		}
		throw new ArgumentOutOfRangeException(methodName);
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
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af8: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPList val = (SPList)((target is SPList) ? target : null);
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
		case "AllowContentTypes":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowContentTypes", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowContentTypes, proxyContext);
			break;
		case "AllowDeletion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowDeletion", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowDeletion, proxyContext);
			break;
		case "BaseTemplate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaseTemplate", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.BaseTemplate_Client, proxyContext);
			break;
		case "BaseType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BaseType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPBaseType>(writer, val.BaseType, proxyContext);
			break;
		case "BrowserFileHandling":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BrowserFileHandling", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPBrowserFileHandling>(writer, val.BrowserFileHandling, proxyContext);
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
		case "ContentTypesEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ContentTypesEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ContentTypesEnabled, proxyContext);
			break;
		case "CrawlNonDefaultViews":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CrawlNonDefaultViews", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CrawlNonDefaultViews, proxyContext);
			break;
		case "CreatablesInfo":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CreatablesInfo", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.CreatablesInfo, field.ObjectQuery, proxyContext);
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
		case "CustomActionElements":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomActionElements", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPCustomActionElementCollection>(writer, val.CustomActionElements, proxyContext);
			break;
		case "DataSource":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DataSource", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPListDataSource>(writer, val.DataSource, proxyContext);
			break;
		case "DefaultContentApprovalWorkflowId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultContentApprovalWorkflowId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.DefaultContentApprovalWorkflowId, proxyContext);
			break;
		case "DefaultDisplayFormUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultDisplayFormUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DefaultDisplayFormUrl, proxyContext);
			break;
		case "DefaultEditFormUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultEditFormUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DefaultEditFormUrl, proxyContext);
			break;
		case "DefaultItemOpenUseListSetting":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultItemOpenUseListSetting", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.DefaultItemOpenUseListSetting, proxyContext);
			break;
		case "DefaultNewFormUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultNewFormUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DefaultNewFormUrl, proxyContext);
			break;
		case "DefaultView":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultView", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.DefaultView, field.ObjectQuery, proxyContext);
			break;
		case "DefaultViewPath":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultViewPath", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.DefaultViewPath, proxyContext);
			break;
		case "DefaultViewUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultViewUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DefaultViewUrl, proxyContext);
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
		case "Direction":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Direction", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Direction, proxyContext);
			break;
		case "DocumentTemplateUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DocumentTemplateUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DocumentTemplateUrl_Client, proxyContext);
			break;
		case "DraftVersionVisibility":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DraftVersionVisibility", proxyContext);
			flag = true;
			DataConverter.WriteEnum<DraftVisibilityType>(writer, val.DraftVersionVisibility, proxyContext);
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
		case "EffectiveBasePermissionsForUI":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EffectiveBasePermissionsForUI", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPBasePermissions_Client>(writer, val.EffectiveBasePermissionsForUI_Client, proxyContext);
			break;
		case "EnableAssignToEmail":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnableAssignToEmail", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.EnableAssignToEmail, proxyContext);
			break;
		case "EnableAttachments":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnableAttachments", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.EnableAttachments, proxyContext);
			break;
		case "EnableFolderCreation":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnableFolderCreation", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.EnableFolderCreation, proxyContext);
			break;
		case "EnableMinorVersions":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnableMinorVersions", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.EnableMinorVersions, proxyContext);
			break;
		case "EnableModeration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnableModeration", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.EnableModeration, proxyContext);
			break;
		case "EnableVersioning":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnableVersioning", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.EnableVersioning, proxyContext);
			break;
		case "EntityTypeName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EntityTypeName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.EntityTypeName, proxyContext);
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
		case "ExemptFromBlockDownloadOfNonViewableFiles":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExemptFromBlockDownloadOfNonViewableFiles", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ExemptFromBlockDownloadOfNonViewableFiles, proxyContext);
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
		case "FileSavePostProcessingEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FileSavePostProcessingEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.FileSavePostProcessingEnabled, proxyContext);
			break;
		case "ForceCheckout":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ForceCheckout", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ForceCheckout, proxyContext);
			break;
		case "Forms":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Forms", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Forms, field.ObjectQuery, proxyContext);
			break;
		case "HasExternalDataSource":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HasExternalDataSource", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.HasExternalDataSource, proxyContext);
			break;
		case "Hidden":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Hidden", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Hidden, proxyContext);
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
		case "ImagePath":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ImagePath", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.ImagePath, proxyContext);
			break;
		case "ImageUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ImageUrl, proxyContext);
			break;
		case "InformationRightsManagementSettings":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("InformationRightsManagementSettings", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.InformationRightsManagementSettings, field.ObjectQuery, proxyContext);
			break;
		case "IrmEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IrmEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IrmEnabled, proxyContext);
			break;
		case "IrmExpire":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IrmExpire", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IrmExpire, proxyContext);
			break;
		case "IrmReject":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IrmReject", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IrmReject, proxyContext);
			break;
		case "IsApplicationList":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsApplicationList", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsApplicationList, proxyContext);
			break;
		case "IsCatalog":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsCatalog", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsCatalog_Client, proxyContext);
			break;
		case "IsEnterpriseGalleryLibrary":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsEnterpriseGalleryLibrary", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsEnterpriseGalleryLibrary, proxyContext);
			break;
		case "IsPrivate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsPrivate", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsPrivate, proxyContext);
			break;
		case "IsSiteAssetsLibrary":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsSiteAssetsLibrary", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsSiteAssetsLibrary, proxyContext);
			break;
		case "IsSystemList":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsSystemList", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsSystemList, proxyContext);
			break;
		case "ItemCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ItemCount", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.ItemCount, proxyContext);
			break;
		case "Items":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Items", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ItemEntitySet, field.ObjectQuery, proxyContext);
			break;
		case "LastItemDeletedDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LastItemDeletedDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.LastItemDeletedDate, proxyContext);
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
		case "ListExperienceOptions":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListExperienceOptions", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPListExperience>(writer, val.ListExperienceOptions, proxyContext);
			break;
		case "ListItemEntityTypeFullName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListItemEntityTypeFullName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ListItemEntityTypeFullName, proxyContext);
			break;
		case "MajorVersionLimit":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MajorVersionLimit", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.MajorVersionLimit, proxyContext);
			break;
		case "MajorWithMinorVersionsLimit":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MajorWithMinorVersionsLimit", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.MajorWithMinorVersionsLimit, proxyContext);
			break;
		case "MultipleDataList":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MultipleDataList", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.MultipleDataList, proxyContext);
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
		case "OnQuickLaunch":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OnQuickLaunch", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.OnQuickLaunch, proxyContext);
			break;
		case "PageRenderType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PageRenderType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<ListPageRenderType>(writer, val.PageRenderType, proxyContext);
			break;
		case "ParentWeb":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ParentWeb", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ParentWeb, field.ObjectQuery, proxyContext);
			break;
		case "ParentWebPath":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ParentWebPath", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.ParentWebPath, proxyContext);
			break;
		case "ParentWebUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ParentWebUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ParentWebUrl, proxyContext);
			break;
		case "ParserDisabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ParserDisabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ParserDisabled, proxyContext);
			break;
		case "ReadSecurity":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ReadSecurity", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.ReadSecurity, proxyContext);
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
		case "SchemaXml":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SchemaXml", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.SchemaXml, proxyContext);
			break;
		case "ServerTemplateCanCreateFolders":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ServerTemplateCanCreateFolders", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ServerTemplateCanCreateFolders, proxyContext);
			break;
		case "Subscriptions":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Subscriptions", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Subscriptions, field.ObjectQuery, proxyContext);
			break;
		case "TemplateFeatureId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TemplateFeatureId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.TemplateFeatureId, proxyContext);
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
		case "UserCustomActions":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UserCustomActions", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.UserCustomActions, field.ObjectQuery, proxyContext);
			break;
		case "ValidationFormula":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ValidationFormula", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ValidationFormula, proxyContext);
			break;
		case "ValidationMessage":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ValidationMessage", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ValidationMessage, proxyContext);
			break;
		case "Views":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Views", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Views, field.ObjectQuery, proxyContext);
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
		case "WriteSecurity":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WriteSecurity", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.WriteSecurity, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d4: Unknown result type (might be due to invalid IL or missing references)
		SPList val = (SPList)((target is SPList) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AllowContentTypes", proxyContext);
			writer.WriteName("AllowContentTypes");
			proxyContext.BeginPerformanceMarker("AllowContentTypes");
			DataConverter.WriteBoolean(writer, val.AllowContentTypes, proxyContext);
			proxyContext.EndPerformanceMarker("AllowContentTypes");
			CheckBlockedGetProperty("BaseTemplate", proxyContext);
			writer.WriteName("BaseTemplate");
			proxyContext.BeginPerformanceMarker("BaseTemplate");
			DataConverter.WriteInt32(writer, val.BaseTemplate_Client, proxyContext);
			proxyContext.EndPerformanceMarker("BaseTemplate");
			CheckBlockedGetProperty("BaseType", proxyContext);
			writer.WriteName("BaseType");
			proxyContext.BeginPerformanceMarker("BaseType");
			DataConverter.WriteEnum<SPBaseType>(writer, val.BaseType, proxyContext);
			proxyContext.EndPerformanceMarker("BaseType");
			CheckBlockedGetProperty("ContentTypesEnabled", proxyContext);
			writer.WriteName("ContentTypesEnabled");
			proxyContext.BeginPerformanceMarker("ContentTypesEnabled");
			DataConverter.WriteBoolean(writer, val.ContentTypesEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("ContentTypesEnabled");
			CheckBlockedGetProperty("CrawlNonDefaultViews", proxyContext);
			writer.WriteName("CrawlNonDefaultViews");
			proxyContext.BeginPerformanceMarker("CrawlNonDefaultViews");
			DataConverter.WriteBoolean(writer, val.CrawlNonDefaultViews, proxyContext);
			proxyContext.EndPerformanceMarker("CrawlNonDefaultViews");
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
			CheckBlockedGetProperty("CustomActionElements", proxyContext);
			writer.WriteName("CustomActionElements");
			proxyContext.BeginPerformanceMarker("CustomActionElements");
			DataConverter.WriteAsJson<SPCustomActionElementCollection>(writer, val.CustomActionElements, proxyContext);
			proxyContext.EndPerformanceMarker("CustomActionElements");
			CheckBlockedGetProperty("DefaultContentApprovalWorkflowId", proxyContext);
			writer.WriteName("DefaultContentApprovalWorkflowId");
			proxyContext.BeginPerformanceMarker("DefaultContentApprovalWorkflowId");
			DataConverter.WriteGuid(writer, val.DefaultContentApprovalWorkflowId, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultContentApprovalWorkflowId");
			CheckBlockedGetProperty("DefaultItemOpenUseListSetting", proxyContext);
			writer.WriteName("DefaultItemOpenUseListSetting");
			proxyContext.BeginPerformanceMarker("DefaultItemOpenUseListSetting");
			DataConverter.WriteBoolean(writer, val.DefaultItemOpenUseListSetting, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultItemOpenUseListSetting");
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, val.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("Direction", proxyContext);
			writer.WriteName("Direction");
			proxyContext.BeginPerformanceMarker("Direction");
			DataConverter.WriteString(writer, val.Direction, proxyContext);
			proxyContext.EndPerformanceMarker("Direction");
			CheckBlockedGetProperty("DocumentTemplateUrl", proxyContext);
			writer.WriteName("DocumentTemplateUrl");
			proxyContext.BeginPerformanceMarker("DocumentTemplateUrl");
			DataConverter.WriteString(writer, val.DocumentTemplateUrl_Client, proxyContext);
			proxyContext.EndPerformanceMarker("DocumentTemplateUrl");
			CheckBlockedGetProperty("DraftVersionVisibility", proxyContext);
			writer.WriteName("DraftVersionVisibility");
			proxyContext.BeginPerformanceMarker("DraftVersionVisibility");
			DataConverter.WriteEnum<DraftVisibilityType>(writer, val.DraftVersionVisibility, proxyContext);
			proxyContext.EndPerformanceMarker("DraftVersionVisibility");
			CheckBlockedGetProperty("EnableAttachments", proxyContext);
			writer.WriteName("EnableAttachments");
			proxyContext.BeginPerformanceMarker("EnableAttachments");
			DataConverter.WriteBoolean(writer, val.EnableAttachments, proxyContext);
			proxyContext.EndPerformanceMarker("EnableAttachments");
			CheckBlockedGetProperty("EnableFolderCreation", proxyContext);
			writer.WriteName("EnableFolderCreation");
			proxyContext.BeginPerformanceMarker("EnableFolderCreation");
			DataConverter.WriteBoolean(writer, val.EnableFolderCreation, proxyContext);
			proxyContext.EndPerformanceMarker("EnableFolderCreation");
			CheckBlockedGetProperty("EnableMinorVersions", proxyContext);
			writer.WriteName("EnableMinorVersions");
			proxyContext.BeginPerformanceMarker("EnableMinorVersions");
			DataConverter.WriteBoolean(writer, val.EnableMinorVersions, proxyContext);
			proxyContext.EndPerformanceMarker("EnableMinorVersions");
			CheckBlockedGetProperty("EnableModeration", proxyContext);
			writer.WriteName("EnableModeration");
			proxyContext.BeginPerformanceMarker("EnableModeration");
			DataConverter.WriteBoolean(writer, val.EnableModeration, proxyContext);
			proxyContext.EndPerformanceMarker("EnableModeration");
			CheckBlockedGetProperty("EnableVersioning", proxyContext);
			writer.WriteName("EnableVersioning");
			proxyContext.BeginPerformanceMarker("EnableVersioning");
			DataConverter.WriteBoolean(writer, val.EnableVersioning, proxyContext);
			proxyContext.EndPerformanceMarker("EnableVersioning");
			CheckBlockedGetProperty("EntityTypeName", proxyContext);
			writer.WriteName("EntityTypeName");
			proxyContext.BeginPerformanceMarker("EntityTypeName");
			DataConverter.WriteString(writer, val.EntityTypeName, proxyContext);
			proxyContext.EndPerformanceMarker("EntityTypeName");
			CheckBlockedGetProperty("ExemptFromBlockDownloadOfNonViewableFiles", proxyContext);
			writer.WriteName("ExemptFromBlockDownloadOfNonViewableFiles");
			proxyContext.BeginPerformanceMarker("ExemptFromBlockDownloadOfNonViewableFiles");
			DataConverter.WriteBoolean(writer, val.ExemptFromBlockDownloadOfNonViewableFiles, proxyContext);
			proxyContext.EndPerformanceMarker("ExemptFromBlockDownloadOfNonViewableFiles");
			CheckBlockedGetProperty("FileSavePostProcessingEnabled", proxyContext);
			writer.WriteName("FileSavePostProcessingEnabled");
			proxyContext.BeginPerformanceMarker("FileSavePostProcessingEnabled");
			DataConverter.WriteBoolean(writer, val.FileSavePostProcessingEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("FileSavePostProcessingEnabled");
			CheckBlockedGetProperty("ForceCheckout", proxyContext);
			writer.WriteName("ForceCheckout");
			proxyContext.BeginPerformanceMarker("ForceCheckout");
			DataConverter.WriteBoolean(writer, val.ForceCheckout, proxyContext);
			proxyContext.EndPerformanceMarker("ForceCheckout");
			CheckBlockedGetProperty("HasExternalDataSource", proxyContext);
			writer.WriteName("HasExternalDataSource");
			proxyContext.BeginPerformanceMarker("HasExternalDataSource");
			DataConverter.WriteBoolean(writer, val.HasExternalDataSource, proxyContext);
			proxyContext.EndPerformanceMarker("HasExternalDataSource");
			CheckBlockedGetProperty("Hidden", proxyContext);
			writer.WriteName("Hidden");
			proxyContext.BeginPerformanceMarker("Hidden");
			DataConverter.WriteBoolean(writer, val.Hidden, proxyContext);
			proxyContext.EndPerformanceMarker("Hidden");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, val.ID, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("ImagePath", proxyContext);
			writer.WriteName("ImagePath");
			proxyContext.BeginPerformanceMarker("ImagePath");
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.ImagePath, proxyContext);
			proxyContext.EndPerformanceMarker("ImagePath");
			CheckBlockedGetProperty("ImageUrl", proxyContext);
			writer.WriteName("ImageUrl");
			proxyContext.BeginPerformanceMarker("ImageUrl");
			DataConverter.WriteString(writer, val.ImageUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ImageUrl");
			CheckBlockedGetProperty("IrmEnabled", proxyContext);
			writer.WriteName("IrmEnabled");
			proxyContext.BeginPerformanceMarker("IrmEnabled");
			DataConverter.WriteBoolean(writer, val.IrmEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("IrmEnabled");
			CheckBlockedGetProperty("IrmExpire", proxyContext);
			writer.WriteName("IrmExpire");
			proxyContext.BeginPerformanceMarker("IrmExpire");
			DataConverter.WriteBoolean(writer, val.IrmExpire, proxyContext);
			proxyContext.EndPerformanceMarker("IrmExpire");
			CheckBlockedGetProperty("IrmReject", proxyContext);
			writer.WriteName("IrmReject");
			proxyContext.BeginPerformanceMarker("IrmReject");
			DataConverter.WriteBoolean(writer, val.IrmReject, proxyContext);
			proxyContext.EndPerformanceMarker("IrmReject");
			CheckBlockedGetProperty("IsApplicationList", proxyContext);
			writer.WriteName("IsApplicationList");
			proxyContext.BeginPerformanceMarker("IsApplicationList");
			DataConverter.WriteBoolean(writer, val.IsApplicationList, proxyContext);
			proxyContext.EndPerformanceMarker("IsApplicationList");
			CheckBlockedGetProperty("IsCatalog", proxyContext);
			writer.WriteName("IsCatalog");
			proxyContext.BeginPerformanceMarker("IsCatalog");
			DataConverter.WriteBoolean(writer, val.IsCatalog_Client, proxyContext);
			proxyContext.EndPerformanceMarker("IsCatalog");
			CheckBlockedGetProperty("IsPrivate", proxyContext);
			writer.WriteName("IsPrivate");
			proxyContext.BeginPerformanceMarker("IsPrivate");
			DataConverter.WriteBoolean(writer, val.IsPrivate, proxyContext);
			proxyContext.EndPerformanceMarker("IsPrivate");
			CheckBlockedGetProperty("ItemCount", proxyContext);
			writer.WriteName("ItemCount");
			proxyContext.BeginPerformanceMarker("ItemCount");
			DataConverter.WriteInt32(writer, val.ItemCount, proxyContext);
			proxyContext.EndPerformanceMarker("ItemCount");
			CheckBlockedGetProperty("LastItemDeletedDate", proxyContext);
			writer.WriteName("LastItemDeletedDate");
			proxyContext.BeginPerformanceMarker("LastItemDeletedDate");
			DataConverter.WriteDateTime(writer, val.LastItemDeletedDate, proxyContext);
			proxyContext.EndPerformanceMarker("LastItemDeletedDate");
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
			CheckBlockedGetProperty("ListExperienceOptions", proxyContext);
			writer.WriteName("ListExperienceOptions");
			proxyContext.BeginPerformanceMarker("ListExperienceOptions");
			DataConverter.WriteEnum<SPListExperience>(writer, val.ListExperienceOptions, proxyContext);
			proxyContext.EndPerformanceMarker("ListExperienceOptions");
			CheckBlockedGetProperty("ListItemEntityTypeFullName", proxyContext);
			writer.WriteName("ListItemEntityTypeFullName");
			proxyContext.BeginPerformanceMarker("ListItemEntityTypeFullName");
			DataConverter.WriteString(writer, val.ListItemEntityTypeFullName, proxyContext);
			proxyContext.EndPerformanceMarker("ListItemEntityTypeFullName");
			CheckBlockedGetProperty("MajorVersionLimit", proxyContext);
			writer.WriteName("MajorVersionLimit");
			proxyContext.BeginPerformanceMarker("MajorVersionLimit");
			DataConverter.WriteInt32(writer, val.MajorVersionLimit, proxyContext);
			proxyContext.EndPerformanceMarker("MajorVersionLimit");
			CheckBlockedGetProperty("MajorWithMinorVersionsLimit", proxyContext);
			writer.WriteName("MajorWithMinorVersionsLimit");
			proxyContext.BeginPerformanceMarker("MajorWithMinorVersionsLimit");
			DataConverter.WriteInt32(writer, val.MajorWithMinorVersionsLimit, proxyContext);
			proxyContext.EndPerformanceMarker("MajorWithMinorVersionsLimit");
			CheckBlockedGetProperty("MultipleDataList", proxyContext);
			writer.WriteName("MultipleDataList");
			proxyContext.BeginPerformanceMarker("MultipleDataList");
			DataConverter.WriteBoolean(writer, val.MultipleDataList, proxyContext);
			proxyContext.EndPerformanceMarker("MultipleDataList");
			CheckBlockedGetProperty("NoCrawl", proxyContext);
			writer.WriteName("NoCrawl");
			proxyContext.BeginPerformanceMarker("NoCrawl");
			DataConverter.WriteBoolean(writer, val.NoCrawl, proxyContext);
			proxyContext.EndPerformanceMarker("NoCrawl");
			CheckBlockedGetProperty("ParentWebPath", proxyContext);
			writer.WriteName("ParentWebPath");
			proxyContext.BeginPerformanceMarker("ParentWebPath");
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.ParentWebPath, proxyContext);
			proxyContext.EndPerformanceMarker("ParentWebPath");
			CheckBlockedGetProperty("ParentWebUrl", proxyContext);
			writer.WriteName("ParentWebUrl");
			proxyContext.BeginPerformanceMarker("ParentWebUrl");
			DataConverter.WriteString(writer, val.ParentWebUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ParentWebUrl");
			CheckBlockedGetProperty("ParserDisabled", proxyContext);
			writer.WriteName("ParserDisabled");
			proxyContext.BeginPerformanceMarker("ParserDisabled");
			DataConverter.WriteBoolean(writer, val.ParserDisabled, proxyContext);
			proxyContext.EndPerformanceMarker("ParserDisabled");
			CheckBlockedGetProperty("ServerTemplateCanCreateFolders", proxyContext);
			writer.WriteName("ServerTemplateCanCreateFolders");
			proxyContext.BeginPerformanceMarker("ServerTemplateCanCreateFolders");
			DataConverter.WriteBoolean(writer, val.ServerTemplateCanCreateFolders, proxyContext);
			proxyContext.EndPerformanceMarker("ServerTemplateCanCreateFolders");
			CheckBlockedGetProperty("TemplateFeatureId", proxyContext);
			writer.WriteName("TemplateFeatureId");
			proxyContext.BeginPerformanceMarker("TemplateFeatureId");
			DataConverter.WriteGuid(writer, val.TemplateFeatureId, proxyContext);
			proxyContext.EndPerformanceMarker("TemplateFeatureId");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPList val = (SPList)((target is SPList) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPList val = (SPList)((target is SPList) ? target : null);
		if (val == null)
		{
			return null;
		}
		return SPObjectUrlPath.GetUrlPath(val);
	}

	protected override string GetObjectVersion(object target)
	{
		SPList val = (SPList)((target is SPList) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.Version.ToString(CultureInfo.InvariantCulture);
	}

	protected override string GetObjectETag(object target)
	{
		SPList val = (SPList)((target is SPList) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.Version.ToString(CultureInfo.InvariantCulture);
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

	private static string GetSpecialFolderUrl_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SpecialFolderType val = argument.ConvertTo<SpecialFolderType>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		Guid guid = argument.ConvertTo<Guid>();
		return target.GetSpecialFolderUrl(val, flag, guid);
	}

	private static string GetWebDavUrl_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetWebDavUrl(text);
	}

	private static SPCheckedOutFileCollection GetCheckedOutFiles_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetCheckedOutFiles();
	}

	private static SPBasePermissions_Client GetUserEffectivePermissions_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetUserEffectivePermissions_Client(text);
	}

	private static void ResetRoleInheritance_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		((SPSecurableObject)target).ResetRoleInheritance();
	}

	private static void BreakRoleInheritance_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag2 = argument.ConvertTo<bool>();
		((SPSecurableObject)target).BreakRoleInheritance(flag, flag2);
	}

	private static SPListBloomFilter GetBloomFilter_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		return target.GetBloomFilter(num);
	}

	private static SPListBloomFilter GetBloomFilterWithCustomFields_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		List<string> list = argument.ConvertTo<List<string>>();
		return target.GetBloomFilterWithCustomFields(num, list);
	}

	private static string SaveAsNewView_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		Uri uri = argument.ConvertTo<Uri>();
		return target.SaveAsNewView(text, text2, flag, uri);
	}

	private static SPView CreateMappedView_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppViewCreationInfo val = argument.ConvertTo<SPAppViewCreationInfo>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPVisualizationAppTarget val2 = argument.ConvertTo<SPVisualizationAppTarget>();
		return target.CreateMappedView(val, val2);
	}

	private static SPVisualizationAppSynchronizationResult ValidateAppName_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.ValidateAppName(text);
	}

	private static SPView PublishMappedView_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPVisualizationAppTarget val = argument.ConvertTo<SPVisualizationAppTarget>();
		return target.PublishMappedView(guid, val);
	}

	private static SPView UnpublishMappedView_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPVisualizationAppTarget val = argument.ConvertTo<SPVisualizationAppTarget>();
		return target.UnpublishMappedView(guid, val);
	}

	private static SPVisualizationAppSynchronizationResult GetMappedApp_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPVisualizationAppTarget val = argument.ConvertTo<SPVisualizationAppTarget>();
		return target.GetMappedApp(guid, val);
	}

	private static SPVisualizationAppSynchronizationResult GetMappedApps_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPVisualizationAppTarget val = argument.ConvertTo<SPVisualizationAppTarget>();
		return target.GetMappedApps(val);
	}

	private static SPFlowSynchronizationResult SyncFlowTemplates_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.SyncFlowTemplates(text);
	}

	private static SPFlowSynchronizationResult SyncFlowInstances_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.SyncFlowInstances();
	}

	private static SPFlowSynchronizationResult SyncFlowInstance_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.SyncFlowInstance(guid);
	}

	private static SPFlowSynchronizationResult SyncFlowCallbackUrl_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.SyncFlowCallbackUrl(text);
	}

	private static string CreateDocumentAndGetEditLink_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = argument.ConvertTo<string>();
		return target.CreateDocumentAndGetEditLink(text, text2, num, text3);
	}

	private static string CreateDocumentWithDefaultName_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		return target.CreateDocumentWithDefaultName(text, text2);
	}

	private static SPListItem CreateDocument_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFolder val = argument.ConvertTo<SPFolder>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPDocumentTemplateType val2 = argument.ConvertTo<SPDocumentTemplateType>();
		return target.CreateDocument(text, val, val2);
	}

	private static SPListItem CreateDocumentFromTemplateStream_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFolder val = argument.ConvertTo<SPFolder>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		Stream stream = argument.ConvertTo<Stream>();
		return target.CreateDocument(text, val, text2, stream);
	}

	private static SPListItem CreateDocumentFromTemplateBytes_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFolder val = argument.ConvertTo<SPFolder>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		byte[] array = argument.ConvertTo<byte[]>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text2 = argument.ConvertTo<string>();
		return target.CreateDocument(text, val, array, text2);
	}

	private static SPListItem CreateDocumentFromTemplate_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFolder val = argument.ConvertTo<SPFolder>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		return target.CreateDocument(text, val, text2);
	}

	private static SPListItem CreateDocumentFromTemplateUsingPath_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPFolder val2 = argument.ConvertTo<SPFolder>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPResourcePath val3 = argument.ConvertTo<SPResourcePath>();
		return target.CreateDocument(val, val2, val3);
	}

	private static void SaveAsTemplate_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text3 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag = argument.ConvertTo<bool>();
		target.SaveAsTemplate(text, text2, text3, flag);
	}

	private static int ReserveListItemId_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.ReserveListItemId();
	}

	private static void Update_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static SPView GetView_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.GetView(guid);
	}

	private static List<SPListItemFormUpdateValue> BulkValidateUpdateListItems_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		List<int> list = argument.ConvertTo<List<int>>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		List<SPListItemFormUpdateValue> list2 = argument.ConvertTo<List<SPListItemFormUpdateValue>>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		string text2 = argument.ConvertTo<string>();
		return target.BulkValidateUpdateListItems_Client(list, list2, flag, text, text2);
	}

	private static void DeleteObject_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static Guid Recycle_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.Recycle();
	}

	private static SPChangeCollection GetChanges_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPChangeQuery val = argument.ConvertTo<SPChangeQuery>();
		return target.GetChanges(val);
	}

	private static Stream GetListItemChangesSinceToken_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPChangeLogItemQuery val = argument.ConvertTo<SPChangeLogItemQuery>();
		return target.GetListItemChangesSinceToken(val);
	}

	private static SPActivityEntitySet getFileExtendedActivities_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		List<Guid> list = argument.ConvertTo<List<Guid>>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		return target.GetFileExtendedActivities(list, flag);
	}

	private static string RenderExtendedListFormData_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num2 = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		SPRenderExtendedListFormDataOptions val = argument.ConvertTo<SPRenderExtendedListFormDataOptions>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		int num3 = argument.ConvertTo<int>();
		return target.RenderExtendedListFormData(num, text, num2, val, num3);
	}

	private static string RenderListFormData_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num2 = argument.ConvertTo<int>();
		return target.RenderListFormData(num, text, num2);
	}

	private static string RenderListData_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.RenderListData(text);
	}

	private static Stream RenderListDataAsStream_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPRenderListDataParameters val = argument.ConvertTo<SPRenderListDataParameters>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPRenderListDataOverrideParameters val2 = argument.ConvertTo<SPRenderListDataOverrideParameters>();
		return target.RenderListDataAsStream(val, val2);
	}

	private static Stream RenderListFilterData_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPRenderListFilterDataParameters val = argument.ConvertTo<SPRenderListFilterDataParameters>();
		return target.RenderListFilterData(val);
	}

	private static Stream RenderListContextMenuData_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPRenderListContextMenuDataParameters val = argument.ConvertTo<SPRenderListContextMenuDataParameters>();
		return target.RenderListContextMenuData(val);
	}

	private static SPListItemCollection GetItems_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPQuery val = argument.ConvertTo<SPQuery>();
		return target.GetItems(val);
	}

	private static SPListItem GetItemById_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		return target.GetItemById_Client(num);
	}

	private static SPListItem GetItemByStringId_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetItemByStringId_Client(text);
	}

	private static void SetExemptFromBlockDownloadOfNonViewableFiles_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool exemptFromBlockDownloadOfNonViewableFiles = argument.ConvertTo<bool>();
		target.SetExemptFromBlockDownloadOfNonViewableFiles(exemptFromBlockDownloadOfNonViewableFiles);
	}

	private static SPListItem GetItemByUniqueId_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.GetItemByUniqueId_Client(guid);
	}

	private static SPRelatedFieldCollection GetRelatedFields_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetRelatedFields();
	}

	private static SPRelatedFieldExtendedDataCollection GetRelatedFieldsExtendedData_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetRelatedFieldsExtendedData_Client();
	}

	private static SPListItem AddItem_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItemCreationInformation val = argument.ConvertTo<SPListItemCreationInformation>();
		return target.AddItem(val);
	}

	private static SPListItem AddItemUsingPath_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItemCreationInformationUsingPath val = argument.ConvertTo<SPListItemCreationInformationUsingPath>();
		return target.AddItemUsingPath(val);
	}

	private static List<SPListItemFormUpdateValue> AddValidateUpdateItem_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItemCreationInformation val = argument.ConvertTo<SPListItemCreationInformation>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		List<SPListItemFormUpdateValue> list = argument.ConvertTo<List<SPListItemFormUpdateValue>>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text = argument.ConvertTo<string>();
		return target.AddValidateUpdateItem(val, list, flag, text);
	}

	private static List<SPListItemFormUpdateValue> AddValidateUpdateItemUsingPath_MethodProxy(SPList target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItemCreationInformationUsingPath val = argument.ConvertTo<SPListItemCreationInformationUsingPath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		List<SPListItemFormUpdateValue> list = argument.ConvertTo<List<SPListItemFormUpdateValue>>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text = argument.ConvertTo<string>();
		return target.AddValidateUpdateItem(val, list, flag, text);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPList val = (SPList)((target is SPList) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetSpecialFolderUrl":
			isVoid = false;
			CheckBlockedMethod("GetSpecialFolderUrl", proxyContext);
			return GetSpecialFolderUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetWebDavUrl":
			isVoid = false;
			CheckBlockedMethod("GetWebDavUrl", proxyContext);
			return GetWebDavUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetCheckedOutFiles":
			isVoid = false;
			CheckBlockedMethod("GetCheckedOutFiles", proxyContext);
			return GetCheckedOutFiles_MethodProxy(val, xmlargs, proxyContext);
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
		case "GetBloomFilter":
			isVoid = false;
			CheckBlockedMethod("GetBloomFilter", proxyContext);
			return GetBloomFilter_MethodProxy(val, xmlargs, proxyContext);
		case "GetBloomFilterWithCustomFields":
			isVoid = false;
			CheckBlockedMethod("GetBloomFilterWithCustomFields", proxyContext);
			return GetBloomFilterWithCustomFields_MethodProxy(val, xmlargs, proxyContext);
		case "SaveAsNewView":
			isVoid = false;
			CheckBlockedMethod("SaveAsNewView", proxyContext);
			return SaveAsNewView_MethodProxy(val, xmlargs, proxyContext);
		case "CreateMappedView":
			isVoid = false;
			CheckBlockedMethod("CreateMappedView", proxyContext);
			return CreateMappedView_MethodProxy(val, xmlargs, proxyContext);
		case "ValidateAppName":
			isVoid = false;
			CheckBlockedMethod("ValidateAppName", proxyContext);
			return ValidateAppName_MethodProxy(val, xmlargs, proxyContext);
		case "PublishMappedView":
			isVoid = false;
			CheckBlockedMethod("PublishMappedView", proxyContext);
			return PublishMappedView_MethodProxy(val, xmlargs, proxyContext);
		case "UnpublishMappedView":
			isVoid = false;
			CheckBlockedMethod("UnpublishMappedView", proxyContext);
			return UnpublishMappedView_MethodProxy(val, xmlargs, proxyContext);
		case "GetMappedApp":
			isVoid = false;
			CheckBlockedMethod("GetMappedApp", proxyContext);
			return GetMappedApp_MethodProxy(val, xmlargs, proxyContext);
		case "GetMappedApps":
			isVoid = false;
			CheckBlockedMethod("GetMappedApps", proxyContext);
			return GetMappedApps_MethodProxy(val, xmlargs, proxyContext);
		case "SyncFlowTemplates":
			isVoid = false;
			CheckBlockedMethod("SyncFlowTemplates", proxyContext);
			return SyncFlowTemplates_MethodProxy(val, xmlargs, proxyContext);
		case "SyncFlowInstances":
			isVoid = false;
			CheckBlockedMethod("SyncFlowInstances", proxyContext);
			return SyncFlowInstances_MethodProxy(val, xmlargs, proxyContext);
		case "SyncFlowInstance":
			isVoid = false;
			CheckBlockedMethod("SyncFlowInstance", proxyContext);
			return SyncFlowInstance_MethodProxy(val, xmlargs, proxyContext);
		case "SyncFlowCallbackUrl":
			isVoid = false;
			CheckBlockedMethod("SyncFlowCallbackUrl", proxyContext);
			return SyncFlowCallbackUrl_MethodProxy(val, xmlargs, proxyContext);
		case "CreateDocumentAndGetEditLink":
			isVoid = false;
			CheckBlockedMethod("CreateDocumentAndGetEditLink", proxyContext);
			return CreateDocumentAndGetEditLink_MethodProxy(val, xmlargs, proxyContext);
		case "CreateDocumentWithDefaultName":
			isVoid = false;
			CheckBlockedMethod("CreateDocumentWithDefaultName", proxyContext);
			return CreateDocumentWithDefaultName_MethodProxy(val, xmlargs, proxyContext);
		case "CreateDocument":
			isVoid = false;
			CheckBlockedMethod("CreateDocument", proxyContext);
			return CreateDocument_MethodProxy(val, xmlargs, proxyContext);
		case "CreateDocumentFromTemplateStream":
			isVoid = false;
			CheckBlockedMethod("CreateDocumentFromTemplateStream", proxyContext);
			return CreateDocumentFromTemplateStream_MethodProxy(val, xmlargs, proxyContext);
		case "CreateDocumentFromTemplateBytes":
			isVoid = false;
			CheckBlockedMethod("CreateDocumentFromTemplateBytes", proxyContext);
			return CreateDocumentFromTemplateBytes_MethodProxy(val, xmlargs, proxyContext);
		case "CreateDocumentFromTemplate":
			isVoid = false;
			CheckBlockedMethod("CreateDocumentFromTemplate", proxyContext);
			return CreateDocumentFromTemplate_MethodProxy(val, xmlargs, proxyContext);
		case "CreateDocumentFromTemplateUsingPath":
			isVoid = false;
			CheckBlockedMethod("CreateDocumentFromTemplateUsingPath", proxyContext);
			return CreateDocumentFromTemplateUsingPath_MethodProxy(val, xmlargs, proxyContext);
		case "SaveAsTemplate":
			isVoid = true;
			CheckBlockedMethod("SaveAsTemplate", proxyContext);
			SaveAsTemplate_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ReserveListItemId":
			isVoid = false;
			CheckBlockedMethod("ReserveListItemId", proxyContext);
			return ReserveListItemId_MethodProxy(val, xmlargs, proxyContext);
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetView":
			isVoid = false;
			CheckBlockedMethod("GetView", proxyContext);
			return GetView_MethodProxy(val, xmlargs, proxyContext);
		case "BulkValidateUpdateListItems":
			isVoid = false;
			CheckBlockedMethod("BulkValidateUpdateListItems", proxyContext);
			return BulkValidateUpdateListItems_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Recycle":
			isVoid = false;
			CheckBlockedMethod("Recycle", proxyContext);
			return Recycle_MethodProxy(val, xmlargs, proxyContext);
		case "GetChanges":
			isVoid = false;
			CheckBlockedMethod("GetChanges", proxyContext);
			return GetChanges_MethodProxy(val, xmlargs, proxyContext);
		case "GetListItemChangesSinceToken":
			isVoid = false;
			CheckBlockedMethod("GetListItemChangesSinceToken", proxyContext);
			return GetListItemChangesSinceToken_MethodProxy(val, xmlargs, proxyContext);
		case "getFileExtendedActivities":
			isVoid = false;
			CheckBlockedMethod("getFileExtendedActivities", proxyContext);
			return getFileExtendedActivities_MethodProxy(val, xmlargs, proxyContext);
		case "RenderExtendedListFormData":
			isVoid = false;
			CheckBlockedMethod("RenderExtendedListFormData", proxyContext);
			return RenderExtendedListFormData_MethodProxy(val, xmlargs, proxyContext);
		case "RenderListFormData":
			isVoid = false;
			CheckBlockedMethod("RenderListFormData", proxyContext);
			return RenderListFormData_MethodProxy(val, xmlargs, proxyContext);
		case "RenderListData":
			isVoid = false;
			CheckBlockedMethod("RenderListData", proxyContext);
			return RenderListData_MethodProxy(val, xmlargs, proxyContext);
		case "RenderListDataAsStream":
			isVoid = false;
			CheckBlockedMethod("RenderListDataAsStream", proxyContext);
			return RenderListDataAsStream_MethodProxy(val, xmlargs, proxyContext);
		case "RenderListFilterData":
			isVoid = false;
			CheckBlockedMethod("RenderListFilterData", proxyContext);
			return RenderListFilterData_MethodProxy(val, xmlargs, proxyContext);
		case "RenderListContextMenuData":
			isVoid = false;
			CheckBlockedMethod("RenderListContextMenuData", proxyContext);
			return RenderListContextMenuData_MethodProxy(val, xmlargs, proxyContext);
		case "GetItems":
			isVoid = false;
			CheckBlockedMethod("GetItems", proxyContext);
			return GetItems_MethodProxy(val, xmlargs, proxyContext);
		case "GetItemById":
			isVoid = false;
			CheckBlockedMethod("GetItemById", proxyContext);
			return GetItemById_MethodProxy(val, xmlargs, proxyContext);
		case "GetItemByStringId":
			isVoid = false;
			CheckBlockedMethod("GetItemByStringId", proxyContext);
			return GetItemByStringId_MethodProxy(val, xmlargs, proxyContext);
		case "SetExemptFromBlockDownloadOfNonViewableFiles":
			isVoid = true;
			CheckBlockedMethod("SetExemptFromBlockDownloadOfNonViewableFiles", proxyContext);
			SetExemptFromBlockDownloadOfNonViewableFiles_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetItemByUniqueId":
			isVoid = false;
			CheckBlockedMethod("GetItemByUniqueId", proxyContext);
			return GetItemByUniqueId_MethodProxy(val, xmlargs, proxyContext);
		case "GetRelatedFields":
			isVoid = false;
			CheckBlockedMethod("GetRelatedFields", proxyContext);
			return GetRelatedFields_MethodProxy(val, xmlargs, proxyContext);
		case "GetRelatedFieldsExtendedData":
			isVoid = false;
			CheckBlockedMethod("GetRelatedFieldsExtendedData", proxyContext);
			return GetRelatedFieldsExtendedData_MethodProxy(val, xmlargs, proxyContext);
		case "AddItem":
			isVoid = false;
			CheckBlockedMethod("AddItem", proxyContext);
			return AddItem_MethodProxy(val, xmlargs, proxyContext);
		case "AddItemUsingPath":
			isVoid = false;
			CheckBlockedMethod("AddItemUsingPath", proxyContext);
			return AddItemUsingPath_MethodProxy(val, xmlargs, proxyContext);
		case "AddValidateUpdateItem":
			isVoid = false;
			CheckBlockedMethod("AddValidateUpdateItem", proxyContext);
			return AddValidateUpdateItem_MethodProxy(val, xmlargs, proxyContext);
		case "AddValidateUpdateItemUsingPath":
			isVoid = false;
			CheckBlockedMethod("AddValidateUpdateItemUsingPath", proxyContext);
			return AddValidateUpdateItemUsingPath_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static Stream GetListDataAsStream_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPRenderListDataParameters val = argument.ConvertTo<SPRenderListDataParameters>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPRenderListDataOverrideParameters val2 = argument.ConvertTo<SPRenderListDataOverrideParameters>();
		return SPList.GetListDataAsStream(text, val, val2);
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetListDataAsStream")
		{
			isVoid = false;
			CheckBlockedMethod("GetListDataAsStream", proxyContext);
			return GetListDataAsStream_MethodProxy(xmlargs, proxyContext);
		}
		throw new ArgumentOutOfRangeException(methodName);
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPList val = (SPList)((target is SPList) ? target : null);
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
		case "AllowDeletion":
			CheckBlockedSetProperty("AllowDeletion", proxyContext);
			val.AllowDeletion = node.ConvertTo<bool>();
			break;
		case "ContentTypesEnabled":
			CheckBlockedSetProperty("ContentTypesEnabled", proxyContext);
			val.ContentTypesEnabled = node.ConvertTo<bool>();
			break;
		case "CrawlNonDefaultViews":
			CheckBlockedSetProperty("CrawlNonDefaultViews", proxyContext);
			val.CrawlNonDefaultViews = node.ConvertTo<bool>();
			break;
		case "DefaultContentApprovalWorkflowId":
			CheckBlockedSetProperty("DefaultContentApprovalWorkflowId", proxyContext);
			val.DefaultContentApprovalWorkflowId = node.ConvertTo<Guid>();
			break;
		case "DefaultDisplayFormUrl":
			CheckBlockedSetProperty("DefaultDisplayFormUrl", proxyContext);
			val.DefaultDisplayFormUrl = node.ConvertTo<string>();
			break;
		case "DefaultEditFormUrl":
			CheckBlockedSetProperty("DefaultEditFormUrl", proxyContext);
			val.DefaultEditFormUrl = node.ConvertTo<string>();
			break;
		case "DefaultNewFormUrl":
			CheckBlockedSetProperty("DefaultNewFormUrl", proxyContext);
			val.DefaultNewFormUrl = node.ConvertTo<string>();
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			val.Description = node.ConvertTo<string>();
			break;
		case "Direction":
			CheckBlockedSetProperty("Direction", proxyContext);
			val.Direction = node.ConvertTo<string>();
			break;
		case "DocumentTemplateUrl":
			CheckBlockedSetProperty("DocumentTemplateUrl", proxyContext);
			val.DocumentTemplateUrl_Client = node.ConvertTo<string>();
			break;
		case "DraftVersionVisibility":
			CheckBlockedSetProperty("DraftVersionVisibility", proxyContext);
			val.DraftVersionVisibility = node.ConvertTo<DraftVisibilityType>();
			break;
		case "EnableAssignToEmail":
			CheckBlockedSetProperty("EnableAssignToEmail", proxyContext);
			val.EnableAssignToEmail = node.ConvertTo<bool>();
			break;
		case "EnableAttachments":
			CheckBlockedSetProperty("EnableAttachments", proxyContext);
			val.EnableAttachments = node.ConvertTo<bool>();
			break;
		case "EnableFolderCreation":
			CheckBlockedSetProperty("EnableFolderCreation", proxyContext);
			val.EnableFolderCreation = node.ConvertTo<bool>();
			break;
		case "EnableMinorVersions":
			CheckBlockedSetProperty("EnableMinorVersions", proxyContext);
			val.EnableMinorVersions = node.ConvertTo<bool>();
			break;
		case "EnableModeration":
			CheckBlockedSetProperty("EnableModeration", proxyContext);
			val.EnableModeration = node.ConvertTo<bool>();
			break;
		case "EnableVersioning":
			CheckBlockedSetProperty("EnableVersioning", proxyContext);
			val.EnableVersioning = node.ConvertTo<bool>();
			break;
		case "ExcludeFromOfflineClient":
			CheckBlockedSetProperty("ExcludeFromOfflineClient", proxyContext);
			val.ExcludeFromOfflineClient = node.ConvertTo<bool>();
			break;
		case "ExemptFromBlockDownloadOfNonViewableFiles":
			CheckBlockedSetProperty("ExemptFromBlockDownloadOfNonViewableFiles", proxyContext);
			val.ExemptFromBlockDownloadOfNonViewableFiles = node.ConvertTo<bool>();
			break;
		case "ForceCheckout":
			CheckBlockedSetProperty("ForceCheckout", proxyContext);
			val.ForceCheckout = node.ConvertTo<bool>();
			break;
		case "Hidden":
			CheckBlockedSetProperty("Hidden", proxyContext);
			val.Hidden = node.ConvertTo<bool>();
			break;
		case "ImagePath":
			CheckBlockedSetProperty("ImagePath", proxyContext);
			val.ImagePath = node.ConvertTo<SPResourcePath>();
			break;
		case "ImageUrl":
			CheckBlockedSetProperty("ImageUrl", proxyContext);
			val.ImageUrl = node.ConvertTo<string>();
			break;
		case "IrmEnabled":
			CheckBlockedSetProperty("IrmEnabled", proxyContext);
			val.IrmEnabled = node.ConvertTo<bool>();
			break;
		case "IrmExpire":
			CheckBlockedSetProperty("IrmExpire", proxyContext);
			val.IrmExpire = node.ConvertTo<bool>();
			break;
		case "IrmReject":
			CheckBlockedSetProperty("IrmReject", proxyContext);
			val.IrmReject = node.ConvertTo<bool>();
			break;
		case "IsApplicationList":
			CheckBlockedSetProperty("IsApplicationList", proxyContext);
			val.IsApplicationList = node.ConvertTo<bool>();
			break;
		case "IsEnterpriseGalleryLibrary":
			CheckBlockedSetProperty("IsEnterpriseGalleryLibrary", proxyContext);
			val.IsEnterpriseGalleryLibrary = node.ConvertTo<bool>();
			break;
		case "LastItemModifiedDate":
			CheckBlockedSetProperty("LastItemModifiedDate", proxyContext);
			val.LastItemModifiedDate = node.ConvertTo<DateTime>();
			break;
		case "LastItemUserModifiedDate":
			CheckBlockedSetProperty("LastItemUserModifiedDate", proxyContext);
			val.LastItemUserModifiedDate = node.ConvertTo<DateTime>();
			break;
		case "ListExperienceOptions":
			CheckBlockedSetProperty("ListExperienceOptions", proxyContext);
			val.ListExperienceOptions = node.ConvertTo<SPListExperience>();
			break;
		case "MajorVersionLimit":
			CheckBlockedSetProperty("MajorVersionLimit", proxyContext);
			val.MajorVersionLimit = node.ConvertTo<int>();
			break;
		case "MajorWithMinorVersionsLimit":
			CheckBlockedSetProperty("MajorWithMinorVersionsLimit", proxyContext);
			val.MajorWithMinorVersionsLimit = node.ConvertTo<int>();
			break;
		case "MultipleDataList":
			CheckBlockedSetProperty("MultipleDataList", proxyContext);
			val.MultipleDataList = node.ConvertTo<bool>();
			break;
		case "NoCrawl":
			CheckBlockedSetProperty("NoCrawl", proxyContext);
			val.NoCrawl = node.ConvertTo<bool>();
			break;
		case "OnQuickLaunch":
			CheckBlockedSetProperty("OnQuickLaunch", proxyContext);
			val.OnQuickLaunch = node.ConvertTo<bool>();
			break;
		case "ParserDisabled":
			CheckBlockedSetProperty("ParserDisabled", proxyContext);
			val.ParserDisabled = node.ConvertTo<bool>();
			break;
		case "ReadSecurity":
			CheckBlockedSetProperty("ReadSecurity", proxyContext);
			val.ReadSecurity = node.ConvertTo<int>();
			break;
		case "Title":
			CheckBlockedSetProperty("Title", proxyContext);
			val.Title = node.ConvertTo<string>();
			break;
		case "ValidationFormula":
			CheckBlockedSetProperty("ValidationFormula", proxyContext);
			val.ValidationFormula = node.ConvertTo<string>();
			break;
		case "ValidationMessage":
			CheckBlockedSetProperty("ValidationMessage", proxyContext);
			val.ValidationMessage = node.ConvertTo<string>();
			break;
		case "WriteSecurity":
			CheckBlockedSetProperty("WriteSecurity", proxyContext);
			val.WriteSecurity = node.ConvertTo<int>();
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
			Name = "AddItem",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "AddItem",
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
			Name = "parameters",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItemCreationInformation),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddItemUsingPath",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "AddItemUsingPath",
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
			Name = "parameters",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItemCreationInformationUsingPath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddValidateUpdateItem",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "AddValidateUpdateItem",
			WildcardPath = false,
			ReturnType = typeof(List<SPListItemFormUpdateValue>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listItemCreateInfo",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItemCreationInformation),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "formValues",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(List<SPListItemFormUpdateValue>),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "bNewDocumentUpdate",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "checkInComment",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddValidateUpdateItemUsingPath",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "AddValidateUpdateItem",
			WildcardPath = false,
			ReturnType = typeof(List<SPListItemFormUpdateValue>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listItemCreateInfo",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItemCreationInformationUsingPath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "formValues",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(List<SPListItemFormUpdateValue>),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "bNewDocumentUpdate",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "checkInComment",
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
			Name = "BulkValidateUpdateListItems",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "BulkValidateUpdateListItems_Client",
			WildcardPath = false,
			ReturnType = typeof(List<SPListItemFormUpdateValue>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "itemIds",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(List<int>),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "formValues",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(List<SPListItemFormUpdateValue>),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "bNewDocumentUpdate",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "checkInComment",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "folderPath",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = ""
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateDocument",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateDocument",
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
			Name = "fileName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "targetFolder",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPFolder),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "templateType",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPDocumentTemplateType),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateDocumentAndGetEditLink",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateDocumentAndGetEditLink",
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
			Name = "folderPath",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "documentTemplateType",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "templateUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateDocumentFromTemplate",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateDocument",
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
			Name = "fileName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "targetFolder",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPFolder),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "templateUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateDocumentFromTemplateBytes",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateDocument",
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
			Name = "fileName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "targetFolder",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPFolder),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "templateBytes",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(byte[]),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "extension",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateDocumentFromTemplateStream",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateDocument",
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
			Name = "fileName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "targetFolder",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPFolder),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "extension",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "templateStream",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Stream),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateDocumentFromTemplateUsingPath",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateDocument",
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
			Name = "filePath",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "targetFolder",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPFolder),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "templatePath",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateDocumentWithDefaultName",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateDocumentWithDefaultName",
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
			Name = "folderPath",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "extension",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateMappedView",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateMappedView",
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
			Name = "appViewCreationInfo",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPAppViewCreationInfo),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "visualizationTarget",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPVisualizationAppTarget),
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
			Name = "GetBloomFilter",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetBloomFilter",
			WildcardPath = false,
			ReturnType = typeof(SPListBloomFilter),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "startItemId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetBloomFilterWithCustomFields",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetBloomFilterWithCustomFields",
			WildcardPath = false,
			ReturnType = typeof(SPListBloomFilter),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listItemStartingID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "internalFieldNames",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(List<string>),
			ParameterODataType = ODataType.MultiValue,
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
		yield return new MethodInformation
		{
			Name = "GetCheckedOutFiles",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetCheckedOutFiles",
			WildcardPath = false,
			ReturnType = typeof(SPCheckedOutFileCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item = new MethodInformation
		{
			Name = "getFileExtendedActivities",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetFileExtendedActivities",
			WildcardPath = false,
			ReturnType = typeof(SPActivityEntitySet),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "docIds",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(List<Guid>),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "badgeOnly",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = false
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetItemById",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful),
			OriginalName = "GetItemById_Client",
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
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetItemByStringId",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetItemByStringId_Client",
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
			Name = "sId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetItemByUniqueId",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful),
			OriginalName = "GetItemByUniqueId_Client",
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
			Name = "GetItems",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetItems",
			WildcardPath = false,
			ReturnType = typeof(SPListItemCollection),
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
			ParameterType = typeof(SPQuery),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetListDataAsStream",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetListDataAsStream",
			WildcardPath = false,
			ReturnType = typeof(Stream),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listFullUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "parameters",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPRenderListDataParameters),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "overrideParameters",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPRenderListDataOverrideParameters),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetListItemChangesSinceToken",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetListItemChangesSinceToken",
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
			Name = "query",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPChangeLogItemQuery),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetMappedApp",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetMappedApp",
			WildcardPath = false,
			ReturnType = typeof(SPVisualizationAppSynchronizationResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "visualizationAppTarget",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPVisualizationAppTarget),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetMappedApps",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetMappedApps",
			WildcardPath = false,
			ReturnType = typeof(SPVisualizationAppSynchronizationResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "visualizationAppTarget",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPVisualizationAppTarget),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetRelatedFields",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetRelatedFields",
			WildcardPath = false,
			ReturnType = typeof(SPRelatedFieldCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "GetRelatedFieldsExtendedData",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.JavaScript,
			OriginalName = "GetRelatedFieldsExtendedData_Client",
			WildcardPath = false,
			ReturnType = typeof(SPRelatedFieldExtendedDataCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "GetSpecialFolderUrl",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetSpecialFolderUrl",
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
			Name = "type",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SpecialFolderType),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "bForceCreate",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "existingFolderGuid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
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
			Name = "GetView",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetView",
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
			Name = "viewGuid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetWebDavUrl",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetWebDavUrl",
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
			Name = "sourceUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "PublishMappedView",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "PublishMappedView",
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
			Name = "appId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "visualizationTarget",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPVisualizationAppTarget),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "Recycle",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Recycle",
			WildcardPath = false,
			ReturnType = typeof(Guid),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "RenderExtendedListFormData",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RenderExtendedListFormData",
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
			Name = "itemId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "formId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "mode",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "options",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPRenderExtendedListFormDataOptions),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "cutoffVersion",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RenderListContextMenuData",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RenderListContextMenuData",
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
			Name = "parameters",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPRenderListContextMenuDataParameters),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RenderListData",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RenderListData",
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
			Name = "viewXml",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RenderListDataAsStream",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RenderListDataAsStream",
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
			Name = "parameters",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPRenderListDataParameters),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "overrideParameters",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPRenderListDataOverrideParameters),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RenderListFilterData",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RenderListFilterData",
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
			Name = "parameters",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPRenderListFilterDataParameters),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RenderListFormData",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RenderListFormData",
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
			Name = "itemId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "formId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "mode",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "ReserveListItemId",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ReserveListItemId",
			WildcardPath = false,
			ReturnType = typeof(int),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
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
			Name = "SaveAsNewView",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SaveAsNewView",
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
			Name = "oldName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "newName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "privateView",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "uri",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Uri),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SaveAsTemplate",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SaveAsTemplate",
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
			Name = "strFileName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "strName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "strDescription",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "bSaveData",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SetExemptFromBlockDownloadOfNonViewableFiles",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SetExemptFromBlockDownloadOfNonViewableFiles",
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
			Name = "value",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SyncFlowCallbackUrl",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SyncFlowCallbackUrl",
			WildcardPath = false,
			ReturnType = typeof(SPFlowSynchronizationResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "flowId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SyncFlowInstance",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SyncFlowInstance",
			WildcardPath = false,
			ReturnType = typeof(SPFlowSynchronizationResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "flowID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "SyncFlowInstances",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SyncFlowInstances",
			WildcardPath = false,
			ReturnType = typeof(SPFlowSynchronizationResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item = new MethodInformation
		{
			Name = "SyncFlowTemplates",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SyncFlowTemplates",
			WildcardPath = false,
			ReturnType = typeof(SPFlowSynchronizationResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "category",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UnpublishMappedView",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UnpublishMappedView",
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
			Name = "appId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "visualizationTarget",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPVisualizationAppTarget),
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
		item = new MethodInformation
		{
			Name = "ValidateAppName",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ValidateAppName",
			WildcardPath = false,
			ReturnType = typeof(SPVisualizationAppSynchronizationResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appDisplayName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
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
			Name = "AllowContentTypes",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowContentTypes",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowDeletion",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowDeletion",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BaseTemplate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "BaseTemplate_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BaseType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPBaseType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPBaseType)0,
			OriginalName = "BaseType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BrowserFileHandling",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPBrowserFileHandling),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPBrowserFileHandling)0,
			OriginalName = "BrowserFileHandling",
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
			Name = "ContentTypesEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ContentTypesEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CrawlNonDefaultViews",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CrawlNonDefaultViews",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CreatablesInfo",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CreatablesInfo),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CreatablesInfo",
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
			Name = "CustomActionElements",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPCustomActionElementCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomActionElements",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DataSource",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPListDataSource),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DataSource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultContentApprovalWorkflowId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "DefaultContentApprovalWorkflowId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultDisplayFormUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DefaultDisplayFormUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultEditFormUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DefaultEditFormUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultItemOpenUseListSetting",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "DefaultItemOpenUseListSetting",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultNewFormUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DefaultNewFormUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultView",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPView),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DefaultView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultViewPath",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPResourcePath),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DefaultViewPath",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultViewUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DefaultViewUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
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
			Name = "Direction",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Direction",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DocumentTemplateUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DocumentTemplateUrl_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DraftVersionVisibility",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DraftVisibilityType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(DraftVisibilityType)0,
			OriginalName = "DraftVersionVisibility",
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
			Name = "EffectiveBasePermissionsForUI",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPBasePermissions_Client),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EffectiveBasePermissionsForUI_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnableAssignToEmail",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnableAssignToEmail",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnableAttachments",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnableAttachments",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnableFolderCreation",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnableFolderCreation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnableMinorVersions",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnableMinorVersions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnableModeration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnableModeration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnableVersioning",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "EnableVersioning",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EntityTypeName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EntityTypeName",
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
			Name = "ExemptFromBlockDownloadOfNonViewableFiles",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ExemptFromBlockDownloadOfNonViewableFiles",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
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
			Name = "FileSavePostProcessingEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "FileSavePostProcessingEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ForceCheckout",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ForceCheckout",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Forms",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFormCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Forms",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HasExternalDataSource",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasExternalDataSource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Hidden",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Hidden",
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
			Name = "ImagePath",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPResourcePath),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ImagePath",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ImageUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ImageUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "InformationRightsManagementSettings",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPInformationRightsManagementSettings),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "InformationRightsManagementSettings",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IrmEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IrmEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IrmExpire",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IrmExpire",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IrmReject",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IrmReject",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsApplicationList",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsApplicationList",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsCatalog",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsCatalog_Client",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsEnterpriseGalleryLibrary",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsEnterpriseGalleryLibrary",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsPrivate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsPrivate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsSiteAssetsLibrary",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsSiteAssetsLibrary",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsSystemList",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsSystemList",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ItemCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ItemCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Items",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPListItemEntityCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ItemEntitySet",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LastItemDeletedDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "LastItemDeletedDate",
			RESTfulPropertyType = null,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			Name = "ListExperienceOptions",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPListExperience),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPListExperience)0,
			OriginalName = "ListExperienceOptions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListItemEntityTypeFullName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ListItemEntityTypeFullName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MajorVersionLimit",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "MajorVersionLimit",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MajorWithMinorVersionsLimit",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "MajorWithMinorVersionsLimit",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MultipleDataList",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "MultipleDataList",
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
			Name = "OnQuickLaunch",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "OnQuickLaunch",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PageRenderType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(ListPageRenderType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(ListPageRenderType)0,
			OriginalName = "PageRenderType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ParentWeb",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPWeb),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ParentWeb",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ParentWebPath",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPResourcePath),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ParentWebPath",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ParentWebUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ParentWebUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ParserDisabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ParserDisabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ReadSecurity",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ReadSecurity",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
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
			Name = "SchemaXml",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SchemaXml",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ServerTemplateCanCreateFolders",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ServerTemplateCanCreateFolders",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Subscriptions",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPWebhookSubscriptionCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Subscriptions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TemplateFeatureId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "TemplateFeatureId",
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
			Name = "ValidationFormula",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ValidationFormula",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ValidationMessage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ValidationMessage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Views",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPViewCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Views",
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
			Name = "WriteSecurity",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "WriteSecurity",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
