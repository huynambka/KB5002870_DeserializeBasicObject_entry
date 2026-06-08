using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Administration.SiteHealth;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPSite), TargetTypeId = "{e1bb82e8-0d1e-4e52-b90c-684802ab4ef6}")]
internal class SPSiteServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[50]
	{
		"AllowCreateDeclarativeWorkflow", "AllowDesigner", "AllowExternalEmbeddingWrapper", "AllowMasterPageEditing", "AllowRevertFromTemplate", "AllowSaveDeclarativeWorkflowAsTemplate", "AllowSavePublishDeclarativeWorkflow", "AllowSelfServiceUpgrade", "AllowSelfServiceUpgradeEvaluation", "AuditLogTrimmingRetention",
		"CanUpgrade", "Classification", "CommentsOnSitePagesDisabled", "CompatibilityLevel", "CurrentChangeToken", "DisableAppViews", "DisableCompanyWideSharingLinks", "DisableFlows", "ExternalSharingTipsEnabled", "GeoLocation",
		"GroupId", "HubSiteId", "Id", "IsHubSite", "LockIssue", "MaxItemsPerThrottledOperation", "NeedsB2BUpgrade", "ResourcePath", "PrimaryUri", "ReadOnly",
		"RequiredDesignerVersion", "SandboxedCodeActivationCapability", "ServerRelativePath", "ServerRelativeUrl", "ShareByEmailEnabled", "ShareByLinkEnabled", "ShowPeoplePickerSuggestionsForGuestUsers", "ShowUrlStructure", "StatusBarLink", "StatusBarText",
		"ThicketSupportDisabled", "TrimAuditLog", "UIVersionConfigurationEnabled", "UpgradeInfo", "UpgradeReminderDate", "UpgradeScheduled", "UpgradeScheduledDate", "Upgrading", "Url", "Usage"
	};

	private static string[] s_refProperties = new string[9] { "Audit", "CustomScriptSafeDomains", "EventReceivers", "Features", "Owner", "RecycleBin", "RootWeb", "SecondaryContact", "UserCustomActions" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[10] { "AllowExternalEmbeddingWrapper", "CanUpgrade", "CommentsOnSitePagesDisabled", "ServerRelativePath", "ShowPeoplePickerSuggestionsForGuestUsers", "StatusBarLink", "StatusBarText", "ThicketSupportDisabled", "UpgradeInfo", "Usage" };

	private static Guid s_targetTypeId = new Guid("{e1bb82e8-0d1e-4e52-b90c-684802ab4ef6}");

	protected override Type TargetType => typeof(SPSite);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Site";

	protected override string PatchUpdateMethodName => "RestUpdate";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static SPProvisionedMigrationContainersInfo ProvisionMigrationContainers_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.ProvisionMigrationContainers();
	}

	private static SPProvisionedMigrationQueueInfo ProvisionMigrationQueue_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.ProvisionMigrationQueue();
	}

	private static void JoinHubSite_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		target.JoinHubSite(guid);
	}

	private static SPHubSite MakeHubSite_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.MakeHubSite();
	}

	private static void RemoveHubSite_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.RemoveHubSite();
	}

	private static SPHubSite RegisterHubSite_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.RegisterHubSite();
	}

	private static void UnregisterHubSite_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.UnregisterHubSite();
	}

	private static SPCustomerKeyStatusInfo OnboardTenantForBringYourOwnKey_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPCustomerKeyInfo val = DataConverter.GetObject<SPCustomerKeyInfo>(argument, proxyContext);
		return target.OnboardTenantForBringYourOwnKey(val);
	}

	private static SPCustomerKeyStatusInfo RollTenantBringYourOwnKey_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPCustomerKeyVaultKeyType val = DataConverter.ToEnum<SPCustomerKeyVaultKeyType>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPCustomerKeyVaultInfo val2 = DataConverter.GetObject<SPCustomerKeyVaultInfo>(argument, proxyContext);
		return target.RollTenantBringYourOwnKey(val, val2);
	}

	private static SPCustomerKeyStatusInfo GetBringYourOwnKeyTenantStatus_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetBringYourOwnKeyTenantStatus();
	}

	private static SPCustomerKeyStatusInfo GetBringYourOwnKeySiteStatus_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetBringYourOwnKeySiteStatus();
	}

	private static SPCustomerKeyStatusInfo RecoverTenantForBringYourOwnKey_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPCustomerKeyInfo val = DataConverter.GetObject<SPCustomerKeyInfo>(argument, proxyContext);
		return target.RecoverTenantForBringYourOwnKey(val);
	}

	private static void UpdateClientObjectModelUseRemoteAPIsPermissionSetting_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		target.UpdateClientObjectModelUseRemoteAPIsPermissionSetting(flag);
	}

	private static bool NeedsUpgradeByType_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		return target.NeedsUpgradeByType(flag, flag2);
	}

	private static SPSiteHealthSummary RunHealthCheck_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		return target.RunHealthCheck(guid, flag, flag2);
	}

	private static void CreatePreviewSPSite_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		target.CreatePreviewSPSite(flag, flag2);
	}

	private static void RunUpgradeSiteSession_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag3 = DataConverter.ToBoolean(argument, proxyContext);
		target.RunUpgradeSiteSession(flag, flag2, flag3);
	}

	private static bool DeleteMigrationJob_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.DeleteMigrationJob(guid);
	}

	private static SPMigrationJobStatusCollection GetMigrationStatus_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetMigrationStatus();
	}

	private static SPMigrationJobState GetMigrationJobStatus_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetMigrationJobStatus(guid);
	}

	private static Guid CreateMigrationJob_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = DataConverter.ToString(argument, proxyContext);
		return target.CreateMigrationJob(guid, text, text2, text3);
	}

	private static Guid CreateMigrationJobEncrypted_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		EncryptionOption val = DataConverter.GetObject<EncryptionOption>(argument, proxyContext);
		return target.CreateMigrationJobEncrypted(guid, text, text2, text3, val);
	}

	private static Guid CreateMigrationIngestionJob_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		IngestionTaskKey val = DataConverter.GetObject<IngestionTaskKey>(argument, proxyContext);
		return target.CreateMigrationIngestionJob(guid, text, text2, text3, val);
	}

	private static void MultiGeoCopyJob_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		byte[] array = DataConverter.ToByteArray(argument, proxyContext);
		target.MultiGeoCopyJob(guid, num, array);
	}

	private static SPCopyMigrationInfo CreateCopyJob_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Uri[] objectArray = DataConverter.GetObjectArray<Uri>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Uri uri = DataConverter.GetObject<Uri>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPCopyMigrationOptions val = DataConverter.GetObject<SPCopyMigrationOptions>(argument, proxyContext);
		return target.CreateCopyJob(objectArray, uri, val);
	}

	private static List<SPCopyMigrationInfo> CreateCopyJobs_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Uri[] objectArray = DataConverter.GetObjectArray<Uri>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Uri uri = DataConverter.GetObject<Uri>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPCopyMigrationOptions val = DataConverter.GetObject<SPCopyMigrationOptions>(argument, proxyContext);
		return target.CreateCopyJobs(objectArray, uri, val);
	}

	private static SPCopyJobProgress GetCopyJobProgress_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPCopyMigrationInfo val = DataConverter.GetObject<SPCopyMigrationInfo>(argument, proxyContext);
		return target.GetCopyJobProgress(val);
	}

	private static SPChangeCollection GetChanges_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPChangeQuery val = DataConverter.GetObject<SPChangeQuery>(argument, proxyContext);
		return target.GetChanges(val);
	}

	private static SPRecycleBinItemCollection GetRecycleBinItems_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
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

	private static SPWeb OpenWeb_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.OpenWeb(text);
	}

	private static SPWeb OpenWebUsingPath_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		return target.OpenWeb(val);
	}

	private static SPWeb OpenWebById_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.OpenWeb(guid);
	}

	private static SPResourcePath GetWebPath_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid guid2 = DataConverter.ToGuid(argument, proxyContext);
		return target.GetWebPath(guid, guid2);
	}

	private static void ExtendUpgradeReminderDate_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.ExtendUpgradeReminderDate();
	}

	private static void RestUpdate_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.RestUpdate();
	}

	private static SPWebTemplateCollection GetWebTemplates_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		uint num = DataConverter.ToUInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num2 = DataConverter.ToInt32(argument, proxyContext);
		return target.GetWebTemplates(num, num2);
	}

	private static SPListTemplateCollection GetCustomListTemplates_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		return target.GetCustomListTemplates(val);
	}

	private static SPList GetCatalog_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return target.GetCatalog_Client(num);
	}

	private static void Invalidate_MethodProxy(SPSite target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Invalidate();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPSite val = (SPSite)((target is SPSite) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "ProvisionMigrationContainers":
			isVoid = false;
			CheckBlockedMethod("ProvisionMigrationContainers", proxyContext);
			return ProvisionMigrationContainers_MethodProxy(val, xmlargs, proxyContext);
		case "ProvisionMigrationQueue":
			isVoid = false;
			CheckBlockedMethod("ProvisionMigrationQueue", proxyContext);
			return ProvisionMigrationQueue_MethodProxy(val, xmlargs, proxyContext);
		case "JoinHubSite":
			isVoid = true;
			CheckBlockedMethod("JoinHubSite", proxyContext);
			JoinHubSite_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "MakeHubSite":
			isVoid = false;
			CheckBlockedMethod("MakeHubSite", proxyContext);
			return MakeHubSite_MethodProxy(val, xmlargs, proxyContext);
		case "RemoveHubSite":
			isVoid = true;
			CheckBlockedMethod("RemoveHubSite", proxyContext);
			RemoveHubSite_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RegisterHubSite":
			isVoid = false;
			CheckBlockedMethod("RegisterHubSite", proxyContext);
			return RegisterHubSite_MethodProxy(val, xmlargs, proxyContext);
		case "UnregisterHubSite":
			isVoid = true;
			CheckBlockedMethod("UnregisterHubSite", proxyContext);
			UnregisterHubSite_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "OnboardTenantForBringYourOwnKey":
			isVoid = false;
			CheckBlockedMethod("OnboardTenantForBringYourOwnKey", proxyContext);
			return OnboardTenantForBringYourOwnKey_MethodProxy(val, xmlargs, proxyContext);
		case "RollTenantBringYourOwnKey":
			isVoid = false;
			CheckBlockedMethod("RollTenantBringYourOwnKey", proxyContext);
			return RollTenantBringYourOwnKey_MethodProxy(val, xmlargs, proxyContext);
		case "GetBringYourOwnKeyTenantStatus":
			isVoid = false;
			CheckBlockedMethod("GetBringYourOwnKeyTenantStatus", proxyContext);
			return GetBringYourOwnKeyTenantStatus_MethodProxy(val, xmlargs, proxyContext);
		case "GetBringYourOwnKeySiteStatus":
			isVoid = false;
			CheckBlockedMethod("GetBringYourOwnKeySiteStatus", proxyContext);
			return GetBringYourOwnKeySiteStatus_MethodProxy(val, xmlargs, proxyContext);
		case "RecoverTenantForBringYourOwnKey":
			isVoid = false;
			CheckBlockedMethod("RecoverTenantForBringYourOwnKey", proxyContext);
			return RecoverTenantForBringYourOwnKey_MethodProxy(val, xmlargs, proxyContext);
		case "UpdateClientObjectModelUseRemoteAPIsPermissionSetting":
			isVoid = true;
			CheckBlockedMethod("UpdateClientObjectModelUseRemoteAPIsPermissionSetting", proxyContext);
			UpdateClientObjectModelUseRemoteAPIsPermissionSetting_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "NeedsUpgradeByType":
			isVoid = false;
			CheckBlockedMethod("NeedsUpgradeByType", proxyContext);
			return NeedsUpgradeByType_MethodProxy(val, xmlargs, proxyContext);
		case "RunHealthCheck":
			isVoid = false;
			CheckBlockedMethod("RunHealthCheck", proxyContext);
			return RunHealthCheck_MethodProxy(val, xmlargs, proxyContext);
		case "CreatePreviewSPSite":
			isVoid = true;
			CheckBlockedMethod("CreatePreviewSPSite", proxyContext);
			CreatePreviewSPSite_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RunUpgradeSiteSession":
			isVoid = true;
			CheckBlockedMethod("RunUpgradeSiteSession", proxyContext);
			RunUpgradeSiteSession_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteMigrationJob":
			isVoid = false;
			CheckBlockedMethod("DeleteMigrationJob", proxyContext);
			return DeleteMigrationJob_MethodProxy(val, xmlargs, proxyContext);
		case "GetMigrationStatus":
			isVoid = false;
			CheckBlockedMethod("GetMigrationStatus", proxyContext);
			return GetMigrationStatus_MethodProxy(val, xmlargs, proxyContext);
		case "GetMigrationJobStatus":
			isVoid = false;
			CheckBlockedMethod("GetMigrationJobStatus", proxyContext);
			return GetMigrationJobStatus_MethodProxy(val, xmlargs, proxyContext);
		case "CreateMigrationJob":
			isVoid = false;
			CheckBlockedMethod("CreateMigrationJob", proxyContext);
			return CreateMigrationJob_MethodProxy(val, xmlargs, proxyContext);
		case "CreateMigrationJobEncrypted":
			isVoid = false;
			CheckBlockedMethod("CreateMigrationJobEncrypted", proxyContext);
			return CreateMigrationJobEncrypted_MethodProxy(val, xmlargs, proxyContext);
		case "CreateMigrationIngestionJob":
			isVoid = false;
			CheckBlockedMethod("CreateMigrationIngestionJob", proxyContext);
			return CreateMigrationIngestionJob_MethodProxy(val, xmlargs, proxyContext);
		case "MultiGeoCopyJob":
			isVoid = true;
			CheckBlockedMethod("MultiGeoCopyJob", proxyContext);
			MultiGeoCopyJob_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CreateCopyJob":
			isVoid = false;
			CheckBlockedMethod("CreateCopyJob", proxyContext);
			return CreateCopyJob_MethodProxy(val, xmlargs, proxyContext);
		case "CreateCopyJobs":
			isVoid = false;
			CheckBlockedMethod("CreateCopyJobs", proxyContext);
			return CreateCopyJobs_MethodProxy(val, xmlargs, proxyContext);
		case "GetCopyJobProgress":
			isVoid = false;
			CheckBlockedMethod("GetCopyJobProgress", proxyContext);
			return GetCopyJobProgress_MethodProxy(val, xmlargs, proxyContext);
		case "GetChanges":
			isVoid = false;
			CheckBlockedMethod("GetChanges", proxyContext);
			return GetChanges_MethodProxy(val, xmlargs, proxyContext);
		case "GetRecycleBinItems":
			isVoid = false;
			CheckBlockedMethod("GetRecycleBinItems", proxyContext);
			return GetRecycleBinItems_MethodProxy(val, xmlargs, proxyContext);
		case "OpenWeb":
			isVoid = false;
			CheckBlockedMethod("OpenWeb", proxyContext);
			return OpenWeb_MethodProxy(val, xmlargs, proxyContext);
		case "OpenWebUsingPath":
			isVoid = false;
			CheckBlockedMethod("OpenWebUsingPath", proxyContext);
			return OpenWebUsingPath_MethodProxy(val, xmlargs, proxyContext);
		case "OpenWebById":
			isVoid = false;
			CheckBlockedMethod("OpenWebById", proxyContext);
			return OpenWebById_MethodProxy(val, xmlargs, proxyContext);
		case "GetWebPath":
			isVoid = false;
			CheckBlockedMethod("GetWebPath", proxyContext);
			return GetWebPath_MethodProxy(val, xmlargs, proxyContext);
		case "ExtendUpgradeReminderDate":
			isVoid = true;
			CheckBlockedMethod("ExtendUpgradeReminderDate", proxyContext);
			ExtendUpgradeReminderDate_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RestUpdate":
			isVoid = true;
			CheckBlockedMethod("RestUpdate", proxyContext);
			RestUpdate_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetWebTemplates":
			isVoid = false;
			CheckBlockedMethod("GetWebTemplates", proxyContext);
			return GetWebTemplates_MethodProxy(val, xmlargs, proxyContext);
		case "GetCustomListTemplates":
			isVoid = false;
			CheckBlockedMethod("GetCustomListTemplates", proxyContext);
			return GetCustomListTemplates_MethodProxy(val, xmlargs, proxyContext);
		case "GetCatalog":
			isVoid = false;
			CheckBlockedMethod("GetCatalog", proxyContext);
			return GetCatalog_MethodProxy(val, xmlargs, proxyContext);
		case "Invalidate":
			isVoid = true;
			CheckBlockedMethod("Invalidate", proxyContext);
			Invalidate_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPSite val = (SPSite)((target is SPSite) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AllowCreateDeclarativeWorkflow":
			CheckBlockedGetProperty("AllowCreateDeclarativeWorkflow", proxyContext);
			return val.AllowCreateDeclarativeWorkflow;
		case "AllowDesigner":
			CheckBlockedGetProperty("AllowDesigner", proxyContext);
			return val.AllowDesigner;
		case "AllowExternalEmbeddingWrapper":
			CheckBlockedGetProperty("AllowExternalEmbeddingWrapper", proxyContext);
			return val.AllowExternalEmbeddingWrapper;
		case "AllowMasterPageEditing":
			CheckBlockedGetProperty("AllowMasterPageEditing", proxyContext);
			return val.AllowMasterPageEditing;
		case "AllowRevertFromTemplate":
			CheckBlockedGetProperty("AllowRevertFromTemplate", proxyContext);
			return val.AllowRevertFromTemplate;
		case "AllowSaveDeclarativeWorkflowAsTemplate":
			CheckBlockedGetProperty("AllowSaveDeclarativeWorkflowAsTemplate", proxyContext);
			return val.AllowSaveDeclarativeWorkflowAsTemplate;
		case "AllowSavePublishDeclarativeWorkflow":
			CheckBlockedGetProperty("AllowSavePublishDeclarativeWorkflow", proxyContext);
			return val.AllowSavePublishDeclarativeWorkflow;
		case "AllowSelfServiceUpgrade":
			CheckBlockedGetProperty("AllowSelfServiceUpgrade", proxyContext);
			return val.AllowSelfServiceUpgrade;
		case "AllowSelfServiceUpgradeEvaluation":
			CheckBlockedGetProperty("AllowSelfServiceUpgradeEvaluation", proxyContext);
			return val.AllowSelfServiceUpgradeEvaluation;
		case "Audit":
			CheckBlockedGetProperty("Audit", proxyContext);
			return val.Audit;
		case "AuditLogTrimmingRetention":
			CheckBlockedGetProperty("AuditLogTrimmingRetention", proxyContext);
			return val.AuditLogTrimmingRetention;
		case "CanUpgrade":
			CheckBlockedGetProperty("CanUpgrade", proxyContext);
			return val.CanUpgrade;
		case "Classification":
			CheckBlockedGetProperty("Classification", proxyContext);
			return val.Classification;
		case "CommentsOnSitePagesDisabled":
			CheckBlockedGetProperty("CommentsOnSitePagesDisabled", proxyContext);
			return val.CommentsOnSitePagesDisabled;
		case "CompatibilityLevel":
			CheckBlockedGetProperty("CompatibilityLevel", proxyContext);
			return val.CompatibilityLevel;
		case "CurrentChangeToken":
			CheckBlockedGetProperty("CurrentChangeToken", proxyContext);
			return val.CurrentChangeToken;
		case "CustomScriptSafeDomains":
			CheckBlockedGetProperty("CustomScriptSafeDomains", proxyContext);
			return val.CustomScriptSafeDomains;
		case "DisableAppViews":
			CheckBlockedGetProperty("DisableAppViews", proxyContext);
			return val.DisableAppViews;
		case "DisableCompanyWideSharingLinks":
			CheckBlockedGetProperty("DisableCompanyWideSharingLinks", proxyContext);
			return val.DisableCompanyWideSharingLinks;
		case "DisableFlows":
			CheckBlockedGetProperty("DisableFlows", proxyContext);
			return val.DisableFlows;
		case "EventReceivers":
			CheckBlockedGetProperty("EventReceivers", proxyContext);
			return val.EventReceivers;
		case "ExternalSharingTipsEnabled":
			CheckBlockedGetProperty("ExternalSharingTipsEnabled", proxyContext);
			return val.ExternalSharingTipsEnabled;
		case "Features":
			CheckBlockedGetProperty("Features", proxyContext);
			return val.Features;
		case "GeoLocation":
			CheckBlockedGetProperty("GeoLocation", proxyContext);
			return val.GeoLocation;
		case "GroupId":
			CheckBlockedGetProperty("GroupId", proxyContext);
			return val.GroupId;
		case "HubSiteId":
			CheckBlockedGetProperty("HubSiteId", proxyContext);
			return val.HubSiteId;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return val.ID;
		case "IsHubSite":
			CheckBlockedGetProperty("IsHubSite", proxyContext);
			return val.IsHubSite;
		case "LockIssue":
			CheckBlockedGetProperty("LockIssue", proxyContext);
			return val.LockIssue;
		case "MaxItemsPerThrottledOperation":
			CheckBlockedGetProperty("MaxItemsPerThrottledOperation", proxyContext);
			return val.MaxItemsPerThrottledOperation_Client;
		case "NeedsB2BUpgrade":
			CheckBlockedGetProperty("NeedsB2BUpgrade", proxyContext);
			return val.NeedsB2BUpgrade;
		case "Owner":
			CheckBlockedGetProperty("Owner", proxyContext);
			return val.Owner;
		case "ResourcePath":
			CheckBlockedGetProperty("ResourcePath", proxyContext);
			return val.Path;
		case "PrimaryUri":
			CheckBlockedGetProperty("PrimaryUri", proxyContext);
			return val.PrimaryUri;
		case "ReadOnly":
			CheckBlockedGetProperty("ReadOnly", proxyContext);
			return val.ReadOnly;
		case "RecycleBin":
			CheckBlockedGetProperty("RecycleBin", proxyContext);
			return val.RecycleBin;
		case "RequiredDesignerVersion":
			CheckBlockedGetProperty("RequiredDesignerVersion", proxyContext);
			return val.RequiredDesignerVersion;
		case "RootWeb":
			CheckBlockedGetProperty("RootWeb", proxyContext);
			return val.RootWeb;
		case "SandboxedCodeActivationCapability":
			CheckBlockedGetProperty("SandboxedCodeActivationCapability", proxyContext);
			return val.SandboxedCodeActivationCapability;
		case "SecondaryContact":
			CheckBlockedGetProperty("SecondaryContact", proxyContext);
			return val.SecondaryContact;
		case "ServerRelativePath":
			CheckBlockedGetProperty("ServerRelativePath", proxyContext);
			return val.ServerRelativePath;
		case "ServerRelativeUrl":
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			return val.ServerRelativeUrl;
		case "ShareByEmailEnabled":
			CheckBlockedGetProperty("ShareByEmailEnabled", proxyContext);
			return val.ShareByEmailEnabled;
		case "ShareByLinkEnabled":
			CheckBlockedGetProperty("ShareByLinkEnabled", proxyContext);
			return val.ShareByLinkEnabled;
		case "ShowPeoplePickerSuggestionsForGuestUsers":
			CheckBlockedGetProperty("ShowPeoplePickerSuggestionsForGuestUsers", proxyContext);
			return val.ShowPeoplePickerSuggestionsForGuestUsers;
		case "ShowUrlStructure":
			CheckBlockedGetProperty("ShowUrlStructure", proxyContext);
			return val.ShowURLStructure;
		case "StatusBarLink":
			CheckBlockedGetProperty("StatusBarLink", proxyContext);
			return val.StatusBarLink;
		case "StatusBarText":
			CheckBlockedGetProperty("StatusBarText", proxyContext);
			return val.StatusBarText;
		case "ThicketSupportDisabled":
			CheckBlockedGetProperty("ThicketSupportDisabled", proxyContext);
			return val.ThicketSupportDisabled;
		case "TrimAuditLog":
			CheckBlockedGetProperty("TrimAuditLog", proxyContext);
			return val.TrimAuditLog;
		case "UIVersionConfigurationEnabled":
			CheckBlockedGetProperty("UIVersionConfigurationEnabled", proxyContext);
			return val.UIVersionConfigurationEnabled;
		case "UpgradeInfo":
			CheckBlockedGetProperty("UpgradeInfo", proxyContext);
			return val.UpgradeInfo;
		case "UpgradeReminderDate":
			CheckBlockedGetProperty("UpgradeReminderDate", proxyContext);
			return val.UpgradeReminderDate;
		case "UpgradeScheduled":
			CheckBlockedGetProperty("UpgradeScheduled", proxyContext);
			return val.UpgradeScheduled;
		case "UpgradeScheduledDate":
			CheckBlockedGetProperty("UpgradeScheduledDate", proxyContext);
			return val.UpgradeScheduledDate;
		case "Upgrading":
			CheckBlockedGetProperty("Upgrading", proxyContext);
			return val.Upgrading;
		case "Url":
			CheckBlockedGetProperty("Url", proxyContext);
			return val.Url;
		case "Usage":
			CheckBlockedGetProperty("Usage", proxyContext);
			return val.Usage_Client;
		case "UserCustomActions":
			CheckBlockedGetProperty("UserCustomActions", proxyContext);
			return val.UserCustomActions;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPSite val = (SPSite)((target is SPSite) ? target : null);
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
		case "AllowCreateDeclarativeWorkflow":
			CheckBlockedSetProperty("AllowCreateDeclarativeWorkflow", proxyContext);
			val.AllowCreateDeclarativeWorkflow = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AllowDesigner":
			CheckBlockedSetProperty("AllowDesigner", proxyContext);
			val.AllowDesigner = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AllowExternalEmbeddingWrapper":
			CheckBlockedSetProperty("AllowExternalEmbeddingWrapper", proxyContext);
			val.AllowExternalEmbeddingWrapper = DataConverter.ToEnum<ScriptSafeExternalEmbedding>(node, proxyContext);
			break;
		case "AllowMasterPageEditing":
			CheckBlockedSetProperty("AllowMasterPageEditing", proxyContext);
			val.AllowMasterPageEditing = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AllowRevertFromTemplate":
			CheckBlockedSetProperty("AllowRevertFromTemplate", proxyContext);
			val.AllowRevertFromTemplate = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AllowSaveDeclarativeWorkflowAsTemplate":
			CheckBlockedSetProperty("AllowSaveDeclarativeWorkflowAsTemplate", proxyContext);
			val.AllowSaveDeclarativeWorkflowAsTemplate = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AllowSavePublishDeclarativeWorkflow":
			CheckBlockedSetProperty("AllowSavePublishDeclarativeWorkflow", proxyContext);
			val.AllowSavePublishDeclarativeWorkflow = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AllowSelfServiceUpgrade":
			CheckBlockedSetProperty("AllowSelfServiceUpgrade", proxyContext);
			val.AllowSelfServiceUpgrade = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AllowSelfServiceUpgradeEvaluation":
			CheckBlockedSetProperty("AllowSelfServiceUpgradeEvaluation", proxyContext);
			val.AllowSelfServiceUpgradeEvaluation = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "AuditLogTrimmingRetention":
			CheckBlockedSetProperty("AuditLogTrimmingRetention", proxyContext);
			val.AuditLogTrimmingRetention = DataConverter.ToInt32(node, proxyContext);
			break;
		case "Classification":
			CheckBlockedSetProperty("Classification", proxyContext);
			val.Classification = DataConverter.ToString(node, proxyContext);
			break;
		case "CommentsOnSitePagesDisabled":
			CheckBlockedSetProperty("CommentsOnSitePagesDisabled", proxyContext);
			val.CommentsOnSitePagesDisabled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "DisableAppViews":
			CheckBlockedSetProperty("DisableAppViews", proxyContext);
			val.DisableAppViews = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "DisableCompanyWideSharingLinks":
			CheckBlockedSetProperty("DisableCompanyWideSharingLinks", proxyContext);
			val.DisableCompanyWideSharingLinks = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "DisableFlows":
			CheckBlockedSetProperty("DisableFlows", proxyContext);
			val.DisableFlows = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "NeedsB2BUpgrade":
			CheckBlockedSetProperty("NeedsB2BUpgrade", proxyContext);
			val.NeedsB2BUpgrade = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Owner":
			CheckBlockedSetProperty("Owner", proxyContext);
			val.Owner = DataConverter.GetObject<SPUser>(node, proxyContext);
			break;
		case "SandboxedCodeActivationCapability":
			CheckBlockedSetProperty("SandboxedCodeActivationCapability", proxyContext);
			val.SandboxedCodeActivationCapability = DataConverter.ToEnum<SandboxedCodeActivationCapabilities>(node, proxyContext);
			break;
		case "SecondaryContact":
			CheckBlockedSetProperty("SecondaryContact", proxyContext);
			val.SecondaryContact = DataConverter.GetObject<SPUser>(node, proxyContext);
			break;
		case "ShareByEmailEnabled":
			CheckBlockedSetProperty("ShareByEmailEnabled", proxyContext);
			val.ShareByEmailEnabled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ShowPeoplePickerSuggestionsForGuestUsers":
			CheckBlockedSetProperty("ShowPeoplePickerSuggestionsForGuestUsers", proxyContext);
			val.ShowPeoplePickerSuggestionsForGuestUsers = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "ShowUrlStructure":
			CheckBlockedSetProperty("ShowUrlStructure", proxyContext);
			val.ShowURLStructure = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "StatusBarLink":
			CheckBlockedSetProperty("StatusBarLink", proxyContext);
			val.StatusBarLink = DataConverter.ToString(node, proxyContext);
			break;
		case "StatusBarText":
			CheckBlockedSetProperty("StatusBarText", proxyContext);
			val.StatusBarText = DataConverter.ToString(node, proxyContext);
			break;
		case "TrimAuditLog":
			CheckBlockedSetProperty("TrimAuditLog", proxyContext);
			val.TrimAuditLog = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "UIVersionConfigurationEnabled":
			CheckBlockedSetProperty("UIVersionConfigurationEnabled", proxyContext);
			val.UIVersionConfigurationEnabled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "UpgradeScheduled":
			CheckBlockedSetProperty("UpgradeScheduled", proxyContext);
			val.UpgradeScheduled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "UpgradeScheduledDate":
			CheckBlockedSetProperty("UpgradeScheduledDate", proxyContext);
			val.UpgradeScheduledDate = DataConverter.ToDateTime(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	private static bool Exists_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPSite.Exists(text);
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "Exists")
		{
			isVoid = false;
			CheckBlockedMethod("Exists", proxyContext);
			return Exists_MethodProxy(xmlargs, proxyContext);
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
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa5: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPSite val = (SPSite)((target is SPSite) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AllowCreateDeclarativeWorkflow":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowCreateDeclarativeWorkflow", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowCreateDeclarativeWorkflow, proxyContext);
			break;
		case "AllowDesigner":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowDesigner", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowDesigner, proxyContext);
			break;
		case "AllowExternalEmbeddingWrapper":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowExternalEmbeddingWrapper", proxyContext);
			flag = true;
			DataConverter.WriteEnum<ScriptSafeExternalEmbedding>(writer, val.AllowExternalEmbeddingWrapper, proxyContext);
			break;
		case "AllowMasterPageEditing":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowMasterPageEditing", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowMasterPageEditing, proxyContext);
			break;
		case "AllowRevertFromTemplate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowRevertFromTemplate", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowRevertFromTemplate, proxyContext);
			break;
		case "AllowSaveDeclarativeWorkflowAsTemplate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowSaveDeclarativeWorkflowAsTemplate", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowSaveDeclarativeWorkflowAsTemplate, proxyContext);
			break;
		case "AllowSavePublishDeclarativeWorkflow":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowSavePublishDeclarativeWorkflow", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowSavePublishDeclarativeWorkflow, proxyContext);
			break;
		case "AllowSelfServiceUpgrade":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowSelfServiceUpgrade", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowSelfServiceUpgrade, proxyContext);
			break;
		case "AllowSelfServiceUpgradeEvaluation":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AllowSelfServiceUpgradeEvaluation", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.AllowSelfServiceUpgradeEvaluation, proxyContext);
			break;
		case "Audit":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Audit", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Audit, field.ObjectQuery, proxyContext);
			break;
		case "AuditLogTrimmingRetention":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AuditLogTrimmingRetention", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.AuditLogTrimmingRetention, proxyContext);
			break;
		case "CanUpgrade":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanUpgrade", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanUpgrade, proxyContext);
			break;
		case "Classification":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Classification", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Classification, proxyContext);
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
		case "CompatibilityLevel":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CompatibilityLevel", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.CompatibilityLevel, proxyContext);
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
		case "CustomScriptSafeDomains":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomScriptSafeDomains", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.CustomScriptSafeDomains, field.ObjectQuery, proxyContext);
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
		case "DisableCompanyWideSharingLinks":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DisableCompanyWideSharingLinks", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.DisableCompanyWideSharingLinks, proxyContext);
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
		case "EventReceivers":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EventReceivers", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.EventReceivers, field.ObjectQuery, proxyContext);
			break;
		case "ExternalSharingTipsEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ExternalSharingTipsEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ExternalSharingTipsEnabled, proxyContext);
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
		case "GeoLocation":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GeoLocation", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.GeoLocation, proxyContext);
			break;
		case "GroupId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GroupId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.GroupId, proxyContext);
			break;
		case "HubSiteId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HubSiteId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.HubSiteId, proxyContext);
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
		case "IsHubSite":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsHubSite", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsHubSite, proxyContext);
			break;
		case "LockIssue":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LockIssue", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.LockIssue, proxyContext);
			break;
		case "MaxItemsPerThrottledOperation":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MaxItemsPerThrottledOperation", proxyContext);
			flag = true;
			DataConverter.WriteUInt32(writer, val.MaxItemsPerThrottledOperation_Client, proxyContext);
			break;
		case "NeedsB2BUpgrade":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NeedsB2BUpgrade", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.NeedsB2BUpgrade, proxyContext);
			break;
		case "Owner":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Owner", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Owner, field.ObjectQuery, proxyContext);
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
		case "PrimaryUri":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PrimaryUri", proxyContext);
			flag = true;
			DataConverter.WriteAsJson(writer, val.PrimaryUri, proxyContext);
			break;
		case "ReadOnly":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ReadOnly", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ReadOnly, proxyContext);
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
		case "RequiredDesignerVersion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RequiredDesignerVersion", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.RequiredDesignerVersion, proxyContext);
			break;
		case "RootWeb":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RootWeb", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.RootWeb, field.ObjectQuery, proxyContext);
			break;
		case "SandboxedCodeActivationCapability":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SandboxedCodeActivationCapability", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SandboxedCodeActivationCapabilities>(writer, val.SandboxedCodeActivationCapability, proxyContext);
			break;
		case "SecondaryContact":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SecondaryContact", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.SecondaryContact, field.ObjectQuery, proxyContext);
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
		case "ShareByEmailEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShareByEmailEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ShareByEmailEnabled, proxyContext);
			break;
		case "ShareByLinkEnabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShareByLinkEnabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ShareByLinkEnabled, proxyContext);
			break;
		case "ShowPeoplePickerSuggestionsForGuestUsers":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShowPeoplePickerSuggestionsForGuestUsers", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ShowPeoplePickerSuggestionsForGuestUsers, proxyContext);
			break;
		case "ShowUrlStructure":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShowUrlStructure", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ShowURLStructure, proxyContext);
			break;
		case "StatusBarLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StatusBarLink", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.StatusBarLink, proxyContext);
			break;
		case "StatusBarText":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StatusBarText", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.StatusBarText, proxyContext);
			break;
		case "ThicketSupportDisabled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ThicketSupportDisabled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ThicketSupportDisabled, proxyContext);
			break;
		case "TrimAuditLog":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TrimAuditLog", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.TrimAuditLog, proxyContext);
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
		case "UpgradeInfo":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UpgradeInfo", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPSiteUpgradeInfo>(writer, val.UpgradeInfo, proxyContext);
			break;
		case "UpgradeReminderDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UpgradeReminderDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.UpgradeReminderDate, proxyContext);
			break;
		case "UpgradeScheduled":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UpgradeScheduled", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.UpgradeScheduled, proxyContext);
			break;
		case "UpgradeScheduledDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UpgradeScheduledDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.UpgradeScheduledDate, proxyContext);
			break;
		case "Upgrading":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Upgrading", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Upgrading, proxyContext);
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
		case "Usage":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Usage", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPUsageInfo_Client>(writer, val.Usage_Client, proxyContext);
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
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		SPSite val = (SPSite)((target is SPSite) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AllowCreateDeclarativeWorkflow", proxyContext);
			writer.WriteName("AllowCreateDeclarativeWorkflow");
			proxyContext.BeginPerformanceMarker("AllowCreateDeclarativeWorkflow");
			DataConverter.WriteBoolean(writer, val.AllowCreateDeclarativeWorkflow, proxyContext);
			proxyContext.EndPerformanceMarker("AllowCreateDeclarativeWorkflow");
			CheckBlockedGetProperty("AllowDesigner", proxyContext);
			writer.WriteName("AllowDesigner");
			proxyContext.BeginPerformanceMarker("AllowDesigner");
			DataConverter.WriteBoolean(writer, val.AllowDesigner, proxyContext);
			proxyContext.EndPerformanceMarker("AllowDesigner");
			CheckBlockedGetProperty("AllowMasterPageEditing", proxyContext);
			writer.WriteName("AllowMasterPageEditing");
			proxyContext.BeginPerformanceMarker("AllowMasterPageEditing");
			DataConverter.WriteBoolean(writer, val.AllowMasterPageEditing, proxyContext);
			proxyContext.EndPerformanceMarker("AllowMasterPageEditing");
			CheckBlockedGetProperty("AllowRevertFromTemplate", proxyContext);
			writer.WriteName("AllowRevertFromTemplate");
			proxyContext.BeginPerformanceMarker("AllowRevertFromTemplate");
			DataConverter.WriteBoolean(writer, val.AllowRevertFromTemplate, proxyContext);
			proxyContext.EndPerformanceMarker("AllowRevertFromTemplate");
			CheckBlockedGetProperty("AllowSaveDeclarativeWorkflowAsTemplate", proxyContext);
			writer.WriteName("AllowSaveDeclarativeWorkflowAsTemplate");
			proxyContext.BeginPerformanceMarker("AllowSaveDeclarativeWorkflowAsTemplate");
			DataConverter.WriteBoolean(writer, val.AllowSaveDeclarativeWorkflowAsTemplate, proxyContext);
			proxyContext.EndPerformanceMarker("AllowSaveDeclarativeWorkflowAsTemplate");
			CheckBlockedGetProperty("AllowSavePublishDeclarativeWorkflow", proxyContext);
			writer.WriteName("AllowSavePublishDeclarativeWorkflow");
			proxyContext.BeginPerformanceMarker("AllowSavePublishDeclarativeWorkflow");
			DataConverter.WriteBoolean(writer, val.AllowSavePublishDeclarativeWorkflow, proxyContext);
			proxyContext.EndPerformanceMarker("AllowSavePublishDeclarativeWorkflow");
			CheckBlockedGetProperty("AllowSelfServiceUpgrade", proxyContext);
			writer.WriteName("AllowSelfServiceUpgrade");
			proxyContext.BeginPerformanceMarker("AllowSelfServiceUpgrade");
			DataConverter.WriteBoolean(writer, val.AllowSelfServiceUpgrade, proxyContext);
			proxyContext.EndPerformanceMarker("AllowSelfServiceUpgrade");
			CheckBlockedGetProperty("AllowSelfServiceUpgradeEvaluation", proxyContext);
			writer.WriteName("AllowSelfServiceUpgradeEvaluation");
			proxyContext.BeginPerformanceMarker("AllowSelfServiceUpgradeEvaluation");
			DataConverter.WriteBoolean(writer, val.AllowSelfServiceUpgradeEvaluation, proxyContext);
			proxyContext.EndPerformanceMarker("AllowSelfServiceUpgradeEvaluation");
			CheckBlockedGetProperty("AuditLogTrimmingRetention", proxyContext);
			writer.WriteName("AuditLogTrimmingRetention");
			proxyContext.BeginPerformanceMarker("AuditLogTrimmingRetention");
			DataConverter.WriteInt32(writer, val.AuditLogTrimmingRetention, proxyContext);
			proxyContext.EndPerformanceMarker("AuditLogTrimmingRetention");
			CheckBlockedGetProperty("Classification", proxyContext);
			writer.WriteName("Classification");
			proxyContext.BeginPerformanceMarker("Classification");
			DataConverter.WriteString(writer, val.Classification, proxyContext);
			proxyContext.EndPerformanceMarker("Classification");
			CheckBlockedGetProperty("CompatibilityLevel", proxyContext);
			writer.WriteName("CompatibilityLevel");
			proxyContext.BeginPerformanceMarker("CompatibilityLevel");
			DataConverter.WriteInt32(writer, val.CompatibilityLevel, proxyContext);
			proxyContext.EndPerformanceMarker("CompatibilityLevel");
			CheckBlockedGetProperty("CurrentChangeToken", proxyContext);
			writer.WriteName("CurrentChangeToken");
			proxyContext.BeginPerformanceMarker("CurrentChangeToken");
			DataConverter.WriteAsJson<SPChangeToken>(writer, val.CurrentChangeToken, proxyContext);
			proxyContext.EndPerformanceMarker("CurrentChangeToken");
			CheckBlockedGetProperty("DisableAppViews", proxyContext);
			writer.WriteName("DisableAppViews");
			proxyContext.BeginPerformanceMarker("DisableAppViews");
			DataConverter.WriteBoolean(writer, val.DisableAppViews, proxyContext);
			proxyContext.EndPerformanceMarker("DisableAppViews");
			CheckBlockedGetProperty("DisableCompanyWideSharingLinks", proxyContext);
			writer.WriteName("DisableCompanyWideSharingLinks");
			proxyContext.BeginPerformanceMarker("DisableCompanyWideSharingLinks");
			DataConverter.WriteBoolean(writer, val.DisableCompanyWideSharingLinks, proxyContext);
			proxyContext.EndPerformanceMarker("DisableCompanyWideSharingLinks");
			CheckBlockedGetProperty("DisableFlows", proxyContext);
			writer.WriteName("DisableFlows");
			proxyContext.BeginPerformanceMarker("DisableFlows");
			DataConverter.WriteBoolean(writer, val.DisableFlows, proxyContext);
			proxyContext.EndPerformanceMarker("DisableFlows");
			CheckBlockedGetProperty("ExternalSharingTipsEnabled", proxyContext);
			writer.WriteName("ExternalSharingTipsEnabled");
			proxyContext.BeginPerformanceMarker("ExternalSharingTipsEnabled");
			DataConverter.WriteBoolean(writer, val.ExternalSharingTipsEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("ExternalSharingTipsEnabled");
			CheckBlockedGetProperty("GeoLocation", proxyContext);
			writer.WriteName("GeoLocation");
			proxyContext.BeginPerformanceMarker("GeoLocation");
			DataConverter.WriteString(writer, val.GeoLocation, proxyContext);
			proxyContext.EndPerformanceMarker("GeoLocation");
			CheckBlockedGetProperty("GroupId", proxyContext);
			writer.WriteName("GroupId");
			proxyContext.BeginPerformanceMarker("GroupId");
			DataConverter.WriteGuid(writer, val.GroupId, proxyContext);
			proxyContext.EndPerformanceMarker("GroupId");
			CheckBlockedGetProperty("HubSiteId", proxyContext);
			writer.WriteName("HubSiteId");
			proxyContext.BeginPerformanceMarker("HubSiteId");
			DataConverter.WriteGuid(writer, val.HubSiteId, proxyContext);
			proxyContext.EndPerformanceMarker("HubSiteId");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, val.ID, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("IsHubSite", proxyContext);
			writer.WriteName("IsHubSite");
			proxyContext.BeginPerformanceMarker("IsHubSite");
			DataConverter.WriteBoolean(writer, val.IsHubSite, proxyContext);
			proxyContext.EndPerformanceMarker("IsHubSite");
			CheckBlockedGetProperty("LockIssue", proxyContext);
			writer.WriteName("LockIssue");
			proxyContext.BeginPerformanceMarker("LockIssue");
			DataConverter.WriteString(writer, val.LockIssue, proxyContext);
			proxyContext.EndPerformanceMarker("LockIssue");
			CheckBlockedGetProperty("MaxItemsPerThrottledOperation", proxyContext);
			writer.WriteName("MaxItemsPerThrottledOperation");
			proxyContext.BeginPerformanceMarker("MaxItemsPerThrottledOperation");
			DataConverter.WriteUInt32(writer, val.MaxItemsPerThrottledOperation_Client, proxyContext);
			proxyContext.EndPerformanceMarker("MaxItemsPerThrottledOperation");
			CheckBlockedGetProperty("NeedsB2BUpgrade", proxyContext);
			writer.WriteName("NeedsB2BUpgrade");
			proxyContext.BeginPerformanceMarker("NeedsB2BUpgrade");
			DataConverter.WriteBoolean(writer, val.NeedsB2BUpgrade, proxyContext);
			proxyContext.EndPerformanceMarker("NeedsB2BUpgrade");
			CheckBlockedGetProperty("ResourcePath", proxyContext);
			writer.WriteName("ResourcePath");
			proxyContext.BeginPerformanceMarker("ResourcePath");
			DataConverter.WriteAsJson<SPResourcePath>(writer, val.Path, proxyContext);
			proxyContext.EndPerformanceMarker("ResourcePath");
			CheckBlockedGetProperty("PrimaryUri", proxyContext);
			writer.WriteName("PrimaryUri");
			proxyContext.BeginPerformanceMarker("PrimaryUri");
			DataConverter.WriteAsJson(writer, val.PrimaryUri, proxyContext);
			proxyContext.EndPerformanceMarker("PrimaryUri");
			CheckBlockedGetProperty("ReadOnly", proxyContext);
			writer.WriteName("ReadOnly");
			proxyContext.BeginPerformanceMarker("ReadOnly");
			DataConverter.WriteBoolean(writer, val.ReadOnly, proxyContext);
			proxyContext.EndPerformanceMarker("ReadOnly");
			CheckBlockedGetProperty("RequiredDesignerVersion", proxyContext);
			writer.WriteName("RequiredDesignerVersion");
			proxyContext.BeginPerformanceMarker("RequiredDesignerVersion");
			DataConverter.WriteString(writer, val.RequiredDesignerVersion, proxyContext);
			proxyContext.EndPerformanceMarker("RequiredDesignerVersion");
			CheckBlockedGetProperty("SandboxedCodeActivationCapability", proxyContext);
			writer.WriteName("SandboxedCodeActivationCapability");
			proxyContext.BeginPerformanceMarker("SandboxedCodeActivationCapability");
			DataConverter.WriteEnum<SandboxedCodeActivationCapabilities>(writer, val.SandboxedCodeActivationCapability, proxyContext);
			proxyContext.EndPerformanceMarker("SandboxedCodeActivationCapability");
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			writer.WriteName("ServerRelativeUrl");
			proxyContext.BeginPerformanceMarker("ServerRelativeUrl");
			DataConverter.WriteString(writer, val.ServerRelativeUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRelativeUrl");
			CheckBlockedGetProperty("ShareByEmailEnabled", proxyContext);
			writer.WriteName("ShareByEmailEnabled");
			proxyContext.BeginPerformanceMarker("ShareByEmailEnabled");
			DataConverter.WriteBoolean(writer, val.ShareByEmailEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("ShareByEmailEnabled");
			CheckBlockedGetProperty("ShareByLinkEnabled", proxyContext);
			writer.WriteName("ShareByLinkEnabled");
			proxyContext.BeginPerformanceMarker("ShareByLinkEnabled");
			DataConverter.WriteBoolean(writer, val.ShareByLinkEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("ShareByLinkEnabled");
			CheckBlockedGetProperty("ShowUrlStructure", proxyContext);
			writer.WriteName("ShowUrlStructure");
			proxyContext.BeginPerformanceMarker("ShowUrlStructure");
			DataConverter.WriteBoolean(writer, val.ShowURLStructure, proxyContext);
			proxyContext.EndPerformanceMarker("ShowUrlStructure");
			CheckBlockedGetProperty("TrimAuditLog", proxyContext);
			writer.WriteName("TrimAuditLog");
			proxyContext.BeginPerformanceMarker("TrimAuditLog");
			DataConverter.WriteBoolean(writer, val.TrimAuditLog, proxyContext);
			proxyContext.EndPerformanceMarker("TrimAuditLog");
			CheckBlockedGetProperty("UIVersionConfigurationEnabled", proxyContext);
			writer.WriteName("UIVersionConfigurationEnabled");
			proxyContext.BeginPerformanceMarker("UIVersionConfigurationEnabled");
			DataConverter.WriteBoolean(writer, val.UIVersionConfigurationEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("UIVersionConfigurationEnabled");
			CheckBlockedGetProperty("UpgradeReminderDate", proxyContext);
			writer.WriteName("UpgradeReminderDate");
			proxyContext.BeginPerformanceMarker("UpgradeReminderDate");
			DataConverter.WriteDateTime(writer, val.UpgradeReminderDate, proxyContext);
			proxyContext.EndPerformanceMarker("UpgradeReminderDate");
			CheckBlockedGetProperty("UpgradeScheduled", proxyContext);
			writer.WriteName("UpgradeScheduled");
			proxyContext.BeginPerformanceMarker("UpgradeScheduled");
			DataConverter.WriteBoolean(writer, val.UpgradeScheduled, proxyContext);
			proxyContext.EndPerformanceMarker("UpgradeScheduled");
			CheckBlockedGetProperty("UpgradeScheduledDate", proxyContext);
			writer.WriteName("UpgradeScheduledDate");
			proxyContext.BeginPerformanceMarker("UpgradeScheduledDate");
			DataConverter.WriteDateTime(writer, val.UpgradeScheduledDate, proxyContext);
			proxyContext.EndPerformanceMarker("UpgradeScheduledDate");
			CheckBlockedGetProperty("Upgrading", proxyContext);
			writer.WriteName("Upgrading");
			proxyContext.BeginPerformanceMarker("Upgrading");
			DataConverter.WriteBoolean(writer, val.Upgrading, proxyContext);
			proxyContext.EndPerformanceMarker("Upgrading");
			CheckBlockedGetProperty("Url", proxyContext);
			writer.WriteName("Url");
			proxyContext.BeginPerformanceMarker("Url");
			DataConverter.WriteString(writer, val.Url, proxyContext);
			proxyContext.EndPerformanceMarker("Url");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPSite val = (SPSite)((target is SPSite) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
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

	private static SPProvisionedMigrationContainersInfo ProvisionMigrationContainers_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.ProvisionMigrationContainers();
	}

	private static SPProvisionedMigrationQueueInfo ProvisionMigrationQueue_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.ProvisionMigrationQueue();
	}

	private static void JoinHubSite_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		target.JoinHubSite(guid);
	}

	private static SPHubSite MakeHubSite_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.MakeHubSite();
	}

	private static void RemoveHubSite_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.RemoveHubSite();
	}

	private static SPHubSite RegisterHubSite_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.RegisterHubSite();
	}

	private static void UnregisterHubSite_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.UnregisterHubSite();
	}

	private static SPCustomerKeyStatusInfo OnboardTenantForBringYourOwnKey_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPCustomerKeyInfo val = argument.ConvertTo<SPCustomerKeyInfo>();
		return target.OnboardTenantForBringYourOwnKey(val);
	}

	private static SPCustomerKeyStatusInfo RollTenantBringYourOwnKey_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPCustomerKeyVaultKeyType val = argument.ConvertTo<SPCustomerKeyVaultKeyType>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPCustomerKeyVaultInfo val2 = argument.ConvertTo<SPCustomerKeyVaultInfo>();
		return target.RollTenantBringYourOwnKey(val, val2);
	}

	private static SPCustomerKeyStatusInfo GetBringYourOwnKeyTenantStatus_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetBringYourOwnKeyTenantStatus();
	}

	private static SPCustomerKeyStatusInfo GetBringYourOwnKeySiteStatus_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetBringYourOwnKeySiteStatus();
	}

	private static SPCustomerKeyStatusInfo RecoverTenantForBringYourOwnKey_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPCustomerKeyInfo val = argument.ConvertTo<SPCustomerKeyInfo>();
		return target.RecoverTenantForBringYourOwnKey(val);
	}

	private static void UpdateClientObjectModelUseRemoteAPIsPermissionSetting_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = argument.ConvertTo<bool>();
		target.UpdateClientObjectModelUseRemoteAPIsPermissionSetting(flag);
	}

	private static bool NeedsUpgradeByType_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag2 = argument.ConvertTo<bool>();
		return target.NeedsUpgradeByType(flag, flag2);
	}

	private static SPSiteHealthSummary RunHealthCheck_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag2 = argument.ConvertTo<bool>();
		return target.RunHealthCheck(guid, flag, flag2);
	}

	private static void CreatePreviewSPSite_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag2 = argument.ConvertTo<bool>();
		target.CreatePreviewSPSite(flag, flag2);
	}

	private static void RunUpgradeSiteSession_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag2 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag3 = argument.ConvertTo<bool>();
		target.RunUpgradeSiteSession(flag, flag2, flag3);
	}

	private static bool DeleteMigrationJob_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.DeleteMigrationJob(guid);
	}

	private static SPMigrationJobStatusCollection GetMigrationStatus_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetMigrationStatus();
	}

	private static SPMigrationJobState GetMigrationJobStatus_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.GetMigrationJobStatus(guid);
	}

	private static Guid CreateMigrationJob_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = argument.ConvertTo<string>();
		return target.CreateMigrationJob(guid, text, text2, text3);
	}

	private static Guid CreateMigrationJobEncrypted_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		EncryptionOption val = argument.ConvertTo<EncryptionOption>();
		return target.CreateMigrationJobEncrypted(guid, text, text2, text3, val);
	}

	private static Guid CreateMigrationIngestionJob_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		IngestionTaskKey val = argument.ConvertTo<IngestionTaskKey>();
		return target.CreateMigrationIngestionJob(guid, text, text2, text3, val);
	}

	private static void MultiGeoCopyJob_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		byte[] array = argument.ConvertTo<byte[]>();
		target.MultiGeoCopyJob(guid, num, array);
	}

	private static SPCopyMigrationInfo CreateCopyJob_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Uri[] array = argument.ConvertTo<Uri[]>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Uri uri = argument.ConvertTo<Uri>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPCopyMigrationOptions val = argument.ConvertTo<SPCopyMigrationOptions>();
		return target.CreateCopyJob(array, uri, val);
	}

	private static List<SPCopyMigrationInfo> CreateCopyJobs_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Uri[] array = argument.ConvertTo<Uri[]>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Uri uri = argument.ConvertTo<Uri>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		SPCopyMigrationOptions val = argument.ConvertTo<SPCopyMigrationOptions>();
		return target.CreateCopyJobs(array, uri, val);
	}

	private static SPCopyJobProgress GetCopyJobProgress_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPCopyMigrationInfo val = argument.ConvertTo<SPCopyMigrationInfo>();
		return target.GetCopyJobProgress(val);
	}

	private static SPChangeCollection GetChanges_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPChangeQuery val = argument.ConvertTo<SPChangeQuery>();
		return target.GetChanges(val);
	}

	private static SPRecycleBinItemCollection GetRecycleBinItems_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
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

	private static SPWeb OpenWeb_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.OpenWeb(text);
	}

	private static SPWeb OpenWebUsingPath_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		return target.OpenWeb(val);
	}

	private static SPWeb OpenWebById_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.OpenWeb(guid);
	}

	private static SPResourcePath GetWebPath_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid guid2 = argument.ConvertTo<Guid>();
		return target.GetWebPath(guid, guid2);
	}

	private static void ExtendUpgradeReminderDate_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.ExtendUpgradeReminderDate();
	}

	private static void RestUpdate_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.RestUpdate();
	}

	private static SPWebTemplateCollection GetWebTemplates_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		uint num = argument.ConvertTo<uint>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num2 = argument.ConvertTo<int>();
		return target.GetWebTemplates(num, num2);
	}

	private static SPListTemplateCollection GetCustomListTemplates_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		return target.GetCustomListTemplates(val);
	}

	private static SPList GetCatalog_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		return target.GetCatalog_Client(num);
	}

	private static void Invalidate_MethodProxy(SPSite target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Invalidate();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPSite val = (SPSite)((target is SPSite) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "ProvisionMigrationContainers":
			isVoid = false;
			CheckBlockedMethod("ProvisionMigrationContainers", proxyContext);
			return ProvisionMigrationContainers_MethodProxy(val, xmlargs, proxyContext);
		case "ProvisionMigrationQueue":
			isVoid = false;
			CheckBlockedMethod("ProvisionMigrationQueue", proxyContext);
			return ProvisionMigrationQueue_MethodProxy(val, xmlargs, proxyContext);
		case "JoinHubSite":
			isVoid = true;
			CheckBlockedMethod("JoinHubSite", proxyContext);
			JoinHubSite_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "MakeHubSite":
			isVoid = false;
			CheckBlockedMethod("MakeHubSite", proxyContext);
			return MakeHubSite_MethodProxy(val, xmlargs, proxyContext);
		case "RemoveHubSite":
			isVoid = true;
			CheckBlockedMethod("RemoveHubSite", proxyContext);
			RemoveHubSite_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RegisterHubSite":
			isVoid = false;
			CheckBlockedMethod("RegisterHubSite", proxyContext);
			return RegisterHubSite_MethodProxy(val, xmlargs, proxyContext);
		case "UnregisterHubSite":
			isVoid = true;
			CheckBlockedMethod("UnregisterHubSite", proxyContext);
			UnregisterHubSite_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "OnboardTenantForBringYourOwnKey":
			isVoid = false;
			CheckBlockedMethod("OnboardTenantForBringYourOwnKey", proxyContext);
			return OnboardTenantForBringYourOwnKey_MethodProxy(val, xmlargs, proxyContext);
		case "RollTenantBringYourOwnKey":
			isVoid = false;
			CheckBlockedMethod("RollTenantBringYourOwnKey", proxyContext);
			return RollTenantBringYourOwnKey_MethodProxy(val, xmlargs, proxyContext);
		case "GetBringYourOwnKeyTenantStatus":
			isVoid = false;
			CheckBlockedMethod("GetBringYourOwnKeyTenantStatus", proxyContext);
			return GetBringYourOwnKeyTenantStatus_MethodProxy(val, xmlargs, proxyContext);
		case "GetBringYourOwnKeySiteStatus":
			isVoid = false;
			CheckBlockedMethod("GetBringYourOwnKeySiteStatus", proxyContext);
			return GetBringYourOwnKeySiteStatus_MethodProxy(val, xmlargs, proxyContext);
		case "RecoverTenantForBringYourOwnKey":
			isVoid = false;
			CheckBlockedMethod("RecoverTenantForBringYourOwnKey", proxyContext);
			return RecoverTenantForBringYourOwnKey_MethodProxy(val, xmlargs, proxyContext);
		case "UpdateClientObjectModelUseRemoteAPIsPermissionSetting":
			isVoid = true;
			CheckBlockedMethod("UpdateClientObjectModelUseRemoteAPIsPermissionSetting", proxyContext);
			UpdateClientObjectModelUseRemoteAPIsPermissionSetting_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "NeedsUpgradeByType":
			isVoid = false;
			CheckBlockedMethod("NeedsUpgradeByType", proxyContext);
			return NeedsUpgradeByType_MethodProxy(val, xmlargs, proxyContext);
		case "RunHealthCheck":
			isVoid = false;
			CheckBlockedMethod("RunHealthCheck", proxyContext);
			return RunHealthCheck_MethodProxy(val, xmlargs, proxyContext);
		case "CreatePreviewSPSite":
			isVoid = true;
			CheckBlockedMethod("CreatePreviewSPSite", proxyContext);
			CreatePreviewSPSite_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RunUpgradeSiteSession":
			isVoid = true;
			CheckBlockedMethod("RunUpgradeSiteSession", proxyContext);
			RunUpgradeSiteSession_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteMigrationJob":
			isVoid = false;
			CheckBlockedMethod("DeleteMigrationJob", proxyContext);
			return DeleteMigrationJob_MethodProxy(val, xmlargs, proxyContext);
		case "GetMigrationStatus":
			isVoid = false;
			CheckBlockedMethod("GetMigrationStatus", proxyContext);
			return GetMigrationStatus_MethodProxy(val, xmlargs, proxyContext);
		case "GetMigrationJobStatus":
			isVoid = false;
			CheckBlockedMethod("GetMigrationJobStatus", proxyContext);
			return GetMigrationJobStatus_MethodProxy(val, xmlargs, proxyContext);
		case "CreateMigrationJob":
			isVoid = false;
			CheckBlockedMethod("CreateMigrationJob", proxyContext);
			return CreateMigrationJob_MethodProxy(val, xmlargs, proxyContext);
		case "CreateMigrationJobEncrypted":
			isVoid = false;
			CheckBlockedMethod("CreateMigrationJobEncrypted", proxyContext);
			return CreateMigrationJobEncrypted_MethodProxy(val, xmlargs, proxyContext);
		case "CreateMigrationIngestionJob":
			isVoid = false;
			CheckBlockedMethod("CreateMigrationIngestionJob", proxyContext);
			return CreateMigrationIngestionJob_MethodProxy(val, xmlargs, proxyContext);
		case "MultiGeoCopyJob":
			isVoid = true;
			CheckBlockedMethod("MultiGeoCopyJob", proxyContext);
			MultiGeoCopyJob_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CreateCopyJob":
			isVoid = false;
			CheckBlockedMethod("CreateCopyJob", proxyContext);
			return CreateCopyJob_MethodProxy(val, xmlargs, proxyContext);
		case "CreateCopyJobs":
			isVoid = false;
			CheckBlockedMethod("CreateCopyJobs", proxyContext);
			return CreateCopyJobs_MethodProxy(val, xmlargs, proxyContext);
		case "GetCopyJobProgress":
			isVoid = false;
			CheckBlockedMethod("GetCopyJobProgress", proxyContext);
			return GetCopyJobProgress_MethodProxy(val, xmlargs, proxyContext);
		case "GetChanges":
			isVoid = false;
			CheckBlockedMethod("GetChanges", proxyContext);
			return GetChanges_MethodProxy(val, xmlargs, proxyContext);
		case "GetRecycleBinItems":
			isVoid = false;
			CheckBlockedMethod("GetRecycleBinItems", proxyContext);
			return GetRecycleBinItems_MethodProxy(val, xmlargs, proxyContext);
		case "OpenWeb":
			isVoid = false;
			CheckBlockedMethod("OpenWeb", proxyContext);
			return OpenWeb_MethodProxy(val, xmlargs, proxyContext);
		case "OpenWebUsingPath":
			isVoid = false;
			CheckBlockedMethod("OpenWebUsingPath", proxyContext);
			return OpenWebUsingPath_MethodProxy(val, xmlargs, proxyContext);
		case "OpenWebById":
			isVoid = false;
			CheckBlockedMethod("OpenWebById", proxyContext);
			return OpenWebById_MethodProxy(val, xmlargs, proxyContext);
		case "GetWebPath":
			isVoid = false;
			CheckBlockedMethod("GetWebPath", proxyContext);
			return GetWebPath_MethodProxy(val, xmlargs, proxyContext);
		case "ExtendUpgradeReminderDate":
			isVoid = true;
			CheckBlockedMethod("ExtendUpgradeReminderDate", proxyContext);
			ExtendUpgradeReminderDate_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "RestUpdate":
			isVoid = true;
			CheckBlockedMethod("RestUpdate", proxyContext);
			RestUpdate_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetWebTemplates":
			isVoid = false;
			CheckBlockedMethod("GetWebTemplates", proxyContext);
			return GetWebTemplates_MethodProxy(val, xmlargs, proxyContext);
		case "GetCustomListTemplates":
			isVoid = false;
			CheckBlockedMethod("GetCustomListTemplates", proxyContext);
			return GetCustomListTemplates_MethodProxy(val, xmlargs, proxyContext);
		case "GetCatalog":
			isVoid = false;
			CheckBlockedMethod("GetCatalog", proxyContext);
			return GetCatalog_MethodProxy(val, xmlargs, proxyContext);
		case "Invalidate":
			isVoid = true;
			CheckBlockedMethod("Invalidate", proxyContext);
			Invalidate_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static bool Exists_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return SPSite.Exists(text);
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "Exists")
		{
			isVoid = false;
			CheckBlockedMethod("Exists", proxyContext);
			return Exists_MethodProxy(xmlargs, proxyContext);
		}
		throw new ArgumentOutOfRangeException(methodName);
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPSite val = (SPSite)((target is SPSite) ? target : null);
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
		case "AllowCreateDeclarativeWorkflow":
			CheckBlockedSetProperty("AllowCreateDeclarativeWorkflow", proxyContext);
			val.AllowCreateDeclarativeWorkflow = node.ConvertTo<bool>();
			break;
		case "AllowDesigner":
			CheckBlockedSetProperty("AllowDesigner", proxyContext);
			val.AllowDesigner = node.ConvertTo<bool>();
			break;
		case "AllowExternalEmbeddingWrapper":
			CheckBlockedSetProperty("AllowExternalEmbeddingWrapper", proxyContext);
			val.AllowExternalEmbeddingWrapper = node.ConvertTo<ScriptSafeExternalEmbedding>();
			break;
		case "AllowMasterPageEditing":
			CheckBlockedSetProperty("AllowMasterPageEditing", proxyContext);
			val.AllowMasterPageEditing = node.ConvertTo<bool>();
			break;
		case "AllowRevertFromTemplate":
			CheckBlockedSetProperty("AllowRevertFromTemplate", proxyContext);
			val.AllowRevertFromTemplate = node.ConvertTo<bool>();
			break;
		case "AllowSaveDeclarativeWorkflowAsTemplate":
			CheckBlockedSetProperty("AllowSaveDeclarativeWorkflowAsTemplate", proxyContext);
			val.AllowSaveDeclarativeWorkflowAsTemplate = node.ConvertTo<bool>();
			break;
		case "AllowSavePublishDeclarativeWorkflow":
			CheckBlockedSetProperty("AllowSavePublishDeclarativeWorkflow", proxyContext);
			val.AllowSavePublishDeclarativeWorkflow = node.ConvertTo<bool>();
			break;
		case "AllowSelfServiceUpgrade":
			CheckBlockedSetProperty("AllowSelfServiceUpgrade", proxyContext);
			val.AllowSelfServiceUpgrade = node.ConvertTo<bool>();
			break;
		case "AllowSelfServiceUpgradeEvaluation":
			CheckBlockedSetProperty("AllowSelfServiceUpgradeEvaluation", proxyContext);
			val.AllowSelfServiceUpgradeEvaluation = node.ConvertTo<bool>();
			break;
		case "AuditLogTrimmingRetention":
			CheckBlockedSetProperty("AuditLogTrimmingRetention", proxyContext);
			val.AuditLogTrimmingRetention = node.ConvertTo<int>();
			break;
		case "Classification":
			CheckBlockedSetProperty("Classification", proxyContext);
			val.Classification = node.ConvertTo<string>();
			break;
		case "CommentsOnSitePagesDisabled":
			CheckBlockedSetProperty("CommentsOnSitePagesDisabled", proxyContext);
			val.CommentsOnSitePagesDisabled = node.ConvertTo<bool>();
			break;
		case "DisableAppViews":
			CheckBlockedSetProperty("DisableAppViews", proxyContext);
			val.DisableAppViews = node.ConvertTo<bool>();
			break;
		case "DisableCompanyWideSharingLinks":
			CheckBlockedSetProperty("DisableCompanyWideSharingLinks", proxyContext);
			val.DisableCompanyWideSharingLinks = node.ConvertTo<bool>();
			break;
		case "DisableFlows":
			CheckBlockedSetProperty("DisableFlows", proxyContext);
			val.DisableFlows = node.ConvertTo<bool>();
			break;
		case "NeedsB2BUpgrade":
			CheckBlockedSetProperty("NeedsB2BUpgrade", proxyContext);
			val.NeedsB2BUpgrade = node.ConvertTo<bool>();
			break;
		case "Owner":
			CheckBlockedSetProperty("Owner", proxyContext);
			val.Owner = node.ConvertTo<SPUser>();
			break;
		case "SandboxedCodeActivationCapability":
			CheckBlockedSetProperty("SandboxedCodeActivationCapability", proxyContext);
			val.SandboxedCodeActivationCapability = node.ConvertTo<SandboxedCodeActivationCapabilities>();
			break;
		case "SecondaryContact":
			CheckBlockedSetProperty("SecondaryContact", proxyContext);
			val.SecondaryContact = node.ConvertTo<SPUser>();
			break;
		case "ShareByEmailEnabled":
			CheckBlockedSetProperty("ShareByEmailEnabled", proxyContext);
			val.ShareByEmailEnabled = node.ConvertTo<bool>();
			break;
		case "ShowPeoplePickerSuggestionsForGuestUsers":
			CheckBlockedSetProperty("ShowPeoplePickerSuggestionsForGuestUsers", proxyContext);
			val.ShowPeoplePickerSuggestionsForGuestUsers = node.ConvertTo<bool>();
			break;
		case "ShowUrlStructure":
			CheckBlockedSetProperty("ShowUrlStructure", proxyContext);
			val.ShowURLStructure = node.ConvertTo<bool>();
			break;
		case "StatusBarLink":
			CheckBlockedSetProperty("StatusBarLink", proxyContext);
			val.StatusBarLink = node.ConvertTo<string>();
			break;
		case "StatusBarText":
			CheckBlockedSetProperty("StatusBarText", proxyContext);
			val.StatusBarText = node.ConvertTo<string>();
			break;
		case "TrimAuditLog":
			CheckBlockedSetProperty("TrimAuditLog", proxyContext);
			val.TrimAuditLog = node.ConvertTo<bool>();
			break;
		case "UIVersionConfigurationEnabled":
			CheckBlockedSetProperty("UIVersionConfigurationEnabled", proxyContext);
			val.UIVersionConfigurationEnabled = node.ConvertTo<bool>();
			break;
		case "UpgradeScheduled":
			CheckBlockedSetProperty("UpgradeScheduled", proxyContext);
			val.UpgradeScheduled = node.ConvertTo<bool>();
			break;
		case "UpgradeScheduledDate":
			CheckBlockedSetProperty("UpgradeScheduledDate", proxyContext);
			val.UpgradeScheduledDate = node.ConvertTo<DateTime>();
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
			Name = "CreateCopyJob",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateCopyJob",
			WildcardPath = false,
			ReturnType = typeof(SPCopyMigrationInfo),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "exportObjectUris",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Uri[]),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "destinationUri",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Uri),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "options",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPCopyMigrationOptions),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateCopyJobs",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateCopyJobs",
			WildcardPath = false,
			ReturnType = typeof(List<SPCopyMigrationInfo>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "exportObjectUris",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Uri[]),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "destinationUri",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Uri),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "options",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPCopyMigrationOptions),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateMigrationIngestionJob",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateMigrationIngestionJob",
			WildcardPath = false,
			ReturnType = typeof(Guid),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "gWebId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "azureContainerSourceUri",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "azureContainerManifestUri",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "azureQueueReportUri",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "ingestionTaskKey",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(IngestionTaskKey),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateMigrationJob",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateMigrationJob",
			WildcardPath = false,
			ReturnType = typeof(Guid),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "gWebId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "azureContainerSourceUri",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "azureContainerManifestUri",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "azureQueueReportUri",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateMigrationJobEncrypted",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateMigrationJobEncrypted",
			WildcardPath = false,
			ReturnType = typeof(Guid),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "gWebId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "azureContainerSourceUri",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "azureContainerManifestUri",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "azureQueueReportUri",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "options",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(EncryptionOption),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreatePreviewSPSite",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreatePreviewSPSite",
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
			Name = "upgrade",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "sendemail",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeleteMigrationJob",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteMigrationJob",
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
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "Exists",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Exists",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.None,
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
			Name = "ExtendUpgradeReminderDate",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ExtendUpgradeReminderDate",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "GetBringYourOwnKeySiteStatus",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetBringYourOwnKeySiteStatus",
			WildcardPath = false,
			ReturnType = typeof(SPCustomerKeyStatusInfo),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "GetBringYourOwnKeyTenantStatus",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetBringYourOwnKeyTenantStatus",
			WildcardPath = false,
			ReturnType = typeof(SPCustomerKeyStatusInfo),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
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
			Name = "GetCopyJobProgress",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetCopyJobProgress",
			WildcardPath = false,
			ReturnType = typeof(SPCopyJobProgress),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "copyJobInfo",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPCopyMigrationInfo),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetCustomListTemplates",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetCustomListTemplates",
			WildcardPath = false,
			ReturnType = typeof(SPListTemplateCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "web",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPWeb),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetMigrationJobStatus",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetMigrationJobStatus",
			WildcardPath = false,
			ReturnType = typeof(SPMigrationJobState),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetMigrationStatus",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetMigrationStatus",
			WildcardPath = false,
			ReturnType = typeof(SPMigrationJobStatusCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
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
			Name = "GetWebPath",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetWebPath",
			WildcardPath = false,
			ReturnType = typeof(SPResourcePath),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "siteId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "webId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetWebTemplates",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetWebTemplates",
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
			Name = "LCID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(uint),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "overrideCompatLevel",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "Invalidate",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Invalidate",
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
			Name = "JoinHubSite",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "JoinHubSite",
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
			Name = "hubSiteId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "MakeHubSite",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "MakeHubSite",
			WildcardPath = false,
			ReturnType = typeof(SPHubSite),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item = new MethodInformation
		{
			Name = "MultiGeoCopyJob",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "MultiGeoCopyJob",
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
			Name = "jobId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "userId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "binaryPayload",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(byte[]),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "NeedsUpgradeByType",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "NeedsUpgradeByType",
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
			Name = "versionUpgrade",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "recursive",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "OnboardTenantForBringYourOwnKey",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "OnboardTenantForBringYourOwnKey",
			WildcardPath = false,
			ReturnType = typeof(SPCustomerKeyStatusInfo),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "keyInfo",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPCustomerKeyInfo),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "OpenWeb",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "OpenWeb",
			WildcardPath = false,
			ReturnType = typeof(SPWeb),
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
			Name = "OpenWebById",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "OpenWeb",
			WildcardPath = false,
			ReturnType = typeof(SPWeb),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "gWebId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "OpenWebUsingPath",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "OpenWeb",
			WildcardPath = false,
			ReturnType = typeof(SPWeb),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "path",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "ProvisionMigrationContainers",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ProvisionMigrationContainers",
			WildcardPath = false,
			ReturnType = typeof(SPProvisionedMigrationContainersInfo),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "ProvisionMigrationQueue",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ProvisionMigrationQueue",
			WildcardPath = false,
			ReturnType = typeof(SPProvisionedMigrationQueueInfo),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "RecoverTenantForBringYourOwnKey",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RecoverTenantForBringYourOwnKey",
			WildcardPath = false,
			ReturnType = typeof(SPCustomerKeyStatusInfo),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "keyInfo",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPCustomerKeyInfo),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "RegisterHubSite",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "RegisterHubSite",
			WildcardPath = false,
			ReturnType = typeof(SPHubSite),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "RemoveHubSite",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "RemoveHubSite",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "RestUpdate",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "RestUpdate",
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
			Name = "RollTenantBringYourOwnKey",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RollTenantBringYourOwnKey",
			WildcardPath = false,
			ReturnType = typeof(SPCustomerKeyStatusInfo),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "keyType",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPCustomerKeyVaultKeyType),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "keyVaultInfo",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPCustomerKeyVaultInfo),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RunHealthCheck",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RunHealthCheck",
			WildcardPath = false,
			ReturnType = typeof(SPSiteHealthSummary),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "ruleId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "bRepair",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "bRunAlways",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RunUpgradeSiteSession",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RunUpgradeSiteSession",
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
			Name = "versionUpgrade",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "queueOnly",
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
		yield return item;
		yield return new MethodInformation
		{
			Name = "UnregisterHubSite",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "UnregisterHubSite",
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
			Name = "UpdateClientObjectModelUseRemoteAPIsPermissionSetting",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UpdateClientObjectModelUseRemoteAPIsPermissionSetting",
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
			Name = "requireUseRemoteAPIs",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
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
			Name = "AllowCreateDeclarativeWorkflow",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowCreateDeclarativeWorkflow",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowDesigner",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowDesigner",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowExternalEmbeddingWrapper",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(ScriptSafeExternalEmbedding),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(ScriptSafeExternalEmbedding)0,
			OriginalName = "AllowExternalEmbeddingWrapper",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowMasterPageEditing",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowMasterPageEditing",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowRevertFromTemplate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowRevertFromTemplate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowSaveDeclarativeWorkflowAsTemplate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowSaveDeclarativeWorkflowAsTemplate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowSavePublishDeclarativeWorkflow",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowSavePublishDeclarativeWorkflow",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowSelfServiceUpgrade",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowSelfServiceUpgrade",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AllowSelfServiceUpgradeEvaluation",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "AllowSelfServiceUpgradeEvaluation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Audit",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPAudit),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Audit",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AuditLogTrimmingRetention",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "AuditLogTrimmingRetention",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanUpgrade",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanUpgrade",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Classification",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Classification",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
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
			Name = "CompatibilityLevel",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "CompatibilityLevel",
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
			Name = "CustomScriptSafeDomains",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPScriptSafeDomainsCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomScriptSafeDomains",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DisableAppViews",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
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
			Name = "DisableCompanyWideSharingLinks",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "DisableCompanyWideSharingLinks",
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
			ExcludeFromDefaultRetrieval = false,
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
			Name = "ExternalSharingTipsEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ExternalSharingTipsEnabled",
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
			Name = "GeoLocation",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GeoLocation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GroupId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "GroupId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HubSiteId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "HubSiteId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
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
			Name = "IsHubSite",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsHubSite",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LockIssue",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LockIssue",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MaxItemsPerThrottledOperation",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(uint),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0u,
			OriginalName = "MaxItemsPerThrottledOperation_Client",
			RESTfulPropertyType = typeof(int),
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NeedsB2BUpgrade",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "NeedsB2BUpgrade",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Owner",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Owner",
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
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PrimaryUri",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PrimaryUri",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ReadOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ReadOnly",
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
			Name = "RequiredDesignerVersion",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RequiredDesignerVersion",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RootWeb",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPWeb),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RootWeb",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SandboxedCodeActivationCapability",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SandboxedCodeActivationCapabilities),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SandboxedCodeActivationCapabilities)0,
			OriginalName = "SandboxedCodeActivationCapability",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SecondaryContact",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SecondaryContact",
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
			ReadOnly = true,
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
			Name = "ShareByEmailEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShareByEmailEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShareByLinkEnabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShareByLinkEnabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShowPeoplePickerSuggestionsForGuestUsers",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShowPeoplePickerSuggestionsForGuestUsers",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShowUrlStructure",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShowURLStructure",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StatusBarLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "StatusBarLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StatusBarText",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "StatusBarText",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ThicketSupportDisabled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ThicketSupportDisabled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TrimAuditLog",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "TrimAuditLog",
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
			Name = "UpgradeInfo",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPSiteUpgradeInfo),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "UpgradeInfo",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UpgradeReminderDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "UpgradeReminderDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UpgradeScheduled",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "UpgradeScheduled",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UpgradeScheduledDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "UpgradeScheduledDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Upgrading",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Upgrading",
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
			Name = "Usage",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPUsageInfo_Client),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Usage_Client",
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
	}
}
