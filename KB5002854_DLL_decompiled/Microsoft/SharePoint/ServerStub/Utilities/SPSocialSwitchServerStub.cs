using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ServerStub.Utilities;

[ServerStub(typeof(SPSocialSwitch), TargetTypeId = "{aa7f12fa-ffe8-4607-a085-09a563d77eeb}")]
internal class SPSocialSwitchServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{aa7f12fa-ffe8-4607-a085-09a563d77eeb}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPSocialSwitch);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Utilities.SPSocialSwitch";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static bool IsFollowingFeatureEnabled_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SPSocialSwitch.IsFollowingFeatureEnabled();
	}

	protected override object InvokeStaticMethod(string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "IsFollowingFeatureEnabled")
		{
			isVoid = false;
			CheckBlockedMethod("IsFollowingFeatureEnabled", proxyContext);
			return IsFollowingFeatureEnabled_MethodProxy(xmlargs, proxyContext);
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

	private static bool IsFollowingFeatureEnabled_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SPSocialSwitch.IsFollowingFeatureEnabled();
	}

	protected override object InvokeStaticMethod(string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "IsFollowingFeatureEnabled")
		{
			isVoid = false;
			CheckBlockedMethod("IsFollowingFeatureEnabled", proxyContext);
			return IsFollowingFeatureEnabled_MethodProxy(xmlargs, proxyContext);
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
			Name = "IsFollowingFeatureEnabled",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "IsFollowingFeatureEnabled",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = true
		};
	}
}
