using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.WorkflowServices;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(ProjectWorkflowInstance), TargetTypeId = "{558ee349-7165-4962-9ad0-1ada68978876}")]
internal class ProjectWorkflowInstanceServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[6] { "CreatedDate", "Id", "LastSubmittedDate", "WorkflowError", "WorkflowErrorResponseCode", "WorkflowState" };

	private static string[] s_refProperties = new string[3] { "Project", "WorkflowInstance", "WorkflowInstanceOwner" };

	private static Guid s_targetTypeId = new Guid("{558ee349-7165-4962-9ad0-1ada68978876}");

	protected override Type TargetType => typeof(ProjectWorkflowInstance);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.ProjectWorkflowInstance";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	private static WorkflowInstance RestartWorkflow_MethodProxy(ProjectWorkflowInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.RestartWorkflow();
	}

	private static WorkflowInstance RestartWorkflowSkipToStage_MethodProxy(ProjectWorkflowInstance target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		Guid stageId = DataConverter.ToGuid(argument, proxyContext);
		return target.RestartWorkflowSkipToStage(stageId);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectWorkflowInstance target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "RestartWorkflow":
			isVoid = false;
			CheckBlockedMethod("RestartWorkflow", proxyContext);
			return RestartWorkflow_MethodProxy(target2, xmlargs, proxyContext);
		case "RestartWorkflowSkipToStage":
			isVoid = false;
			CheckBlockedMethod("RestartWorkflowSkipToStage", proxyContext);
			return RestartWorkflowSkipToStage_MethodProxy(target2, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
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
		if (!(target is ProjectWorkflowInstance projectWorkflowInstance))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "CreatedDate":
			CheckBlockedGetProperty("CreatedDate", proxyContext);
			return projectWorkflowInstance.CreatedDate;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return projectWorkflowInstance.Id;
		case "LastSubmittedDate":
			CheckBlockedGetProperty("LastSubmittedDate", proxyContext);
			return projectWorkflowInstance.LastSubmittedDate;
		case "Project":
			CheckBlockedGetProperty("Project", proxyContext);
			return projectWorkflowInstance.Project;
		case "WorkflowError":
			CheckBlockedGetProperty("WorkflowError", proxyContext);
			return projectWorkflowInstance.WorkflowError;
		case "WorkflowErrorResponseCode":
			CheckBlockedGetProperty("WorkflowErrorResponseCode", proxyContext);
			return projectWorkflowInstance.WorkflowErrorResponseCode;
		case "WorkflowInstance":
			CheckBlockedGetProperty("WorkflowInstance", proxyContext);
			return projectWorkflowInstance.WorkflowInstance;
		case "WorkflowInstanceOwner":
			CheckBlockedGetProperty("WorkflowInstanceOwner", proxyContext);
			return projectWorkflowInstance.WorkflowInstanceOwner;
		case "WorkflowState":
			CheckBlockedGetProperty("WorkflowState", proxyContext);
			return projectWorkflowInstance.WorkflowState;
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
		if (!(target is ProjectWorkflowInstance projectWorkflowInstance))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "CreatedDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CreatedDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, projectWorkflowInstance.CreatedDate, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, projectWorkflowInstance.Id, proxyContext);
			break;
		case "LastSubmittedDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LastSubmittedDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, projectWorkflowInstance.LastSubmittedDate, proxyContext);
			break;
		case "Project":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Project", proxyContext);
			flag = true;
			WriteQueryResult(writer, projectWorkflowInstance.Project, field.ObjectQuery, proxyContext);
			break;
		case "WorkflowError":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkflowError", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectWorkflowInstance.WorkflowError, proxyContext);
			break;
		case "WorkflowErrorResponseCode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkflowErrorResponseCode", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectWorkflowInstance.WorkflowErrorResponseCode, proxyContext);
			break;
		case "WorkflowInstance":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkflowInstance", proxyContext);
			flag = true;
			WriteQueryResult(writer, projectWorkflowInstance.WorkflowInstance, field.ObjectQuery, proxyContext);
			break;
		case "WorkflowInstanceOwner":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkflowInstanceOwner", proxyContext);
			flag = true;
			WriteQueryResult(writer, projectWorkflowInstance.WorkflowInstanceOwner, field.ObjectQuery, proxyContext);
			break;
		case "WorkflowState":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkflowState", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, projectWorkflowInstance.WorkflowState, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is ProjectWorkflowInstance projectWorkflowInstance)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CreatedDate", proxyContext);
			writer.WriteName("CreatedDate");
			proxyContext.BeginPerformanceMarker("CreatedDate");
			DataConverter.WriteDateTime(writer, projectWorkflowInstance.CreatedDate, proxyContext);
			proxyContext.EndPerformanceMarker("CreatedDate");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, projectWorkflowInstance.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("LastSubmittedDate", proxyContext);
			writer.WriteName("LastSubmittedDate");
			proxyContext.BeginPerformanceMarker("LastSubmittedDate");
			DataConverter.WriteDateTime(writer, projectWorkflowInstance.LastSubmittedDate, proxyContext);
			proxyContext.EndPerformanceMarker("LastSubmittedDate");
			CheckBlockedGetProperty("WorkflowError", proxyContext);
			writer.WriteName("WorkflowError");
			proxyContext.BeginPerformanceMarker("WorkflowError");
			DataConverter.WriteString(writer, projectWorkflowInstance.WorkflowError, proxyContext);
			proxyContext.EndPerformanceMarker("WorkflowError");
			CheckBlockedGetProperty("WorkflowErrorResponseCode", proxyContext);
			writer.WriteName("WorkflowErrorResponseCode");
			proxyContext.BeginPerformanceMarker("WorkflowErrorResponseCode");
			DataConverter.WriteInt32(writer, projectWorkflowInstance.WorkflowErrorResponseCode, proxyContext);
			proxyContext.EndPerformanceMarker("WorkflowErrorResponseCode");
			CheckBlockedGetProperty("WorkflowState", proxyContext);
			writer.WriteName("WorkflowState");
			proxyContext.BeginPerformanceMarker("WorkflowState");
			DataConverter.WriteEnum(writer, projectWorkflowInstance.WorkflowState, proxyContext);
			proxyContext.EndPerformanceMarker("WorkflowState");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is ProjectWorkflowInstance projectWorkflowInstance))
		{
			return null;
		}
		return "0f6e5d29-4695-42ae-bdcd-fe4924010a1a:" + projectWorkflowInstance.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is ProjectWorkflowInstance projectWorkflowInstance))
		{
			return null;
		}
		return projectWorkflowInstance.UrlPath;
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

	private static WorkflowInstance RestartWorkflow_MethodProxy(ProjectWorkflowInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.RestartWorkflow();
	}

	private static WorkflowInstance RestartWorkflowSkipToStage_MethodProxy(ProjectWorkflowInstance target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		Guid stageId = argument.ConvertTo<Guid>();
		return target.RestartWorkflowSkipToStage(stageId);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectWorkflowInstance target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "RestartWorkflow":
			isVoid = false;
			CheckBlockedMethod("RestartWorkflow", proxyContext);
			return RestartWorkflow_MethodProxy(target2, xmlargs, proxyContext);
		case "RestartWorkflowSkipToStage":
			isVoid = false;
			CheckBlockedMethod("RestartWorkflowSkipToStage", proxyContext);
			return RestartWorkflowSkipToStage_MethodProxy(target2, xmlargs, proxyContext);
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
		yield return new MethodInformation
		{
			Name = "RestartWorkflow",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RestartWorkflow",
			WildcardPath = false,
			ReturnType = typeof(WorkflowInstance),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		MethodInformation item = new MethodInformation
		{
			Name = "RestartWorkflowSkipToStage",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "RestartWorkflowSkipToStage",
			WildcardPath = false,
			ReturnType = typeof(WorkflowInstance),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "stageId",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(Guid),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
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
			Name = "CreatedDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "CreatedDate",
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
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "Id",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LastSubmittedDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "LastSubmittedDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Project",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Project),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Project",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowError",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WorkflowError",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowErrorResponseCode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "WorkflowErrorResponseCode",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowInstance",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(WorkflowInstance),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WorkflowInstance",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowInstanceOwner",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WorkflowInstanceOwner",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowState",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Workflow.StageStatus),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = Workflow.StageStatus.NotStarted,
			OriginalName = "WorkflowState",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
