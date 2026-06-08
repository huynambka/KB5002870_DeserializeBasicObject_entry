using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(PublishedAssignment), TargetTypeId = "{f59471b1-0085-49e1-a31d-7a7038523ab4}")]
internal class PublishedAssignmentServerStub : AssignmentServerStub
{
	private static string[] s_valueProperties = new string[38]
	{
		"ActualCost", "ActualFinish", "ActualOvertimeWork", "ActualOvertimeWorkMilliseconds", "ActualOvertimeWorkTimeSpan", "ActualStart", "ActualWork", "ActualWorkMilliseconds", "ActualWorkTimeSpan", "BudgetedCost",
		"BudgetedWork", "BudgetedWorkMilliseconds", "BudgetedWorkTimeSpan", "Cost", "CostRateTable", "DefaultBookingType", "Delay", "DelayMilliseconds", "DelayTimeSpan", "IsLockedByManager",
		"IsWorkResource", "OvertimeWork", "OvertimeWorkMilliseconds", "OvertimeWorkTimeSpan", "PercentWorkComplete", "RegularWork", "RegularWorkMilliseconds", "RegularWorkTimeSpan", "RemainingOvertimeWork", "RemainingOvertimeWorkMilliseconds",
		"RemainingOvertimeWorkTimeSpan", "RemainingWork", "RemainingWorkMilliseconds", "RemainingWorkTimeSpan", "ResourceCapacity", "Work", "WorkMilliseconds", "WorkTimeSpan"
	};

	private static string[] s_refProperties = new string[4] { "Owner", "Parent", "Resource", "Task" };

	private static Guid s_targetTypeId = new Guid("{f59471b1-0085-49e1-a31d-7a7038523ab4}");

	protected override Type TargetType => typeof(PublishedAssignment);

	protected override Type TargetBaseType => typeof(Assignment);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.PublishedAssignment";

