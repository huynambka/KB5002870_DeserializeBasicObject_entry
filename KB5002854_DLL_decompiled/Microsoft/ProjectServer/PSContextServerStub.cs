using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(PSContext), TargetTypeId = "{3a609e5f-e2a1-497c-87a2-e5e8a781c096}")]
internal class PSContextServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[5] { "EngagementsTimephasedPageSize", "EnterpriseResourcesPageSize", "IsDelegate", "IsReadOnly", "ProjectsPageSize" };

	private static string[] s_refProperties = new string[18]
	{
		"Calendars", "CustomFields", "EnterpriseProjectTypes", "EnterpriseResources", "EntityTypes", "EventHandlers", "Events", "LookupTables", "Phases", "ProjectDetailPages",
		"Projects", "ProjectWorkflowInstances", "Settings", "Stages", "TimeSheetPeriods", "UserPermissions", "WorkflowActivities", "WorkflowDesigner"
	};

	private static Guid s_targetTypeId = new Guid("{3a609e5f-e2a1-497c-87a2-e5e8a781c096}");

	protected override Type TargetType => typeof(PSContext);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.ProjectServer";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void StopDelegation_MethodProxy(PSContext target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.StopDelegation();
	}

	private static DeletedPublishedAssignmentCollection GetDeletedPublishedAssignments_MethodProxy(PSContext target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		DateTime deletedDate = DataConverter.ToDateTime(argument, proxyContext);
		return target.GetDeletedPublishedAssignments(deletedDate);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PSContext target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "StopDelegation":
			isVoid = true;
			CheckBlockedMethod("StopDelegation", proxyContext);
			StopDelegation_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "GetDeletedPublishedAssignments":
			isVoid = false;
			CheckBlockedMethod("GetDeletedPublishedAssignments", proxyContext);
			return GetDeletedPublishedAssignments_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is PSContext pSContext))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Calendars":
			CheckBlockedGetProperty("Calendars", proxyContext);
			return pSContext.Calendars;
		case "CustomFields":
			CheckBlockedGetProperty("CustomFields", proxyContext);
			return pSContext.CustomFields;
		case "EngagementsTimephasedPageSize":
			CheckBlockedGetProperty("EngagementsTimephasedPageSize", proxyContext);
			return pSContext.EngagementsTimephasedPageSize;
		case "EnterpriseProjectTypes":
			CheckBlockedGetProperty("EnterpriseProjectTypes", proxyContext);
			return pSContext.EnterpriseProjectTypes;
		case "EnterpriseResources":
			CheckBlockedGetProperty("EnterpriseResources", proxyContext);
			return pSContext.EnterpriseResources;
		case "EnterpriseResourcesPageSize":
			CheckBlockedGetProperty("EnterpriseResourcesPageSize", proxyContext);
			return pSContext.EnterpriseResourcesPageSize;
		case "EntityTypes":
			CheckBlockedGetProperty("EntityTypes", proxyContext);
			return pSContext.EntityTypes;
		case "EventHandlers":
			CheckBlockedGetProperty("EventHandlers", proxyContext);
			return pSContext.EventHandlers;
		case "Events":
			CheckBlockedGetProperty("Events", proxyContext);
			return pSContext.Events;
		case "IsDelegate":
			CheckBlockedGetProperty("IsDelegate", proxyContext);
			return pSContext.IsDelegate;
		case "IsReadOnly":
			CheckBlockedGetProperty("IsReadOnly", proxyContext);
			return pSContext.IsReadOnly;
		case "LookupTables":
			CheckBlockedGetProperty("LookupTables", proxyContext);
			return pSContext.LookupTables;
		case "Phases":
			CheckBlockedGetProperty("Phases", proxyContext);
			return pSContext.Phases;
		case "ProjectDetailPages":
			CheckBlockedGetProperty("ProjectDetailPages", proxyContext);
			return pSContext.ProjectDetailPages;
		case "Projects":
			CheckBlockedGetProperty("Projects", proxyContext);
			return pSContext.Projects;
		case "ProjectsPageSize":
			CheckBlockedGetProperty("ProjectsPageSize", proxyContext);
			return pSContext.ProjectsPageSize;
		case "ProjectWorkflowInstances":
			CheckBlockedGetProperty("ProjectWorkflowInstances", proxyContext);
			return pSContext.ProjectWorkflowInstances;
		case "Settings":
			CheckBlockedGetProperty("Settings", proxyContext);
			return pSContext.ServerSettings;
		case "Stages":
			CheckBlockedGetProperty("Stages", proxyContext);
			return pSContext.Stages;
		case "TimeSheetPeriods":
			CheckBlockedGetProperty("TimeSheetPeriods", proxyContext);
			return pSContext.TimeSheetPeriods;
		case "UserPermissions":
			CheckBlockedGetProperty("UserPermissions", proxyContext);
			return pSContext.UserPermissions;
		case "WorkflowActivities":
			CheckBlockedGetProperty("WorkflowActivities", proxyContext);
			return pSContext.WorkflowActivities;
		case "WorkflowDesigner":
			CheckBlockedGetProperty("WorkflowDesigner", proxyContext);
			return pSContext.WorkflowDesigner;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	private static PSContext PSContext_ConProxy(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return new PSContext();
	}

	protected override object InvokeConstructor(XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return PSContext_ConProxy(xmlargs, proxyContext);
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
		if (!(target is PSContext pSContext))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Calendars":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Calendars", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.Calendars, field.ObjectQuery, proxyContext);
			break;
		case "CustomFields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomFields", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.CustomFields, field.ObjectQuery, proxyContext);
			break;
		case "EngagementsTimephasedPageSize":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EngagementsTimephasedPageSize", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, pSContext.EngagementsTimephasedPageSize, proxyContext);
			break;
		case "EnterpriseProjectTypes":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnterpriseProjectTypes", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.EnterpriseProjectTypes, field.ObjectQuery, proxyContext);
			break;
		case "EnterpriseResources":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnterpriseResources", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.EnterpriseResources, field.ObjectQuery, proxyContext);
			break;
		case "EnterpriseResourcesPageSize":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EnterpriseResourcesPageSize", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, pSContext.EnterpriseResourcesPageSize, proxyContext);
			break;
		case "EntityTypes":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EntityTypes", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.EntityTypes, field.ObjectQuery, proxyContext);
			break;
		case "EventHandlers":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EventHandlers", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.EventHandlers, field.ObjectQuery, proxyContext);
			break;
		case "Events":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Events", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.Events, field.ObjectQuery, proxyContext);
			break;
		case "IsDelegate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsDelegate", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, pSContext.IsDelegate, proxyContext);
			break;
		case "IsReadOnly":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsReadOnly", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, pSContext.IsReadOnly, proxyContext);
			break;
		case "LookupTables":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LookupTables", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.LookupTables, field.ObjectQuery, proxyContext);
			break;
		case "Phases":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Phases", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.Phases, field.ObjectQuery, proxyContext);
			break;
		case "ProjectDetailPages":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectDetailPages", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.ProjectDetailPages, field.ObjectQuery, proxyContext);
			break;
		case "Projects":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Projects", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.Projects, field.ObjectQuery, proxyContext);
			break;
		case "ProjectsPageSize":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectsPageSize", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, pSContext.ProjectsPageSize, proxyContext);
			break;
		case "ProjectWorkflowInstances":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectWorkflowInstances", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.ProjectWorkflowInstances, field.ObjectQuery, proxyContext);
			break;
		case "Settings":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Settings", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.ServerSettings, field.ObjectQuery, proxyContext);
			break;
		case "Stages":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Stages", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.Stages, field.ObjectQuery, proxyContext);
			break;
		case "TimeSheetPeriods":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TimeSheetPeriods", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.TimeSheetPeriods, field.ObjectQuery, proxyContext);
			break;
		case "UserPermissions":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UserPermissions", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.UserPermissions, field.ObjectQuery, proxyContext);
			break;
		case "WorkflowActivities":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkflowActivities", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.WorkflowActivities, field.ObjectQuery, proxyContext);
			break;
		case "WorkflowDesigner":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkflowDesigner", proxyContext);
			flag = true;
			WriteQueryResult(writer, pSContext.WorkflowDesigner, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is PSContext pSContext)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("EngagementsTimephasedPageSize", proxyContext);
			writer.WriteName("EngagementsTimephasedPageSize");
			proxyContext.BeginPerformanceMarker("EngagementsTimephasedPageSize");
			DataConverter.WriteInt32(writer, pSContext.EngagementsTimephasedPageSize, proxyContext);
			proxyContext.EndPerformanceMarker("EngagementsTimephasedPageSize");
			CheckBlockedGetProperty("EnterpriseResourcesPageSize", proxyContext);
			writer.WriteName("EnterpriseResourcesPageSize");
			proxyContext.BeginPerformanceMarker("EnterpriseResourcesPageSize");
			DataConverter.WriteInt32(writer, pSContext.EnterpriseResourcesPageSize, proxyContext);
			proxyContext.EndPerformanceMarker("EnterpriseResourcesPageSize");
			CheckBlockedGetProperty("IsDelegate", proxyContext);
			writer.WriteName("IsDelegate");
			proxyContext.BeginPerformanceMarker("IsDelegate");
			DataConverter.WriteBoolean(writer, pSContext.IsDelegate, proxyContext);
			proxyContext.EndPerformanceMarker("IsDelegate");
			CheckBlockedGetProperty("IsReadOnly", proxyContext);
			writer.WriteName("IsReadOnly");
			proxyContext.BeginPerformanceMarker("IsReadOnly");
			DataConverter.WriteBoolean(writer, pSContext.IsReadOnly, proxyContext);
			proxyContext.EndPerformanceMarker("IsReadOnly");
			CheckBlockedGetProperty("ProjectsPageSize", proxyContext);
			writer.WriteName("ProjectsPageSize");
			proxyContext.BeginPerformanceMarker("ProjectsPageSize");
			DataConverter.WriteInt32(writer, pSContext.ProjectsPageSize, proxyContext);
			proxyContext.EndPerformanceMarker("ProjectsPageSize");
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

	private static void StopDelegation_MethodProxy(PSContext target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.StopDelegation();
	}

	private static DeletedPublishedAssignmentCollection GetDeletedPublishedAssignments_MethodProxy(PSContext target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		DateTime deletedDate = argument.ConvertTo<DateTime>();
		return target.GetDeletedPublishedAssignments(deletedDate);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is PSContext target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "StopDelegation":
			isVoid = true;
			CheckBlockedMethod("StopDelegation", proxyContext);
			StopDelegation_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "GetDeletedPublishedAssignments":
			isVoid = false;
			CheckBlockedMethod("GetDeletedPublishedAssignments", proxyContext);
			return GetDeletedPublishedAssignments_MethodProxy(target2, xmlargs, proxyContext);
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	private static PSContext PSContext_ConProxy(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return new PSContext();
	}

	protected override object InvokeConstructor(ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		CheckBlockedMethod(".ctor", proxyContext);
		return PSContext_ConProxy(xmlargs, proxyContext);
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
			Name = ".ctor",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = ".ctor",
			WildcardPath = false,
			ReturnType = null,
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		MethodInformation item = new MethodInformation
		{
			Name = "GetDeletedPublishedAssignments",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "GetDeletedPublishedAssignments",
			WildcardPath = false,
			ReturnType = typeof(DeletedPublishedAssignmentCollection),
			ReturnODataType = ODataType.Feed,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "deletedDate",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(DateTime),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		yield return item;
		yield return new MethodInformation
		{
			Name = "StopDelegation",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "StopDelegation",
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
			Name = "Calendars",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CalendarCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Calendars",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CustomFields",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CustomFieldCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomFields",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EngagementsTimephasedPageSize",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "EngagementsTimephasedPageSize",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnterpriseProjectTypes",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EnterpriseProjectTypeCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EnterpriseProjectTypes",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnterpriseResources",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EnterpriseResourceCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EnterpriseResources",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EnterpriseResourcesPageSize",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "EnterpriseResourcesPageSize",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EntityTypes",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EntityTypes),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EntityTypes",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EventHandlers",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EventHandlerCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "EventHandlers",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Events",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EventCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Events",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsDelegate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsDelegate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsReadOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsReadOnly",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LookupTables",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(LookupTableCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LookupTables",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Phases",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PhaseCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Phases",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectDetailPages",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ProjectDetailPageCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProjectDetailPages",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Projects",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ProjectCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Projects",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectsPageSize",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ProjectsPageSize",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectWorkflowInstances",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ProjectWorkflowInstanceCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProjectWorkflowInstances",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Settings",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(ServerSettings),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ServerSettings",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Stages",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(StageCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Stages",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TimeSheetPeriods",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSheetPeriodCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TimeSheetPeriods",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UserPermissions",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(UserPermissionCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "UserPermissions",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = true,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowActivities",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(WorkflowActivities),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WorkflowActivities",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowDesigner",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(WorkflowDesigner),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WorkflowDesigner",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
