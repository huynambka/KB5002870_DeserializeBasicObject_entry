using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration;

[ServerStub(typeof(SPAppCatalog), TargetTypeId = "{79cdee9f-257e-423b-9e94-e6404659f7ea}")]
internal class SPAppCatalogServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{79cdee9f-257e-423b-9e94-e6404659f7ea}");

	protected override Type TargetType => typeof(SPAppCatalog);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.AppCatalog";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static IList<SPAppInstance> GetAppInstances_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		return SPAppCatalog.GetAppInstances(val);
	}

	private static SPAppInstance GetAppInstance_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return SPAppCatalog.GetAppInstance(val, guid);
	}

	private static IList<SPAppInstance> GetDeveloperSiteAppInstancesByIds_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPSite val = DataConverter.GetObject<SPSite>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid[] array = DataConverter.ToGuidArray(argument, proxyContext);
		return SPAppCatalog.GetDeveloperSiteAppInstancesByIds(val, array);
	}

	private static bool IsAppSideloadingEnabled_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPAppCatalog.IsAppSideloadingEnabled();
	}

	private static SPAppDetails GetAppDetails_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPAppInstance val2 = DataConverter.GetObject<SPAppInstance>(argument, proxyContext);
		return SPAppCatalog.GetAppDetails(val, val2);
	}

	private static string[] GetAppPermissionDescriptions_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPAppInstance val2 = DataConverter.GetObject<SPAppInstance>(argument, proxyContext);
		return SPAppCatalog.GetAppPermissionDescriptions(val, val2);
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
		case "GetAppInstances":
			isVoid = false;
			CheckBlockedMethod("GetAppInstances", proxyContext);
			return GetAppInstances_MethodProxy(xmlargs, proxyContext);
		case "GetAppInstance":
			isVoid = false;
			CheckBlockedMethod("GetAppInstance", proxyContext);
			return GetAppInstance_MethodProxy(xmlargs, proxyContext);
		case "GetDeveloperSiteAppInstancesByIds":
			isVoid = false;
			CheckBlockedMethod("GetDeveloperSiteAppInstancesByIds", proxyContext);
			return GetDeveloperSiteAppInstancesByIds_MethodProxy(xmlargs, proxyContext);
		case "IsAppSideloadingEnabled":
			isVoid = false;
			CheckBlockedMethod("IsAppSideloadingEnabled", proxyContext);
			return IsAppSideloadingEnabled_MethodProxy(xmlargs, proxyContext);
		case "GetAppDetails":
			isVoid = false;
			CheckBlockedMethod("GetAppDetails", proxyContext);
			return GetAppDetails_MethodProxy(xmlargs, proxyContext);
		case "GetAppPermissionDescriptions":
			isVoid = false;
			CheckBlockedMethod("GetAppPermissionDescriptions", proxyContext);
			return GetAppPermissionDescriptions_MethodProxy(xmlargs, proxyContext);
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

	private static IList<SPAppInstance> GetAppInstances_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		return SPAppCatalog.GetAppInstances(val);
	}

	private static SPAppInstance GetAppInstance_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid guid = argument.ConvertTo<Guid>();
		return SPAppCatalog.GetAppInstance(val, guid);
	}

	private static IList<SPAppInstance> GetDeveloperSiteAppInstancesByIds_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPSite val = argument.ConvertTo<SPSite>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid[] array = argument.ConvertTo<Guid[]>();
		return SPAppCatalog.GetDeveloperSiteAppInstancesByIds(val, array);
	}

	private static bool IsAppSideloadingEnabled_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPAppCatalog.IsAppSideloadingEnabled();
	}

	private static SPAppDetails GetAppDetails_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPAppInstance val2 = argument.ConvertTo<SPAppInstance>();
		return SPAppCatalog.GetAppDetails(val, val2);
	}

	private static string[] GetAppPermissionDescriptions_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPAppInstance val2 = argument.ConvertTo<SPAppInstance>();
		return SPAppCatalog.GetAppPermissionDescriptions(val, val2);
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
		case "GetAppInstances":
			isVoid = false;
			CheckBlockedMethod("GetAppInstances", proxyContext);
			return GetAppInstances_MethodProxy(xmlargs, proxyContext);
		case "GetAppInstance":
			isVoid = false;
			CheckBlockedMethod("GetAppInstance", proxyContext);
			return GetAppInstance_MethodProxy(xmlargs, proxyContext);
		case "GetDeveloperSiteAppInstancesByIds":
			isVoid = false;
			CheckBlockedMethod("GetDeveloperSiteAppInstancesByIds", proxyContext);
			return GetDeveloperSiteAppInstancesByIds_MethodProxy(xmlargs, proxyContext);
		case "IsAppSideloadingEnabled":
			isVoid = false;
			CheckBlockedMethod("IsAppSideloadingEnabled", proxyContext);
			return IsAppSideloadingEnabled_MethodProxy(xmlargs, proxyContext);
		case "GetAppDetails":
			isVoid = false;
			CheckBlockedMethod("GetAppDetails", proxyContext);
			return GetAppDetails_MethodProxy(xmlargs, proxyContext);
		case "GetAppPermissionDescriptions":
			isVoid = false;
			CheckBlockedMethod("GetAppPermissionDescriptions", proxyContext);
			return GetAppPermissionDescriptions_MethodProxy(xmlargs, proxyContext);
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
			Name = "GetAppDetails",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAppDetails",
			WildcardPath = false,
			ReturnType = typeof(SPAppDetails),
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
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appInstance",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPAppInstance),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetAppInstance",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAppInstance",
			WildcardPath = false,
			ReturnType = typeof(SPAppInstance),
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
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appInstanceId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetAppInstances",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAppInstances",
			WildcardPath = false,
			ReturnType = typeof(IList<SPAppInstance>),
			ReturnODataType = ODataType.Feed,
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
			Name = "GetAppPermissionDescriptions",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAppPermissionDescriptions",
			WildcardPath = false,
			ReturnType = typeof(string[]),
			ReturnODataType = ODataType.MultiValue,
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
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appInstance",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPAppInstance),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetDeveloperSiteAppInstancesByIds",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetDeveloperSiteAppInstancesByIds",
			WildcardPath = false,
			ReturnType = typeof(IList<SPAppInstance>),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "site",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPSite),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appInstanceIds",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid[]),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "IsAppSideloadingEnabled",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "IsAppSideloadingEnabled",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
	}
}
