using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub.ApplicationPages;

[ServerStub(typeof(ClientPeoplePickerWebServiceInterface), TargetTypeId = "{de2db963-8bab-4fb4-8a58-611aebc5254b}")]
internal class ClientPeoplePickerWebServiceInterfaceServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{de2db963-8bab-4fb4-8a58-611aebc5254b}");

	protected override Type TargetType => typeof(ClientPeoplePickerWebServiceInterface);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.UI.ApplicationPages.ClientPeoplePickerWebServiceInterface";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static string ClientPeoplePickerSearchUser_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		ClientPeoplePickerQueryParameters val = DataConverter.GetObject<ClientPeoplePickerQueryParameters>(argument, proxyContext);
		return ClientPeoplePickerWebServiceInterface.ClientPeoplePickerSearchUser(val);
	}

	private static string ClientPeoplePickerResolveUser_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		ClientPeoplePickerQueryParameters val = DataConverter.GetObject<ClientPeoplePickerQueryParameters>(argument, proxyContext);
		return ClientPeoplePickerWebServiceInterface.ClientPeoplePickerResolveUser(val);
	}

	private static PickerEntityInformation GetPickerEntityInformation_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		PickerEntityInformationRequest val = DataConverter.GetObject<PickerEntityInformationRequest>(argument, proxyContext);
		return ClientPeoplePickerWebServiceInterface.GetPickerEntityInformation(val);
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
		case "ClientPeoplePickerSearchUser":
			isVoid = false;
			CheckBlockedMethod("ClientPeoplePickerSearchUser", proxyContext);
			return ClientPeoplePickerSearchUser_MethodProxy(xmlargs, proxyContext);
		case "ClientPeoplePickerResolveUser":
			isVoid = false;
			CheckBlockedMethod("ClientPeoplePickerResolveUser", proxyContext);
			return ClientPeoplePickerResolveUser_MethodProxy(xmlargs, proxyContext);
		case "GetPickerEntityInformation":
			isVoid = false;
			CheckBlockedMethod("GetPickerEntityInformation", proxyContext);
			return GetPickerEntityInformation_MethodProxy(xmlargs, proxyContext);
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

	private static string ClientPeoplePickerSearchUser_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		ClientPeoplePickerQueryParameters val = argument.ConvertTo<ClientPeoplePickerQueryParameters>();
		return ClientPeoplePickerWebServiceInterface.ClientPeoplePickerSearchUser(val);
	}

	private static string ClientPeoplePickerResolveUser_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		ClientPeoplePickerQueryParameters val = argument.ConvertTo<ClientPeoplePickerQueryParameters>();
		return ClientPeoplePickerWebServiceInterface.ClientPeoplePickerResolveUser(val);
	}

	private static PickerEntityInformation GetPickerEntityInformation_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		PickerEntityInformationRequest val = argument.ConvertTo<PickerEntityInformationRequest>();
		return ClientPeoplePickerWebServiceInterface.GetPickerEntityInformation(val);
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
		case "ClientPeoplePickerSearchUser":
			isVoid = false;
			CheckBlockedMethod("ClientPeoplePickerSearchUser", proxyContext);
			return ClientPeoplePickerSearchUser_MethodProxy(xmlargs, proxyContext);
		case "ClientPeoplePickerResolveUser":
			isVoid = false;
			CheckBlockedMethod("ClientPeoplePickerResolveUser", proxyContext);
			return ClientPeoplePickerResolveUser_MethodProxy(xmlargs, proxyContext);
		case "GetPickerEntityInformation":
			isVoid = false;
			CheckBlockedMethod("GetPickerEntityInformation", proxyContext);
			return GetPickerEntityInformation_MethodProxy(xmlargs, proxyContext);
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
			Name = "ClientPeoplePickerResolveUser",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ClientPeoplePickerResolveUser",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "queryParams",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(ClientPeoplePickerQueryParameters),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "ClientPeoplePickerSearchUser",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ClientPeoplePickerSearchUser",
			WildcardPath = false,
			ReturnType = typeof(string),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "queryParams",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(ClientPeoplePickerQueryParameters),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetPickerEntityInformation",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetPickerEntityInformation",
			WildcardPath = false,
			ReturnType = typeof(PickerEntityInformation),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "entityInformationRequest",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(PickerEntityInformationRequest),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
