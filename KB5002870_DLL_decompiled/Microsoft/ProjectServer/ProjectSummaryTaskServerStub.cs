using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(ProjectSummaryTask), TargetTypeId = "{468c000b-be49-4d3b-90ed-82e73748a590}")]
internal class ProjectSummaryTaskServerStub : TaskServerStub
{
	private static string[] s_valueProperties = new string[21]
	{
		"ActualCost", "ActualWork", "ActualWorkMilliseconds", "ActualWorkTimeSpan", "BudgetWork", "BudgetWorkMilliseconds", "BudgetWorkTimeSpan", "Cost", "Duration", "DurationMilliseconds",
		"DurationTimeSpan", "Finish", "FinishText", "Name", "PercentComplete", "Priority", "Start", "StartText", "Work", "WorkMilliseconds",
		"WorkTimeSpan"
	};

	private static string[] s_refProperties = new string[0];

	private static Guid s_targetTypeId = new Guid("{468c000b-be49-4d3b-90ed-82e73748a590}");

	protected override Type TargetType => typeof(ProjectSummaryTask);

	protected override Type TargetBaseType => typeof(Task);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.ProjectSummaryTask";

	protected override bool HasExpandoFields => true;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static object GetFieldValue_MethodProxy(ProjectSummaryTask target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = DataConverter.ToString(argument, proxyContext);
		return target.GetCustomFieldValue(fieldName);
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectSummaryTask target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetFieldValue")
		{
			isVoid = false;
			CheckBlockedMethod("GetFieldValue", proxyContext);
			return GetFieldValue_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is ProjectSummaryTask projectSummaryTask))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ActualCost":
			CheckBlockedGetProperty("ActualCost", proxyContext);
			return projectSummaryTask.ActualCost;
		case "ActualWork":
			CheckBlockedGetProperty("ActualWork", proxyContext);
			return projectSummaryTask.ActualWork;
		case "ActualWorkMilliseconds":
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			return projectSummaryTask.ActualWorkMilliseconds;
		case "ActualWorkTimeSpan":
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			return projectSummaryTask.ActualWorkTimeSpan;
		case "BudgetWork":
			CheckBlockedGetProperty("BudgetWork", proxyContext);
			return projectSummaryTask.BudgetWork;
		case "BudgetWorkMilliseconds":
			CheckBlockedGetProperty("BudgetWorkMilliseconds", proxyContext);
			return projectSummaryTask.BudgetWorkMilliseconds;
		case "BudgetWorkTimeSpan":
			CheckBlockedGetProperty("BudgetWorkTimeSpan", proxyContext);
			return projectSummaryTask.BudgetWorkTimeSpan;
		case "Cost":
			CheckBlockedGetProperty("Cost", proxyContext);
			return projectSummaryTask.Cost;
		case "Duration":
			CheckBlockedGetProperty("Duration", proxyContext);
			return projectSummaryTask.Duration;
		case "DurationMilliseconds":
			CheckBlockedGetProperty("DurationMilliseconds", proxyContext);
			return projectSummaryTask.DurationMilliseconds;
		case "DurationTimeSpan":
			CheckBlockedGetProperty("DurationTimeSpan", proxyContext);
			return projectSummaryTask.DurationTimeSpan;
		case "Finish":
			CheckBlockedGetProperty("Finish", proxyContext);
			return projectSummaryTask.Finish;
		case "FinishText":
			CheckBlockedGetProperty("FinishText", proxyContext);
			return projectSummaryTask.FinishText;
		case "Name":
			CheckBlockedGetProperty("Name", proxyContext);
			return projectSummaryTask.Name;
		case "PercentComplete":
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			return projectSummaryTask.PercentComplete;
		case "Priority":
			CheckBlockedGetProperty("Priority", proxyContext);
			return projectSummaryTask.Priority;
		case "Start":
			CheckBlockedGetProperty("Start", proxyContext);
			return projectSummaryTask.Start;
		case "StartText":
			CheckBlockedGetProperty("StartText", proxyContext);
			return projectSummaryTask.StartText;
		case "Work":
			CheckBlockedGetProperty("Work", proxyContext);
			return projectSummaryTask.Work;
		case "WorkMilliseconds":
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			return projectSummaryTask.WorkMilliseconds;
		case "WorkTimeSpan":
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			return projectSummaryTask.WorkTimeSpan;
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
		if (!(target is ProjectSummaryTask projectSummaryTask))
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "ActualCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, projectSummaryTask.ActualCost, proxyContext);
			break;
		case "ActualWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectSummaryTask.ActualWork, proxyContext);
			break;
		case "ActualWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectSummaryTask.ActualWorkMilliseconds, proxyContext);
			break;
		case "ActualWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectSummaryTask.ActualWorkTimeSpan, proxyContext);
			break;
		case "BudgetWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectSummaryTask.BudgetWork, proxyContext);
			break;
		case "BudgetWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectSummaryTask.BudgetWorkMilliseconds, proxyContext);
			break;
		case "BudgetWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectSummaryTask.BudgetWorkTimeSpan, proxyContext);
			break;
		case "Cost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Cost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, projectSummaryTask.Cost, proxyContext);
			break;
		case "Duration":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Duration", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectSummaryTask.Duration, proxyContext);
			break;
		case "DurationMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DurationMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectSummaryTask.DurationMilliseconds, proxyContext);
			break;
		case "DurationTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DurationTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectSummaryTask.DurationTimeSpan, proxyContext);
			break;
		case "Finish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Finish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, projectSummaryTask.Finish, proxyContext);
			break;
		case "FinishText":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FinishText", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectSummaryTask.FinishText, proxyContext);
			break;
		case "Name":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Name", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectSummaryTask.Name, proxyContext);
			break;
		case "PercentComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectSummaryTask.PercentComplete, proxyContext);
			break;
		case "Priority":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Priority", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectSummaryTask.Priority, proxyContext);
			break;
		case "Start":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Start", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, projectSummaryTask.Start, proxyContext);
			break;
		case "StartText":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("StartText", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectSummaryTask.StartText, proxyContext);
			break;
		case "Work":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Work", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, projectSummaryTask.Work, proxyContext);
			break;
		case "WorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, projectSummaryTask.WorkMilliseconds, proxyContext);
			break;
		case "WorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, projectSummaryTask.WorkTimeSpan, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is ProjectSummaryTask projectSummaryTask)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ActualCost", proxyContext);
			writer.WriteName("ActualCost");
			proxyContext.BeginPerformanceMarker("ActualCost");
			DataConverter.WriteDouble(writer, projectSummaryTask.ActualCost, proxyContext);
			proxyContext.EndPerformanceMarker("ActualCost");
			CheckBlockedGetProperty("ActualWork", proxyContext);
			writer.WriteName("ActualWork");
			proxyContext.BeginPerformanceMarker("ActualWork");
			DataConverter.WriteString(writer, projectSummaryTask.ActualWork, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWork");
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			writer.WriteName("ActualWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualWorkMilliseconds");
			DataConverter.WriteInt32(writer, projectSummaryTask.ActualWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkMilliseconds");
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			writer.WriteName("ActualWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectSummaryTask.ActualWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkTimeSpan");
			CheckBlockedGetProperty("BudgetWork", proxyContext);
			writer.WriteName("BudgetWork");
			proxyContext.BeginPerformanceMarker("BudgetWork");
			DataConverter.WriteString(writer, projectSummaryTask.BudgetWork, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetWork");
			CheckBlockedGetProperty("BudgetWorkMilliseconds", proxyContext);
			writer.WriteName("BudgetWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("BudgetWorkMilliseconds");
			DataConverter.WriteInt32(writer, projectSummaryTask.BudgetWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetWorkMilliseconds");
			CheckBlockedGetProperty("BudgetWorkTimeSpan", proxyContext);
			writer.WriteName("BudgetWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("BudgetWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectSummaryTask.BudgetWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetWorkTimeSpan");
			CheckBlockedGetProperty("Cost", proxyContext);
			writer.WriteName("Cost");
			proxyContext.BeginPerformanceMarker("Cost");
			DataConverter.WriteDouble(writer, projectSummaryTask.Cost, proxyContext);
			proxyContext.EndPerformanceMarker("Cost");
			CheckBlockedGetProperty("Duration", proxyContext);
			writer.WriteName("Duration");
			proxyContext.BeginPerformanceMarker("Duration");
			DataConverter.WriteString(writer, projectSummaryTask.Duration, proxyContext);
			proxyContext.EndPerformanceMarker("Duration");
			CheckBlockedGetProperty("DurationMilliseconds", proxyContext);
			writer.WriteName("DurationMilliseconds");
			proxyContext.BeginPerformanceMarker("DurationMilliseconds");
			DataConverter.WriteInt32(writer, projectSummaryTask.DurationMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("DurationMilliseconds");
			CheckBlockedGetProperty("DurationTimeSpan", proxyContext);
			writer.WriteName("DurationTimeSpan");
			proxyContext.BeginPerformanceMarker("DurationTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectSummaryTask.DurationTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("DurationTimeSpan");
			CheckBlockedGetProperty("Finish", proxyContext);
			writer.WriteName("Finish");
			proxyContext.BeginPerformanceMarker("Finish");
			DataConverter.WriteDateTime(writer, projectSummaryTask.Finish, proxyContext);
			proxyContext.EndPerformanceMarker("Finish");
			CheckBlockedGetProperty("FinishText", proxyContext);
			writer.WriteName("FinishText");
			proxyContext.BeginPerformanceMarker("FinishText");
			DataConverter.WriteString(writer, projectSummaryTask.FinishText, proxyContext);
			proxyContext.EndPerformanceMarker("FinishText");
			CheckBlockedGetProperty("Name", proxyContext);
			writer.WriteName("Name");
			proxyContext.BeginPerformanceMarker("Name");
			DataConverter.WriteString(writer, projectSummaryTask.Name, proxyContext);
			proxyContext.EndPerformanceMarker("Name");
			CheckBlockedGetProperty("PercentComplete", proxyContext);
			writer.WriteName("PercentComplete");
			proxyContext.BeginPerformanceMarker("PercentComplete");
			DataConverter.WriteInt32(writer, projectSummaryTask.PercentComplete, proxyContext);
			proxyContext.EndPerformanceMarker("PercentComplete");
			CheckBlockedGetProperty("Priority", proxyContext);
			writer.WriteName("Priority");
			proxyContext.BeginPerformanceMarker("Priority");
			DataConverter.WriteInt32(writer, projectSummaryTask.Priority, proxyContext);
			proxyContext.EndPerformanceMarker("Priority");
			CheckBlockedGetProperty("Start", proxyContext);
			writer.WriteName("Start");
			proxyContext.BeginPerformanceMarker("Start");
			DataConverter.WriteDateTime(writer, projectSummaryTask.Start, proxyContext);
			proxyContext.EndPerformanceMarker("Start");
			CheckBlockedGetProperty("StartText", proxyContext);
			writer.WriteName("StartText");
			proxyContext.BeginPerformanceMarker("StartText");
			DataConverter.WriteString(writer, projectSummaryTask.StartText, proxyContext);
			proxyContext.EndPerformanceMarker("StartText");
			CheckBlockedGetProperty("Work", proxyContext);
			writer.WriteName("Work");
			proxyContext.BeginPerformanceMarker("Work");
			DataConverter.WriteString(writer, projectSummaryTask.Work, proxyContext);
			proxyContext.EndPerformanceMarker("Work");
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			writer.WriteName("WorkMilliseconds");
			proxyContext.BeginPerformanceMarker("WorkMilliseconds");
			DataConverter.WriteInt32(writer, projectSummaryTask.WorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("WorkMilliseconds");
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			writer.WriteName("WorkTimeSpan");
			proxyContext.BeginPerformanceMarker("WorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, projectSummaryTask.WorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("WorkTimeSpan");
		}
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is ProjectSummaryTask projectSummaryTask))
		{
			return null;
		}
		return projectSummaryTask.UrlPath;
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

	protected override string[] GetExpandoFieldNames(object target)
	{
		if (!(target is ProjectSummaryTask projectSummaryTask))
		{
			return null;
		}
		return projectSummaryTask.CustomFieldNames;
	}

	protected override object GetExpandoFieldValue(object target, string fieldName)
	{
		if (!(target is ProjectSummaryTask projectSummaryTask))
		{
			return null;
		}
		return projectSummaryTask.GetCustomFieldValue(fieldName);
	}

	private static object GetFieldValue_MethodProxy(ProjectSummaryTask target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = argument.ConvertTo<string>();
		return target.GetCustomFieldValue(fieldName);
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (!(target is ProjectSummaryTask target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "GetFieldValue")
		{
			isVoid = false;
			CheckBlockedMethod("GetFieldValue", proxyContext);
			return GetFieldValue_MethodProxy(target2, xmlargs, proxyContext);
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
		MethodInformation item = new MethodInformation
		{
			Name = "GetFieldValue",
			IsStatic = false,
			OperationType = OperationType.Read,
			ClientLibraryTargets = ClientLibraryTargets.None,
			OriginalName = "GetCustomFieldValue",
			WildcardPath = false,
			ReturnType = typeof(object),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
		item.Parameters.Add(new ParameterInformation
		{
			Name = "fieldName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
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
			Name = "ActualCost",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "ActualCost",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ActualWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ActualWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ActualWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ActualWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ActualWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "ActualWorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BudgetWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "BudgetWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BudgetWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "BudgetWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BudgetWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "BudgetWorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Cost",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "Cost",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Duration",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Duration",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DurationMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "DurationMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DurationTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "DurationTimeSpan",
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
			Name = "FinishText",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FinishText",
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
			ReadOnly = true,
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
			Name = "PercentComplete",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "PercentComplete",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Priority",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "Priority",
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
			Name = "StartText",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "StartText",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Work",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Work",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "WorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "WorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}
