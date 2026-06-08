using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ServerStub(typeof(SitePageCollection), TargetTypeId = "{2f94ec4f-f009-497d-bf0c-b520e0619edf}")]
internal class SitePageCollectionServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{2f94ec4f-f009-497d-bf0c-b520e0619edf}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SitePageCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.SitePageCollection";

	protected override Type CollectionChildItemType => typeof(SitePage);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetById";

	protected override string CollectionCreateEntityMethodName => "Create";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static SitePage Create_MethodProxy(SitePageCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		SitePageCreationInfo val = DataConverter.GetObject<SitePageCreationInfo>(argument, proxyContext);
		return target.Create(val);
	}

	private static SitePage GetById_MethodProxy(SitePageCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return target.GetById(num);
	}

	private static SitePage GetByUrl_MethodProxy(SitePageCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetByUrl(text);
	}

	private static SitePageMetadataCollection Feed_MethodProxy(SitePageCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 2);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.Feed(num, flag, text);
	}

	private static bool IsSitePage_MethodProxy(SitePageCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.IsSitePage(text);
	}

	private static void EnsureTitleResource_MethodProxy(SitePageCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.EnsureTitleResource();
	}

	private static PageColumnState GetPageColumnState_MethodProxy(SitePageCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		return target.GetPageColumnState(text);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SitePageCollection val = (SitePageCollection)((target is SitePageCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Create":
			isVoid = false;
			CheckBlockedMethod("Create", proxyContext);
			return Create_MethodProxy(val, xmlargs, proxyContext);
		case "GetById":
			isVoid = false;
			CheckBlockedMethod("GetById", proxyContext);
			return GetById_MethodProxy(val, xmlargs, proxyContext);
		case "GetByUrl":
			isVoid = false;
			CheckBlockedMethod("GetByUrl", proxyContext);
			return GetByUrl_MethodProxy(val, xmlargs, proxyContext);
		case "Feed":
			isVoid = false;
			CheckBlockedMethod("Feed", proxyContext);
			return Feed_MethodProxy(val, xmlargs, proxyContext);
		case "IsSitePage":
			isVoid = false;
			CheckBlockedMethod("IsSitePage", proxyContext);
			return IsSitePage_MethodProxy(val, xmlargs, proxyContext);
		case "EnsureTitleResource":
			isVoid = true;
			CheckBlockedMethod("EnsureTitleResource", proxyContext);
			EnsureTitleResource_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetPageColumnState":
			isVoid = false;
			CheckBlockedMethod("GetPageColumnState", proxyContext);
			return GetPageColumnState_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static SitePageCollection SitePageCollection_ConProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		return new SitePageCollection();
	}

	protected override object InvokeConstructor(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return SitePageCollection_ConProxy(xmlargs, proxyContext);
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

	private static SitePage Create_MethodProxy(SitePageCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		SitePageCreationInfo val = argument.ConvertTo<SitePageCreationInfo>();
		return target.Create(val);
	}

	private static SitePage GetById_MethodProxy(SitePageCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		return target.GetById(num);
	}

	private static SitePage GetByUrl_MethodProxy(SitePageCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetByUrl(text);
	}

	private static SitePageMetadataCollection Feed_MethodProxy(SitePageCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		int num = argument.ConvertTo<int>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		bool flag = argument.ConvertTo<bool>();
		argument = ServerStub.GetArgument(xmlargs, 2);
		string text = argument.ConvertTo<string>();
		return target.Feed(num, flag, text);
	}

	private static bool IsSitePage_MethodProxy(SitePageCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.IsSitePage(text);
	}

	private static void EnsureTitleResource_MethodProxy(SitePageCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.EnsureTitleResource();
	}

	private static PageColumnState GetPageColumnState_MethodProxy(SitePageCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		return target.GetPageColumnState(text);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SitePageCollection val = (SitePageCollection)((target is SitePageCollection) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Create":
			isVoid = false;
			CheckBlockedMethod("Create", proxyContext);
			return Create_MethodProxy(val, xmlargs, proxyContext);
		case "GetById":
			isVoid = false;
			CheckBlockedMethod("GetById", proxyContext);
			return GetById_MethodProxy(val, xmlargs, proxyContext);
		case "GetByUrl":
			isVoid = false;
			CheckBlockedMethod("GetByUrl", proxyContext);
			return GetByUrl_MethodProxy(val, xmlargs, proxyContext);
		case "Feed":
			isVoid = false;
			CheckBlockedMethod("Feed", proxyContext);
			return Feed_MethodProxy(val, xmlargs, proxyContext);
		case "IsSitePage":
			isVoid = false;
			CheckBlockedMethod("IsSitePage", proxyContext);
			return IsSitePage_MethodProxy(val, xmlargs, proxyContext);
		case "EnsureTitleResource":
			isVoid = true;
			CheckBlockedMethod("EnsureTitleResource", proxyContext);
			EnsureTitleResource_MethodProxy(val, xmlargs, proxyContext);
			return null;
		case "GetPageColumnState":
			isVoid = false;
			CheckBlockedMethod("GetPageColumnState", proxyContext);
			return GetPageColumnState_MethodProxy(val, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static SitePageCollection SitePageCollection_ConProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		return new SitePageCollection();
	}

	protected override object InvokeConstructor(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return SitePageCollection_ConProxy(xmlargs, proxyContext);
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
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = ".ctor",
			WildcardPath = false,
			ReturnType = null,
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		MethodInformation item = new MethodInformation
		{
			Name = "Create",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "Create",
			WildcardPath = false,
			ReturnType = typeof(SitePage),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "sitePageInfo",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SitePageCreationInfo),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "EnsureTitleResource",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "EnsureTitleResource",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item = new MethodInformation
		{
			Name = "Feed",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Feed",
			WildcardPath = false,
			ReturnType = typeof(SitePageMetadataCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.None,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "promotedState",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = -1
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "published",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = false
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "metadataFilter",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = true,
			DefaultValue = null
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetById",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetById",
			WildcardPath = false,
			ReturnType = typeof(SitePage),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "id",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetByUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetByUrl",
			WildcardPath = false,
			ReturnType = typeof(SitePage),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetPageColumnState",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetPageColumnState",
			WildcardPath = false,
			ReturnType = typeof(PageColumnState),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "IsSitePage",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "IsSitePage",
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
			Name = "url",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
