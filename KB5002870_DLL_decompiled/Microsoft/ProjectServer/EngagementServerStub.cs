using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(Engagement), TargetTypeId = "{3998b151-000c-43ef-8d47-4f79ec2ddfe9}")]
internal class EngagementServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[8] { "CreatedDate", "Description", "Id", "Modified", "ReviewedDate", "Status", "SubmittedDate", "TimephasedEditsOnly" };

	private static string[] s_refProperties = new string[6] { "Comments", "ModifiedBy", "Project", "Resource", "ReviewedBy", "SubmittedBy" };

	private static Guid s_targetTypeId = new Guid("{3998b151-000c-43ef-8d47-4f79ec2ddfe9}");

	protected override Type TargetType => typeof(Engagement);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.Engagement";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void RESTfulUpdate_MethodProxy(Engagement target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.RESTfulUpdate();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is Engagement target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "RESTfulUpdate")
		{
			isVoid = true;
			CheckBlockedMethod("RESTfulUpdate", proxyContext);
			RESTfulUpdate_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is Engagement engagement))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Comments":
			CheckBlockedGetProperty("Comments", proxyContext);
			return engagement.Comments;
		case "CreatedDate":
			CheckBlockedGetProperty("CreatedDate", proxyContext);
			return engagement.CreatedDate;
		case "Description":
			CheckBlockedGetProperty("Description", proxyContext);
			return engagement.Description;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return engagement.Id;
		case "Modified":
			CheckBlockedGetProperty("Modified", proxyContext);
			return engagement.Modified;
		case "ModifiedBy":
			CheckBlockedGetProperty("ModifiedBy", proxyContext);
			return engagement.ModifiedBy;
		case "Project":
			CheckBlockedGetProperty("Project", proxyContext);
			return engagement.Project;
		case "Resource":
			CheckBlockedGetProperty("Resource", proxyContext);
			return engagement.Resource;
		case "ReviewedBy":
			CheckBlockedGetProperty("ReviewedBy", proxyContext);
			return engagement.ReviewedBy;
		case "ReviewedDate":
			CheckBlockedGetProperty("ReviewedDate", proxyContext);
			return engagement.ReviewedDate;
		case "Status":
			CheckBlockedGetProperty("Status", proxyContext);
			return engagement.Status;
		case "SubmittedBy":
			CheckBlockedGetProperty("SubmittedBy", proxyContext);
			return engagement.SubmittedBy;
		case "SubmittedDate":
			CheckBlockedGetProperty("SubmittedDate", proxyContext);
			return engagement.SubmittedDate;
		case "TimephasedEditsOnly":
			CheckBlockedGetProperty("TimephasedEditsOnly", proxyContext);
			return engagement.TimephasedEditsOnly;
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
		if (!(target is Engagement engagement))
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
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			engagement.Description = DataConverter.ToString(node, proxyContext);
			break;
		case "Resource":
			CheckBlockedSetProperty("Resource", proxyContext);
			engagement.Resource = DataConverter.GetObject<EnterpriseResource>(node, proxyContext);
			break;
		case "Status":
			CheckBlockedSetProperty("Status", proxyContext);
			engagement.Status = DataConverter.ToEnum<EngagementStatus>(node, proxyContext);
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
		if (!(target is Engagement engagement))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Comments":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Comments", proxyContext);
			flag = true;
			WriteQueryResult(writer, engagement.Comments, field.ObjectQuery, proxyContext);
			break;
		case "CreatedDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CreatedDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, engagement.CreatedDate, proxyContext);
			break;
		case "Description":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Description", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, engagement.Description, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, engagement.Id, proxyContext);
			break;
		case "Modified":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Modified", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, engagement.Modified, proxyContext);
			break;
		case "ModifiedBy":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ModifiedBy", proxyContext);
			flag = true;
			WriteQueryResult(writer, engagement.ModifiedBy, field.ObjectQuery, proxyContext);
			break;
		case "Project":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Project", proxyContext);
			flag = true;
			WriteQueryResult(writer, engagement.Project, field.ObjectQuery, proxyContext);
			break;
		case "Resource":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Resource", proxyContext);
			flag = true;
			WriteQueryResult(writer, engagement.Resource, field.ObjectQuery, proxyContext);
			break;
		case "ReviewedBy":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ReviewedBy", proxyContext);
			flag = true;
			WriteQueryResult(writer, engagement.ReviewedBy, field.ObjectQuery, proxyContext);
			break;
		case "ReviewedDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ReviewedDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, engagement.ReviewedDate, proxyContext);
			break;
		case "Status":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Status", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, engagement.Status, proxyContext);
			break;
		case "SubmittedBy":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SubmittedBy", proxyContext);
			flag = true;
			WriteQueryResult(writer, engagement.SubmittedBy, field.ObjectQuery, proxyContext);
			break;
		case "SubmittedDate":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("SubmittedDate", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, engagement.SubmittedDate, proxyContext);
			break;
		case "TimephasedEditsOnly":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TimephasedEditsOnly", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, engagement.TimephasedEditsOnly, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is Engagement engagement)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("CreatedDate", proxyContext);
			writer.WriteName("CreatedDate");
			proxyContext.BeginPerformanceMarker("CreatedDate");
			DataConverter.WriteDateTime(writer, engagement.CreatedDate, proxyContext);
			proxyContext.EndPerformanceMarker("CreatedDate");
			CheckBlockedGetProperty("Description", proxyContext);
			writer.WriteName("Description");
			proxyContext.BeginPerformanceMarker("Description");
			DataConverter.WriteString(writer, engagement.Description, proxyContext);
			proxyContext.EndPerformanceMarker("Description");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, engagement.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("Modified", proxyContext);
			writer.WriteName("Modified");
			proxyContext.BeginPerformanceMarker("Modified");
			DataConverter.WriteDateTime(writer, engagement.Modified, proxyContext);
			proxyContext.EndPerformanceMarker("Modified");
			CheckBlockedGetProperty("ReviewedDate", proxyContext);
			writer.WriteName("ReviewedDate");
			proxyContext.BeginPerformanceMarker("ReviewedDate");
			DataConverter.WriteDateTime(writer, engagement.ReviewedDate, proxyContext);
			proxyContext.EndPerformanceMarker("ReviewedDate");
			CheckBlockedGetProperty("Status", proxyContext);
			writer.WriteName("Status");
			proxyContext.BeginPerformanceMarker("Status");
			DataConverter.WriteEnum(writer, engagement.Status, proxyContext);
			proxyContext.EndPerformanceMarker("Status");
			CheckBlockedGetProperty("SubmittedDate", proxyContext);
			writer.WriteName("SubmittedDate");
			proxyContext.BeginPerformanceMarker("SubmittedDate");
			DataConverter.WriteDateTime(writer, engagement.SubmittedDate, proxyContext);
			proxyContext.EndPerformanceMarker("SubmittedDate");
			CheckBlockedGetProperty("TimephasedEditsOnly", proxyContext);
			writer.WriteName("TimephasedEditsOnly");
			proxyContext.BeginPerformanceMarker("TimephasedEditsOnly");
			DataConverter.WriteBoolean(writer, engagement.TimephasedEditsOnly, proxyContext);
			proxyContext.EndPerformanceMarker("TimephasedEditsOnly");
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

	private static void RESTfulUpdate_MethodProxy(Engagement target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.RESTfulUpdate();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is Engagement target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "RESTfulUpdate")
		{
			isVoid = true;
			CheckBlockedMethod("RESTfulUpdate", proxyContext);
			RESTfulUpdate_MethodProxy(target2, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is Engagement engagement))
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
		case "Description":
			CheckBlockedSetProperty("Description", proxyContext);
			engagement.Description = node.ConvertTo<string>();
			break;
		case "Resource":
			CheckBlockedSetProperty("Resource", proxyContext);
			engagement.Resource = node.ConvertTo<EnterpriseResource>();
			break;
		case "Status":
			CheckBlockedSetProperty("Status", proxyContext);
			engagement.Status = node.ConvertTo<EngagementStatus>();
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
			Name = "Comments",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EngagementCommentCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Comments",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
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
			Name = "Modified",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "Modified",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ModifiedBy",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ModifiedBy",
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
			Name = "Resource",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EnterpriseResource),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Resource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ReviewedBy",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ReviewedBy",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ReviewedDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "ReviewedDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Status",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(EngagementStatus),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = EngagementStatus.Approved,
			OriginalName = "Status",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SubmittedBy",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SubmittedBy",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "SubmittedDate",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "SubmittedDate",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TimephasedEditsOnly",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "TimephasedEditsOnly",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
