using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[ServerStub(typeof(EntityInstanceIdEncoder), TargetTypeId = "{7b23e667-073d-42e2-b519-2ff52345735a}")]
internal class EntityInstanceIdEncoderServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{7b23e667-073d-42e2-b519-2ff52345735a}");

	protected override Type TargetType => typeof(EntityInstanceIdEncoder);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight;

	private static string EncodeEntityInstanceId_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		object[] objectArray = DataConverter.GetObjectArray<object>(argument, proxyContext);
		return EntityInstanceIdEncoder.EncodeEntityInstanceId(objectArray);
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "EncodeEntityInstanceId")
		{
			isVoid = false;
			CheckBlockedMethod("EncodeEntityInstanceId", proxyContext);
			return EncodeEntityInstanceId_MethodProxy(xmlargs, proxyContext);
		}
		throw new ArgumentOutOfRangeException(methodName);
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

	private static string EncodeEntityInstanceId_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = Microsoft.SharePoint.Client.ServerStub.GetArgument(xmlargs, 0);
		object[] array = argument.ConvertTo<object[]>();
		return EntityInstanceIdEncoder.EncodeEntityInstanceId(array);
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "EncodeEntityInstanceId")
		{
			isVoid = false;
			CheckBlockedMethod("EncodeEntityInstanceId", proxyContext);
			return EncodeEntityInstanceId_MethodProxy(xmlargs, proxyContext);
		}
		throw new ArgumentOutOfRangeException(methodName);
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
			Name = "EncodeEntityInstanceId",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "EncodeEntityInstanceId",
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
			Name = "subIdentifiers",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(object[]),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
