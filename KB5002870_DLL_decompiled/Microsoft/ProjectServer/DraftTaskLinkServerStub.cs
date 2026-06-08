using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Scheduling;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(DraftTaskLink), TargetTypeId = "{cd90b992-1932-4c4c-a4d8-299b9f9ed079}")]
internal class DraftTaskLinkServerStub : TaskLinkServerStub
{
	private static string[] s_valueProperties = new string[6] { "DependencyType", "EndId", "LinkLagDuration", "PredecessorTaskId", "StartId", "SuccessorTaskId" };

	private static string[] s_refProperties = new string[2] { "End", "Start" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[2] { "EndId", "StartId" };

	private static Guid s_targetTypeId = new Guid("{cd90b992-1932-4c4c-a4d8-299b9f9ed079}");

	protected override Type TargetType => typeof(DraftTaskLink);

	protected override Type TargetBaseType => typeof(TaskLink);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.DraftTaskLink";

	protected override string PutUpdateMethodName => "RESTfulUpdate";

	protected override string PatchUpdateMethodName => "RESTfulUpdate";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void RESTfulUpdate_MethodProxy(DraftTaskLink target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.RESTfulUpdate();
	}

	private static void DeleteObject_MethodProxy(DraftTaskLink target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is DraftTaskLink target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "RESTfulUpdate":
			isVoid = true;
			CheckBlockedMethod("RESTfulUpdate", proxyContext);
			RESTfulUpdate_MethodProxy(target2, xmlargs, proxyContext);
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
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is DraftTaskLink draftTaskLink))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "DependencyType":
			CheckBlockedGetProperty("DependencyType", proxyContext);
			return draftTaskLink.DependencyType;
		case "End":
			CheckBlockedGetProperty("End", proxyContext);
			return draftTaskLink.End;
		case "EndId":
			CheckBlockedGetProperty("EndId", proxyContext);
			return draftTaskLink.EndId;
		case "LinkLagDuration":
			CheckBlockedGetProperty("LinkLagDuration", proxyContext);
			return draftTaskLink.LinkLagDuration;
		case "PredecessorTaskId":
			CheckBlockedGetProperty("PredecessorTaskId", proxyContext);
			return draftTaskLink.PredecessorTaskId;
		case "Start":
			CheckBlockedGetProperty("Start", proxyContext);
			return draftTaskLink.Start;
		case "StartId":
			CheckBlockedGetProperty("StartId", proxyContext);
			return draftTaskLink.StartId;
		case "SuccessorTaskId":
			CheckBlockedGetProperty("SuccessorTaskId", proxyContext);
			return draftTaskLink.SuccessorTaskId;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is DraftTaskLink draftTaskLink))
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
		case "DependencyType":
			CheckBlockedSetProperty("DependencyType", proxyContext);
			draftTaskLink.DependencyType = DataConverter.ToEnum<DependencyType>(node, proxyContext);
			break;
		case "LinkLagDuration":
			CheckBlockedSetProperty("LinkLagDuration", proxyContext);
			draftTaskLink.LinkLagDuration = DataConverter.ToString(node, proxyContext);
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

	protected override bool ExcludeFromDefaultRetrieve(string propName)
	{
		if (Array.IndexOf(s_excludeFromDefaultRetrieveProperties, propName) >= 0)
		{
			return true;
		}
		return base.ExcludeFromDefaultRetrieve(propName);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (!(target is DraftTaskLink draftTaskLink))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "DependencyType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DependencyType", proxyContext);
			flag = true;
			DataConverter.WriteEnum<DependencyType>(writer, draftTaskLink.DependencyType, proxyContext);
			break;
		case "End":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("End", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftTaskLink.End, field.ObjectQuery, proxyContext);
			break;
		case "EndId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("EndId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, draftTaskLink.EndId, proxyContext);
			break;
		case "LinkLagDuration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LinkLagDuration", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftTaskLink.LinkLagDuration, proxyContext);
			break;
		case "PredecessorTaskId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PredecessorTaskId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, draftTaskLink.PredecessorTaskId, proxyContext);
			break;
		case "Start":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Start", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftTaskLink.Start, field.ObjectQuery, proxyContext);
			break;
		case "StartId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, draftTaskLink.StartId, proxyContext);
			break;
		case "SuccessorTaskId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SuccessorTaskId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, draftTaskLink.SuccessorTaskId, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (target is DraftTaskLink draftTaskLink)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("DependencyType", proxyContext);
			writer.WriteName("DependencyType");
			proxyContext.BeginPerformanceMarker("DependencyType");
			DataConverter.WriteEnum<DependencyType>(writer, draftTaskLink.DependencyType, proxyContext);
			proxyContext.EndPerformanceMarker("DependencyType");
			CheckBlockedGetProperty("LinkLagDuration", proxyContext);
			writer.WriteName("LinkLagDuration");
			proxyContext.BeginPerformanceMarker("LinkLagDuration");
			DataConverter.WriteString(writer, draftTaskLink.LinkLagDuration, proxyContext);
			proxyContext.EndPerformanceMarker("LinkLagDuration");
			CheckBlockedGetProperty("PredecessorTaskId", proxyContext);
			writer.WriteName("PredecessorTaskId");
			proxyContext.BeginPerformanceMarker("PredecessorTaskId");
			DataConverter.WriteGuid(writer, draftTaskLink.PredecessorTaskId, proxyContext);
			proxyContext.EndPerformanceMarker("PredecessorTaskId");
			CheckBlockedGetProperty("SuccessorTaskId", proxyContext);
			writer.WriteName("SuccessorTaskId");
			proxyContext.BeginPerformanceMarker("SuccessorTaskId");
			DataConverter.WriteGuid(writer, draftTaskLink.SuccessorTaskId, proxyContext);
			proxyContext.EndPerformanceMarker("SuccessorTaskId");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is DraftTaskLink draftTaskLink))
		{
			return null;
		}
		return "9c4eae5b-caee-478d-9b90-0c355e0a1bac:" + draftTaskLink.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is DraftTaskLink draftTaskLink))
		{
			return null;
		}
		return draftTaskLink.UrlPath;
	}

	protected override string GetObjectVersion(object target)
	{
		if (!(target is DraftTaskLink draftTaskLink))
		{
			return null;
		}
		return draftTaskLink.ObjectVersion;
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

	private static void RESTfulUpdate_MethodProxy(DraftTaskLink target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.RESTfulUpdate();
	}

	private static void DeleteObject_MethodProxy(DraftTaskLink target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is DraftTaskLink target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "RESTfulUpdate":
			isVoid = true;
			CheckBlockedMethod("RESTfulUpdate", proxyContext);
			RESTfulUpdate_MethodProxy(target2, xmlargs, proxyContext);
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
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is DraftTaskLink draftTaskLink))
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
		case "DependencyType":
			CheckBlockedSetProperty("DependencyType", proxyContext);
			draftTaskLink.DependencyType = node.ConvertTo<DependencyType>();
			break;
		case "LinkLagDuration":
			CheckBlockedSetProperty("LinkLagDuration", proxyContext);
			draftTaskLink.LinkLagDuration = node.ConvertTo<string>();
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
			Name = "RESTfulUpdate",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful,
			OriginalName = "RESTfulUpdate",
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
			Name = "DependencyType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DependencyType),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (object)(DependencyType)0,
			OriginalName = "DependencyType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "End",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DraftTask),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "End",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "EndId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = false,
			DefaultValue = default(Guid),
			OriginalName = "EndId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LinkLagDuration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "LinkLagDuration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PredecessorTaskId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "PredecessorTaskId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Start",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DraftTask),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Start",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "StartId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = false,
			DefaultValue = default(Guid),
			OriginalName = "StartId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SuccessorTaskId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(Guid),
			OriginalName = "SuccessorTaskId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
