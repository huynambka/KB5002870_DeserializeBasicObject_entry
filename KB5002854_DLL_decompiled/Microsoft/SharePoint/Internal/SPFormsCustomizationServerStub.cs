using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Internal;

[ServerStub(typeof(SPFormsCustomization), TargetTypeId = "{cf8e0d3e-5fe2-4c60-9a2b-fdb5a9d7df45}")]
internal class SPFormsCustomizationServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{cf8e0d3e-5fe2-4c60-9a2b-fdb5a9d7df45}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPFormsCustomization);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Internal.FormsCustomization";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static SPConnectorResult SetApp_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return SPFormsCustomization.SetApp(text, text2);
	}

	private static SPConnectorResult ClearApp_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPFormsCustomization.ClearApp(text);
	}

	private static SPConnectorResult ActivateApp_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		AppRenderInfo val = DataConverter.GetObject<AppRenderInfo>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = DataConverter.ToString(argument, proxyContext);
		return SPFormsCustomization.ActivateApp(text, val, text2, text3);
	}

	private static void DeactivateApp_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		SPFormsCustomization.DeactivateApp(text);
	}

	private static SPConnectorResult CanCustomizeForms_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPFormsCustomization.CanCustomizeForms(text);
	}

	private static SPConnectorResult GetPowerAppsFormDesignUrl_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPVisualizationAppTarget val = DataConverter.ToEnum<SPVisualizationAppTarget>(argument, proxyContext);
		return SPFormsCustomization.GetPowerAppsFormDesignUrl(text, val);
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
		case "SetApp":
			isVoid = false;
			CheckBlockedMethod("SetApp", proxyContext);
			return SetApp_MethodProxy(xmlargs, proxyContext);
		case "ClearApp":
			isVoid = false;
			CheckBlockedMethod("ClearApp", proxyContext);
			return ClearApp_MethodProxy(xmlargs, proxyContext);
		case "ActivateApp":
			isVoid = false;
			CheckBlockedMethod("ActivateApp", proxyContext);
			return ActivateApp_MethodProxy(xmlargs, proxyContext);
		case "DeactivateApp":
			isVoid = true;
			CheckBlockedMethod("DeactivateApp", proxyContext);
			DeactivateApp_MethodProxy(xmlargs, proxyContext);
			return null;
		case "CanCustomizeForms":
			isVoid = false;
			CheckBlockedMethod("CanCustomizeForms", proxyContext);
			return CanCustomizeForms_MethodProxy(xmlargs, proxyContext);
		case "GetPowerAppsFormDesignUrl":
			isVoid = false;
			CheckBlockedMethod("GetPowerAppsFormDesignUrl", proxyContext);
			return GetPowerAppsFormDesignUrl_MethodProxy(xmlargs, proxyContext);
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

	private static SPConnectorResult SetApp_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		return SPFormsCustomization.SetApp(text, text2);
	}

	private static SPConnectorResult ClearApp_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return SPFormsCustomization.ClearApp(text);
	}

	private static SPConnectorResult ActivateApp_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		AppRenderInfo val = argument.ConvertTo<AppRenderInfo>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = argument.ConvertTo<string>();
		return SPFormsCustomization.ActivateApp(text, val, text2, text3);
	}

	private static void DeactivateApp_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		SPFormsCustomization.DeactivateApp(text);
	}

	private static SPConnectorResult CanCustomizeForms_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return SPFormsCustomization.CanCustomizeForms(text);
	}

	private static SPConnectorResult GetPowerAppsFormDesignUrl_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPVisualizationAppTarget val = argument.ConvertTo<SPVisualizationAppTarget>();
		return SPFormsCustomization.GetPowerAppsFormDesignUrl(text, val);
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
		case "SetApp":
			isVoid = false;
			CheckBlockedMethod("SetApp", proxyContext);
			return SetApp_MethodProxy(xmlargs, proxyContext);
		case "ClearApp":
			isVoid = false;
			CheckBlockedMethod("ClearApp", proxyContext);
			return ClearApp_MethodProxy(xmlargs, proxyContext);
		case "ActivateApp":
			isVoid = false;
			CheckBlockedMethod("ActivateApp", proxyContext);
			return ActivateApp_MethodProxy(xmlargs, proxyContext);
		case "DeactivateApp":
			isVoid = true;
			CheckBlockedMethod("DeactivateApp", proxyContext);
			DeactivateApp_MethodProxy(xmlargs, proxyContext);
			return null;
		case "CanCustomizeForms":
			isVoid = false;
			CheckBlockedMethod("CanCustomizeForms", proxyContext);
			return CanCustomizeForms_MethodProxy(xmlargs, proxyContext);
		case "GetPowerAppsFormDesignUrl":
			isVoid = false;
			CheckBlockedMethod("GetPowerAppsFormDesignUrl", proxyContext);
			return GetPowerAppsFormDesignUrl_MethodProxy(xmlargs, proxyContext);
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
			Name = "ActivateApp",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ActivateApp",
			WildcardPath = false,
			ReturnType = typeof(SPConnectorResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appRenderInfo",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(AppRenderInfo),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = true,
			DefaultValue = null
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "additionalData",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = null
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "formsCacheInfo",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CanCustomizeForms",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CanCustomizeForms",
			WildcardPath = false,
			ReturnType = typeof(SPConnectorResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ClearApp",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ClearApp",
			WildcardPath = false,
			ReturnType = typeof(SPConnectorResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeactivateApp",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeactivateApp",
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
			Name = "listName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetPowerAppsFormDesignUrl",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetPowerAppsFormDesignUrl",
			WildcardPath = false,
			ReturnType = typeof(SPConnectorResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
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
		item = new MethodInformation
		{
			Name = "SetApp",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SetApp",
			WildcardPath = false,
			ReturnType = typeof(SPConnectorResult),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "listName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
