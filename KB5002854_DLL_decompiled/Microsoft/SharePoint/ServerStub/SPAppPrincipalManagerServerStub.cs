using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPAppPrincipalManager), TargetTypeId = "{1daee121-93ea-40e6-aad2-15252287f09a}")]
internal class SPAppPrincipalManagerServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{1daee121-93ea-40e6-aad2-15252287f09a}");

	protected override Type TargetType => typeof(SPAppPrincipalManager);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.AppPrincipalManager";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework;

	private static SPAppPrincipal LookupAppPrincipal_MethodProxy(SPAppPrincipalManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppPrincipalIdentityProvider val = DataConverter.GetObject<SPAppPrincipalIdentityProvider>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPAppPrincipalName val2 = DataConverter.GetObject<SPAppPrincipalName>(argument, proxyContext);
		return target.LookupAppPrincipal(val, val2);
	}

	private static void DeleteAppPrincipal_MethodProxy(SPAppPrincipalManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppPrincipal val = DataConverter.GetObject<SPAppPrincipal>(argument, proxyContext);
		target.DeleteAppPrincipal(val);
	}

	private static void AddAppPrincipalCredential_MethodProxy(SPAppPrincipalManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppPrincipal val = DataConverter.GetObject<SPAppPrincipal>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPAppPrincipalCredential val2 = DataConverter.GetObject<SPAppPrincipalCredential>(argument, proxyContext);
		target.AddAppPrincipalCredential(val, val2);
	}

	private static SPAppPrincipal CreateAppPrincipal_MethodProxy(SPAppPrincipalManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPExternalAppPrincipalCreationParameters_Client val = DataConverter.GetObject<SPExternalAppPrincipalCreationParameters_Client>(argument, proxyContext);
		return target.CreateAppPrincipal_Client(val);
	}

	private static SPAppPrincipalConfiguration_Client GetAppPrincipalConfiguration_MethodProxy(SPAppPrincipalManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppPrincipal val = DataConverter.GetObject<SPAppPrincipal>(argument, proxyContext);
		return target.GetAppPrincipalConfiguration_Client(val);
	}

	private static void SetAppPrincipalConfiguration_MethodProxy(SPAppPrincipalManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppPrincipalConfiguration_Client appPrincipalConfiguration_Client = DataConverter.GetObject<SPAppPrincipalConfiguration_Client>(argument, proxyContext);
		target.SetAppPrincipalConfiguration_Client(appPrincipalConfiguration_Client);
	}

	private static IEnumerable<SPAppPrincipalCredentialReference_Client> GetAppPrincipalCredentials_MethodProxy(SPAppPrincipalManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppPrincipal val = DataConverter.GetObject<SPAppPrincipal>(argument, proxyContext);
		return target.GetAppPrincipalCredentials_Client(val);
	}

	private static void DeleteAppPrincipalCredential_MethodProxy(SPAppPrincipalManager target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppPrincipalCredentialReference_Client val = DataConverter.GetObject<SPAppPrincipalCredentialReference_Client>(argument, proxyContext);
		target.DeleteAppPrincipalCredential_Client(val);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAppPrincipalManager val = (SPAppPrincipalManager)((target is SPAppPrincipalManager) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "LookupAppPrincipal":
			isVoid = false;
			CheckBlockedMethod("LookupAppPrincipal", proxyContext);
			return LookupAppPrincipal_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteAppPrincipal":
			isVoid = true;
			CheckBlockedMethod("DeleteAppPrincipal", proxyContext);
			DeleteAppPrincipal_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "AddAppPrincipalCredential":
			isVoid = true;
			CheckBlockedMethod("AddAppPrincipalCredential", proxyContext);
			AddAppPrincipalCredential_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CreateAppPrincipal":
			isVoid = false;
			CheckBlockedMethod("CreateAppPrincipal", proxyContext);
			return CreateAppPrincipal_MethodProxy(val, xmlargs, proxyContext);
		case "GetAppPrincipalConfiguration":
			isVoid = false;
			CheckBlockedMethod("GetAppPrincipalConfiguration", proxyContext);
			return GetAppPrincipalConfiguration_MethodProxy(val, xmlargs, proxyContext);
		case "SetAppPrincipalConfiguration":
			isVoid = true;
			CheckBlockedMethod("SetAppPrincipalConfiguration", proxyContext);
			SetAppPrincipalConfiguration_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetAppPrincipalCredentials":
			isVoid = false;
			CheckBlockedMethod("GetAppPrincipalCredentials", proxyContext);
			return GetAppPrincipalCredentials_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteAppPrincipalCredential":
			isVoid = true;
			CheckBlockedMethod("DeleteAppPrincipalCredential", proxyContext);
			DeleteAppPrincipalCredential_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static SPAppPrincipalManager GetManager_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		return SPAppPrincipalManager.GetManager_Client(val);
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetManager")
		{
			isVoid = false;
			CheckBlockedMethod("GetManager", proxyContext);
			return GetManager_MethodProxy(xmlargs, proxyContext);
		}
		throw new ArgumentOutOfRangeException(methodName);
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

	private static SPAppPrincipal LookupAppPrincipal_MethodProxy(SPAppPrincipalManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppPrincipalIdentityProvider val = argument.ConvertTo<SPAppPrincipalIdentityProvider>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPAppPrincipalName val2 = argument.ConvertTo<SPAppPrincipalName>();
		return target.LookupAppPrincipal(val, val2);
	}

	private static void DeleteAppPrincipal_MethodProxy(SPAppPrincipalManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppPrincipal val = argument.ConvertTo<SPAppPrincipal>();
		target.DeleteAppPrincipal(val);
	}

	private static void AddAppPrincipalCredential_MethodProxy(SPAppPrincipalManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppPrincipal val = argument.ConvertTo<SPAppPrincipal>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPAppPrincipalCredential val2 = argument.ConvertTo<SPAppPrincipalCredential>();
		target.AddAppPrincipalCredential(val, val2);
	}

	private static SPAppPrincipal CreateAppPrincipal_MethodProxy(SPAppPrincipalManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPExternalAppPrincipalCreationParameters_Client val = argument.ConvertTo<SPExternalAppPrincipalCreationParameters_Client>();
		return target.CreateAppPrincipal_Client(val);
	}

	private static SPAppPrincipalConfiguration_Client GetAppPrincipalConfiguration_MethodProxy(SPAppPrincipalManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppPrincipal val = argument.ConvertTo<SPAppPrincipal>();
		return target.GetAppPrincipalConfiguration_Client(val);
	}

	private static void SetAppPrincipalConfiguration_MethodProxy(SPAppPrincipalManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppPrincipalConfiguration_Client appPrincipalConfiguration_Client = argument.ConvertTo<SPAppPrincipalConfiguration_Client>();
		target.SetAppPrincipalConfiguration_Client(appPrincipalConfiguration_Client);
	}

	private static IEnumerable<SPAppPrincipalCredentialReference_Client> GetAppPrincipalCredentials_MethodProxy(SPAppPrincipalManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppPrincipal val = argument.ConvertTo<SPAppPrincipal>();
		return target.GetAppPrincipalCredentials_Client(val);
	}

	private static void DeleteAppPrincipalCredential_MethodProxy(SPAppPrincipalManager target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPAppPrincipalCredentialReference_Client val = argument.ConvertTo<SPAppPrincipalCredentialReference_Client>();
		target.DeleteAppPrincipalCredential_Client(val);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPAppPrincipalManager val = (SPAppPrincipalManager)((target is SPAppPrincipalManager) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "LookupAppPrincipal":
			isVoid = false;
			CheckBlockedMethod("LookupAppPrincipal", proxyContext);
			return LookupAppPrincipal_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteAppPrincipal":
			isVoid = true;
			CheckBlockedMethod("DeleteAppPrincipal", proxyContext);
			DeleteAppPrincipal_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "AddAppPrincipalCredential":
			isVoid = true;
			CheckBlockedMethod("AddAppPrincipalCredential", proxyContext);
			AddAppPrincipalCredential_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "CreateAppPrincipal":
			isVoid = false;
			CheckBlockedMethod("CreateAppPrincipal", proxyContext);
			return CreateAppPrincipal_MethodProxy(val, xmlargs, proxyContext);
		case "GetAppPrincipalConfiguration":
			isVoid = false;
			CheckBlockedMethod("GetAppPrincipalConfiguration", proxyContext);
			return GetAppPrincipalConfiguration_MethodProxy(val, xmlargs, proxyContext);
		case "SetAppPrincipalConfiguration":
			isVoid = true;
			CheckBlockedMethod("SetAppPrincipalConfiguration", proxyContext);
			SetAppPrincipalConfiguration_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetAppPrincipalCredentials":
			isVoid = false;
			CheckBlockedMethod("GetAppPrincipalCredentials", proxyContext);
			return GetAppPrincipalCredentials_MethodProxy(val, xmlargs, proxyContext);
		case "DeleteAppPrincipalCredential":
			isVoid = true;
			CheckBlockedMethod("DeleteAppPrincipalCredential", proxyContext);
			DeleteAppPrincipalCredential_MethodProxy(val, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static SPAppPrincipalManager GetManager_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		return SPAppPrincipalManager.GetManager_Client(val);
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetManager")
		{
			isVoid = false;
			CheckBlockedMethod("GetManager", proxyContext);
			return GetManager_MethodProxy(xmlargs, proxyContext);
		}
		throw new ArgumentOutOfRangeException(methodName);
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
			Name = "AddAppPrincipalCredential",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "AddAppPrincipalCredential",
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
			Name = "appPrincipal",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPAppPrincipal),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "credential",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPAppPrincipalCredential),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateAppPrincipal",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateAppPrincipal_Client",
			WildcardPath = false,
			ReturnType = typeof(SPAppPrincipal),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "parameters",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPExternalAppPrincipalCreationParameters_Client),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeleteAppPrincipal",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteAppPrincipal",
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
			Name = "appPrincipal",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPAppPrincipal),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeleteAppPrincipalCredential",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteAppPrincipalCredential_Client",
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
			Name = "credentialReference",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPAppPrincipalCredentialReference_Client),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetAppPrincipalConfiguration",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAppPrincipalConfiguration_Client",
			WildcardPath = false,
			ReturnType = typeof(SPAppPrincipalConfiguration_Client),
			ReturnODataType = ODataType.ComplexType,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appPrincipal",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPAppPrincipal),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetAppPrincipalCredentials",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAppPrincipalCredentials_Client",
			WildcardPath = false,
			ReturnType = typeof(IEnumerable<SPAppPrincipalCredentialReference_Client>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appPrincipal",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPAppPrincipal),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetManager",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetManager_Client",
			WildcardPath = false,
			ReturnType = typeof(SPAppPrincipalManager),
			ReturnODataType = ODataType.Entity,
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
			Name = "LookupAppPrincipal",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "LookupAppPrincipal",
			WildcardPath = false,
			ReturnType = typeof(SPAppPrincipal),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "identityProvider",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPAppPrincipalIdentityProvider),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appPrincipalName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPAppPrincipalName),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SetAppPrincipalConfiguration",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SetAppPrincipalConfiguration_Client",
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
			Name = "appPrincipalConfiguration",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPAppPrincipalConfiguration_Client),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
