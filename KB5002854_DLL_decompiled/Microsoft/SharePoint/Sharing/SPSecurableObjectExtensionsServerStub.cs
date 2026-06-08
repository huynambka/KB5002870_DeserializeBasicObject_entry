using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ServerStub(typeof(SPSecurableObjectExtensions), TargetTypeId = "{7479eb87-dfd9-4f5f-94b6-dfb5b4296150}")]
internal class SPSecurableObjectExtensionsServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{7479eb87-dfd9-4f5f-94b6-dfb5b4296150}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPSecurableObjectExtensions);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Sharing.SecurableObjectExtensions";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static ShareLinkResponse ShareLink_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = DataConverter.GetObject<SPListItem>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		ShareLinkRequest val2 = DataConverter.GetObject<ShareLinkRequest>(argument, proxyContext);
		return SPSecurableObjectExtensions.ShareLink(val, val2);
	}

	private static IEnumerable<EntityPermission> CheckPermissions_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = DataConverter.GetObject<SPListItem>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Recipient[] objectArray = DataConverter.GetObjectArray<Recipient>(argument, proxyContext);
		return SPSecurableObjectExtensions.CheckPermissions(val, objectArray);
	}

	private static SharingInformation GetSharingInformation_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = DataConverter.GetObject<SPListItem>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SharingInformationRequest val2 = DataConverter.GetObject<SharingInformationRequest>(argument, proxyContext);
		return SPSecurableObjectExtensions.GetSharingInformation(val, val2);
	}

	private static SharingResult ShareObject_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = DataConverter.GetObject<SPListItem>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag3 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		string text3 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 8);
		string text4 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 9);
		bool flag4 = DataConverter.ToBoolean(argument, proxyContext);
		return SPSecurableObjectExtensions.ShareObject(val, text, text2, num, flag, flag2, flag3, text3, text4, flag4);
	}

	private static SharingResult ForwardObjectLink_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = DataConverter.GetObject<SPListItem>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = DataConverter.ToString(argument, proxyContext);
		return SPSecurableObjectExtensions.ForwardObjectLink(val, text, text2, text3);
	}

	private static ObjectSharingSettings GetObjectSharingSettings_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = DataConverter.GetObject<SPListItem>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return SPSecurableObjectExtensions.GetObjectSharingSettings(val, flag);
	}

	private static List<UserSharingResult> UpdateDocumentSharingInfo_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = DataConverter.GetObject<SPListItem>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		List<UserRoleAssignment> list = DataConverter.ToList<UserRoleAssignment>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag3 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag4 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		bool flag5 = DataConverter.ToBoolean(argument, proxyContext);
		return SPSecurableObjectExtensions.UpdateDocumentSharingInfo(val, list, flag, flag2, flag3, text, flag4, flag5);
	}

	private static SharingResult UnshareObject_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = DataConverter.GetObject<SPListItem>(argument, proxyContext);
		return SPSecurableObjectExtensions.UnshareObject(val);
	}

	private static void DeleteLinkByKind_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = DataConverter.GetObject<SPListItem>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SharingLinkKind val2 = DataConverter.ToEnum<SharingLinkKind>(argument, proxyContext);
		SPSecurableObjectExtensions.DeleteLinkByKind(val, val2);
	}

	private static void UnshareLink_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = DataConverter.GetObject<SPListItem>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SharingLinkKind val2 = DataConverter.ToEnum<SharingLinkKind>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		SPSecurableObjectExtensions.UnshareLink(val, val2, guid);
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "ShareLink":
			isVoid = false;
			CheckBlockedMethod("ShareLink", proxyContext);
			return ShareLink_MethodProxy(xmlargs, proxyContext);
		case "CheckPermissions":
			isVoid = false;
			CheckBlockedMethod("CheckPermissions", proxyContext);
			return CheckPermissions_MethodProxy(xmlargs, proxyContext);
		case "GetSharingInformation":
			isVoid = false;
			CheckBlockedMethod("GetSharingInformation", proxyContext);
			return GetSharingInformation_MethodProxy(xmlargs, proxyContext);
		case "ShareObject":
			isVoid = false;
			CheckBlockedMethod("ShareObject", proxyContext);
			return ShareObject_MethodProxy(xmlargs, proxyContext);
		case "ForwardObjectLink":
			isVoid = false;
			CheckBlockedMethod("ForwardObjectLink", proxyContext);
			return ForwardObjectLink_MethodProxy(xmlargs, proxyContext);
		case "GetObjectSharingSettings":
			isVoid = false;
			CheckBlockedMethod("GetObjectSharingSettings", proxyContext);
			return GetObjectSharingSettings_MethodProxy(xmlargs, proxyContext);
		case "UpdateDocumentSharingInfo":
			isVoid = false;
			CheckBlockedMethod("UpdateDocumentSharingInfo", proxyContext);
			return UpdateDocumentSharingInfo_MethodProxy(xmlargs, proxyContext);
		case "UnshareObject":
			isVoid = false;
			CheckBlockedMethod("UnshareObject", proxyContext);
			return UnshareObject_MethodProxy(xmlargs, proxyContext);
		case "DeleteLinkByKind":
			isVoid = true;
			CheckBlockedMethod("DeleteLinkByKind", proxyContext);
			DeleteLinkByKind_MethodProxy(xmlargs, proxyContext);
			return null;
		case "UnshareLink":
			isVoid = true;
			CheckBlockedMethod("UnshareLink", proxyContext);
			UnshareLink_MethodProxy(xmlargs, proxyContext);
			return null;
		default:
			throw new ArgumentOutOfRangeException(methodName);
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

	private static ShareLinkResponse ShareLink_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = argument.ConvertTo<SPListItem>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		ShareLinkRequest val2 = argument.ConvertTo<ShareLinkRequest>();
		return SPSecurableObjectExtensions.ShareLink(val, val2);
	}

	private static IEnumerable<EntityPermission> CheckPermissions_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = argument.ConvertTo<SPListItem>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Recipient[] array = argument.ConvertTo<Recipient[]>();
		return SPSecurableObjectExtensions.CheckPermissions(val, array);
	}

	private static SharingInformation GetSharingInformation_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = argument.ConvertTo<SPListItem>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SharingInformationRequest val2 = argument.ConvertTo<SharingInformationRequest>();
		return SPSecurableObjectExtensions.GetSharingInformation(val, val2);
	}

	private static SharingResult ShareObject_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = argument.ConvertTo<SPListItem>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		bool flag2 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag3 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		string text3 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 8);
		string text4 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 9);
		bool flag4 = argument.ConvertTo<bool>();
		return SPSecurableObjectExtensions.ShareObject(val, text, text2, num, flag, flag2, flag3, text3, text4, flag4);
	}

	private static SharingResult ForwardObjectLink_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = argument.ConvertTo<SPListItem>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = argument.ConvertTo<string>();
		return SPSecurableObjectExtensions.ForwardObjectLink(val, text, text2, text3);
	}

	private static ObjectSharingSettings GetObjectSharingSettings_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = argument.ConvertTo<SPListItem>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		return SPSecurableObjectExtensions.GetObjectSharingSettings(val, flag);
	}

	private static List<UserSharingResult> UpdateDocumentSharingInfo_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = argument.ConvertTo<SPListItem>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		List<UserRoleAssignment> list = argument.ConvertTo<List<UserRoleAssignment>>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag2 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag3 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag4 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		bool flag5 = argument.ConvertTo<bool>();
		return SPSecurableObjectExtensions.UpdateDocumentSharingInfo(val, list, flag, flag2, flag3, text, flag4, flag5);
	}

	private static SharingResult UnshareObject_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = argument.ConvertTo<SPListItem>();
		return SPSecurableObjectExtensions.UnshareObject(val);
	}

	private static void DeleteLinkByKind_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = argument.ConvertTo<SPListItem>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SharingLinkKind val2 = argument.ConvertTo<SharingLinkKind>();
		SPSecurableObjectExtensions.DeleteLinkByKind(val, val2);
	}

	private static void UnshareLink_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPListItem val = argument.ConvertTo<SPListItem>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SharingLinkKind val2 = argument.ConvertTo<SharingLinkKind>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		Guid guid = argument.ConvertTo<Guid>();
		SPSecurableObjectExtensions.UnshareLink(val, val2, guid);
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "ShareLink":
			isVoid = false;
			CheckBlockedMethod("ShareLink", proxyContext);
			return ShareLink_MethodProxy(xmlargs, proxyContext);
		case "CheckPermissions":
			isVoid = false;
			CheckBlockedMethod("CheckPermissions", proxyContext);
			return CheckPermissions_MethodProxy(xmlargs, proxyContext);
		case "GetSharingInformation":
			isVoid = false;
			CheckBlockedMethod("GetSharingInformation", proxyContext);
			return GetSharingInformation_MethodProxy(xmlargs, proxyContext);
		case "ShareObject":
			isVoid = false;
			CheckBlockedMethod("ShareObject", proxyContext);
			return ShareObject_MethodProxy(xmlargs, proxyContext);
		case "ForwardObjectLink":
			isVoid = false;
			CheckBlockedMethod("ForwardObjectLink", proxyContext);
			return ForwardObjectLink_MethodProxy(xmlargs, proxyContext);
		case "GetObjectSharingSettings":
			isVoid = false;
			CheckBlockedMethod("GetObjectSharingSettings", proxyContext);
			return GetObjectSharingSettings_MethodProxy(xmlargs, proxyContext);
		case "UpdateDocumentSharingInfo":
			isVoid = false;
			CheckBlockedMethod("UpdateDocumentSharingInfo", proxyContext);
			return UpdateDocumentSharingInfo_MethodProxy(xmlargs, proxyContext);
		case "UnshareObject":
			isVoid = false;
			CheckBlockedMethod("UnshareObject", proxyContext);
			return UnshareObject_MethodProxy(xmlargs, proxyContext);
		case "DeleteLinkByKind":
			isVoid = true;
			CheckBlockedMethod("DeleteLinkByKind", proxyContext);
			DeleteLinkByKind_MethodProxy(xmlargs, proxyContext);
			return null;
		case "UnshareLink":
			isVoid = true;
			CheckBlockedMethod("UnshareLink", proxyContext);
			UnshareLink_MethodProxy(xmlargs, proxyContext);
			return null;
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
			Name = "CheckPermissions",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "CheckPermissions",
			WildcardPath = false,
			ReturnType = typeof(IEnumerable<EntityPermission>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = true,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listItem",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItem),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "recipients",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Recipient[]),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeleteLinkByKind",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "DeleteLinkByKind",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = true,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "item",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItem),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "linkKind",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SharingLinkKind),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ForwardObjectLink",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "ForwardObjectLink",
			WildcardPath = false,
			ReturnType = typeof(SharingResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = true,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "item",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItem),
			ParameterODataType = ODataType.Invalid,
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
		item = new MethodInformation
		{
			Name = "GetObjectSharingSettings",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetObjectSharingSettings",
			WildcardPath = false,
			ReturnType = typeof(ObjectSharingSettings),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = true,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "item",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItem),
			ParameterODataType = ODataType.Invalid,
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
		item = new MethodInformation
		{
			Name = "GetSharingInformation",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetSharingInformation",
			WildcardPath = false,
			ReturnType = typeof(SharingInformation),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = true,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listItem",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItem),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "request",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SharingInformationRequest),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ShareLink",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "ShareLink",
			WildcardPath = false,
			ReturnType = typeof(ShareLinkResponse),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = true,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listItem",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItem),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "request",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(ShareLinkRequest),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ShareObject",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "ShareObject",
			WildcardPath = false,
			ReturnType = typeof(SharingResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = true,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "item",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItem),
			ParameterODataType = ODataType.Invalid,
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
		item = new MethodInformation
		{
			Name = "UnshareLink",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "UnshareLink",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = true,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "item",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItem),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "linkKind",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SharingLinkKind),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "shareId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UnshareObject",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "UnshareObject",
			WildcardPath = false,
			ReturnType = typeof(SharingResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = true,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "item",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItem),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UpdateDocumentSharingInfo",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "UpdateDocumentSharingInfo",
			WildcardPath = false,
			ReturnType = typeof(List<UserSharingResult>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = true,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "item",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPListItem),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "userRoleAssignments",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(List<UserRoleAssignment>),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "validateExistingPermissions",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "additiveMode",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "sendServerManagedNotification",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "customMessage",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "includeAnonymousLinksInNotification",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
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
		yield return item;
	}
}
