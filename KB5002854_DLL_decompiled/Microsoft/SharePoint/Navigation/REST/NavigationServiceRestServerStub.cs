using System;
using System.Collections.Generic;
using System.Net;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Navigation.REST;

[ServerStub(typeof(NavigationServiceRest), TargetTypeId = "{8fe28b7a-6ebf-4f28-b564-5f0729301fac}")]
internal class NavigationServiceRestServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{8fe28b7a-6ebf-4f28-b564-5f0729301fac}");

	protected override Type TargetType => typeof(NavigationServiceRest);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Navigation.REST.NavigationServiceRest";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static EditableAspMenuState MenuState_MethodProxy(NavigationServiceRest target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = DataConverter.ToString(argument, proxyContext);
		return target.GetNavigationState(text, text2, num, text3);
	}

	private static HttpStatusCode SaveMenuState_MethodProxy(NavigationServiceRest target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		EditableAspMenuState val = DataConverter.GetObject<EditableAspMenuState>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.SaveUpdatedMenuState(val, text);
	}

	private static string MenuNodeKey_MethodProxy(NavigationServiceRest target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return target.GetMenuNodeKey(text, text2);
	}

	private static PublishingNavigationProviderType GetPublishingNavigationProviderType_MethodProxy(NavigationServiceRest target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetPublishingNavigationProviderType(text);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationServiceRest val = (NavigationServiceRest)((target is NavigationServiceRest) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "MenuState":
			isVoid = false;
			CheckBlockedMethod("MenuState", proxyContext);
			return MenuState_MethodProxy(val, xmlargs, proxyContext);
		case "SaveMenuState":
			isVoid = false;
			CheckBlockedMethod("SaveMenuState", proxyContext);
			return SaveMenuState_MethodProxy(val, xmlargs, proxyContext);
		case "MenuNodeKey":
			isVoid = false;
			CheckBlockedMethod("MenuNodeKey", proxyContext);
			return MenuNodeKey_MethodProxy(val, xmlargs, proxyContext);
		case "GetPublishingNavigationProviderType":
			isVoid = false;
			CheckBlockedMethod("GetPublishingNavigationProviderType", proxyContext);
			return GetPublishingNavigationProviderType_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static NavigationServiceRest NavigationServiceRest_ConProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		return new NavigationServiceRest();
	}

	protected override object InvokeConstructor(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return NavigationServiceRest_ConProxy(xmlargs, proxyContext);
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

	private static EditableAspMenuState MenuState_MethodProxy(NavigationServiceRest target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = argument.ConvertTo<string>();
		return target.GetNavigationState(text, text2, num, text3);
	}

	private static HttpStatusCode SaveMenuState_MethodProxy(NavigationServiceRest target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		EditableAspMenuState val = argument.ConvertTo<EditableAspMenuState>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		return target.SaveUpdatedMenuState(val, text);
	}

	private static string MenuNodeKey_MethodProxy(NavigationServiceRest target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		return target.GetMenuNodeKey(text, text2);
	}

	private static PublishingNavigationProviderType GetPublishingNavigationProviderType_MethodProxy(NavigationServiceRest target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetPublishingNavigationProviderType(text);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		NavigationServiceRest val = (NavigationServiceRest)((target is NavigationServiceRest) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "MenuState":
			isVoid = false;
			CheckBlockedMethod("MenuState", proxyContext);
			return MenuState_MethodProxy(val, xmlargs, proxyContext);
		case "SaveMenuState":
			isVoid = false;
			CheckBlockedMethod("SaveMenuState", proxyContext);
			return SaveMenuState_MethodProxy(val, xmlargs, proxyContext);
		case "MenuNodeKey":
			isVoid = false;
			CheckBlockedMethod("MenuNodeKey", proxyContext);
			return MenuNodeKey_MethodProxy(val, xmlargs, proxyContext);
		case "GetPublishingNavigationProviderType":
			isVoid = false;
			CheckBlockedMethod("GetPublishingNavigationProviderType", proxyContext);
			return GetPublishingNavigationProviderType_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static NavigationServiceRest NavigationServiceRest_ConProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		return new NavigationServiceRest();
	}

	protected override object InvokeConstructor(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return NavigationServiceRest_ConProxy(xmlargs, proxyContext);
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
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = ".ctor",
			WildcardPath = false,
			ReturnType = null,
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.None,
			IsBeta = false
		};
		MethodInformation item = new MethodInformation
		{
			Name = "GetPublishingNavigationProviderType",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetPublishingNavigationProviderType",
			WildcardPath = false,
			ReturnType = typeof(PublishingNavigationProviderType),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.None,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "mapProviderName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "MenuNodeKey",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetMenuNodeKey",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.None,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "currentUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = null
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "mapProviderName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "MenuState",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetNavigationState",
			WildcardPath = false,
			ReturnType = typeof(EditableAspMenuState),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.None,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "menuNodeKey",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = null
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "mapProviderName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = null
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "depth",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = 10
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "customProperties",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SaveMenuState",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "SaveUpdatedMenuState",
			WildcardPath = false,
			ReturnType = typeof(HttpStatusCode),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "menuState",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(EditableAspMenuState),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "mapProviderName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
	}
}
