using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ServerStub(typeof(PersonalWeb), TargetTypeId = "{df04740c-846c-466e-a30f-e3128f45f8c0}")]
internal class PersonalWebServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{df04740c-846c-466e-a30f-e3128f45f8c0}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(PersonalWeb);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Sharing.PersonalWeb";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static OversharedWebInfo GetOversharedWebInfo_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return PersonalWeb.GetOversharedWebInfo_Client();
	}

	private static IEnumerable<UserSharingResult> RemovePermissionForUsers_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Principal[] objectArray = DataConverter.GetObjectArray<Principal>(argument, proxyContext);
		return PersonalWeb.RemovePermissionForUsers_Client(objectArray);
	}

	private static void FixPermissionInheritance_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		PersonalWeb.FixPermissionInheritance_Client();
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
		case "GetOversharedWebInfo":
			isVoid = false;
			CheckBlockedMethod("GetOversharedWebInfo", proxyContext);
			return GetOversharedWebInfo_MethodProxy(xmlargs, proxyContext);
		case "RemovePermissionForUsers":
			isVoid = false;
			CheckBlockedMethod("RemovePermissionForUsers", proxyContext);
			return RemovePermissionForUsers_MethodProxy(xmlargs, proxyContext);
		case "FixPermissionInheritance":
			isVoid = true;
			CheckBlockedMethod("FixPermissionInheritance", proxyContext);
			FixPermissionInheritance_MethodProxy(xmlargs, proxyContext);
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

	private static OversharedWebInfo GetOversharedWebInfo_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return PersonalWeb.GetOversharedWebInfo_Client();
	}

	private static IEnumerable<UserSharingResult> RemovePermissionForUsers_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Principal[] array = argument.ConvertTo<Principal[]>();
		return PersonalWeb.RemovePermissionForUsers_Client(array);
	}

	private static void FixPermissionInheritance_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		PersonalWeb.FixPermissionInheritance_Client();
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
		case "GetOversharedWebInfo":
			isVoid = false;
			CheckBlockedMethod("GetOversharedWebInfo", proxyContext);
			return GetOversharedWebInfo_MethodProxy(xmlargs, proxyContext);
		case "RemovePermissionForUsers":
			isVoid = false;
			CheckBlockedMethod("RemovePermissionForUsers", proxyContext);
			return RemovePermissionForUsers_MethodProxy(xmlargs, proxyContext);
		case "FixPermissionInheritance":
			isVoid = true;
			CheckBlockedMethod("FixPermissionInheritance", proxyContext);
			FixPermissionInheritance_MethodProxy(xmlargs, proxyContext);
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
		yield return new MethodInformation
		{
			Name = "FixPermissionInheritance",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "FixPermissionInheritance_Client",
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
			Name = "GetOversharedWebInfo",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetOversharedWebInfo_Client",
			WildcardPath = false,
			ReturnType = typeof(OversharedWebInfo),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		MethodInformation item = new MethodInformation
		{
			Name = "RemovePermissionForUsers",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "RemovePermissionForUsers_Client",
			WildcardPath = false,
			ReturnType = typeof(IEnumerable<UserSharingResult>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "users",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Principal[]),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
