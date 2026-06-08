using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ServerStub(typeof(SiteServicesAddins), TargetTypeId = "{31738358-baad-400c-9678-b5528c432ab5}")]
internal class SiteServicesAddinsServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{31738358-baad-400c-9678-b5528c432ab5}");

	protected override Type TargetType => typeof(SiteServicesAddins);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.SiteServicesAddins";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight;

	private static AddinSettings GetSettings_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return SiteServicesAddins.GetSettings(guid);
	}

	private static void SetSettings_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		AddinSettings settings = DataConverter.GetObject<AddinSettings>(argument, proxyContext);
		SiteServicesAddins.SetSettings(settings);
	}

	private static void DeleteSettings_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		SiteServicesAddins.DeleteSettings(guid);
	}

	private static AddinPlugin GetPlugin_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return SiteServicesAddins.GetPlugin(text);
	}

	private static void SetPlugin_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		AddinPlugin plugin = DataConverter.GetObject<AddinPlugin>(argument, proxyContext);
		SiteServicesAddins.SetPlugin(plugin);
	}

	private static void DeletePlugin_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		SiteServicesAddins.DeletePlugin(text);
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
		case "GetSettings":
			isVoid = false;
			CheckBlockedMethod("GetSettings", proxyContext);
			return GetSettings_MethodProxy(xmlargs, proxyContext);
		case "SetSettings":
			isVoid = true;
			CheckBlockedMethod("SetSettings", proxyContext);
			SetSettings_MethodProxy(xmlargs, proxyContext);
			return null;
		case "DeleteSettings":
			isVoid = true;
			CheckBlockedMethod("DeleteSettings", proxyContext);
			DeleteSettings_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetPlugin":
			isVoid = false;
			CheckBlockedMethod("GetPlugin", proxyContext);
			return GetPlugin_MethodProxy(xmlargs, proxyContext);
		case "SetPlugin":
			isVoid = true;
			CheckBlockedMethod("SetPlugin", proxyContext);
			SetPlugin_MethodProxy(xmlargs, proxyContext);
			return null;
		case "DeletePlugin":
			isVoid = true;
			CheckBlockedMethod("DeletePlugin", proxyContext);
			DeletePlugin_MethodProxy(xmlargs, proxyContext);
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

	private static AddinSettings GetSettings_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return SiteServicesAddins.GetSettings(guid);
	}

	private static void SetSettings_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		AddinSettings settings = argument.ConvertTo<AddinSettings>();
		SiteServicesAddins.SetSettings(settings);
	}

	private static void DeleteSettings_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		SiteServicesAddins.DeleteSettings(guid);
	}

	private static AddinPlugin GetPlugin_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return SiteServicesAddins.GetPlugin(text);
	}

	private static void SetPlugin_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		AddinPlugin plugin = argument.ConvertTo<AddinPlugin>();
		SiteServicesAddins.SetPlugin(plugin);
	}

	private static void DeletePlugin_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		SiteServicesAddins.DeletePlugin(text);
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
		case "GetSettings":
			isVoid = false;
			CheckBlockedMethod("GetSettings", proxyContext);
			return GetSettings_MethodProxy(xmlargs, proxyContext);
		case "SetSettings":
			isVoid = true;
			CheckBlockedMethod("SetSettings", proxyContext);
			SetSettings_MethodProxy(xmlargs, proxyContext);
			return null;
		case "DeleteSettings":
			isVoid = true;
			CheckBlockedMethod("DeleteSettings", proxyContext);
			DeleteSettings_MethodProxy(xmlargs, proxyContext);
			return null;
		case "GetPlugin":
			isVoid = false;
			CheckBlockedMethod("GetPlugin", proxyContext);
			return GetPlugin_MethodProxy(xmlargs, proxyContext);
		case "SetPlugin":
			isVoid = true;
			CheckBlockedMethod("SetPlugin", proxyContext);
			SetPlugin_MethodProxy(xmlargs, proxyContext);
			return null;
		case "DeletePlugin":
			isVoid = true;
			CheckBlockedMethod("DeletePlugin", proxyContext);
			DeletePlugin_MethodProxy(xmlargs, proxyContext);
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
		MethodInformation item = new MethodInformation
		{
			Name = "DeletePlugin",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "DeletePlugin",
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
			Name = "pluginName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeleteSettings",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "DeleteSettings",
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
			Name = "addinId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetPlugin",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetPlugin",
			WildcardPath = false,
			ReturnType = typeof(AddinPlugin),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "pluginName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetSettings",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetSettings",
			WildcardPath = false,
			ReturnType = typeof(AddinSettings),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "addinId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SetPlugin",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "SetPlugin",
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
			Name = "plugin",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(AddinPlugin),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SetSettings",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "SetSettings",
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
			Name = "addin",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(AddinSettings),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
