using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(StatusAssignmentCollection), TargetTypeId = "{56f309de-fe00-4402-aa65-f4bdf264a1df}")]
internal class StatusAssignmentCollectionServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{56f309de-fe00-4402-aa65-f4bdf264a1df}");

	protected override Type TargetType => typeof(StatusAssignmentCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.StatusAssignmentCollection";

	protected override Type CollectionChildItemType => typeof(StatusAssignment);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetById";

	protected override string CollectionCreateEntityMethodName => "Add";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static TimePhase GetTimePhaseByUrl_MethodProxy(StatusAssignmentCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string start = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		string end = DataConverter.ToString(argument, proxyContext);
		return target.GetTimePhase(start, end);
	}

	private static TimePhase GetTimePhase_MethodProxy(StatusAssignmentCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		DateTime start = DataConverter.ToDateTime(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		DateTime end = DataConverter.ToDateTime(argument, proxyContext);
		return target.GetTimePhase(start, end);
	}

	private static StatusAssignment GetById_MethodProxy(StatusAssignmentCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string objectId = DataConverter.ToString(argument, proxyContext);
		return target.GetById(objectId);
	}

	private static StatusAssignment GetByGuid_MethodProxy(StatusAssignmentCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid uid = DataConverter.ToGuid(argument, proxyContext);
		return target.GetByGuid(uid);
	}

	private static StatusAssignment Add_MethodProxy(StatusAssignmentCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		StatusAssignmentCreationInformation parameters = DataConverter.GetObject<StatusAssignmentCreationInformation>(argument, proxyContext);
		return target.Add(parameters);
	}

	private static bool Remove_MethodProxy(StatusAssignmentCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		StatusAssignment assignment = DataConverter.GetObject<StatusAssignment>(argument, proxyContext);
		return target.Remove(assignment);
	}

	private static void Update_MethodProxy(StatusAssignmentCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void SubmitAllStatusUpdates_MethodProxy(StatusAssignmentCollection target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string comment = DataConverter.ToString(argument, proxyContext);
		target.SubmitAllStatusUpdates(comment);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is StatusAssignmentCollection target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetTimePhaseByUrl":
			isVoid = false;
			CheckBlockedMethod("GetTimePhaseByUrl", proxyContext);
			return GetTimePhaseByUrl_MethodProxy(target2, xmlargs, proxyContext);
		case "GetTimePhase":
			isVoid = false;
			CheckBlockedMethod("GetTimePhase", proxyContext);
			return GetTimePhase_MethodProxy(target2, xmlargs, proxyContext);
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
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "SubmitAllStatusUpdates":
			isVoid = true;
			CheckBlockedMethod("SubmitAllStatusUpdates", proxyContext);
			SubmitAllStatusUpdates_MethodProxy(target2, xmlargs, proxyContext);
			return null;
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

	private static TimePhase GetTimePhaseByUrl_MethodProxy(StatusAssignmentCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string start = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		string end = argument.ConvertTo<string>();
		return target.GetTimePhase(start, end);
	}

	private static TimePhase GetTimePhase_MethodProxy(StatusAssignmentCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		DateTime start = argument.ConvertTo<DateTime>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		DateTime end = argument.ConvertTo<DateTime>();
		return target.GetTimePhase(start, end);
	}

	private static StatusAssignment GetById_MethodProxy(StatusAssignmentCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string objectId = argument.ConvertTo<string>();
		return target.GetById(objectId);
	}

	private static StatusAssignment GetByGuid_MethodProxy(StatusAssignmentCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid uid = argument.ConvertTo<Guid>();
		return target.GetByGuid(uid);
	}

	private static StatusAssignment Add_MethodProxy(StatusAssignmentCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		StatusAssignmentCreationInformation parameters = argument.ConvertTo<StatusAssignmentCreationInformation>();
		return target.Add(parameters);
	}

	private static bool Remove_MethodProxy(StatusAssignmentCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		StatusAssignment assignment = argument.ConvertTo<StatusAssignment>();
		return target.Remove(assignment);
	}

	private static void Update_MethodProxy(StatusAssignmentCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void SubmitAllStatusUpdates_MethodProxy(StatusAssignmentCollection target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string comment = argument.ConvertTo<string>();
		target.SubmitAllStatusUpdates(comment);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is StatusAssignmentCollection target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "GetTimePhaseByUrl":
			isVoid = false;
			CheckBlockedMethod("GetTimePhaseByUrl", proxyContext);
			return GetTimePhaseByUrl_MethodProxy(target2, xmlargs, proxyContext);
		case "GetTimePhase":
			isVoid = false;
			CheckBlockedMethod("GetTimePhase", proxyContext);
			return GetTimePhase_MethodProxy(target2, xmlargs, proxyContext);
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
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "SubmitAllStatusUpdates":
			isVoid = true;
			CheckBlockedMethod("SubmitAllStatusUpdates", proxyContext);
			SubmitAllStatusUpdates_MethodProxy(target2, xmlargs, proxyContext);
			return null;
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
			ReturnType = typeof(StatusAssignment),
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
			ParameterType = typeof(StatusAssignmentCreationInformation),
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
			ReturnType = typeof(StatusAssignment),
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
			ReturnType = typeof(StatusAssignment),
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
			Name = "GetTimePhase",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.JavaScript | ClientLibraryTargets.Silverlight),
			OriginalName = "GetTimePhase",
			WildcardPath = false,
			ReturnType = typeof(TimePhase),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "start",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(DateTime),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "end",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(DateTime),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "GetTimePhaseByUrl",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful),
			OriginalName = "GetTimePhase",
			WildcardPath = false,
			ReturnType = typeof(TimePhase),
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
		item.Parameters.Add(new ParameterInformation
		{
			Name = "end",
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
			Name = "assignment",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(StatusAssignment),
			ParameterODataType = ODataType.Invalid,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		item = new MethodInformation
		{
			Name = "SubmitAllStatusUpdates",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SubmitAllStatusUpdates",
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
			Name = "comment",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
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
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
	}
}
