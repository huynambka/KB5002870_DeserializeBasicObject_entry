using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(RelatedItemManager), TargetTypeId = "{23af17db-2585-4d17-82a7-aa9e3fba099d}")]
internal class RelatedItemManagerServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{23af17db-2585-4d17-82a7-aa9e3fba099d}");

	protected override Type TargetType => typeof(RelatedItemManager);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.RelatedItemManager";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static RelatedItem[] GetRelatedItems_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return RelatedItemManager.GetRelatedItems(text, num);
	}

	private static RelatedItem[] GetPageOneRelatedItems_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		return RelatedItemManager.GetPageOneRelatedItems(text, num);
	}

	private static void AddSingleLink_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		int num2 = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		string text4 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		RelatedItemManager.AddSingleLink(text, num, text2, text3, num2, text4, flag);
	}

	private static void AddSingleLinkToUrl_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		RelatedItemManager.AddSingleLinkToUrl(text, num, text2, flag);
	}

	private static void AddSingleLinkFromUrl_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		RelatedItemManager.AddSingleLinkFromUrl(text, text2, num, flag);
	}

	private static void DeleteSingleLink_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		int num2 = DataConverter.ToInt32(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		string text4 = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag = DataConverter.ToBoolean(argument, proxyContext);
		RelatedItemManager.DeleteSingleLink(text, num, text2, text3, num2, text4, flag);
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
		case "GetRelatedItems":
			isVoid = false;
			CheckBlockedMethod("GetRelatedItems", proxyContext);
			return GetRelatedItems_MethodProxy(xmlargs, proxyContext);
		case "GetPageOneRelatedItems":
			isVoid = false;
			CheckBlockedMethod("GetPageOneRelatedItems", proxyContext);
			return GetPageOneRelatedItems_MethodProxy(xmlargs, proxyContext);
		case "AddSingleLink":
			isVoid = true;
			CheckBlockedMethod("AddSingleLink", proxyContext);
			AddSingleLink_MethodProxy(xmlargs, proxyContext);
			return null;
		case "AddSingleLinkToUrl":
			isVoid = true;
			CheckBlockedMethod("AddSingleLinkToUrl", proxyContext);
			AddSingleLinkToUrl_MethodProxy(xmlargs, proxyContext);
			return null;
		case "AddSingleLinkFromUrl":
			isVoid = true;
			CheckBlockedMethod("AddSingleLinkFromUrl", proxyContext);
			AddSingleLinkFromUrl_MethodProxy(xmlargs, proxyContext);
			return null;
		case "DeleteSingleLink":
			isVoid = true;
			CheckBlockedMethod("DeleteSingleLink", proxyContext);
			DeleteSingleLink_MethodProxy(xmlargs, proxyContext);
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

	private static RelatedItem[] GetRelatedItems_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		return RelatedItemManager.GetRelatedItems(text, num);
	}

	private static RelatedItem[] GetPageOneRelatedItems_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		return RelatedItemManager.GetPageOneRelatedItems(text, num);
	}

	private static void AddSingleLink_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		int num2 = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		string text4 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag = argument.ConvertTo<bool>();
		RelatedItemManager.AddSingleLink(text, num, text2, text3, num2, text4, flag);
	}

	private static void AddSingleLinkToUrl_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag = argument.ConvertTo<bool>();
		RelatedItemManager.AddSingleLinkToUrl(text, num, text2, flag);
	}

	private static void AddSingleLinkFromUrl_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		bool flag = argument.ConvertTo<bool>();
		RelatedItemManager.AddSingleLinkFromUrl(text, text2, num, flag);
	}

	private static void DeleteSingleLink_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		int num = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 3);
		string text3 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 4);
		int num2 = argument.ConvertTo<int>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 5);
		string text4 = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 6);
		bool flag = argument.ConvertTo<bool>();
		RelatedItemManager.DeleteSingleLink(text, num, text2, text3, num2, text4, flag);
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
		case "GetRelatedItems":
			isVoid = false;
			CheckBlockedMethod("GetRelatedItems", proxyContext);
			return GetRelatedItems_MethodProxy(xmlargs, proxyContext);
		case "GetPageOneRelatedItems":
			isVoid = false;
			CheckBlockedMethod("GetPageOneRelatedItems", proxyContext);
			return GetPageOneRelatedItems_MethodProxy(xmlargs, proxyContext);
		case "AddSingleLink":
			isVoid = true;
			CheckBlockedMethod("AddSingleLink", proxyContext);
			AddSingleLink_MethodProxy(xmlargs, proxyContext);
			return null;
		case "AddSingleLinkToUrl":
			isVoid = true;
			CheckBlockedMethod("AddSingleLinkToUrl", proxyContext);
			AddSingleLinkToUrl_MethodProxy(xmlargs, proxyContext);
			return null;
		case "AddSingleLinkFromUrl":
			isVoid = true;
			CheckBlockedMethod("AddSingleLinkFromUrl", proxyContext);
			AddSingleLinkFromUrl_MethodProxy(xmlargs, proxyContext);
			return null;
		case "DeleteSingleLink":
			isVoid = true;
			CheckBlockedMethod("DeleteSingleLink", proxyContext);
			DeleteSingleLink_MethodProxy(xmlargs, proxyContext);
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
			Name = "AddSingleLink",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "AddSingleLink",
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
			Name = "SourceListName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "SourceItemID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "SourceWebUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "TargetListName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "TargetItemID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "TargetWebUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "TryAddReverseLink",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddSingleLinkFromUrl",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "AddSingleLinkFromUrl",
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
			Name = "SourceItemUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "TargetListName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "TargetItemID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "TryAddReverseLink",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddSingleLinkToUrl",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "AddSingleLinkToUrl",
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
			Name = "SourceListName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "SourceItemID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "TargetItemUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "TryAddReverseLink",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DeleteSingleLink",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteSingleLink",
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
			Name = "SourceListName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "SourceItemID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "SourceWebUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "TargetListName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "TargetItemID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "TargetWebUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "TryDeleteReverseLink",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(bool),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetPageOneRelatedItems",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetPageOneRelatedItems",
			WildcardPath = false,
			ReturnType = typeof(RelatedItem[]),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.None,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "SourceListName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "SourceItemID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetRelatedItems",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetRelatedItems",
			WildcardPath = false,
			ReturnType = typeof(RelatedItem[]),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.None,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "SourceListName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "SourceItemID",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(int),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
