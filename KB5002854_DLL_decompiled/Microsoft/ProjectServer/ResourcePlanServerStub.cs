using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(ResourcePlan), TargetTypeId = "{bc48b6f5-3436-4e16-8d29-f1f8872b878b}")]
internal class ResourcePlanServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[5] { "Finish", "Id", "Start", "UtilizationDate", "UtilizationType" };

	private static string[] s_refProperties = new string[1] { "Assignments" };

	private static Guid s_targetTypeId = new Guid("{bc48b6f5-3436-4e16-8d29-f1f8872b878b}");

	protected override Type TargetType => typeof(ResourcePlan);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.ResourcePlan";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static QueueJob Update_MethodProxy(ResourcePlan target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.Update();
	}

	private static QueueJob Publish_MethodProxy(ResourcePlan target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.Publish();
	}

	private static QueueJob ForceCheckIn_MethodProxy(ResourcePlan target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.ForceCheckIn();
	}

	private static QueueJob DeleteObject_MethodProxy(ResourcePlan target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		return target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ResourcePlan target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = false;
			CheckBlockedMethod("Update", proxyContext);
			return Update_MethodProxy(target2, xmlargs, proxyContext);
		case "Publish":
			isVoid = false;
			CheckBlockedMethod("Publish", proxyContext);
			return Publish_MethodProxy(target2, xmlargs, proxyContext);
		case "ForceCheckIn":
			isVoid = false;
			CheckBlockedMethod("ForceCheckIn", proxyContext);
			return ForceCheckIn_MethodProxy(target2, xmlargs, proxyContext);
		case "DeleteObject":
			isVoid = false;
			CheckBlockedMethod("DeleteObject", proxyContext);
			return DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is ResourcePlan resourcePlan))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Assignments":
			CheckBlockedGetProperty("Assignments", proxyContext);
			return resourcePlan.Assignments;
		case "Finish":
			CheckBlockedGetProperty("Finish", proxyContext);
			return resourcePlan.Finish;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return resourcePlan.Id;
		case "Start":
			CheckBlockedGetProperty("Start", proxyContext);
			return resourcePlan.Start;
		case "UtilizationDate":
			CheckBlockedGetProperty("UtilizationDate", proxyContext);
			return resourcePlan.UtilizationDate;
		case "UtilizationType":
			CheckBlockedGetProperty("UtilizationType", proxyContext);
			return resourcePlan.UtilizationType;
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
		if (!(target is ResourcePlan resourcePlan))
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
		case "UtilizationDate":
			CheckBlockedSetProperty("UtilizationDate", proxyContext);
			resourcePlan.UtilizationDate = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "UtilizationType":
			CheckBlockedSetProperty("UtilizationType", proxyContext);
			resourcePlan.UtilizationType = DataConverter.ToEnum<Microsoft.Office.Project.Server.Library.ResourcePlan.UtilizationType>(node, proxyContext);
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
		if (!(target is ResourcePlan resourcePlan))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Assignments":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Assignments", proxyContext);
			flag = true;
			WriteQueryResult(writer, resourcePlan.Assignments, field.ObjectQuery, proxyContext);
			break;
		case "Finish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Finish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, resourcePlan.Finish, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, resourcePlan.Id, proxyContext);
			break;
		case "Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Start", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, resourcePlan.Start, proxyContext);
			break;
		case "UtilizationDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UtilizationDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, resourcePlan.UtilizationDate, proxyContext);
			break;
		case "UtilizationType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("UtilizationType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, resourcePlan.UtilizationType, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is ResourcePlan resourcePlan)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Finish", proxyContext);
			writer.WriteName("Finish");
			proxyContext.BeginPerformanceMarker("Finish");
			DataConverter.WriteDateTime(writer, resourcePlan.Finish, proxyContext);
			proxyContext.EndPerformanceMarker("Finish");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, resourcePlan.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("Start", proxyContext);
			writer.WriteName("Start");
			proxyContext.BeginPerformanceMarker("Start");
			DataConverter.WriteDateTime(writer, resourcePlan.Start, proxyContext);
			proxyContext.EndPerformanceMarker("Start");
			CheckBlockedGetProperty("UtilizationDate", proxyContext);
			writer.WriteName("UtilizationDate");
			proxyContext.BeginPerformanceMarker("UtilizationDate");
			DataConverter.WriteDateTime(writer, resourcePlan.UtilizationDate, proxyContext);
			proxyContext.EndPerformanceMarker("UtilizationDate");
			CheckBlockedGetProperty("UtilizationType", proxyContext);
			writer.WriteName("UtilizationType");
			proxyContext.BeginPerformanceMarker("UtilizationType");
			DataConverter.WriteEnum(writer, resourcePlan.UtilizationType, proxyContext);
			proxyContext.EndPerformanceMarker("UtilizationType");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is ResourcePlan resourcePlan))
		{
			return null;
		}
		return "7a215396-6b09-4b16-b3ad-969c191c3a41:" + resourcePlan.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is ResourcePlan resourcePlan))
		{
			return null;
		}
		return resourcePlan.UrlPath;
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

	private static QueueJob Update_MethodProxy(ResourcePlan target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.Update();
	}

	private static QueueJob Publish_MethodProxy(ResourcePlan target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.Publish();
	}

	private static QueueJob ForceCheckIn_MethodProxy(ResourcePlan target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.ForceCheckIn();
	}

	private static QueueJob DeleteObject_MethodProxy(ResourcePlan target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		return target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ResourcePlan target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "Update":
			isVoid = false;
			CheckBlockedMethod("Update", proxyContext);
			return Update_MethodProxy(target2, xmlargs, proxyContext);
		case "Publish":
			isVoid = false;
			CheckBlockedMethod("Publish", proxyContext);
			return Publish_MethodProxy(target2, xmlargs, proxyContext);
		case "ForceCheckIn":
			isVoid = false;
			CheckBlockedMethod("ForceCheckIn", proxyContext);
			return ForceCheckIn_MethodProxy(target2, xmlargs, proxyContext);
		case "DeleteObject":
			isVoid = false;
			CheckBlockedMethod("DeleteObject", proxyContext);
			return DeleteObject_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is ResourcePlan resourcePlan))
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
		case "UtilizationDate":
			CheckBlockedSetProperty("UtilizationDate", proxyContext);
			resourcePlan.UtilizationDate = node.ConvertTo<DateTime>();
			break;
		case "UtilizationType":
			CheckBlockedSetProperty("UtilizationType", proxyContext);
			resourcePlan.UtilizationType = node.ConvertTo<Microsoft.Office.Project.Server.Library.ResourcePlan.UtilizationType>();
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
			ReturnType = typeof(QueueJob),
			ReturnODataType = ODataType.Entity,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		yield return new MethodInformation
		{
			Name = "ForceCheckIn",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "ForceCheckIn",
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
			Name = "Publish",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Publish",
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
			Name = "Assignments",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PlanAssignmentCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Assignments",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Finish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Finish",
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
			Name = "Start",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Start",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UtilizationDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "UtilizationDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "UtilizationType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Microsoft.Office.Project.Server.Library.ResourcePlan.UtilizationType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = Microsoft.Office.Project.Server.Library.ResourcePlan.UtilizationType.FromProjectPlan,
			OriginalName = "UtilizationType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
