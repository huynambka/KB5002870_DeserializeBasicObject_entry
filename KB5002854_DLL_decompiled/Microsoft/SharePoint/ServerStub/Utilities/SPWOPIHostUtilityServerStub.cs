using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub.Utilities;

[ServerStub(typeof(SPWOPIHostUtility), TargetTypeId = "{d695593a-d289-4151-9c0f-5aa5c350e98a}")]
internal class SPWOPIHostUtilityServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{d695593a-d289-4151-9c0f-5aa5c350e98a}");

	protected override Type TargetType => typeof(SPWOPIHostUtility);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Utilities.WopiHostUtility";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static List<SPWOPIWebAppProperties> GetWebApplicationUrls_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return SPWOPIHostUtility.GetWebApplicationUrls(text, text2);
	}

	private static SPWOPIProperties GetWopiTargetPropertiesByUrl_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPWOPIFrameAction val = DataConverter.ToEnum<SPWOPIFrameAction>(argument, proxyContext);
		return SPWOPIHostUtility.GetWOPITargetPropertiesByUrl(text, val);
	}

	private static SPFileHandlerWOPIProperties GetFileHandlerWopiTargetPropertiesByUrl_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = DataConverter.ToString(argument, proxyContext);
		return SPWOPIHostUtility.GetFileHandlerWOPITargetPropertiesByUrl(text, text2);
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
		case "GetWebApplicationUrls":
			isVoid = false;
			CheckBlockedMethod("GetWebApplicationUrls", proxyContext);
			return GetWebApplicationUrls_MethodProxy(xmlargs, proxyContext);
		case "GetWopiTargetPropertiesByUrl":
			isVoid = false;
			CheckBlockedMethod("GetWopiTargetPropertiesByUrl", proxyContext);
			return GetWopiTargetPropertiesByUrl_MethodProxy(xmlargs, proxyContext);
		case "GetFileHandlerWopiTargetPropertiesByUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileHandlerWopiTargetPropertiesByUrl", proxyContext);
			return GetFileHandlerWopiTargetPropertiesByUrl_MethodProxy(xmlargs, proxyContext);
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

	private static List<SPWOPIWebAppProperties> GetWebApplicationUrls_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		return SPWOPIHostUtility.GetWebApplicationUrls(text, text2);
	}

	private static SPWOPIProperties GetWopiTargetPropertiesByUrl_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		SPWOPIFrameAction val = argument.ConvertTo<SPWOPIFrameAction>();
		return SPWOPIHostUtility.GetWOPITargetPropertiesByUrl(text, val);
	}

	private static SPFileHandlerWOPIProperties GetFileHandlerWopiTargetPropertiesByUrl_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		string text2 = argument.ConvertTo<string>();
		return SPWOPIHostUtility.GetFileHandlerWOPITargetPropertiesByUrl(text, text2);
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
		case "GetWebApplicationUrls":
			isVoid = false;
			CheckBlockedMethod("GetWebApplicationUrls", proxyContext);
			return GetWebApplicationUrls_MethodProxy(xmlargs, proxyContext);
		case "GetWopiTargetPropertiesByUrl":
			isVoid = false;
			CheckBlockedMethod("GetWopiTargetPropertiesByUrl", proxyContext);
			return GetWopiTargetPropertiesByUrl_MethodProxy(xmlargs, proxyContext);
		case "GetFileHandlerWopiTargetPropertiesByUrl":
			isVoid = false;
			CheckBlockedMethod("GetFileHandlerWopiTargetPropertiesByUrl", proxyContext);
			return GetFileHandlerWopiTargetPropertiesByUrl_MethodProxy(xmlargs, proxyContext);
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
			Name = "GetFileHandlerWopiTargetPropertiesByUrl",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetFileHandlerWOPITargetPropertiesByUrl",
			WildcardPath = false,
			ReturnType = typeof(SPFileHandlerWOPIProperties),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fileUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetWebApplicationUrls",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetWebApplicationUrls",
			WildcardPath = false,
			ReturnType = typeof(List<SPWOPIWebAppProperties>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "appNames",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "actions",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetWopiTargetPropertiesByUrl",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetWOPITargetPropertiesByUrl",
			WildcardPath = false,
			ReturnType = typeof(SPWOPIProperties),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fileUrl",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "requestedAction",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(SPWOPIFrameAction),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
