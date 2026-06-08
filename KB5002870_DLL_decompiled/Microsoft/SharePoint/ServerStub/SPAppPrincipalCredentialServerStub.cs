using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPAppPrincipalCredential), TargetTypeId = "{9c0b9f8a-d87b-431d-bc10-d0f0b4afc79c}")]
internal class SPAppPrincipalCredentialServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{9c0b9f8a-d87b-431d-bc10-d0f0b4afc79c}");

	protected override Type TargetType => typeof(SPAppPrincipalCredential);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.AppPrincipalCredential";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework;

	private static SPAppPrincipalCredential CreateFromKeyGroup_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = DataConverter.ToGuid(argument, proxyContext);
		return SPAppPrincipalCredential.CreateFromKeyGroup(guid);
	}

	private static SPAppPrincipalCredential CreateFromSymmetricKey_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = DataConverter.ToString(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		DateTime dateTime = DataConverter.ToDateTime(argument, proxyContext);
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		DateTime dateTime2 = DataConverter.ToDateTime(argument, proxyContext);
		return SPAppPrincipalCredential.CreateFromSymmetricKey(text, dateTime, dateTime2);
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
		case "CreateFromKeyGroup":
			isVoid = false;
			CheckBlockedMethod("CreateFromKeyGroup", proxyContext);
			return CreateFromKeyGroup_MethodProxy(xmlargs, proxyContext);
		case "CreateFromSymmetricKey":
			isVoid = false;
			CheckBlockedMethod("CreateFromSymmetricKey", proxyContext);
			return CreateFromSymmetricKey_MethodProxy(xmlargs, proxyContext);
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

	private static SPAppPrincipalCredential CreateFromKeyGroup_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		Guid guid = argument.ConvertTo<Guid>();
		return SPAppPrincipalCredential.CreateFromKeyGroup(guid);
	}

	private static SPAppPrincipalCredential CreateFromSymmetricKey_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		string text = argument.ConvertTo<string>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 1);
		DateTime dateTime = argument.ConvertTo<DateTime>();
		argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 2);
		DateTime dateTime2 = argument.ConvertTo<DateTime>();
		return SPAppPrincipalCredential.CreateFromSymmetricKey(text, dateTime, dateTime2);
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
		case "CreateFromKeyGroup":
			isVoid = false;
			CheckBlockedMethod("CreateFromKeyGroup", proxyContext);
			return CreateFromKeyGroup_MethodProxy(xmlargs, proxyContext);
		case "CreateFromSymmetricKey":
			isVoid = false;
			CheckBlockedMethod("CreateFromSymmetricKey", proxyContext);
			return CreateFromSymmetricKey_MethodProxy(xmlargs, proxyContext);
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
			Name = "CreateFromKeyGroup",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateFromKeyGroup",
			WildcardPath = false,
			ReturnType = typeof(SPAppPrincipalCredential),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "keyGroupIdentifier",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "CreateFromSymmetricKey",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "CreateFromSymmetricKey",
			WildcardPath = false,
			ReturnType = typeof(SPAppPrincipalCredential),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "symmetricKey",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "notBefore",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(DateTime),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "notAfter",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(DateTime),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
