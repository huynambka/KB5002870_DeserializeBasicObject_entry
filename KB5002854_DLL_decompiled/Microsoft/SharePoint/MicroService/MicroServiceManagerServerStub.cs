using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.MicroService;

[ServerStub(typeof(MicroServiceManager), TargetTypeId = "{23ad6fb5-1bf9-4d1b-b0d5-28520e9f7d67}")]
internal class MicroServiceManagerServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{23ad6fb5-1bf9-4d1b-b0d5-28520e9f7d67}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(MicroServiceManager);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.MicroService.MicroServiceManager";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static List<string> GetServiceUrls_MethodProxy(MicroServiceManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetServiceUrls(text);
	}

	private static List<string> GetServiceInternalUrls_MethodProxy(MicroServiceManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetServiceInternalUrls(text);
	}

	private static Guid AddMicroserviceWorkItem_MethodProxy(MicroServiceManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		byte[] array = DataConverter.ToByteArray(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		MicroServiceWorkItemProperties val = DataConverter.GetObject<MicroServiceWorkItemProperties>(argument, proxyContext);
		return target.AddMicroserviceWorkItem(array, num, val);
	}

	private static bool DeleteMicroserviceWorkItem_MethodProxy(MicroServiceManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return target.DeleteMicroserviceWorkItem(guid);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		MicroServiceManager val = (MicroServiceManager)((target is MicroServiceManager) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetServiceUrls":
			isVoid = false;
			CheckBlockedMethod("GetServiceUrls", proxyContext);
			return GetServiceUrls_MethodProxy(val, xmlargs, proxyContext);
		case "GetServiceInternalUrls":
			isVoid = false;
			CheckBlockedMethod("GetServiceInternalUrls", proxyContext);
			return GetServiceInternalUrls_MethodProxy(val, xmlargs, proxyContext);
		case "AddMicroserviceWorkItem":
			isVoid = false;
			CheckBlockedMethod("AddMicroserviceWorkItem", proxyContext);
			return AddMicroserviceWorkItem_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteMicroserviceWorkItem":
			isVoid = false;
			CheckBlockedMethod("DeleteMicroserviceWorkItem", proxyContext);
			return DeleteMicroserviceWorkItem_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static MicroServiceManager MicroServiceManager_ConProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		return new MicroServiceManager();
	}

	protected override object InvokeConstructor(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return MicroServiceManager_ConProxy(xmlargs, proxyContext);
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

	private static List<string> GetServiceUrls_MethodProxy(MicroServiceManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetServiceUrls(text);
	}

	private static List<string> GetServiceInternalUrls_MethodProxy(MicroServiceManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetServiceInternalUrls(text);
	}

	private static Guid AddMicroserviceWorkItem_MethodProxy(MicroServiceManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		byte[] array = argument.ConvertTo<byte[]>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		MicroServiceWorkItemProperties val = argument.ConvertTo<MicroServiceWorkItemProperties>();
		return target.AddMicroserviceWorkItem(array, num, val);
	}

	private static bool DeleteMicroserviceWorkItem_MethodProxy(MicroServiceManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return target.DeleteMicroserviceWorkItem(guid);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		MicroServiceManager val = (MicroServiceManager)((target is MicroServiceManager) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetServiceUrls":
			isVoid = false;
			CheckBlockedMethod("GetServiceUrls", proxyContext);
			return GetServiceUrls_MethodProxy(val, xmlargs, proxyContext);
		case "GetServiceInternalUrls":
			isVoid = false;
			CheckBlockedMethod("GetServiceInternalUrls", proxyContext);
			return GetServiceInternalUrls_MethodProxy(val, xmlargs, proxyContext);
		case "AddMicroserviceWorkItem":
			isVoid = false;
			CheckBlockedMethod("AddMicroserviceWorkItem", proxyContext);
			return AddMicroserviceWorkItem_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteMicroserviceWorkItem":
			isVoid = false;
			CheckBlockedMethod("DeleteMicroserviceWorkItem", proxyContext);
			return DeleteMicroserviceWorkItem_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static MicroServiceManager MicroServiceManager_ConProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		return new MicroServiceManager();
	}

	protected override object InvokeConstructor(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return MicroServiceManager_ConProxy(xmlargs, proxyContext);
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
			Name = ".ctor",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = ".ctor",
			WildcardPath = false,
			ReturnType = null,
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		MethodInformation item = new MethodInformation
		{
			Name = "AddMicroserviceWorkItem",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "AddMicroserviceWorkItem",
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
			Name = "payLoad",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(byte[]),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "minutes",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "properties",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(MicroServiceWorkItemProperties),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeleteMicroserviceWorkItem",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteMicroserviceWorkItem",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "workItemId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetServiceInternalUrls",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetServiceInternalUrls",
			WildcardPath = false,
			ReturnType = typeof(List<string>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "service",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetServiceUrls",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetServiceUrls",
			WildcardPath = false,
			ReturnType = typeof(List<string>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "service",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
