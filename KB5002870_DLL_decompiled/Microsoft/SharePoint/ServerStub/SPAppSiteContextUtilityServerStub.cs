using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPAppSiteContextUtility), TargetTypeId = "{d6cbdc41-0a1e-4711-bb3b-69d81746a39b}")]
internal class SPAppSiteContextUtilityServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{d6cbdc41-0a1e-4711-bb3b-69d81746a39b}");

	protected override Type TargetType => typeof(SPAppSiteContextUtility);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.AppSiteContextUtility";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static List<SPAppSiteContext> GetAppSiteContextCollection_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPAppSiteContextUtility.GetAppSiteContextCollection();
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetAppSiteContextCollection")
		{
			isVoid = false;
			CheckBlockedMethod("GetAppSiteContextCollection", proxyContext);
			return GetAppSiteContextCollection_MethodProxy(xmlargs, proxyContext);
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

	private static List<SPAppSiteContext> GetAppSiteContextCollection_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPAppSiteContextUtility.GetAppSiteContextCollection();
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetAppSiteContextCollection")
		{
			isVoid = false;
			CheckBlockedMethod("GetAppSiteContextCollection", proxyContext);
			return GetAppSiteContextCollection_MethodProxy(xmlargs, proxyContext);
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
			Name = "GetAppSiteContextCollection",
			IsStatic = true,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetAppSiteContextCollection",
			WildcardPath = false,
			ReturnType = typeof(List<SPAppSiteContext>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
	}
}
