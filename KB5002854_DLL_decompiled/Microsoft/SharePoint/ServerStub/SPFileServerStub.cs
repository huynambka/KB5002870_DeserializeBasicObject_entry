using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFile), TargetTypeId = "{df28be1e-74b5-4b21-b73a-2bbac0a23d8a}")]
internal class SPFileServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[28]
	{
		"ActivityCapabilities", "CheckInComment", "CheckOutType", "ClientActivities", "ContentTag", "CustomizedPageStatus", "ListId", "ETag", "Exists", "IrmEnabled",
		"Length", "Level", "LinkingUri", "LinkingUrl", "MajorVersion", "MinorVersion", "Name", "PageRenderType", "ServerRelativePath", "ServerRelativeUrl",
		"SiteId", "TimeCreated", "TimeLastModified", "Title", "UIVersion", "UIVersionLabel", "UniqueId", "WebId"
	};

	private static string[] s_refProperties = new string[10] { "Author", "CheckedOutByUser", "EffectiveInformationRightsManagementSettings", "InformationRightsManagementSettings", "ListItemAllFields", "LockedByUser", "ModifiedBy", "Properties", "VersionEvents", "Versions" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[7] { "ActivityCapabilities", "ClientActivities", "ListId", "PageRenderType", "ServerRelativePath", "SiteId", "WebId" };

	private static Guid s_targetTypeId = new Guid("{df28be1e-74b5-4b21-b73a-2bbac0a23d8a}");

	protected override Type TargetType => typeof(SPFile);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.File";

	protected override string DeleteMethodName => "DeleteObject";

	protected override string ReadStreamMethodName => "OpenBinaryStream";

	protected override string WriteStreamMethodName => "SaveBinaryStream";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static IEnumerable<SPActivityResponse> AddActivities_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		IEnumerable<SPActivityRequest> enumerable = DataConverter.ToReadOnlyCollection<SPActivityRequest>(argument, proxyContext);
		return target.AddActivities(enumerable);
	}

	private static IEnumerable<SPActivityResponse> AddClientActivities_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		return target.AddClientActivities(stream);
	}

	private static SPLimitedWebPartManager GetLimitedWebPartManager_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		PersonalizationScope personalizationScope = DataConverter.ToEnum<PersonalizationScope>(argument, proxyContext);
		return target.GetLimitedWebPartManager(personalizationScope);
	}

	private static string GetPreAuthorizedAccessUrl_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return target.GetPreAuthorizedAccessUrl(num);
	}

	private static string GetImagePreviewUrl_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num2 = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetImagePreviewUrl(num, num2, text);
	}

	private static Uri GetImagePreviewUri_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num2 = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetImagePreviewUri(num, num2, text);
	}

	private static long StartUpload_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		return target.StartUpload(guid, stream);
	}

	private static SPFile StartUploadFile_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		return target.StartUploadFile(guid, stream);
	}

	private static long ContinueUpload_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		long num = DataConverter.ToInt64(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		return target.ContinueUpload(guid, num, stream);
	}

	private static SPFile FinishUpload_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		long num = DataConverter.ToInt64(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		return target.FinishUpload(guid, num, stream);
	}

	private static void CancelUpload_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		target.CancelUpload(guid);
	}

	private static UploadStatus GetUploadStatus_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetUploadStatus(guid);
	}

	private static Stream OpenBinaryStream_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.OpenBinaryStream();
	}

	private static Stream OpenBinaryStreamWithOptions_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPOpenBinaryOptions val = DataConverter.ToEnum<SPOpenBinaryOptions>(argument, proxyContext);
		return target.OpenBinaryStreamWithOptions(val);
	}

	private static void SaveBinaryStream_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		target.SaveBinary(stream);
	}

	private static void SaveBinary_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPFileSaveBinaryInformation val = DataConverter.GetObject<SPFileSaveBinaryInformation>(argument, proxyContext);
		target.SaveBinary(val);
	}

	private static void DeleteObject_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static Guid Recycle_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.Recycle();
	}

	private static Guid RecycleWithETag_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.Recycle(text);
	}

	private static Stream ExecuteCobaltRequest_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = DataConverter.ToStream(argument, proxyContext);
		return target.ExecuteCobaltRequest(stream);
	}

	private static void CheckOut_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.CheckOut();
	}

	private static void UndoCheckOut_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.UndoCheckOut();
	}

	private static void CheckIn_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPCheckinType val = DataConverter.ToEnum<SPCheckinType>(argument, proxyContext);
		target.CheckIn_Client(text, val);
	}

	private static void Publish_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.Publish(text);
	}

	private static void UnPublish_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.UnPublish(text);
	}

	private static void Approve_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.Approve(text);
	}

	private static void Deny_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.Deny(text);
	}

	private static string GetWOPIFrameUrl_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWOPIFrameAction val = DataConverter.ToEnum<SPWOPIFrameAction>(argument, proxyContext);
		return target.GetWOPIFrameUrl(val);
	}

	private static void UpdateVirusInfo_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPVirusCheckStatus val = DataConverter.ToEnum<SPVirusCheckStatus>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		target.UpdateVirusInfo(val, text, text2);
	}

	private static void Update_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void MoveTo_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPMoveOperations val = DataConverter.ToEnum<SPMoveOperations>(argument, proxyContext);
		target.MoveTo(text, val);
	}

	private static void MoveToUsingPath_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPMoveOperations val2 = DataConverter.ToEnum<SPMoveOperations>(argument, proxyContext);
		target.MoveTo(val, val2);
	}

	private static void CopyTo_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		target.CopyTo(text, flag);
	}

	private static void CopyToUsingPath_MethodProxy(SPFile target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		target.CopyTo(val, flag);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFile val = (SPFile)((target is SPFile) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "AddActivities":
			isVoid = false;
			CheckBlockedMethod("AddActivities", proxyContext);
			return AddActivities_MethodProxy(val, xmlargs, proxyContext);
		case "AddClientActivities":
			isVoid = false;
			CheckBlockedMethod("AddClientActivities", proxyContext);
			return AddClientActivities_MethodProxy(val, xmlargs, proxyContext);
		case "GetLimitedWebPartManager":
			isVoid = false;
			CheckBlockedMethod("GetLimitedWebPartManager", proxyContext);
			return GetLimitedWebPartManager_MethodProxy(val, xmlargs, proxyContext);
		case "GetPreAuthorizedAccessUrl":
			isVoid = false;
			CheckBlockedMethod("GetPreAuthorizedAccessUrl", proxyContext);
			return GetPreAuthorizedAccessUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetImagePreviewUrl":
			isVoid = false;
			CheckBlockedMethod("GetImagePreviewUrl", proxyContext);
			return GetImagePreviewUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetImagePreviewUri":
			isVoid = false;
			CheckBlockedMethod("GetImagePreviewUri", proxyContext);
			return GetImagePreviewUri_MethodProxy(val, xmlargs, proxyContext);
		case "StartUpload":
			isVoid = false;
			CheckBlockedMethod("StartUpload", proxyContext);
			return StartUpload_MethodProxy(val, xmlargs, proxyContext);
		case "StartUploadFile":
			isVoid = false;
			CheckBlockedMethod("StartUploadFile", proxyContext);
			return StartUploadFile_MethodProxy(val, xmlargs, proxyContext);
		case "ContinueUpload":
			isVoid = false;
			CheckBlockedMethod("ContinueUpload", proxyContext);
			return ContinueUpload_MethodProxy(val, xmlargs, proxyContext);
		case "FinishUpload":
			isVoid = false;
			CheckBlockedMethod("FinishUpload", proxyContext);
			return FinishUpload_MethodProxy(val, xmlargs, proxyContext);
		case "CancelUpload":
			isVoid = true;
			CheckBlockedMethod("CancelUpload", proxyContext);
			CancelUpload_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetUploadStatus":
			isVoid = false;
			CheckBlockedMethod("GetUploadStatus", proxyContext);
			return GetUploadStatus_MethodProxy(val, xmlargs, proxyContext);
		case "OpenBinaryStream":
			isVoid = false;
			CheckBlockedMethod("OpenBinaryStream", proxyContext);
			return OpenBinaryStream_MethodProxy(val, xmlargs, proxyContext);
		case "OpenBinaryStreamWithOptions":
			isVoid = false;
			CheckBlockedMethod("OpenBinaryStreamWithOptions", proxyContext);
			return OpenBinaryStreamWithOptions_MethodProxy(val, xmlargs, proxyContext);
		case "SaveBinaryStream":
			isVoid = true;
			CheckBlockedMethod("SaveBinaryStream", proxyContext);
			SaveBinaryStream_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "SaveBinary":
			isVoid = true;
			CheckBlockedMethod("SaveBinary", proxyContext);
			SaveBinary_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Recycle":
			isVoid = false;
			CheckBlockedMethod("Recycle", proxyContext);
			return Recycle_MethodProxy(val, xmlargs, proxyContext);
		case "RecycleWithETag":
			isVoid = false;
			CheckBlockedMethod("RecycleWithETag", proxyContext);
			return RecycleWithETag_MethodProxy(val, xmlargs, proxyContext);
		case "ExecuteCobaltRequest":
			isVoid = false;
			CheckBlockedMethod("ExecuteCobaltRequest", proxyContext);
			return ExecuteCobaltRequest_MethodProxy(val, xmlargs, proxyContext);
		case "CheckOut":
			isVoid = true;
			CheckBlockedMethod("CheckOut", proxyContext);
			CheckOut_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "UndoCheckOut":
			isVoid = true;
			CheckBlockedMethod("UndoCheckOut", proxyContext);
			UndoCheckOut_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CheckIn":
			isVoid = true;
			CheckBlockedMethod("CheckIn", proxyContext);
			CheckIn_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Publish":
			isVoid = true;
			CheckBlockedMethod("Publish", proxyContext);
			Publish_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "UnPublish":
			isVoid = true;
			CheckBlockedMethod("UnPublish", proxyContext);
			UnPublish_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Approve":
			isVoid = true;
			CheckBlockedMethod("Approve", proxyContext);
			Approve_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Deny":
			isVoid = true;
			CheckBlockedMethod("Deny", proxyContext);
			Deny_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetWOPIFrameUrl":
			isVoid = false;
			CheckBlockedMethod("GetWOPIFrameUrl", proxyContext);
			return GetWOPIFrameUrl_MethodProxy(val, xmlargs, proxyContext);
		case "UpdateVirusInfo":
			isVoid = true;
			CheckBlockedMethod("UpdateVirusInfo", proxyContext);
			UpdateVirusInfo_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "MoveTo":
			isVoid = true;
			CheckBlockedMethod("MoveTo", proxyContext);
			MoveTo_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "MoveToUsingPath":
			isVoid = true;
			CheckBlockedMethod("MoveToUsingPath", proxyContext);
			MoveToUsingPath_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CopyTo":
			isVoid = true;
			CheckBlockedMethod("CopyTo", proxyContext);
			CopyTo_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CopyToUsingPath":
			isVoid = true;
			CheckBlockedMethod("CopyToUsingPath", proxyContext);
			CopyToUsingPath_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFile val = (SPFile)((target is SPFile) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ActivityCapabilities":
			CheckBlockedGetProperty("ActivityCapabilities", proxyContext);
			return val.ActivityCapabilities;
		case "Author":
			CheckBlockedGetProperty("Author", proxyContext);
			return val.Author;
		case "CheckedOutByUser":
			CheckBlockedGetProperty("CheckedOutByUser", proxyContext);
			return val.CheckedOutByUser;
		case "CheckInComment":
			CheckBlockedGetProperty("CheckInComment", proxyContext);
			return val.CheckInComment;
		case "CheckOutType":
			CheckBlockedGetProperty("CheckOutType", proxyContext);
			return val.CheckOutType;
		case "ClientActivities":
			CheckBlockedGetProperty("ClientActivities", proxyContext);
			return val.ClientActivities;
		case "ContentTag":
			CheckBlockedGetProperty("ContentTag", proxyContext);
			return val.ContentTag;
		case "CustomizedPageStatus":
			CheckBlockedGetProperty("CustomizedPageStatus", proxyContext);
			return val.CustomizedPageStatus;
		case "ListId":
			CheckBlockedGetProperty("ListId", proxyContext);
			return val.DocumentLibraryId;
		case "EffectiveInformationRightsManagementSettings":
			CheckBlockedGetProperty("EffectiveInformationRightsManagementSettings", proxyContext);
			return val.EffectiveInformationRightsManagementSettings;
		case "ETag":
			CheckBlockedGetProperty("ETag", proxyContext);
			return val.ETag;
		case "Exists":
			CheckBlockedGetProperty("Exists", proxyContext);
			return val.Exists;
		case "InformationRightsManagementSettings":
			CheckBlockedGetProperty("InformationRightsManagementSettings", proxyContext);
			return val.InformationRightsManagementSettings;
		case "IrmEnabled":
			CheckBlockedGetProperty("IrmEnabled", proxyContext);
			return val.IrmEnabled;
		case "Length":
			CheckBlockedGetProperty("Length", proxyContext);
			return val.Length;
		case "Level":
			CheckBlockedGetProperty("Level", proxyContext);
			return val.Level;
		case "LinkingUri":
			CheckBlockedGetProperty("LinkingUri", proxyContext);
			return val.LinkingUri;
		case "LinkingUrl":
			CheckBlockedGetProperty("LinkingUrl", proxyContext);
			return val.LinkingUrl;
		case "ListItemAllFields":
			CheckBlockedGetProperty("ListItemAllFields", proxyContext);
			return val.ListItemAllFields;
		case "LockedByUser":
			CheckBlockedGetProperty("LockedByUser", proxyContext);
			return val.LockedByUser;
		case "MajorVersion":
			CheckBlockedGetProperty("MajorVersion", proxyContext);
			return val.MajorVersion;
		case "MinorVersion":
			CheckBlockedGetProperty("MinorVersion", proxyContext);
			return val.MinorVersion;
		case "ModifiedBy":
			CheckBlockedGetProperty("ModifiedBy", proxyContext);
			return val.ModifiedBy;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return val.Name;
		case "PageRenderType":
			CheckBlockedGetProperty("PageRenderType", proxyContext);
			return val.PageRenderType;
		case "Properties":
			CheckBlockedGetProperty("Properties", proxyContext);
			return val.Properties_Client;
		case "ServerRelativePath":
			CheckBlockedGetProperty("ServerRelativePath", proxyContext);
			return val.ServerRelativePath;
		case "ServerRelativeUrl":
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			return val.ServerRelativeUrl;
		case "SiteId":
			CheckBlockedGetProperty("SiteId", proxyContext);
			return val.SiteId;
		case "TimeCreated":
			CheckBlockedGetProperty("TimeCreated", proxyContext);
			return val.TimeCreated;
		case "TimeLastModified":
			CheckBlockedGetProperty("TimeLastModified", proxyContext);
			return val.TimeLastModified;
		case "Title":
			CheckBlockedGetProperty("Title", proxyContext);
			return val.Title;
		case "UIVersion":
			CheckBlockedGetProperty("UIVersion", proxyContext);
			return val.UIVersion;
		case "UIVersionLabel":
			CheckBlockedGetProperty("UIVersionLabel", proxyContext);
			return val.UIVersionLabel;
		case "UniqueId":
			CheckBlockedGetProperty("UniqueId", proxyContext);
			return val.UniqueId;
		case "VersionEvents":
			CheckBlockedGetProperty("VersionEvents", proxyContext);
			return val.VersionEvents;
		case "Versions":
			CheckBlockedGetProperty("Versions", proxyContext);
			return val.Versions;
		case "WebId":
			CheckBlockedGetProperty("WebId", proxyContext);
			return val.WebId;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFile val = (SPFile)((target is SPFile) ? target : null);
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
		case "IrmEnabled":
			CheckBlockedSetProperty("IrmEnabled", proxyContext);
			val.IrmEnabled = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "UniqueId":
			CheckBlockedSetProperty("UniqueId", proxyContext);
			val.UniqueId = DataConverter.ToGuid(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	private static int GetContentVerFromTag_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPFile.GetContentVerFromTag(text);
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetContentVerFromTag")
		{
			isVoid = false;
			CheckBlockedMethod("GetContentVerFromTag", proxyContext);
			return GetContentVerFromTag_MethodProxy(xmlargs, proxyContext);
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
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_0785: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a34: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPFile val = (SPFile)((target is SPFile) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ActivityCapabilities":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActivityCapabilities", proxyContext);
			flag = true;
			DataConverter.WriteAsJson<SPActivityCapabilities>(writer, val.ActivityCapabilities, proxyContext);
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
		case "CheckedOutByUser":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CheckedOutByUser", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.CheckedOutByUser, field.ObjectQuery, proxyContext);
			break;
		case "CheckInComment":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CheckInComment", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.CheckInComment, proxyContext);
			break;
		case "CheckOutType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CheckOutType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPCheckOutType>(writer, val.CheckOutType, proxyContext);
			break;
		case "ClientActivities":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ClientActivities", proxyContext);
			flag = true;
			DataConverter.WriteStream(writer, val.ClientActivities, proxyContext);
			break;
		case "ContentTag":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ContentTag", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ContentTag, proxyContext);
			break;
		case "CustomizedPageStatus":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomizedPageStatus", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPCustomizedPageStatus>(writer, val.CustomizedPageStatus, proxyContext);
			break;
		case "ListId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.DocumentLibraryId, proxyContext);
			break;
		case "EffectiveInformationRightsManagementSettings":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EffectiveInformationRightsManagementSettings", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.EffectiveInformationRightsManagementSettings, field.ObjectQuery, proxyContext);
			break;
		case "ETag":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ETag", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ETag, proxyContext);
			break;
		case "Exists":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Exists", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Exists, proxyContext);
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
		case "Length":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Length", proxyContext);
			flag = true;
			DataConverter.WriteInt64(writer, val.Length, proxyContext);
			break;
		case "Level":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Level", proxyContext);
			flag = true;
			DataConverter.WriteEnum<SPFileLevel>(writer, val.Level, proxyContext);
			break;
		case "LinkingUri":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LinkingUri", proxyContext);
			flag = true;
			DataConverter.WriteAsJson(writer, val.LinkingUri, proxyContext);
			break;
		case "LinkingUrl":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LinkingUrl", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.LinkingUrl, proxyContext);
			break;
		case "ListItemAllFields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListItemAllFields", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ListItemAllFields, field.ObjectQuery, proxyContext);
			break;
		case "LockedByUser":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LockedByUser", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.LockedByUser, field.ObjectQuery, proxyContext);
			break;
		case "MajorVersion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MajorVersion", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.MajorVersion, proxyContext);
			break;
		case "MinorVersion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("MinorVersion", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.MinorVersion, proxyContext);
			break;
		case "ModifiedBy":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ModifiedBy", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.ModifiedBy, field.ObjectQuery, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.Name, proxyContext);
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
		case "Properties":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Properties", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Properties_Client, field.ObjectQuery, proxyContext);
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
		case "SiteId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SiteId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.SiteId, proxyContext);
			break;
		case "TimeCreated":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TimeCreated", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.TimeCreated, proxyContext);
			break;
		case "TimeLastModified":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TimeLastModified", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, val.TimeLastModified, proxyContext);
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
		case "UIVersion":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UIVersion", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, val.UIVersion, proxyContext);
			break;
		case "UIVersionLabel":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UIVersionLabel", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.UIVersionLabel, proxyContext);
			break;
		case "UniqueId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UniqueId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.UniqueId, proxyContext);
			break;
		case "VersionEvents":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("VersionEvents", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.VersionEvents, field.ObjectQuery, proxyContext);
			break;
		case "Versions":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Versions", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.Versions, field.ObjectQuery, proxyContext);
			break;
		case "WebId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WebId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, val.WebId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		SPFile val = (SPFile)((target is SPFile) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CheckInComment", proxyContext);
			writer.WriteName("CheckInComment");
			proxyContext.BeginPerformanceMarker("CheckInComment");
			DataConverter.WriteString(writer, val.CheckInComment, proxyContext);
			proxyContext.EndPerformanceMarker("CheckInComment");
			CheckBlockedGetProperty("CheckOutType", proxyContext);
			writer.WriteName("CheckOutType");
			proxyContext.BeginPerformanceMarker("CheckOutType");
			DataConverter.WriteEnum<SPCheckOutType>(writer, val.CheckOutType, proxyContext);
			proxyContext.EndPerformanceMarker("CheckOutType");
			CheckBlockedGetProperty("ContentTag", proxyContext);
			writer.WriteName("ContentTag");
			proxyContext.BeginPerformanceMarker("ContentTag");
			DataConverter.WriteString(writer, val.ContentTag, proxyContext);
			proxyContext.EndPerformanceMarker("ContentTag");
			CheckBlockedGetProperty("CustomizedPageStatus", proxyContext);
			writer.WriteName("CustomizedPageStatus");
			proxyContext.BeginPerformanceMarker("CustomizedPageStatus");
			DataConverter.WriteEnum<SPCustomizedPageStatus>(writer, val.CustomizedPageStatus, proxyContext);
			proxyContext.EndPerformanceMarker("CustomizedPageStatus");
			CheckBlockedGetProperty("ETag", proxyContext);
			writer.WriteName("ETag");
			proxyContext.BeginPerformanceMarker("ETag");
			DataConverter.WriteString(writer, val.ETag, proxyContext);
			proxyContext.EndPerformanceMarker("ETag");
			CheckBlockedGetProperty("Exists", proxyContext);
			writer.WriteName("Exists");
			proxyContext.BeginPerformanceMarker("Exists");
			DataConverter.WriteBoolean(writer, val.Exists, proxyContext);
			proxyContext.EndPerformanceMarker("Exists");
			CheckBlockedGetProperty("IrmEnabled", proxyContext);
			writer.WriteName("IrmEnabled");
			proxyContext.BeginPerformanceMarker("IrmEnabled");
			DataConverter.WriteBoolean(writer, val.IrmEnabled, proxyContext);
			proxyContext.EndPerformanceMarker("IrmEnabled");
			CheckBlockedGetProperty("Length", proxyContext);
			writer.WriteName("Length");
			proxyContext.BeginPerformanceMarker("Length");
			DataConverter.WriteInt64(writer, val.Length, proxyContext);
			proxyContext.EndPerformanceMarker("Length");
			CheckBlockedGetProperty("Level", proxyContext);
			writer.WriteName("Level");
			proxyContext.BeginPerformanceMarker("Level");
			DataConverter.WriteEnum<SPFileLevel>(writer, val.Level, proxyContext);
			proxyContext.EndPerformanceMarker("Level");
			CheckBlockedGetProperty("LinkingUri", proxyContext);
			writer.WriteName("LinkingUri");
			proxyContext.BeginPerformanceMarker("LinkingUri");
			DataConverter.WriteAsJson(writer, val.LinkingUri, proxyContext);
			proxyContext.EndPerformanceMarker("LinkingUri");
			CheckBlockedGetProperty("LinkingUrl", proxyContext);
			writer.WriteName("LinkingUrl");
			proxyContext.BeginPerformanceMarker("LinkingUrl");
			DataConverter.WriteString(writer, val.LinkingUrl, proxyContext);
			proxyContext.EndPerformanceMarker("LinkingUrl");
			CheckBlockedGetProperty("MajorVersion", proxyContext);
			writer.WriteName("MajorVersion");
			proxyContext.BeginPerformanceMarker("MajorVersion");
			DataConverter.WriteInt32(writer, val.MajorVersion, proxyContext);
			proxyContext.EndPerformanceMarker("MajorVersion");
			CheckBlockedGetProperty("MinorVersion", proxyContext);
			writer.WriteName("MinorVersion");
			proxyContext.BeginPerformanceMarker("MinorVersion");
			DataConverter.WriteInt32(writer, val.MinorVersion, proxyContext);
			proxyContext.EndPerformanceMarker("MinorVersion");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, val.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("ServerRelativeUrl", proxyContext);
			writer.WriteName("ServerRelativeUrl");
			proxyContext.BeginPerformanceMarker("ServerRelativeUrl");
			DataConverter.WriteString(writer, val.ServerRelativeUrl, proxyContext);
			proxyContext.EndPerformanceMarker("ServerRelativeUrl");
			CheckBlockedGetProperty("TimeCreated", proxyContext);
			writer.WriteName("TimeCreated");
			proxyContext.BeginPerformanceMarker("TimeCreated");
			DataConverter.WriteDateTime(writer, val.TimeCreated, proxyContext);
			proxyContext.EndPerformanceMarker("TimeCreated");
			CheckBlockedGetProperty("TimeLastModified", proxyContext);
			writer.WriteName("TimeLastModified");
			proxyContext.BeginPerformanceMarker("TimeLastModified");
			DataConverter.WriteDateTime(writer, val.TimeLastModified, proxyContext);
			proxyContext.EndPerformanceMarker("TimeLastModified");
			CheckBlockedGetProperty("Title", proxyContext);
			writer.WriteName("Title");
			proxyContext.BeginPerformanceMarker("Title");
			DataConverter.WriteString(writer, val.Title, proxyContext);
			proxyContext.EndPerformanceMarker("Title");
			CheckBlockedGetProperty("UIVersion", proxyContext);
			writer.WriteName("UIVersion");
			proxyContext.BeginPerformanceMarker("UIVersion");
			DataConverter.WriteInt32(writer, val.UIVersion, proxyContext);
			proxyContext.EndPerformanceMarker("UIVersion");
			CheckBlockedGetProperty("UIVersionLabel", proxyContext);
			writer.WriteName("UIVersionLabel");
			proxyContext.BeginPerformanceMarker("UIVersionLabel");
			DataConverter.WriteString(writer, val.UIVersionLabel, proxyContext);
			proxyContext.EndPerformanceMarker("UIVersionLabel");
			CheckBlockedGetProperty("UniqueId", proxyContext);
			writer.WriteName("UniqueId");
			proxyContext.BeginPerformanceMarker("UniqueId");
			DataConverter.WriteGuid(writer, val.UniqueId, proxyContext);
			proxyContext.EndPerformanceMarker("UniqueId");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		SPFile val = (SPFile)((target is SPFile) ? target : null);
		if (val == null)
		{
			return null;
		}
		return "740c6a0b-85e2-48a0-a494-e0f1759d4aa7:" + val.CanonicalId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		SPFile val = (SPFile)((target is SPFile) ? target : null);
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

	private static IEnumerable<SPActivityResponse> AddActivities_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		IEnumerable<SPActivityRequest> enumerable = argument.ConvertTo<IEnumerable<SPActivityRequest>>();
		return target.AddActivities(enumerable);
	}

	private static IEnumerable<SPActivityResponse> AddClientActivities_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = argument.ConvertTo<Stream>();
		return target.AddClientActivities(stream);
	}

	private static SPLimitedWebPartManager GetLimitedWebPartManager_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		PersonalizationScope personalizationScope = argument.ConvertTo<PersonalizationScope>();
		return target.GetLimitedWebPartManager(personalizationScope);
	}

	private static string GetPreAuthorizedAccessUrl_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		return target.GetPreAuthorizedAccessUrl(num);
	}

	private static string GetImagePreviewUrl_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num2 = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text = argument.ConvertTo<string>();
		return target.GetImagePreviewUrl(num, num2, text);
	}

	private static Uri GetImagePreviewUri_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num2 = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text = argument.ConvertTo<string>();
		return target.GetImagePreviewUri(num, num2, text);
	}

	private static long StartUpload_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Stream stream = argument.ConvertTo<Stream>();
		return target.StartUpload(guid, stream);
	}

	private static SPFile StartUploadFile_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Stream stream = argument.ConvertTo<Stream>();
		return target.StartUploadFile(guid, stream);
	}

	private static long ContinueUpload_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		long num = argument.ConvertTo<long>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		Stream stream = argument.ConvertTo<Stream>();
		return target.ContinueUpload(guid, num, stream);
	}

	private static SPFile FinishUpload_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		long num = argument.ConvertTo<long>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		Stream stream = argument.ConvertTo<Stream>();
		return target.FinishUpload(guid, num, stream);
	}

	private static void CancelUpload_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		target.CancelUpload(guid);
	}

	private static UploadStatus GetUploadStatus_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.GetUploadStatus(guid);
	}

	private static Stream OpenBinaryStream_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.OpenBinaryStream();
	}

	private static Stream OpenBinaryStreamWithOptions_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPOpenBinaryOptions val = argument.ConvertTo<SPOpenBinaryOptions>();
		return target.OpenBinaryStreamWithOptions(val);
	}

	private static void SaveBinaryStream_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = argument.ConvertTo<Stream>();
		target.SaveBinary(stream);
	}

	private static void SaveBinary_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPFileSaveBinaryInformation val = argument.ConvertTo<SPFileSaveBinaryInformation>();
		target.SaveBinary(val);
	}

	private static void DeleteObject_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Delete();
	}

	private static Guid Recycle_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.Recycle();
	}

	private static Guid RecycleWithETag_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.Recycle(text);
	}

	private static Stream ExecuteCobaltRequest_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Stream stream = argument.ConvertTo<Stream>();
		return target.ExecuteCobaltRequest(stream);
	}

	private static void CheckOut_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.CheckOut();
	}

	private static void UndoCheckOut_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.UndoCheckOut();
	}

	private static void CheckIn_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPCheckinType val = argument.ConvertTo<SPCheckinType>();
		target.CheckIn_Client(text, val);
	}

	private static void Publish_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.Publish(text);
	}

	private static void UnPublish_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.UnPublish(text);
	}

	private static void Approve_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.Approve(text);
	}

	private static void Deny_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.Deny(text);
	}

	private static string GetWOPIFrameUrl_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWOPIFrameAction val = argument.ConvertTo<SPWOPIFrameAction>();
		return target.GetWOPIFrameUrl(val);
	}

	private static void UpdateVirusInfo_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPVirusCheckStatus val = argument.ConvertTo<SPVirusCheckStatus>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		target.UpdateVirusInfo(val, text, text2);
	}

	private static void Update_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void MoveTo_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPMoveOperations val = argument.ConvertTo<SPMoveOperations>();
		target.MoveTo(text, val);
	}

	private static void MoveToUsingPath_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPMoveOperations val2 = argument.ConvertTo<SPMoveOperations>();
		target.MoveTo(val, val2);
	}

	private static void CopyTo_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		target.CopyTo(text, flag);
	}

	private static void CopyToUsingPath_MethodProxy(SPFile target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		target.CopyTo(val, flag);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFile val = (SPFile)((target is SPFile) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "AddActivities":
			isVoid = false;
			CheckBlockedMethod("AddActivities", proxyContext);
			return AddActivities_MethodProxy(val, xmlargs, proxyContext);
		case "AddClientActivities":
			isVoid = false;
			CheckBlockedMethod("AddClientActivities", proxyContext);
			return AddClientActivities_MethodProxy(val, xmlargs, proxyContext);
		case "GetLimitedWebPartManager":
			isVoid = false;
			CheckBlockedMethod("GetLimitedWebPartManager", proxyContext);
			return GetLimitedWebPartManager_MethodProxy(val, xmlargs, proxyContext);
		case "GetPreAuthorizedAccessUrl":
			isVoid = false;
			CheckBlockedMethod("GetPreAuthorizedAccessUrl", proxyContext);
			return GetPreAuthorizedAccessUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetImagePreviewUrl":
			isVoid = false;
			CheckBlockedMethod("GetImagePreviewUrl", proxyContext);
			return GetImagePreviewUrl_MethodProxy(val, xmlargs, proxyContext);
		case "GetImagePreviewUri":
			isVoid = false;
			CheckBlockedMethod("GetImagePreviewUri", proxyContext);
			return GetImagePreviewUri_MethodProxy(val, xmlargs, proxyContext);
		case "StartUpload":
			isVoid = false;
			CheckBlockedMethod("StartUpload", proxyContext);
			return StartUpload_MethodProxy(val, xmlargs, proxyContext);
		case "StartUploadFile":
			isVoid = false;
			CheckBlockedMethod("StartUploadFile", proxyContext);
			return StartUploadFile_MethodProxy(val, xmlargs, proxyContext);
		case "ContinueUpload":
			isVoid = false;
			CheckBlockedMethod("ContinueUpload", proxyContext);
			return ContinueUpload_MethodProxy(val, xmlargs, proxyContext);
		case "FinishUpload":
			isVoid = false;
			CheckBlockedMethod("FinishUpload", proxyContext);
			return FinishUpload_MethodProxy(val, xmlargs, proxyContext);
		case "CancelUpload":
			isVoid = true;
			CheckBlockedMethod("CancelUpload", proxyContext);
			CancelUpload_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetUploadStatus":
			isVoid = false;
			CheckBlockedMethod("GetUploadStatus", proxyContext);
			return GetUploadStatus_MethodProxy(val, xmlargs, proxyContext);
		case "OpenBinaryStream":
			isVoid = false;
			CheckBlockedMethod("OpenBinaryStream", proxyContext);
			return OpenBinaryStream_MethodProxy(val, xmlargs, proxyContext);
		case "OpenBinaryStreamWithOptions":
			isVoid = false;
			CheckBlockedMethod("OpenBinaryStreamWithOptions", proxyContext);
			return OpenBinaryStreamWithOptions_MethodProxy(val, xmlargs, proxyContext);
		case "SaveBinaryStream":
			isVoid = true;
			CheckBlockedMethod("SaveBinaryStream", proxyContext);
			SaveBinaryStream_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "SaveBinary":
			isVoid = true;
			CheckBlockedMethod("SaveBinary", proxyContext);
			SaveBinary_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Recycle":
			isVoid = false;
			CheckBlockedMethod("Recycle", proxyContext);
			return Recycle_MethodProxy(val, xmlargs, proxyContext);
		case "RecycleWithETag":
			isVoid = false;
			CheckBlockedMethod("RecycleWithETag", proxyContext);
			return RecycleWithETag_MethodProxy(val, xmlargs, proxyContext);
		case "ExecuteCobaltRequest":
			isVoid = false;
			CheckBlockedMethod("ExecuteCobaltRequest", proxyContext);
			return ExecuteCobaltRequest_MethodProxy(val, xmlargs, proxyContext);
		case "CheckOut":
			isVoid = true;
			CheckBlockedMethod("CheckOut", proxyContext);
			CheckOut_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "UndoCheckOut":
			isVoid = true;
			CheckBlockedMethod("UndoCheckOut", proxyContext);
			UndoCheckOut_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CheckIn":
			isVoid = true;
			CheckBlockedMethod("CheckIn", proxyContext);
			CheckIn_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Publish":
			isVoid = true;
			CheckBlockedMethod("Publish", proxyContext);
			Publish_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "UnPublish":
			isVoid = true;
			CheckBlockedMethod("UnPublish", proxyContext);
			UnPublish_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Approve":
			isVoid = true;
			CheckBlockedMethod("Approve", proxyContext);
			Approve_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Deny":
			isVoid = true;
			CheckBlockedMethod("Deny", proxyContext);
			Deny_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetWOPIFrameUrl":
			isVoid = false;
			CheckBlockedMethod("GetWOPIFrameUrl", proxyContext);
			return GetWOPIFrameUrl_MethodProxy(val, xmlargs, proxyContext);
		case "UpdateVirusInfo":
			isVoid = true;
			CheckBlockedMethod("UpdateVirusInfo", proxyContext);
			UpdateVirusInfo_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "MoveTo":
			isVoid = true;
			CheckBlockedMethod("MoveTo", proxyContext);
			MoveTo_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "MoveToUsingPath":
			isVoid = true;
			CheckBlockedMethod("MoveToUsingPath", proxyContext);
			MoveToUsingPath_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CopyTo":
			isVoid = true;
			CheckBlockedMethod("CopyTo", proxyContext);
			CopyTo_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CopyToUsingPath":
			isVoid = true;
			CheckBlockedMethod("CopyToUsingPath", proxyContext);
			CopyToUsingPath_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static int GetContentVerFromTag_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return SPFile.GetContentVerFromTag(text);
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetContentVerFromTag")
		{
			isVoid = false;
			CheckBlockedMethod("GetContentVerFromTag", proxyContext);
			return GetContentVerFromTag_MethodProxy(xmlargs, proxyContext);
		}
		throw new ArgumentOutOfRangeException(methodName);
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPFile val = (SPFile)((target is SPFile) ? target : null);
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
		case "IrmEnabled":
			CheckBlockedSetProperty("IrmEnabled", proxyContext);
			val.IrmEnabled = node.ConvertTo<bool>();
			break;
		case "UniqueId":
			CheckBlockedSetProperty("UniqueId", proxyContext);
			val.UniqueId = node.ConvertTo<Guid>();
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
			Name = "AddActivities",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "AddActivities",
			WildcardPath = false,
			ReturnType = typeof(IEnumerable<SPActivityResponse>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "activities",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(IEnumerable<SPActivityRequest>),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddClientActivities",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "AddClientActivities",
			WildcardPath = false,
			ReturnType = typeof(IEnumerable<SPActivityResponse>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "activitiesStream",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Stream),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "Approve",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Approve",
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
			Name = "comment",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CancelUpload",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CancelUpload",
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
			Name = "uploadId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CheckIn",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CheckIn_Client",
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
			Name = "comment",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "checkInType",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPCheckinType),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "CheckOut",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CheckOut",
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
			Name = "ContinueUpload",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ContinueUpload",
			WildcardPath = false,
			ReturnType = typeof(long),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.LongOperation,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "uploadId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fileOffset",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(long),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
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
			Name = "CopyTo",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CopyTo",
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
			Name = "strNewUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "bOverWrite",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CopyToUsingPath",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CopyTo",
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
			Name = "newPath",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "bOverWrite",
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
			Name = "Deny",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Deny",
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
			Name = "comment",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ExecuteCobaltRequest",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ExecuteCobaltRequest",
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
			Name = "FinishUpload",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "FinishUpload",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.LongOperation,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "uploadId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fileOffset",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(long),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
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
			Name = "GetContentVerFromTag",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetContentVerFromTag",
			WildcardPath = false,
			ReturnType = typeof(int),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "contentTag",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetImagePreviewUri",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetImagePreviewUri",
			WildcardPath = false,
			ReturnType = typeof(Uri),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "width",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "height",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "clientType",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetImagePreviewUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetImagePreviewUrl",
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
			Name = "width",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "height",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "clientType",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetLimitedWebPartManager",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetLimitedWebPartManager",
			WildcardPath = false,
			ReturnType = typeof(SPLimitedWebPartManager),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "scope",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(PersonalizationScope),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetPreAuthorizedAccessUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetPreAuthorizedAccessUrl",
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
			Name = "expirationHours",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetUploadStatus",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetUploadStatus",
			WildcardPath = false,
			ReturnType = typeof(UploadStatus),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "uploadId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetWOPIFrameUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetWOPIFrameUrl",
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
			Name = "action",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPWOPIFrameAction),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "MoveTo",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "MoveTo",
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
			Name = "newUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "flags",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPMoveOperations),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "MoveToUsingPath",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "MoveTo",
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
			Name = "newPath",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "moveOperations",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPMoveOperations),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "OpenBinaryStream",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight | ClientLibraryTargets.RESTful),
			OriginalName = "OpenBinaryStream",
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
			Name = "OpenBinaryStreamWithOptions",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "OpenBinaryStreamWithOptions",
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
			Name = "openOptions",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPOpenBinaryOptions),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "Publish",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Publish",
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
			Name = "comment",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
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
			Name = "RecycleWithETag",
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
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "etagMatch",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SaveBinary",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "SaveBinary",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.LongOperation,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "parameters",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPFileSaveBinaryInformation),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SaveBinaryStream",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "SaveBinary",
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
			Name = "file",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Stream),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "StartUpload",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "StartUpload",
			WildcardPath = false,
			ReturnType = typeof(long),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.LongOperation,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "uploadId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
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
			Name = "StartUploadFile",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "StartUploadFile",
			WildcardPath = false,
			ReturnType = typeof(SPFile),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.LongOperation,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "uploadId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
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
		yield return new MethodInformation
		{
			Name = "UndoCheckOut",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UndoCheckOut",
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
			Name = "UnPublish",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UnPublish",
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
			Name = "comment",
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
		item = new MethodInformation
		{
			Name = "UpdateVirusInfo",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "UpdateVirusInfo",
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
			Name = "virusStatus",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPVirusCheckStatus),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "virusMessage",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "etagToCheck",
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
			Name = "ActivityCapabilities",
			IsStatic = false,
			PropertyODataType = ODataType.ComplexType,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(SPActivityCapabilities),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ActivityCapabilities",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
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
			Name = "CheckedOutByUser",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CheckedOutByUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CheckInComment",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CheckInComment",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CheckOutType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPCheckOutType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPCheckOutType)0,
			OriginalName = "CheckOutType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ClientActivities",
			IsStatic = false,
			PropertyODataType = ODataType.Invalid,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Stream),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ClientActivities",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ContentTag",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContentTag",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CustomizedPageStatus",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPCustomizedPageStatus),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPCustomizedPageStatus)0,
			OriginalName = "CustomizedPageStatus",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "DocumentLibraryId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EffectiveInformationRightsManagementSettings",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPEffectiveInformationRightsManagementSettings),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EffectiveInformationRightsManagementSettings",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ETag",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ETag",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Exists",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Exists",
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
			PropertyType = typeof(SPInformationRightsManagementFileSettings),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "InformationRightsManagementSettings",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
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
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Length",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(long),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0L,
			OriginalName = "Length",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Level",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFileLevel),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(SPFileLevel)0,
			OriginalName = "Level",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LinkingUri",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Uri),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LinkingUri",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LinkingUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LinkingUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListItemAllFields",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPListItem),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ListItemAllFields",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LockedByUser",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LockedByUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MajorVersion",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "MajorVersion",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "MinorVersion",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "MinorVersion",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ModifiedBy",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ModifiedBy",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Name",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Name",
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
			Name = "Properties",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPPropertyValues),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Properties_Client",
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
			Name = "SiteId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "SiteId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TimeCreated",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "TimeCreated",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TimeLastModified",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "TimeLastModified",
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
			ReadOnly = true,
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
			Name = "UIVersion",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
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
			Name = "UIVersionLabel",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "UIVersionLabel",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UniqueId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "UniqueId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "VersionEvents",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFileVersionEventCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "VersionEvents",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Versions",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPFileVersionCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Versions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WebId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "WebId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
