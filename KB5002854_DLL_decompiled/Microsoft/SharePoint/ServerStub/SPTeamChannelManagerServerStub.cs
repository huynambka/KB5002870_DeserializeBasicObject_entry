using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPTeamChannelManager), TargetTypeId = "{9c3b73df-2147-4e44-aff6-daf69b75ef2b}")]
internal class SPTeamChannelManagerServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{9c3b73df-2147-4e44-aff6-daf69b75ef2b}");

	protected override Type TargetType => typeof(SPTeamChannelManager);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.TeamChannelManager";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static SPFolder AddTeamChannel_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPResourcePath val2 = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text = DataConverter.ToString(argument, proxyContext);
		return SPTeamChannelManager.AddTeamChannel(val, val2, text);
	}

	private static bool PromoteToTeamChannelById_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return SPTeamChannelManager.PromoteToTeamChannel(guid, text, text2);
	}

	private static bool PromoteToTeamChannelByPath_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return SPTeamChannelManager.PromoteToTeamChannel(val, text, text2);
	}

	private static bool DemoteTeamChannelByPath_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = DataConverter.GetObject<SPResourcePath>(argument, proxyContext);
		return SPTeamChannelManager.DemoteTeamChannel(val);
	}

	private static bool DemoteTeamChannelById_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return SPTeamChannelManager.DemoteTeamChannel(guid);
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
		case "AddTeamChannel":
			isVoid = false;
			CheckBlockedMethod("AddTeamChannel", proxyContext);
			return AddTeamChannel_MethodProxy(xmlargs, proxyContext);
		case "PromoteToTeamChannelById":
			isVoid = false;
			CheckBlockedMethod("PromoteToTeamChannelById", proxyContext);
			return PromoteToTeamChannelById_MethodProxy(xmlargs, proxyContext);
		case "PromoteToTeamChannelByPath":
			isVoid = false;
			CheckBlockedMethod("PromoteToTeamChannelByPath", proxyContext);
			return PromoteToTeamChannelByPath_MethodProxy(xmlargs, proxyContext);
		case "DemoteTeamChannelByPath":
			isVoid = false;
			CheckBlockedMethod("DemoteTeamChannelByPath", proxyContext);
			return DemoteTeamChannelByPath_MethodProxy(xmlargs, proxyContext);
		case "DemoteTeamChannelById":
			isVoid = false;
			CheckBlockedMethod("DemoteTeamChannelById", proxyContext);
			return DemoteTeamChannelById_MethodProxy(xmlargs, proxyContext);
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

	private static SPFolder AddTeamChannel_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPResourcePath val2 = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text = argument.ConvertTo<string>();
		return SPTeamChannelManager.AddTeamChannel(val, val2, text);
	}

	private static bool PromoteToTeamChannelById_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		return SPTeamChannelManager.PromoteToTeamChannel(guid, text, text2);
	}

	private static bool PromoteToTeamChannelByPath_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		string text2 = argument.ConvertTo<string>();
		return SPTeamChannelManager.PromoteToTeamChannel(val, text, text2);
	}

	private static bool DemoteTeamChannelByPath_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		SPResourcePath val = argument.ConvertTo<SPResourcePath>();
		return SPTeamChannelManager.DemoteTeamChannel(val);
	}

	private static bool DemoteTeamChannelById_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return SPTeamChannelManager.DemoteTeamChannel(guid);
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
		case "AddTeamChannel":
			isVoid = false;
			CheckBlockedMethod("AddTeamChannel", proxyContext);
			return AddTeamChannel_MethodProxy(xmlargs, proxyContext);
		case "PromoteToTeamChannelById":
			isVoid = false;
			CheckBlockedMethod("PromoteToTeamChannelById", proxyContext);
			return PromoteToTeamChannelById_MethodProxy(xmlargs, proxyContext);
		case "PromoteToTeamChannelByPath":
			isVoid = false;
			CheckBlockedMethod("PromoteToTeamChannelByPath", proxyContext);
			return PromoteToTeamChannelByPath_MethodProxy(xmlargs, proxyContext);
		case "DemoteTeamChannelByPath":
			isVoid = false;
			CheckBlockedMethod("DemoteTeamChannelByPath", proxyContext);
			return DemoteTeamChannelByPath_MethodProxy(xmlargs, proxyContext);
		case "DemoteTeamChannelById":
			isVoid = false;
			CheckBlockedMethod("DemoteTeamChannelById", proxyContext);
			return DemoteTeamChannelById_MethodProxy(xmlargs, proxyContext);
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
			Name = "AddTeamChannel",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "AddTeamChannel",
			WildcardPath = false,
			ReturnType = typeof(SPFolder),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "parentFolderPath",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "newFolderPath",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "teamChannelUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DemoteTeamChannelById",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DemoteTeamChannel",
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
			Name = "folderId",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "DemoteTeamChannelByPath",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DemoteTeamChannel",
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
			Name = "folderPath",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "PromoteToTeamChannelById",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "PromoteToTeamChannel",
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
			Name = "folderId",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "teamChannelUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "channelName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "PromoteToTeamChannelByPath",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "PromoteToTeamChannel",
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
			Name = "folderPath",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(SPResourcePath),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "teamChannelUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "channelName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
