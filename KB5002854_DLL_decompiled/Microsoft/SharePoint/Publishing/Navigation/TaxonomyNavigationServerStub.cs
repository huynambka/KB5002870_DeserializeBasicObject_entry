using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ServerStub(typeof(TaxonomyNavigation), TargetTypeId = "{f3724139-55ed-4c05-8576-2c3830831c10}")]
internal class TaxonomyNavigationServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{f3724139-55ed-4c05-8576-2c3830831c10}");

	protected override Type TargetType => typeof(TaxonomyNavigation);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.Navigation.TaxonomyNavigation";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight;

	private static WebNavigationSettings GetWebNavigationSettings_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		return TaxonomyNavigation.GetWebNavigationSettings(val);
	}

	private static NavigationTermSet GetTermSetForWeb_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return TaxonomyNavigation.GetTermSetForWeb(val, text, flag);
	}

	private static bool SetCrawlAsFriendlyUrlPage_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		NavigationTerm val = DataConverter.GetObject<NavigationTerm>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		return TaxonomyNavigation.SetCrawlAsFriendlyUrlPage(val, flag);
	}

	private static int GetNavigationLcidForWeb_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		return TaxonomyNavigation.GetNavigationLcidForWeb(val);
	}

	private static void FlushSiteFromCache_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SPSite val = DataConverter.GetObject<SPSite>(argument, proxyContext);
		TaxonomyNavigation.FlushSiteFromCache(val);
	}

	private static void FlushWebFromCache_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		TaxonomyNavigation.FlushWebFromCache(val);
	}

	private static void FlushTermSetFromCache_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = DataConverter.GetObject<SPWeb>(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		Guid guid2 = DataConverter.ToGuid(argument, proxyContext);
		TaxonomyNavigation.FlushTermSetFromCache(val, guid, guid2);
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
		case "GetWebNavigationSettings":
			isVoid = false;
			CheckBlockedMethod("GetWebNavigationSettings", proxyContext);
			return GetWebNavigationSettings_MethodProxy(xmlargs, proxyContext);
		case "GetTermSetForWeb":
			isVoid = false;
			CheckBlockedMethod("GetTermSetForWeb", proxyContext);
			return GetTermSetForWeb_MethodProxy(xmlargs, proxyContext);
		case "SetCrawlAsFriendlyUrlPage":
			isVoid = false;
			CheckBlockedMethod("SetCrawlAsFriendlyUrlPage", proxyContext);
			return SetCrawlAsFriendlyUrlPage_MethodProxy(xmlargs, proxyContext);
		case "GetNavigationLcidForWeb":
			isVoid = false;
			CheckBlockedMethod("GetNavigationLcidForWeb", proxyContext);
			return GetNavigationLcidForWeb_MethodProxy(xmlargs, proxyContext);
		case "FlushSiteFromCache":
			isVoid = true;
			CheckBlockedMethod("FlushSiteFromCache", proxyContext);
			FlushSiteFromCache_MethodProxy(xmlargs, proxyContext);
			return null;
		case "FlushWebFromCache":
			isVoid = true;
			CheckBlockedMethod("FlushWebFromCache", proxyContext);
			FlushWebFromCache_MethodProxy(xmlargs, proxyContext);
			return null;
		case "FlushTermSetFromCache":
			isVoid = true;
			CheckBlockedMethod("FlushTermSetFromCache", proxyContext);
			FlushTermSetFromCache_MethodProxy(xmlargs, proxyContext);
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

	private static WebNavigationSettings GetWebNavigationSettings_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		return TaxonomyNavigation.GetWebNavigationSettings(val);
	}

	private static NavigationTermSet GetTermSetForWeb_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		bool flag = argument.ConvertTo<bool>();
		return TaxonomyNavigation.GetTermSetForWeb(val, text, flag);
	}

	private static bool SetCrawlAsFriendlyUrlPage_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		NavigationTerm val = argument.ConvertTo<NavigationTerm>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		return TaxonomyNavigation.SetCrawlAsFriendlyUrlPage(val, flag);
	}

	private static int GetNavigationLcidForWeb_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		return TaxonomyNavigation.GetNavigationLcidForWeb(val);
	}

	private static void FlushSiteFromCache_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SPSite val = argument.ConvertTo<SPSite>();
		TaxonomyNavigation.FlushSiteFromCache(val);
	}

	private static void FlushWebFromCache_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		TaxonomyNavigation.FlushWebFromCache(val);
	}

	private static void FlushTermSetFromCache_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SPWeb val = argument.ConvertTo<SPWeb>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		Guid guid = argument.ConvertTo<Guid>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		Guid guid2 = argument.ConvertTo<Guid>();
		TaxonomyNavigation.FlushTermSetFromCache(val, guid, guid2);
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
		case "GetWebNavigationSettings":
			isVoid = false;
			CheckBlockedMethod("GetWebNavigationSettings", proxyContext);
			return GetWebNavigationSettings_MethodProxy(xmlargs, proxyContext);
		case "GetTermSetForWeb":
			isVoid = false;
			CheckBlockedMethod("GetTermSetForWeb", proxyContext);
			return GetTermSetForWeb_MethodProxy(xmlargs, proxyContext);
		case "SetCrawlAsFriendlyUrlPage":
			isVoid = false;
			CheckBlockedMethod("SetCrawlAsFriendlyUrlPage", proxyContext);
			return SetCrawlAsFriendlyUrlPage_MethodProxy(xmlargs, proxyContext);
		case "GetNavigationLcidForWeb":
			isVoid = false;
			CheckBlockedMethod("GetNavigationLcidForWeb", proxyContext);
			return GetNavigationLcidForWeb_MethodProxy(xmlargs, proxyContext);
		case "FlushSiteFromCache":
			isVoid = true;
			CheckBlockedMethod("FlushSiteFromCache", proxyContext);
			FlushSiteFromCache_MethodProxy(xmlargs, proxyContext);
			return null;
		case "FlushWebFromCache":
			isVoid = true;
			CheckBlockedMethod("FlushWebFromCache", proxyContext);
			FlushWebFromCache_MethodProxy(xmlargs, proxyContext);
			return null;
		case "FlushTermSetFromCache":
			isVoid = true;
			CheckBlockedMethod("FlushTermSetFromCache", proxyContext);
			FlushTermSetFromCache_MethodProxy(xmlargs, proxyContext);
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
			Name = "FlushSiteFromCache",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "FlushSiteFromCache",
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
		yield return item;
		item = new MethodInformation
		{
			Name = "FlushTermSetFromCache",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "FlushTermSetFromCache",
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
			Name = "webForPermissions",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPWeb),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "termStoreId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "termSetId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "FlushWebFromCache",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "FlushWebFromCache",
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
			Name = "GetNavigationLcidForWeb",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetNavigationLcidForWeb",
			WildcardPath = false,
			ReturnType = typeof(int),
			ReturnODataType = ODataType.Primitive,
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
			Name = "GetTermSetForWeb",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetTermSetForWeb",
			WildcardPath = false,
			ReturnType = typeof(NavigationTermSet),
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
			Name = "siteMapProviderName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "includeInheritedSettings",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetWebNavigationSettings",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetWebNavigationSettings",
			WildcardPath = false,
			ReturnType = typeof(WebNavigationSettings),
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
			Name = "SetCrawlAsFriendlyUrlPage",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "SetCrawlAsFriendlyUrlPage",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "navigationTerm",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(NavigationTerm),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "crawlAsFriendlyUrlPage",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
