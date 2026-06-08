using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(ProjectEngagementTimephasedCollection), TargetTypeId = "{23e5a777-c215-45d1-8c27-6e376f9c1edb}")]
internal class ProjectEngagementTimephasedCollectionServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{23e5a777-c215-45d1-8c27-6e376f9c1edb}");

	protected override Type TargetType => typeof(ProjectEngagementTimephasedCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.ProjectEngagementTimephasedCollection";

	protected override Type CollectionChildItemType => typeof(ProjectEngagementTimephasedPeriod);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetById";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static ProjectEngagementTimephasedPeriod GetByStart_MethodProxy(ProjectEngagementTimephasedCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		DateTime date = DataConverter.ToDateTime(argument, proxyContext);
		return target.GetByStart(date);
	}

	private static ProjectEngagementTimephasedPeriod GetByStartUrl_MethodProxy(ProjectEngagementTimephasedCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string date = DataConverter.ToString(argument, proxyContext);
		return target.GetByStart(date);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectEngagementTimephasedCollection target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetByStart":
			isVoid = false;
			CheckBlockedMethod("GetByStart", proxyContext);
			return GetByStart_MethodProxy(target2, xmlargs, proxyContext);
		case "GetByStartUrl":
			isVoid = false;
			CheckBlockedMethod("GetByStartUrl", proxyContext);
			return GetByStartUrl_MethodProxy(target2, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is ProjectEngagementTimephasedCollection projectEngagementTimephasedCollection))
		{
			return null;
		}
		return projectEngagementTimephasedCollection.UrlPath;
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

	private static ProjectEngagementTimephasedPeriod GetByStart_MethodProxy(ProjectEngagementTimephasedCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		DateTime date = argument.ConvertTo<DateTime>();
		return target.GetByStart(date);
	}

	private static ProjectEngagementTimephasedPeriod GetByStartUrl_MethodProxy(ProjectEngagementTimephasedCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string date = argument.ConvertTo<string>();
		return target.GetByStart(date);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectEngagementTimephasedCollection target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetByStart":
			isVoid = false;
			CheckBlockedMethod("GetByStart", proxyContext);
			return GetByStart_MethodProxy(target2, xmlargs, proxyContext);
		case "GetByStartUrl":
			isVoid = false;
			CheckBlockedMethod("GetByStartUrl", proxyContext);
			return GetByStartUrl_MethodProxy(target2, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
			Name = "GetByStart",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetByStart",
			WildcardPath = false,
			ReturnType = typeof(ProjectEngagementTimephasedPeriod),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "date",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(DateTime),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetByStartUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful),
			OriginalName = "GetByStart",
			WildcardPath = false,
			ReturnType = typeof(ProjectEngagementTimephasedPeriod),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "start",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
