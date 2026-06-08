using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ServerStub(typeof(SiteImageRenditions), TargetTypeId = "{324675a4-aa0d-47db-a937-c2e5dc53457e}")]
internal class SiteImageRenditionsServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{324675a4-aa0d-47db-a937-c2e5dc53457e}");

	protected override Type TargetType => typeof(SiteImageRenditions);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Publishing.SiteImageRenditions";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight;

	private static List<ImageRendition> GetRenditions_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return SiteImageRenditions.GetRenditionsCsom();
	}

	private static void SetRenditions_MethodProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		List<ImageRendition> renditionsCsom = DataConverter.ToList<ImageRendition>(argument, proxyContext);
		SiteImageRenditions.SetRenditionsCsom(renditionsCsom);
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
		case "GetRenditions":
			isVoid = false;
			CheckBlockedMethod("GetRenditions", proxyContext);
			return GetRenditions_MethodProxy(xmlargs, proxyContext);
		case "SetRenditions":
			isVoid = true;
			CheckBlockedMethod("SetRenditions", proxyContext);
			SetRenditions_MethodProxy(xmlargs, proxyContext);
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

	private static List<ImageRendition> GetRenditions_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return SiteImageRenditions.GetRenditionsCsom();
	}

	private static void SetRenditions_MethodProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		List<ImageRendition> renditionsCsom = argument.ConvertTo<List<ImageRendition>>();
		SiteImageRenditions.SetRenditionsCsom(renditionsCsom);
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
		case "GetRenditions":
			isVoid = false;
			CheckBlockedMethod("GetRenditions", proxyContext);
			return GetRenditions_MethodProxy(xmlargs, proxyContext);
		case "SetRenditions":
			isVoid = true;
			CheckBlockedMethod("SetRenditions", proxyContext);
			SetRenditions_MethodProxy(xmlargs, proxyContext);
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
		yield return new MethodInformation
		{
			Name = "GetRenditions",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetRenditionsCsom",
			WildcardPath = false,
			ReturnType = typeof(List<ImageRendition>),
			ReturnODataType = ODataType.MultiValue,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		MethodInformation item = new MethodInformation
		{
			Name = "SetRenditions",
			IsStatic = true,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "SetRenditionsCsom",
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
			Name = "renditions",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(List<ImageRendition>),
			ParameterODataType = ODataType.MultiValue,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
