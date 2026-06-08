using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(TenantAppUtility), TargetTypeId = "{a7e15a67-957e-459b-8903-e1e42fa52ab1}")]
internal class TenantAppUtilityServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{a7e15a67-957e-459b-8903-e1e42fa52ab1}");

	protected override Type TargetType => typeof(TenantAppUtility);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.TenantAppUtility";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static List<SPTenantAppInformation> GetTenantAppInformationCollection_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return TenantAppUtility.GetTenantAppInformationCollection(val, num);
	}

	private static SPAppIcon GetAppIcon_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		byte[] array = DataConverter.ToByteArray(argument, proxyContext);
		return TenantAppUtility.GetAppIcon(val, guid, array);
	}

	private static SPTenantAppInstance GetTenantAppInstance_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return TenantAppUtility.GetTenantAppInstance(val, guid);
	}

	private static SPAppDetails GetAppDetails_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPTenantAppInstance val2 = DataConverter.GetObject<SPTenantAppInstance>(argument, proxyContext);
		return TenantAppUtility.GetAppDetails(val, val2);
	}

	private static string[] GetAppPermissionDescriptions_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPTenantAppInstance val2 = DataConverter.GetObject<SPTenantAppInstance>(argument, proxyContext);
		return TenantAppUtility.GetAppPermissionDescriptions(val, val2);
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
		case "GetTenantAppInformationCollection":
			isVoid = false;
			CheckBlockedMethod("GetTenantAppInformationCollection", proxyContext);
			return GetTenantAppInformationCollection_MethodProxy(xmlargs, proxyContext);
		case "GetAppIcon":
			isVoid = false;
			CheckBlockedMethod("GetAppIcon", proxyContext);
			return GetAppIcon_MethodProxy(xmlargs, proxyContext);
		case "GetTenantAppInstance":
			isVoid = false;
			CheckBlockedMethod("GetTenantAppInstance", proxyContext);
			return GetTenantAppInstance_MethodProxy(xmlargs, proxyContext);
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

	private static List<SPTenantAppInformation> GetTenantAppInformationCollection_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		return TenantAppUtility.GetTenantAppInformationCollection(val, num);
	}

	private static SPAppIcon GetAppIcon_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		byte[] array = argument.ConvertTo<byte[]>();
		return TenantAppUtility.GetAppIcon(val, guid, array);
	}

	private static SPTenantAppInstance GetTenantAppInstance_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		Guid guid = argument.ConvertTo<Guid>();
		return TenantAppUtility.GetTenantAppInstance(val, guid);
	}

	private static SPAppDetails GetAppDetails_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPTenantAppInstance val2 = argument.ConvertTo<SPTenantAppInstance>();
		return TenantAppUtility.GetAppDetails(val, val2);
	}

	private static string[] GetAppPermissionDescriptions_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPTenantAppInstance val2 = argument.ConvertTo<SPTenantAppInstance>();
		return TenantAppUtility.GetAppPermissionDescriptions(val, val2);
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
		case "GetTenantAppInformationCollection":
			isVoid = false;
			CheckBlockedMethod("GetTenantAppInformationCollection", proxyContext);
			return GetTenantAppInformationCollection_MethodProxy(xmlargs, proxyContext);
		case "GetAppIcon":
			isVoid = false;
			CheckBlockedMethod("GetAppIcon", proxyContext);
			return GetAppIcon_MethodProxy(xmlargs, proxyContext);
		case "GetTenantAppInstance":
			isVoid = false;
			CheckBlockedMethod("GetTenantAppInstance", proxyContext);
			return GetTenantAppInstance_MethodProxy(xmlargs, proxyContext);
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
			Name = "tenantAppInstance",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPTenantAppInstance),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetAppIcon",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAppIcon",
			WildcardPath = false,
			ReturnType = typeof(SPAppIcon),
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
		item.Parameters.Add(new ParameterInformation
		{
			Name = "packageFingerprint",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(byte[]),
			ParameterODataType = ODataType.Primitive,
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
			Name = "tenantAppInstance",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPTenantAppInstance),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetTenantAppInformationCollection",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetTenantAppInformationCollection",
			WildcardPath = false,
			ReturnType = typeof(List<SPTenantAppInformation>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = true,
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
			Name = "lcid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetTenantAppInstance",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetTenantAppInstance",
			WildcardPath = false,
			ReturnType = typeof(SPTenantAppInstance),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = true,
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
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
