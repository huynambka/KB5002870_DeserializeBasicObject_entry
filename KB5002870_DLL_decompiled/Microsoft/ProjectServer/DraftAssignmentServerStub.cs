using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(DraftAssignment), TargetTypeId = "{88e665c2-924f-4da3-a217-9a361272ca7e}")]
internal class DraftAssignmentServerStub : AssignmentServerStub
{
	private static string[] s_valueProperties = new string[40]
	{
		"ActualCost", "ActualFinish", "ActualOvertimeWork", "ActualOvertimeWorkMilliseconds", "ActualOvertimeWorkTimeSpan", "ActualStart", "ActualWork", "ActualWorkMilliseconds", "ActualWorkTimeSpan", "BudgetedCost",
		"BudgetedWork", "BudgetedWorkMilliseconds", "BudgetedWorkTimeSpan", "Cost", "CostRateTable", "DefaultBookingType", "Delay", "DelayMilliseconds", "DelayTimeSpan", "IsLockedByManager",
		"IsWorkResource", "OvertimeWork", "OvertimeWorkMilliseconds", "OvertimeWorkTimeSpan", "PercentWorkComplete", "RegularWork", "RegularWorkMilliseconds", "RegularWorkTimeSpan", "RemainingOvertimeWork", "RemainingOvertimeWorkMilliseconds",
		"RemainingOvertimeWorkTimeSpan", "RemainingWork", "RemainingWorkMilliseconds", "RemainingWorkTimeSpan", "ResourceCapacity", "ResourceId", "TaskId", "Work", "WorkMilliseconds", "WorkTimeSpan"
	};

	private static string[] s_refProperties = new string[4] { "Owner", "Parent", "Resource", "Task" };

	private static string[] s_excludeFromDefaultRetrieveProperties = new string[2] { "ResourceId", "TaskId" };

	private static Guid s_targetTypeId = new Guid("{88e665c2-924f-4da3-a217-9a361272ca7e}");

	protected override Type TargetType => typeof(DraftAssignment);

	protected override Type TargetBaseType => typeof(Assignment);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.DraftAssignment";

	protected override bool HasExpandoFields => true;

	protected override string PutUpdateMethodName => "RESTfulUpdate";

	protected override string PatchUpdateMethodName => "RESTfulUpdate";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void SetCustomFieldValue_MethodProxy(DraftAssignment target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		XmlNode argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = DataConverter.ToString(argument, proxyContext);
		argument = ServerStub.GetArgument(xmlargs, 1);
		object value = DataConverter.ToObject(argument, proxyContext);
		target.SetCustomFieldValue(fieldName, value);
	}

	private static void RESTfulUpdate_MethodProxy(DraftAssignment target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.RESTfulUpdate();
	}

