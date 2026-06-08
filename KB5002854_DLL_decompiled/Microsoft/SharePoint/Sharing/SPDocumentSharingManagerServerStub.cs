using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ServerStub(typeof(SPDocumentSharingManager), TargetTypeId = "{10c23c0e-cead-4f15-9deb-a0f1d7507495}")]
internal class SPDocumentSharingManagerServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{10c23c0e-cead-4f15-9deb-a0f1d7507495}");

	protected override Type TargetType => typeof(SPDocumentSharingManager);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Sharing.DocumentSharingManager";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static SPRoleDefinition GetRoleDefinition_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Role val = DataConverter.ToEnum<Role>(argument, proxyContext);
		return SPDocumentSharingManager.GetRoleDefinition_Client(val);
	}

	private static bool IsDocumentSharingEnabled_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPList val = DataConverter.GetObject<SPList>(argument, proxyContext);
		return SPDocumentSharingManager.IsDocumentSharingEnabled(val);
	}

	private static bool CanMemberShare_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPList val = DataConverter.GetObject<SPList>(argument, proxyContext);
		return SPDocumentSharingManager.CanMemberShare(val);
	}

	private static List<UserSharingResult> UpdateDocumentSharingInfo_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		List<UserRoleAssignment> list = DataConverter.ToList<UserRoleAssignment>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag2 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag3 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag4 = DataConverter.ToBoolean(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		bool flag5 = DataConverter.ToBoolean(argument, proxyContext);
		return SPDocumentSharingManager.UpdateDocumentSharingInfo(text, list, flag, flag2, flag3, text2, flag4, flag5);
	}

	private static ReadOnlyCollection<SharedWithMeViewItemRemovalResult> RemoveItemsFromSharedWithMeView_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		IList<string> list = DataConverter.ToList<string>(argument, proxyContext);
		return SPDocumentSharingManager.RemoveItemsFromSharedWithMeView(list);
	}

	private static ReadOnlyCollection<SharedWithMeViewItemRemovalResult> RemoveItemsFromSharedWithMeViewByPath_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		IList<SPResourcePath> list = DataConverter.ToList<SPResourcePath>(argument, proxyContext);
		return SPDocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath(list);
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
		case "GetRoleDefinition":
			isVoid = false;
			CheckBlockedMethod("GetRoleDefinition", proxyContext);
			return GetRoleDefinition_MethodProxy(xmlargs, proxyContext);
		case "IsDocumentSharingEnabled":
			isVoid = false;
			CheckBlockedMethod("IsDocumentSharingEnabled", proxyContext);
			return IsDocumentSharingEnabled_MethodProxy(xmlargs, proxyContext);
		case "CanMemberShare":
			isVoid = false;
			CheckBlockedMethod("CanMemberShare", proxyContext);
			return CanMemberShare_MethodProxy(xmlargs, proxyContext);
		case "UpdateDocumentSharingInfo":
			isVoid = false;
			CheckBlockedMethod("UpdateDocumentSharingInfo", proxyContext);
			return UpdateDocumentSharingInfo_MethodProxy(xmlargs, proxyContext);
		case "RemoveItemsFromSharedWithMeView":
			isVoid = false;
			CheckBlockedMethod("RemoveItemsFromSharedWithMeView", proxyContext);
			return RemoveItemsFromSharedWithMeView_MethodProxy(xmlargs, proxyContext);
		case "RemoveItemsFromSharedWithMeViewByPath":
			isVoid = false;
			CheckBlockedMethod("RemoveItemsFromSharedWithMeViewByPath", proxyContext);
			return RemoveItemsFromSharedWithMeViewByPath_MethodProxy(xmlargs, proxyContext);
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

	private static SPRoleDefinition GetRoleDefinition_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Role val = argument.ConvertTo<Role>();
		return SPDocumentSharingManager.GetRoleDefinition_Client(val);
	}

	private static bool IsDocumentSharingEnabled_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPList val = argument.ConvertTo<SPList>();
		return SPDocumentSharingManager.IsDocumentSharingEnabled(val);
	}

	private static bool CanMemberShare_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPList val = argument.ConvertTo<SPList>();
		return SPDocumentSharingManager.CanMemberShare(val);
	}

	private static List<UserSharingResult> UpdateDocumentSharingInfo_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		List<UserRoleAssignment> list = argument.ConvertTo<List<UserRoleAssignment>>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		bool flag = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag2 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		bool flag3 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag4 = argument.ConvertTo<bool>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 7);
		bool flag5 = argument.ConvertTo<bool>();
		return SPDocumentSharingManager.UpdateDocumentSharingInfo(text, list, flag, flag2, flag3, text2, flag4, flag5);
	}

	private static ReadOnlyCollection<SharedWithMeViewItemRemovalResult> RemoveItemsFromSharedWithMeView_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		IList<string> list = argument.ConvertTo<IList<string>>();
		return SPDocumentSharingManager.RemoveItemsFromSharedWithMeView(list);
	}

	private static ReadOnlyCollection<SharedWithMeViewItemRemovalResult> RemoveItemsFromSharedWithMeViewByPath_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		IList<SPResourcePath> list = argument.ConvertTo<IList<SPResourcePath>>();
		return SPDocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath(list);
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
		case "GetRoleDefinition":
			isVoid = false;
			CheckBlockedMethod("GetRoleDefinition", proxyContext);
			return GetRoleDefinition_MethodProxy(xmlargs, proxyContext);
		case "IsDocumentSharingEnabled":
			isVoid = false;
			CheckBlockedMethod("IsDocumentSharingEnabled", proxyContext);
			return IsDocumentSharingEnabled_MethodProxy(xmlargs, proxyContext);
		case "CanMemberShare":
			isVoid = false;
			CheckBlockedMethod("CanMemberShare", proxyContext);
			return CanMemberShare_MethodProxy(xmlargs, proxyContext);
		case "UpdateDocumentSharingInfo":
			isVoid = false;
			CheckBlockedMethod("UpdateDocumentSharingInfo", proxyContext);
			return UpdateDocumentSharingInfo_MethodProxy(xmlargs, proxyContext);
		case "RemoveItemsFromSharedWithMeView":
			isVoid = false;
			CheckBlockedMethod("RemoveItemsFromSharedWithMeView", proxyContext);
			return RemoveItemsFromSharedWithMeView_MethodProxy(xmlargs, proxyContext);
		case "RemoveItemsFromSharedWithMeViewByPath":
			isVoid = false;
			CheckBlockedMethod("RemoveItemsFromSharedWithMeViewByPath", proxyContext);
			return RemoveItemsFromSharedWithMeViewByPath_MethodProxy(xmlargs, proxyContext);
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
			Name = "CanMemberShare",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CanMemberShare",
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
			Name = "list",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPList),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetRoleDefinition",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetRoleDefinition_Client",
			WildcardPath = false,
			ReturnType = typeof(SPRoleDefinition),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "role",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Role),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "IsDocumentSharingEnabled",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "IsDocumentSharingEnabled",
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
			Name = "list",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPList),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RemoveItemsFromSharedWithMeView",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RemoveItemsFromSharedWithMeView",
			WildcardPath = false,
			ReturnType = typeof(ReadOnlyCollection<SharedWithMeViewItemRemovalResult>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "itemUrls",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(IList<string>),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "RemoveItemsFromSharedWithMeViewByPath",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RemoveItemsFromSharedWithMeViewByPath",
			WildcardPath = false,
			ReturnType = typeof(ReadOnlyCollection<SharedWithMeViewItemRemovalResult>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "itemPaths",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(IList<SPResourcePath>),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UpdateDocumentSharingInfo",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "UpdateDocumentSharingInfo",
			WildcardPath = false,
			ReturnType = typeof(List<UserSharingResult>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "resourceAddress",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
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
			IsOptional = true,
			DefaultValue = false
		});
		yield return item;
	}
}
