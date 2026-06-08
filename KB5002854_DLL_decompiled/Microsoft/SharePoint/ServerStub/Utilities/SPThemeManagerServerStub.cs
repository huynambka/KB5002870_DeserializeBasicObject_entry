using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub.Utilities;

[ServerStub(typeof(SPThemeManager), TargetTypeId = "{cc9abb80-550e-4bc4-9195-2272fdcc0c55}")]
internal class SPThemeManagerServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{cc9abb80-550e-4bc4-9195-2272fdcc0c55}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPThemeManager);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Utilities.ThemeManager";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static bool AddTenantTheme_MethodProxy(SPThemeManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return target.AddTenantTheme(text, text2);
	}

	private static bool UpdateTenantTheme_MethodProxy(SPThemeManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return target.UpdateTenantTheme(text, text2);
	}

	private static bool SetHideDefaultThemes_MethodProxy(SPThemeManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool hideDefaultThemes = DataConverter.ToBoolean(argument, proxyContext);
		return target.SetHideDefaultThemes(hideDefaultThemes);
	}

	private static bool GetHideDefaultThemes_MethodProxy(SPThemeManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetHideDefaultThemes();
	}

	private static ThemingOptions GetTenantThemingOptions_MethodProxy(SPThemeManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetTenantThemingOptions();
	}

	private static JsonTheme[] GetAvailableThemes_MethodProxy(SPThemeManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.GetAvailableThemes();
	}

	private static JsonTheme GetTenantTheme_MethodProxy(SPThemeManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetTenantTheme(text);
	}

	private static void DeleteTenantTheme_MethodProxy(SPThemeManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		target.DeleteTenantTheme(text);
	}

	private static string ApplyTheme_MethodProxy(SPThemeManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return target.ApplyTheme(text, text2);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPThemeManager val = (SPThemeManager)((target is SPThemeManager) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "AddTenantTheme":
			isVoid = false;
			CheckBlockedMethod("AddTenantTheme", proxyContext);
			return AddTenantTheme_MethodProxy(val, xmlargs, proxyContext);
		case "UpdateTenantTheme":
			isVoid = false;
			CheckBlockedMethod("UpdateTenantTheme", proxyContext);
			return UpdateTenantTheme_MethodProxy(val, xmlargs, proxyContext);
		case "SetHideDefaultThemes":
			isVoid = false;
			CheckBlockedMethod("SetHideDefaultThemes", proxyContext);
			return SetHideDefaultThemes_MethodProxy(val, xmlargs, proxyContext);
		case "GetHideDefaultThemes":
			isVoid = false;
			CheckBlockedMethod("GetHideDefaultThemes", proxyContext);
			return GetHideDefaultThemes_MethodProxy(val, xmlargs, proxyContext);
		case "GetTenantThemingOptions":
			isVoid = false;
			CheckBlockedMethod("GetTenantThemingOptions", proxyContext);
			return GetTenantThemingOptions_MethodProxy(val, xmlargs, proxyContext);
		case "GetAvailableThemes":
			isVoid = false;
			CheckBlockedMethod("GetAvailableThemes", proxyContext);
			return GetAvailableThemes_MethodProxy(val, xmlargs, proxyContext);
		case "GetTenantTheme":
			isVoid = false;
			CheckBlockedMethod("GetTenantTheme", proxyContext);
			return GetTenantTheme_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteTenantTheme":
			isVoid = true;
			CheckBlockedMethod("DeleteTenantTheme", proxyContext);
			DeleteTenantTheme_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ApplyTheme":
			isVoid = false;
			CheckBlockedMethod("ApplyTheme", proxyContext);
			return ApplyTheme_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override object GetStaticProperty(string propName, ProxyContext proxyContext)
	{
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		propName = GetMemberName(propName, proxyContext);
		string text;
		if ((text = propName) != null && text == "ContextThemeManager")
		{
			CheckBlockedGetProperty("ContextThemeManager", proxyContext);
			return SPThemeManager.ContextThemeManager;
		}
		throw new ArgumentOutOfRangeException(propName);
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

	private static bool AddTenantTheme_MethodProxy(SPThemeManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		return target.AddTenantTheme(text, text2);
	}

	private static bool UpdateTenantTheme_MethodProxy(SPThemeManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		return target.UpdateTenantTheme(text, text2);
	}

	private static bool SetHideDefaultThemes_MethodProxy(SPThemeManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		bool hideDefaultThemes = argument.ConvertTo<bool>();
		return target.SetHideDefaultThemes(hideDefaultThemes);
	}

	private static bool GetHideDefaultThemes_MethodProxy(SPThemeManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetHideDefaultThemes();
	}

	private static ThemingOptions GetTenantThemingOptions_MethodProxy(SPThemeManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetTenantThemingOptions();
	}

	private static JsonTheme[] GetAvailableThemes_MethodProxy(SPThemeManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.GetAvailableThemes();
	}

	private static JsonTheme GetTenantTheme_MethodProxy(SPThemeManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetTenantTheme(text);
	}

	private static void DeleteTenantTheme_MethodProxy(SPThemeManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		target.DeleteTenantTheme(text);
	}

	private static string ApplyTheme_MethodProxy(SPThemeManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		return target.ApplyTheme(text, text2);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPThemeManager val = (SPThemeManager)((target is SPThemeManager) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "AddTenantTheme":
			isVoid = false;
			CheckBlockedMethod("AddTenantTheme", proxyContext);
			return AddTenantTheme_MethodProxy(val, xmlargs, proxyContext);
		case "UpdateTenantTheme":
			isVoid = false;
			CheckBlockedMethod("UpdateTenantTheme", proxyContext);
			return UpdateTenantTheme_MethodProxy(val, xmlargs, proxyContext);
		case "SetHideDefaultThemes":
			isVoid = false;
			CheckBlockedMethod("SetHideDefaultThemes", proxyContext);
			return SetHideDefaultThemes_MethodProxy(val, xmlargs, proxyContext);
		case "GetHideDefaultThemes":
			isVoid = false;
			CheckBlockedMethod("GetHideDefaultThemes", proxyContext);
			return GetHideDefaultThemes_MethodProxy(val, xmlargs, proxyContext);
		case "GetTenantThemingOptions":
			isVoid = false;
			CheckBlockedMethod("GetTenantThemingOptions", proxyContext);
			return GetTenantThemingOptions_MethodProxy(val, xmlargs, proxyContext);
		case "GetAvailableThemes":
			isVoid = false;
			CheckBlockedMethod("GetAvailableThemes", proxyContext);
			return GetAvailableThemes_MethodProxy(val, xmlargs, proxyContext);
		case "GetTenantTheme":
			isVoid = false;
			CheckBlockedMethod("GetTenantTheme", proxyContext);
			return GetTenantTheme_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteTenantTheme":
			isVoid = true;
			CheckBlockedMethod("DeleteTenantTheme", proxyContext);
			DeleteTenantTheme_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "ApplyTheme":
			isVoid = false;
			CheckBlockedMethod("ApplyTheme", proxyContext);
			return ApplyTheme_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
			Name = "AddTenantTheme",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "AddTenantTheme",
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
			Name = "name",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "themeJson",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ApplyTheme",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "ApplyTheme",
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
			Name = "name",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "themeJson",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeleteTenantTheme",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "DeleteTenantTheme",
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
			Name = "name",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetAvailableThemes",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetAvailableThemes",
			WildcardPath = false,
			ReturnType = typeof(JsonTheme[]),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		yield return new MethodInformation
		{
			Name = "GetHideDefaultThemes",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetHideDefaultThemes",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item = new MethodInformation
		{
			Name = "GetTenantTheme",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetTenantTheme",
			WildcardPath = false,
			ReturnType = typeof(JsonTheme),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "name",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "GetTenantThemingOptions",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetTenantThemingOptions",
			WildcardPath = false,
			ReturnType = typeof(ThemingOptions),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item = new MethodInformation
		{
			Name = "SetHideDefaultThemes",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "SetHideDefaultThemes",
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
			Name = "hideDefaultThemes",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UpdateTenantTheme",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "UpdateTenantTheme",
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
			Name = "name",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "themeJson",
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
			Name = "ContextThemeManager",
			IsStatic = true,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPThemeManager),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ContextThemeManager",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