	private static void DeleteObject_MethodProxy(DraftAssignment target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static object GetFieldValue_MethodProxy(DraftAssignment target, XmlNodeList xmlargs, ProxyContext proxyContext)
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
		if (!(target is DraftAssignment target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "SetCustomFieldValue":
			isVoid = true;
			CheckBlockedMethod("SetCustomFieldValue", proxyContext);
			SetCustomFieldValue_MethodProxy(target2, xmlargs, proxyContext);
			return null;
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
		case "GetFieldValue":
			isVoid = false;
			CheckBlockedMethod("GetFieldValue", proxyContext);
			return GetFieldValue_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is DraftAssignment draftAssignment))
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "ActualCost":
			CheckBlockedGetProperty("ActualCost", proxyContext);
			return draftAssignment.ActualCost;
		case "ActualFinish":
			CheckBlockedGetProperty("ActualFinish", proxyContext);
			return draftAssignment.ActualFinish;
		case "ActualOvertimeWork":
			CheckBlockedGetProperty("ActualOvertimeWork", proxyContext);
			return draftAssignment.ActualOvertimeWork;
		case "ActualOvertimeWorkMilliseconds":
			CheckBlockedGetProperty("ActualOvertimeWorkMilliseconds", proxyContext);
			return draftAssignment.ActualOvertimeWorkMilliseconds;
		case "ActualOvertimeWorkTimeSpan":
			CheckBlockedGetProperty("ActualOvertimeWorkTimeSpan", proxyContext);
			return draftAssignment.ActualOvertimeWorkTimeSpan;
		case "ActualStart":
			CheckBlockedGetProperty("ActualStart", proxyContext);
			return draftAssignment.ActualStart;
		case "ActualWork":
			CheckBlockedGetProperty("ActualWork", proxyContext);
			return draftAssignment.ActualWork;
		case "ActualWorkMilliseconds":
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			return draftAssignment.ActualWorkMilliseconds;
		case "ActualWorkTimeSpan":
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			return draftAssignment.ActualWorkTimeSpan;
		case "BudgetedCost":
			CheckBlockedGetProperty("BudgetedCost", proxyContext);
			return draftAssignment.BudgetedCost;
		case "BudgetedWork":
			CheckBlockedGetProperty("BudgetedWork", proxyContext);
			return draftAssignment.BudgetedWork;
		case "BudgetedWorkMilliseconds":
			CheckBlockedGetProperty("BudgetedWorkMilliseconds", proxyContext);
			return draftAssignment.BudgetedWorkMilliseconds;
		case "BudgetedWorkTimeSpan":
			CheckBlockedGetProperty("BudgetedWorkTimeSpan", proxyContext);
			return draftAssignment.BudgetedWorkTimeSpan;
		case "Cost":
			CheckBlockedGetProperty("Cost", proxyContext);
			return draftAssignment.Cost;
		case "CostRateTable":
			CheckBlockedGetProperty("CostRateTable", proxyContext);
			return draftAssignment.CostRateTable;
		case "DefaultBookingType":
			CheckBlockedGetProperty("DefaultBookingType", proxyContext);
			return draftAssignment.DefaultBookingType;
		case "Delay":
			CheckBlockedGetProperty("Delay", proxyContext);
			return draftAssignment.Delay;
		case "DelayMilliseconds":
			CheckBlockedGetProperty("DelayMilliseconds", proxyContext);
			return draftAssignment.DelayMilliseconds;
		case "DelayTimeSpan":
			CheckBlockedGetProperty("DelayTimeSpan", proxyContext);
			return draftAssignment.DelayTimeSpan;
		case "IsLockedByManager":
			CheckBlockedGetProperty("IsLockedByManager", proxyContext);
			return draftAssignment.IsLockedByManager;
		case "IsWorkResource":
			CheckBlockedGetProperty("IsWorkResource", proxyContext);
			return draftAssignment.IsWorkResource;
		case "OvertimeWork":
			CheckBlockedGetProperty("OvertimeWork", proxyContext);
			return draftAssignment.OvertimeWork;
		case "OvertimeWorkMilliseconds":
			CheckBlockedGetProperty("OvertimeWorkMilliseconds", proxyContext);
			return draftAssignment.OvertimeWorkMilliseconds;
		case "OvertimeWorkTimeSpan":
			CheckBlockedGetProperty("OvertimeWorkTimeSpan", proxyContext);
			return draftAssignment.OvertimeWorkTimeSpan;
		case "Owner":
			CheckBlockedGetProperty("Owner", proxyContext);
			return draftAssignment.Owner;
		case "Parent":
			CheckBlockedGetProperty("Parent", proxyContext);
			return draftAssignment.Parent;
		case "PercentWorkComplete":
			CheckBlockedGetProperty("PercentWorkComplete", proxyContext);
			return draftAssignment.PercentWorkComplete;
		case "RegularWork":
			CheckBlockedGetProperty("RegularWork", proxyContext);
			return draftAssignment.RegularWork;
		case "RegularWorkMilliseconds":
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			return draftAssignment.RegularWorkMilliseconds;
		case "RegularWorkTimeSpan":
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			return draftAssignment.RegularWorkTimeSpan;
		case "RemainingOvertimeWork":
			CheckBlockedGetProperty("RemainingOvertimeWork", proxyContext);
			return draftAssignment.RemainingOvertimeWork;
		case "RemainingOvertimeWorkMilliseconds":
			CheckBlockedGetProperty("RemainingOvertimeWorkMilliseconds", proxyContext);
			return draftAssignment.RemainingOvertimeWorkMilliseconds;
		case "RemainingOvertimeWorkTimeSpan":
			CheckBlockedGetProperty("RemainingOvertimeWorkTimeSpan", proxyContext);
			return draftAssignment.RemainingOvertimeWorkTimeSpan;
		case "RemainingWork":
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			return draftAssignment.RemainingWork;
		case "RemainingWorkMilliseconds":
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			return draftAssignment.RemainingWorkMilliseconds;
		case "RemainingWorkTimeSpan":
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			return draftAssignment.RemainingWorkTimeSpan;
		case "Resource":
			CheckBlockedGetProperty("Resource", proxyContext);
			return draftAssignment.Resource;
		case "ResourceCapacity":
			CheckBlockedGetProperty("ResourceCapacity", proxyContext);
			return draftAssignment.ResourceCapacity;
		case "ResourceId":
			CheckBlockedGetProperty("ResourceId", proxyContext);
			return draftAssignment.ResourceId;
		case "Task":
			CheckBlockedGetProperty("Task", proxyContext);
			return draftAssignment.Task;
		case "TaskId":
			CheckBlockedGetProperty("TaskId", proxyContext);
			return draftAssignment.TaskId;
		case "Work":
			CheckBlockedGetProperty("Work", proxyContext);
			return draftAssignment.Work;
		case "WorkMilliseconds":
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			return draftAssignment.WorkMilliseconds;
		case "WorkTimeSpan":
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			return draftAssignment.WorkTimeSpan;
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
		if (!(target is DraftAssignment draftAssignment))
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
		case "ActualCost":
			CheckBlockedSetProperty("ActualCost", proxyContext);
			draftAssignment.ActualCost = DataConverter.ToDouble(node, proxyContext);
			break;
		case "ActualFinish":
			CheckBlockedSetProperty("ActualFinish", proxyContext);
			draftAssignment.ActualFinish = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "ActualOvertimeWork":
			CheckBlockedSetProperty("ActualOvertimeWork", proxyContext);
			draftAssignment.ActualOvertimeWork = DataConverter.ToString(node, proxyContext);
			break;
		case "ActualOvertimeWorkMilliseconds":
			CheckBlockedSetProperty("ActualOvertimeWorkMilliseconds", proxyContext);
			draftAssignment.ActualOvertimeWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "ActualOvertimeWorkTimeSpan":
			CheckBlockedSetProperty("ActualOvertimeWorkTimeSpan", proxyContext);
			draftAssignment.ActualOvertimeWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "ActualStart":
			CheckBlockedSetProperty("ActualStart", proxyContext);
			draftAssignment.ActualStart = DataConverter.ToDateTime(node, proxyContext);
			break;
		case "ActualWork":
			CheckBlockedSetProperty("ActualWork", proxyContext);
			draftAssignment.ActualWork = DataConverter.ToString(node, proxyContext);
			break;
		case "ActualWorkMilliseconds":
			CheckBlockedSetProperty("ActualWorkMilliseconds", proxyContext);
			draftAssignment.ActualWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "ActualWorkTimeSpan":
			CheckBlockedSetProperty("ActualWorkTimeSpan", proxyContext);
			draftAssignment.ActualWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "BudgetedCost":
			CheckBlockedSetProperty("BudgetedCost", proxyContext);
			draftAssignment.BudgetedCost = DataConverter.ToDouble(node, proxyContext);
			break;
		case "BudgetedWork":
			CheckBlockedSetProperty("BudgetedWork", proxyContext);
			draftAssignment.BudgetedWork = DataConverter.ToString(node, proxyContext);
			break;
		case "BudgetedWorkMilliseconds":
			CheckBlockedSetProperty("BudgetedWorkMilliseconds", proxyContext);
			draftAssignment.BudgetedWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "BudgetedWorkTimeSpan":
			CheckBlockedSetProperty("BudgetedWorkTimeSpan", proxyContext);
			draftAssignment.BudgetedWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "Cost":
			CheckBlockedSetProperty("Cost", proxyContext);
			draftAssignment.Cost = DataConverter.ToDouble(node, proxyContext);
			break;
		case "CostRateTable":
			CheckBlockedSetProperty("CostRateTable", proxyContext);
			draftAssignment.CostRateTable = DataConverter.ToEnum<CostRateTableName>(node, proxyContext);
			break;
		case "DefaultBookingType":
			CheckBlockedSetProperty("DefaultBookingType", proxyContext);
			draftAssignment.DefaultBookingType = DataConverter.ToEnum<BookingType>(node, proxyContext);
			break;
		case "Delay":
			CheckBlockedSetProperty("Delay", proxyContext);
			draftAssignment.Delay = DataConverter.ToString(node, proxyContext);
			break;
		case "DelayMilliseconds":
			CheckBlockedSetProperty("DelayMilliseconds", proxyContext);
			draftAssignment.DelayMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "DelayTimeSpan":
			CheckBlockedSetProperty("DelayTimeSpan", proxyContext);
			draftAssignment.DelayTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "IsLockedByManager":
			CheckBlockedSetProperty("IsLockedByManager", proxyContext);
			draftAssignment.IsLockedByManager = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "IsWorkResource":
			CheckBlockedSetProperty("IsWorkResource", proxyContext);
			draftAssignment.IsWorkResource = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "OvertimeWork":
			CheckBlockedSetProperty("OvertimeWork", proxyContext);
			draftAssignment.OvertimeWork = DataConverter.ToString(node, proxyContext);
			break;
		case "OvertimeWorkMilliseconds":
			CheckBlockedSetProperty("OvertimeWorkMilliseconds", proxyContext);
			draftAssignment.OvertimeWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "OvertimeWorkTimeSpan":
			CheckBlockedSetProperty("OvertimeWorkTimeSpan", proxyContext);
			draftAssignment.OvertimeWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "Owner":
			CheckBlockedSetProperty("Owner", proxyContext);
			draftAssignment.Owner = DataConverter.GetObject<SPUser>(node, proxyContext);
			break;
		case "PercentWorkComplete":
			CheckBlockedSetProperty("PercentWorkComplete", proxyContext);
			draftAssignment.PercentWorkComplete = DataConverter.ToInt32(node, proxyContext);
			break;
		case "RegularWork":
			CheckBlockedSetProperty("RegularWork", proxyContext);
			draftAssignment.RegularWork = DataConverter.ToString(node, proxyContext);
			break;
		case "RegularWorkMilliseconds":
			CheckBlockedSetProperty("RegularWorkMilliseconds", proxyContext);
			draftAssignment.RegularWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "RegularWorkTimeSpan":
			CheckBlockedSetProperty("RegularWorkTimeSpan", proxyContext);
			draftAssignment.RegularWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "RemainingOvertimeWork":
			CheckBlockedSetProperty("RemainingOvertimeWork", proxyContext);
			draftAssignment.RemainingOvertimeWork = DataConverter.ToString(node, proxyContext);
			break;
		case "RemainingOvertimeWorkMilliseconds":
			CheckBlockedSetProperty("RemainingOvertimeWorkMilliseconds", proxyContext);
			draftAssignment.RemainingOvertimeWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "RemainingOvertimeWorkTimeSpan":
			CheckBlockedSetProperty("RemainingOvertimeWorkTimeSpan", proxyContext);
			draftAssignment.RemainingOvertimeWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "RemainingWork":
			CheckBlockedSetProperty("RemainingWork", proxyContext);
			draftAssignment.RemainingWork = DataConverter.ToString(node, proxyContext);
			break;
		case "RemainingWorkMilliseconds":
			CheckBlockedSetProperty("RemainingWorkMilliseconds", proxyContext);
			draftAssignment.RemainingWorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "RemainingWorkTimeSpan":
			CheckBlockedSetProperty("RemainingWorkTimeSpan", proxyContext);
			draftAssignment.RemainingWorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
			break;
		case "ResourceCapacity":
			CheckBlockedSetProperty("ResourceCapacity", proxyContext);
			draftAssignment.ResourceCapacity = DataConverter.ToDouble(node, proxyContext);
			break;
		case "Work":
			CheckBlockedSetProperty("Work", proxyContext);
			draftAssignment.Work = DataConverter.ToString(node, proxyContext);
			break;
		case "WorkMilliseconds":
			CheckBlockedSetProperty("WorkMilliseconds", proxyContext);
			draftAssignment.WorkMilliseconds = DataConverter.ToInt32(node, proxyContext);
			break;
		case "WorkTimeSpan":
			CheckBlockedSetProperty("WorkTimeSpan", proxyContext);
			draftAssignment.WorkTimeSpan = DataConverter.ToTimeSpan(node, proxyContext);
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
		bool flag = false;
		if (!(target is DraftAssignment draftAssignment))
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
			DataConverter.WriteDouble(writer, draftAssignment.ActualCost, proxyContext);
			break;
		case "ActualFinish":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualFinish", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, draftAssignment.ActualFinish, proxyContext);
			break;
		case "ActualOvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftAssignment.ActualOvertimeWork, proxyContext);
			break;
		case "ActualOvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftAssignment.ActualOvertimeWorkMilliseconds, proxyContext);
			break;
		case "ActualOvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualOvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, draftAssignment.ActualOvertimeWorkTimeSpan, proxyContext);
			break;
		case "ActualStart":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualStart", proxyContext);
			flag = true;
			DataConverter.WriteDateTime(writer, draftAssignment.ActualStart, proxyContext);
			break;
		case "ActualWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftAssignment.ActualWork, proxyContext);
			break;
		case "ActualWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftAssignment.ActualWorkMilliseconds, proxyContext);
			break;
		case "ActualWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, draftAssignment.ActualWorkTimeSpan, proxyContext);
			break;
		case "BudgetedCost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedCost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, draftAssignment.BudgetedCost, proxyContext);
			break;
		case "BudgetedWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftAssignment.BudgetedWork, proxyContext);
			break;
		case "BudgetedWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftAssignment.BudgetedWorkMilliseconds, proxyContext);
			break;
		case "BudgetedWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("BudgetedWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, draftAssignment.BudgetedWorkTimeSpan, proxyContext);
			break;
		case "Cost":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Cost", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, draftAssignment.Cost, proxyContext);
			break;
		case "CostRateTable":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CostRateTable", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, draftAssignment.CostRateTable, proxyContext);
			break;
		case "DefaultBookingType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DefaultBookingType", proxyContext);
			flag = true;
			DataConverter.WriteEnum(writer, draftAssignment.DefaultBookingType, proxyContext);
			break;
		case "Delay":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Delay", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftAssignment.Delay, proxyContext);
			break;
		case "DelayMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DelayMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftAssignment.DelayMilliseconds, proxyContext);
			break;
		case "DelayTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DelayTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, draftAssignment.DelayTimeSpan, proxyContext);
			break;
		case "IsLockedByManager":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsLockedByManager", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftAssignment.IsLockedByManager, proxyContext);
			break;
		case "IsWorkResource":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsWorkResource", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, draftAssignment.IsWorkResource, proxyContext);
			break;
		case "OvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftAssignment.OvertimeWork, proxyContext);
			break;
		case "OvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftAssignment.OvertimeWorkMilliseconds, proxyContext);
			break;
		case "OvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("OvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, draftAssignment.OvertimeWorkTimeSpan, proxyContext);
			break;
		case "Owner":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Owner", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftAssignment.Owner, field.ObjectQuery, proxyContext);
			break;
		case "Parent":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Parent", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftAssignment.Parent, field.ObjectQuery, proxyContext);
			break;
		case "PercentWorkComplete":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PercentWorkComplete", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftAssignment.PercentWorkComplete, proxyContext);
			break;
		case "RegularWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftAssignment.RegularWork, proxyContext);
			break;
		case "RegularWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftAssignment.RegularWorkMilliseconds, proxyContext);
			break;
		case "RegularWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, draftAssignment.RegularWorkTimeSpan, proxyContext);
			break;
		case "RemainingOvertimeWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftAssignment.RemainingOvertimeWork, proxyContext);
			break;
		case "RemainingOvertimeWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftAssignment.RemainingOvertimeWorkMilliseconds, proxyContext);
			break;
		case "RemainingOvertimeWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingOvertimeWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, draftAssignment.RemainingOvertimeWorkTimeSpan, proxyContext);
			break;
		case "RemainingWork":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftAssignment.RemainingWork, proxyContext);
			break;
		case "RemainingWorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftAssignment.RemainingWorkMilliseconds, proxyContext);
			break;
		case "RemainingWorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, draftAssignment.RemainingWorkTimeSpan, proxyContext);
			break;
		case "Resource":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Resource", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftAssignment.Resource, field.ObjectQuery, proxyContext);
			break;
		case "ResourceCapacity":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ResourceCapacity", proxyContext);
			flag = true;
			DataConverter.WriteDouble(writer, draftAssignment.ResourceCapacity, proxyContext);
			break;
		case "ResourceId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ResourceId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, draftAssignment.ResourceId, proxyContext);
			break;
		case "Task":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Task", proxyContext);
			flag = true;
			WriteQueryResult(writer, draftAssignment.Task, field.ObjectQuery, proxyContext);
			break;
		case "TaskId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TaskId", proxyContext);
			flag = true;
			DataConverter.WriteGuid(writer, draftAssignment.TaskId, proxyContext);
			break;
		case "Work":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Work", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, draftAssignment.Work, proxyContext);
			break;
		case "WorkMilliseconds":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			flag = true;
			DataConverter.WriteInt32(writer, draftAssignment.WorkMilliseconds, proxyContext);
			break;
		case "WorkTimeSpan":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			flag = true;
			DataConverter.WriteTimeSpan(writer, draftAssignment.WorkTimeSpan, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		if (target is DraftAssignment draftAssignment)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("ActualCost", proxyContext);
			writer.WriteName("ActualCost");
			proxyContext.BeginPerformanceMarker("ActualCost");
			DataConverter.WriteDouble(writer, draftAssignment.ActualCost, proxyContext);
			proxyContext.EndPerformanceMarker("ActualCost");
			CheckBlockedGetProperty("ActualFinish", proxyContext);
			writer.WriteName("ActualFinish");
			proxyContext.BeginPerformanceMarker("ActualFinish");
			DataConverter.WriteDateTime(writer, draftAssignment.ActualFinish, proxyContext);
			proxyContext.EndPerformanceMarker("ActualFinish");
			CheckBlockedGetProperty("ActualOvertimeWork", proxyContext);
			writer.WriteName("ActualOvertimeWork");
			proxyContext.BeginPerformanceMarker("ActualOvertimeWork");
			DataConverter.WriteString(writer, draftAssignment.ActualOvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeWork");
			CheckBlockedGetProperty("ActualOvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("ActualOvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualOvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, draftAssignment.ActualOvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeWorkMilliseconds");
			CheckBlockedGetProperty("ActualOvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("ActualOvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualOvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, draftAssignment.ActualOvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualOvertimeWorkTimeSpan");
			CheckBlockedGetProperty("ActualStart", proxyContext);
			writer.WriteName("ActualStart");
			proxyContext.BeginPerformanceMarker("ActualStart");
			DataConverter.WriteDateTime(writer, draftAssignment.ActualStart, proxyContext);
			proxyContext.EndPerformanceMarker("ActualStart");
			CheckBlockedGetProperty("ActualWork", proxyContext);
			writer.WriteName("ActualWork");
			proxyContext.BeginPerformanceMarker("ActualWork");
			DataConverter.WriteString(writer, draftAssignment.ActualWork, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWork");
			CheckBlockedGetProperty("ActualWorkMilliseconds", proxyContext);
			writer.WriteName("ActualWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("ActualWorkMilliseconds");
			DataConverter.WriteInt32(writer, draftAssignment.ActualWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkMilliseconds");
			CheckBlockedGetProperty("ActualWorkTimeSpan", proxyContext);
			writer.WriteName("ActualWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("ActualWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, draftAssignment.ActualWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("ActualWorkTimeSpan");
			CheckBlockedGetProperty("BudgetedCost", proxyContext);
			writer.WriteName("BudgetedCost");
			proxyContext.BeginPerformanceMarker("BudgetedCost");
			DataConverter.WriteDouble(writer, draftAssignment.BudgetedCost, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedCost");
			CheckBlockedGetProperty("BudgetedWork", proxyContext);
			writer.WriteName("BudgetedWork");
			proxyContext.BeginPerformanceMarker("BudgetedWork");
			DataConverter.WriteString(writer, draftAssignment.BudgetedWork, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedWork");
			CheckBlockedGetProperty("BudgetedWorkMilliseconds", proxyContext);
			writer.WriteName("BudgetedWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("BudgetedWorkMilliseconds");
			DataConverter.WriteInt32(writer, draftAssignment.BudgetedWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedWorkMilliseconds");
			CheckBlockedGetProperty("BudgetedWorkTimeSpan", proxyContext);
			writer.WriteName("BudgetedWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("BudgetedWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, draftAssignment.BudgetedWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("BudgetedWorkTimeSpan");
			CheckBlockedGetProperty("Cost", proxyContext);
			writer.WriteName("Cost");
			proxyContext.BeginPerformanceMarker("Cost");
			DataConverter.WriteDouble(writer, draftAssignment.Cost, proxyContext);
			proxyContext.EndPerformanceMarker("Cost");
			CheckBlockedGetProperty("CostRateTable", proxyContext);
			writer.WriteName("CostRateTable");
			proxyContext.BeginPerformanceMarker("CostRateTable");
			DataConverter.WriteEnum(writer, draftAssignment.CostRateTable, proxyContext);
			proxyContext.EndPerformanceMarker("CostRateTable");
			CheckBlockedGetProperty("DefaultBookingType", proxyContext);
			writer.WriteName("DefaultBookingType");
			proxyContext.BeginPerformanceMarker("DefaultBookingType");
			DataConverter.WriteEnum(writer, draftAssignment.DefaultBookingType, proxyContext);
			proxyContext.EndPerformanceMarker("DefaultBookingType");
			CheckBlockedGetProperty("Delay", proxyContext);
			writer.WriteName("Delay");
			proxyContext.BeginPerformanceMarker("Delay");
			DataConverter.WriteString(writer, draftAssignment.Delay, proxyContext);
			proxyContext.EndPerformanceMarker("Delay");
			CheckBlockedGetProperty("DelayMilliseconds", proxyContext);
			writer.WriteName("DelayMilliseconds");
			proxyContext.BeginPerformanceMarker("DelayMilliseconds");
			DataConverter.WriteInt32(writer, draftAssignment.DelayMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("DelayMilliseconds");
			CheckBlockedGetProperty("DelayTimeSpan", proxyContext);
			writer.WriteName("DelayTimeSpan");
			proxyContext.BeginPerformanceMarker("DelayTimeSpan");
			DataConverter.WriteTimeSpan(writer, draftAssignment.DelayTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("DelayTimeSpan");
			CheckBlockedGetProperty("IsLockedByManager", proxyContext);
			writer.WriteName("IsLockedByManager");
			proxyContext.BeginPerformanceMarker("IsLockedByManager");
			DataConverter.WriteBoolean(writer, draftAssignment.IsLockedByManager, proxyContext);
			proxyContext.EndPerformanceMarker("IsLockedByManager");
			CheckBlockedGetProperty("IsWorkResource", proxyContext);
			writer.WriteName("IsWorkResource");
			proxyContext.BeginPerformanceMarker("IsWorkResource");
			DataConverter.WriteBoolean(writer, draftAssignment.IsWorkResource, proxyContext);
			proxyContext.EndPerformanceMarker("IsWorkResource");
			CheckBlockedGetProperty("OvertimeWork", proxyContext);
			writer.WriteName("OvertimeWork");
			proxyContext.BeginPerformanceMarker("OvertimeWork");
			DataConverter.WriteString(writer, draftAssignment.OvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeWork");
			CheckBlockedGetProperty("OvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("OvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("OvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, draftAssignment.OvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeWorkMilliseconds");
			CheckBlockedGetProperty("OvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("OvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("OvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, draftAssignment.OvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("OvertimeWorkTimeSpan");
			CheckBlockedGetProperty("PercentWorkComplete", proxyContext);
			writer.WriteName("PercentWorkComplete");
			proxyContext.BeginPerformanceMarker("PercentWorkComplete");
			DataConverter.WriteInt32(writer, draftAssignment.PercentWorkComplete, proxyContext);
			proxyContext.EndPerformanceMarker("PercentWorkComplete");
			CheckBlockedGetProperty("RegularWork", proxyContext);
			writer.WriteName("RegularWork");
			proxyContext.BeginPerformanceMarker("RegularWork");
			DataConverter.WriteString(writer, draftAssignment.RegularWork, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWork");
			CheckBlockedGetProperty("RegularWorkMilliseconds", proxyContext);
			writer.WriteName("RegularWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RegularWorkMilliseconds");
			DataConverter.WriteInt32(writer, draftAssignment.RegularWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWorkMilliseconds");
			CheckBlockedGetProperty("RegularWorkTimeSpan", proxyContext);
			writer.WriteName("RegularWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RegularWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, draftAssignment.RegularWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RegularWorkTimeSpan");
			CheckBlockedGetProperty("RemainingOvertimeWork", proxyContext);
			writer.WriteName("RemainingOvertimeWork");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeWork");
			DataConverter.WriteString(writer, draftAssignment.RemainingOvertimeWork, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeWork");
			CheckBlockedGetProperty("RemainingOvertimeWorkMilliseconds", proxyContext);
			writer.WriteName("RemainingOvertimeWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeWorkMilliseconds");
			DataConverter.WriteInt32(writer, draftAssignment.RemainingOvertimeWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeWorkMilliseconds");
			CheckBlockedGetProperty("RemainingOvertimeWorkTimeSpan", proxyContext);
			writer.WriteName("RemainingOvertimeWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RemainingOvertimeWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, draftAssignment.RemainingOvertimeWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingOvertimeWorkTimeSpan");
			CheckBlockedGetProperty("RemainingWork", proxyContext);
			writer.WriteName("RemainingWork");
			proxyContext.BeginPerformanceMarker("RemainingWork");
			DataConverter.WriteString(writer, draftAssignment.RemainingWork, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWork");
			CheckBlockedGetProperty("RemainingWorkMilliseconds", proxyContext);
			writer.WriteName("RemainingWorkMilliseconds");
			proxyContext.BeginPerformanceMarker("RemainingWorkMilliseconds");
			DataConverter.WriteInt32(writer, draftAssignment.RemainingWorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWorkMilliseconds");
			CheckBlockedGetProperty("RemainingWorkTimeSpan", proxyContext);
			writer.WriteName("RemainingWorkTimeSpan");
			proxyContext.BeginPerformanceMarker("RemainingWorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, draftAssignment.RemainingWorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("RemainingWorkTimeSpan");
			CheckBlockedGetProperty("ResourceCapacity", proxyContext);
			writer.WriteName("ResourceCapacity");
			proxyContext.BeginPerformanceMarker("ResourceCapacity");
			DataConverter.WriteDouble(writer, draftAssignment.ResourceCapacity, proxyContext);
			proxyContext.EndPerformanceMarker("ResourceCapacity");
			CheckBlockedGetProperty("Work", proxyContext);
			writer.WriteName("Work");
			proxyContext.BeginPerformanceMarker("Work");
			DataConverter.WriteString(writer, draftAssignment.Work, proxyContext);
			proxyContext.EndPerformanceMarker("Work");
			CheckBlockedGetProperty("WorkMilliseconds", proxyContext);
			writer.WriteName("WorkMilliseconds");
			proxyContext.BeginPerformanceMarker("WorkMilliseconds");
			DataConverter.WriteInt32(writer, draftAssignment.WorkMilliseconds, proxyContext);
			proxyContext.EndPerformanceMarker("WorkMilliseconds");
			CheckBlockedGetProperty("WorkTimeSpan", proxyContext);
			writer.WriteName("WorkTimeSpan");
			proxyContext.BeginPerformanceMarker("WorkTimeSpan");
			DataConverter.WriteTimeSpan(writer, draftAssignment.WorkTimeSpan, proxyContext);
			proxyContext.EndPerformanceMarker("WorkTimeSpan");
		}
	}

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is DraftAssignment draftAssignment))
		{
			return null;
		}
		return "2ffad55b-47bd-44b8-9fc7-ce657b17f037:" + draftAssignment.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is DraftAssignment draftAssignment))
		{
			return null;
		}
		return draftAssignment.UrlPath;
	}

	protected override string GetObjectVersion(object target)
	{
		if (!(target is DraftAssignment draftAssignment))
		{
			return null;
		}
		return draftAssignment.ObjectVersion;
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
		if (!(target is DraftAssignment draftAssignment))
		{
			return null;
		}
		return draftAssignment.CustomFieldNames;
	}

	protected override object GetExpandoFieldValue(object target, string fieldName)
	{
		if (!(target is DraftAssignment draftAssignment))
		{
			return null;
		}
		return draftAssignment.GetCustomFieldValue(fieldName);
	}

	private static void SetCustomFieldValue_MethodProxy(DraftAssignment target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		ClientValue argument = ServerStub.GetArgument(xmlargs, 0);
		string fieldName = argument.ConvertTo<string>();
		argument = ServerStub.GetArgument(xmlargs, 1);
		object value = argument.ConvertTo<object>();
		target.SetCustomFieldValue(fieldName, value);
	}

	private static void RESTfulUpdate_MethodProxy(DraftAssignment target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.RESTfulUpdate();
	}

	private static void DeleteObject_MethodProxy(DraftAssignment target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.DeleteObject();
	}

	private static object GetFieldValue_MethodProxy(DraftAssignment target, ClientValueCollection xmlargs, ProxyContext proxyContext)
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
		if (!(target is DraftAssignment target2))
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		switch (methodName)
		{
		case "SetCustomFieldValue":
			isVoid = true;
			CheckBlockedMethod("SetCustomFieldValue", proxyContext);
			SetCustomFieldValue_MethodProxy(target2, xmlargs, proxyContext);
			return null;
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
		case "GetFieldValue":
			isVoid = false;
			CheckBlockedMethod("GetFieldValue", proxyContext);
			return GetFieldValue_MethodProxy(target2, xmlargs, proxyContext);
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
		if (!(target is DraftAssignment draftAssignment))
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
		case "ActualCost":
			CheckBlockedSetProperty("ActualCost", proxyContext);
			draftAssignment.ActualCost = node.ConvertTo<double>();
			break;
		case "ActualFinish":
			CheckBlockedSetProperty("ActualFinish", proxyContext);
			draftAssignment.ActualFinish = node.ConvertTo<DateTime>();
			break;
		case "ActualOvertimeWork":
			CheckBlockedSetProperty("ActualOvertimeWork", proxyContext);
			draftAssignment.ActualOvertimeWork = node.ConvertTo<string>();
			break;
		case "ActualOvertimeWorkMilliseconds":
			CheckBlockedSetProperty("ActualOvertimeWorkMilliseconds", proxyContext);
			draftAssignment.ActualOvertimeWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "ActualOvertimeWorkTimeSpan":
			CheckBlockedSetProperty("ActualOvertimeWorkTimeSpan", proxyContext);
			draftAssignment.ActualOvertimeWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "ActualStart":
			CheckBlockedSetProperty("ActualStart", proxyContext);
			draftAssignment.ActualStart = node.ConvertTo<DateTime>();
			break;
		case "ActualWork":
			CheckBlockedSetProperty("ActualWork", proxyContext);
			draftAssignment.ActualWork = node.ConvertTo<string>();
			break;
		case "ActualWorkMilliseconds":
			CheckBlockedSetProperty("ActualWorkMilliseconds", proxyContext);
			draftAssignment.ActualWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "ActualWorkTimeSpan":
			CheckBlockedSetProperty("ActualWorkTimeSpan", proxyContext);
			draftAssignment.ActualWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "BudgetedCost":
			CheckBlockedSetProperty("BudgetedCost", proxyContext);
			draftAssignment.BudgetedCost = node.ConvertTo<double>();
			break;
		case "BudgetedWork":
			CheckBlockedSetProperty("BudgetedWork", proxyContext);
			draftAssignment.BudgetedWork = node.ConvertTo<string>();
			break;
		case "BudgetedWorkMilliseconds":
			CheckBlockedSetProperty("BudgetedWorkMilliseconds", proxyContext);
			draftAssignment.BudgetedWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "BudgetedWorkTimeSpan":
			CheckBlockedSetProperty("BudgetedWorkTimeSpan", proxyContext);
			draftAssignment.BudgetedWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "Cost":
			CheckBlockedSetProperty("Cost", proxyContext);
			draftAssignment.Cost = node.ConvertTo<double>();
			break;
		case "CostRateTable":
			CheckBlockedSetProperty("CostRateTable", proxyContext);
			draftAssignment.CostRateTable = node.ConvertTo<CostRateTableName>();
			break;
		case "DefaultBookingType":
			CheckBlockedSetProperty("DefaultBookingType", proxyContext);
			draftAssignment.DefaultBookingType = node.ConvertTo<BookingType>();
			break;
		case "Delay":
			CheckBlockedSetProperty("Delay", proxyContext);
			draftAssignment.Delay = node.ConvertTo<string>();
			break;
		case "DelayMilliseconds":
			CheckBlockedSetProperty("DelayMilliseconds", proxyContext);
			draftAssignment.DelayMilliseconds = node.ConvertTo<int>();
			break;
		case "DelayTimeSpan":
			CheckBlockedSetProperty("DelayTimeSpan", proxyContext);
			draftAssignment.DelayTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "IsLockedByManager":
			CheckBlockedSetProperty("IsLockedByManager", proxyContext);
			draftAssignment.IsLockedByManager = node.ConvertTo<bool>();
			break;
		case "IsWorkResource":
			CheckBlockedSetProperty("IsWorkResource", proxyContext);
			draftAssignment.IsWorkResource = node.ConvertTo<bool>();
			break;
		case "OvertimeWork":
			CheckBlockedSetProperty("OvertimeWork", proxyContext);
			draftAssignment.OvertimeWork = node.ConvertTo<string>();
			break;
		case "OvertimeWorkMilliseconds":
			CheckBlockedSetProperty("OvertimeWorkMilliseconds", proxyContext);
			draftAssignment.OvertimeWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "OvertimeWorkTimeSpan":
			CheckBlockedSetProperty("OvertimeWorkTimeSpan", proxyContext);
			draftAssignment.OvertimeWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "Owner":
			CheckBlockedSetProperty("Owner", proxyContext);
			draftAssignment.Owner = node.ConvertTo<SPUser>();
			break;
		case "PercentWorkComplete":
			CheckBlockedSetProperty("PercentWorkComplete", proxyContext);
			draftAssignment.PercentWorkComplete = node.ConvertTo<int>();
			break;
		case "RegularWork":
			CheckBlockedSetProperty("RegularWork", proxyContext);
			draftAssignment.RegularWork = node.ConvertTo<string>();
			break;
		case "RegularWorkMilliseconds":
			CheckBlockedSetProperty("RegularWorkMilliseconds", proxyContext);
			draftAssignment.RegularWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "RegularWorkTimeSpan":
			CheckBlockedSetProperty("RegularWorkTimeSpan", proxyContext);
			draftAssignment.RegularWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "RemainingOvertimeWork":
			CheckBlockedSetProperty("RemainingOvertimeWork", proxyContext);
			draftAssignment.RemainingOvertimeWork = node.ConvertTo<string>();
			break;
		case "RemainingOvertimeWorkMilliseconds":
			CheckBlockedSetProperty("RemainingOvertimeWorkMilliseconds", proxyContext);
			draftAssignment.RemainingOvertimeWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "RemainingOvertimeWorkTimeSpan":
			CheckBlockedSetProperty("RemainingOvertimeWorkTimeSpan", proxyContext);
			draftAssignment.RemainingOvertimeWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "RemainingWork":
			CheckBlockedSetProperty("RemainingWork", proxyContext);
			draftAssignment.RemainingWork = node.ConvertTo<string>();
			break;
		case "RemainingWorkMilliseconds":
			CheckBlockedSetProperty("RemainingWorkMilliseconds", proxyContext);
			draftAssignment.RemainingWorkMilliseconds = node.ConvertTo<int>();
			break;
		case "RemainingWorkTimeSpan":
			CheckBlockedSetProperty("RemainingWorkTimeSpan", proxyContext);
			draftAssignment.RemainingWorkTimeSpan = node.ConvertTo<TimeSpan>();
			break;
		case "ResourceCapacity":
			CheckBlockedSetProperty("ResourceCapacity", proxyContext);
			draftAssignment.ResourceCapacity = node.ConvertTo<double>();
			break;
		case "Work":
			CheckBlockedSetProperty("Work", proxyContext);
			draftAssignment.Work = node.ConvertTo<string>();
			break;
		case "WorkMilliseconds":
			CheckBlockedSetProperty("WorkMilliseconds", proxyContext);
			draftAssignment.WorkMilliseconds = node.ConvertTo<int>();
			break;
		case "WorkTimeSpan":
			CheckBlockedSetProperty("WorkTimeSpan", proxyContext);
			draftAssignment.WorkTimeSpan = node.ConvertTo<TimeSpan>();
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
		item = new MethodInformation
		{
			Name = "SetCustomFieldValue",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "SetCustomFieldValue",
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
			Name = "fieldName",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(string),
			ParameterODataType = ODataType.Primitive,
			IsOptional = false,
			DefaultValue = DBNull.Value
		});
		item.Parameters.Add(new ParameterInformation
		{
			Name = "value",
			RESTfulParameterSource = RESTfulParameterSource.Default,
			ParameterType = typeof(object),
			ParameterODataType = ODataType.Invalid,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			PropertyType = typeof(DraftAssignment),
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			PropertyType = typeof(DraftProjectResource),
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
			ReadOnly = false,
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
			Name = "ResourceId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = false,
			DefaultValue = default(Guid),
			OriginalName = "ResourceId",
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
			PropertyType = typeof(DraftTask),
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
			Name = "TaskId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = true,
			PropertyType = typeof(Guid),
			ReadOnly = true,
			RequiredForHttpPutRequest = false,
			DefaultValue = default(Guid),
			OriginalName = "TaskId",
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
			ReadOnly = false,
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
			ReadOnly = false,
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
			ReadOnly = false,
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
