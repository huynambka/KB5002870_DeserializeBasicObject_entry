using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(TaskPlanLink), TargetTypeId = "{edc01722-025d-432a-bed1-4a2aa1faf069}")]
internal class TaskPlanLinkServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[6] { "Created", "GroupId", "Id", "PlanId", "ProjectId", "TaskId" };

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{edc01722-025d-432a-bed1-4a2aa1faf069}");

	protected override Type TargetType => typeof(TaskPlanLink);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.TaskPlanLink";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful;

	private static void DeleteObject_MethodProxy(TaskPlanLink target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TaskPlanLink target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "DeleteObject")
		{
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TaskPlanLink taskPlanLink))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Created":
			CheckBlockedGetProperty("Created", proxyContext);
			return taskPlanLink.Created;
		case "GroupId":
			CheckBlockedGetProperty("GroupId", proxyContext);
			return taskPlanLink.GroupId;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return taskPlanLink.Id;
		case "PlanId":
			CheckBlockedGetProperty("PlanId", proxyContext);
			return taskPlanLink.PlanId;
		case "ProjectId":
			CheckBlockedGetProperty("ProjectId", proxyContext);
			return taskPlanLink.ProjectId;
		case "TaskId":
			CheckBlockedGetProperty("TaskId", proxyContext);
			return taskPlanLink.TaskId;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override bool HasProperty(string propName, bool valueObject)
	{
		if (valueObject && Array.IndexOf(s_valueProperties, propName) >= 0)
		{
			return true;
		}
		if (!valueObject && Array.IndexOf(s_refProperties, propName) >= 0)
		{
			return true;
		}
		return base.HasProperty(propName, valueObject);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		bool flag = false;
		if (!(target is TaskPlanLink taskPlanLink))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Created":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Created", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, taskPlanLink.Created, proxyContext);
			break;
		case "GroupId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("GroupId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, taskPlanLink.GroupId, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, taskPlanLink.Id, proxyContext);
			break;
		case "PlanId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PlanId", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, taskPlanLink.PlanId, proxyContext);
			break;
		case "ProjectId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, taskPlanLink.ProjectId, proxyContext);
			break;
		case "TaskId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TaskId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, taskPlanLink.TaskId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is TaskPlanLink taskPlanLink)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Created", proxyContext);
			writer.WriteName("Created");
			proxyContext.BeginPerformanceMarker("Created");
			DataConverter.WriteDateTime(writer, taskPlanLink.Created, proxyContext);
			proxyContext.EndPerformanceMarker("Created");
			CheckBlockedGetProperty("GroupId", proxyContext);
			writer.WriteName("GroupId");
			proxyContext.BeginPerformanceMarker("GroupId");
			DataConverter.WriteGuid(writer, taskPlanLink.GroupId, proxyContext);
			proxyContext.EndPerformanceMarker("GroupId");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteString(writer, taskPlanLink.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("PlanId", proxyContext);
			writer.WriteName("PlanId");
			proxyContext.BeginPerformanceMarker("PlanId");
			DataConverter.WriteString(writer, taskPlanLink.PlanId, proxyContext);
			proxyContext.EndPerformanceMarker("PlanId");
			CheckBlockedGetProperty("ProjectId", proxyContext);
			writer.WriteName("ProjectId");
			proxyContext.BeginPerformanceMarker("ProjectId");
			DataConverter.WriteGuid(writer, taskPlanLink.ProjectId, proxyContext);
			proxyContext.EndPerformanceMarker("ProjectId");
			CheckBlockedGetProperty("TaskId", proxyContext);
			writer.WriteName("TaskId");
			proxyContext.BeginPerformanceMarker("TaskId");
			DataConverter.WriteGuid(writer, taskPlanLink.TaskId, proxyContext);
			proxyContext.EndPerformanceMarker("TaskId");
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

	private static void DeleteObject_MethodProxy(TaskPlanLink target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TaskPlanLink target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "DeleteObject")
		{
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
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
			Name = "DeleteObject",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "DeleteObject",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
	}

	protected override IEnumerable<PropertyInformation> GetProperties(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (PropertyInformation property in base.GetProperties(proxyContext))
		{
			yield return property;
		}
		yield return new PropertyInformation
		{
			Name = "Created",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Created",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "GroupId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "GroupId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Id",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PlanId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PlanId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "ProjectId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TaskId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "TaskId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
