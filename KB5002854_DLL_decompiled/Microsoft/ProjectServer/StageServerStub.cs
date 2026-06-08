using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(Stage), TargetTypeId = "{d45d3ac9-ceb1-4a08-be32-ef74573a02e9}")]
internal class StageServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[6] { "Behavior", "CheckInRequired", "Description", "Id", "Name", "SubmitDescription" };

	private static string[] s_refProperties = new string[4] { "CustomFields", "Phase", "ProjectDetailPages", "WorkflowStatusPage" };

	private static Guid s_targetTypeId = new Guid("{d45d3ac9-ceb1-4a08-be32-ef74573a02e9}");

	protected override Type TargetType => typeof(Stage);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.Stage";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Update_MethodProxy(Stage target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(Stage target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is Stage target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
			return null;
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
		if (!(target is Stage stage))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Behavior":
			CheckBlockedGetProperty("Behavior", proxyContext);
			return stage.Behavior;
		case "CheckInRequired":
			CheckBlockedGetProperty("CheckInRequired", proxyContext);
			return stage.CheckInRequired;
		case "CustomFields":
			CheckBlockedGetProperty("CustomFields", proxyContext);
			return stage.CustomFields;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return stage.Description;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return stage.Id;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return stage.Name;
		case "Phase":
			CheckBlockedGetProperty("Phase", proxyContext);
			return stage.Phase;
		case "ProjectDetailPages":
			CheckBlockedGetProperty("ProjectDetailPages", proxyContext);
			return stage.ProjectDetailPages;
		case "SubmitDescription":
			CheckBlockedGetProperty("SubmitDescription", proxyContext);
			return stage.SubmitDescription;
		case "WorkflowStatusPage":
			CheckBlockedGetProperty("WorkflowStatusPage", proxyContext);
			return stage.WorkflowStatusPage;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is Stage stage))
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Behavior":
			CheckBlockedSetProperty("Behavior", proxyContext);
			stage.Behavior = DataConverter.ToEnum<StrategicImpactBehavior>(node, proxyContext);
			break;
		case "CheckInRequired":
			CheckBlockedSetProperty("CheckInRequired", proxyContext);
			stage.CheckInRequired = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			stage.Description = DataConverter.ToString(node, proxyContext);
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			stage.Name = DataConverter.ToString(node, proxyContext);
			break;
		case "Phase":
			CheckBlockedSetProperty("Phase", proxyContext);
			stage.Phase = DataConverter.GetObject<Phase>(node, proxyContext);
			break;
		case "SubmitDescription":
			CheckBlockedSetProperty("SubmitDescription", proxyContext);
			stage.SubmitDescription = DataConverter.ToString(node, proxyContext);
			break;
		case "WorkflowStatusPage":
			CheckBlockedSetProperty("WorkflowStatusPage", proxyContext);
			stage.WorkflowStatusPage = DataConverter.GetObject<ProjectDetailPage>(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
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
		if (!(target is Stage stage))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Behavior":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Behavior", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, stage.Behavior, proxyContext);
			break;
		case "CheckInRequired":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CheckInRequired", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, stage.CheckInRequired, proxyContext);
			break;
		case "CustomFields":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CustomFields", proxyContext);
			flag = true;
			WriteQueryResult(writer, stage.CustomFields, field.ObjectQuery, proxyContext);
			break;
		case "Description":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Description", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, stage.Description, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, stage.Id, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, stage.Name, proxyContext);
			break;
		case "Phase":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Phase", proxyContext);
			flag = true;
			WriteQueryResult(writer, stage.Phase, field.ObjectQuery, proxyContext);
			break;
		case "ProjectDetailPages":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectDetailPages", proxyContext);
			flag = true;
			WriteQueryResult(writer, stage.ProjectDetailPages, field.ObjectQuery, proxyContext);
			break;
		case "SubmitDescription":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SubmitDescription", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, stage.SubmitDescription, proxyContext);
			break;
		case "WorkflowStatusPage":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkflowStatusPage", proxyContext);
			flag = true;
			WriteQueryResult(writer, stage.WorkflowStatusPage, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is Stage stage)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Behavior", proxyContext);
			writer.WriteName("Behavior");
			proxyContext.BeginPerformanceMarker("Behavior");
			DataConverter.WriteEnum(writer, stage.Behavior, proxyContext);
			proxyContext.EndPerformanceMarker("Behavior");
			CheckBlockedGetProperty("CheckInRequired", proxyContext);
			writer.WriteName("CheckInRequired");
			proxyContext.BeginPerformanceMarker("CheckInRequired");
			DataConverter.WriteBoolean(writer, stage.CheckInRequired, proxyContext);
			proxyContext.EndPerformanceMarker("CheckInRequired");
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, stage.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, stage.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, stage.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("SubmitDescription", proxyContext);
			writer.WriteName("SubmitDescription");
			proxyContext.BeginPerformanceMarker("SubmitDescription");
			DataConverter.WriteString(writer, stage.SubmitDescription, proxyContext);
			proxyContext.EndPerformanceMarker("SubmitDescription");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is Stage stage))
		{
			return null;
		}
		return "dd9ac53e-d7de-4da5-9e3e-ed951376f600:" + stage.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is Stage stage))
		{
			return null;
		}
		return stage.UrlPath;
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

	private static void Update_MethodProxy(Stage target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(Stage target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is Stage target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		case "DeleteObject":
			isVoid = true;
			CheckBlockedMethod("DeleteObject", proxyContext);
			DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		default:
			return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
		}
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is Stage stage))
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Behavior":
			CheckBlockedSetProperty("Behavior", proxyContext);
			stage.Behavior = node.ConvertTo<StrategicImpactBehavior>();
			break;
		case "CheckInRequired":
			CheckBlockedSetProperty("CheckInRequired", proxyContext);
			stage.CheckInRequired = node.ConvertTo<bool>();
			break;
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			stage.Description = node.ConvertTo<string>();
			break;
		case "Name":
			CheckBlockedSetProperty("Name", proxyContext);
			stage.Name = node.ConvertTo<string>();
			break;
		case "Phase":
			CheckBlockedSetProperty("Phase", proxyContext);
			stage.Phase = node.ConvertTo<Phase>();
			break;
		case "SubmitDescription":
			CheckBlockedSetProperty("SubmitDescription", proxyContext);
			stage.SubmitDescription = node.ConvertTo<string>();
			break;
		case "WorkflowStatusPage":
			CheckBlockedSetProperty("WorkflowStatusPage", proxyContext);
			stage.WorkflowStatusPage = node.ConvertTo<ProjectDetailPage>();
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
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
		yield return new MethodInformation
		{
			Name = "Update",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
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
			Name = "Behavior",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(StrategicImpactBehavior),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = StrategicImpactBehavior.NotSpecified,
			OriginalName = "Behavior",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CheckInRequired",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "CheckInRequired",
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
			PropertyType = typeof(StageCustomFieldCollection),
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
			Name = "Description",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Description",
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
			Name = "Name",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Name",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Phase",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Phase),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Phase",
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
			PropertyType = typeof(StageDetailPageCollection),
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
			Name = "SubmitDescription",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SubmitDescription",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkflowStatusPage",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(ProjectDetailPage),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WorkflowStatusPage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
