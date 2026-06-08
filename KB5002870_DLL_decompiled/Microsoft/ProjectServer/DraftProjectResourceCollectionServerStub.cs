using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(DraftProjectResourceCollection), TargetTypeId = "{21317bd3-c5fc-431d-8283-f4ac2c508c63}")]
internal class DraftProjectResourceCollectionServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{21317bd3-c5fc-431d-8283-f4ac2c508c63}");

	protected override Type TargetType => typeof(DraftProjectResourceCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.DraftProjectResourceCollection";

	protected override Type CollectionChildItemType => typeof(DraftProjectResource);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetById";

	protected override string CollectionCreateEntityMethodName => "Add";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static DraftProjectResource GetById_MethodProxy(DraftProjectResourceCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string objectId = DataConverter.ToString(argument, proxyContext);
		return target.GetById(objectId);
	}

	private static DraftProjectResource GetByGuid_MethodProxy(DraftProjectResourceCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid uid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetByGuid(uid);
	}

	private static DraftProjectResource Add_MethodProxy(DraftProjectResourceCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		ProjectResourceCreationInformation parameters = DataConverter.GetObject<ProjectResourceCreationInformation>(argument, proxyContext);
		return target.Add(parameters);
	}

	private static DraftProjectResource AddEnterpriseResource_MethodProxy(DraftProjectResourceCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		EnterpriseResource resource = DataConverter.GetObject<EnterpriseResource>(argument, proxyContext);
		return target.AddEnterpriseResource(resource);
	}

	private static QueueJob AddEnterpriseResourceById_MethodProxy(DraftProjectResourceCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid resourceId = DataConverter.ToGuid(argument, proxyContext);
		return target.AddEnterpriseResourceById(resourceId);
	}

	private static bool Remove_MethodProxy(DraftProjectResourceCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		DraftProjectResource resource = DataConverter.GetObject<DraftProjectResource>(argument, proxyContext);
		return target.Remove(resource);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is DraftProjectResourceCollection target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetById":
			isVoid = false;
			CheckBlockedMethod("GetById", proxyContext);
			return GetById_MethodProxy(target2, xmlargs, proxyContext);
		case "GetByGuid":
			isVoid = false;
			CheckBlockedMethod("GetByGuid", proxyContext);
			return GetByGuid_MethodProxy(target2, xmlargs, proxyContext);
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(target2, xmlargs, proxyContext);
		case "AddEnterpriseResource":
			isVoid = false;
			CheckBlockedMethod("AddEnterpriseResource", proxyContext);
			return AddEnterpriseResource_MethodProxy(target2, xmlargs, proxyContext);
		case "AddEnterpriseResourceById":
			isVoid = false;
			CheckBlockedMethod("AddEnterpriseResourceById", proxyContext);
			return AddEnterpriseResourceById_MethodProxy(target2, xmlargs, proxyContext);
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

	private static DraftProjectResource GetById_MethodProxy(DraftProjectResourceCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string objectId = argument.ConvertTo<string>();
		return target.GetById(objectId);
	}

	private static DraftProjectResource GetByGuid_MethodProxy(DraftProjectResourceCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid uid = argument.ConvertTo<Guid>();
		return target.GetByGuid(uid);
	}

	private static DraftProjectResource Add_MethodProxy(DraftProjectResourceCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		ProjectResourceCreationInformation parameters = argument.ConvertTo<ProjectResourceCreationInformation>();
		return target.Add(parameters);
	}

	private static DraftProjectResource AddEnterpriseResource_MethodProxy(DraftProjectResourceCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		EnterpriseResource resource = argument.ConvertTo<EnterpriseResource>();
		return target.AddEnterpriseResource(resource);
	}

	private static QueueJob AddEnterpriseResourceById_MethodProxy(DraftProjectResourceCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid resourceId = argument.ConvertTo<Guid>();
		return target.AddEnterpriseResourceById(resourceId);
	}

	private static bool Remove_MethodProxy(DraftProjectResourceCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		DraftProjectResource resource = argument.ConvertTo<DraftProjectResource>();
		return target.Remove(resource);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is DraftProjectResourceCollection target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetById":
			isVoid = false;
			CheckBlockedMethod("GetById", proxyContext);
			return GetById_MethodProxy(target2, xmlargs, proxyContext);
		case "GetByGuid":
			isVoid = false;
			CheckBlockedMethod("GetByGuid", proxyContext);
			return GetByGuid_MethodProxy(target2, xmlargs, proxyContext);
		case "Add":
			isVoid = false;
			CheckBlockedMethod("Add", proxyContext);
			return Add_MethodProxy(target2, xmlargs, proxyContext);
		case "AddEnterpriseResource":
			isVoid = false;
			CheckBlockedMethod("AddEnterpriseResource", proxyContext);
			return AddEnterpriseResource_MethodProxy(target2, xmlargs, proxyContext);
		case "AddEnterpriseResourceById":
			isVoid = false;
			CheckBlockedMethod("AddEnterpriseResourceById", proxyContext);
			return AddEnterpriseResourceById_MethodProxy(target2, xmlargs, proxyContext);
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
			ReturnType = typeof(DraftProjectResource),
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
			ParameterType = typeof(ProjectResourceCreationInformation),
			ParameterODataType = ODataType.ComplexType,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddEnterpriseResource",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "AddEnterpriseResource",
			WildcardPath = false,
			ReturnType = typeof(DraftProjectResource),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "resource",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(EnterpriseResource),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "AddEnterpriseResourceById",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful),
			OriginalName = "AddEnterpriseResourceById",
			WildcardPath = false,
			ReturnType = typeof(QueueJob),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "resourceId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetByGuid",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetByGuid",
			WildcardPath = false,
			ReturnType = typeof(DraftProjectResource),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "uid",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetById",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetById",
			WildcardPath = false,
			ReturnType = typeof(DraftProjectResource),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "objectId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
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
			ClientLibraryTargets = ClientLibraryTargets.All,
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
			Name = "resource",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(DraftProjectResource),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
	}
}