	protected override bool HasExpandoFields => true;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static object GetFieldValue_MethodProxy(PublishedAssignment target, XmlNodeList xmlargs, ProxyContext proxyContext)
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
		if (!(target is PublishedAssignment target2))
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
		if (!(target is PublishedAssignment publishedAssignment))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ActualCost":
			CheckBlockedGetProperty("ActualCost", proxyContext);
			return publishedAssignment.ActualCost;
		case "ActualFinish":
			CheckBlockedGetProperty("ActualFinish", proxyContext);
			return publishedAssignment.ActualFinish;
		case "ActualOvertimeWork":
			CheckBlockedGetProperty("ActualOvertimeWork", proxyContext);
			return publishedAssignment.ActualOvertimeWork;
		case "ActualOvertimeWorkMilliseconds":
			CheckBlockedGetProperty("ActualOvertimeWorkMilliseconds", proxyContext);
			return publishedAssignment.ActualOvertimeWorkMilliseconds;
		case "ActualOvertimeWorkTimeSpan":
			CheckBlockedGetProperty("ActualOvertimeWorkTimeSpan", proxyContext);
			return publishedAssignment.ActualOvertimeWorkTimeSpan;
		case "ActualStart":
			CheckBlockedGetProperty("ActualStart", proxyContext);
			return publishedAssignment.ActualStart;
		case "ActualWork":
			CheckBlockedGetProperty("ActualWork", proxyContext);
			return publishedAssignment.ActualWork;
		case "ActualWorkMilliseconds":
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			return publishedAssignment.ActualWorkMilliseconds;
		case "ActualWorkTimeSpan":
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			return publishedAssignment.ActualWorkTimeSpan;
		case "BudgetedCost":
			CheckBlockedGetProperty("BudgetedCost", proxyContext);
			return publishedAssignment.BudgetedCost;
		case "BudgetedWork":
			CheckBlockedGetProperty("BudgetedWork", proxyContext);
			return publishedAssignment.BudgetedWork;
		case "BudgetedWorkMilliseconds":
			CheckBlockedGetProperty("BudgetedWorkMilliseconds", proxyContext);
			return publishedAssignment.BudgetedWorkMilliseconds;
		case "BudgetedWorkTimeSpan":
			CheckBlockedGetProperty("BudgetedWorkTimeSpan", proxyContext);
			return publishedAssignment.BudgetedWorkTimeSpan;
		case "Cost":
			CheckBlockedGetProperty("Cost", proxyContext);
			return publishedAssignment.Cost;
		case "CostRateTable":
			CheckBlockedGetProperty("CostRateTable", proxyContext);
			return publishedAssignment.CostRateTable;
		case "DefaultBookingType":
			CheckBlockedGetProperty("DefaultBookingType", proxyContext);
			return publishedAssignment.DefaultBookingType;
		case "Delay":
			CheckBlockedGetProperty("Delay", proxyContext);
			return publishedAssignment.Delay;
		case "DelayMilliseconds":
			CheckBlockedGetProperty("DelayMilliseconds", proxyContext);
			return publishedAssignment.DelayMilliseconds;
		case "DelayTimeSpan":
			CheckBlockedGetProperty("DelayTimeSpan", proxyContext);
			return publishedAssignment.DelayTimeSpan;
		case "IsLockedByManager":
			CheckBlockedGetProperty("IsLockedByManager", proxyContext);
			return publishedAssignment.IsLockedByManager;
		case "IsWorkResource":
			CheckBlockedGetProperty("IsWorkResource", proxyContext);
			return publishedAssignment.IsWorkResource;
		case "OvertimeWork":
			CheckBlockedGetProperty("OvertimeWork", proxyContext);
			return publishedAssignment.OvertimeWork;
		case "OvertimeWorkMilliseconds":
			CheckBlockedGetProperty("OvertimeWorkMilliseconds", proxyContext);
			return publishedAssignment.OvertimeWorkMilliseconds;
		case "OvertimeWorkTimeSpan":
			CheckBlockedGetProperty("OvertimeWorkTimeSpan", proxyContext);
			return publishedAssignment.OvertimeWorkTimeSpan;
		case "Owner":
			CheckBlockedGetProperty("Owner", proxyContext);
			return publishedAssignment.Owner;
		case "Parent":
			CheckBlockedGetProperty("Parent", proxyContext);
			return publishedAssignment.Parent;
		case "PercentWorkComplete":
			CheckBlockedGetProperty("PercentWorkComplete", proxyContext);
			return publishedAssignment.PercentWorkComplete;
		case "RegularWork":
			CheckBlockedGetProperty("RegularWork", proxyContext);
			return publishedAssignment.RegularWork;
		case "RegularWorkMilliseconds":
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			return publishedAssignment.RegularWorkMilliseconds;
		case "RegularWorkTimeSpan":
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			return publishedAssignment.RegularWorkTimeSpan;
		case "RemainingOvertimeWork":
			CheckBlockedGetProperty("RemainingOvertimeWork", proxyContext);
			return publishedAssignment.RemainingOvertimeWork;
		case "RemainingOvertimeWorkMilliseconds":
			CheckBlockedGetProperty("RemainingOvertimeWorkMilliseconds", proxyContext);
			return publishedAssignment.RemainingOvertimeWorkMilliseconds;
		case "RemainingOvertimeWorkTimeSpan":
			CheckBlockedGetProperty("RemainingOvertimeWorkTimeSpan", proxyContext);
			return publishedAssignment.RemainingOvertimeWorkTimeSpan;
		case "RemainingWork":
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			return publishedAssignment.RemainingWork;
		case "RemainingWorkMilliseconds":
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			return publishedAssignment.RemainingWorkMilliseconds;
		case "RemainingWorkTimeSpan":
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			return publishedAssignment.RemainingWorkTimeSpan;
		case "Resource":
			CheckBlockedGetProperty("Resource", proxyContext);
			return publishedAssignment.Resource;
		case "ResourceCapacity":
			CheckBlockedGetProperty("ResourceCapacity", proxyContext);
			return publishedAssignment.ResourceCapacity;
		case "Task":
			CheckBlockedGetProperty("Task", proxyContext);
			return publishedAssignment.Task;
		case "Work":
			CheckBlockedGetProperty("Work", proxyContext);
			return publishedAssignment.Work;
		case "WorkMilliseconds":
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			return publishedAssignment.WorkMilliseconds;
		case "WorkTimeSpan":
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			return publishedAssignment.WorkTimeSpan;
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
		if (!(target is PublishedAssignment publishedAssignment))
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
			DataConverter.WriteDouble(writer, publishedAssignment.ActualCost, proxyContext);
			break;
		case "ActualFinish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualFinish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, publishedAssignment.ActualFinish, proxyContext);
			break;
		case "ActualOvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedAssignment.ActualOvertimeWork, proxyContext);
			break;
		case "ActualOvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedAssignment.ActualOvertimeWorkMilliseconds, proxyContext);
			break;
		case "ActualOvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, publishedAssignment.ActualOvertimeWorkTimeSpan, proxyContext);
			break;
		case "ActualStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualStart", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, publishedAssignment.ActualStart, proxyContext);
			break;
		case "ActualWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedAssignment.ActualWork, proxyContext);
			break;
		case "ActualWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedAssignment.ActualWorkMilliseconds, proxyContext);
			break;
		case "ActualWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, publishedAssignment.ActualWorkTimeSpan, proxyContext);
			break;
		case "BudgetedCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, publishedAssignment.BudgetedCost, proxyContext);
			break;
		case "BudgetedWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedAssignment.BudgetedWork, proxyContext);
			break;
		case "BudgetedWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedAssignment.BudgetedWorkMilliseconds, proxyContext);
			break;
		case "BudgetedWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, publishedAssignment.BudgetedWorkTimeSpan, proxyContext);
			break;
		case "Cost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Cost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, publishedAssignment.Cost, proxyContext);
			break;
		case "CostRateTable":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostRateTable", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, publishedAssignment.CostRateTable, proxyContext);
			break;
		case "DefaultBookingType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultBookingType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, publishedAssignment.DefaultBookingType, proxyContext);
			break;
		case "Delay":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Delay", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedAssignment.Delay, proxyContext);
			break;
		case "DelayMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DelayMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedAssignment.DelayMilliseconds, proxyContext);
			break;
		case "DelayTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DelayTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, publishedAssignment.DelayTimeSpan, proxyContext);
			break;
		case "IsLockedByManager":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsLockedByManager", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedAssignment.IsLockedByManager, proxyContext);
			break;
		case "IsWorkResource":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsWorkResource", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, publishedAssignment.IsWorkResource, proxyContext);
			break;
		case "OvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedAssignment.OvertimeWork, proxyContext);
			break;
		case "OvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedAssignment.OvertimeWorkMilliseconds, proxyContext);
			break;
		case "OvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, publishedAssignment.OvertimeWorkTimeSpan, proxyContext);
			break;
		case "Owner":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Owner", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedAssignment.Owner, field.ObjectQuery, proxyContext);
			break;
		case "Parent":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Parent", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedAssignment.Parent, field.ObjectQuery, proxyContext);
			break;
		case "PercentWorkComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PercentWorkComplete", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedAssignment.PercentWorkComplete, proxyContext);
			break;
		case "RegularWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedAssignment.RegularWork, proxyContext);
			break;
		case "RegularWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedAssignment.RegularWorkMilliseconds, proxyContext);
			break;
		case "RegularWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, publishedAssignment.RegularWorkTimeSpan, proxyContext);
			break;
		case "RemainingOvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedAssignment.RemainingOvertimeWork, proxyContext);
			break;
		case "RemainingOvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedAssignment.RemainingOvertimeWorkMilliseconds, proxyContext);
			break;
		case "RemainingOvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, publishedAssignment.RemainingOvertimeWorkTimeSpan, proxyContext);
			break;
		case "RemainingWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedAssignment.RemainingWork, proxyContext);
			break;
		case "RemainingWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedAssignment.RemainingWorkMilliseconds, proxyContext);
			break;
		case "RemainingWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, publishedAssignment.RemainingWorkTimeSpan, proxyContext);
			break;
		case "Resource":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Resource", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedAssignment.Resource, field.ObjectQuery, proxyContext);
			break;
		case "ResourceCapacity":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ResourceCapacity", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, publishedAssignment.ResourceCapacity, proxyContext);
			break;
		case "Task":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Task", proxyContext);
			flag = true;
			WriteQueryResult(writer, publishedAssignment.Task, field.ObjectQuery, proxyContext);
			break;
		case "Work":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Work", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, publishedAssignment.Work, proxyContext);
			break;
		case "WorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, publishedAssignment.WorkMilliseconds, proxyContext);
			break;
		case "WorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, publishedAssignment.WorkTimeSpan, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is PublishedAssignment publishedAssignment)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ActualCost", proxyContext);
			writer.WriteName("ActualCost");
			proxyContext.BeginPerformanceMarker("ActualCost");
			DataConverter.WriteDouble(writer, publishedAssignment.ActualCost, proxyContext);
			proxyContext.EndPerformanceMarker("ActualCost");
			CheckBlockedGetProperty("ActualFinish", proxyContext);
			writer.WriteName("ActualFinish");
			proxyContext.BeginPerformanceMarker("ActualFinish");
			DataConverter.WriteDateTime(writer, publishedAssignment.ActualFinish, proxyContext);
			proxyContext.EndPerformanceMarker("ActualFinish");
			CheckBlockedGetProperty("ActualOvertimeWork", proxyContext);
			writer.WriteName("ActualOvertimeWork");
			proxyContext.BeginPerformanceMarker("ActualOvertimeWork");
			DataConverter.WriteString(writer, publishedAssignment.ActualOvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeWork");
			CheckBlockedGetProperty("ActualOvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("ActualOvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualOvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, publishedAssignment.ActualOvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeWorkMilliseconds");
			CheckBlockedGetProperty("ActualOvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("ActualOvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualOvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, publishedAssignment.ActualOvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeWorkTimeSpan");
			CheckBlockedGetProperty("ActualStart", proxyContext);
			writer.WriteName("ActualStart");
			proxyContext.BeginPerformanceMarker("ActualStart");
			DataConverter.WriteDateTime(writer, publishedAssignment.ActualStart, proxyContext);
			proxyContext.EndPerformanceMarker("ActualStart");
			CheckBlockedGetProperty("ActualWork", proxyContext);
			writer.WriteName("ActualWork");
			proxyContext.BeginPerformanceMarker("ActualWork");
			DataConverter.WriteString(writer, publishedAssignment.ActualWork, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWork");
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			writer.WriteName("ActualWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualWorkMilliseconds");
			DataConverter.WriteInt32(writer, publishedAssignment.ActualWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkMilliseconds");
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			writer.WriteName("ActualWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, publishedAssignment.ActualWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkTimeSpan");
			CheckBlockedGetProperty("BudgetedCost", proxyContext);
			writer.WriteName("BudgetedCost");
			proxyContext.BeginPerformanceMarker("BudgetedCost");
			DataConverter.WriteDouble(writer, publishedAssignment.BudgetedCost, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedCost");
			CheckBlockedGetProperty("BudgetedWork", proxyContext);
			writer.WriteName("BudgetedWork");
			proxyContext.BeginPerformanceMarker("BudgetedWork");
			DataConverter.WriteString(writer, publishedAssignment.BudgetedWork, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedWork");
			CheckBlockedGetProperty("BudgetedWorkMilliseconds", proxyContext);
			writer.WriteName("BudgetedWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("BudgetedWorkMilliseconds");
			DataConverter.WriteInt32(writer, publishedAssignment.BudgetedWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedWorkMilliseconds");
			CheckBlockedGetProperty("BudgetedWorkTimeSpan", proxyContext);
			writer.WriteName("BudgetedWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("BudgetedWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, publishedAssignment.BudgetedWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedWorkTimeSpan");
			CheckBlockedGetProperty("Cost", proxyContext);
			writer.WriteName("Cost");
			proxyContext.BeginPerformanceMarker("Cost");
			DataConverter.WriteDouble(writer, publishedAssignment.Cost, proxyContext);
			proxyContext.EndPerformanceMarker("Cost");
			CheckBlockedGetProperty("CostRateTable", proxyContext);
			writer.WriteName("CostRateTable");
			proxyContext.BeginPerformanceMarker("CostRateTable");
			DataConverter.WriteEnum(writer, publishedAssignment.CostRateTable, proxyContext);
			proxyContext.EndPerformanceMarker("CostRateTable");
			CheckBlockedGetProperty("DefaultBookingType", proxyContext);
			writer.WriteName("DefaultBookingType");
			proxyContext.BeginPerformanceMarker("DefaultBookingType");
			DataConverter.WriteEnum(writer, publishedAssignment.DefaultBookingType, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultBookingType");
			CheckBlockedGetProperty("Delay", proxyContext);
			writer.WriteName("Delay");
			proxyContext.BeginPerformanceMarker("Delay");
			DataConverter.WriteString(writer, publishedAssignment.Delay, proxyContext);
			proxyContext.EndPerformanceMarker("Delay");
			CheckBlockedGetProperty("DelayMilliseconds", proxyContext);
			writer.WriteName("DelayMilliseconds");
			proxyContext.BeginPerformanceMarker("DelayMilliseconds");
			DataConverter.WriteInt32(writer, publishedAssignment.DelayMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("DelayMilliseconds");
			CheckBlockedGetProperty("DelayTimeSpan", proxyContext);
			writer.WriteName("DelayTimeSpan");
			proxyContext.BeginPerformanceMarker("DelayTimeSpan");
			DataConverter.WriteTimeSpan(writer, publishedAssignment.DelayTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("DelayTimeSpan");
			CheckBlockedGetProperty("IsLockedByManager", proxyContext);
			writer.WriteName("IsLockedByManager");
			proxyContext.BeginPerformanceMarker("IsLockedByManager");
			DataConverter.WriteBoolean(writer, publishedAssignment.IsLockedByManager, proxyContext);
			proxyContext.EndPerformanceMarker("IsLockedByManager");
			CheckBlockedGetProperty("IsWorkResource", proxyContext);
			writer.WriteName("IsWorkResource");
			proxyContext.BeginPerformanceMarker("IsWorkResource");
			DataConverter.WriteBoolean(writer, publishedAssignment.IsWorkResource, proxyContext);
			proxyContext.EndPerformanceMarker("IsWorkResource");
			CheckBlockedGetProperty("OvertimeWork", proxyContext);
			writer.WriteName("OvertimeWork");
			proxyContext.BeginPerformanceMarker("OvertimeWork");
			DataConverter.WriteString(writer, publishedAssignment.OvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeWork");
			CheckBlockedGetProperty("OvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("OvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("OvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, publishedAssignment.OvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeWorkMilliseconds");
			CheckBlockedGetProperty("OvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("OvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("OvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, publishedAssignment.OvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeWorkTimeSpan");
			CheckBlockedGetProperty("PercentWorkComplete", proxyContext);
			writer.WriteName("PercentWorkComplete");
			proxyContext.BeginPerformanceMarker("PercentWorkComplete");
			DataConverter.WriteInt32(writer, publishedAssignment.PercentWorkComplete, proxyContext);
			proxyContext.EndPerformanceMarker("PercentWorkComplete");
			CheckBlockedGetProperty("RegularWork", proxyContext);
			writer.WriteName("RegularWork");
			proxyContext.BeginPerformanceMarker("RegularWork");
			DataConverter.WriteString(writer, publishedAssignment.RegularWork, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWork");
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			writer.WriteName("RegularWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RegularWorkMilliseconds");
			DataConverter.WriteInt32(writer, publishedAssignment.RegularWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWorkMilliseconds");
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			writer.WriteName("RegularWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RegularWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, publishedAssignment.RegularWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWorkTimeSpan");
			CheckBlockedGetProperty("RemainingOvertimeWork", proxyContext);
			writer.WriteName("RemainingOvertimeWork");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeWork");
			DataConverter.WriteString(writer, publishedAssignment.RemainingOvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeWork");
			CheckBlockedGetProperty("RemainingOvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("RemainingOvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, publishedAssignment.RemainingOvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeWorkMilliseconds");
			CheckBlockedGetProperty("RemainingOvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("RemainingOvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, publishedAssignment.RemainingOvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeWorkTimeSpan");
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			writer.WriteName("RemainingWork");
			proxyContext.BeginPerformanceMarker("RemainingWork");
			DataConverter.WriteString(writer, publishedAssignment.RemainingWork, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWork");
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			writer.WriteName("RemainingWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RemainingWorkMilliseconds");
			DataConverter.WriteInt32(writer, publishedAssignment.RemainingWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWorkMilliseconds");
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			writer.WriteName("RemainingWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RemainingWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, publishedAssignment.RemainingWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWorkTimeSpan");
			CheckBlockedGetProperty("ResourceCapacity", proxyContext);
			writer.WriteName("ResourceCapacity");
			proxyContext.BeginPerformanceMarker("ResourceCapacity");
			DataConverter.WriteDouble(writer, publishedAssignment.ResourceCapacity, proxyContext);
			proxyContext.EndPerformanceMarker("ResourceCapacity");
			CheckBlockedGetProperty("Work", proxyContext);
			writer.WriteName("Work");
			proxyContext.BeginPerformanceMarker("Work");
			DataConverter.WriteString(writer, publishedAssignment.Work, proxyContext);
			proxyContext.EndPerformanceMarker("Work");
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			writer.WriteName("WorkMilliseconds");
			proxyContext.BeginPerformanceMarker("WorkMilliseconds");
			DataConverter.WriteInt32(writer, publishedAssignment.WorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("WorkMilliseconds");
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			writer.WriteName("WorkTimeSpan");
			proxyContext.BeginPerformanceMarker("WorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, publishedAssignment.WorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("WorkTimeSpan");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is PublishedAssignment publishedAssignment))
		{
			return null;
		}
		return "c314f661-652f-4034-882d-06fa0dc6089b:" + publishedAssignment.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is PublishedAssignment publishedAssignment))
		{
			return null;
		}
		return publishedAssignment.UrlPath;
	}

	protected override string GetObjectVersion(object target)
	{
		if (!(target is PublishedAssignment publishedAssignment))
		{
			return null;
		}
		return publishedAssignment.ObjectVersion;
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
		if (!(target is PublishedAssignment publishedAssignment))
		{
			return null;
		}
		return publishedAssignment.CustomFieldNames;
	}

	protected override object GetExpandoFieldValue(object target, string fieldName)
	{
		if (!(target is PublishedAssignment publishedAssignment))
		{
			return null;
		}
		return publishedAssignment.GetCustomFieldValue(fieldName);
	}

	private static object GetFieldValue_MethodProxy(PublishedAssignment target, ClientValueCollection xmlargs, ProxyContext proxyContext)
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
		if (!(target is PublishedAssignment target2))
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
			Name = "ActualFinish",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "ActualFinish",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ActualOvertimeWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ActualOvertimeWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ActualOvertimeWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "ActualOvertimeWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ActualOvertimeWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "ActualOvertimeWorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ActualStart",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(DateTime),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(DateTime),
			OriginalName = "ActualStart",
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
			Name = "BudgetedCost",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "BudgetedCost",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BudgetedWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "BudgetedWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BudgetedWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "BudgetedWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "BudgetedWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "BudgetedWorkTimeSpan",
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
			Name = "CostRateTable",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(CostRateTableName),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = CostRateTableName.A,
			OriginalName = "CostRateTable",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DefaultBookingType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(BookingType),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = BookingType.NotSpecified,
			OriginalName = "DefaultBookingType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Delay",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Delay",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DelayMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "DelayMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DelayTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "DelayTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsLockedByManager",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsLockedByManager",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsWorkResource",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsWorkResource",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OvertimeWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "OvertimeWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OvertimeWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "OvertimeWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "OvertimeWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "OvertimeWorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Owner",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPUser),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Owner",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Parent",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PublishedAssignment),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Parent",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PercentWorkComplete",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "PercentWorkComplete",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RegularWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RegularWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RegularWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "RegularWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RegularWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "RegularWorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RemainingOvertimeWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RemainingOvertimeWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RemainingOvertimeWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "RemainingOvertimeWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RemainingOvertimeWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "RemainingOvertimeWorkTimeSpan",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RemainingWork",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RemainingWork",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RemainingWorkMilliseconds",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(int),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0,
			OriginalName = "RemainingWorkMilliseconds",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "RemainingWorkTimeSpan",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(TimeSpan),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = default(TimeSpan),
			OriginalName = "RemainingWorkTimeSpan",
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
			PropertyType = typeof(PublishedProjectResource),
			ReadOnly = true,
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
			Name = "ResourceCapacity",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(double),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0.0,
			OriginalName = "ResourceCapacity",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Task",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(PublishedTask),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Task",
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
