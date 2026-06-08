using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ServerStub(typeof(DesignPackage), TargetTypeId = "{d21214d9-63f5-488b-a665-2b7f9abc1604}")]
internal class DesignPackageServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{d21214d9-63f5-488b-a665-2b7f9abc1604}");

	protected override Type TargetType => typeof(DesignPackage);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.DesignPackage";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight;

	private static void Install_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SPSite val = DataConverter.GetObject<SPSite>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		DesignPackageInfo val2 = DataConverter.GetObject<DesignPackageInfo>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		string text = DataConverter.ToString(argument, proxyContext);
		DesignPackage.Install(val, val2, text);
	}

	private static void UnInstall_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SPSite val = DataConverter.GetObject<SPSite>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		DesignPackageInfo val2 = DataConverter.GetObject<DesignPackageInfo>(argument, proxyContext);
		DesignPackage.UnInstall(val, val2);
	}

	private static void Apply_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SPSite val = DataConverter.GetObject<SPSite>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		DesignPackageInfo val2 = DataConverter.GetObject<DesignPackageInfo>(argument, proxyContext);
		DesignPackage.Apply(val, val2);
	}

	private static DesignPackageInfo ExportEnterprise_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SPSite val = DataConverter.GetObject<SPSite>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return DesignPackage.Export(val, flag);
	}

	private static DesignPackageInfo ExportSmallBusiness_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SPSite val = DataConverter.GetObject<SPSite>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return DesignPackage.Export(val, text, flag);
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
		case "Install":
			isVoid = true;
			CheckBlockedMethod("Install", proxyContext);
			Install_MethodProxy(xmlargs, proxyContext);
			return null;
		case "UnInstall":
			isVoid = true;
			CheckBlockedMethod("UnInstall", proxyContext);
			UnInstall_MethodProxy(xmlargs, proxyContext);
			return null;
		case "Apply":
			isVoid = true;
			CheckBlockedMethod("Apply", proxyContext);
			Apply_MethodProxy(xmlargs, proxyContext);
			return null;
		case "ExportEnterprise":
			isVoid = false;
			CheckBlockedMethod("ExportEnterprise", proxyContext);
			return ExportEnterprise_MethodProxy(xmlargs, proxyContext);
		case "ExportSmallBusiness":
			isVoid = false;
			CheckBlockedMethod("ExportSmallBusiness", proxyContext);
			return ExportSmallBusiness_MethodProxy(xmlargs, proxyContext);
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

	private static void Install_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SPSite val = argument.ConvertTo<SPSite>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		DesignPackageInfo val2 = argument.ConvertTo<DesignPackageInfo>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		string text = argument.ConvertTo<string>();
		DesignPackage.Install(val, val2, text);
	}

	private static void UnInstall_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SPSite val = argument.ConvertTo<SPSite>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		DesignPackageInfo val2 = argument.ConvertTo<DesignPackageInfo>();
		DesignPackage.UnInstall(val, val2);
	}

	private static void Apply_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SPSite val = argument.ConvertTo<SPSite>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		DesignPackageInfo val2 = argument.ConvertTo<DesignPackageInfo>();
		DesignPackage.Apply(val, val2);
	}

	private static DesignPackageInfo ExportEnterprise_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SPSite val = argument.ConvertTo<SPSite>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		return DesignPackage.Export(val, flag);
	}

	private static DesignPackageInfo ExportSmallBusiness_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SPSite val = argument.ConvertTo<SPSite>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		bool flag = argument.ConvertTo<bool>();
		return DesignPackage.Export(val, text, flag);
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
		case "Install":
			isVoid = true;
			CheckBlockedMethod("Install", proxyContext);
			Install_MethodProxy(xmlargs, proxyContext);
			return null;
		case "UnInstall":
			isVoid = true;
			CheckBlockedMethod("UnInstall", proxyContext);
			UnInstall_MethodProxy(xmlargs, proxyContext);
			return null;
		case "Apply":
			isVoid = true;
			CheckBlockedMethod("Apply", proxyContext);
			Apply_MethodProxy(xmlargs, proxyContext);
			return null;
		case "ExportEnterprise":
			isVoid = false;
			CheckBlockedMethod("ExportEnterprise", proxyContext);
			return ExportEnterprise_MethodProxy(xmlargs, proxyContext);
		case "ExportSmallBusiness":
			isVoid = false;
			CheckBlockedMethod("ExportSmallBusiness", proxyContext);
			return ExportSmallBusiness_MethodProxy(xmlargs, proxyContext);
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
			Name = "Apply",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "Apply",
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
			Name = "site",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPSite),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "info",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(DesignPackageInfo),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ExportEnterprise",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "Export",
			WildcardPath = false,
			ReturnType = typeof(DesignPackageInfo),
			ReturnODataType = ODataType.ComplexType,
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
			Name = "includeSearchConfiguration",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ExportSmallBusiness",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "Export",
			WildcardPath = false,
			ReturnType = typeof(DesignPackageInfo),
			ReturnODataType = ODataType.ComplexType,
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
			Name = "packageName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "includeSearchConfiguration",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "Install",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "Install",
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
			Name = "site",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPSite),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "info",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(DesignPackageInfo),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "path",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "UnInstall",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "UnInstall",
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
			Name = "site",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPSite),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "info",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(DesignPackageInfo),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
