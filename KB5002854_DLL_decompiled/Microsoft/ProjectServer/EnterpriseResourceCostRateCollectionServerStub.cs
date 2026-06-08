using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(EnterpriseResourceCostRateCollection), TargetTypeId = "{716d9f4b-550f-4131-8224-bfaeceedf893}")]
internal class EnterpriseResourceCostRateCollectionServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{716d9f4b-550f-4131-8224-bfaeceedf893}");

	protected override Type TargetType => typeof(EnterpriseResourceCostRateCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.EnterpriseResourceCostRateCollection";

	protected override Type CollectionChildItemType => typeof(EnterpriseResourceCostRate);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetByDateUrl";

	protected override string CollectionCreateEntityMethodName => "Add";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static EnterpriseResourceCostRate GetByDateUrl_MethodProxy(EnterpriseResourceCostRateCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string date = DataConverter.ToString(argument, proxyContext);
		return target.GetByDate(date);
	}

	private static EnterpriseResourceCostRate Add_MethodProxy(EnterpriseResourceCostRateCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		CostRateCreationInformation parameters = DataConverter.GetObject<CostRateCreationInformation>(argument, proxyContext);
		return target.Add(parameters);
	}

	private static bool Remove_MethodProxy(EnterpriseResourceCostRateCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		EnterpriseResourceCostRate costRate = DataConverter.GetObject<EnterpriseResourceCostRate>(argument, proxyContext);
		return target.Remove(costRate);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EnterpriseResourceCostRateCollection target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetByDateUrl":
			isVoid = false;
			CheckBlockedMethod("GetByDateUrl", proxyContext);
			return GetByDateUrl_MethodProxy(target2, xmlargs, proxyContext);
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(target2, xmlargs, proxyContext);
		case "Remove":
			isVoid = false;
			CheckBlockedMethod("Remove", proxyContext);
			return Remove_MethodProxy(target2, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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

	private static EnterpriseResourceCostRate GetByDateUrl_MethodProxy(EnterpriseResourceCostRateCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string date = argument.ConvertTo<string>();
		return target.GetByDate(date);
	}

	private static EnterpriseResourceCostRate Add_MethodProxy(EnterpriseResourceCostRateCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		CostRateCreationInformation parameters = argument.ConvertTo<CostRateCreationInformation>();
		return target.Add(parameters);
	}

	private static bool Remove_MethodProxy(EnterpriseResourceCostRateCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		EnterpriseResourceCostRate costRate = argument.ConvertTo<EnterpriseResourceCostRate>();
		return target.Remove(costRate);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is EnterpriseResourceCostRateCollection target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetByDateUrl":
			isVoid = false;
			CheckBlockedMethod("GetByDateUrl", proxyContext);
			return GetByDateUrl_MethodProxy(target2, xmlargs, proxyContext);
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(target2, xmlargs, proxyContext);
		case "Remove":
			isVoid = false;
			CheckBlockedMethod("Remove", proxyContext);
			return Remove_MethodProxy(target2, xmlargs, proxyContext);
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
			Name = "Add",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Add",
			WildcardPath = false,
			ReturnType = typeof(EnterpriseResourceCostRate),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "parameters",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(CostRateCreationInformation),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetByDateUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.RESTful,
			OriginalName = "GetByDate",
			WildcardPath = false,
			ReturnType = typeof(EnterpriseResourceCostRate),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "effectiveDate",
			RESTfulParameterSource = RESTfulParameterSource.Path,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "Remove",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "Remove",
			WildcardPath = false,
			ReturnType = typeof(bool),
			ReturnODataType = ODataType.Primitive,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "costRate",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(EnterpriseResourceCostRate),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
