using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(ServerSettings), TargetTypeId = "{adfa7b3e-a27c-4288-9b6c-a8ea51bf082d}")]
internal class ServerSettingsServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{adfa7b3e-a27c-4288-9b6c-a8ea51bf082d}");

	protected override Type TargetType => typeof(ServerSettings);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.ServerSettings";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static ReadOnlyCollection<AlternateUrl> GetAlternateUrls_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return ServerSettings.GetAlternateUrls();
	}

	private static Collection<string> GetBlockedFileExtensions_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return ServerSettings.GetBlockedFileExtensions();
	}

	private static SPLanguage[] GetGlobalInstalledLanguages_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return ServerSettings.GetGlobalInstalledLanguages(num);
	}

	private static bool IsSharePointOnline_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return ServerSettings.IsSharePointOnline();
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
		case "GetAlternateUrls":
			isVoid = false;
			CheckBlockedMethod("GetAlternateUrls", proxyContext);
			return GetAlternateUrls_MethodProxy(xmlargs, proxyContext);
		case "GetBlockedFileExtensions":
			isVoid = false;
			CheckBlockedMethod("GetBlockedFileExtensions", proxyContext);
			return GetBlockedFileExtensions_MethodProxy(xmlargs, proxyContext);
		case "GetGlobalInstalledLanguages":
			isVoid = false;
			CheckBlockedMethod("GetGlobalInstalledLanguages", proxyContext);
			return GetGlobalInstalledLanguages_MethodProxy(xmlargs, proxyContext);
		case "IsSharePointOnline":
			isVoid = false;
			CheckBlockedMethod("IsSharePointOnline", proxyContext);
			return IsSharePointOnline_MethodProxy(xmlargs, proxyContext);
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

	private static ReadOnlyCollection<AlternateUrl> GetAlternateUrls_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return ServerSettings.GetAlternateUrls();
	}

	private static Collection<string> GetBlockedFileExtensions_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return ServerSettings.GetBlockedFileExtensions();
	}

	private static SPLanguage[] GetGlobalInstalledLanguages_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		return ServerSettings.GetGlobalInstalledLanguages(num);
	}

	private static bool IsSharePointOnline_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return ServerSettings.IsSharePointOnline();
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
		case "GetAlternateUrls":
			isVoid = false;
			CheckBlockedMethod("GetAlternateUrls", proxyContext);
			return GetAlternateUrls_MethodProxy(xmlargs, proxyContext);
		case "GetBlockedFileExtensions":
			isVoid = false;
			CheckBlockedMethod("GetBlockedFileExtensions", proxyContext);
			return GetBlockedFileExtensions_MethodProxy(xmlargs, proxyContext);
		case "GetGlobalInstalledLanguages":
			isVoid = false;
			CheckBlockedMethod("GetGlobalInstalledLanguages", proxyContext);
			return GetGlobalInstalledLanguages_MethodProxy(xmlargs, proxyContext);
		case "IsSharePointOnline":
			isVoid = false;
			CheckBlockedMethod("IsSharePointOnline", proxyContext);
			return IsSharePointOnline_MethodProxy(xmlargs, proxyContext);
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
			Name = "GetAlternateUrls",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetAlternateUrls",
			WildcardPath = false,
			ReturnType = typeof(ReadOnlyCollection<AlternateUrl>),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "GetBlockedFileExtensions",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetBlockedFileExtensions",
			WildcardPath = false,
			ReturnType = typeof(Collection<string>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		MethodInformation item = new MethodInformation
		{
			Name = "GetGlobalInstalledLanguages",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetGlobalInstalledLanguages",
			WildcardPath = false,
			ReturnType = typeof(SPLanguage[]),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "compatibilityLevel",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "IsSharePointOnline",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "IsSharePointOnline",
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
