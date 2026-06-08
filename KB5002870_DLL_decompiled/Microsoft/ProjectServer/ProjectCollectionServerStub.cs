using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(ProjectCollection), TargetTypeId = "{8d842010-5471-4748-ab8a-ed6df0494f3d}")]
internal class ProjectCollectionServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{8d842010-5471-4748-ab8a-ed6df0494f3d}");

	protected override Type TargetType => typeof(ProjectCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.ProjectCollection";

	protected override Type CollectionChildItemType => typeof(PublishedProject);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetById";

	protected override string CollectionCreateEntityMethodName => "Add";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static PublishedProject GetById_MethodProxy(ProjectCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string objectId = DataConverter.ToString(argument, proxyContext);
		return target.GetById(objectId);
	}

	private static PublishedProject GetByGuid_MethodProxy(ProjectCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid uid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetByGuid(uid);
	}

	private static PublishedProject Add_MethodProxy(ProjectCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		ProjectCreationInformation parameters = DataConverter.GetObject<ProjectCreationInformation>(argument, proxyContext);
		return target.Add(parameters);
	}

	private static bool Remove_MethodProxy(ProjectCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		PublishedProject project = DataConverter.GetObject<PublishedProject>(argument, proxyContext);
		return target.Remove(project);
	}

	private static void Validate_MethodProxy(ProjectCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Validate();
	}

	private static QueueJob Update_MethodProxy(ProjectCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.Update();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectCollection target2))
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
		case "Remove":
			isVoid = false;
			CheckBlockedMethod("Remove", proxyContext);
			return Remove_MethodProxy(target2, xmlargs, proxyContext);
		case "Validate":
			isVoid = true;
			CheckBlockedMethod("Validate", proxyContext);
			Validate_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = false;
			CheckBlockedMethod("Update", proxyContext);
			return Update_MethodProxy(target2, xmlargs, proxyContext);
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

	private static PublishedProject GetById_MethodProxy(ProjectCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string objectId = argument.ConvertTo<string>();
		return target.GetById(objectId);
	}

	private static PublishedProject GetByGuid_MethodProxy(ProjectCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid uid = argument.ConvertTo<Guid>();
		return target.GetByGuid(uid);
	}

	private static PublishedProject Add_MethodProxy(ProjectCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		ProjectCreationInformation parameters = argument.ConvertTo<ProjectCreationInformation>();
		return target.Add(parameters);
	}

	private static bool Remove_MethodProxy(ProjectCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		PublishedProject project = argument.ConvertTo<PublishedProject>();
		return target.Remove(project);
	}

	private static void Validate_MethodProxy(ProjectCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Validate();
	}

	private static QueueJob Update_MethodProxy(ProjectCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.Update();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectCollection target2))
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
		case "Remove":
			isVoid = false;
			CheckBlockedMethod("Remove", proxyContext);
			return Remove_MethodProxy(target2, xmlargs, proxyContext);
		case "Validate":
			isVoid = true;
			CheckBlockedMethod("Validate", proxyContext);
			Validate_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "Update":
			isVoid = false;
			CheckBlockedMethod("Update", proxyContext);
			return Update_MethodProxy(target2, xmlargs, proxyContext);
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
			ReturnType = typeof(PublishedProject),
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
			ParameterType = typeof(ProjectCreationInformation),
			ParameterODataType = ODataType.ComplexType,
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
			ReturnType = typeof(PublishedProject),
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
			ReturnType = typeof(PublishedProject),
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
			Name = "project",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(PublishedProject),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "Update",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Update",
			WildcardPath = false,
			ReturnType = typeof(QueueJob),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "Validate",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Validate",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
	}
}
