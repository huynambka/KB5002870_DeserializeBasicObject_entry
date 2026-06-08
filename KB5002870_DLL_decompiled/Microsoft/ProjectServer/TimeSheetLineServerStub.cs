using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(TimeSheetLine), TargetTypeId = "{826c23f5-fd62-4ffa-9236-8c3916ad1a62}")]
internal class TimeSheetLineServerStub : ServerStub
{
	private static string[] s_valueProperties = new string[10] { "Comment", "Id", "LineClass", "ProjectName", "Status", "TaskName", "TotalWork", "TotalWorkMilliseconds", "TotalWorkTimeSpan", "ValidationType" };

	private static string[] s_refProperties = new string[3] { "Assignment", "TimeSheet", "Work" };

	private static Guid s_targetTypeId = new Guid("{826c23f5-fd62-4ffa-9236-8c3916ad1a62}");

	protected override Type TargetType => typeof(TimeSheetLine);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.TimeSheetLine";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Update_MethodProxy(TimeSheetLine target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(TimeSheetLine target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static void Submit_MethodProxy(TimeSheetLine target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string comment = DataConverter.ToString(argument, proxyContext);
		target.Submit(comment);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TimeSheetLine target2))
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
		case "Submit":
			isVoid = true;
			CheckBlockedMethod("Submit", proxyContext);
			Submit_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is TimeSheetLine timeSheetLine))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "Assignment":
			CheckBlockedGetProperty("Assignment", proxyContext);
			return timeSheetLine.Assignment;
		case "Comment":
			CheckBlockedGetProperty("Comment", proxyContext);
			return timeSheetLine.Comment;
		case "Id":
			CheckBlockedGetProperty("Id", proxyContext);
			return timeSheetLine.Id;
		case "LineClass":
			CheckBlockedGetProperty("LineClass", proxyContext);
			return timeSheetLine.LineClass;
		case "ProjectName":
			CheckBlockedGetProperty("ProjectName", proxyContext);
			return timeSheetLine.ProjectName;
		case "Status":
			CheckBlockedGetProperty("Status", proxyContext);
			return timeSheetLine.Status;
		case "TaskName":
			CheckBlockedGetProperty("TaskName", proxyContext);
			return timeSheetLine.TaskName;
		case "TimeSheet":
			CheckBlockedGetProperty("TimeSheet", proxyContext);
			return timeSheetLine.TimeSheet;
		case "TotalWork":
			CheckBlockedGetProperty("TotalWork", proxyContext);
			return timeSheetLine.TotalWork;
		case "TotalWorkMilliseconds":
			CheckBlockedGetProperty("TotalWorkMilliseconds", proxyContext);
			return timeSheetLine.TotalWorkMilliseconds;
		case "TotalWorkTimeSpan":
			CheckBlockedGetProperty("TotalWorkTimeSpan", proxyContext);
			return timeSheetLine.TotalWorkTimeSpan;
		case "ValidationType":
			CheckBlockedGetProperty("ValidationType", proxyContext);
			return timeSheetLine.ValidationType;
		case "Work":
			CheckBlockedGetProperty("Work", proxyContext);
			return timeSheetLine.Work;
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
		if (!(target is TimeSheetLine timeSheetLine))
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
		case "Comment":
			CheckBlockedSetProperty("Comment", proxyContext);
			timeSheetLine.Comment = DataConverter.ToString(node, proxyContext);
			break;
		case "LineClass":
			CheckBlockedSetProperty("LineClass", proxyContext);
			timeSheetLine.LineClass = DataConverter.ToEnum<TimeSheetLineClass>(node, proxyContext);
			break;
		case "Status":
			CheckBlockedSetProperty("Status", proxyContext);
			timeSheetLine.Status = DataConverter.ToEnum<TimeSheetLineStatus>(node, proxyContext);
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
		if (!(target is TimeSheetLine timeSheetLine))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "Assignment":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Assignment", proxyContext);
			flag = true;
			WriteQueryResult(writer, timeSheetLine.Assignment, field.ObjectQuery, proxyContext);
			break;
		case "Comment":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Comment", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheetLine.Comment, proxyContext);
			break;
		case "Id":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Id", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, timeSheetLine.Id, proxyContext);
			break;
		case "LineClass":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LineClass", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, timeSheetLine.LineClass, proxyContext);
			break;
		case "ProjectName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ProjectName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheetLine.ProjectName, proxyContext);
			break;
		case "Status":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Status", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, timeSheetLine.Status, proxyContext);
			break;
		case "TaskName":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TaskName", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheetLine.TaskName, proxyContext);
			break;
		case "TimeSheet":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TimeSheet", proxyContext);
			flag = true;
			WriteQueryResult(writer, timeSheetLine.TimeSheet, field.ObjectQuery, proxyContext);
			break;
		case "TotalWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, timeSheetLine.TotalWork, proxyContext);
			break;
		case "TotalWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, timeSheetLine.TotalWorkMilliseconds, proxyContext);
			break;
		case "TotalWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TotalWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, timeSheetLine.TotalWorkTimeSpan, proxyContext);
			break;
		case "ValidationType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ValidationType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, timeSheetLine.ValidationType, proxyContext);
			break;
		case "Work":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Work", proxyContext);
			flag = true;
			WriteQueryResult(writer, timeSheetLine.Work, field.ObjectQuery, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is TimeSheetLine timeSheetLine)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("Comment", proxyContext);
			writer.WriteName("Comment");
			proxyContext.BeginPerformanceMarker("Comment");
			DataConverter.WriteString(writer, timeSheetLine.Comment, proxyContext);
			proxyContext.EndPerformanceMarker("Comment");
			CheckBlockedGetProperty("Id", proxyContext);
			writer.WriteName("Id");
			proxyContext.BeginPerformanceMarker("Id");
			DataConverter.WriteGuid(writer, timeSheetLine.Id, proxyContext);
			proxyContext.EndPerformanceMarker("Id");
			CheckBlockedGetProperty("LineClass", proxyContext);
			writer.WriteName("LineClass");
			proxyContext.BeginPerformanceMarker("LineClass");
			DataConverter.WriteEnum(writer, timeSheetLine.LineClass, proxyContext);
			proxyContext.EndPerformanceMarker("LineClass");
			CheckBlockedGetProperty("ProjectName", proxyContext);
			writer.WriteName("ProjectName");
			proxyContext.BeginPerformanceMarker("ProjectName");
			DataConverter.WriteString(writer, timeSheetLine.ProjectName, proxyContext);
			proxyContext.EndPerformanceMarker("ProjectName");
			CheckBlockedGetProperty("Status", proxyContext);
			writer.WriteName("Status");
			proxyContext.BeginPerformanceMarker("Status");
			DataConverter.WriteEnum(writer, timeSheetLine.Status, proxyContext);
			proxyContext.EndPerformanceMarker("Status");
			CheckBlockedGetProperty("TaskName", proxyContext);
			writer.WriteName("TaskName");
			proxyContext.BeginPerformanceMarker("TaskName");
			DataConverter.WriteString(writer, timeSheetLine.TaskName, proxyContext);
			proxyContext.EndPerformanceMarker("TaskName");
			CheckBlockedGetProperty("TotalWork", proxyContext);
			writer.WriteName("TotalWork");
			proxyContext.BeginPerformanceMarker("TotalWork");
			DataConverter.WriteString(writer, timeSheetLine.TotalWork, proxyContext);
			proxyContext.EndPerformanceMarker("TotalWork");
			CheckBlockedGetProperty("TotalWorkMilliseconds", proxyContext);
			writer.WriteName("TotalWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("TotalWorkMilliseconds");
			DataConverter.WriteInt32(writer, timeSheetLine.TotalWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("TotalWorkMilliseconds");
			CheckBlockedGetProperty("TotalWorkTimeSpan", proxyContext);
			writer.WriteName("TotalWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("TotalWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, timeSheetLine.TotalWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("TotalWorkTimeSpan");
			CheckBlockedGetProperty("ValidationType", proxyContext);
			writer.WriteName("ValidationType");
			proxyContext.BeginPerformanceMarker("ValidationType");
			DataConverter.WriteEnum(writer, timeSheetLine.ValidationType, proxyContext);
			proxyContext.EndPerformanceMarker("ValidationType");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is TimeSheetLine timeSheetLine))
		{
			return null;
		}
		return "2fd7a3f8-4ce2-415b-9be2-84171abb47c1:" + timeSheetLine.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is TimeSheetLine timeSheetLine))
		{
			return null;
		}
		return timeSheetLine.UrlPath;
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

	private static void Update_MethodProxy(TimeSheetLine target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	private static void DeleteObject_MethodProxy(TimeSheetLine target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static void Submit_MethodProxy(TimeSheetLine target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string comment = argument.ConvertTo<string>();
		target.Submit(comment);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is TimeSheetLine target2))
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
		case "Submit":
			isVoid = true;
			CheckBlockedMethod("Submit", proxyContext);
			Submit_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is TimeSheetLine timeSheetLine))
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
		case "Comment":
			CheckBlockedSetProperty("Comment", proxyContext);
			timeSheetLine.Comment = node.ConvertTo<string>();
			break;
		case "LineClass":
			CheckBlockedSetProperty("LineClass", proxyContext);
			timeSheetLine.LineClass = node.ConvertTo<TimeSheetLineClass>();
			break;
		case "Status":
			CheckBlockedSetProperty("Status", proxyContext);
			timeSheetLine.Status = node.ConvertTo<TimeSheetLineStatus>();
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
		MethodInformation item = new MethodInformation
		{
			Name = "Submit",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Submit",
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
			Name = "Assignment",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PublishedAssignment),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Assignment",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Comment",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Comment",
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
			Name = "LineClass",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSheetLineClass),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = TimeSheetLineClass.StandardLine,
			OriginalName = "LineClass",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ProjectName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ProjectName",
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
			PropertyType = typeof(TimeSheetLineStatus),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = TimeSheetLineStatus.NotSpecified,
			OriginalName = "Status",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TaskName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TaskName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TimeSheet",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSheet),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TimeSheet",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TotalWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "TotalWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TotalWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "TotalWorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ValidationType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimesheetEnum.ValidationType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = TimesheetEnum.ValidationType.Unverified,
			OriginalName = "ValidationType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Work",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSheetWorkCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Work",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
