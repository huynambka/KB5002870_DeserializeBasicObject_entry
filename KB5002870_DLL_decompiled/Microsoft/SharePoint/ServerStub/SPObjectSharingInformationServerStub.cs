using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPObjectSharingInformation), TargetTypeId = "{e7dae9f6-8ca5-4286-92c8-61941d774c44}")]
internal class SPObjectSharingInformationServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[15]
	{
		"AnonymousEditLink", "AnonymousViewLink", "CanBeShared", "CanBeUnshared", "CanManagePermissions", "HasPendingAccessRequests", "HasPermissionLevels", "IsFolder", "IsSharedWithCurrentUser", "IsSharedWithGuest",
		"IsSharedWithMany", "IsSharedWithSecurityGroup", "PendingAccessRequestsLink", "SharingLinks", "TotalFileCount"
	};

	private static string[] s_refProperties = new string[1] { "SharedWithUsersCollection" };

	private static Guid s_targetTypeId = new Guid("{e7dae9f6-8ca5-4286-92c8-61941d774c44}");

	protected override Type TargetType => typeof(SPObjectSharingInformation);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.ObjectSharingInformation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static List<SPObjectSharingInformationUser> GetSharedWithUsers_MethodProxy(SPObjectSharingInformation target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetSharedWithUsers();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPObjectSharingInformation val = (SPObjectSharingInformation)((target is SPObjectSharingInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetSharedWithUsers")
		{
			isVoid = false;
			CheckBlockedMethod("GetSharedWithUsers", proxyContext);
			return GetSharedWithUsers_MethodProxy(val, xmlargs, proxyContext);
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPObjectSharingInformation val = (SPObjectSharingInformation)((target is SPObjectSharingInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AnonymousEditLink":
			CheckBlockedGetProperty("AnonymousEditLink", proxyContext);
			return val.AnonymousEditLink;
		case "AnonymousViewLink":
			CheckBlockedGetProperty("AnonymousViewLink", proxyContext);
			return val.AnonymousViewLink;
		case "CanBeShared":
			CheckBlockedGetProperty("CanBeShared", proxyContext);
			return val.CanBeShared;
		case "CanBeUnshared":
			CheckBlockedGetProperty("CanBeUnshared", proxyContext);
			return val.CanBeUnshared;
		case "CanManagePermissions":
			CheckBlockedGetProperty("CanManagePermissions", proxyContext);
			return val.CanManagePermissions;
		case "HasPendingAccessRequests":
			CheckBlockedGetProperty("HasPendingAccessRequests", proxyContext);
			return val.HasPendingAccessRequests;
		case "HasPermissionLevels":
			CheckBlockedGetProperty("HasPermissionLevels", proxyContext);
			return val.HasPermissionLevels;
		case "IsFolder":
			CheckBlockedGetProperty("IsFolder", proxyContext);
			return val.IsFolder;
		case "IsSharedWithCurrentUser":
			CheckBlockedGetProperty("IsSharedWithCurrentUser", proxyContext);
			return val.IsSharedWithCurrentUser;
		case "IsSharedWithGuest":
			CheckBlockedGetProperty("IsSharedWithGuest", proxyContext);
			return val.IsSharedWithGuest;
		case "IsSharedWithMany":
			CheckBlockedGetProperty("IsSharedWithMany", proxyContext);
			return val.IsSharedWithMany;
		case "IsSharedWithSecurityGroup":
			CheckBlockedGetProperty("IsSharedWithSecurityGroup", proxyContext);
			return val.IsSharedWithSecurityGroup;
		case "PendingAccessRequestsLink":
			CheckBlockedGetProperty("PendingAccessRequestsLink", proxyContext);
			return val.PendingAccessRequestsLink;
		case "SharedWithUsersCollection":
			CheckBlockedGetProperty("SharedWithUsersCollection", proxyContext);
			return val.SharedWithUsersCollection;
		case "SharingLinks":
			CheckBlockedGetProperty("SharingLinks", proxyContext);
			return val.SharingLinks;
		case "TotalFileCount":
			CheckBlockedGetProperty("TotalFileCount", proxyContext);
			return val.TotalFileCount;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	private static SPObjectSharingInformation GetListItemSharingInformation_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag3 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag4 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag5 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		bool flag6 = DataConverter.ToBoolean(argument, proxyContext);
		return SPObjectSharingInformation.GetListItemSharingInformation(guid, num, flag, flag2, flag3, flag4, flag5, flag6);
	}

	private static SPObjectSharingInformation GetWebSharingInformation_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag3 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag4 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag5 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag6 = DataConverter.ToBoolean(argument, proxyContext);
		return SPObjectSharingInformation.GetWebSharingInformation(flag, flag2, flag3, flag4, flag5, flag6);
	}

	private static SPObjectSharingInformation GetObjectSharingInformation_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPSecurableObject val = DataConverter.GetObject<SPSecurableObject>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag3 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag4 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag5 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag6 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		bool flag7 = DataConverter.ToBoolean(argument, proxyContext);
		return SPObjectSharingInformation.GetObjectSharingInformation(val, flag, flag2, flag3, flag4, flag5, flag6, flag7);
	}

	private static SPObjectSharingInformation GetObjectSharingInformationByUrl_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag3 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag4 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag5 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag6 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		bool flag7 = DataConverter.ToBoolean(argument, proxyContext);
		return SPObjectSharingInformation.GetObjectSharingInformationByUrl(text, flag, flag2, flag3, flag4, flag5, flag6, flag7);
	}

	private static SPObjectSharingInformation GetObjectSharingInformation2_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPSecurableObject val = DataConverter.GetObject<SPSecurableObject>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag3 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag4 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag5 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag6 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		bool flag7 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 8);
		bool flag8 = DataConverter.ToBoolean(argument, proxyContext);
		return SPObjectSharingInformation.GetObjectSharingInformation2(val, flag, flag2, flag3, flag4, flag5, flag6, flag7, flag8);
	}

	private static UserSharingCapabilities CanCurrentUserShare_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPObjectSharingInformation.CanCurrentUserShare(text);
	}

	private static UserSharingCapabilities CanCurrentUserShareRemote_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPObjectSharingInformation.CanCurrentUserShareRemote(text);
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetListItemSharingInformation":
			isVoid = false;
			CheckBlockedMethod("GetListItemSharingInformation", proxyContext);
			return GetListItemSharingInformation_MethodProxy(xmlargs, proxyContext);
		case "GetWebSharingInformation":
			isVoid = false;
			CheckBlockedMethod("GetWebSharingInformation", proxyContext);
			return GetWebSharingInformation_MethodProxy(xmlargs, proxyContext);
		case "GetObjectSharingInformation":
			isVoid = false;
			CheckBlockedMethod("GetObjectSharingInformation", proxyContext);
			return GetObjectSharingInformation_MethodProxy(xmlargs, proxyContext);
		case "GetObjectSharingInformationByUrl":
			isVoid = false;
			CheckBlockedMethod("GetObjectSharingInformationByUrl", proxyContext);
			return GetObjectSharingInformationByUrl_MethodProxy(xmlargs, proxyContext);
		case "GetObjectSharingInformation2":
			isVoid = false;
			CheckBlockedMethod("GetObjectSharingInformation2", proxyContext);
			return GetObjectSharingInformation2_MethodProxy(xmlargs, proxyContext);
		case "CanCurrentUserShare":
			isVoid = false;
			CheckBlockedMethod("CanCurrentUserShare", proxyContext);
			return CanCurrentUserShare_MethodProxy(xmlargs, proxyContext);
		case "CanCurrentUserShareRemote":
			isVoid = false;
			CheckBlockedMethod("CanCurrentUserShareRemote", proxyContext);
			return CanCurrentUserShareRemote_MethodProxy(xmlargs, proxyContext);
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

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		bool flag = false;
		SPObjectSharingInformation val = (SPObjectSharingInformation)((target is SPObjectSharingInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AnonymousEditLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AnonymousEditLink", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AnonymousEditLink, proxyContext);
			break;
		case "AnonymousViewLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AnonymousViewLink", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AnonymousViewLink, proxyContext);
			break;
		case "CanBeShared":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanBeShared", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanBeShared, proxyContext);
			break;
		case "CanBeUnshared":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanBeUnshared", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanBeUnshared, proxyContext);
			break;
		case "CanManagePermissions":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CanManagePermissions", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.CanManagePermissions, proxyContext);
			break;
		case "HasPendingAccessRequests":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HasPendingAccessRequests", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.HasPendingAccessRequests, proxyContext);
			break;
		case "HasPermissionLevels":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("HasPermissionLevels", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.HasPermissionLevels, proxyContext);
			break;
		case "IsFolder":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsFolder", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsFolder, proxyContext);
			break;
		case "IsSharedWithCurrentUser":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsSharedWithCurrentUser", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsSharedWithCurrentUser, proxyContext);
			break;
		case "IsSharedWithGuest":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsSharedWithGuest", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsSharedWithGuest, proxyContext);
			break;
		case "IsSharedWithMany":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsSharedWithMany", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsSharedWithMany, proxyContext);
			break;
		case "IsSharedWithSecurityGroup":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsSharedWithSecurityGroup", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsSharedWithSecurityGroup, proxyContext);
			break;
		case "PendingAccessRequestsLink":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PendingAccessRequestsLink", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PendingAccessRequestsLink, proxyContext);
			break;
		case "SharedWithUsersCollection":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SharedWithUsersCollection", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.SharedWithUsersCollection, field.ObjectQuery, proxyContext);
			break;
		case "SharingLinks":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SharingLinks", proxyContext);
			flag = true;
			DataConverter.WriteAsJsonArray(writer, val.SharingLinks, proxyContext);
			break;
		case "TotalFileCount":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalFileCount", proxyContext);
			flag = true;
			DataConverter.WriteUInt64(writer, val.TotalFileCount, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPObjectSharingInformation val = (SPObjectSharingInformation)((target is SPObjectSharingInformation) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AnonymousEditLink", proxyContext);
			writer.WriteName("AnonymousEditLink");
			proxyContext.BeginPerformanceMarker("AnonymousEditLink");
			DataConverter.WriteString(writer, val.AnonymousEditLink, proxyContext);
			proxyContext.EndPerformanceMarker("AnonymousEditLink");
			CheckBlockedGetProperty("AnonymousViewLink", proxyContext);
			writer.WriteName("AnonymousViewLink");
			proxyContext.BeginPerformanceMarker("AnonymousViewLink");
			DataConverter.WriteString(writer, val.AnonymousViewLink, proxyContext);
			proxyContext.EndPerformanceMarker("AnonymousViewLink");
			CheckBlockedGetProperty("CanBeShared", proxyContext);
			writer.WriteName("CanBeShared");
			proxyContext.BeginPerformanceMarker("CanBeShared");
			DataConverter.WriteBoolean(writer, val.CanBeShared, proxyContext);
			proxyContext.EndPerformanceMarker("CanBeShared");
			CheckBlockedGetProperty("CanBeUnshared", proxyContext);
			writer.WriteName("CanBeUnshared");
			proxyContext.BeginPerformanceMarker("CanBeUnshared");
			DataConverter.WriteBoolean(writer, val.CanBeUnshared, proxyContext);
			proxyContext.EndPerformanceMarker("CanBeUnshared");
			CheckBlockedGetProperty("CanManagePermissions", proxyContext);
			writer.WriteName("CanManagePermissions");
			proxyContext.BeginPerformanceMarker("CanManagePermissions");
			DataConverter.WriteBoolean(writer, val.CanManagePermissions, proxyContext);
			proxyContext.EndPerformanceMarker("CanManagePermissions");
			CheckBlockedGetProperty("HasPendingAccessRequests", proxyContext);
			writer.WriteName("HasPendingAccessRequests");
			proxyContext.BeginPerformanceMarker("HasPendingAccessRequests");
			DataConverter.WriteBoolean(writer, val.HasPendingAccessRequests, proxyContext);
			proxyContext.EndPerformanceMarker("HasPendingAccessRequests");
			CheckBlockedGetProperty("HasPermissionLevels", proxyContext);
			writer.WriteName("HasPermissionLevels");
			proxyContext.BeginPerformanceMarker("HasPermissionLevels");
			DataConverter.WriteBoolean(writer, val.HasPermissionLevels, proxyContext);
			proxyContext.EndPerformanceMarker("HasPermissionLevels");
			CheckBlockedGetProperty("IsFolder", proxyContext);
			writer.WriteName("IsFolder");
			proxyContext.BeginPerformanceMarker("IsFolder");
			DataConverter.WriteBoolean(writer, val.IsFolder, proxyContext);
			proxyContext.EndPerformanceMarker("IsFolder");
			CheckBlockedGetProperty("IsSharedWithCurrentUser", proxyContext);
			writer.WriteName("IsSharedWithCurrentUser");
			proxyContext.BeginPerformanceMarker("IsSharedWithCurrentUser");
			DataConverter.WriteBoolean(writer, val.IsSharedWithCurrentUser, proxyContext);
			proxyContext.EndPerformanceMarker("IsSharedWithCurrentUser");
			CheckBlockedGetProperty("IsSharedWithGuest", proxyContext);
			writer.WriteName("IsSharedWithGuest");
			proxyContext.BeginPerformanceMarker("IsSharedWithGuest");
			DataConverter.WriteBoolean(writer, val.IsSharedWithGuest, proxyContext);
			proxyContext.EndPerformanceMarker("IsSharedWithGuest");
			CheckBlockedGetProperty("IsSharedWithMany", proxyContext);
			writer.WriteName("IsSharedWithMany");
			proxyContext.BeginPerformanceMarker("IsSharedWithMany");
			DataConverter.WriteBoolean(writer, val.IsSharedWithMany, proxyContext);
			proxyContext.EndPerformanceMarker("IsSharedWithMany");
			CheckBlockedGetProperty("IsSharedWithSecurityGroup", proxyContext);
			writer.WriteName("IsSharedWithSecurityGroup");
			proxyContext.BeginPerformanceMarker("IsSharedWithSecurityGroup");
			DataConverter.WriteBoolean(writer, val.IsSharedWithSecurityGroup, proxyContext);
			proxyContext.EndPerformanceMarker("IsSharedWithSecurityGroup");
			CheckBlockedGetProperty("PendingAccessRequestsLink", proxyContext);
			writer.WriteName("PendingAccessRequestsLink");
			proxyContext.BeginPerformanceMarker("PendingAccessRequestsLink");
			DataConverter.WriteString(writer, val.PendingAccessRequestsLink, proxyContext);
			proxyContext.EndPerformanceMarker("PendingAccessRequestsLink");
			CheckBlockedGetProperty("SharingLinks", proxyContext);
			writer.WriteName("SharingLinks");
			proxyContext.BeginPerformanceMarker("SharingLinks");
			DataConverter.WriteAsJsonArray(writer, val.SharingLinks, proxyContext);
			proxyContext.EndPerformanceMarker("SharingLinks");
			CheckBlockedGetProperty("TotalFileCount", proxyContext);
			writer.WriteName("TotalFileCount");
			proxyContext.BeginPerformanceMarker("TotalFileCount");
			DataConverter.WriteUInt64(writer, val.TotalFileCount, proxyContext);
			proxyContext.EndPerformanceMarker("TotalFileCount");
		}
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

	private static List<SPObjectSharingInformationUser> GetSharedWithUsers_MethodProxy(SPObjectSharingInformation target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetSharedWithUsers();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPObjectSharingInformation val = (SPObjectSharingInformation)((target is SPObjectSharingInformation) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetSharedWithUsers")
		{
			isVoid = false;
			CheckBlockedMethod("GetSharedWithUsers", proxyContext);
			return GetSharedWithUsers_MethodProxy(val, xmlargs, proxyContext);
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	private static SPObjectSharingInformation GetListItemSharingInformation_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag2 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag3 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag4 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag5 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		bool flag6 = argument.ConvertTo<bool>();
		return SPObjectSharingInformation.GetListItemSharingInformation(guid, num, flag, flag2, flag3, flag4, flag5, flag6);
	}

	private static SPObjectSharingInformation GetWebSharingInformation_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag2 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag3 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag4 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag5 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag6 = argument.ConvertTo<bool>();
		return SPObjectSharingInformation.GetWebSharingInformation(flag, flag2, flag3, flag4, flag5, flag6);
	}

	private static SPObjectSharingInformation GetObjectSharingInformation_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPSecurableObject val = argument.ConvertTo<SPSecurableObject>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag2 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag3 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag4 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag5 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag6 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		bool flag7 = argument.ConvertTo<bool>();
		return SPObjectSharingInformation.GetObjectSharingInformation(val, flag, flag2, flag3, flag4, flag5, flag6, flag7);
	}

	private static SPObjectSharingInformation GetObjectSharingInformationByUrl_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag2 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag3 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag4 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag5 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag6 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		bool flag7 = argument.ConvertTo<bool>();
		return SPObjectSharingInformation.GetObjectSharingInformationByUrl(text, flag, flag2, flag3, flag4, flag5, flag6, flag7);
	}

	private static SPObjectSharingInformation GetObjectSharingInformation2_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPSecurableObject val = argument.ConvertTo<SPSecurableObject>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag2 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag3 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag4 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag5 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag6 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		bool flag7 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 8);
		bool flag8 = argument.ConvertTo<bool>();
		return SPObjectSharingInformation.GetObjectSharingInformation2(val, flag, flag2, flag3, flag4, flag5, flag6, flag7, flag8);
	}

	private static UserSharingCapabilities CanCurrentUserShare_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return SPObjectSharingInformation.CanCurrentUserShare(text);
	}

	private static UserSharingCapabilities CanCurrentUserShareRemote_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return SPObjectSharingInformation.CanCurrentUserShareRemote(text);
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetListItemSharingInformation":
			isVoid = false;
			CheckBlockedMethod("GetListItemSharingInformation", proxyContext);
			return GetListItemSharingInformation_MethodProxy(xmlargs, proxyContext);
		case "GetWebSharingInformation":
			isVoid = false;
			CheckBlockedMethod("GetWebSharingInformation", proxyContext);
			return GetWebSharingInformation_MethodProxy(xmlargs, proxyContext);
		case "GetObjectSharingInformation":
			isVoid = false;
			CheckBlockedMethod("GetObjectSharingInformation", proxyContext);
			return GetObjectSharingInformation_MethodProxy(xmlargs, proxyContext);
		case "GetObjectSharingInformationByUrl":
			isVoid = false;
			CheckBlockedMethod("GetObjectSharingInformationByUrl", proxyContext);
			return GetObjectSharingInformationByUrl_MethodProxy(xmlargs, proxyContext);
		case "GetObjectSharingInformation2":
			isVoid = false;
			CheckBlockedMethod("GetObjectSharingInformation2", proxyContext);
			return GetObjectSharingInformation2_MethodProxy(xmlargs, proxyContext);
		case "CanCurrentUserShare":
			isVoid = false;
			CheckBlockedMethod("CanCurrentUserShare", proxyContext);
			return CanCurrentUserShare_MethodProxy(xmlargs, proxyContext);
		case "CanCurrentUserShareRemote":
			isVoid = false;
			CheckBlockedMethod("CanCurrentUserShareRemote", proxyContext);
			return CanCurrentUserShareRemote_MethodProxy(xmlargs, proxyContext);
		default:
			throw new ArgumentOutOfRangeException(methodName);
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
			Name = "CanCurrentUserShare",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CanCurrentUserShare",
			WildcardPath = false,
			ReturnType = typeof(UserSharingCapabilities),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "docId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CanCurrentUserShareRemote",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CanCurrentUserShareRemote",
			WildcardPath = false,
			ReturnType = typeof(UserSharingCapabilities),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "docId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetListItemSharingInformation",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetListItemSharingInformation",
			WildcardPath = false,
			ReturnType = typeof(SPObjectSharingInformation),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "itemID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "excludeCurrentUser",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "excludeSiteAdmin",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "excludeSecurityGroups",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "retrieveAnonymousLinks",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "retrieveUserInfoDetails",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "checkForAccessRequests",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetObjectSharingInformation",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetObjectSharingInformation",
			WildcardPath = false,
			ReturnType = typeof(SPObjectSharingInformation),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = true,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "securableObject",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPSecurableObject),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "excludeCurrentUser",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "excludeSiteAdmin",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "excludeSecurityGroups",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "retrieveAnonymousLinks",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "retrieveUserInfoDetails",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "checkForAccessRequests",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "retrievePermissionLevels",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetObjectSharingInformation2",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetObjectSharingInformation2",
			WildcardPath = false,
			ReturnType = typeof(SPObjectSharingInformation),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "securableObject",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPSecurableObject),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "excludeCurrentUser",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "excludeSiteAdmin",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "excludeSecurityGroups",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "retrieveAnonymousLinks",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "retrieveUserInfoDetails",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "checkForAccessRequests",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "retrievePermissionLevels",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "forceRetrievePermissionLevels",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetObjectSharingInformationByUrl",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetObjectSharingInformationByUrl",
			WildcardPath = false,
			ReturnType = typeof(SPObjectSharingInformation),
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
			Name = "excludeCurrentUser",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "excludeSiteAdmin",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "excludeSecurityGroups",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "retrieveAnonymousLinks",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "retrieveUserInfoDetails",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "checkForAccessRequests",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "retrievePermissionLevels",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetSharedWithUsers",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetSharedWithUsers",
			WildcardPath = false,
			ReturnType = typeof(List<SPObjectSharingInformationUser>),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item = new MethodInformation
		{
			Name = "GetWebSharingInformation",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetWebSharingInformation",
			WildcardPath = false,
			ReturnType = typeof(SPObjectSharingInformation),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "excludeCurrentUser",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "excludeSiteAdmin",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "excludeSecurityGroups",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "retrieveAnonymousLinks",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "retrieveUserInfoDetails",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "checkForAccessRequests",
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
			Name = "AnonymousEditLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AnonymousEditLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AnonymousViewLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AnonymousViewLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanBeShared",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanBeShared",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanBeUnshared",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanBeUnshared",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CanManagePermissions",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CanManagePermissions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HasPendingAccessRequests",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasPendingAccessRequests",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "HasPermissionLevels",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "HasPermissionLevels",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsFolder",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsFolder",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsSharedWithCurrentUser",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsSharedWithCurrentUser",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsSharedWithGuest",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsSharedWithGuest",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsSharedWithMany",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsSharedWithMany",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsSharedWithSecurityGroup",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsSharedWithSecurityGroup",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PendingAccessRequestsLink",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PendingAccessRequestsLink",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SharedWithUsersCollection",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPObjectSharingInformationUserCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SharedWithUsersCollection",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SharingLinks",
			IsStatic = false,
			PropertyODataType = ODataType.MultiValue,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(IEnumerable<SharingLinkInfo>),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SharingLinks",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalFileCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ulong),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0uL,
			OriginalName = "TotalFileCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
