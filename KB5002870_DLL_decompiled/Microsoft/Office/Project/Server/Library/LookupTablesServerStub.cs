using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

[ServerStub(typeof(LookupTables), TargetTypeId = "{17d4153d-a3d7-4c5e-9282-23e76d25197d}")]
internal class LookupTablesServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{17d4153d-a3d7-4c5e-9282-23e76d25197d}");

	protected override Type TargetType => typeof(LookupTables);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.LookupTables";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static char[] InvalidNameCharacters_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return LookupTables.INVALID_LT_NAME_CHARS();
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "InvalidNameCharacters")
		{
			isVoid = false;
			CheckBlockedMethod("InvalidNameCharacters", proxyContext);
			return InvalidNameCharacters_MethodProxy(xmlargs, proxyContext);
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

	private static char[] InvalidNameCharacters_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return LookupTables.INVALID_LT_NAME_CHARS();
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "InvalidNameCharacters")
		{
			isVoid = false;
			CheckBlockedMethod("InvalidNameCharacters", proxyContext);
			return InvalidNameCharacters_MethodProxy(xmlargs, proxyContext);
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
		yield return new MethodInformation
		{
			Name = "InvalidNameCharacters",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "INVALID_LT_NAME_CHARS",
			WildcardPath = false,
			ReturnType = typeof(char[]),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
	}
}
